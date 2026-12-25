// T111f8sl7: проверка видимости панелей полной настройки по шагу (SceneSetupStepPanels,
// тело ApplySceneSetupStepVisuals, вынесено из PreGameChrome.SceneSetup.cs): пара
// «макет + колонка» скрыта на показах и месте, панель места видна только на месте,
// инструкция «Точность низка» только на своём шаге, рамка макета только на диагонали.
// Без окна, WPF-элементы в STA-потоке.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Панели полной настройки по шагам (T110s2, T110af3a, T111f8sl7).</summary>
    public class SceneSetupStepPanelsTests
    {
        private static (StackPanel pair, StackPanel place, StackPanel low, Border frame) MakePanels()
        {
            return (new StackPanel(), new StackPanel(), new StackPanel(), new Border());
        }

        /// <summary>Диагональ: макет с колонкой текста (рамка видна), места и инструкции нет.</summary>
        [Fact]
        public void Apply_Diagonal_ShowsPairAndFrame()
        {
            StaRunner.Run(() =>
            {
                var panels = MakePanels();
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.Diagonal);
                Assert.Equal(Visibility.Visible, panels.pair.Visibility);
                Assert.Equal(Visibility.Visible, panels.frame.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.place.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.low.Visibility);
            });
        }

        /// <summary>Показы: пара скрыта — макет не рисуется, тексты в верхней полосе (S112).</summary>
        [Fact]
        public void Apply_Points_HidesPairAndFrame()
        {
            StaRunner.Run(() =>
            {
                var panels = MakePanels();
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.Points);
                Assert.Equal(Visibility.Collapsed, panels.pair.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.frame.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.place.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.low.Visibility);
            });
        }

        /// <summary>Место: панель шага места вместо пары (S128, T110af3a).</summary>
        [Fact]
        public void Apply_Place_ShowsPlacePanelOnly()
        {
            StaRunner.Run(() =>
            {
                var panels = MakePanels();
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.Place);
                Assert.Equal(Visibility.Collapsed, panels.pair.Visibility);
                Assert.Equal(Visibility.Visible, panels.place.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.frame.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.low.Visibility);
            });
        }

        /// <summary>«Точность низка»: инструкция видна, колонка текста (пара) видна без
        /// рамки макета, панель места нет (S130, T110af3a).</summary>
        [Fact]
        public void Apply_AccuracyLow_ShowsLowInstructions()
        {
            StaRunner.Run(() =>
            {
                var panels = MakePanels();
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.AccuracyLow);
                Assert.Equal(Visibility.Visible, panels.pair.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.place.Visibility);
                Assert.Equal(Visibility.Visible, panels.low.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.frame.Visibility);
            });
        }

        /// <summary>Готовность и итог: колонка текста без макета (S112, S126).</summary>
        [Fact]
        public void Apply_ReadyAndDone_ShowsPairWithoutFrame()
        {
            StaRunner.Run(() =>
            {
                var panels = MakePanels();
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.Ready);
                Assert.Equal(Visibility.Visible, panels.pair.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.frame.Visibility);
                SceneSetupStepPanels.Apply(panels.pair, panels.place, panels.low, panels.frame,
                    PreGameChrome.SceneSetupStep.Done);
                Assert.Equal(Visibility.Visible, panels.pair.Visibility);
                Assert.Equal(Visibility.Collapsed, panels.frame.Visibility);
            });
        }
    }
}
