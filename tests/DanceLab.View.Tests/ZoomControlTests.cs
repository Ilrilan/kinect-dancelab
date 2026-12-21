// T111f8m: безоконные проверки подвида ползунка кадра ZoomControl
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт ползунок 1..3 и значение; SetZoom пишет подпись и не поднимает событие
// (защита от повторной записи); смена ползунка рукой поднимает ZoomSelected.
// Поток STA (StaRunner), окно не создаётся — как в PauseCameraScreensTests.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид ползунка кадра (T111f8m): построение, SetZoom, ZoomSelected.</summary>
    public class ZoomControlTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<ZoomControl> body)
        {
            StaRunner.Run(() =>
            {
                var zoom = new ZoomControl();
                Assert.NotNull(zoom.Build());
                body(zoom);
            });
        }

        /// <summary>(а) Построение даёт ползунок 1..3 с шагом 0,1 и подпись значения.</summary>
        [Fact]
        public void Build_GivesSlider_AndValueText()
        {
            Run((zoom) =>
            {
                var slider = Assert.IsType<Slider>(zoom.SliderElement);
                Assert.Equal(1, slider.Minimum);
                Assert.Equal(3, slider.Maximum);
                Assert.Equal(0.1, slider.TickFrequency, 10);
                Assert.Equal("x1.0", ((TextBlock)zoom.ValueTextElement).Text);
            });
        }

        /// <summary>(б) SetZoom пишет подпись и ставит ползунок, но не поднимает ZoomSelected
        /// (защита от повторной записи).</summary>
        [Fact]
        public void SetZoom_WritesText_WithoutRaisingEvent()
        {
            Run((zoom) =>
            {
                var raised = new List<double>();
                zoom.ZoomSelected += (sender, value) => raised.Add(value);
                zoom.SetZoom(2.5);
                Assert.Equal("x2.5", ((TextBlock)zoom.ValueTextElement).Text);
                Assert.Empty(raised);
            });
        }

        /// <summary>(в) Смена ползунка рукой поднимает ZoomSelected с округлённым значением.</summary>
        [Fact]
        public void SliderChange_RaisesZoomSelected()
        {
            Run((zoom) =>
            {
                var raised = new List<double>();
                zoom.ZoomSelected += (sender, value) => raised.Add(value);
                ((Slider)zoom.SliderElement).Value = 1.5;
                Assert.Equal(new List<double> { 1.5 }, raised);
            });
        }
    }
}
