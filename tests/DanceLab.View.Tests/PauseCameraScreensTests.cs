// T111f8j: безоконные проверки подвида экранов ракурсов паузы PauseCameraScreens
// (specs/player/trial-architecture.md, T111f8 «Размеры файлов»): построение и добавление
// двух экранов в слой (Attach, поверх меню паузы), операции Open, CloseViewsToCamera,
// OpenViews, Close, связь с хозяином — действия «скрыть меню паузы», «вернуть меню»,
// «обновить таблетку», листание страниц и угловая кнопка «Ракурсы ›» (S146, S148, S149).
// Поток STA (StaRunner), окно не создаётся — как в LayoutBandTests.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид экранов ракурсов паузы (T111f8j): по факту на операцию — видимость
    /// экранов, счётчики действий хозяина, страницы и угловая кнопка.</summary>
    public class PauseCameraScreensTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в LayoutBandTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Счётчики действий хозяина: скрыть планшет меню паузы, вернуть меню,
        /// обновить таблетку «Пауза».</summary>
        private sealed class Counters
        {
            public int Hidden;
            public int Restored;
            public int PillUpdated;
        }

        /// <summary>Подвид строится и вызывается в одном STA-потоке (владение WPF): Attach
        /// в слой наложений, размер площади, состояние — девять положений, ракурс 1, один
        /// ракурс, второй 3.</summary>
        private static void Run(Action<PauseCameraScreens, Counters> body)
        {
            var counters = new Counters();
            StaRunner.Run(() =>
            {
                var screens = new PauseCameraScreens(
                    hidePauseMenu: () => counters.Hidden++,
                    restorePauseMenu: () => counters.Restored++,
                    updatePill: () => counters.PillUpdated++);
                var overlay = new Grid();
                screens.Attach(overlay);
                Assert.Equal(2, overlay.Children.Count);
                Assert.Same(screens.CameraRoot, overlay.Children[0]); // порядок прежний (T111f8j)
                Assert.Same(screens.ViewsRoot, overlay.Children[1]);
                screens.Layout(RootWidth, RootHeight);
                screens.SetState(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 1, 3);
                body(screens, counters);
            });
        }

        /// <summary>(а) После Attach и Open экран положений виден, «Ракурсы эталона» скрыт,
        /// действие «скрыть меню» звано (S148).</summary>
        [Fact]
        public void Open_ShowsCameraScreen_HidesViews_AndPauseMenu()
        {
            Run((screens, counters) =>
            {
                Assert.False(screens.CameraOpen);
                Assert.False(screens.ViewsOpen);
                screens.Open();
                Assert.True(screens.CameraOpen);
                Assert.False(screens.ViewsOpen);
                Assert.Equal(1, counters.Hidden);
            });
        }

        /// <summary>(б) OpenViews — наоборот: «Ракурсы эталона» открыт, экран положений скрыт
        /// (S146).</summary>
        [Fact]
        public void OpenViews_ShowsViewsScreen_HidesCamera()
        {
            Run((screens, counters) =>
            {
                screens.OpenViews();
                Assert.False(screens.CameraOpen);
                Assert.True(screens.ViewsOpen);
            });
        }

        /// <summary>(в) CloseViewsToCamera возвращает экран положений (S146).</summary>
        [Fact]
        public void CloseViewsToCamera_ReturnsCameraScreen()
        {
            Run((screens, counters) =>
            {
                screens.Open();
                screens.OpenViews();
                screens.CloseViewsToCamera();
                Assert.True(screens.CameraOpen);
                Assert.False(screens.ViewsOpen);
            });
        }

        /// <summary>(г) Close зовёт действие «вернуть меню» и обновление таблетки (S148).</summary>
        [Fact]
        public void Close_RestoresPauseMenu_AndUpdatesPill()
        {
            Run((screens, counters) =>
            {
                screens.Close();
                Assert.False(screens.CameraOpen);
                Assert.False(screens.ViewsOpen);
                Assert.Equal(1, counters.Restored);
                Assert.Equal(1, counters.PillUpdated);
            });
        }

        /// <summary>(д) Девять положений — две страницы; TurnPage(1) даёт вторую страницу
        /// и угловую кнопку «Ракурсы ›»; за границей страница не меняется (S146, T110y2).</summary>
        [Fact]
        public void NinePositions_TwoPages_TurnForward_SecondPageWithCornerButton()
        {
            Run((screens, counters) =>
            {
                Assert.Equal(2, screens.PagesCount());
                Assert.Equal(0, screens.Page);
                screens.TurnPage(1);
                Assert.Equal(1, screens.Page);
                var corner = Assert.IsType<Button>(screens.CornerButton);
                var label = Assert.IsType<TextBlock>(corner.Content);
                Assert.Equal("Ракурсы ›", label.Text);
                screens.TurnPage(1);
                Assert.Equal(1, screens.Page);
            });
        }
    }
}
