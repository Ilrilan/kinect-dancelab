// LoginScreenProbeTests.cs — безоконные факты статического типа средств проверок раскладки
// входа LoginScreenProbe (T111f8lg3): число колонок экрана входа равно трём; холсты панелей —
// те же объекты, что у подвида сцены входа; границы экрана до разметки пустые, после разметки
// не пустые; поиск кнопки по тексту в начале счёта не находит «Выбрать профиль», а после
// таймаута без совпадения находит; поиск кнопки места входа вдвоём находит «Войти одному»
// в режиме вдвоём (без режима тело поиска режим не проверяет: см. отчёт T111f8lg3).
// Экран строится в потоке STA без окна, как в LoginRitualStateTests.
using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка LoginScreenProbe (T111f8lg3, «Безоконные тесты»): экран
    /// PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// как в LoginRitualStateTests; факты по средствам проверок раскладки входа.
    /// </summary>
    public class LoginScreenProbeTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой
        /// площади (PlayArea.Layout, как окно и LoginRitualStateTests), в площади chrome.Root;
        /// экран показан до подачи. beforeLayout выполняется до первой разметки, measure —
        /// после двух проходов разметки; оба в том же STA-потоке.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome> measure,
            Action<PreGameChrome>? beforeLayout = null)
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
                feed(chrome);
                chrome.Show(PreGameScreen.Login);
                beforeLayout?.Invoke(chrome); // до Measure/Arrange
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины панелей от SizeChanged
                measure(chrome);
                GC.KeepAlive(chromeRoot);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>(1) Число колонок экрана входа равно трём (S122, T110g): «Эталон»,
        /// блок состояния, «Вы».</summary>
        [Fact]
        public void Screen_HasThreeColumns()
        {
            var columns = 0;
            BuildLogin(_ => { }, chrome => columns = LoginScreenProbe.ColumnCount(chrome));
            Assert.Equal(3, columns);
        }

        /// <summary>(2) Холсты панелей — те же объекты, что у подвида сцены входа (S122, T110g):
        /// LeaderScene отдаёт холст loginScenesView.LeaderScene, UserScene — поле loginUserScene.</summary>
        [Fact]
        public void SceneCanvases_AreSameObjectsAsScenesView()
        {
            var sameLeader = false;
            var sameUser = false;
            BuildLogin(_ => { }, chrome =>
            {
                sameLeader = ReferenceEquals(LoginScreenProbe.LeaderScene(chrome), chrome.loginScenesView.LeaderScene);
                sameUser = ReferenceEquals(LoginScreenProbe.UserScene(chrome), chrome.loginUserScene);
            });
            Assert.True(sameLeader, "холст панели «Эталон» не тот же объект");
            Assert.True(sameUser, "холст панели «Вы» не тот же объект");
        }

        /// <summary>(3) Границы экрана входа в координатах корня (T110g2): до разметки пустые
        /// (размеров нет), после разметки не пустые.</summary>
        [Fact]
        public void ScreenBounds_EmptyBeforeLayout_FilledAfter()
        {
            var before = Rect.Empty;
            var after = Rect.Empty;
            BuildLogin(_ => { }, chrome => after = LoginScreenProbe.ScreenBounds(chrome),
                chrome => before = LoginScreenProbe.ScreenBounds(chrome));
            Assert.False(before.Width > 0 && before.Height > 0, "до разметки границы не пустые: " + before);
            Assert.True(after.Width > 0 && after.Height > 0, "после разметки границы пустые: " + after);
        }

        /// <summary>(4) Поиск кнопки по тексту (T110z4): в начале счёта «Выбрать профиль»
        /// не находится, после таймаута без совпадения поиск её находит.</summary>
        [Fact]
        public void ButtonByText_CountingStartFindsNothing_TimedOutWithoutMatchFindsPickProfile()
        {
            Button? atCounting = null;
            Button? afterTimeout = null;
            BuildLogin(_ => { }, chrome =>
            {
                chrome.SetSensor(true); // начало счёта
                atCounting = LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль");
                chrome.SetRitual(new RitualState(RitualPhase.TimedOut, 0, 0.0, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
                afterTimeout = LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль");
            });
            Assert.Null(atCounting);
            Assert.NotNull(afterTimeout);
        }

        /// <summary>(5) Поиск кнопки места входа вдвоём по тексту в режиме вдвоём (trial-duel,
        /// раздел 4, T107c2): «Войти одному» правого места находится после показа входа вдвоём.
        /// Без режима вдвоём перенесённое тело режима не проверяет и находит кнопки скрытой
        /// панели мест: ожидание брифа «равна null без вдвоёма» не подтвердилось.</summary>
        [Fact]
        public void DuoSideButton_InDuoMode_FindsSideSoloButton()
        {
            Button? rightSolo = null;
            BuildLogin(chrome =>
            {
                chrome.SetLoginDuo(true);
                chrome.SetRitualDuo("Заголовок", "Пояснение", "Слева", 0.5,
                    PreGameChrome.DuoSlotButtons.Solo, "Справа", 0.5,
                    PreGameChrome.DuoSlotButtons.Solo, playVisible: true);
            }, chrome => rightSolo = LoginScreenProbe.DuoSideButton(chrome, 1, "Войти одному"));
            Assert.NotNull(rightSolo);
        }
    }
}
