// GameChrome.Attempt.cs — частица вида игры для фичи «ход танца» (T111f5b, specs/player/trial-architecture.md,
// шаблон выноса фичи, п. 3): общий файл вида GameChrome.cs не трогается, класс уже partial.
// Поверхность показа IAttemptView объявлена в Features/AttemptFeature.cs; все её члены —
// публичные методы и свойства GameChrome, связывает их это пустое объявление интерфейса.
namespace PlayerTrial
{
    internal sealed partial class GameChrome : IAttemptView
    {
    }
}
