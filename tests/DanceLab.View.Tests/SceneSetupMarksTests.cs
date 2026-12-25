// T111f8pgs2: проверка типа SceneSetupMarks (вынесен из PreGameChrome.SceneSetup.cs):
// выбор точки меняет номер и доли с зажимом номера, удержание меняет долю кольца
// с зажимом 0..1, метрики площади запоминают размеры и уходят от нулевой площади.
// Без окна, WPF-элементы в STA-потоке.

using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Метки точек шага показов (T111f8pgs2): состояние группы (номер точки,
    /// доли, доля кольца, размеры площади) и пересчёт от игровой площади.</summary>
    public class SceneSetupMarksTests
    {
        /// <summary>Точки калибровки в долях площади (S112, T110s2) — те же числа, что
        /// у PreGameChrome.SceneSetupTargetFractions.</summary>
        private static readonly (double U, double V)[] Fractions =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private static T Field<T>(SceneSetupMarks marks, string name) =>
            (T)typeof(SceneSetupMarks).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(marks)!;

        private static SceneSetupMarks MakeMarks()
        {
            var dots = new Ellipse[5];
            for (var i = 0; i < dots.Length; i++)
            {
                dots[i] = new Ellipse { Width = 24, Height = 24 };
            }

            return new SceneSetupMarks(
                dots, new Ellipse { Width = 48, Height = 48 }, new Path(), new Canvas(), Fractions,
                new RootGrid(), new Canvas(), new Border(), new StackPanel(),
                new TextBlock(), new TextBlock(), new TextBlock(), new TextBlock(), new TextBlock(),
                new TextBlock(), new TextBlock(),
                new[] { new TextBlock(), new TextBlock(), new TextBlock() }, new StackPanel());
        }

        /// <summary>Выбор точки меняет номер и доли площади по порядку Fractions (S112, T110s2).</summary>
        [Fact]
        public void SetSceneSetupPoint_ChangesIndexAndFractions()
        {
            StaRunner.Run(() =>
            {
                var marks = MakeMarks();
                marks.SetSceneSetupPoint(2);
                Assert.Equal(2, Field<int>(marks, "sceneSetupPointIndex"));
                Assert.Equal(Fractions[2].U, Field<double>(marks, "sceneSetupPointU"), 6);
                Assert.Equal(Fractions[2].V, Field<double>(marks, "sceneSetupPointV"), 6);
            });
        }

        /// <summary>Номер точки зажат в 0..count-1 (S112, T110s2).</summary>
        [Fact]
        public void SetSceneSetupPoint_ClampsIndex()
        {
            StaRunner.Run(() =>
            {
                var marks = MakeMarks();
                marks.SetSceneSetupPoint(9);
                Assert.Equal(Fractions.Length - 1, Field<int>(marks, "sceneSetupPointIndex"));
                marks.SetSceneSetupPoint(-3);
                Assert.Equal(0, Field<int>(marks, "sceneSetupPointIndex"));
            });
        }

        /// <summary>Удержание меняет долю кольца с зажимом в 0..1 (T110ae2).</summary>
        [Fact]
        public void SetSceneSetupHold_ClampsProgress()
        {
            StaRunner.Run(() =>
            {
                var marks = MakeMarks();
                marks.SetSceneSetupHold(1.7);
                Assert.Equal(1.0, Field<double>(marks, "sceneSetupRingProgress"), 6);
                marks.SetSceneSetupHold(-0.5);
                Assert.Equal(0.0, Field<double>(marks, "sceneSetupRingProgress"), 6);
                marks.SetSceneSetupHold(0.4);
                Assert.Equal(0.4, Field<double>(marks, "sceneSetupRingProgress"), 6);
            });
        }

        /// <summary>Метрики площади запоминают размеры игровой площади (S112, T110s2).</summary>
        [Fact]
        public void UpdateSceneSetupMetrics_RemembersAreaSize()
        {
            StaRunner.Run(() =>
            {
                var marks = MakeMarks();
                var root = (RootGrid)typeof(SceneSetupMarks)
                    .GetField("root", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(marks)!;
                root.Measure(new Size(800, 500));
                root.Arrange(new Rect(0, 0, 800, 500));
                marks.UpdateSceneSetupMetrics();
                Assert.Equal(800.0, Field<double>(marks, "sceneSetupAreaWidth"), 6);
                Assert.Equal(500.0, Field<double>(marks, "sceneSetupAreaHeight"), 6);
            });
        }

        /// <summary>Площадь ещё не sized — размеры не запоминаются.</summary>
        [Fact]
        public void UpdateSceneSetupMetrics_SkipsWhileAreaUnsized()
        {
            StaRunner.Run(() =>
            {
                var marks = MakeMarks();
                marks.UpdateSceneSetupMetrics();
                Assert.Equal(0.0, Field<double>(marks, "sceneSetupAreaWidth"), 6);
                Assert.Equal(0.0, Field<double>(marks, "sceneSetupAreaHeight"), 6);
            });
        }
    }
}
