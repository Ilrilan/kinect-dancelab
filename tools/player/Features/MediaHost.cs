// Поверхность окна для фичи «носители» — вынесена из MediaFeature.cs при дроблении по правилу
// размеров владельца (T111f8sd8, один тип в файле). Объявление слово в слово; реализует MainWindow
// явными реализациями (одноимённые члены окна private в файлах других областей).
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые переносимый
    /// код зовёт сегодня (шаблон выноса, шаг 3; дополнение к T111f5b — и поля области, оставшиеся
    /// в окне); сужается с каждым шагом, к T111f7 — пустая. Реализует MainWindow явными
    /// реализациями (одноимённые члены окна private в файлах других областей).</summary>
    internal interface IMediaHost
    {
        double ClockSeconds();
        bool DuoAttemptOn();
        void SayDebug(string line);
        string RepoRoot();
        void RestartDiag(string who, string extra);
        void ShowPreviewDoneScreen(); // preGame.Show(PreGameScreen.PreviewDone)
        void PreviewHistoryUpdated(IReadOnlyList<AttemptRecord> attempts); // preGame.SetHistory
        void SetTailClockRate(double rate); // musicTailClock.SetRate
        IEnumerable<string?> DuoProfileIds(); // ProfileId игроков вдвоём (duoPlayers)

        // --- Общее состояние приложения (живёт в окне) ---
        Options Opts { get; }
        UiMode UiMode { get; }
        ProfileStoreState Profiles { get; }
        IReadOnlyList<RecordEntry> Catalog { get; }
        IReadOnlyList<AttemptRecord> History { get; } // только чтение: дозапись показа — операция владельца AppendPreviewAttempt (T112s-c5)
        string HistoryOwner { get; }
        bool DemoHistory { get; }

        // --- Флаг хода танца (T111f3-lite: флаги переехали в AttemptFeature; остался один читатель —
        // StopPreviewByButton, запись идёт командами IAttemptActions) ---
        bool PreviewMode { get; }

        // --- Состояние носителей, скорости и раскладки (хранит окно и его держатель CarrierState, T111f8y).
        // Флаги носителей и поколение пишет сброс при загрузке записи (T112s-c3), звук скорости — SpeedSoundController ---
        bool MediaOk { get; set; }
        bool VideoOk { get; set; }
        bool MusicEnded { get; set; }
        bool Media2Ok { get; set; }
        int ViewCount { get; }
        string? CurrentMusicFile { get; set; }
        int MediaGeneration { get; set; }

        // слот восстановления и намерение носителя: сброс при загрузке записи их очищает (T112y-b2-b, T112s-c3)
        TimeSpan? PendingRestore { set; }
        bool PendingResume { set; }
        double SpeedFactor { get; }
        ICarrierView Media2 { get; } // вид носителя за поверхностью (T112s-c6d)
        ICarrierView SpeedMedia { get; }
        Grid VideoPanel { get; }
        // GhostPanel и SecondViewPanel ушли на ISecondSceneView (T112s-c6e)
        string? SpeedSoundFile { get; set; }
        double SpeedSoundStep { get; set; }
        bool SpeedSoundOpened { get; set; }
        string? SpeedSoundFailedFile { get; set; }
        double SpeedSoundFailedStep { get; set; }
        string? SpeedSoundFailMessage { set; }
        DateTime SpeedSoundAppliedUtc { get; set; }
        string? SpeedSoundPendingSource { get; set; }
        int SpeedSoundRetries { get; set; }
    }
}
