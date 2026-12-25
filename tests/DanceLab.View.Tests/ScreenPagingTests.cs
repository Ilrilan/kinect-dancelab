// Тесты сущности ScreenPaging (T111f8pgn1): листание страниц экранов до игры —
// есть ли листаемый список на экране, границы листания вперёд и назад, переворот
// только своего экрана и сброс страниц при показе экрана через поверхность окна.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Листание страниц экранов до игры (T111f8pgn1): окна без WPF, состояние
    /// окна подменяет заглушка IScreenPagingHost.</summary>
    public class ScreenPagingTests
    {
        /// <summary>Заглушка окна: экран, счётчики страниц, числа страниц, журнал переворотов.</summary>
        private sealed class StubHost : IScreenPagingHost
        {
            public PreGameScreen Screen;
            public PreGameScreen CurrentScreen => Screen;
            public int StylesPage { get; set; }
            public int RecordsPage { get; set; }
            public int ProfilesPage { get; set; }
            public int CameraPage { get; set; }
            public int HistoryPage { get; set; }
            public int NextUpPage { get; set; }
            public int StylesPagesCount = 1;
            public int CameraPagesCount = 1;
            public int ProfilesPagesCount = 1;
            public int RecordsPagesCount = 1;
            public int HistoryCountValue;
            public int RecommendationsCountValue = 0;
            public int ListRowsPerPage => 5;
            public readonly List<string> Turns = new List<string>();
            public int CountStylesPages() => StylesPagesCount;
            public int CountCameraPages() => CameraPagesCount;
            public int CountProfilesPages() => ProfilesPagesCount;
            public int PageCount() => RecordsPagesCount;
            public int HistoryCount => HistoryCountValue;
            public int RecommendationsCount => RecommendationsCountValue;
            public void TurnStylesPage(int delta) => Turns.Add("styles " + delta);
            public void TurnRecordsPage(int delta) => Turns.Add("records " + delta);
            public void TurnProfilesPage(int delta) => Turns.Add("profiles " + delta);
            public void TurnCameraPage(int delta) => Turns.Add("camera " + delta);
            public void TurnHistoryPage(int delta) => Turns.Add("history " + delta);
            public void TurnNextUpPage(int delta) => Turns.Add("nextUp " + delta);
        }

        private static readonly PreGameScreen[] ListedScreens =
        {
            PreGameScreen.Styles, PreGameScreen.Camera, PreGameScreen.Profiles,
            PreGameScreen.Records, PreGameScreen.History, PreGameScreen.NextUp,
        };

        /// <summary>Страница счётчика экрана: по экрану возвращает поле заглушки.</summary>
        private static int Page(StubHost h, PreGameScreen screen)
        {
            return screen switch
            {
                PreGameScreen.Styles => h.StylesPage,
                PreGameScreen.Records => h.RecordsPage,
                PreGameScreen.Profiles => h.ProfilesPage,
                PreGameScreen.Camera => h.CameraPage,
                PreGameScreen.History => h.HistoryPage,
                PreGameScreen.NextUp => h.NextUpPage,
                _ => -1,
            };
        }

        private static void SetPage(StubHost h, PreGameScreen screen, int value)
        {
            switch (screen)
            {
                case PreGameScreen.Styles: h.StylesPage = value; break;
                case PreGameScreen.Records: h.RecordsPage = value; break;
                case PreGameScreen.Profiles: h.ProfilesPage = value; break;
                case PreGameScreen.Camera: h.CameraPage = value; break;
                case PreGameScreen.History: h.HistoryPage = value; break;
                case PreGameScreen.NextUp: h.NextUpPage = value; break;
            }
        }

        /// <summary>HasPages (T110y2, S149; T110y3a): истинно на шести листаемых экранах
        /// и ложно на нелистаемых (меню, вход, карточка записи, настройки, обучение).</summary>
        [Fact]
        public void HasPages_TrueOnSixListedScreens_FalseOnOthers()
        {
            var h = new StubHost();
            foreach (var screen in ListedScreens)
            {
                h.Screen = screen;
                Assert.True(new ScreenPaging(h).HasPages, screen.ToString());
            }

            foreach (var screen in new[]
            {
                PreGameScreen.Menu, PreGameScreen.Login, PreGameScreen.Record,
                PreGameScreen.Settings, PreGameScreen.Tutorial,
            })
            {
                h.Screen = screen;
                Assert.False(new ScreenPaging(h).HasPages, screen.ToString());
            }
        }

        /// <summary>CanTurnForward (T110y2, S149; T110y3a): на последней странице ложь,
        /// до неё истина (у «Записей» по числу страниц карточек, у «Истории» по числу
        /// записей и рядов на странице).</summary>
        [Fact]
        public void CanTurnForward_FalseOnLastPage_TrueBeforeIt()
        {
            var h = new StubHost { Screen = PreGameScreen.Records, RecordsPagesCount = 3 };
            var paging = new ScreenPaging(h);
            h.RecordsPage = 2;
            Assert.False(paging.CanTurnForward);
            h.RecordsPage = 1;
            Assert.True(paging.CanTurnForward);

            h.Screen = PreGameScreen.History;
            h.HistoryCountValue = 11; // три страницы по пять рядов (ListRowsPerPage 5)
            h.HistoryPage = 2;
            Assert.False(paging.CanTurnForward);
            h.HistoryPage = 1;
            Assert.True(paging.CanTurnForward);
        }

        /// <summary>CanTurnForward на нелистаемом экране всегда ложь (T110y2, S149).</summary>
        [Fact]
        public void CanTurnForward_FalseOnScreenWithoutList()
        {
            var h = new StubHost { Screen = PreGameScreen.Menu };
            Assert.False(new ScreenPaging(h).CanTurnForward);
        }

        /// <summary>CanTurnBackward (T110y2, S149; T110y3a): на первой странице ложь на всех
        /// шести листаемых экранах, после переворота истина.</summary>
        [Fact]
        public void CanTurnBackward_FalseOnFirstPage_TrueAfterIt()
        {
            foreach (var screen in ListedScreens)
            {
                var h = new StubHost { Screen = screen };
                var paging = new ScreenPaging(h);
                Assert.False(paging.CanTurnBackward, screen.ToString());
                SetPage(h, screen, 1);
                Assert.True(paging.CanTurnBackward, screen.ToString());
            }
        }

        /// <summary>TurnPage (T110y2, S149; T110y3a): переворот уходит списку своего экрана
        /// с прежним шагом.</summary>
        [Fact]
        public void TurnPage_TurnsOwnScreenList()
        {
            var h = new StubHost { Screen = PreGameScreen.Styles };
            var paging = new ScreenPaging(h);
            paging.TurnPage(1);
            h.Screen = PreGameScreen.Camera;
            paging.TurnPage(-1);
            Assert.Equal(new[] { "styles 1", "camera -1" }, h.Turns);
        }

        /// <summary>TurnPage на нелистаемом экране никого не зовёт (T110y2, S149).</summary>
        [Fact]
        public void TurnPage_DoesNothingOnScreenWithoutList()
        {
            var h = new StubHost { Screen = PreGameScreen.Menu };
            new ScreenPaging(h).TurnPage(1);
            Assert.Empty(h.Turns);
        }

        /// <summary>ResetOnShow (S142, контракт «Листание»): вход на листаемый экран
        /// обнуляет его страницу и не трогает страницы остальных экранов.</summary>
        [Fact]
        public void ResetOnShow_ZeroesShownScreenPage_KeepsOthers()
        {
            var h = new StubHost();
            foreach (var screen in ListedScreens)
            {
                SetPage(h, screen, 3);
            }

            var paging = new ScreenPaging(h);
            paging.ResetOnShow(PreGameScreen.Styles);
            Assert.Equal(0, h.StylesPage);
            Assert.Equal(3, h.RecordsPage);
            Assert.Equal(3, h.ProfilesPage);
            Assert.Equal(3, h.CameraPage);
            Assert.Equal(3, h.HistoryPage);
            Assert.Equal(3, h.NextUpPage);

            paging.ResetOnShow(PreGameScreen.NextUp);
            Assert.Equal(0, h.NextUpPage);
            Assert.Equal(3, h.RecordsPage);
        }

        /// <summary>ResetOnShow нелистаемого экрана страницы не меняет (S142).</summary>
        [Fact]
        public void ResetOnShow_KeepsPagesOnScreenWithoutList()
        {
            var h = new StubHost();
            foreach (var screen in ListedScreens)
            {
                SetPage(h, screen, 2);
            }

            new ScreenPaging(h).ResetOnShow(PreGameScreen.Menu);
            foreach (var screen in ListedScreens)
            {
                Assert.Equal(2, Page(h, screen));
            }
        }
    }
}
