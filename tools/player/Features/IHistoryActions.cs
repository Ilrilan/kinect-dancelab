// IHistoryActions — узкая поверхность фичи истории для чужих фич (T111f8sd7): интерфейс
// перенесён из HistoryFeature.cs без изменений; реализует HistoryFeature, зовут
// ProfilesFeature и карточка записи (правило 9 шаблона выноса).

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи истории для чужих фич (правило 9 шаблона выноса):
    /// чтение истории при первом показе и удаление истории вместе с профилем. Реализует
    /// HistoryFeature; профили зовут ProfilesFeature (T111f5b3).</summary>
    internal interface IHistoryActions
    {
        /// <summary>История читается при первом показе экрана профиля (trial-history, раздел 6, T103d2a).</summary>
        void EnsureHistory();

        /// <summary>История принадлежит профилю и удаляется вместе с ним (trial-history, S4).</summary>
        void DeleteHistoryFile(string profileId);

        /// <summary>Строка попытки каждому игроку пары или в историю текущего профиля
        /// (trial-history, раздел 2; T111f5b3-2).</summary>
        void AppendAttemptsForAll(bool done, double sec);

        /// <summary>Путь файла истории профиля (trial-history, раздел 1; T111f5b3-2).</summary>
        string HistoryPath(string profileId);

        /// <summary>Стиль, класс, номер и название записи для строки истории (T103c; T111f5b3-2).</summary>
        void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title);
    }
}
