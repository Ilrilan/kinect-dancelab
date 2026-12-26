// RecordSpeedBandTests.cs — полоса скорости карточки записи без окна (T111f8sl26, S145,
// T110y2): элементы полосы по ступеням с командами «Ракурс ›» и «Старт», подсветка выбранной
// ступени и скорость вне ступеней; ступени несут команду Press с целью Speed:<значение>
// (T111f11c, S5). WPF-кнопки требуют STA: факты подсветки через StaRunner, окно не создаётся.
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordSpeedBandTests
    {
        private static readonly (string Text, double Speed)[] Steps =
        {
            ("0,5×", 0.5),
            ("1×", 1.0),
            ("1,5×", 1.5),
            ("2×", 2.0),
        };

        [Fact]
        public void Items_SpeedStepsThenCameraAndStart()
        {
            var items = RecordSpeedBand.Items(Steps, 1.0);

            Assert.Equal(6, items.Length);
            Assert.Equal("0,5×", items[0].Text);
            Assert.Equal("1×", items[1].Text);
            Assert.Equal("Ракурс ›", items[4].Text);
            Assert.Equal("Старт", items[5].Text);
            Assert.True(items[5].Selected); // «Старт» — главная кнопка: акцент всегда
        }

        [Fact]
        public void Items_SpeedStepsCarryPressCommand()
        {
            var items = RecordSpeedBand.Items(Steps, null);

            for (var i = 0; i < 4; i++)
            {
                Assert.Equal(CommandKind.Press, items[i].Kind);
                Assert.Equal(Targets.Speed(Steps[i].Speed), items[i].Target);
                Assert.Null(items[i].Click); // ступень — команда таблицы, своего обработчика нет
            }
        }

        [Fact]
        public void Items_MarksCurrentSpeedSelected()
        {
            var items = RecordSpeedBand.Items(Steps, 1.5);

            Assert.True(items[2].Selected);
            Assert.False(items[0].Selected);
            Assert.False(items[3].Selected);
        }

        [Fact]
        public void Items_SpeedOffStepsSelectsNone()
        {
            var items = RecordSpeedBand.Items(Steps, 0.7);

            for (var i = 0; i < 4; i++)
            {
                Assert.False(items[i].Selected); // скорость вне ступеней: не подсвечена ни одна
            }

            Assert.True(items[5].Selected); // «Старт» подсвечен всегда
        }

        [Fact]
        public void Highlight_MarksMatchingStepOnAccent()
        {
            StaRunner.Run(() =>
            {
                var current = new Button();
                var other = new Button();
                var buttons = new List<(Button Button, double Step)> { (current, 1.0), (other, 2.0) };

                RecordSpeedBand.Highlight(buttons, 1.0);

                Assert.Equal(GameStyle.AccentColor, ((SolidColorBrush)current.Background).Color);
                Assert.Equal(GameStyle.ButtonColor, ((SolidColorBrush)other.Background).Color);
            });
        }

        [Fact]
        public void Highlight_SpeedOffStepsMarksNone()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                var buttons = new List<(Button Button, double Step)> { (button, 1.0) };

                RecordSpeedBand.Highlight(buttons, 0.7);

                Assert.Equal(GameStyle.ButtonColor, ((SolidColorBrush)button.Background).Color);
            });
        }
    }
}
