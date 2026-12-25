// T111f5d2a3: безоконная проверка регистраций действий строк Press целей до игры пяти
// семейств (specs/player/trial-architecture.md:341): настоящий реестр FlowActions, узел —
// заглушка. Имена регистраций совпадают с ключами целей таблицы (константы и приставки
// строителей с двоеточием), строители зовут метод узла с тем же аргументом. Окно не
// создаётся: регистрации стоят в статических методах файлов семейств.

using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public class FlowPreGameActionsTests
    {
        // Заглушка узла NodeStub вынесена в FlowPreGameActionsStubNode.cs (T111f5d2zD).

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
        public void RegisterRecord_RegistersAllTwentyOneTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.RecordDance, Targets.RecordOpenPrefix, Targets.RecordTakePrefix,
                Targets.RecordStart, Targets.RecordCamera, Targets.PreviewWatch, Targets.PreviewDance,
                Targets.PreviewDoneDance, Targets.PreviewDoneLibrary, Targets.CameraPickPrefix,
                Targets.CameraSecondPrefix, Targets.CameraViews, Targets.CameraMain, Targets.ViewsCountPrefix,
                Targets.RecommendOpenPrefix, Targets.RecordGenrePrefix, Targets.RecordClassBasic,
                Targets.RecordClassAdvanced, Targets.RecordClassFull, Targets.CameraSecondRow, // T111f5d2z1
                Targets.CameraRowBack); // T111f4c: Back и Cancel шагов «Ракурса»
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
        public void RegisterScene_RegistersAllThirteenTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.SceneCheckSkipped, Targets.SceneParamsOpen, Targets.SceneParamsSave,
                Targets.SceneParamsHeight, Targets.SceneParamsDiagonalStepPrefix, Targets.SceneSetupRequested,
                Targets.Scene3dOpen, Targets.SceneSetupNext, Targets.SceneSetupPoints, // T111f4d: действие строк шагов Ready и Retry
                Targets.SceneSetupRestart, Targets.SceneSetupKeep, Targets.SceneSetupFinish,
                Targets.SceneSetupDiagonalStepPrefix);
            Assert.False(actions.IsRegistered(Targets.SceneSetupReady), "снято (T111f4d): строка Ready зовёт SceneSetup.Points");
            Assert.False(actions.IsRegistered(Targets.SceneSetupRetry), "снято (T111f4d): строка Retry зовёт SceneSetup.Points");
        }

        [Fact]
        public void RegisterMisc_RegistersAllEightTargets()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.TutorialOpen, Targets.TutorialStep, Targets.TutorialFinish,
                Targets.SettingsOpen, Targets.SettingsMethodsPage, Targets.SettingsHoldPage,
                Targets.SettingsHoldStepPrefix, Targets.SettingsMethodTogglePrefix); // T111f4f: действия Tutorial.Step и Tutorial.Finish вместо цели Tutorial.Skip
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
