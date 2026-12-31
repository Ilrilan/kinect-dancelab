// IRecordCardHost.cs — поверхность окна для фичи «карточка записи» (T111f8sl23, правило
// размеров файлов): интерфейс переехал из RecordCardFeature.cs слово в слово, сигнатуры не
// меняются, поведение не меняется.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;

namespace DanceLab.Player
{

    /// <summary>Поверхность окна на время переноса (шаблон выноса фичи, T111f5b): члены окна
    /// вне области, которые зовёт перенесённый код. Реализует окно (явные реализации в
    /// MainWindow.Card.cs); сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface IRecordCardHost
    {
        // показ
        System.Windows.Controls.TextBlock Status { get; }

        /// <summary>Показ скорости (T111f12b): фича записывает значение в ползок скорости
        /// и подпись отладочной панели.</summary>
        void ShowSpeed(double value, string text);

        // состояние окна вне области, чьё значение даёт окно (инициализатор зависит от окна)
        Options Opts { get; set; }
        List<RecordEntry> Catalog { get; set; }
        AttemptScorer? Scorer { get; set; }
        AttemptScore? LastScore { get; set; }
        bool AttemptOpen { get; set; }
        double CoverageSum { get; set; }
        int CoverageCount { get; set; }
        double LastScoredT { get; set; }
        GhostLengths GhostLen { get; set; }
        string CardSeq { get; set; }
        double SpeedFactor { get; set; }
        string? PreviewOfferShownSeq { get; set; }
        int SecondViewCorrections { get; set; }
        string? CurrentVideoFile2 { get; set; }
        string? CurrentVideoFile { get; set; }
        int ViewCount { get; }
        double ReferenceGroundShift { get; set; }
        IReadOnlyList<AttemptRecord> History { get; }
        CanonicalTrack? Track { get; set; }
        Dictionary<string, CamTrack> CamTracks { get; set; }
        FrameFollower Follower { get; set; }
        ScoringParams AttemptParams { get; }
        string? CurrentMusicFile { get; set; }
        bool MusicEnded { get; set; }
        int MediaGeneration { get; set; }
        double LastVideoSeconds { get; set; }
        MediaElement Media { get; }
        MediaElement Media2 { get; }
        MediaElement SpeedMedia { get; }
        GhostCanvas Ghost { get; }

        /// <summary>Холсты второй сцены (T112a3): список собран окном один раз, порядок:
        /// призрак эталона, слой левого игрока, слой правого игрока.</summary>
        IReadOnlyList<GhostCanvas> SecondSceneCanvases { get; }
        GhostCanvas ZoneGhostLeft { get; }
        GhostCanvas ZoneGhostRight { get; }
        bool MediaOk { get; set; }
        bool VideoOk { get; set; }
        bool Media2Ok { get; set; }
        string? SpeedSoundFile { get; }
        string? CurrentCamera { get; set; }
        string? ViewCamera { get; }
        UiMode UiMode { get; }
        DateTime RestartClockGuardUtc { get; set; }

        // часы носителя и игроки пары: типы остаются членами окна (закрытые вложенные типы),
        // фича зовёт их через эти поверхности
        IRecordCardClock FallbackClock { get; }
        IRecordCardClock MusicTailClock { get; }
        IRecordCardDuoRun[] DuoPlayers { get; }

        // методы окна вне области
        double ClockSeconds();
        Dictionary<string, CamTrack> LoadCamRoot(string path);
        string RepoRoot();
        bool DuoAttemptOn();
    }
}
