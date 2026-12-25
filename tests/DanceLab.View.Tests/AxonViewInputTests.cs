// T111f8ea6: тесты вынесенного ввода вращения аксонометрии AxonViewInput (из SceneCanvas.cs):
// клавиши и мышь меняют азимут и наклон вида, фокус и захват мыши передаются холсту.
// Окно не создаётся: цели ввода заменены заглушкой с записью поворотов и состояния захвата,
// поэтому STA не нужен (Key и Point не привязаны к потоку WPF).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AxonViewInputTests
    {
        private sealed class SiteStub
        {
            internal readonly List<(double Yaw, double Pitch)> Turns = new List<(double Yaw, double Pitch)>();
            internal bool Captured;

            internal AxonViewInput Input(bool axonMode = true)
            {
                return new AxonViewInput(
                    axonMode,
                    (dYaw, dPitch) => Turns.Add((dYaw, dPitch)),
                    () => { },
                    () => Captured = true,
                    () => Captured,
                    () => Captured = false);
            }
        }

        [Fact]
        public void ArrowKeys_RotateByFixedSteps()
        {
            var site = new SiteStub();
            var input = site.Input();

            Assert.True(input.KeyDown(Key.Left));
            Assert.True(input.KeyDown(Key.Right));
            Assert.True(input.KeyDown(Key.Up));
            Assert.True(input.KeyDown(Key.Down));

            Assert.Equal(4, site.Turns.Count);
            Assert.Equal((-10.0, 0.0), site.Turns[0]);
            Assert.Equal((10.0, 0.0), site.Turns[1]);
            Assert.Equal((0.0, 5.0), site.Turns[2]);
            Assert.Equal((0.0, -5.0), site.Turns[3]);
        }

        [Fact]
        public void OtherKey_IsNotHandled()
        {
            var site = new SiteStub();
            var input = site.Input();

            Assert.False(input.KeyDown(Key.A));
            Assert.Empty(site.Turns);
        }

        [Fact]
        public void InactiveCanvas_IgnoresKeyboardAndMouse()
        {
            var site = new SiteStub();
            var input = site.Input(axonMode: false);

            Assert.False(input.KeyDown(Key.Left));
            Assert.False(input.Press(new Point(10, 10)));
            Assert.False(input.Release());
            Assert.Empty(site.Turns);
            Assert.False(site.Captured);
        }

        [Fact]
        public void Press_CapturesAndDragsByFourthOfPixel()
        {
            var site = new SiteStub();
            var input = site.Input();

            Assert.True(input.Press(new Point(100, 50)));
            Assert.True(site.Captured);

            // 10 пикселей по горизонтали это 4 градуса азимута, 5 вверх это 2 градуса наклона
            Assert.True(input.Drag(new Point(110, 45)));
            Assert.Equal((4.0, 2.0), site.Turns[0]);

            // точка захвата следует за курсором: второй сдвиг считается от новой точки
            Assert.True(input.Drag(new Point(110, 45)));
            Assert.Equal((0.0, 0.0), site.Turns[1]);
        }

        [Fact]
        public void Drag_WithoutPress_IsIgnored()
        {
            var site = new SiteStub();
            var input = site.Input();

            Assert.False(input.Drag(new Point(200, 20)));
            Assert.Empty(site.Turns);
        }

        [Fact]
        public void Release_StopsDragAndReleasesCapture()
        {
            var site = new SiteStub();
            var input = site.Input();

            input.Press(new Point(0, 0));
            Assert.True(input.Release());
            Assert.False(site.Captured);

            // после отпускания драг не работает, повторное отпускание остаётся обработанным
            Assert.False(input.Drag(new Point(50, 50)));
            Assert.True(input.Release());
            Assert.Empty(site.Turns);
        }
    }
}
