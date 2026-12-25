// Attempt/IAttemptDemoInput.cs — узкий контракт чтения суррогатов регрессий и снимков
// (T111f8sl37, specs/player/trial-architecture.md, пункт 6 плана третьей волны): состояние
// проверок живёт в Regression/ (раздел «Размеры и размещение» спеки), пишут водители
// регрессий и снимки через свойства окна, фича попытки читает только здесь — члены сняты
// с IAttemptHost. Окно реализует контракт явно поверх своих нынешних свойств
// (MainWindow.Play.cs); заглушка тестов — теми же свойствами (StubAttemptHost.cs).

using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Суррогаты сенсора и сессии для регрессий и снимков: кадр позы остановки,
    /// кадр ожидания начальной позы, признак сессии без человека в кадре. Только чтение —
    /// запись остаётся у водителей регрессий и снимков (через окно).</summary>
    internal interface IAttemptDemoInput
    {
        CanonicalFrame? StopPoseDemoFrame { get; }
        CanonicalFrame? StartGateDemoFrame { get; }
        bool StartGateSessionDemo { get; }
    }
}
