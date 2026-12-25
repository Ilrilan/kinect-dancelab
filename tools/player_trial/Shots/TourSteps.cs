// Shots/TourSteps.cs — шаги тура ракурсов: список камер с файлами видео, перемотка
// момента, снимок (камера, момент, множитель), листы «девяти ракурсов» (T111f8sl35,
// нарезка Shots/GameShots.cs, S34, specs/player/trial-architecture.md). Код перенесён
// слово в слово из Shots/GameShots.cs: обращение к членам окна — через window
// (вложенный класс, как ClockForward в MainWindow.Card.cs); поведение не меняется.
// Строки лога тура приходят параметром say (журнал ведёт TourRunner), инвариантная
// культура — параметром inv.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using DanceLab.View;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        /// <summary>Шаги тура ракурсов (S34, T111f8sl35): список камер с файлами видео,
        /// перемотка на момент с ожиданием смены кадра, шаг на (камера, момент, множитель)
        /// после перемотки, листы «девяти ракурсов» после обхода всех камер.</summary>
        internal sealed class TourSteps
        {
            private readonly MainWindow window;

            public TourSteps(MainWindow window)
            {
                this.window = window;
            }


            /// <summary>Камеры с файлами видео: имя track.Video с заменённым кодом камеры
            /// (как в SwitchAngle); у камеры без файла — строка WARN в лог тура (say).</summary>
            public List<(string Cam, string VideoPath)> BuildCameraFiles(Action<string> say, CultureInfo inv)
            {
                var camFiles = new List<(string Cam, string VideoPath)>();
                var videoName = window.track!.Video;
                if (videoName != null && Regex.IsMatch(videoName, "c\\d\\d"))
                {
                    for (var i = 1; i <= 9; i++)
                    {
                        var cam = "c" + i.ToString("00", inv);
                        var name = BuildCameraVideoName(videoName, cam);
                        var path = window.FindVideo(name);
                        if (path == null)
                        {
                            say("WARN камера " + cam + ": нет файла видео");
                            continue;
                        }

                        camFiles.Add((cam, path));
                    }
                }
                else
                {
                    for (var i = 1; i <= 9; i++)
                    {
                        say("WARN камера c" + i.ToString("00", inv) + ": нет файла видео");
                    }
                }

                return camFiles;
            }


            /// <summary>Имя файла видео камеры: код камеры cNN в имени track.Video заменяется
            /// на новый (как в SwitchAngle). Чистая функция (T111f8sl35): факты в
            /// tests/DanceLab.View.Tests/TourStepsTests.cs.</summary>
            internal static string BuildCameraVideoName(string videoName, string cam)
            {
                var camMatch = Regex.Match(videoName, "c\\d\\d");
                return videoName.Remove(camMatch.Index, camMatch.Length).Insert(camMatch.Index, cam);
            }


            /// <summary>Перемотка тура (S34) на момент с ожиданием смены кадра видео: после перемотки
            /// тур ждёт смены кадра видео (S34, с 2026-12-14: тур run3 снял в одном ракурсе кадр
            /// предыдущего момента), снимки панели каждые 250 мс, не дольше 2000 мс, продолжать после
            /// первого отличного снимка. Возвращает, сколько миллисекунд ждали после перемотки
            /// (0 без видео). Вызывается один раз на (камера, момент); зумы момента обходятся
            /// без повторной перемотки.</summary>
            public async Task<int> SeekTourMomentAsync(double t, bool noVideo)
            {
                if (noVideo)
                {
                    return 0;
                }

                var before = TourBitmapChecks.CaptureElement(window.videoPanel);
                var beforeHash = before == null ? 0 : TourBitmapChecks.ImageHash(before);

                var sw = System.Diagnostics.Stopwatch.StartNew();
                window.media.Position = TimeSpan.FromSeconds(t);
                while (sw.ElapsedMilliseconds < 2000)
                {
                    await Task.Delay(250);
                    var now = TourBitmapChecks.CaptureElement(window.videoPanel);
                    if (now != null && TourBitmapChecks.ImageHash(now) != beforeHash)
                    {
                        break; // кадр сменился
                    }
                }

                return (int)sw.ElapsedMilliseconds;
            }


            /// <summary>Шаг тура на (камера, момент, множитель) после перемотки момента: множитель
            /// слайдера, прогон сглаживания (свежий FrameFollower, сброс кадра сцены, 90 тиков
            /// по 1/30 с от t−3 с), HUD и компоновка, снимки панелей видео и сцены в shots, строка отчёта.</summary>
            public async Task<string> TourZoomStepAsync(string cam, double t, double z, string source, bool noVideo, Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots)
            {
                var inv = CultureInfo.InvariantCulture;

                window.zoomSlider.Value = z;

                // прогон сглаживания: свежий следящий кадр, сброс кадра сцены, тики от t−3 с до t
                window.follower = new FrameFollower(window.camTracks);
                window.ghost.ResetFrame();
                var last = (Zoom: 1.0, PanX: 0.0, PanY: 0.0, Box: default(ScreenBox));
                for (var k = 0; k <= 89; k++)
                {
                    var tt = Math.Max(0, t - 3.0 + k / 30.0);
                    last = window.StepVideoFrame(tt);
                    window.ghost.SetReference(window.track!.Sample(tt));
                }

                window.UpdateHud(t);
                window.UpdateLayout();

                // GhostCanvas не успевает отрисоваться до снимка: ожидание диспетчера не
                // гарантирует проход отрисовки окна (WPF рендерит по своему таймеру) —
                // ждём несколько кадров отрисовки (250 мс при 60 Гц)
                window.ghost.InvalidateVisual();
                await Task.Delay(250);

                var videoShot = TourBitmapChecks.CaptureElement(window.videoPanel);
                var sceneShot = TourBitmapChecks.CaptureElement(window.ghostPanel)!;

                // число непрозрачных пикселей кадра сцены (альфа > 0): 0 — призрак и HUD не отрисовались
                var sceneOpaquePx = TourBitmapChecks.CountOpaquePixels(sceneShot);
                if (!shots.TryGetValue((t, z), out var cells))
                {
                    cells = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>();
                    shots[(t, z)] = cells;
                }

                if (noVideo)
                {
                    // одна сцена на (момент, множитель) — в листе идёт в ячейки всех девяти камер
                    for (var i = 1; i <= 9; i++)
                    {
                        cells.Add(("c" + i.ToString("00", inv), null, sceneShot));
                    }
                }
                else
                {
                    cells.Add((cam, videoShot, sceneShot));
                }

                return TourTsvRow.BuildTourRow(cam, t, z, source, last, inv, sceneOpaquePx, window.follower, window.media, window.videoPanel, window.videoOk, window.mediaOk, window.camTracks, window.ghost, window.ghostPanel, window.opts.Seq);
            }


            /// <summary>Листы после обхода всех камер: сетка 3 на 3 по камерам
            /// на каждый (момент, множитель).</summary>
            public void SaveSheets(string seqDir, string source, IReadOnlyList<double> moments, IReadOnlyList<double> zooms, Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots, CultureInfo inv)
            {
                foreach (var t in moments)
                {
                    foreach (var z in zooms)
                    {
                        if (shots.TryGetValue((t, z), out var cells) && cells.Count > 0)
                        {
                            TourSheetWriter.SaveTourSheet(seqDir, window.opts.Seq, source, t, z, cells, inv);
                        }
                    }
                }
            }
        }
    }
}
