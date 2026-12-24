// T111f5d2a3: безоконная проверка регистраций действий строк Press целей до игры пяти
// семейств (specs/player/trial-architecture.md:341): настоящий реестр FlowActions, узел —
// заглушка. Имена регистраций совпадают с ключами целей таблицы (константы и приставки
// строителей с двоеточием), строители зовут метод узла с тем же аргументом. Окно не
// создаётся: регистрации стоят в статических методах файлов семейств.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public class FlowPreGameActionsTests
    {
        /// <summary>Заглушка узла всех пяти семейств: каждый вызов записывается строкой
        /// «метод:аргумент».</summary>
        private sealed class NodeStub : IRecordFlowNode, ILoginFlowNode, IProfilesFlowNode, ISceneFlowNode, IMiscFlowNode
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

        /// <summary>Настоящий реестр действий и заглушка узла: регистрации пяти семейств.</summary>
        private static (NodeStub Node, FlowActions Actions) RegisterAll()
        {
            var node = new NodeStub();
            var actions = new FlowActions();
            MainWindow.RegisterRecordFlowActions(actions, node);
            MainWindow.RegisterLoginFlowActions(actions, node);
            MainWindow.RegisterProfilesFlowActions(actions, node);
            MainWindow.RegisterSceneFlowActions(actions, node);
            MainWindow.RegisterMiscFlowActions(actions, node);
            return (node, actions);
        }

        /// <summary>Шаг Press полной цели; имя действия клетки — приставка с двоеточием
        /// (как в строках таблицы, T111f5d2a2).</summary>
        private static void Execute(FlowActions actions, string target)
        {
            var colon = target.IndexOf(':');
            var action = colon < 0 ? target : target.Substring(0, colon + 1);
            actions.Execute(new FlowStep(
                FlowState.PreGame(PreGameScreen.Menu),
                new FlowCommand(CommandKind.Press, target, FlowSource.Pointer),
                FlowState.PreGame(PreGameScreen.Record),
                action,
                null));
        }

        private static void AssertRegistered(FlowActions actions, params string[] names)
        {
            foreach (var name in names)
            {
                Assert.True(actions.IsRegistered(name), "не зарегистрировано: " + name);
            }
        }

        private static void AssertCalls(NodeStub node, params string[] expected)
        {
            Assert.Equal(expected, node.Calls.ToArray());
        }

        [Fact]
        public void RegisterRecord_RegistersAllTwentyTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.RecordDance, Targets.RecordOpenPrefix, Targets.RecordTakePrefix,
                Targets.RecordStart, Targets.RecordCamera, Targets.PreviewWatch, Targets.PreviewDance,
                Targets.PreviewDoneDance, Targets.PreviewDoneLibrary, Targets.CameraPickPrefix,
                Targets.CameraSecondPrefix, Targets.CameraViews, Targets.CameraMain, Targets.ViewsCountPrefix,
                Targets.RecommendOpenPrefix, Targets.RecordGenrePrefix, Targets.RecordClassBasic,
                Targets.RecordClassAdvanced, Targets.RecordClassFull, Targets.CameraSecondRow); // T111f5d2z1
        }

        [Fact]
        public void RegisterLogin_RegistersAllTwelveTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.LoginThisIsMe, Targets.LoginNewProfile, Targets.RemeasureMeasures,
                Targets.DuoPlay, Targets.DuoJoin, Targets.DuoConfirm, Targets.DuoDecline, Targets.DuoSoloPrefix,
                Targets.DuoSlotAcceptPrefix, Targets.DuoSlotProfilePrefix, Targets.DuoSlotNewProfilePrefix,
                Targets.PlayersCountPrefix);
        }

        [Fact]
        public void RegisterProfiles_RegistersAllSixteenTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.ProfileOpen, Targets.ProfileClose, Targets.ProfileSave,
                Targets.ProfileSelectPrefix, Targets.ProfileDelete, Targets.ProfileDeleteScreen,
                Targets.ProfileDeleteCancel, Targets.ProfileEdit, Targets.ProfileHistory, Targets.ProfileNextUp,
                Targets.ProfileMeasures, Targets.ProfileColours, Targets.ProfileNew, Targets.ProfileCardPrefix,
                Targets.ProfileColourPrefix, Targets.ProfileEditCancel); // T111f5d2z1
        }

        [Fact]
        public void RegisterScene_RegistersAllFourteenTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.SceneCheckSkipped, Targets.SceneParamsOpen, Targets.SceneParamsSave,
                Targets.SceneParamsHeight, Targets.SceneParamsDiagonalStepPrefix, Targets.SceneSetupRequested,
                Targets.Scene3dOpen, Targets.SceneSetupNext, Targets.SceneSetupReady, Targets.SceneSetupRetry,
                Targets.SceneSetupRestart, Targets.SceneSetupKeep, Targets.SceneSetupFinish,
                Targets.SceneSetupDiagonalStepPrefix);
        }

        [Fact]
        public void RegisterMisc_RegistersAllSevenTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.TutorialOpen, Targets.TutorialSkip, Targets.SettingsOpen,
                Targets.SettingsMethodsPage, Targets.SettingsHoldPage, Targets.SettingsHoldStepPrefix,
                Targets.SettingsMethodTogglePrefix);
        }

        [Fact]
        public void RecordBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.RecordOpen("s1"));
            Execute(actions, Targets.RecordTake("s2"));
            Execute(actions, Targets.CameraPick(3));
            Execute(actions, Targets.CameraSecond(1));
            Execute(actions, Targets.ViewsCount(2));
            Execute(actions, Targets.RecommendOpen("s3"));
            Execute(actions, Targets.RecordDance); // константа семейства: ввидовой Show
            AssertCalls(node, "OpenRecordFromLibrary:s1", "OpenRecordFromCard:s2", "PickCardViewAndClose:3",
                "PickSecondView:1", "SetViewsCount:2", "OpenRecordFromLibrary:s3", "ShowScreen:Styles");
        }

        [Fact]
        public void LoginBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.DuoSolo("Left"));
            Execute(actions, Targets.DuoSlotAccept("Right"));
            Execute(actions, Targets.DuoSlotProfile("Left"));
            Execute(actions, Targets.DuoSlotNewProfile("Right"));
            Execute(actions, Targets.PlayersCount(2));
            Execute(actions, Targets.DuoPlay); // константа семейства
            AssertCalls(node, "EnterSolo:Left", "AcceptDuoSlot:Right", "OpenDuoSlotProfiles:Left",
                "OpenDuoSlotNewProfile:Right", "SetPlayersCount:2", "EnterDuo");
        }

        [Fact]
        public void ProfilesSelectBuilder_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.ProfileSelect("p7"));
            Execute(actions, Targets.ProfileOpen); // константа семейства
            AssertCalls(node, "SelectProfile:p7", "OpenProfiles");
        }

        [Fact]
        public void SceneBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.SceneParamsDiagonalStep("2.5"));
            Execute(actions, Targets.SceneSetupDiagonalStep("3.5"));
            Execute(actions, Targets.SceneCheckSkipped); // константа семейства
            AssertCalls(node, "SelectSceneParamsDiagonal:2.5", "SelectSceneSetupDiagonal:3.5", "SkipSceneCheck");
        }

        [Fact]
        public void MiscBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.SettingsHoldStep(-1));
            Execute(actions, Targets.SettingsMethodToggle("NodOn"));
            Execute(actions, Targets.SettingsOpen); // константа семейства
            AssertCalls(node, "ApplyHoldStep:-1", "ToggleSettingsMethod:NodOn", "ShowSettingsScreen");
        }
    }
}
