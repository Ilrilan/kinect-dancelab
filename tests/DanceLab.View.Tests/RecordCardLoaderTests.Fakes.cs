// RecordCardLoaderTests.Fakes.cs — заглушки для тестов сущности «чтение записи» (T111f8sl3):
// записывающие заглушки фич носителей, ракурсов и игрового вида. Окно и носители окна не
// создаются; элементы WPF требуют STA (StaRunner, как в RecordCardFeatureTests).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи носителей, T111f8sl3; видео не находится,
    /// результат поиска музыки настраивается полем MusicResult.</summary>
    internal sealed class SplitMedia : IMediaActions
    {
        public readonly List<string> Log = new List<string>();
        public Func<string, string?>? MusicResult;

        public string Pos() { return "0.000"; }
        public void EndPreview(bool done, double sec) { Log.Add("EndPreview " + done); }
        public void ApplyVideoLayout() { Log.Add("ApplyVideoLayout"); }
        public Task EnsureMusicOpenedAsync(int generation, string musicPath) { Log.Add("EnsureMusicOpenedAsync " + generation); return Task.CompletedTask; }
        public void ApplySpeedSound() { Log.Add("ApplySpeedSound"); }
        public void RemoveSpeedSound() { Log.Add("RemoveSpeedSound"); }
        public string? FindVideo(string? fileName) { Log.Add("FindVideo " + (fileName ?? "null")); return null; }
        public string? FindMusic(string seq) { Log.Add("FindMusic " + seq); return MusicResult?.Invoke(seq); }
        public string? MusicFromCatalog(string seq) { Log.Add("MusicFromCatalog " + seq); return null; }
    }

    /// <summary>Записывающая заглушка фичи ракурсов, T111f8sl3.</summary>
    internal sealed class SplitViews : IViewsActions
    {
        public readonly List<string> Log = new List<string>();
        public List<int> CardViewCameras() { Log.Add("CardViewCameras"); return new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; }
        public int CameraNumber(string? camera) { return 1; }
        public void UpdateCardViewCamera() { Log.Add("UpdateCardViewCamera"); }
        public void PopulateAngles(string? videoPath) { Log.Add("PopulateAngles " + (videoPath ?? "null")); }
        public void ApplySecondViewSource() { Log.Add("ApplySecondViewSource"); }
        public string? CurrentCamera => "c01";
        public int ViewCount => 1;
        public string SecondViewCamera => "c03";
        public double ZoomValue => 1.0;
    }

    /// <summary>Записывающая заглушка игрового вида (GameChrome), T111f8sl3.</summary>
    internal sealed class SplitGameView : IRecordCardGameView
    {
        public readonly List<string> Log = new List<string>();
        public void SetTrack(string title) { Log.Add("SetTrack " + title); }
        public void SetPreview(bool on) { Log.Add("SetPreview " + on); }
        public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        public void HideAllOverlays() { Log.Add("HideAllOverlays"); }
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad) { Log.Add("SetGhostUser " + (frame == null ? "кадр пуст" : "кадр есть") + ", отклонения " + (deviationRad == null ? "пусты" : "есть")); } // канал фичи попытки (S135): журнал хранит признаки аргументов
    }
}
