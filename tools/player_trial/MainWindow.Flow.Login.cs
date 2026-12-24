// MainWindow.Flow.Login.cs — окно: подписки на события вида семейства Login (T111f5d2,
// specs/player/trial-architecture.md): вход и дуэт (LoginFeature); «Играть вдвоём», отказ
// вопроса входа и «Игроки» по экрану кнопки. Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs на местах
// первых строк блока.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private void SubscribeLoginFlow()
        {
            preGame.LoginAccepted += () => // «Это я» на входе (S60, S61, T72b)
            {
                if (ritualMatch.Profile != null)
                {
                    EnterAs(ritualMatch.Profile, ritualMeasures);
                }
                else
                {
                    remeasureProfileId = null;
                    preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                }
            };
            preGame.RitualRequested += id => // «Перезаписать мерки» на профиле (S67, T72b); «Повторить» на входе больше нет (trial-scene S111, T109s)
            {
                remeasureProfileId = id;
                ShowLogin();
            };
        }

        private void SubscribeLoginDuoFlow()
        {
            preGame.DuoPlayRequested += EnterDuo; // «Играть вдвоём» на входе (trial-duel, раздел 4, T107c)
            preGame.DuoSoloRequested += EnterSolo; // «Войти одному» под именем места (trial-duel, раздел 4)
            preGame.DuoSlotAccepted += AcceptDuoSlot; // «Это я» места: профиль закрепляется за местом (T107c2)
            preGame.DuoSlotProfile += OpenDuoSlotProfiles; // «Выбрать профиль» места (T107c2)
            preGame.DuoSlotNewProfile += OpenDuoSlotNewProfile; // «Новый профиль» места (T107c2)
            preGame.DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes); // голос «да»/«нет» на входе вдвоём: ответ без места (T110aa, S23)
            preGame.DuoJoinRequested += () => SwitchLoginMode(toDuo: true); // «Войти вдвоём» с одиночного входа (T107c2)
            preGame.DuoConfirmRequested += () => SwitchLoginMode(toDuo: true); // «Да, вдвоём» вопроса входа (trial-duel-change, T110z1)
            preGame.DuoDeclineRequested += () => // «Нет, один» вопроса входа: отказ запоминается, вопрос скрыт (T110z1, S13)
            {
                duoConfirmDeclined = true;
                preGame.SetDuoConfirmOffer(false);
            };
        }

        private void SubscribeLoginPlayersFlow()
        {
            preGame.PlayersCountSelected += SetPlayersCount; // «Игроки: 1 · 2» на карточке записи (trial-duel, раздел 4)
        }
    }
}
