// ICarrierView.cs — поверхность вида над одним носителем (T112s-c6a, находка 1 критика D
// второго круга, knowledge/status/reports/solid2-d.md): фичи не знают тип окна MediaElement
// и зовут операции узкой поверхности вида. Правило 9 шаблона выноса (specs/player/architecture.md,
// образец приёмки T111f5e). Uri, TimeSpan и double в сигнатурах допустимы — это не типы окна.
// T112s-c6d: переведены оставшиеся носители (видео, второе видео, видео скорости) и добавлены
// операции показа Visible и Height второго вида, чтение Source/HasAudio для квирков, HasDuration
// (NaturalDuration.HasTimeSpan, охрана прежних потребителей), чтение раскладки видео
// NaturalVideoWidth/NaturalVideoHeight/ActualWidth/ActualHeight для шага кадра (S21) и nullable
// Open (null — снятие источника, ревью T112s-c6d).

using System;

namespace DanceLab.Player
{
    /// <summary>Поверхность вида одного носителя (видео, второе видео или видео скорости,
    /// T112s-c6a): каждый член — то же действие над носителем, что было прямым обращением
    /// окна к MediaElement; поведение продукта не меняется.</summary>
    internal interface ICarrierView
    {
        /// <summary>Открыть источник (замена присваивания Source); null — снять источник
        /// (замена Source = null, T112s-c6d).</summary>
        void Open(Uri? source);
        void Play();
        void Pause();
        void Stop();
        void Close();
        /// <summary>Позиция носителя.</summary>
        TimeSpan Position { get; set; }
        /// <summary>Длительность открытого носителя (NaturalDuration.TimeSpan); когда у
        /// NaturalDuration нет TimeSpan — бросает, как прямой член носителя (ревью T112s-c6d).</summary>
        TimeSpan Duration { get; }
        /// <summary>У NaturalDuration есть TimeSpan (NaturalDuration.HasTimeSpan, ревью
        /// T112s-c6d): прежние потребители читали длительность только под этой охраной.</summary>
        bool HasDuration { get; }
        /// <summary>Скорость (SpeedRatio).</summary>
        double Speed { get; set; }
        bool IsMuted { get; set; }
        /// <summary>Носитель показан или скрыт (замена Visibility Visible/Collapsed второго
        /// вида, T112s-c6d).</summary>
        bool Visible { get; set; }
        /// <summary>Высота носителя (замена присваивания Height, T112s-c6d).</summary>
        double Height { get; set; }
        /// <summary>Текущий источник — только чтение (квирки смены носителя T106b и путь
        /// «закрыть и переоткрыть» рестарта музыки); запись — Open (T112s-c6d).</summary>
        Uri? Source { get; }
        /// <summary>У носителя есть звуковая дорожка (замена HasAudio, T112s-c6d).</summary>
        bool HasAudio { get; }
        /// <summary>Ширина и высота видео и текущие экранные размеры носителя — чтение
        /// раскладки для шага кадра видео (S21, T111f8sl15, T112s-c6d).</summary>
        int NaturalVideoWidth { get; }
        int NaturalVideoHeight { get; }
        double ActualWidth { get; }
        double ActualHeight { get; }
    }
}
