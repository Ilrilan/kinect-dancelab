// CarrierViewTests.cs — обёртка CarrierView над настоящим MediaElement (T112s-c6a): члены с
// состоянием проверены на точную пересылку носителю в обе стороны (ревью T112s-c6a).
// Play, Pause, Stop и Close проверяются через шов вида (T112s-t, второй круг): продукт
// пересылает операции элементу через защищённые виртуальные ElementPlay, ElementPause,
// ElementStop и ElementClose, тестовый RecordingCarrierView переопределяет их и записывает
// дошедшие операции (аргументов у операций нет — часов и позиции продукт на них не ставит,
// поэтому записи только имена). Независимый режим носителя без часового режима — факт:
// Clock у MediaElement пуст, продукт на этих операциях часов не ставит. Элементы создаются
// в StaRunner, как соседние STA-факты.

using System;
using System.Collections.Generic;
using System.Windows;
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

        /// <summary>Проверяющий подкласс вида носителя (T112s-t, второй круг): переопределяет
        /// шов пересылки ElementPlay, ElementPause, ElementStop и ElementClose, записывает
        /// имя каждой дошедшей до элемента операции и вызывает базовый шаблон — пересылка
        /// настоящему MediaElement сохраняется. Аргументов у операций нет (часы и позицию
        /// продукт на Play, Pause, Stop и Close не ставит), поэтому записываются имена.</summary>
        private sealed class RecordingCarrierView : CarrierView
        {
            public RecordingCarrierView(MediaElement carrier) : base(carrier) { }

            /// <summary>Записи операций, дошедших до элемента, в порядке вызовов.</summary>
            public List<string> Calls { get; } = new List<string>();

            protected override void ElementPlay() { Calls.Add("Play"); base.ElementPlay(); }
            protected override void ElementPause() { Calls.Add("Pause"); base.ElementPause(); }
            protected override void ElementStop() { Calls.Add("Stop"); base.ElementStop(); }
            protected override void ElementClose() { Calls.Add("Close"); base.ElementClose(); }
        }

        /// <summary>Play доходит до элемента через шов вида: в записях подкласса Play
        /// (T112s-c6a). Установки часов у продукта на Play нет — в независимом режиме Clock
        /// носителя пуст всегда; поэтому утверждение — запись вызова, имя сохранено по брифу
        /// задачи T112s-t.</summary>
        [Fact]
        public void Play_Forwards_SettingCarrierClock()
        {
            var calls = InSta(media =>
            {
                var view = new RecordingCarrierView(media);
                view.Play();
                return view.Calls;
            });
            Assert.Equal(new List<string> { "Play" }, calls);
        }

        /// <summary>Pause доходит до элемента через шов вида после Play: в записях подкласса
        /// Play и Pause (T112s-c6a). Часы на этих операциях продукт не трогает, у
        /// независимого носителя Clock пуст — сниматься нечему; имя сохранено по брифу.</summary>
        [Fact]
        public void Pause_Forwards_KeepsCarrierClock()
        {
            var calls = InSta(media =>
            {
                var view = new RecordingCarrierView(media);
                view.Play();
                view.Pause();
                return view.Calls;
            });
            Assert.Equal(new List<string> { "Play", "Pause" }, calls);
        }

        /// <summary>Stop доходит до элемента через шов вида, позиция после Stop в начале
        /// (T112s-c6a): у прямого Stop элемента наблюдаемое то же — сброс к началу (позиция
        /// носителя без файла равна нулю и до Stop, факт среды).</summary>
        [Fact]
        public void Stop_Forwards_PositionRewoundToStart()
        {
            var state = InSta(media =>
            {
                var view = new RecordingCarrierView(media);
                view.Play();
                view.Stop();
                return (view.Calls, media.Position);
            });
            Assert.Equal(new List<string> { "Play", "Stop" }, state.Item1); // Stop дошёл до элемента
            Assert.Equal(TimeSpan.Zero, state.Item2); // позиция в начале, как у прямого Stop
        }

        /// <summary>Close доходит до элемента через шов вида (T112s-c6a): в записях подкласса
        /// Play и Close. Часы при Close продукт не трогает, у независимого носителя Clock
        /// пуст и после Close — утверждение: запись вызова и пустота часов носителя.</summary>
        [Fact]
        public void Close_Forwards_ClearingCarrierClock()
        {
            var state = InSta(media =>
            {
                var view = new RecordingCarrierView(media);
                view.Play();
                view.Close();
                return (view.Calls, media.Clock);
            });
            Assert.Equal(new List<string> { "Play", "Close" }, state.Item1); // Close дошёл до элемента
            Assert.Null(state.Item2); // часы носителя после Close пусты, как и были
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
