// CarrierView.cs — вид одного носителя (T112s-c6a): обёртка класса хрома над одним
// MediaElement, живёт рядом с хромом, как GameChrome. Окно создаёт элементы MediaElement
// (MainWindow.cs) и один раз заворачивает каждый в CarrierView; одна обёртка на элемент,
// общая для всех мест, которые его отдают. Каждый член пересылает носителю в точности то
// же действие, что было прямым обращением, поведение не меняется. T112s-c6d: добавлены
// Visible, Height, чтение Source/HasAudio и раскладки видео для оставшихся носителей.
// T112s-t (второй круг): операции воспроизведения идут через защищённые виртуальные
// шаблоны ElementPlay, ElementPause, ElementStop и ElementClose — шов для проверяющих
// подклассов вида (запись пересылки в тестах); тела шаблонов — прежние обращения
// слово в слово, публичное поведение не меняется.

using System;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Вид одного носителя окна (T112s-c6a): пересылка операций ICarrierView
    /// одному MediaElement.</summary>
    internal class CarrierView : ICarrierView
    {
        private readonly MediaElement carrier;

        public CarrierView(MediaElement carrier)
        {
            this.carrier = carrier;
        }

        /// <summary>Открыть источник (замена присваивания Source); null снимает источник.</summary>
        public void Open(Uri? source) => carrier.Source = source;
        public void Play() => ElementPlay();
        public void Pause() => ElementPause();
        public void Stop() => ElementStop();
        public void Close() => ElementClose();
        public TimeSpan Position { get => carrier.Position; set => carrier.Position = value; }

        /// <summary>Шов пересылки воспроизведения (T112s-t): прежнее carrier.Play().</summary>
        protected virtual void ElementPlay() => carrier.Play();
        /// <summary>Шов пересылки паузы (T112s-t): прежнее carrier.Pause().</summary>
        protected virtual void ElementPause() => carrier.Pause();
        /// <summary>Шов пересылки останова (T112s-t): прежнее carrier.Stop().</summary>
        protected virtual void ElementStop() => carrier.Stop();
        /// <summary>Шов пересылки закрытия носителя (T112s-t): прежнее carrier.Close().</summary>
        protected virtual void ElementClose() => carrier.Close();

        /// <summary>NaturalDuration.TimeSpan; без TimeSpan бросает, как прямой член носителя
        /// (ревью T112s-c6d: ровно прежнее выражение потребителей, различие «нет TimeSpan» и
        /// «длина 0» сохранено).</summary>
        public TimeSpan Duration => carrier.NaturalDuration.TimeSpan;
        /// <summary>NaturalDuration.HasTimeSpan (ревью T112s-c6d): охрана прежних потребителей
        /// длительности.</summary>
        public bool HasDuration => carrier.NaturalDuration.HasTimeSpan;
        public double Speed { get => carrier.SpeedRatio; set => carrier.SpeedRatio = value; }
        public bool IsMuted { get => carrier.IsMuted; set => carrier.IsMuted = value; }

        /// <summary>Замена Visibility Visible/Collapsed (T112s-c6d): прежние потребители
        /// второго вида ставили только эти два значения.</summary>
        public bool Visible { get => carrier.Visibility == Visibility.Visible; set => carrier.Visibility = value ? Visibility.Visible : Visibility.Collapsed; }
        public double Height { get => carrier.Height; set => carrier.Height = value; }
        public Uri? Source => carrier.Source;
        public bool HasAudio => carrier.HasAudio;
        public int NaturalVideoWidth => carrier.NaturalVideoWidth;
        public int NaturalVideoHeight => carrier.NaturalVideoHeight;
        public double ActualWidth => carrier.ActualWidth;
        public double ActualHeight => carrier.ActualHeight;
    }
}
