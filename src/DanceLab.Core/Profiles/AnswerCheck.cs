namespace DanceLab.Core.Profiles
{
    /// <summary>Результат проверки ответа модели (specs/player/trial-history.md, раздел 5, S9).
    /// Вынесено из AdvisorPrompts как отдельный тип (T111f8sa5).</summary>
    public sealed class AnswerCheck
    {
        /// <summary>true — ответ годен для показа игроку.</summary>
        public bool Ok { get; }

        /// <summary>Почему ответ не принят; ответ прошёл — пустая строка.</summary>
        public string Reason { get; }

        public AnswerCheck(bool ok, string reason)
        {
            Ok = ok;
            Reason = reason ?? "";
        }
    }
}
