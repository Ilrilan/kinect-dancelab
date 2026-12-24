// T111f5d2zD: заглушка узла пяти семейств вынесена из FlowPreGameActionsTests.cs
// (правило о размерах файлов, specs/player/trial-architecture.md, «Размеры и размещение»);
// сами факты не меняются.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка узла всех пяти семейств: каждый вызов записывается строкой
    /// «метод:аргумент».</summary>
    internal sealed class NodeStub : IRecordFlowNode, ILoginFlowNode, IProfilesFlowNode, ISceneFlowNode, IMiscFlowNode
    {
        public readonly List<string> Calls = new List<string>();

        private void Note(string call)
        {
            Calls.Add(call);
        }

        public void ShowScreen(PreGameScreen screen) => Note("ShowScreen:" + screen);
        public void OpenRecordFromLibrary(string seq) => Note("OpenRecordFromLibrary:" + seq);
        public void OpenRecordFromCard(string seq) => Note("OpenRecordFromCard:" + seq);
        public void StartFromCard() => Note("StartFromCard");
        public void StartPreview() => Note("StartPreview");
        public void DancePreview() => Note("DancePreview");
        public void BackToLibrary() => Note("BackToLibrary");
        public void PickCardView(int number) => Note("PickCardView:" + number);
        public void PickCardViewAndClose(int number) => Note("PickCardViewAndClose:" + number);
        public void PickSecondView(int number) => Note("PickSecondView:" + number);
        public void SetViewsCount(int count) => Note("SetViewsCount:" + count);
        public void BackToCameraMainRow() => Note("BackToCameraMainRow");
        public void SetGenre(string genreCode) => Note("SetGenre:" + genreCode); // T111f5d2z1
        public void SetClass(bool advanced, bool full) => Note("SetClass:" + advanced + full);
        public void OpenSecondRow() => Note("OpenSecondRow");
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
        public void SkipSceneCheck() => Note("SkipSceneCheck");
        public void OpenSceneParams() => Note("OpenSceneParams");
        public void ApplySceneParamsSave() => Note("ApplySceneParamsSave");
        public void ShowSceneParamsHeight() => Note("ShowSceneParamsHeight");
        public void StepSensorHeightDown() => Note("StepSensorHeightDown"); // T111f5d2ze: полоса высоты «Параметров сцены»
        public void StepSensorHeightUp() => Note("StepSensorHeightUp");
        public void SelectHeightBySensor() => Note("SelectHeightBySensor");
        public void ShowDiagonalBand() => Note("ShowDiagonalBand");
        public void SelectSceneParamsDiagonal(string step) => Note("SelectSceneParamsDiagonal:" + step);
        public void StartSceneSetup() => Note("StartSceneSetup");
        public void OpenScene3d() => Note("OpenScene3d");
        public void GoSceneSetupNext() => Note("GoSceneSetupNext");
        public void GoSceneSetupReady() => Note("GoSceneSetupReady");
        public void RestartSceneSetupShow() => Note("RestartSceneSetupShow");
        public void RestartSceneSetup() => Note("RestartSceneSetup");
        public void KeepSceneSetupAsIs() => Note("KeepSceneSetupAsIs");
        public void FinishSceneSetupAtDone() => Note("FinishSceneSetupAtDone");
        public void SelectSceneSetupDiagonal(string step) => Note("SelectSceneSetupDiagonal:" + step);
        public void OpenTutorialFromHeader() => Note("OpenTutorialFromHeader");
        public void FinishTutorial() => Note("FinishTutorial");
        public void ShowSettingsScreen() => Note("ShowSettingsScreen");
        public void ShowSettingsMethodsPage() => Note("ShowSettingsMethodsPage");
        public void ShowSettingsHoldPage() => Note("ShowSettingsHoldPage");
        public void ApplyHoldStep(int steps) => Note("ApplyHoldStep:" + steps);
        public void ToggleSettingsMethod(string methodState) => Note("ToggleSettingsMethod:" + methodState);
    }
}
