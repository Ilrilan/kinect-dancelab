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
    /// ход попытки — одним членом по именованному шагу (StagePlay, T111f3c1b: спека
    /// trial-play-states.md, «Этап T111f3c1» — автомат источник истины, водители пишут шаг);
    /// прочие поля — по члену на поле, только запись, без логики. Членов без вызова в
    /// водителях нет (принцип 5).</summary>
    internal interface IGameChecks
    {
        /// <summary>Шаг хода попытки, поставленный водителем (S72, S14, S106, T111f3c1b): водители
        /// ставят и снимают паузу, остаток отсчёта и режим показа именованным шагом PlaySteps
        /// рядом с media.Pause()/Play() (регрессии, снимки, тур); флаги ведёт AttemptFeature.StagePlay,
        /// на ступени Play тот же шаг пишется автомату из окна (FlowMachine.Jump).</summary>
        void StagePlay(string step);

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
        internal IGameChecks Checks => this; // internal: Regression/MusicShortWavRegression.cs (T111f8sr)
    }
}
