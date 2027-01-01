// CarrierView.cs — вид одного носителя (T112s-c6a): обёртка класса хрома над одним
// MediaElement, живёт рядом с хромом, как GameChrome. Окно создаёт элементы MediaElement
// (MainWindow.cs) и один раз заворачивает каждый в CarrierView; одна обёртка на элемент,
// общая для всех мест, которые его отдают. Каждый член пересылает носителю в точности то
// же действие, что было прямым обращением, поведение не меняется.

using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Вид одного носителя окна (T112s-c6a): пересылка операций ICarrierView
    /// одному MediaElement.</summary>
    internal sealed class CarrierView : ICarrierView
    {
        private readonly MediaElement carrier;

        public CarrierView(MediaElement carrier)
        {
            this.carrier = carrier;
        }

        /// <summary>Открыть источник (замена присваивания Source).</summary>
        public void Open(Uri source) => carrier.Source = source;
        public void Play() => carrier.Play();
        public void Pause() => carrier.Pause();
        public void Stop() => carrier.Stop();
        public void Close() => carrier.Close();
        public TimeSpan Position { get => carrier.Position; set => carrier.Position = value; }
        public TimeSpan Duration => carrier.NaturalDuration.TimeSpan;
        public double Speed { get => carrier.SpeedRatio; set => carrier.SpeedRatio = value; }
        public bool IsMuted { get => carrier.IsMuted; set => carrier.IsMuted = value; }
    }
}
