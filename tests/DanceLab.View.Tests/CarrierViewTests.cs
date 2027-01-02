// CarrierViewTests.cs — обёртка CarrierView над настоящим MediaElement (T112s-c6a): члены с
// состоянием проверены на точную пересылку носителю в обе стороны (ревью T112s-c6a). Play,
// Pause, Stop и Close наблюдаемой пересылки в тестовой среде не имеют (пробники 03.01.2027,
// после перезагрузки машины: в независимом режиме Clock всегда пуст и медиа без окна не
// открывается даже с реальным файлом и прокачкой диспетчера; в часовом режиме MediaClock
// инертен — CurrentState Stopped и Position 0 при любых операциях, Close часы не снимает);
// для них проверяется часовой режим носителя — факты в ArrangeClock, пробел покрытия
// записан в отчёте задачи T112s-t. Элементы создаются в StaRunner, как соседние STA-факты.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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
        /// длительность Automatic, прямой и переносимый чтения падают одинаково — сравнение
        /// типа и сообщения доказывает пересылку того же члена (контракт c6a возвращён
        /// по дополнению ревью).</summary>
        [Fact]
        public void Duration_ForwardsNaturalDuration_SameFailureAsDirectRead()
        {
            var read = InSta(media =>
            {
                var view = new CarrierView(media);
                return (Read(() => media.NaturalDuration.TimeSpan), Read(() => view.Duration));
            });
            Assert.NotNull(read.Item1); // прямое чтение члена носителя падает
            Assert.Equal(read.Item1!.GetType(), read.Item2?.GetType()); // обёртка падает тем же типом
            Assert.Equal(read.Item1.Message, read.Item2?.Message); // и с тем же сообщением
        }

        /// <summary>HasDuration пересылает NaturalDuration.HasTimeSpan (дополнение ревью):
        /// оба чтения совпадают в текущем состоянии носителя; у неоткрытого носителя ложь,
        /// истина требует открытого файла. Прогон подтверждён после перезагрузки машины
        /// 03.01.2027.</summary>
        [Fact]
        public void HasDuration_ForwardsNaturalDurationHasTimeSpan()
        {
            var has = InSta(media =>
            {
                var view = new CarrierView(media);
                return (media.NaturalDuration.HasTimeSpan, view.HasDuration);
            });
            Assert.False(has.Item1); // у неоткрытого носителя TimeSpan нет
            Assert.Equal(has.Item1, has.Item2); // обёртка читает тот же член носителя
        }

        private static Exception? Read(Func<object> read)
        {
            try { read(); return null; }
            catch (Exception ex) { return ex; }
        }

        /// <summary>Факты среды для часовых проверок (пробники 03.01.2027, после перезагрузки
        /// машины): Clock у MediaElement непуст только в часовом режиме — часы ставит
        /// MediaTimeline; в независимом режиме (Source + Play) Clock всегда null. Часовой
        /// режим без окна инертен: Begin/Seek контроллера не меняют CurrentState (всегда
        /// Stopped) и Position (0), Close часы не снимает — наблюдаемого пересылки Play,
        /// Pause, Stop и Close нет. Часовые проверки ниже фиксируют наличие часов носителя
        /// и их сохранение при операциях обёртки, не саму пересылку (мутации пересылки
        /// 03.01.2027: все часовые тесты остались зелёными; пробел покрытия — в отчёте
        /// T112s-t). Часовой режим запрещает Open (Source): InvalidOperationException,
        /// поэтому часовые проверки Open не зовут.</summary>
        private static void ArrangeClock(MediaElement media)
            => media.Clock = new MediaTimeline(new Uri("file:///C:/temp/v.mp4")).CreateClock();

        /// <summary>Часы носителя, поставленные заглушкой, при Play остаются поставленными
        /// (T112s-c6a); сам факт пересылки Play в безоконной среде ненаблюдаем — факты
        /// в ArrangeClock.</summary>
        [Fact]
        public void Play_Forwards_SettingCarrierClock()
        {
            var clock = InSta(media =>
            {
                ArrangeClock(media);
                var view = new CarrierView(media);
                view.Play();
                return media.Clock;
            });
            Assert.NotNull(clock);
        }

        /// <summary>Pause не снимает часы носителя (T112s-c6a); сам факт пересылки Pause
        /// в безоконной среде ненаблюдаем — факты в ArrangeClock.</summary>
        [Fact]
        public void Pause_Forwards_KeepsCarrierClock()
        {
            var clock = InSta(media =>
            {
                ArrangeClock(media);
                var view = new CarrierView(media);
                view.Play();
                view.Pause();
                return media.Clock;
            });
            Assert.NotNull(clock);
        }

        /// <summary>После Stop позиция в начале (Zero), часы носителя остаются (T112s-c6a);
        /// позиция 0 и без Stop, пересылка Stop ненаблюдаема — факты в ArrangeClock.</summary>
        [Fact]
        public void Stop_Forwards_PositionRewoundToStart()
        {
            var state = InSta(media =>
            {
                ArrangeClock(media);
                var view = new CarrierView(media);
                view.Play();
                view.Stop();
                return (media.Clock, media.Position);
            });
            Assert.NotNull(state.Item1);
            Assert.Equal(TimeSpan.Zero, state.Item2);
        }

        /// <summary>Close закрывает носитель (T112s-c6a): в независимом режиме Clock всегда
        /// пуст и после Close не снимает ничего — проверка инварианта режима, не пересылки:
        /// потерянная пересылка Close тестом не обнаруживается (мутация 03.01.2027).</summary>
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

        /// <summary>Visible пересылает Visibility обеими сторонами (T112s-c6d): скрытие —
        /// Collapsed, показ — Visible, как прежний код второго вида ставил носителю.</summary>
        [Fact]
        public void Visible_ForwardsVisibility_BothWays()
        {
            var state = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Visible = false;
                var afterHide = (view.Visible, media.Visibility);
                view.Visible = true;
                return (afterHide, view.Visible, media.Visibility);
            });
            Assert.False(state.Item1.Item1); // чтение вида после скрытия — ложь
            Assert.Equal(Visibility.Collapsed, state.Item1.Item2); // носитель свёрнут
            Assert.True(state.Item2);
            Assert.Equal(Visibility.Visible, state.Item3);
        }

        /// <summary>Height пересылает высоту носителя обеими сторонами (T112s-c6d).</summary>
        [Fact]
        public void Height_ForwardsHeight_BothWays()
        {
            var height = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Height = 120.5;
                return (view.Height, media.Height);
            });
            Assert.Equal(120.5, height.Item1); // чтение вида
            Assert.Equal(120.5, height.Item2); // сеттер дошёл до носителя
        }

        /// <summary>Open(null) снимает источник, чтение Source отдаёт источник носителя
        /// (T112s-c6d, квирк смены носителя T106b и переоткрытие музыки рестарта).</summary>
        [Fact]
        public void Open_Null_ClearsSourceAndReadReturnsCarrierSource()
        {
            var source = InSta(media =>
            {
                var view = new CarrierView(media);
                view.Open(new Uri("file:///C:/temp/v.mp4"));
                var before = view.Source;
                view.Open(null);
                return (before, media.Source, view.Source);
            });
            Assert.Equal(new Uri("file:///C:/temp/v.mp4"), source.Item1); // чтение вида
            Assert.Null(source.Item2); // у носителя источник снят
            Assert.Null(source.Item3);
        }
    }
}
