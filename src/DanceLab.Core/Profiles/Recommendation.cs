// T111f8sb3 (дробление Recommendations.cs): вариант рекомендации вынесен из
// Recommendations.cs в отдельный файл, код перенесён слово в слово.
namespace DanceLab.Core.Profiles
{
    /// <summary>Один вариант рекомендации: танец, причина и его числа (раздел 4).</summary>
    public sealed class Recommendation
    {
        /// <summary>Идентификатор предложенного танца каталога.</summary>
        public string Seq { get; }

        /// <summary>Почему танец предложен.</summary>
        public RecommendationReason Reason { get; }

        /// <summary>Последняя оконченная оценка танца, доля от 0 до 1; попыток нет — NaN.</summary>
        public double LastTotal01 { get; }

        /// <summary>Число оконченных попыток танца.</summary>
        public int Attempts { get; }

        public Recommendation(string seq, RecommendationReason reason, double lastTotal01, int attempts)
        {
            Seq = seq ?? "";
            Reason = reason;
            LastTotal01 = lastTotal01;
            Attempts = attempts;
        }
    }
}
