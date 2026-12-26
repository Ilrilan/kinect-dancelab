using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsFeatureTests
    {
        /// <summary>Записывающая заглушка поверхности жестов: фича настроек пишет удержание
        /// и маску способов через ISettingsGestures (T111f7g2).</summary>
        private sealed class StubSettingsGestures : ISettingsGestures
        {
            public double HoldSecValue;
            public ConfirmMethods MethodsValue = null!;

            public double HoldSec { get => HoldSecValue; set => HoldSecValue = value; }

            public ConfirmMethods Methods { get => MethodsValue; set => MethodsValue = value; }
        }

        /// <summary>Применение настройки с другим удержанием (T111f7g2): заглушка получает
        /// новое удержание и новую маску способов через узкую поверхность.</summary>
        [Fact]
        public void ApplyTuning_WritesHoldAndMethodsThroughGestureSurface()
        {
            var gestures = new StubSettingsGestures(); // до применения: удержание 0, маска не записана
            host.GesturesValue = gestures;
            var next = new TuningSettings(4.5, nod: true, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false);

            feature.ApplyTuning(next);

            Assert.Equal(4.5, gestures.HoldSecValue);
            Assert.True(gestures.MethodsValue.Nod);
            Assert.True(gestures.MethodsValue.Shake);
            Assert.True(gestures.MethodsValue.SideArm);
            Assert.True(gestures.MethodsValue.Foot);
            Assert.True(gestures.MethodsValue.CursorHold);
        }

        /// <summary>Применение настройки (T111f7g2): вид получает через SetConfirmMethods
        /// ту же маску, что записана в заглушке, — фича читает маску обратно через поверхность.</summary>
        [Fact]
        public void ApplyTuning_GivesViewTheSameMethodsMask()
        {
            var gestures = new StubSettingsGestures();
            host.GesturesValue = gestures;

            feature.ApplyTuning(new TuningSettings(3.5, nod: true, shake: false, sideArm: true, foot: false, cursorHold: true, voice: true));

            var mask = Assert.Single(view.SetConfirmMethodsCalls);
            Assert.Equal(gestures.MethodsValue.Nod, mask.Nod);
            Assert.Equal(gestures.MethodsValue.Shake, mask.Shake);
            Assert.Equal(gestures.MethodsValue.SideArm, mask.SideArm);
            Assert.Equal(gestures.MethodsValue.Foot, mask.Foot);
            Assert.Equal(gestures.MethodsValue.CursorHold, mask.CursorHold);
        }

        /// <summary>Настоящий контроллер реализует поверхность (T111f7g2): запись удержания
        /// и маски через ISettingsGestures видна через конкретный класс.</summary>
        [Fact]
        public void GestureController_ImplementsSettingsGestures()
        {
            var controller = new GestureController();

            var surface = Assert.IsAssignableFrom<ISettingsGestures>(controller);
            surface.HoldSec = 2.25;
            surface.Methods = ConfirmMethods.All;

            Assert.Equal(2.25, controller.HoldSec);
            Assert.True(controller.Methods.Nod);
            Assert.True(controller.Methods.Shake);
            Assert.True(controller.Methods.SideArm);
            Assert.True(controller.Methods.Foot);
            Assert.True(controller.Methods.CursorHold);
        }
    }
}
