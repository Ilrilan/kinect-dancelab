// Группа «Debug» файла GestureSideArmFootInputTests.cs (разборка T111f8u6):
// сценарий исходного файла — см. шапку GestureSideArmFootInputTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class GestureSideArmFootInputTests : IDisposable
    {
        [Fact]
        public void DebugMode_NoCommands_InputLinesFromController()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Debug);

            Stance(controller);
            SideArmOut(controller, SideArmConfirmFrames);
            Stance(controller);
            FootExtended(controller, FootSide.Right, 40);

            Assert.Empty(commands); // в отладочном оформлении источники команд не подают (К3)

            var whats = ParseAll(journal.Path).Where(l => l.Kind == "input").Select(l => l.What).ToArray();
            Assert.Contains("side-arm", whats);
            Assert.Contains("foot", whats);
            journal.Dispose();
            source.Dispose();
        }
    }
}
