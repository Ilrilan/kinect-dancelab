// T111f4b4: факты семейства Profiles частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел. T111f4: регистрация
// пятнадцати условий закрытия списка (RegisterProfilesFlowGuards) и вычисление
// условия без окна.

using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        /// <summary>Экраны возврата списка с их условиями (T111f4): вне поддерева
        /// профилей, кроме Login. Условия — публичные константы PreGameGuards: помощник
        /// ProfilesReturn даёт константу по экрану, но internal и видна только тестам
        /// ядра (CoreTestsVisibility.cs).</summary>
        internal static readonly (PreGameScreen Screen, string Guard)[] ProfileReturnScreens =
        {
            (PreGameScreen.Menu, PreGameGuards.ProfilesReturnMenu),
            (PreGameScreen.Styles, PreGameGuards.ProfilesReturnStyles),
            (PreGameScreen.Records, PreGameGuards.ProfilesReturnRecords),
            (PreGameScreen.Record, PreGameGuards.ProfilesReturnRecord),
            (PreGameScreen.Camera, PreGameGuards.ProfilesReturnCamera),
            (PreGameScreen.Views, PreGameGuards.ProfilesReturnViews),
            (PreGameScreen.PreviewOffer, PreGameGuards.ProfilesReturnPreviewOffer),
            (PreGameScreen.PreviewDone, PreGameGuards.ProfilesReturnPreviewDone),
            (PreGameScreen.Tutorial, PreGameGuards.ProfilesReturnTutorial),
            (PreGameScreen.SceneCheck, PreGameGuards.ProfilesReturnSceneCheck),
            (PreGameScreen.SceneParams, PreGameGuards.ProfilesReturnSceneParams),
            (PreGameScreen.SceneSetup, PreGameGuards.ProfilesReturnSceneSetup),
            (PreGameScreen.Scene3d, PreGameGuards.ProfilesReturnScene3d),
            (PreGameScreen.Settings, PreGameGuards.ProfilesReturnSettings),
            (PreGameScreen.Stub, PreGameGuards.ProfilesReturnStub),
        };

        [Fact]
        public void RegisterProfiles_RegistersFamilyActions()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.ProfileOpen, Targets.ProfileClose, Targets.ProfileSave,
                Targets.ProfileSelectPrefix, Targets.ProfileDelete, Targets.ProfileDeleteScreen,
                Targets.ProfileDeleteCancel, Targets.ProfileEdit, Targets.ProfileHistory, Targets.ProfileNextUp,
                Targets.ProfileMeasures, Targets.ProfileColours, Targets.ProfileNew, Targets.ProfileCardPrefix,
                Targets.ProfileColourPrefix, Targets.ProfileEditCancel); // T111f5d2z1
        }

        [Fact]
        public void ProfilesSelectBuilder_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.ProfileSelect("p7"));
            Execute(actions, Targets.ProfileOpen); // константа семейства
            AssertCalls(node, "SelectProfile:p7", "OpenProfiles");
        }

        /// <summary>(T111f4) RegisterProfilesFlowGuards регистрирует все 15 условий
        /// закрытия списка, по одному на экран возврата; реестр FlowGuards даёт
        /// вычисление условия без окна: с адресом возврата Menu истину даёт только
        /// ProfilesReturnMenu.</summary>
        [Fact]
        public void RegisterProfilesFlowGuards_Registers15_ReturnMenuComputes()
        {
            var node = new NodeStub { ProfileReturnScreen = PreGameScreen.Menu };
            var guards = new FlowGuards();
            MainWindow.RegisterProfilesFlowGuards(guards, node);

            Assert.Equal(15, ProfileReturnScreens.Length);
            foreach (var (screen, guard) in ProfileReturnScreens)
            {
                Assert.True(guards.IsRegistered(guard), "не зарегистрировано: " + guard);
                var step = new FlowStep(
                    FlowState.PreGame(PreGameScreen.Profiles),
                    new FlowCommand(CommandKind.Press, Targets.ProfileClose, FlowSource.Pointer),
                    FlowState.PreGame(screen),
                    Targets.ProfileClose,
                    guard);
                Assert.Equal(screen == PreGameScreen.Menu, guards.Pass(step));
            }
        }
    }
}
