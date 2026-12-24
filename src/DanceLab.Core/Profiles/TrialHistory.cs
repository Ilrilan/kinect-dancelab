using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Показатели одного танца по оконченным попыткам в порядке времени
    /// (specs/player/trial-history.md, раздел 3). Неопределённое число — null:
    /// Best01 и Last01 при нуле попыток, Previous01 при одной, средние трёх при
    /// меньше трёх, Trend01 при меньше двух (роста нет).
    /// </summary>
    public sealed class DanceHistory
    {
        /// <summary>Число оконченных попыток.</summary>
        public int Count { get; }

        /// <summary>Наибольший итог.</summary>
        public double? Best01 { get; }

        /// <summary>Последний итог.</summary>
        public double? Last01 { get; }

        /// <summary>Итог перед последним.</summary>
        public double? Previous01 { get; }

        /// <summary>Среднее итогов первых трёх попыток.</summary>
        public double? FirstThreeMean01 { get; }

        /// <summary>Среднее итогов последних трёх попыток.</summary>
        public double? LastThreeMean01 { get; }

        /// <summary>Рост: две-три попытки — last − first, четыре и больше — среднее последних трёх минус среднее первых трёх; меньше двух — null.</summary>
        public double? Trend01 { get; }

        /// <summary>«растёт», «на месте», «падает»; роста нет — пустая строка.</summary>
        public string TrendWord { get; }

        public DanceHistory(int count, double? best01, double? last01, double? previous01,
            double? firstThreeMean01, double? lastThreeMean01, double? trend01, string trendWord)
        {
            Count = count;
            Best01 = best01;
            Last01 = last01;
            Previous01 = previous01;
            FirstThreeMean01 = firstThreeMean01;
            LastThreeMean01 = lastThreeMean01;
            Trend01 = trend01;
            TrendWord = trendWord;
        }
    }

    /// <summary>Итоги одного стиля для сводки (specs/player/trial-history.md, раздел 3): оконченные попытки.</summary>
    public sealed class StyleTotals
    {
        /// <summary>Код стиля.</summary>
        public string Style { get; }

        /// <summary>Число оконченных попыток стиля.</summary>
        public int FinishedCount { get; }

        /// <summary>Средний итог оконченных; их нет — null.</summary>
        public double? MeanTotal01 { get; }

        /// <summary>Последний итог оконченных; их нет — null.</summary>
        public double? LastTotal01 { get; }

        public StyleTotals(string style, int finishedCount, double? meanTotal01, double? lastTotal01)
        {
            Style = style;
            FinishedCount = finishedCount;
            MeanTotal01 = meanTotal01;
            LastTotal01 = lastTotal01;
        }
    }

    /// <summary>Общая сводка истории для модели (specs/player/trial-history.md, раздел 3, S11).</summary>
    public sealed class HistorySummary
    {
        private readonly List<TrialAttempt> _attempts;

        /// <summary>Всего попыток в истории, включая неоконченные; показы (preview) не считаются.</summary>
        public int TotalCount { get; }

        /// <summary>Стили истории по алфавиту; по каждому — оконченные попытки, средний и последний итог.</summary>
        public IReadOnlyList<StyleTotals> Styles { get; }

        public HistorySummary(int totalCount, IReadOnlyList<StyleTotals> styles, List<TrialAttempt> attempts)
        {
            TotalCount = totalCount;
            Styles = styles;
            _attempts = attempts;
        }

        /// <summary>Стили, у которых есть попытка (любая) с заданной местной датой, по алфавиту.</summary>
        public IReadOnlyList<string> StylesDancedOn(DateTime localDate)
        {
            var styles = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var attempt in _attempts)
            {
                if (attempt.T.ToLocalTime().Date == localDate.Date)
                {
                    styles.Add(attempt.Style);
                }
            }

            var result = new List<string>(styles.Count);
            foreach (var style in styles)
            {
                result.Add(style);
            }

            return result;
        }
    }

    /// <summary>
    /// Файл истории попыток профиля (specs/player/trial-history.md, раздел 2): по строке JSON
    /// на попытку, только дополнение; отсутствующий или повреждённый файл — пустая история.
    /// Публичная поверхность прежняя; реализация разнесена по сущностям (T111f8sa6):
    /// TrialHistoryStore — чтение и дополнение файла, TrialHistoryLineParser — разбор строки,
    /// TrialStatistics — показатели и сводка, TrialSeqLookup — поиск строки по seq.
    /// </summary>
    public static class TrialHistory
    {
        /// <summary>
        /// Читает файл истории. Нет файла или файл не читается — пустая история; строка, которую
        /// не удалось разобрать (не JSON, не объект, поле не того типа), пропускается. Попытки
        /// упорядочены по времени t, при равенстве — по порядку строк в файле.
        /// </summary>
        public static IReadOnlyList<TrialAttempt> Load(string path)
        {
            return TrialHistoryStore.Load(path);
        }

        /// <summary>Дописывает попытку одной строкой JSON в конец файла; каталог и файл создаются при отсутствии.</summary>
        public static void Append(string path, TrialAttempt attempt)
        {
            TrialHistoryStore.Append(path, attempt);
        }

        /// <summary>
        /// Есть ли в истории строка с этим seq — попытка или показ (specs/player/trial-dance-flow.md,
        /// S106: предложение показа открывается, пока в истории нет ни одной строки с этим seq).
        /// Порядок строк не важен; seq пустой или attempts null — false.
        /// </summary>
        public static bool HasRowWithSeq(IEnumerable<TrialAttempt> attempts, string seq)
        {
            return TrialSeqLookup.HasRowWithSeq(attempts, seq);
        }

        /// <summary>
        /// Показатели танца (раздел 3): из попыток остаются оконченные непоказы (строки с preview
        /// не входят, S106), порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static DanceHistory DanceMetrics(IEnumerable<TrialAttempt> attempts)
        {
            return TrialStatistics.DanceMetrics(attempts);
        }

        /// <summary>
        /// Сводка по стилям для модели (раздел 3): по каждому стилю оконченные попытки, средний
        /// и последний итог; всего попыток; показы (preview) не входят никуда, включая
        /// StylesDancedOn (S106); порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static HistorySummary Summary(IEnumerable<TrialAttempt> attempts)
        {
            return TrialStatistics.Summary(attempts);
        }
    }
}
