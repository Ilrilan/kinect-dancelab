// Узкая поверхность фичи «носители» для чужих фич — вынесена из MediaFeature.cs при дроблении
// по правилу размеров владельца (T111f8sd8, один тип в файле). Объявление слово в слово;
// реализует MediaFeature явно.
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи носителей для чужих фич (правило 9 шаблона выноса,
    /// T111f5b3-2): позиция носителя, конец показа, раскладка, музыка и звук скорости, поиск
    /// файлов. Реализует MediaFeature явно; зовут попытка, карточка записи и ракурсы.</summary>
    internal interface IMediaActions
    {
        /// <summary>Позиция носителя, секунды (строки диагностики рестарта).</summary>
        string Pos();

        /// <summary>Конец показа (S106): экран «Показ закончен» и строка истории preview.</summary>
        void EndPreview(bool done, double sec);

        /// <summary>Раскладка игровой сцены по наличию видео (T96).</summary>
        void ApplyVideoLayout();

        /// <summary>Открытие музыки записи со сторожем (T91b).</summary>
        Task EnsureMusicOpenedAsync(int generation, string musicPath);

        /// <summary>Применить подготовленный звук скорости (T106b).</summary>
        void ApplySpeedSound();

        /// <summary>Снять подготовленный звук скорости (T106b).</summary>
        void RemoveSpeedSound();

        /// <summary>Видео записи в каталоге AIST++ (раздел 13).</summary>
        string? FindVideo(string? fileName);

        /// <summary>Музыка записи по токену mXXN (sound, раздел 1).</summary>
        string? FindMusic(string seq);

    /// <summary>Музыка из строки каталога игры (catalog, раздел 1).</summary>
    string? MusicFromCatalog(string seq);

    /// <summary>Сброс носителей прежней записи при загрузке новой (T112s-c3, правило 10 эталона):
    /// звук скорости снят, носитель второго вида остановлен и закрыт, флаги носителей и слот
    /// восстановления на чистом листе, поколение носителей сдвинуто.</summary>
    void ResetForNewRecord();
}
}
