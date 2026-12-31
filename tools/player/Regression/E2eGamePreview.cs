// Regression/E2eGamePreview.cs: часть «игра» набора e2e, фаза показа и итогов (T112z-b2):
// выход из попытки голосом «к трекам», карточка записи заново, «старт» голосом открывает
// предложение показа (временный профиль с пустой историей, как в UiPreviewOfferRegression,
// механика PreviewOfferWanted, RecordCardStart.cs:107), «Посмотреть» включает показ, показ
// доигрывает до конца записи, «Танцевать» с «Показа закончен» даёт отсчёт и попытку, запись
// доигрывает до итогов, «к трекам» голосом с итогов. Итоги достигаются доигрыванием:
// остановки попытки жестом, ведущей в итоги, в таблице переходов нет (PlayerFlow.PlayStart.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Фаза показа и итогов части «игра»: предложение показа на временном профиле,
    /// показ и попытка доигрывают до конца записи, возврат к трекам с итогов голосом.</summary>
    internal sealed partial class E2eGame
    {
        private string? savedProfilesPath;
        private ProfileStoreState? savedProfiles;
        private string? savedAppliedProfileId;

        /// <summary>Фаза показа: выход из попытки, карточка заново, показ и итоги. Профиль
        /// возвращается в конце при любом исходе.</summary>
        private async Task<bool> RunPreviewPhase()
        {
            if (window.stage == Stage.Play)
            {
                if (!await walk.Voice("к трекам", PreGameScreen.Menu, "«к трекам» голосом выходит из попытки"))
                {
                    return false;
                }
            }

            if (!await OpenCard())
            {
                return false;
            }

            SwapPreviewProfile();
            try
            {
                return await RunPreviewAndFinal();
            }
            finally
            {
                RestorePreviewProfile();
            }
        }

        /// <summary>Показ и попытка на временном профиле: предложение показа, показ до конца
        /// записи, «Танцевать», попытка до итогов, «к трекам» с итогов.</summary>
        private async Task<bool> RunPreviewAndFinal()
        {
            window.previewOfferShownSeq = null; // предложение заново за запуск (как в UiPreviewOfferRegression.cs:68)
            if (!await walk.Voice("старт", PreGameScreen.PreviewOffer, "«старт» открывает предложение показа",
                () => window.preGame.CurrentScreen == PreGameScreen.PreviewOffer))
            {
                return false;
            }

            var watch = walk.Button("Посмотреть");
            if (watch == null)
            {
                walk.StepFact(PreGameScreen.PreviewOffer, "жест", false, "кнопки «Посмотреть» нет");
                return false;
            }

            if (!await walk.GesturePressGame(watch, "preview", "«Посмотреть» включает показ",
                () => window.stage == Stage.Play && window.previewMode && !window.paused))
            {
                return false;
            }

            var duration = window.TrackDurationSec();
            var done = await walk.AwaitGame(() => window.preGame.CurrentScreen == PreGameScreen.PreviewDone && !window.previewMode, duration + 2.0);
            walk.StepGame("preview", "запись", done, "показ доиграл до конца записи («Показ закончен»)", null,
                "предел " + Sec(duration + 2.0) + ": показ записи по спеке + 2 с");
            if (!done)
            {
                return false;
            }

            var dance = walk.Button("Танцевать");
            if (dance == null)
            {
                walk.StepFact(PreGameScreen.PreviewDone, "жест", false, "кнопки «Танцевать» нет");
                return false;
            }

            if (!await walk.GesturePressGame(dance, "countdown", "«Танцевать» с «Показа закончен»: отсчёт попытки",
                () => window.stage == Stage.Play && window.countdownRemaining > 0))
            {
                return false;
            }

            if (!await RunPlayStep())
            {
                return false;
            }

            var final = await walk.AwaitGame(() => window.finalShown, duration + 2.0);
            walk.StepGame("final", "запись", final, "запись доиграла до итогов", null,
                "предел " + Sec(duration + 2.0) + ": доигрывание записи + 2 с");
            if (!final)
            {
                return false;
            }

            return await walk.Voice("к трекам", PreGameScreen.Menu, "«к трекам» голосом с итогов");
        }

        /// <summary>Временный профиль с пустой историей: у профиля части до игры уже есть строка
        /// с этой записью (показ T112z-b1), предложение показа открывается при пустой истории
        /// (RecordCardStart.cs:107). Замена полей хранилища, как в UiPreviewOfferRegression.cs:51-67.</summary>
        private void SwapPreviewProfile()
        {
            savedProfilesPath = window.Profiles.profilesPath;
            savedProfiles = window.profiles;
            savedAppliedProfileId = window.Profiles.appliedProfileId;
            var dir = Path.Combine(Path.GetTempPath(), "player_e2e_regress", "preview");
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }

            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "profiles.json");
            var profile = UserProfile.Create("ПоказE2e", "#7FD3FF", DateTime.UtcNow);
            ProfileStore.Save(path, new ProfileStoreState(new List<UserProfile> { profile }, profile.Id));
            window.Profiles.profilesPath = path;
            window.profiles = ProfileStore.Load(path);
            window.Profiles.appliedProfileId = window.profiles.CurrentId;
            window.preGame.SetProfiles(window.profiles);
            window.historyFeature.historyOwner = string.Empty; // EnsureHistory карточки читает историю нового профиля
        }

        /// <summary>Возврат хранилища профиля части до игры (как в UiPreviewOfferRegression.cs:221-225).</summary>
        private void RestorePreviewProfile()
        {
            if (savedProfilesPath == null || savedProfiles == null)
            {
                return;
            }

            window.Profiles.profilesPath = savedProfilesPath;
            window.profiles = savedProfiles;
            window.Profiles.appliedProfileId = savedAppliedProfileId;
            window.preGame.SetProfiles(window.profiles);
            window.historyFeature.historyOwner = string.Empty;
        }
    }
}
