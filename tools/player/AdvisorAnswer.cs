// T111f8sd1: ответ модели на запрос совета вынесен из AdvisorClient.cs (правило размеров
// файлов). Содержимое не менялось.

namespace DanceLab.Player
{
    /// <summary>Ответ модели на запрос совета (раздел 5): текст или причина неудачи.</summary>
    internal sealed class AdvisorAnswer
    {
        public AdvisorAnswer(string text, bool ok, string reason)
        {
            Text = text ?? "";
            Ok = ok;
            Reason = reason ?? "";
        }

        /// <summary>Текст ответа модели; ответа нет — пустая строка.</summary>
        public string Text { get; }

        /// <summary>true — ответ получен, можно проверять и показывать.</summary>
        public bool Ok { get; }

        /// <summary>Почему ответа нет; ответ получен — пустая строка.</summary>
        public string Reason { get; }
    }
}
