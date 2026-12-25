// Группа «Defaults» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
// сценарий исходного файла — см. шапку ConfirmMethodsMaskTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ConfirmMethodsMaskTests : IDisposable
    {
        [Fact]
        public void Defaults_AllMethodsEnabled()
        {
            var controller = new GestureController();

            Assert.True(controller.Methods.Nod);
            Assert.True(controller.Methods.Shake);
            Assert.True(controller.Methods.SideArm);
            Assert.True(controller.Methods.Foot);
            Assert.True(controller.Methods.CursorHold);
        }
    }
}
