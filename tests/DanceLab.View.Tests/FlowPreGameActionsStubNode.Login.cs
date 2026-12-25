// T111f4b2: часть заглушки узла — семейство Login (вход, парный вход, ряд входа):
// члены ILoginFlowNode перенесены из FlowPreGameActionsStubNode.cs слово в слово;
// факты не меняются.

using System.Collections.Generic;
using DanceLab.Core.Play;

namespace DanceLab.View.Tests
{
    /// <summary>Часть заглушки узла: члены ILoginFlowNode.</summary>
    internal sealed partial class NodeStub
    {
        public void EnterAsCurrentProfile() => Note("EnterAsCurrentProfile");
        public void RemeasureMeasures() => Note("RemeasureMeasures");
        public void EnterDuo() => Note("EnterDuo");
        public void EnterSolo(PlayerSide side) => Note("EnterSolo:" + side);
        public void AcceptDuoSlot(PlayerSide side) => Note("AcceptDuoSlot:" + side);
        public void OpenDuoSlotProfiles(PlayerSide side) => Note("OpenDuoSlotProfiles:" + side);
        public void OpenDuoSlotNewProfile(PlayerSide side) => Note("OpenDuoSlotNewProfile:" + side);
        public void EnterDuoMode() => Note("EnterDuoMode");
        public void DeclineDuoConfirm() => Note("DeclineDuoConfirm");
        public void SetPlayersCount(int count) => Note("SetPlayersCount:" + count);
        public void OpenNewProfileScreen() => Note("OpenNewProfileScreen"); // T111f5d2e: «Новый профиль» ряда входа зовёт метод вида
        public void OpenProfilesFromLogin() => Note("OpenProfilesFromLogin"); // T111f5d2ze: «Выбрать профиль» ряда входа
        public void RitualRestart() => Note("RitualRestart"); // T111f4: событие исхода счёта — перезапуск счёта
        public void RitualResult() => Note("RitualResult"); // T111f4: данные исхода уже записаны
        public void RitualEnter() => Note("RitualEnter"); // T111f4: вход узнанного профиля
        public void RitualRemeasured() => Note("RitualRemeasured"); // T111f4: конец перезаписи мерок
        public void AskSolo(PlayerSide side) => Note("AskSolo:" + side); // T111f4, вход вдвоём: вопрос «войти одному?»
        public void VoiceYes() => Note("VoiceYes"); // T111f4, вход вдвоём: голос «да» без места
        public void VoiceNo() => Note("VoiceNo"); // T111f4, вход вдвоём: голос «нет» без места
        public void DuoLost() => Note("DuoLost"); // T111f4, вход вдвоём: тела мест пропали
    }
}
