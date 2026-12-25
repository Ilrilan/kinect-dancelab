// T111f4b2: часть заглушки узла — семейство Profiles (профили, редактор, удаление,
// цвета): члены IProfilesFlowNode перенесены из FlowPreGameActionsStubNode.cs слово
// в слово; факты не меняются. T111f4: адрес возврата списка задаёт тест, условие
// строки закрытия (RegisterProfilesFlowGuards) сравнивает его с экраном.

using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.View.Tests
{
    /// <summary>Часть заглушки узла: члены IProfilesFlowNode.</summary>
    internal sealed partial class NodeStub
    {
        /// <summary>Экран, с которого открыт список профилей (T111f4): задаёт тест.</summary>
        public PreGameScreen ProfileReturnScreen { get; set; }

        public void OpenProfiles() => Note("OpenProfiles");
        public void CloseProfiles() => Note("CloseProfiles");
        public void SaveProfile() => Note("SaveProfile");
        public void SelectProfile(string id) => Note("SelectProfile:" + id);
        public void DeleteSelectedProfile() => Note("DeleteSelectedProfile");
        public void EditSelectedProfile() => Note("EditSelectedProfile"); // T111f5d2f: члены узла переведённых кнопок «Изменить» и экрана «Удалить»
        public void OpenDeleteScreen() => Note("OpenDeleteScreen");
        public void CancelDeleteScreen() => Note("CancelDeleteScreen");
        public void OpenNewProfileFromList() => Note("OpenNewProfileFromList"); // T111f5d2z1
        public void SelectProfileCard(string id) => Note("SelectProfileCard:" + id);
        public void PickProfileColour(int index) => Note("PickProfileColour:" + index);
        public void CancelProfileEditor() => Note("CancelProfileEditor");
    }
}
