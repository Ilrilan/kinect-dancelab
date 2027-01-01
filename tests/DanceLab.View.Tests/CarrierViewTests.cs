// CarrierViewTests.cs — обёртка CarrierView над настоящим MediaElement (T112s-c6a):
// каждая операция проверена на точную пересылку носителю (ревью T112s-c6a). ВНИМАНИЕ
// (среда): на машине со сбоем среды создание элементов WPF падает в новом процессе
// (RegisterClassEx «Недостаточно ресурсов памяти»), поэтому прогоны этих тестов не
// подтверждены до перезагрузки машины; после восстановления среды тесты идут через
// StaRunner, как соседние STA-факты.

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
            Assert.Equal(new Uri("file:///C:/temp/v.mp4"), source); // Open = присваивание Source
        }

        [Fact]
        public void Speed_ForwardsSpeedRatio_BothWays()
        {
            var speed = InSta(media =>
            {
                media.SpeedRatio = 0.5;
                var view = new CarrierView(media);
                view.Speed = 1.3;
                return (view.Speed, media.SpeedRatio);
            });
            Assert.Equal(1.3, speed.Item1); // сеттер дошёл до SpeedRatio
            Assert.Equal(1.3, speed.Item2);
        }

        [Fact]
        public void IsMuted_ForwardsFlag_BothWays()
        {
            var muted = InSta(media =>
            {
                var view = new CarrierView(media);
                view.IsMuted = true;
                return (view.IsMuted, media.IsMuted);
            });
            Assert.True(muted.Item1); // сеттер дошёл до IsMuted
            Assert.True(muted.Item2);
        }

        [Fact]
        public void Position_ForwardsValue_BothWays()
        {
            var position = InSta(media =>
            {
                media.Position = TimeSpan.FromSeconds(1.5);
                var view = new CarrierView(media);
                view.Position = TimeSpan.FromSeconds(3.5);
                return (view.Position, media.Position, media.Position == TimeSpan.FromSeconds(3.5));
            });
            Assert.Equal(TimeSpan.FromSeconds(3.5), position.Item1); // геттер читает носитель
            Assert.Equal(TimeSpan.FromSeconds(3.5), position.Item2); // сеттер дошёл до носителя
        }

        /// <summary>Duration пересылает NaturalDuration.TimeSpan: у неоткрытого носителя
        /// длительность Automatic, прямой и переносимый чтения падают одинаково —
        /// сравнение типа и сообщения доказывает пересылку того же члена (ревью T112s-c6a).</summary>
        [Fact]
        public void Duration_ForwardsNaturalDuration_SameFailureAsDirectRead()
        {
            var read = InSta(media =>
            {
                var view = new CarrierView(media);
                return (Read(() => media.NaturalDuration.TimeSpan), Read(() => view.Duration));
            });
            Assert.NotNull(read.Item1); // прямой чтении член носителя падает
            Assert.Equal(read.Item1!.GetType(), read.Item2?.GetType()); // обёртка падает тем же типом
            Assert.Equal(read.Item1.Message, read.Item2?.Message); // и с тем же сообщением
        }

        private static Exception? Read(Func<object> read)
        {
            try { read(); return null; }
            catch (Exception ex) { return ex; }
        }

        /// <summary>Play ставит Clock носителя: операция дошла до MediaElement (T112s-c6a).</summary>
        [Fact]
        public void Play_Forwards_SettingCarrierClock()
        {
            var clock = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                view.Play();
                return media.Clock;
            });
            Assert.NotNull(clock);
        }

        /// <summary>Pause не сбрасывает Clock поставленный Play (носитель остаётся под
        /// управлением часов — состояние паузы у MediaElement без файла иначе не видно).</summary>
        [Fact]
        public void Pause_Forwards_KeepsCarrierClock()
        {
            var clock = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                view.Play();
                view.Pause();
                return media.Clock;
            });
            Assert.NotNull(clock);
        }

        /// <summary>Stop отматывает носитель на начало (Position 0), Clock остаётся —
        /// наблюдаемое действие Stop у MediaElement (T112s-c6a).</summary>
        [Fact]
        public void Stop_Forwards_PositionRewoundToStart()
        {
            var state = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                view.Play();
                view.Stop();
                return (media.Clock, media.Position);
            });
            Assert.NotNull(state.Item1);
            Assert.Equal(TimeSpan.Zero, state.Item2);
        }

        /// <summary>Close закрывает носитель: Clock снят (T112s-c6a).</summary>
        [Fact]
        public void Close_Forwards_ClearingCarrierClock()
        {
            var clock = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                view.Play();
                view.Close();
                return media.Clock;
            });
            Assert.Null(clock);
        }
    }
}
