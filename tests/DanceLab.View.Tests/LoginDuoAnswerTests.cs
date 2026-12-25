using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ответов на входе вдвоём (trial-login-no-mouse-change,
    /// T110aa, S23; T111f4 вход вдвоём; «Безоконные тесты»): экран PreGameChrome строится
    /// в корне Grid 1320 на 780 в потоке STA без создания окна, как в LoginDuoConfirmTests.
    /// Факты из кода (T111f4, «Механизм» п. 7):
    /// - на входе вдвоём пара ответов головы HeadAnswer.Yes и HeadAnswer.No не задана:
    ///   ответ места и голос без места идут строкой шага Duo через слой окна
    ///   (команды Confirm, Cancel и Press целей мест, MainWindow.VoiceAnswers.cs);
    /// - на одиночном узнанном входе HeadAnswer.Yes по-прежнему выполняет LoginAccepted.
    /// </summary>
    public class LoginDuoAnswerTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой
        /// площади (PlayArea.Layout, как окно и LoginDuoConfirmTests), в площади chrome.Root;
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

        /// <summary>На входе вдвоём пара ответов головы не задана (T111f4, «Механизм» п. 7):
        /// UpdateLoginDuo пару не ставит, ответ места и голос без места ведут строки шага Duo
        /// (команды Confirm, Cancel и Press целей мест), которые подаёт слой окна.</summary>
        [Fact]
        public void DuoLogin_HeadAnswerPair_NotSet()
        {
            bool hasYes = false, hasNo = false;
            BuildLogin(chrome =>
            {
                chrome.SetLoginDuo(true); // вход вдвоём: UpdateLoginDuo пару не задаёт (T111f4)
            }, chrome =>
            {
                hasYes = chrome.HeadAnswer.Yes != null;
                hasNo = chrome.HeadAnswer.No != null;
            });

            Assert.False(hasYes, "пара ответов головы задана на входе вдвоём: ответ идёт строкой шага Duo");
            Assert.False(hasNo, "пара ответов головы задана на входе вдвоём: ответ идёт строкой шага Duo");
        }

        /// <summary>На одиночном узнанном входе «да» остаётся прежним входом: HeadAnswer.Yes
        /// выполняет LoginAccepted (S121, T110b).</summary>
        [Fact]
        public void SoloLogin_HeadAnswerYes_PerformsLoginAccepted()
        {
            bool hasYes = false, accepted = false;
            BuildLogin(chrome =>
            {
                chrome.LoginAccepted += () => accepted = true;
                // узнанный вход (S121): HeadAnswer.Yes — «Это я»
                var profile = UserProfile.Create("Аня", "#7FD3FF", DateTime.UtcNow);
                chrome.SetRitual(
                    new RitualState(RitualPhase.Done, 3, 1.0, null, null, false),
                    new ProfileMatch(profile, 0.99),
                    string.Empty);
                chrome.HeadAnswer.Yes?.Invoke();
            }, chrome =>
            {
                hasYes = chrome.HeadAnswer.Yes != null;
            });

            Assert.True(hasYes, "ответ головой не задан на узнанном одиночном входе");
            Assert.True(accepted, "«да» одиночного входа не выполнило LoginAccepted");
        }
    }
}
