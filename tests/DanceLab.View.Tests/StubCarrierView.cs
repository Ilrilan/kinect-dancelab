// StubCarrierView.cs — записывающая заглушка вида носителя (T112s-c6a, образец
// StubAttemptView): все девять членов ICarrierView; потребители карточки зовут Open,
// Play, Pause, Stop, Close и сеттер Speed, остальные члены — под задачу c6d.
// Position и Duration задаёт тест; заглушка умеет падать (ErrorOnNextCall) — исключение
// проверяет, что потребитель не глотает ошибки носителя. Без элементов WPF.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида носителя: каждый вызов попадает в журнал
    /// Calls; значения Position, Duration, Speed и IsMuted задаёт тест.</summary>
    internal sealed class StubCarrierView : DanceLab.Player.ICarrierView
    {
        public List<string> Calls { get; } = new List<string>();
        public TimeSpan PositionValue { get; set; }
        public TimeSpan DurationValue { get; set; }
        public double SpeedValue { get; set; }
        public bool IsMutedValue { get; set; }

        /// <summary>Если задано, следующий вызов операции бросает это исключение
        /// (заглушка умеет падать), сам вызов остаётся в журнале.</summary>
        public Exception? ErrorOnNextCall;

        private void Note(string call)
        {
            Calls.Add(call);
            if (ErrorOnNextCall != null)
            {
                var error = ErrorOnNextCall;
                ErrorOnNextCall = null;
                throw error;
            }
        }

        public void Open(Uri source) => Note("Open " + source.OriginalString); // путь в том виде, в каком его передали (ревью T112s-c6a)
        public void Play() => Note("Play");
        public void Pause() => Note("Pause");
        public void Stop() => Note("Stop");
        public void Close() => Note("Close");
        public TimeSpan Position
        {
            get => PositionValue;
            set { PositionValue = value; Note("Position " + value.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture)); }
        }

        public TimeSpan Duration => DurationValue;
        public double Speed
        {
            get => SpeedValue;
            set { SpeedValue = value; Note("Speed " + value.ToString("0.0", CultureInfo.InvariantCulture)); }
        }

        public bool IsMuted
        {
            get => IsMutedValue;
            set { IsMutedValue = value; Note("IsMuted " + value); }
        }
    }
}
