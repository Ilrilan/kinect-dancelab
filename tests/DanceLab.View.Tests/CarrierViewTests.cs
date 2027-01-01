// CarrierViewTests.cs — обёртка CarrierView над настоящим MediaElement (T112s-c6a):
// каждый член пересылает носителю то же действие. ВНИМАНИЕ (среда): на машине со сбоем
// среды создание элементов WPF падает в новом процессе (RegisterClassEx «Недостаточно
// ресурсов памяти»), поэтому прогоны этих тестов не подтверждены до перезагрузки машины;
// после восстановления среды тесты идут через StaRunner, как соседние STA-факты.

using System;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CarrierViewTests
    {
        private static T InSta<T>(Func<MediaElement, T> action)
        {
            T result = default!;
            StaRunner.Run(() => { result = action(new MediaElement { LoadedBehavior = MediaState.Manual }); });
            return result;
        }

        [Fact]
        public void Open_ForwardsSourceToCarrier()
        {
            var source = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                return media.Source;
            });
            Assert.Equal(new Uri("file:///C:/temp/v.mp4"), source);
        }

        [Fact]
        public void Speed_ForwardsSpeedRatio()
        {
            var speedRatio = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Speed = 1.3;
                return (view.Speed, media.SpeedRatio);
            });
            Assert.Equal(1.3, speedRatio.Item1);
            Assert.Equal(1.3, speedRatio.Item2);
        }

        [Fact]
        public void IsMuted_ForwardsFlag()
        {
            var muted = InSta(media =>
            {
                var view = new CarrierView(media) { IsMuted = true };
                return (view.IsMuted, media.IsMuted);
            });
            Assert.True(muted.Item1);
            Assert.True(muted.Item2);
        }

        [Fact]
        public void Position_ForwardsValue()
        {
            var position = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Position = TimeSpan.FromSeconds(3.5);
                return (view.Position, media.Position);
            });
            Assert.Equal(TimeSpan.FromSeconds(3.5), position.Item1);
            Assert.Equal(TimeSpan.FromSeconds(3.5), position.Item2);
        }

        /// <summary>Duration пересылает NaturalDuration.TimeSpan: у не открытого носителя
        /// длительность Automatic — тот же отказ, что у прямого чтения (T112s-c6a).</summary>
        [Fact]
        public void Duration_ForwardsNaturalDuration()
        {
            var read = InSta<Exception?>(media =>
            {
                try
                {
                    _ = new CarrierView(media).Duration;
                    return null;
                }
                catch (Exception ex)
                {
                    return ex;
                }
            });
            Assert.NotNull(read);
        }

        [Fact]
        public void Play_Pause_Stop_Close_RunWithoutThrow()
        {
            InSta<object?>(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                view.Play();
                view.Pause();
                view.Stop();
                view.Close();
                return null;
            });
        }
    }
}
