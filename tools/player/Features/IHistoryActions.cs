// IHistoryActions — узкая поверхность фичи истории для чужих фич (T111f8sd7): реализует
// HistoryFeature; зовут ProfilesFeature, карточка записи, ход танца и показ записи —
// PreviewFlow зовёт дозапись AppendPreviewAttempt (T112s-c5; правило 9 шаблона выноса).

using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи истории для чужих фич (правило 9 шаблона выноса):
    /// чтение истории при первом показе, удаление истории вместе с профилем и дозапись
    /// попытки показа (T112s-c5). Реализует HistoryFeature.</summary>
    internal interface IHistoryActions
    {
        /// <summary>История читается при первом показе экрана профиля (history, раздел 6, T103d2a).</summary>
        void EnsureHistory();

        /// <summary>История принадлежит профилю и удаляется вместе с ним (history, S4).</summary>
        void DeleteHistoryFile(string profileId);

        /// <summary>Строка попытки каждому игроку пары или в историю текущего профиля
        /// (history, раздел 2; T111f5b3-2).</summary>
        void AppendAttemptsForAll(bool done, double sec);

        /// <summary>Путь файла истории профиля (history, раздел 1; T111f5b3-2).</summary>
        string HistoryPath(string profileId);

        /// <summary>Стиль, класс, номер и название записи для строки истории (T103c; T111f5b3-2).</summary>
        void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title);

        /// <summary>Дозапись одной попытки показа в список в памяти владельца, без показа вида
        /// и без обновления советчика (history, раздел 6; T112s-c5).</summary>
        void AppendPreviewAttempt(AttemptRecord attempt);
    }
}
