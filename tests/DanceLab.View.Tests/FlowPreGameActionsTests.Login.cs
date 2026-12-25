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
                Targets.PlayersCountPrefix,
                Targets.LoginRitualRestart, Targets.LoginRitualResult, Targets.LoginEnter, // T111f4: строки события LoginOutcome
                Targets.LoginRemeasureDone); // T111f4: событие шага Remeasure
        }

        /// <summary>T111f4 (шаг второй): действия строк события LoginOutcome зовут узла.</summary>
        [Fact]
        public void LoginStepRowActions_CallNode()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.LoginRitualRestart);
            Execute(actions, Targets.LoginRitualResult);
            Execute(actions, Targets.LoginEnter);
            Execute(actions, Targets.LoginRemeasureDone);
            AssertCalls(node, "RitualRestart", "RitualResult", "RitualEnter", "RitualRemeasured");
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
