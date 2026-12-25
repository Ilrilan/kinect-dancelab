// T111f4b4: факты семейства Misc частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        [Fact]
        public void RegisterMisc_RegistersFamilyActions()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.TutorialOpen, Targets.TutorialStep, Targets.TutorialFinish,
                Targets.SettingsOpen, Targets.SettingsMethodsPage, Targets.SettingsHoldPage,
                Targets.SettingsHoldStepPrefix, Targets.SettingsMethodTogglePrefix); // T111f4f: действия Tutorial.Step и Tutorial.Finish вместо цели Tutorial.Skip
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
