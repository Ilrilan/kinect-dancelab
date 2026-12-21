// Regression/GameChecks.cs — поверхность проверок для записей состояния игры (T111f5a2,
// specs/player/trial-architecture.md, «Карта частей» — последний абзац, «Размеры и размещение» —
// про IGameChecks, принципы 4, 5, 11): водители проверок (Regression/) и снимков (Shots/) правят
// поля состояния игры только через IGameChecks, не полями окна напрямую. Чтение состояния
// водителями остаётся прямым (отдельные задачи). Реализует окно — явной реализацией интерфейса
// в файлах областей (Play — флаги хода танца, Media — носители, Input — часы жестов); когда флаги
// переедут к владельцам (T111f3-lite: AttemptFeature, MediaFeature), поменяются только строки
// явных реализаций, водители не меняются.
namespace PlayerTrial
{
    /// <summary>Записи состояния игры, которые делают водители проверок и снимков (T111f5a2):
    /// по члену на поле — водители пишут поля по отдельности, группы «одной записью» нет;
    /// только запись, без логики. Членов без вызова в водителях нет (принцип 5).</summary>
    internal interface IGameChecks
    {
        /// <summary>Пауза трека (S72): водители ставят и снимают рядом с media.Pause()/Play() (регрессии, снимки, тур).</summary>
        void SetPaused(bool value);

        /// <summary>Режим показа записи (S106, T109o2): снимок «preview» включает показ без оценки и призрака игрока.</summary>
        void SetPreviewMode(bool value);

        /// <summary>Остаток отсчёта попытки (S72): снимок «countdown» ставит 3 перед показом цифры.</summary>
        void SetCountdownRemaining(int value);

        /// <summary>Носитель открыл файл (trial-sound.md, раздел 2): тур и переоткрытие короткой музыки сбрасывают перед подменой источника.</summary>
        void SetMediaOk(bool value);

        /// <summary>Конец файла музыки пришёл (trial-sound.md, раздел 1): переоткрытие короткой музыки сбрасывает до новой загрузки.</summary>
        void SetMusicEnded(bool value);

        /// <summary>Часы жестов стоят (снимки состояний, S83): снимки жеста и обучения останавливают слой жестов.</summary>
        void SetGesturesFrozen(bool value);
    }

    internal sealed partial class MainWindow
    {
        /// <summary>Поверхность проверок: части класса окна (водители Regression/ и Shots/) пишут
        /// состояние игры через неё, не полями напрямую (T111f5a2).</summary>
        private IGameChecks Checks => this;
    }
}
