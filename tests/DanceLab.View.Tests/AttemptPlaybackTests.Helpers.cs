using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class AttemptPlaybackTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: таймер). Шаг автомата
        /// ставит тест через двойник потока: признаки хода выводятся из шага (C1c-1); данные носителя
        /// «стоит или идёт» — через держатель CarrierState: их пишут операции носителя (C1c-2).</summary>
        private void Run(Action<AttemptPlayback, StubAttemptView, RecordingOwner, PlayState, CarrierState, StubAttemptFlow, AttemptFlags> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new RecordingOwner();
                var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
                var carrier = new CarrierState(); // данные носителя «стоит или идёт»: пишут операции носителя (C1c-2)
                var flags = new AttemptFlags(flow, carrier);
                var media = new StubCarrierView(); // заглушки вида (T112s-c6d): файлы не грузятся, вызовы в журнале
                var media2 = new StubCarrierView();
                var speedMedia = new StubCarrierView();
                body(new AttemptPlayback(view, view, view, state, flags, carrier, media, media2, speedMedia, new DispatcherTimer(), null, owner, () => owner), view, owner, state, carrier, flow, flags); // историю пишет владелец (IHistoryActions, T112s-b11)
            });
        }

        /// <summary>Записывающий владелец (IPlaybackOwner): читаемые флаги и вызовы тел AttemptPlayback.
        /// С T112s-b11 владелец же служит IHistoryActions: историю попытка пишет напрямую.</summary>
        private sealed class RecordingOwner : IPlaybackOwner, IHistoryActions
        {
            public List<string> Calls = new List<string>();
            public (bool Done, double Sec)? EndPreviewArgs, AppendAttemptsArgs;
            public bool MediaOk { get; set; } public bool Media2Ok { get; set; } public bool VideoOk { get; set; }
            public bool MusicEnded { get; set; } public bool SpeedSoundOpened { get; set; }
            public double SpeedFactor { get; set; } = 1.0; public double SpeedSoundStep { get; set; } = 1.0;
            public int ViewCount { get; set; } = 1; public double StopPoseStartClock { get; set; } public double Seconds { get; set; }
            public List<string> GuardOpsCalls = new List<string>(); // вызовы операций владельца записываются (T112s-c10a, ревью)
            public void ClearRestartClockGuard() { GuardOpsCalls.Add("ClearRestartClockGuard"); }
            public void ArmRestartClockGuard(DateTime nowUtc) { GuardOpsCalls.Add("ArmRestartClockGuard"); }
            public string? SpeedSoundFile { get; set; }
            public UiMode UiMode { get; set; } = UiMode.Debug; public string MenuHintText { get; } = "подсказка владельца";
            public StubClock TailClock { get; } = new StubClock(); // часы хвоста доступны факту для проверки скорости
            public IAttemptClock MusicTailClock => TailClock;
            public string Pos() => "pos"; public double ClockSeconds() => Seconds;
            public void EndPreview(bool done, double sec) { EndPreviewArgs = (done, sec); Calls.Add("EndPreview"); }
            public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); }
            public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
            public void RestartFromZeroCore(bool viaStartGate) { } // в фактах не зовётся: ветки с носителем закрыты охранами
            public void RestartFromZeroByEffect(string fromStep) => Calls.Add("RestartFromZeroByEffect"); // пуск с нуля действием Restart задачи B2 (B1)
            public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
            public void ShowFinalOverlayByMode() => Calls.Add("ShowFinalOverlayByMode");
            // --- IHistoryActions (T112s-b11): факты читают только AppendAttemptsForAll, прочее пусто ---
            public void EnsureHistory() { }
            public void DeleteHistoryFile(string profileId) { }
            public string HistoryPath(string profileId) => "history";
            public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title) { style = ""; level = ""; typeNo = ""; title = ""; }
            public void AppendPreviewAttempt(AttemptRecord attempt) { }
        }

        /// <summary>Заглушка часов трека (IAttemptClock): факты не ведут музыку, хранит запись скорости.</summary>
        internal sealed class StubClock : IAttemptClock
        {
            public double LastRate = -1;
            public void SetRate(double rate) => LastRate = rate;
            public void Restart() { }
        }
    }
}
