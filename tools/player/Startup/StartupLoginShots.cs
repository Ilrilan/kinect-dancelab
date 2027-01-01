// StartupLoginShots (T111f8st2, вынесен из MainWindow.Startup.cs): ветки лестницы ApplyStartup
// для снимков входа и ритуала — login, login-count и родственные, scene-check, scene-check-empty,
// login-suggest. Тела веток перенесены слово в слово, обращения к членам окна — через window.
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Состояния снимков входа и ритуала (S58, S63, S71, S114, S121): лестница ApplyStartup.</summary>
    internal static class StartupLoginShots
    {
        internal static bool Apply(MainWindow window, string preGameState)
        {
            if (preGameState == "login")
            {
                // экран входа, ждём человека (S58, S63, T72a): ритуал ведёт UpdateRitual по тикам окна
                window.ShowLogin();
                return true;
            }
            else if (preGameState == "login-count" || preGameState == "login-known" || preGameState == "login-new"
                || preGameState == "login-timeout" || preGameState == "login-timeout-new"
                || preGameState == "ritual-timeout" || preGameState == "login-remeasure")
            {
                // снимки ритуала (S71): демо-человек, прогон шагом 1/30 с без задержек, потом часы стоят;
                // в состояниях таймаута демо-человек стоит неподвижно (S63); ritual-timeout — тот же
                // таймаут по новой логике входа (scene S111, T109s): подсказка и без «Повторить»
                window.ritualState.RitualDemo = true; // до ShowLogin: плашки «Сенсор не подключён» нет
                window.ritualState.RitualDemoStand = preGameState == "login-timeout" || preGameState == "login-timeout-new"
                    || preGameState == "ritual-timeout";
                if (preGameState == "login-remeasure")
                {
                    // «Перезаписать мерки» на профиле «Демо» (S67): вход в режиме перезаписи
                    window.Profiles.remeasureProfileId = window.profiles.Profiles.First(p => p.Name == DemoProfiles.DemoModeProfileName).Id;
                }

                window.ShowLogin();
                var step = 1.0 / 30.0;
                // границы от констант ритуала (T110v): таймаут-состояния — до TimeoutSec,
                // остальные — до конца расписания с задержкой и устаканиванием (приветствие
                // и авто-вход позже границы); середину счёта ловит прерывание по Progress01,
                // таймаут — прерывание по фазе
                var limit = window.ritualState.RitualDemoStand
                    ? WindowRitualState.RitualTimeoutLimitSec
                    : window.ritualState.RitualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec;
                for (var spent = 0.0; spent < limit; spent += step)
                {
                    window.StepRitual(step);
                    if ((preGameState == "login-count" || preGameState == "login-remeasure")
                        && window.ritualState.LastRitualState.Phase == RitualPhase.ArmsOut && window.ritualState.LastRitualState.Progress01 >= 0.5)
                    {
                        break; // снимок на середине счёта 1 (S71)
                    }

                    if (window.ritualState.RitualDemoStand && window.ritualState.LastRitualState.Phase == RitualPhase.TimedOut)
                    {
                        break; // снимок после таймаута (S63)
                    }
                }

                window.ritualFrozen = true;
                return true;
            }
            else if (preGameState == "scene-check")
            {
                // снимок быстрой проверки сцены (scene S119, T109s): проверка открыта,
                // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                window.StartSceneCheck();
                return true;
            }
            else if (preGameState == "scene-check-empty")
            {
                // снимок предложения без экрана сцены (S114, T110b): «Экран телевизора ещё
                // не настроен», кнопки «Настроить сцену» и «Позже», ответ головой
                window.scene = SceneSettings.Empty;
                window.preGame.SetScene(window.scene);
                window.preGame.Show(PreGameScreen.SceneCheck);
                window.preGame.SetSceneCheckNoScreen(true);
                return true;
            }
            else if (preGameState == "login-suggest")
            {
                // вход после ритуала с вопросом «Это вы, Имя?» (S121, T110b): демо-ритуал до
                // Done, совпадение уровня предложения — сходство между SuggestAt и KnownAt,
                // как у демо-входа вдвоём (T107c); заморозка до приветственного входа
                window.ritualState.RitualDemo = true;
                window.ShowLogin();
                for (var spent = 0.0; spent < window.RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    window.StepRitual(1.0 / 30.0);
                    if (window.ritualState.LastRitualState.Phase == RitualPhase.Done)
                    {
                        break; // вопрос показывается сразу после ритуала, до двух секунд приветствия
                    }
                }

                window.ritualFrozen = true;
                var suggested = window.profiles.Profiles.FirstOrDefault(p => p.Name == DemoProfiles.DemoModeProfileName);
                if (suggested != null)
                {
                    window.ritualState.RitualMatch = new ProfileMatch(suggested, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                    window.preGame.SetRitual(window.ritualState.LastRitualState, window.ritualState.RitualMatch, string.Empty);
                }
                return true;
            }

            return false;
        }
    }
}
