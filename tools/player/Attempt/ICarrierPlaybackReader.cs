// T112s-b9 (решение ведущего, specs/player/architecture.md:97): слой чтения playback-членов
// носителя поверх ICarrierDiagnostics: SpeedFactor и MusicTailClock, сигнатуры слово в слово
// из IPlaybackOwner.cs; CarrierOps — потребитель чтения и действий рестарта не получает (правило 9).

namespace DanceLab.Player
{
    /// <summary>Слой чтения playback-членов носителя (T112s-b9): скорость звучания и часы хвоста
    /// музыки; наследует ICarrierDiagnostics. Реализует AttemptFeature явными реализациями
    /// (одна строка на член).</summary>
    internal interface ICarrierPlaybackReader : ICarrierDiagnostics
    {
        double SpeedFactor { get; }

        IAttemptClock MusicTailClock { get; }
    }
}
