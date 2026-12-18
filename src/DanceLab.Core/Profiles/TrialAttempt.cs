using System;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Одна попытка в истории профиля (specs/player/trial-history.md, раздел 2). Неизменяемая
    /// запись: она целиком уходит в файл истории одной строкой JSON и после записи не меняется.
    /// </summary>
    public sealed class TrialAttempt
    {
        /// <summary>Время записи, UTC.</summary>
        public DateTime T { get; }

        /// <summary>Идентификатор записи каталога (seq в разделе 2).</summary>
        public string Seq { get; }

        /// <summary>Код стиля.</summary>
        public string Style { get; }

        /// <summary>Уровень: basic, advanced, full.</summary>
        public string Level { get; }

        /// <summary>Номер связки; у полного танца пустая строка.</summary>
        public string TypeNo { get; }

        /// <summary>Название, каким его показывает карточка записи.</summary>
        public string Title { get; }

        /// <summary>Итог, доля от 0 до 1 (у неоконченной попытки — на момент записи).</summary>
        public double Total01 { get; }

        /// <summary>Число грубых ошибок.</summary>
        public int Errors { get; }

        /// <summary>Среднее покрытие попытки, доля.</summary>
        public double Coverage01 { get; }

        /// <summary>Длительность по часам трека, секунды.</summary>
        public double Sec { get; }

        /// <summary>Скорость воспроизведения.</summary>
        public double Speed { get; }

        /// <summary>true — попытка окончена; false — прервана игроком (в показатели танца не входит).</summary>
        public bool Done { get; }

        /// <summary>true — показ записи (specs/player/trial-dance-flow.md, S106), не попытка:
        /// строку истории помечает, но в показатели танца и сводки не входит.</summary>
        public bool Preview { get; }

        public TrialAttempt(DateTime t, string seq, string style, string level, string typeNo, string title,
            double total01, int errors, double coverage01, double sec, double speed, bool done, bool preview = false)
        {
            T = t;
            Seq = seq ?? "";
            Style = style ?? "";
            Level = level ?? "";
            TypeNo = typeNo ?? "";
            Title = title ?? "";
            Total01 = total01;
            Errors = errors;
            Coverage01 = coverage01;
            Sec = sec;
            Speed = speed;
            Done = done;
            Preview = preview;
        }
    }
}
