// Группа «Shake» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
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
        public void ShakeDisabled_NoEvent_NoPhantomAfterEnable()
        {
            var (controller, _) = Setup(Only(nod: true, shake: false, sideArm: true, foot: true, cursorHold: true));
            var shakes = 0;
            controller.Shake += () => shakes++;

            Stance(controller, 30); // пауза стойкой перед покачиванием (как в GestureHeadTests)

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            Assert.Equal(0, shakes);

            // включённое покачивание работает, как прежде: пауза стойкой длиннее кулдауна
            // трекера (CooldownSec 0,8 с) и окна покачивания (ShakeWindowSec 1,4 с)
            controller.Methods = ConfirmMethods.All;
            Stance(controller, 60);
            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            Assert.Equal(1, shakes);
        }
    }
}
