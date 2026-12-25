// Группа «Dispose» файла GestureSideArmFootInputTests.cs (разборка T111f8u6):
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
        public void Dispose_Unsubscribes_NoCommands_ControllerLinesRemain()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            source.Dispose(); // подписки источника сняты
            commands.Clear();
            SideArmOut(controller, SideArmConfirmFrames);
            Stance(controller);
            FootExtended(controller, FootSide.Right, 40);

            Assert.Empty(commands); // команды нет: источник отписан

            // строки ввода пишет контроллер (владелец), они остаются и не дублируются источником
            Assert.StartsWith("вторая рука в сторону; ", SingleInput(journal, "side-arm").Details);
            Assert.StartsWith("нога правая; ", SingleInput(journal, "foot").Details);
            journal.Dispose();
        }
    }
}
