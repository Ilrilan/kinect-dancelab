// LoginRitualStateTests.cs — безоконные факты состояния ритуала одиночного входа
// (T111f8lg2): SetRitual без сенсора ставит заголовок «Сенсор не подключён»; счёт
// руководителя виден в блоке до финала ритуала и скрыт после; LoginStep даёт NoSensor
// без сенсора и Counting с сенсором. Тип зовут переходниками окна с прежними именами;
// экран строится в потоке STA без окна, как в LoginDuoAnswerTests.
using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка LoginRitualState через держателя (T111f8lg2, «Безоконные тесты»):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// как в LoginDuoAnswerTests; факты по поведению группы «состояние ритуала».
    /// </summary>
    public class LoginRitualStateTests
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

        private static RitualState Waiting()
        {
            return new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        }

        private static RitualState Done()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, null, null, true);
        }

        /// <summary>(1) Без сенсора SetRitual на экране входа ставит заголовок блока
        /// состояния «Сенсор не подключён» (S63, T72a): причина названа заголовком.</summary>
        [Fact]
        public void SetRitual_NoSensor_ShowsNoSensorHeading()
        {
            BuildLogin(chrome =>
                chrome.SetRitual(Waiting(), new ProfileMatch(null, 0.0), string.Empty), chrome =>
            {
                Assert.Equal("Сенсор не подключён", chrome.loginHeading.Text);
            });
        }

        /// <summary>(2) Счёт руководителя виден в блоке до финала ритуала (S63, T72a):
        /// SetRitualScene с цифрой и подписью пишет их в блок состояния.</summary>
        [Fact]
        public void SetRitualScene_CountingDigitVisible()
        {
            BuildLogin(chrome =>
                chrome.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 5, "Из трёх"), chrome =>
            {
                Assert.Equal("5", chrome.loginDigit.Text);
                Assert.Equal("Из трёх", chrome.loginDigitCaption.Text);
            });
        }

        /// <summary>(3) После финала ритуала (Done) счёт руководителя скрыт (S63, T72a):
        /// цифра и подпись блока состояния пусты.</summary>
        [Fact]
        public void SetRitual_Done_HidesLeaderDigit()
        {
            BuildLogin(chrome =>
            {
                chrome.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 5, "Из трёх");
                chrome.SetRitual(Done(), new ProfileMatch(null, 0.0), string.Empty);
            }, chrome =>
            {
                Assert.Equal(string.Empty, chrome.loginDigit.Text);
                Assert.Equal(string.Empty, chrome.loginDigitCaption.Text);
            });
        }

        /// <summary>(4) LoginStep: без сенсора — NoSensor, после SetSensor(true) на той же
        /// фазе счёта — Counting (T111f4, таблица «Вход (экран Login)»).</summary>
        [Fact]
        public void LoginStep_NoSensorAndCounting()
        {
            BuildLogin(chrome => { }, chrome =>
            {
                Assert.Equal("NoSensor", chrome.LoginStep());
                chrome.SetSensor(true);
                Assert.Equal("Counting", chrome.LoginStep());
            });
        }
    }
}
