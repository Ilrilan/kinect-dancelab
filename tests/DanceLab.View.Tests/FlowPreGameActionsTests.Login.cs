// T111f4b4: факты семейства Login частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        [Fact]
        public void RegisterLogin_RegistersFamilyActions()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.LoginThisIsMe, Targets.LoginNewProfile, Targets.RemeasureMeasures,
                Targets.DuoPlay, Targets.DuoJoin, Targets.DuoConfirm, Targets.DuoDecline, Targets.DuoSoloPrefix,
                Targets.DuoSlotAcceptPrefix, Targets.DuoSlotProfilePrefix, Targets.DuoSlotNewProfilePrefix,
                Targets.PlayersCountPrefix);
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
    }
}
