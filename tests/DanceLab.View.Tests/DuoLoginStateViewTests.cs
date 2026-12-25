// DuoLoginStateViewTests.cs — безоконные факты состояния входа вдвоём и его показа
// (T111f8lg1): включение входа вдвоём ставит режим вдвоём и открывает панель мест;
// повторный вызов с тем же значением ничего не меняет; SetRitualDuo пишет строки мест;
// выключение входа вдвоём очищает строки мест и снимает режим. Тип зовут переходниками
// окна с прежними именами; экран строится в потоке STA без окна, как в LoginDuoAnswerTests.
using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка DuoLoginStateView через держателя (T111f8lg1, «Безоконные тесты»):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// как в LoginDuoAnswerTests; факты по поведению группы «вход вдвоём».
    /// </summary>
    public class DuoLoginStateViewTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой
        /// площади (PlayArea.Layout, как окно и LoginDuoAnswerTests), в площади chrome.Root;
        /// экран показан до подачи. Замер выполняется в том же STA-потоке.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                window.Measure(new Size(RootWidth, RootHeight));
                window.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                window.UpdateLayout();
                measure(chrome);
                GC.KeepAlive(chromeRoot);
            });
        }

        /// <summary>(1) Включение входа вдвоём на экране входа ставит режим вдвоём
        /// и открывает панель мест (trial-duel, раздел 4, T107c).</summary>
        [Fact]
        public void SetLoginDuo_On_SetsDuoModeAndShowsPanel()
        {
            BuildLogin(chrome => chrome.SetLoginDuo(true), chrome =>
            {
                Assert.True(chrome.LoginDuoMode); // режим вдвоём
                var rows = LoginScreenProbe.DuoRowsBounds(chrome); // панель мест показана и размечена
                Assert.True(rows.Width > 0 && rows.Height > 0);
                Assert.NotNull(chrome.LoginDuoLeftSoloButton); // «Войти одному» левого места доступна
            });
        }

        /// <summary>(2) Повторный вызов SetLoginDuo с тем же значением ничего не меняет:
        /// режим тот же, строки мест пусты, границы панели прежние.</summary>
        [Fact]
        public void SetLoginDuo_Twice_NothingChanges()
        {
            BuildLogin(chrome => chrome.SetLoginDuo(true), chrome =>
            {
                var before = LoginScreenProbe.DuoRowsBounds(chrome);
                chrome.SetLoginDuo(true); // повторный вызов с тем же значением
                Assert.True(chrome.LoginDuoMode); // режим не сменился
                Assert.Equal(string.Empty, chrome.LoginDuoLeftLine); // строки мест пусты
                Assert.Equal(string.Empty, chrome.LoginDuoRightLine);
                Assert.Equal(before, LoginScreenProbe.DuoRowsBounds(chrome)); // панель не перестраивалась
            });
        }

        /// <summary>(3) SetRitualDuo пишет строки мест в тексты строк «Слева» и «Справа»
        /// блока состояния входа вдвоём (trial-duel, раздел 4, T107c).</summary>
        [Fact]
        public void SetRitualDuo_WritesSideLines()
        {
            BuildLogin(chrome =>
            {
                chrome.SetLoginDuo(true);
                chrome.SetRitualDuo("Эталон ведёт", "Повторяйте за призраком", "Слева: Аня", 0.5,
                    PreGameChrome.DuoSlotButtons.Confirm, "Справа: Боря", 0.25,
                    PreGameChrome.DuoSlotButtons.Solo, false);
            }, chrome =>
            {
                Assert.Equal("Слева: Аня", chrome.LoginDuoLeftLine); // строка «Слева»
                Assert.Equal("Справа: Боря", chrome.LoginDuoRightLine); // строка «Справа»
                Assert.Equal("Повторяйте за призраком", chrome.LoginNoteText); // пояснение блока
            });
        }

        /// <summary>(4) Выключение входа вдвоём очищает строки мест, снимает режим
        /// и прячет панель мест (trial-duel, раздел 4, T107c).</summary>
        [Fact]
        public void SetLoginDuo_Off_ClearsLinesAndMode()
        {
            BuildLogin(chrome =>
            {
                chrome.SetLoginDuo(true);
                chrome.SetRitualDuo("Эталон ведёт", "Повторяйте за призраком", "Слева: Аня", 0.5,
                    PreGameChrome.DuoSlotButtons.Confirm, "Справа: Боря", 0.25,
                    PreGameChrome.DuoSlotButtons.Solo, false);
                chrome.SetLoginDuo(false);
            }, chrome =>
            {
                Assert.False(chrome.LoginDuoMode); // режим снят
                Assert.Equal(string.Empty, chrome.LoginDuoLeftLine); // строки мест очищены
                Assert.Equal(string.Empty, chrome.LoginDuoRightLine);
                Assert.True(LoginScreenProbe.DuoRowsBounds(chrome).Width == 0); // панель мест скрыта
                Assert.Null(chrome.LoginDuoLeftSoloButton); // «Войти одному» недоступна
            });
        }
    }
}
