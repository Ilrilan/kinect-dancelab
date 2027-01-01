// Regression/E2eGamePreview.cs: часть «игра» набора e2e, фаза показа и итогов (T112z-b2):
// выход из попытки голосом «к трекам», карточка записи заново, «старт» голосом открывает
// предложение показа (временный профиль с пустой историей, механика PreviewOfferWanted,
// RecordCardStart.cs:107), «Посмотреть» включает показ, показ доигрывает до конца записи,
// «Танцевать» с «Показа закончен» даёт отсчёт и попытку, запись доигрывает до итогов,
// «к трекам» голосом с итогов. Итоги достигаются доигрыванием: остановки попытки жестом,
// ведущей в итоги, в таблице переходов нет (PlayerFlow.PlayStart.cs). После отказа шага
// путь продолжается с достижимого состояния (замечание 4 review-t112zb2): с предложения
// показа возврат на карточку покачиванием (замечание 1 review-t112zb2c), карточка
// «Танцевать», показ позой остановки, после отказа RunPlayStep путь продолжается в паузу
// и фазу показа, как в фазе игры; повторный проход показа остановлен ограничителем
// (блокирующее 1 review-t112zb1c); false и там, где продолжение невозможно
// (строка отказа уже напечатана). Подмена среды (временный профиль, сброс предложения,
// суррогат сессии, демо-кадры начальной позы и позы остановки) печатается строкой журнала
// «e2e: подмена среды: ...» и пометкой в строке шага (замечание 2 review-t112zb2c,
// решение ведущего в спеке:117).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Фаза показа и итогов части «игра»: предложение показа на временном профиле,
    /// показ и попытка доигрывают до конца записи, возврат к трекам с итогов.</summary>
    internal sealed partial class E2eGame
    {
        /// <summary>Пометка шагов на подменённой среде (решение ведущего, спека:117):
        /// имитация данных среды печатается строкой журнала и пометкой в строке шага.</summary>
        private const string NoteEnvironment = "подмена среды: временный профиль без истории";

        private string? savedProfilesPath;
        private ProfileStoreState? savedProfiles;
        private string? savedAppliedProfileId;
        private int previewPasses; // ограничитель: отказ RunPlayStep ведёт по кругу в показ (блокирующее 1 review-t112zb1c)

        /// <summary>Фаза показа: выход из попытки, карточка заново, показ и итогы. Профиль
        /// возвращается в finally при одном проходе; повторный проход остановлен ограничителем,
        /// вложенной подмены профиля не возникает (замечание 2 review-t112zb1c).</summary>
        private async Task<bool> RunPreviewPhase()
        {
            previewPasses++;
            if (previewPasses > 1)
            {
                walk.Say("e2e: фаза показа повторяется, останов");
                return false; // отказ RunPlayStep крутит круг пауза-показ: второй проход путь не продолжается
            }

            if (window.stage == Stage.Play)
            {
                if (!await walk.Voice("к трекам", PreGameScreen.Menu, "«к трекам» голосом выходит из попытки"))
                {
                    return false;
                }
            }

            var cardPath = await OpenCard();
            if (cardPath == E2eCardPath.Failed)
            {
                return false;
            }

            if (cardPath == E2eCardPath.Direct)
            {
                // прямой путь и в фазе показа (замечание 1 review-t112zb1ef, пропущенный вызов
                // изменённого члена): шаги фазы недостижимы без карточки, каждый печатает свою
                // строку SKIP (T112z-b1-e-g, пункт 4-а), продолжения без карточки нет
                walk.SkipDirectLoadSteps(duo: false, wholePart: false);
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
        /// записи, «Танцевать», попытка до итогов, «к трекам» с итогов. Отказ шага не
        /// обрывает фазу: попытка продолжается с ближайшего достижимого места.</summary>
        private async Task<bool> RunPreviewAndFinal()
        {
            // Ожидание по спеке (pregame-states.md, «Условия»: PreviewOfferWanted —
            // предложение показа ещё не показано и попытки этой записи нет в истории):
            // предложение ждёт только когда попыток нет, после попытки «старт» ведёт в
            // старт попытки (PlayerFlow.PreGame.Record.cs, клетки «Старта»). Тот же
            // предикат строки «Старта» (MainWindow.Flow.Record.cs, IRecordFlowNode).
            // Сброс previewOfferShownSeq снят: по спеке предложение показывают один раз
            // за запуск окна (RecordCardStart.cs:102-104), заново его не открывают.
            if (!((IRecordFlowNode)window).PreviewOfferWanted())
            {
                return await AttemptByCardStart();
            }

            var offered = await walk.Voice("старт", PreGameScreen.PreviewOffer, "«старт» открывает предложение показа",
                () => window.preGame.CurrentScreen == PreGameScreen.PreviewOffer, NoteEnvironment);
            if (!offered)
            {
                // продолжение с карточки: попытка и итоги достижимы «Танцевать» без показа
                return await RunAttemptToFinal(PreGameScreen.Record, "«Танцевать» карточки: отсчёт попытки");
            }

            var watch = walk.RequireButton("Посмотреть", PreGameScreen.PreviewOffer, "«Посмотреть» предложения");
            if (watch == null)
            {
                // на предложении кнопка безусловна (PreviewScreens.BuildOffer): FAIL печатает
                // RequireButton (T112z-b1-e-d, пункт 4); попытка достижима с карточки
                return await RunAttemptFromOffer();
            }

            if (!await walk.GesturePressGame(watch, "preview", "«Посмотреть» включает показ",
                () => window.stage == Stage.Play && window.previewMode && !window.paused, 5.0, NoteEnvironment))
            {
                // показ не включился: попытка достижима «Сразу танцевать» с предложения
                return await RunAttemptFromOffer();
            }

            var duration = window.TrackDurationSec();
            var limit = TrackLimitSec(duration, window.speedFactor);
            var done = await walk.AwaitGame(() => window.preGame.CurrentScreen == PreGameScreen.PreviewDone && !window.previewMode, limit);
            walk.StepGame("preview", "запись", done, "показ доиграл до конца записи («Показ закончен»)", null,
                "предел " + Sec(limit) + ": показ записи по спеке с множителем скорости + 2 с");
            if (!done)
            {
                // продолжение с показа: поза остановки завершает показ (T109o2), путь идёт к итогам
                await FinishPreviewByPose();
            }

            return await RunAttemptToFinal(PreGameScreen.PreviewDone, "«Танцевать» с «Показа закончен»: отсчёт попытки");
        }

        /// <summary>«Старт» при попытке этой записи в истории: предложение по спеке не
        /// открывается (RecordCardStart.cs:107-130), голос ведёт в отсчёт попытки
        /// (PlayerFlow.PreGame.Record.cs, клетка «Старта» без условия), затем хвост
        /// до итогов. Попытка не открылась: продолжение невозможно, отказ напечатан.</summary>
        private async Task<bool> AttemptByCardStart()
        {
            if (!await walk.VoiceGame("старт", "play", "«старт» при попытке в истории: отсчёт попытки",
                () => window.stage == Stage.Play && window.countdownRemaining > 0, 5.0, NoteEnvironment))
            {
                return false;
            }

            return await RunFinalTail();
        }

        /// <summary>Продолжение с предложения показа: «Сразу танцевать» ведёт в попытку
        /// без показа; кнопки нет или пресс не прошёл — возврат на карточку и «Танцевать»
        /// с неё (замечание 1 review-t112zb2c).</summary>
        private async Task<bool> RunAttemptFromOffer()
        {
            var now = walk.Button("Сразу танцевать");
            if (now == null)
            {
                // FAIL за причину уже напечатан один раз: «Посмотреть» нет — RequireButton
                // (:112), пресс не прошёл — GesturePressGame (:120-121); второй FAIL на ту же
                // причину снят (review-t112zb1ec, заметка 1). Кнопку вне предложения строит
                // только экран предложения (PreviewScreens.BuildOffer) — SKIP с именем экрана.
                walk.SkipFact(PreGameScreen.PreviewOffer, "жест",
                    "кнопки «Сразу танцевать» нет: экран " + window.preGame.CurrentScreen
                    + ", попытка ведёт «Танцевать» с карточки");

                return await ReturnToCardAndAttempt();
            }

            if (!await walk.GesturePressGame(now, "countdown", "«Сразу танцевать» предложения: отсчёт попытки",
                () => window.stage == Stage.Play && window.countdownRemaining > 0))
            {
                return await ReturnToCardAndAttempt();
            }

            return await RunFinalTail();
        }

        /// <summary>Возврат с предложения показа на карточку: покачивание ведёт строкой
        /// Cancel («назад») на карточку (PlayerFlow.Screens.cs, строка PreviewOffer),
        /// экран Record утверждается, затем «Танцевать» карточки.</summary>
        private async Task<bool> ReturnToCardAndAttempt()
        {
            if (!await walk.GestureShake(PreGameScreen.Record, "покачивание с предложения на карточку (клетка Cancel, «назад»)"))
            {
                return false; // карточка недостижима: строка отказа напечатана шагомером
            }

            return await RunAttemptToFinal(PreGameScreen.Record, "«Танцевать» карточки: отсчёт попытки");
        }

        /// <summary>Попытка с кнопки «Танцевать»: отсчёт и хвост до итогов. Продолжение
        /// невозможно, когда кнопки нет или попытка не открылась: отказ уже напечатан.</summary>
        private async Task<bool> RunAttemptToFinal(PreGameScreen fromScreen, string label)
        {
            var dance = walk.Button("Танцевать");
            if (dance == null)
            {
                walk.StepFact(fromScreen, "жест", false, "кнопки «Танцевать» нет");
                return false; // попытка не открыта: продолжение невозможно
            }

            if (!await walk.GesturePressGame(dance, "countdown", label,
                () => window.stage == Stage.Play && window.countdownRemaining > 0))
            {
                return false; // попытка не открыта: продолжение невозможно
            }

            return await RunFinalTail();
        }

        /// <summary>Хвост попытки: отсчёт кончился, доигрывание до итогов, «к трекам» с итогов.
        /// После отказа RunPlayStep путь продолжается, как в фазе игры: в паузу и фазу
        /// показа (замечание 2 review-t112zb2); повторный проход показа остановлен
        /// ограничителем RunPreviewPhase (блокирующее 1 review-t112zb1c).</summary>
        private async Task<bool> RunFinalTail()
        {
            if (!await RunPlayStep())
            {
                return await RunPausePhase(); // танец не пошёл: путь продолжается с паузы
            }

            var duration = window.TrackDurationSec();
            var limit = TrackLimitSec(duration, window.speedFactor);
            var final = await walk.AwaitGame(() => window.finalShown, limit);
            walk.StepGame("final", "запись", final, "запись доиграла до итогов", null,
                "предел " + Sec(limit) + ": доигрывание записи с множителем скорости + 2 с");
            if (!final)
            {
                return false; // итоги не достигнуты: «к трекам» с итогов недостижим
            }

            return await walk.Voice("к трекам", PreGameScreen.Menu, "«к трекам» голосом с итогов");
        }

        /// <summary>Показ не доиграл сам: поза остановки завершает показ (T109o2, демо-кадр
        /// как в E2ePreGameCard.cs:171), восстановление без строки шага, как EnsureMenu.</summary>
        private async Task FinishPreviewByPose()
        {
            var hold = window.settingsState.StopPoseParams.HoldSec;
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            walk.Say("e2e: подмена среды: демо-кадр позы остановки завершает показ без сенсора");
            await walk.AwaitGame(() => window.preGame.CurrentScreen == PreGameScreen.PreviewDone && !window.previewMode, hold + 2.0);
            window.stopPoseDemoFrame = null;
        }

        /// <summary>Временный профиль с пустой историей: у профиля части до игры уже есть строка
        /// с этой записью (показ T112z-b1), предложение показа открывается при пустой истории
        /// (RecordCardStart.cs:107). Замена полей хранилища, как в UiPreviewOfferRegression.cs:51-67;
        /// подмена печатается строкой журнала (замечание 1 review-t112zb2).</summary>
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
            walk.Say("e2e: подмена среды: временный профиль «ПоказE2e» с пустой историей вместо профиля части до игры");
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
