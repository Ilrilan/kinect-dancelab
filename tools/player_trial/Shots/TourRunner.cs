// Shots/TourRunner.cs — тур ракурсов: обход камер записи с файлами (T111f8sl35, нарезка
// Shots/GameShots.cs, S34, T35, specs/player/trial-architecture.md). Код перенесён слово
// в слово из Shots/GameShots.cs: обращение к членам окна — через window (вложенный класс,
// как ClockForward в MainWindow.Card.cs), состояние игры — через IGameChecks. RunTourAsync
// (170 строк кода) разбита на методы по правилу метода не длиннее 80 строк кода: тела
// перенесены слово в слово, меняются только точки вызова; поведение не меняется. Шаги
// тура (список камер, перемотка момента, снимок, листы) — в Shots/TourSteps.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using DanceLab.Core.Flow;
using DanceLab.View;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        /// <summary>
        /// Тур ракурсов (S34, T35, часть 2): один запуск без сенсора обходит камеры записи с файлами,
        /// на каждый момент и множитель «Кадр» ставит видео на паузу, прокручивает сглаживание кадра
        /// с шагом тика за 3 с до момента, снимает панели видео и сцены в лист «девять ракурсов»
        /// sheet-z&lt;Z&gt;-t&lt;T&gt;.png и пишет строку числового отчёта в tour.tsv; ход тура — в tour.log.
        /// Таймер окна остановлен: кадр, призрак и HUD обновляются только командами тура.
        /// TourExitCode: 0 — PASS, 1 — FAIL; окно закрывается в конце тура.
        /// </summary>
        internal sealed class TourRunner
        {
            private readonly MainWindow window;
            private readonly TourSteps steps;
            private CultureInfo inv = CultureInfo.InvariantCulture;
            private List<string> log = new List<string>();
            private string logPath = string.Empty;
            private List<string> failures = new List<string>();

            public TourRunner(MainWindow window)
            {
                this.window = window;
                steps = new TourSteps(window);
            }


            /// <summary>Ход тура (S34, T35): подготовка лога и носителей, обход камер, листы,
            /// вердикт; окно закрывается в конце тура. Лог пишется построчно, порциями
            /// по несколько строк (Say и FlushLog — методы полей log и logPath).</summary>
            public async Task RunTourAsync()
            {
                inv = CultureInfo.InvariantCulture;
                var seqDir = MainWindow.RepoPath(Path.Combine(window.opts.Tour!, window.opts.Seq));
                logPath = Path.Combine(seqDir, "tour.log");
                var tsvPath = Path.Combine(seqDir, "tour.tsv");
                log = new List<string>();
                failures = new List<string>();

                // старый tour.log удаляется до первых записей в лог: ранние WARN этого запуска
                // не должны дописаться в файл прошлого прогона и потеряться при удалении
                if (File.Exists(logPath))
                {
                    File.Delete(logPath);
                }

                try
                {
                    if (window.track == null)
                    {
                        RefMissing();
                        return;
                    }

                    Directory.CreateDirectory(seqDir); // каталог записи только при загрузившемся эталоне
                    PauseForTour();
                    var canonicalPath = Path.Combine(MainWindow.RepoRoot(), "data", "derived", "trial", window.opts.Seq + ".canonical.json");
                    var source = CanonicalSourceReader.ReadCanonicalSource(canonicalPath);

                    // моменты тура: из --tour-times либо пять равномерных точек от длительности эталона
                    // (последний кадр track.Frames; совсем короткая запись — минимум 0.4 с)
                    var duration = window.track!.Frames.Count > 0 ? window.track.Frames[window.track.Frames.Count - 1].TSec : 0;
                    if (duration < 0.4)
                    {
                        duration = 0.4;
                    }

                    var moments = window.opts.TourTimes ?? TourSchedule.Times(duration, 5);
                    var zooms = window.opts.TourZooms ?? new double[] { 1.0, 2.0, 3.0 };
                    Say("seq=" + window.opts.Seq + " source=" + source + " moments=" + TourSheetWriter.JoinNums(moments, inv) + " zooms=" + TourSheetWriter.JoinNums(zooms, inv));

                    var camFiles = steps.BuildCameraFiles(Say, inv);
                    var noVideo = camFiles.Count == 0;
                    if (noVideo)
                    {
                        Say("видео нет ни у одной камеры: тур без видео, сцена в запасном широком виде");
                    }

                    // каждый запуск тура начинает отчёт заново: заголовок tour.tsv пишется всегда,
                    // tour.log удалён в начале метода, чтобы дописывание строк шло с начала
                    File.WriteAllText(tsvPath, string.Join("\t", MainWindow.TourTsvColumns) + Environment.NewLine);

                    // кадры листов по ключу (момент, множитель), собираются за весь обход камер
                    var shots = new Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>>();
                    await RunCamerasAsync(camFiles, source, noVideo, moments, zooms, tsvPath, shots);
                    if (noVideo)
                    {
                        await RunNoVideoAsync(noVideo, source, moments, zooms, tsvPath, shots);
                    }

                    FlushLog();
                    steps.SaveSheets(seqDir, source, moments, zooms, shots, inv);
                    MainWindow.TourExitCode = failures.Count == 0 ? 0 : 1;
                    Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
                }
                catch (Exception ex)
                {
                    MainWindow.TourExitCode = 1;
                    Say("RESULT: FAIL: " + ex.GetType().Name + ": " + ex.Message);
                }

                try
                {
                    FlushLog();
                }
                catch (Exception)
                {
                    MainWindow.TourExitCode = 1; // лог не записался: вердикт тура недоказуем, считаем тур проваленным
                }

                window.Close();
            }


            /// <summary>Эталон не загрузился: каталог записи не создаётся — своего лога у записи
            /// нет, строка провала идёт в журнал ошибок набора каталога тура.</summary>
            private void RefMissing()
            {
                MainWindow.TourExitCode = 1;
                File.AppendAllText(
                    MainWindow.RepoPath(Path.Combine(window.opts.Tour!, "tour-set-errors.log")),
                    window.opts.Seq + ": RESULT: FAIL: эталон не загрузился" + Environment.NewLine);
                window.Close();
            }


            /// <summary>Окно тура на паузе: таймер остановлен, режим отладки, носители стоят
            /// (S57, T106b): кадр, призрак и HUD обновляются только командами тура.</summary>
            private void PauseForTour()
            {
                window.timer.Stop();
                if (window.uiMode != UiMode.Debug) { window.SetUiMode(UiMode.Debug); } // тур всегда работает в отладке (S57)
                window.Checks.StagePlay(PlaySteps.Paused);
                window.media.Pause();
                window.UpdatePlayButton();
                if (window.speedSoundFile != null)
                {
                    window.speedMedia.Pause(); // тур ставит носитель на паузу — и второй (T106b); тиков нет
                }
            }


            /// <summary>Обход камер с файлами видео: открытие с ожиданием 15 с, для каждого
            /// момента перемотка и шаги множителей, строки отчёта в tour.tsv по камере,
            /// проверка минимума непрозрачных пикселей кадра сцены.</summary>
            private async Task RunCamerasAsync(List<(string Cam, string VideoPath)> camFiles, string source, bool noVideo, IReadOnlyList<double> moments, IReadOnlyList<double> zooms, string tsvPath, Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots)
            {
                foreach (var (cam, videoPath) in camFiles)
                {
                    window.currentCamera = cam;
                    window.ghost.CameraYawRad = MainWindow.YawRad(cam);
                    window.Checks.SetMediaOk(false);
                    window.media.Source = new Uri(videoPath);
                    window.media.Play();
                    var opened = await MainWindow.WaitFor(() => window.mediaOk, TimeSpan.FromSeconds(15));
                    if (!opened)
                    {
                        Say("FAIL камера " + cam + ": видео не открылось за 15 с");
                        failures.Add("камера " + cam + ": видео не открылось за 15 с");
                        continue;
                    }

                    window.media.Pause();
                    var rows = new List<string>();
                    foreach (var t in moments)
                    {
                        var waited = await steps.SeekTourMomentAsync(t, noVideo);
                        if (waited > 750)
                        {
                            Say("кадр ждал " + waited + " мс (" + cam + ", t=" + t.ToString(inv) + ")");
                        }

                        foreach (var z in zooms)
                        {
                            rows.Add(await steps.TourZoomStepAsync(cam, t, z, source, noVideo, shots));
                        }

                        FlushLog();
                    }

                    File.AppendAllLines(tsvPath, rows);
                    var minOpaque = TourBitmapChecks.MinSceneOpaquePx(rows, MainWindow.TourTsvColumns);
                    Say("камера " + cam + ": " + moments.Count + " моментов, " + zooms.Count + " зумов, "
                        + rows.Count + " строк, sceneOpaquePx минимум " + minOpaque.ToString(inv));
                    if (minOpaque == 0)
                    {
                        failures.Add("камера " + cam + ": кадр сцены пуст");
                    }
                }
            }


            /// <summary>Режим без видео: строки по (момент, множитель) с пустым cam и пустыми
            /// столбцами рамки; сцена в запасном широком виде.</summary>
            private async Task RunNoVideoAsync(bool noVideo, string source, IReadOnlyList<double> moments, IReadOnlyList<double> zooms, string tsvPath, Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots)
            {
                var rows = new List<string>();
                foreach (var t in moments)
                {
                    var waited = await steps.SeekTourMomentAsync(t, noVideo);
                    foreach (var z in zooms)
                    {
                        rows.Add(await steps.TourZoomStepAsync(string.Empty, t, z, source, noVideo, shots));
                    }

                    FlushLog();
                }

                File.AppendAllLines(tsvPath, rows);
                Say("без видео: " + moments.Count + " моментов, " + zooms.Count + " зумов, " + rows.Count + " строк");
            }


            private void FlushLog()
            {
                if (log.Count > 0)
                {
                    File.AppendAllLines(logPath, log);
                    log.Clear();
                }
            }

            private void Say(string line)
            {
                log.Add(line);
                if (log.Count >= 4)
                {
                    FlushLog();
                }
            }
        }
    }
}
