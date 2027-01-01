// T111f8s (T111f8, specs/player/architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.

using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи карточки записи (правило 9, T111f5b3-2): ход танца
    /// зовёт «К трекам» и строку состояния карточки на прежнем месте.</summary>
    internal sealed class StubAttemptCard : IRecordCardActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void BackToLibrary() => Calls.Add("BackToLibrary");
        public RecordEntry? TitleEntry(string seq) => null;
    }

    /// <summary>Записывающая заглушка фичи носителей (правило 9, T111f5b3-2): ход танца зовёт
    /// позицию и конец показа на прежнем месте.</summary>
    internal sealed class StubAttemptMedia : IMediaActions
    {
        public List<string> Calls { get; } = new List<string>();
        public string Pos() { Calls.Add("Pos"); return "0.000"; }
        public void EndPreview(bool done, double sec) => Calls.Add("EndPreview " + done + " " + sec.ToString("0.0", CultureInfo.InvariantCulture));
        public void ApplyVideoLayout() { }
        public System.Threading.Tasks.Task EnsureMusicOpenedAsync(int generation, string musicPath) => System.Threading.Tasks.Task.CompletedTask;
        public void ApplySpeedSound() { }
        public void ResetForNewRecord() { }
        public string? FindVideo(string? fileName) => null;
        public string? FindMusic(string seq) => null;
        public string? MusicFromCatalog(string seq) => null;
    }

    /// <summary>Заглушка фичи истории (правило 9, T111f5b3-2): попытка пишет строки истории
    /// на прежнем месте.</summary>
    internal sealed class StubAttemptHistory : IHistoryActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void EnsureHistory() { }
        public void DeleteHistoryFile(string profileId) { }
        public void AppendAttemptsForAll(bool done, double sec) => Calls.Add("AppendAttemptsForAll " + done);
        public string HistoryPath(string profileId) => string.Empty;
        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        { style = ""; level = ""; typeNo = ""; title = ""; }
        public void AppendPreviewAttempt(AttemptRecord attempt) { }
    }

    /// <summary>Записывающая заглушка фичи входа (правило 9, T111f5b3-2): попытка зовёт
    /// мерки входа на прежнем месте.</summary>
    internal sealed class StubAttemptLogin : ILoginActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void UpdateDuoLoginPanel() { }
        public DanceLab.Core.Profiles.BodyMeasures? LoginMeasures() => null;
        public double ProfileLegM() { Calls.Add("ProfileLegM"); return 0.9; }
        public void ShowPreGame(bool on) { }
    }

    /// <summary>Записывающая заглушка фичи ракурсов (правило 9, T111f5b3-2): попытка зовёт
    /// положения и номера камер на прежнем месте (экраны ракурсов паузы).</summary>
    internal sealed class StubAttemptViews : IViewsActions
    {
        public List<string> Calls { get; } = new List<string>();
        public List<int> CardViewCameras() { Calls.Add("CardViewCameras"); return new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; }
        public int CameraNumber(string? camera) { Calls.Add("CameraNumber " + (camera ?? "null")); return 1; }
        public void UpdateCardViewCamera() { }
        public void PopulateAngles(string? videoPath) { }
        public void ApplySecondViewSource() { }
        public string? CurrentCamera => "c01";
        public int ViewCount => 1;
        public string SecondViewCamera => "c03";
        public double ZoomValue => 1.0;
    }

    /// <summary>Записывающая заглушка фичи сцены (правило 9, T111f5b3-2): попытка зовёт сэмплы
    /// пола и строку HUD пола на прежнем месте.</summary>
    internal sealed class StubAttemptScene : ISceneActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => Calls.Add("CollectFloorSample");
        public string FloorHudLine(CultureInfo inv) { Calls.Add("FloorHudLine"); return "пол: оцениваю"; }
        public double FloorYm => 0.9;
        public void ResetFloor() { Calls.Add("ResetFloor"); }
        public void ClearRawFloor() { Calls.Add("ClearRawFloor"); } // новый член ISceneActions (T112a2-a)
    }
}
