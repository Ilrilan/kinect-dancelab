// T112s-b9 (T112s, specs/player/architecture.md:97, :265): слой только для чтения состояния
// носителя: общие get-члены владельцев IPlaybackOwner и IRestartOwner, каждый объявлен один раз,
// без дублей; действий рестарта в слое нет (правило 7, правило 9 шаблона выноса).

namespace DanceLab.Player
{
    /// <summary>Слой чтения состояния носителя (T112s-b9): ровно те get-члены носителя, которые
    /// зовут потребители чтения обоих владельцев. Реализует AttemptFeature явными реализациями
    /// (одна строка на член); установщики остаются у владельцев.</summary>
    internal interface ICarrierReader
    {
        bool MediaOk { get; }

        bool Media2Ok { get; }

        bool VideoOk { get; }

        bool MusicEnded { get; }

        int ViewCount { get; }

        string? SpeedSoundFile { get; }

        double SpeedSoundStep { get; }

        bool SpeedSoundOpened { get; }

        UiMode UiMode { get; }
    }
}
