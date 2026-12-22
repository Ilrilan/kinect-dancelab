// T111f8s (T111f8, specs/player/trial-architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Canonical;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubAttemptView : IAttemptView
    {
        public List<string> Calls { get; } = new List<string>();

        // T111f8q: полная запись аргументов табло (числа, терявшиеся в строках Calls)
        public (double TSec, double DurationSec)? TimeArgs;
        public (bool HasScore, double Running01, double Total01, int Errors)? ScoreArgs;
        public double? LastSpeed;
        public double? LastZoom;
        public double ZoomValueValue = 1.0;
        public void SetPauseMenuHint(string text) => Calls.Add("SetPauseMenuHint " + text);
        public void SetPauseMenu(bool open) => Calls.Add("SetPauseMenu " + open);
        public void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera)
            => Calls.Add("SetPauseCameraScreens " + string.Join(",", positions) + " cur=" + currentCamera + " views=" + viewCount + " second=" + secondCamera);
        public void OpenPauseCamera() => Calls.Add("OpenPauseCamera");
        public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
        public void OpenPauseViews() => Calls.Add("OpenPauseViews");
        public void ClosePauseViewsToCamera() => Calls.Add("ClosePauseViewsToCamera");
        public void OpenPauseSecondRow() => Calls.Add("OpenPauseSecondRow");
        public void OpenPauseMainRow() => Calls.Add("OpenPauseMainRow");
        public void TurnPauseCameraPage(int delta) => Calls.Add("TurnPauseCameraPage " + (delta >= 0 ? "+" : string.Empty) + delta);
        public bool PauseCameraOpen => false;
        public bool PauseViewsOpen => false;
        public void SetTime(double tSec, double durationSec)
        {
            TimeArgs = (tSec, durationSec);
            Calls.Add("SetTime " + tSec.ToString("0.0", CultureInfo.InvariantCulture));
        }
        public void SetScore(bool hasScore, double running01, double total01, int errors)
        {
            ScoreArgs = (hasScore, running01, total01, errors);
            Calls.Add("SetScore " + hasScore);
        }
        public void SetPlaying(bool playing) => Calls.Add("SetPlaying " + playing);
        public void SetPaused(bool paused) => Calls.Add("SetPaused " + paused);
        public void SetSpeed(double speed)
        {
            LastSpeed = speed;
            Calls.Add("SetSpeed " + speed.ToString("0.0", CultureInfo.InvariantCulture));
        }
        public void SetZoom(double zoom)
        {
            LastZoom = zoom;
            Calls.Add("SetZoom " + zoom.ToString("0.0", CultureInfo.InvariantCulture));
        }
        public void ShowCountdown(int? seconds) => Calls.Add("ShowCountdown " + (seconds?.ToString() ?? "null"));
        public void ShowPrepare(string? text) => Calls.Add("ShowPrepare " + (text ?? "null"));
        public void SetPreview(bool on) => Calls.Add("SetPreview " + on);
        public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)
            => Calls.Add("ShowFinal " + (title ?? "null") + " " + (bigText ?? "null") + " "
                + (stats == null ? "null" : stats.Replace(Environment.NewLine, " | ")));
        public void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
            => Calls.Add("ShowFinalDuo " + columns.Count);
        public void SetStopPoseHold(bool visible, int secondsLeft) => Calls.Add("SetStopPoseHold " + visible + " " + secondsLeft);
        public void SetStartGateHint(string hint) => Calls.Add("SetStartGateHint " + hint);
        public void ShowStartGate(bool open) => Calls.Add("ShowStartGate " + open);
        public void SetStartGateProgress(double fraction01) => Calls.Add("SetStartGateProgress " + fraction01.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetHud(string text) => Calls.Add("SetHud " + text.Replace(Environment.NewLine, " | "));
        public void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine, string floorLine, string? legLine)
            => Calls.Add("SetPauseHud " + poseLine + "| " + totalLine + "| " + errorsLine + "| " + timeLine + "| " + floorLine + "| " + (legLine ?? "null"));
        public void SetCountdown(int seconds) => Calls.Add("SetCountdown " + seconds);
        public void SetCountdownOverlay(bool visible) => Calls.Add("SetCountdownOverlay " + visible);
        public void SetPlayButton(bool paused) => Calls.Add("SetPlayButton " + paused);
        public void SetFinalCard(string title, string total, string stats, double totalFontSize)
            => Calls.Add("SetFinalCard " + title + " " + total + " "
                + stats.Replace(Environment.NewLine, " | ") + " " + totalFontSize);
        public void SetFinalDuoCard(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
            => Calls.Add("SetFinalDuoCard " + columns.Count + " " + duration);
        public void SetFinalLayout(bool duo) => Calls.Add("SetFinalLayout " + duo);
        public void SetFinalCardVisible(bool visible) => Calls.Add("SetFinalCardVisible " + visible);
        public void SetVideoZoom(double zoom) => Calls.Add("SetVideoZoom " + zoom.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetVideoPan(double x, double y) => Calls.Add("SetVideoPan " + x.ToString("0.0", CultureInfo.InvariantCulture) + " " + y.ToString("0.0", CultureInfo.InvariantCulture));
        public void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom)
            => Calls.Add("SetGhostFrame " + hasBox);
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad) => Calls.Add("SetGhostUser " + (frame != null));
        public void SetGhostLengths(GhostLengths lengths) => Calls.Add("SetGhostLengths");
        public double ZoomValue => ZoomValueValue;
        public double VideoPanelHeight => 500.0;
        public double GhostWidth => 300.0;
        public double GhostHeight => 400.0;
    }
}
