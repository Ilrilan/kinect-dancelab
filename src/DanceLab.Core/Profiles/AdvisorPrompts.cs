using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Образцы запроса к модели, сборка пользовательского текста, проверка ответа и шаблонная
    /// фраза без модели (specs/player/trial-history.md, раздел 5). Образцы записаны в коде и
    /// игроком не меняются (S11). Публичная поверхность прежняя; логика разнесена по
    /// сущностям (T111f8sa5): DanceNames, DanceCatalog, UserPromptBuilder, AnswerValidator,
    /// AnswerTextRules, FallbackTextBuilder, AnswerCheck.
    /// </summary>
    public static class AdvisorPrompts
    {
        /// <summary>Системный образец: роль наставника DanceLab и правила ответа (раздел 5, дословно).</summary>
        public const string SystemPrompt =
            "Ты — наставник танцевальной игры DanceLab. Пиши по-русски ровно два-три предложения. " +
            "Советуй только варианты из списка игрока, называй их так, как в списке. " +
            "Используй только сведения из сообщения: не придумывай числа, названия и факты. " +
            "Без обещаний и оценок личности. Дружелюбно и коротко.";

        /// <summary>
        /// Полное название танца для экранов истории и советов (specs/player/trial-labels.md,
        /// раздел 3; specs/player/trial-history.md, раздел 5, Revision 3): стиль первым, та же
        /// форма, что заголовок игрового экрана. У связок «{стиль} · {ступень} связка {номер}» —
        /// «Локинг · базовая связка 5», «Локинг · продвинутая связка 3»; у полного танца
        /// с названием «{стиль} · {название}» — «Брейк · AlphaTeam», без названия
        /// «{стиль} · Танец {номер}» — «Локинг · Танец 3», без номера «{стиль} · Танец».
        /// </summary>
        public static string RecommendationName(DanceRef dance)
        {
            return DanceNames.RecommendationName(dance);
        }

        /// <summary>То же название по частям попытки или записи: название стиля, признаки
        /// «продвинутая» и «полный танец», номер связки, название полного танца. Пустая ссылка
        /// вместо номера или названия читается как пустая строка, исключения нет; у связки
        /// без номера названия «{стиль} · {ступень} связка» пробела на конце нет. Одну форму
        /// для всех экранов истории и советов строит только эта функция; окно название
        /// из частей само не составляет.</summary>
        public static string RecommendationName(string genreName, bool advanced, bool full,
            string? typeNo, string? title)
        {
            return DanceNames.RecommendationName(genreName, advanced, full, typeNo, title);
        }

        /// <summary>
        /// Пользовательский образец по шаблону раздела 5: сводка истории (попытки, стили —
        /// средний и последний итог целыми процентами, танцы сегодняшнего местного дня),
        /// варианты с причинами и числами, последняя строка — совет. «Сегодня» — местная дата
        /// машины на момент сборки; стиль без оконченных попыток в сводку не входит (нет ни
        /// среднего, ни последнего итога).
        /// </summary>
        public static string BuildUserPrompt(HistorySummary summary, IReadOnlyList<TrialAttempt> history,
            IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalog)
        {
            return UserPromptBuilder.Build(summary, history, picks, catalog, DateTime.Now.Date);
        }

        /// <summary>
        /// Проверка ответа модели (раздел 5): текст не пуст; предложений от двух до четырёх;
        /// нет тега think и латинских букв; встречается хоть одно название варианта; каждое
        /// число ответа есть в пользовательском образце; длина не больше 600 знаков.
        /// </summary>
        public static AnswerCheck ValidateAnswer(string answer, string userPrompt,
            IReadOnlyList<string> variantNames)
        {
            return AnswerValidator.ValidateAnswer(answer, userPrompt, variantNames);
        }

        /// <summary>
        /// Шаблонная фраза без модели (раздел 5): «Начните с танца „…" — причина.» и, если есть
        /// второй вариант, через пробел «Потом возьмите „…" — причина.» Остальные варианты не
        /// входят. Кавычки те же: „ и “.
        /// </summary>
        public static string FallbackText(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalog)
        {
            return FallbackTextBuilder.Build(picks, catalog);
        }
    }
}
