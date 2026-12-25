// Regression/MusicRegression.cs — автоматическая проверка музыки и скорости звука (RunMusicRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
// Сценарий нарезан на сегменты (T111f8sr): MusicPlaybackRegression (носитель), MusicStageHalfRegression
// (подготовленный звук ступеней 0.5 и 2), MusicSpeedGuardRegression (защита часов «Сначала»,
// ползунок 0.7, ступень 1) и MusicShortWavRegression (музыка короче движения); остаток
// ведёт журнал проверок RegressionChecks и порядок сегментов.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий музыки записи без видео (specs/player/trial-sound.md, раздел 6, T91,
        /// --regress music), один запуск окна: носитель открылся (событие открытия) → есть звук и нет
        /// изображения → часы трека идут от носителя (расхождение не больше 0.05 с, время растёт) →
        /// призрак идёт (кадр эталона по времени трека меняется) → пауза держит позицию 0.5 с →
        /// продолжение с того же места → скорость 0.5 замедляет (прирост 0.5 с за 1 с, допуск 0.15) →
        /// перемотка времени к концу эталона завершает запись (итог показан, музыка на паузе).
        /// Каждый шаг пишет в лог data/preview/trial-regress-music.log время трека и позицию носителя;
        /// клавиши идут по реальному пути обработки окна (RaiseEvent PreviewKeyDown), слайдер —
        /// программно. Выход: окно закрывается, вердикт — в логе и статусе.
        /// </summary>
        internal async Task RunMusicRegression() // internal: WindowStartup (T111f8st4)
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-music.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var checks = new RegressionChecks(log, journal);
            var failures = checks.Failures;
            void Say(string line) => checks.Say(line);
            void Assert(bool ok, string name, string detail) => checks.Assert(ok, name, detail);

            Say("regress music: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                if (track == null)
                {
                    throw new InvalidOperationException("эталон не загружен (track=null)");
                }

                var playback = new MusicPlaybackRegression(this, checks, inv);
                await playback.Run();

                // 10+: подготовленный звук игровых ступеней (specs/player/trial-sound.md, раздел 6,
                // T106b): на ступени 0.5 звучит файл вариантов 0.5/mLO1.wav, носитель
                // беззвучен и идёт со скоростью ступени, второй элемент следует за временем трека
                // (S9); пауза, продолжение и «Сначала» действуют на оба; на ступени 2 — файл
                // 2/mLO1.wav; на отладочном ползунке 0.7 и на ступени 1 второй закрыт, носитель
                // звучит. Позиция v файла вариантов ступени s содержит исходник в точке v·s
                // (вариант растянут 1/s и играет со скоростью 1), поэтому следование — это
                // v = t/s; эквивалентная проверка S9: |v·s − t| ≤ 0,1 с. Файлы готовит
                // music_speed.py (render --only mLO1,mLO5)
                var v05Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "0.5", "mLO1.wav");
                var v2Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "2", "mLO1.wav");
                var variantsReady = File.Exists(v05Path) && File.Exists(v2Path);
                Assert(variantsReady, "файл вариантов готов",
                    variantsReady
                        ? "0.5/mLO1.wav и 2/mLO1.wav на месте"
                        : "нет data/derived/music-speed/{0.5,2}/mLO1.wav; подготовка из корня репозитория: "
                          + "PYTHONIOENCODING=utf-8 tools/aist_import/.venv/Scripts/python.exe tools/aist_import/music_speed.py render --only mLO1,mLO5 --jobs 4");
                if (variantsReady)
                {
                    var stageHalf = new MusicStageHalfRegression(this, checks, inv);
                    await stageHalf.Run(v05Path, v2Path);
                    var speedGuard = new MusicSpeedGuardRegression(this, checks, inv);
                    await speedGuard.Run();
                }

                // 9: музыка короче движения (S4, T98c, specs/player/trial-sound.md, раздел 6, девятая
                // проверка): регрессия готовит data/preview/music-short.wav (первые 3 секунды пьесы
                // записи) и открывает носитель заново с этим файлом; после конца файла итог не показан,
                // время трека переросло длину файла и растёт, призрак идёт; итог не показан, пока время
                // трека меньше времени последнего кадра эталона; пауза остановила часы трека,
                // продолжение пустило. Один Assert на все шаги (девять проверок у регрессии);
                // проход занимает около 6 с, лимит 10 с
                var shortWav = new MusicShortWavRegression(this, checks, inv);
                await shortWav.Run();
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс music: PASS."
                : "Регресс music: FAIL — " + failures[0]);
            Close();
        }


        /// <summary>
        /// Тестовый WAV укороченной музыки (T98c, specs/player/trial-sound.md, раздел 6): из исходного
        /// файла пьесы блок RIFF «fmt » копируется целиком, из блока «data» берутся первые seconds
        /// секунд (кратно blockAlign), размеры блоков пересчитываются; прочие блоки (LIST, fact) не
        /// переносятся — для несжатого WAV достаточны fmt и data. Собрано — true; исходник не RIFF/WAVE
        /// или ошибка записи — false, тогда проверка 9 фиксирует несостоявшуюся подготовку файла.
        /// </summary>
        internal static bool TryWriteShortWav(string sourcePath, string targetPath, double seconds) // internal: Regression/MusicShortWavRegression.cs (T111f8sr)
        {
            try
            {
                var bytes = File.ReadAllBytes(sourcePath);
                if (bytes.Length < 12
                    || System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                    || System.Text.Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
                {
                    return false;
                }

                byte[]? fmt = null;
                byte[]? data = null;
                var offset = 12;
                while (offset + 8 <= bytes.Length && (fmt == null || data == null))
                {
                    var id = System.Text.Encoding.ASCII.GetString(bytes, offset, 4);
                    var size = BitConverter.ToInt32(bytes, offset + 4);
                    if (size < 0 || offset + 8 + size > bytes.Length)
                    {
                        return false;
                    }

                    if (id == "fmt ")
                    {
                        fmt = new byte[size];
                        Array.Copy(bytes, offset + 8, fmt, 0, size);
                    }
                    else if (id == "data")
                    {
                        data = new byte[size];
                        Array.Copy(bytes, offset + 8, data, 0, size);
                    }

                    offset += 8 + size + (size & 1); // блоки выровнены по слову
                }

                if (fmt == null || data == null || fmt.Length < 16)
                {
                    return false;
                }

                var byteRate = BitConverter.ToInt32(fmt, 8);    // байт за секунду
                var blockAlign = BitConverter.ToInt16(fmt, 12); // один кадр всех каналов
                if (byteRate <= 0 || blockAlign <= 0)
                {
                    return false;
                }

                var take = (int)Math.Min((long)byteRate * (long)seconds, data.Length);
                take -= take % blockAlign; // не резать кадр посередине
                if (take <= 0)
                {
                    return false;
                }

                using var writer = new BinaryWriter(new FileStream(targetPath, FileMode.Create, FileAccess.Write));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(4 + 8 + fmt.Length + (fmt.Length & 1) + 8 + take + (take & 1));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                writer.Write(fmt.Length);
                writer.Write(fmt);
                if ((fmt.Length & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(take);
                writer.Write(data, 0, take);
                if ((take & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
