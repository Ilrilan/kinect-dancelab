// RecordCardLoaderSecondSceneTests.cs — холсты второй сцены при чтении записи (T112a3, факт Х3):
// после загрузки карточки длины костей и сдвиг пола применены каждому холсту списка хоста
// карточки. В файл фактов загрузчика (RecordCardLoaderTests) факт не влезает в лимит 200 строк
// кода, поэтому живёт отдельным файлом (то же правило, что у факта Х2). Проверка без окна:
// каноническая фикстура во временном каталоге; читаемого свойства длины у GhostCanvas нет —
// проверка той же проекцией, что в GhostCanvasRootTests: эталонные ReferenceRootX/Y холста-зонда
// с ожидаемыми значениями против холстов заглушки; статичный вид ставится после загрузки, чтобы
// проекция считалась на применённых значениях. WPF-элементы требуют STA, факт идёт через
// StaRunner (SplitHost/SplitAttempt/SplitMedia/SplitViews/SplitGameView, как в RecordCardLoaderTests).
using System;
using System.IO;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardLoaderSecondSceneTests
    {
        private const double ProbeScalePxPerM = (520 * 0.84) / 1.9;
        private const double ProbeFloorScreenY = 520 * 0.92;
        private const double ProbeCenterScreenX = 210;

        /// <summary>Фикстура canonical.json (как в RecordTrackLoaderTests): нога 71,3 см —
        /// отличается от умолчания холста GhostLengths.FromLeg(0,8), проверка осмысленна.</summary>
        private const string CanonicalJson = @"{
  ""formatVersion"": 2,
  ""sequence"": ""s"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""frameCount"": 2,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 },
      ""root"": { ""forward"": 0.0, ""side"": 0.0, ""height"": 0.9, ""heading"": 0.0 } },
    { ""t"": 0.5,
      ""bones"": { ""uArmL"": [1,0,0], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.5, ""turn"": 0.2, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.1 },
      ""root"": { ""forward"": 1.0, ""side"": -1.0, ""height"": 0.8, ""heading"": 1.0 } }
  ]
}";

        /// <summary>Холст-зонд: реальный GhostCanvas с эталоном фикстуры, размер и статичный
        /// вид как в GhostCanvasRootTests; ожидаемые значения задаёт тест.</summary>
        private static GhostCanvas Probe(CanonicalFrame reference)
        {
            var probe = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0
            };
            probe.SetReference(reference);
            return probe;
        }

        /// <summary>Холст заглушки или свидетель: эталон и размеры те же; холсту заглушки
        /// значения придут от загрузчика, свидетель остаётся с умолчаниями.</summary>
        private static void Stage(GhostCanvas canvas, CanonicalFrame reference)
        {
            canvas.Width = 420;
            canvas.Height = 520;
            canvas.ShowLabels = false;
            canvas.ShowFloor = false;
            canvas.ShowDirectionArrow = false;
            canvas.CameraYawRad = 0;
            canvas.SetReference(reference);
        }

        private static void Pin(GhostCanvas canvas)
        {
            canvas.SetStaticView(ProbeScalePxPerM, ProbeFloorScreenY, ProbeCenterScreenX);
            canvas.Measure(new Size(420, 520));
            canvas.Arrange(new Rect(0, 0, 420, 520));
            canvas.UpdateLayout();
        }

        /// <summary>Пропорции и пол второй сцены (T109zb, T109ze-b, T112a3, факт Х3): после
        /// загрузки записи длины костей и сдвиг пола применены каждому холсту списка хоста
        /// карточки SecondSceneCanvases.</summary>
        [Fact]
        public void LoadRecord_AppliesLengthsAndGroundShift_ToEverySecondSceneCanvas()
        {
            var root = Path.Combine(Path.GetTempPath(), "record-card-loader-x3-" + Guid.NewGuid().ToString("N"));
            var dir = Path.Combine(root, "data", "derived", "trial");
            Directory.CreateDirectory(dir);
            var canonicalPath = Path.Combine(dir, "zz2.canonical.json");
            File.WriteAllText(canonicalPath, CanonicalJson);
            try
            {
                var track = CanonicalTrack.Load(canonicalPath);
                var lengths = GhostLengths.FromLeg(track.LegLengthM);
                var shift = GhostCanvas.ComputeGroundShift(track);
                Assert.NotEqual(GhostLengths.FromLeg(0.8).LegLength, lengths.LegLength, 10); // фикстура отличима от умолчания
                Assert.NotEqual(0, shift, 10); // сдвиг пола фикстуры отличим от умолчания холста (нуля)

                double probeX = 0, probeY = 0, witnessY = 0;
                var rootsX = new double[3];
                var rootsY = new double[3];
                StaRunner.Run(() =>
                {
                    var host = new SplitHost();
                    host.RepoRootValue = root;
                    var loader = new RecordCardLoader(host, new SplitView(), new SplitGameView(), () => new SplitAttempt(),
                        () => new SplitMedia(), () => new SplitViews(), seq => null);
                    var canvases = ((IRecordCardHost)host).SecondSceneCanvases; // тот же список, что читает загрузчик (T112a3)
                    var probe = Probe(track.Frames[0]);
                    foreach (var canvas in canvases)
                    {
                        Stage(canvas, track.Frames[0]);
                    }

                    // Свидетель с умолчаниями холста (те же настройки, но без длин костей и сдвига пола):
                    // отрицательный контроль, его проекция должна отличаться от проекции холстов списка.
                    var witness = new GhostCanvas();
                    Stage(witness, track.Frames[0]);

                    loader.LoadRecord("zz2");

                    probe.SetLengths(lengths); // ожидаемые длины и сдвиг — на холст-зонд
                    probe.SetGroundShift(shift);
                    Pin(probe);
                    probeX = probe.ReferenceRootX();
                    probeY = probe.ReferenceRootY();
                    Assert.False(double.IsNaN(probeX)); // эталон зонда проецируется: проверка осмысленна

                    Pin(witness);
                    witnessY = witness.ReferenceRootY();
                    Assert.False(double.IsNaN(witnessY)); // эталон свидетеля проецируется: сравнение осмысленно

                    var i = 0;
                    foreach (var canvas in canvases)
                    {
                        Pin(canvas);
                        rootsX[i] = canvas.ReferenceRootX();
                        rootsY[i] = canvas.ReferenceRootY();
                        i++;
                    }
                });

                for (var i = 0; i < 3; i++)
                {
                    Assert.Equal(probeX, rootsX[i], 6); // холст списка получил длины и сдвиг (T112a3)
                    Assert.Equal(probeY, rootsY[i], 6);
                    Assert.NotEqual(witnessY, rootsY[i], 6); // свидетель-умолчание отличим по оси Y (T112a3-b)
                }
            }
            finally
            {
                try { Directory.Delete(root, recursive: true); } catch { /* занятый файл не роняет тесты */ }
            }
        }
    }
}
