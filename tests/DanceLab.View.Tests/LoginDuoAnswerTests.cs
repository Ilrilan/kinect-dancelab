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
    /// Безоконная проверка ответа голосом без места на входе вдвоём (trial-login-no-mouse-change,
    /// T110aa, S23; «Безоконные тесты»): экран PreGameChrome строится в корне Grid 1320 на 780
    /// в потоке STA без создания окна, как в LoginDuoConfirmTests. Факты из спеки:
    /// - на входе вдвоём HeadAnswer.Yes и HeadAnswer.No заданы; их вызов поднимает
    ///   DuoAnswerRequested с истиной и ложью;
    /// - на одиночном входе DuoAnswerRequested не поднимается (действия «да» — прежние
    ///   события одиночного входа).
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

        /// <summary>На входе вдвоём ответ «да» и «нет» задан; вызов поднимает DuoAnswerRequested
        /// с истиной и ложью (S23).</summary>
        [Fact]
        public void DuoLogin_HeadAnswerYesNo_RaiseDuoAnswerRequested()
        {
            bool hasYes = false, hasNo = false;
            bool? yesRaised = null, noRaised = null;
            BuildLogin(chrome =>
            {
                chrome.DuoAnswerRequested += yes =>
                {
                    if (yes)
                    {
                        yesRaised = true;
                    }
                    else
                    {
                        noRaised = false;
                    }
                };
                chrome.SetLoginDuo(true); // вход вдвоём: HeadAnswer задаёт UpdateLoginDuo (T110aa)
                chrome.HeadAnswer.Yes?.Invoke();
                chrome.HeadAnswer.No?.Invoke();
            }, chrome =>
            {
                hasYes = chrome.HeadAnswer.Yes != null;
                hasNo = chrome.HeadAnswer.No != null;
            });

            Assert.True(hasYes && hasNo, "ответ голосом «да» и «нет» не задан на входе вдвоём");
            Assert.True(yesRaised == true, "«да» не подняло DuoAnswerRequested с истиной");
            Assert.True(noRaised == false, "«нет» не подняло DuoAnswerRequested с ложью");
        }

        /// <summary>На одиночном входе DuoAnswerRequested не поднимается: «да» узнанного входа —
        /// прежнее LoginAccepted (S121, T110b).</summary>
        [Fact]
        public void SoloLogin_HeadAnswer_DoesNotRaiseDuoAnswerRequested()
        {
            bool? duoRaised = null;
            bool hasYes = false, accepted = false;
            BuildLogin(chrome =>
            {
                chrome.DuoAnswerRequested += _ => duoRaised = true;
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
            Assert.True(duoRaised == null, "DuoAnswerRequested поднялся на одиночном входе");
        }
    }
}
