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
using DanceLab.Player;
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
        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой
        /// площади (PlayArea.Layout, как окно и LoginDuoAnswerTests), в площади chrome.Root;
        /// экран показан до подачи, один проход разметки. Замер выполняется в том же
        /// STA-потоке. Тонкая обёртка над общим LoginBuild.Build.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome> measure)
        {
            LoginBuild.Build(feed, measure, passes: 1);
        }

        private static RitualState TimedOut()
        {
            return new RitualState(RitualPhase.TimedOut, 0, 1.0, null, null, true);
        }

        /// <summary>(1) Таймаут без совпадения: в ряду кнопок есть «Выбрать профиль»
        /// (specs/player/scene.md, S111, T109s; T111f4k2: TimedOut.None ведёт туда).</summary>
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

        /// <summary>(4) Пояснение до финала при работающем сенсоре (ux-login 2, T112z-e3-a-b):
        /// в перезаписи мерок — «Повторите движение за призраком», вне перезаписи — пусто.
        /// Проверка фактического текста через публичный вход UpdateLoginState.</summary>
        [Fact]
        public void UpdateLoginState_BeforeFinal_NoteByRemeasureMode()
        {
            BuildLogin(chrome =>
            {
                chrome.sensorRunning = true;
                chrome.SetRitual(new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
                    new ProfileMatch(null, 0.0), string.Empty);
            }, chrome =>
            {
                chrome.remeasureMode = true;
                chrome.UpdateLoginState();
                Assert.Equal("Повторите движение за призраком", chrome.loginNote.Text); // перезапись мерок
                chrome.remeasureMode = false;
                chrome.UpdateLoginState();
                Assert.Equal(string.Empty, chrome.loginNote.Text); // вне перезаписи пояснения нет
            });
        }

        /// <summary>(5) Известный профиль после финала счёта (ux-login 3, T112z-e3-a-b):
        /// пояснение «Вход выполнится сам. Кивок по «Это я»: да» фактическим текстом.</summary>
        [Fact]
        public void UpdateLoginState_KnownAfterFinal_ShowsSelfLoginNote()
        {
            var profile = UserProfile.Create("Аня", "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
            BuildLogin(chrome =>
            {
                chrome.sensorRunning = true;
                chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(profile, ProfileMatcher.KnownAt), string.Empty);
            }, chrome =>
            {
                chrome.UpdateLoginState();
                Assert.Equal("Привет, Аня", chrome.loginHeading.Text); // ветка известного профиля достигнута
                Assert.Equal("Вход выполнится сам. Кивок по «Это я»: да", chrome.loginNote.Text);
            });
        }
    }
}
