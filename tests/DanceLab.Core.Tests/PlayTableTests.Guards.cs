using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
public partial class PlayTableTests
    {

        /// <summary>(и, B2) PlayerFlow.Guards содержит все три имени семейства рестарта
        /// и старта (полный набор из девяти имён держит факт Guards_NamedByStageB, B1).</summary>
        [Fact]
        public void Guards_AreTheRestartFamilyNames()
        {
            foreach (var name in new[] { PlayGuards.GateWanted, PlayGuards.CountdownRunning, PlayGuards.CountdownNotLastTick })
            {
                Assert.Contains(name, PlayerFlow.Guards);
            }
        }

        /// <summary>(п) PlayerFlow.Guards как множество равно всем открытым константам
        /// классов условий (GuardNames.All(), T111f4b4: отражение по PlayGuards и
        /// PreGameGuards, рукописного набора нет): таблица называет условия только
        /// константами, и каждая константа условия используется таблицей.</summary>
        [Fact]
        public void Guards_NamedByStageB()
        {
            Assert.Equal(
                GuardNames.All(),
                new HashSet<string>(PlayerFlow.Guards));
        }
    }
}
