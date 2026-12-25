// T111f4b4: факты семейства Profiles частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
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
    }
}
