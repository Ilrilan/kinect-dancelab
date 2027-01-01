// ICarrierView.cs — поверхность вида над одним носителем (T112s-c6a, находка 1 критика D
// второго круга, knowledge/status/reports/solid2-d.md): фичи карточки записи не знают тип
// окна MediaElement и зовут операции узкой поверхности вида. Правило 9 шаблона выноса
// (specs/player/architecture.md, образец приёмки T111f5e). Uri, TimeSpan и double в
// сигнатурах допустимы — это не типы окна.

using System;

namespace DanceLab.Player
{
    /// <summary>Поверхность вида одного носителя (видео, второе видео или видео скорости,
    /// T112s-c6a): каждый член — то же действие над носителем, что было прямым обращением
    /// окна к MediaElement; поведение продукта не меняется.</summary>
    internal interface ICarrierView
    {
        /// <summary>Открыть источник (замена присваивания Source).</summary>
        void Open(Uri source);
        void Play();
        void Pause();
        void Stop();
        void Close();
        /// <summary>Позиция носителя.</summary>
        TimeSpan Position { get; set; }
        /// <summary>Длительность открытого носителя (NaturalDuration.TimeSpan).</summary>
        TimeSpan Duration { get; }
        /// <summary>Скорость (SpeedRatio).</summary>
        double Speed { get; set; }
        bool IsMuted { get; set; }
    }
}
