using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт 14: пустой путь файла сцены — сохранение не делает ничего (S110).</summary>
        [Fact]
        public void SaveScene_EmptyPath_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.SaveScene();
                Assert.Empty(view.Calls);
                Assert.DoesNotContain(view.Calls, c => c.StartsWith("SayDebug"));
                Assert.Equal(0, host.SceneWrites);
            });
        }
    }
}
