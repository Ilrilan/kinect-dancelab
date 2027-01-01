// StubCarrierView.cs — записывающая заглушка вида носителя (T112s-c6a, образец
// StubAttemptView): все члены ICarrierView; потребители карточки зовут Open, Play, Pause,
// Stop, Close и сеттер Speed, члены Visible/Height/Source/HasAudio/HasDuration — под задачу c6d.
// Position и Duration задаёт тест; заглушка умеет падать (ErrorOnNextCall) — исключение
// проверяет, что потребитель не глотает ошибки носителя. Без элементов WPF.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида носителя: каждый вызов операции попадает в журнал
    /// Calls; значения Position, Duration, Speed, IsMuted, Visible, Height, Source и HasAudio
    /// задаёт тест.</summary>
    internal sealed class StubCarrierView : DanceLab.Player.ICarrierView
    {
        public List<string> Calls { get; } = new List<string>();
        public TimeSpan PositionValue { get; set; }
        public TimeSpan DurationValue { get; set; }
        public bool HasDurationValue { get; set; } // NaturalDuration.HasTimeSpan (ревью T112s-c6d)
        public double SpeedValue { get; set; }
        public bool IsMutedValue { get; set; }
        public bool VisibleValue { get; set; } = true; // по умолчанию видимый, как настоящий элемент (ревью T112s-c6d): Assert на скрытие умеет падать
        public double HeightValue { get; set; }
        public Uri? SourceValue { get; set; }
        public bool HasAudioValue { get; set; }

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

        public void Open(Uri? source)
        {
            SourceValue = source; // источник меняется, как настоящий носитель через обёртку: CarrierView.Open ставит carrier.Source, null снимает (дополнение ревью)
            Note("Open " + (source == null ? "null" : source.OriginalString)); // путь в том виде, в каком его передали (ревью T112s-c6a); null — снятие источника (T112s-c6d)
        }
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
        public bool HasDuration => HasDurationValue;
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

        public bool Visible
        {
            get => VisibleValue;
            set { VisibleValue = value; Note("Visible " + value); }
        }

        public double Height
        {
            get => HeightValue;
            set { HeightValue = value; Note("Height " + value.ToString("0.0", CultureInfo.InvariantCulture)); }
        }

        public Uri? Source => SourceValue;
        public bool HasAudio => HasAudioValue;
        public int NaturalVideoWidth => 0;
        public int NaturalVideoHeight => 0;
        public double ActualWidth => 0;
        public double ActualHeight => 0;
    }
}
