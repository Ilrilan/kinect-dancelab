// LoginBlockUpdaterTests.cs — безоконные факты показа блока состояния одиночного входа
// (T111f8lg2): при таймауте без совпадения в ряду кнопок есть «Выбрать профиль»; ключ ряда
// не перестраивает ряд повторно с тем же состоянием (кнопки те же объекты); в перезаписи
// мерок в ряду есть «Отмена». Тип зовут переходниками окна с прежними именами; экран
// строится в потоке STA без окна, как в LoginDuoAnswerTests.
using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка LoginBlockUpdater через держателя (T111f8lg2, «Безоконные тесты»):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// как в LoginDuoAnswerTests; факты по поведению группы «блок состояния».
    /// </summary>
    public class LoginBlockUpdaterTests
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

        private static RitualState TimedOut()
        {
            return new RitualState(RitualPhase.TimedOut, 0, 1.0, null, null, true);
        }

        /// <summary>(1) Таймаут без совпадения: в ряду кнопок есть «Выбрать профиль»
        /// (specs/player/trial-scene.md, S111, T109s; T111f4k2: TimedOut.None ведёт туда).</summary>
        [Fact]
        public void TimedOut_NoMatch_RowHasPickProfile()
        {
            BuildLogin(chrome =>
                chrome.SetRitual(TimedOut(), new ProfileMatch(null, 0.0), string.Empty), chrome =>
            {
                Assert.NotNull(LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль"));
            });
        }

        /// <summary>(2) Ключ ряда (T110z4): повторная перестройка с тем же состоянием не
        /// заменяет кнопки — в ряду те же объекты, клик под мышью не срывается.</summary>
        [Fact]
        public void UpdateLoginState_SameState_KeepsRowButtons()
        {
            BuildLogin(chrome =>
                chrome.SetRitual(TimedOut(), new ProfileMatch(null, 0.0), string.Empty), chrome =>
            {
                var first = LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль");
                chrome.UpdateLoginState(); // повторная перестройка с тем же состоянием
                var second = LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль");
                Assert.NotNull(first);
                Assert.Same(first, second);
            });
        }

        /// <summary>(3) В перезаписи мерок в ряду есть «Отмена» (S67, T72a; T111f5d2z1):
        /// режим перезаписи добавляет кнопку к ряду входа.</summary>
        [Fact]
        public void RemeasureMode_RowHasCancel()
        {
            BuildLogin(chrome =>
            {
                chrome.remeasureMode = true;
                chrome.UpdateLoginState();
            }, chrome =>
            {
                Assert.Equal("Перезапись мерок", chrome.loginHeading.Text);
                Assert.NotNull(LoginScreenProbe.ButtonByText(chrome, "Отмена"));
            });
        }
    }
}
