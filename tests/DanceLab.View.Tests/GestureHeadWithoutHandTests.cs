using System;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ответа головой при опущенной руке (T110i3, specs/player/trial-scene.md,
    /// S76, S121): GestureController.Step с живой плоскостью экрана и стойкой без указывающей
    /// руки (PointingHand.None) считает кивок и покачивание, как без плоскости: кивок зовёт
    /// FreeNod ровно по переднему фронту, покачивание зовёт Shake (сигнал «нет» экранов-вопросов),
    /// курсор остаётся скрытым, ореолов и выбора нет, PointingChanged не зовётся. Позы строит
    /// GestureDemo.Nod и GestureDemo.Shake: руки стойки внизу. Окно не создаётся (StaRunner).
    /// </summary>
    public class GestureHeadWithoutHandTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        [Fact]
        public void Step_WithScreen_NodAndShakeWithoutHand_FireSignals_CursorStaysHidden()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var freeNods = 0;
                var shakes = 0;
                var activations = 0;
                var pointingChanges = 0;
                controller.FreeNod += () => freeNods++;
                controller.Shake += () => shakes++;
                controller.Activated += _ => activations++;
                controller.PointingChanged += () => pointingChanges++;
                var noTargets = Array.Empty<GestureTarget>();
                var screen = GestureDemo.Scene; // живая плоскость экрана сцены (T110i3)

                // стойка при живой плоскости: указывающей руки нет, курсор не появляется
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, screen);
                }

                Assert.Equal(0, freeNods);
                Assert.Equal(0, shakes);
                Assert.Equal(0, pointingChanges);
                Assert.False(controller.CursorVisible);

                // кивок стойкой (руки внизу) при живой плоскости: ровно один FreeNod (S121)
                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, screen);
                }

                Assert.Equal(1, freeNods);
                Assert.Equal(0, activations);
                Assert.False(controller.CursorVisible, "без указывающей руки курсора нет");
                Assert.False(controller.HasTarget, "без указывающей руки выбора нет");
                Assert.Empty(controller.HaloBounds);

                // возврат в стойку: взвод переднего фронта и кулдаун кива (0,8 с)
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, screen);
                }

                // покачивание стойкой: две стороны в окне — один сигнал «нет» (S76)
                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(0.10), noTargets, RootWidth, RootHeight, screen);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(-0.10), noTargets, RootWidth, RootHeight, screen);
                }

                Assert.Equal(1, shakes);
                Assert.Equal(1, freeNods); // кивков больше не было
                Assert.Equal(0, activations);
                Assert.False(controller.CursorVisible);
                Assert.Empty(controller.HaloBounds);
                Assert.Equal(0, pointingChanges); // курсор не появлялся и не пропадал
            });
        }
    }
}
