// IRecordCardLoaderHost.cs — поверхность окна для ветки мост-загрузчик (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): 28 линз RecordCardHostBridge после снятия
// состояния попытки (T112a4-a) и слота с намерением (T112y-b2-b) плюс RepoRoot и
// LoadCamRoot, всего 30 членов; установщик у линзы только там,
// где RecordCardLoader пишет через неё (записи сверены по коду RecordCardLoader.cs).
// Строка состояния — операция ShowStatus, призраки зон — узкая поверхность
// IGhostCanvasView (правило 9 шаблона выноса, T112s-c7): типов окна в показе нет.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для моста карточки и загрузчика записи (RecordCardHostBridge,
    /// RecordCardLoader, T112a4-b): члены их линз; установщики у членов, которые пишет загрузчик.</summary>
    internal interface IRecordCardLoaderHost
    {
        // показ
        /// <summary>Строка состояния карточки (S25): текст и полная подсказка за один показ.</summary>
        void ShowStatus(string text, string toolTip);

        // состояние окна вне области, чьё значение даёт окно
        Options Opts { get; }
        IRecordCardClock FallbackClock { get; }
        int SecondViewCorrections { get; set; }
        string? CurrentVideoFile2 { get; set; }
        string? CurrentVideoFile { get; set; }
        double ReferenceGroundShift { get; set; }
        CanonicalTrack? Track { get; set; }
        Dictionary<string, CamTrack> CamTracks { get; set; }
        FrameFollower Follower { get; set; }
        string? CurrentMusicFile { get; set; }
        bool MusicEnded { get; } // пишет сброс носителей на фиче Media (T112s-c3)
        int MediaGeneration { get; } // пишет сброс носителей на фиче Media (T112s-c3)
        double LastVideoSeconds { get; set; }
        ICarrierView Media { get; } // вид носителя окна (T112s-c6a)
        ICarrierView Media2 { get; } // вид второго носителя окна (T112s-c6a)
        IGhostCanvasView Ghost { get; }

        /// <summary>Холсты второй сцены (T112a3): список собран окном один раз, порядок:
        /// призрак эталона, слой левого игрока, слой правого игрока.</summary>
        IReadOnlyList<GhostCanvas> SecondSceneCanvases { get; }
        IGhostCanvasView ZoneGhostLeft { get; }
        IGhostCanvasView ZoneGhostRight { get; }
        bool MediaOk { get; } // пишет сброс носителей на фиче Media (T112s-c3)
        bool VideoOk { get; set; }
        bool Media2Ok { get; } // пишет сброс носителей на фиче Media (T112s-c3)
        string? CurrentCamera { get; set; }
        string? ViewCamera { get; }
        UiMode UiMode { get; }

        // методы окна вне области
        Dictionary<string, CamTrack> LoadCamRoot(string path);
        string RepoRoot();
    }
}
