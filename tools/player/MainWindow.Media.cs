// MainWindow.Media.cs — носители и музыка: пересылки области в MediaFeature.
// Фича вынесена в Features/MediaFeature.cs (T111f5b, specs/player/architecture.md,
// «Шаблон выноса фичи»): методы области переехали туда слово в слово; здесь остались
// пересылки для чужих вызовов (шаг 5 шаблона), свойство фичи и явные реализации
// IMediaHost — члены окна (в том числе поля области, оставшиеся в окне по дополнению
// к задаче), одноимённые методы private в файлах других областей, их видимость задача
// не меняет.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, IMediaHost, IGameChecks
    {
        private MediaFeature? _mediaFeature;

        /// <summary>Фича «носители» (видео, музыка, скорость) и показ (T111f5b): создаётся
        /// лениво, при первом обращении из пересылок. Поверхность хода танца передаётся отложенно
        /// (правило 9, T111f3-lite): resolving в момент вызова, ленивые свойства окна не зацикливаются.
        /// Хранилище поиска файлов строит окно и передаёт фиче параметром (T112s-c6c).</summary>
        private MediaFeature mediaFeature => _mediaFeature ??= new MediaFeature(this, game, carrierView, this, debugPanel.SoundValue, () => attemptFeature, // носитель фиче отдаёт обёрткой (T112s-c6d)
            // второй вид — окно за поверхностью ISecondSceneView (T112s-c6e)
            () => recordCard, () => historyFeature, () => login, new MediaFiles(this), Clock);

        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---
        private void ApplyVideoLayout() => mediaFeature.ApplyVideoLayout();
        private void StartPreview() => mediaFeature.StartPreview();
        internal void StopPreviewByButton() => mediaFeature.StopPreviewByButton(); // internal: WindowFlowActions (T111f8in3)
        internal void ApplySpeedSound() => mediaFeature.ApplySpeedSound(); // internal: CarrierWindowHost (T111f8mw4)
        private void RemoveSpeedSound() => mediaFeature.RemoveSpeedSound();
        private void TrackSpeedSound() => mediaFeature.TrackSpeedSound();
        internal string? FindVideo(string? fileName) => mediaFeature.FindVideo(fileName);
        internal string Pos() => mediaFeature.Pos(); // internal: Regression/UiStartRegression (T111f8sr)
        internal string Dur() => mediaFeature.Dur(); // internal: Regression/MusicPlaybackRegression.cs, MusicShortWavRegression.cs, Regression/UiStartRegression (T111f8sr)

        // --- Поведение окна вне области, которое зовёт переносимый код фичи. Явные
        // реализации: одноимённые методы окна private в файлах других областей (Card,
        // Play, Login, Startup, Journal, Duo, Other) — задача их видимость не меняет. ---
        double IMediaHost.ClockSeconds() => ClockSeconds();
        bool IMediaHost.DuoAttemptOn() => DuoAttemptOn();
        void IMediaHost.SayDebug(string line) => SayDebug(line);
        string IMediaHost.RepoRoot() => RepoRoot();
        void IMediaHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        void IMediaHost.ShowPreviewDoneScreen() => preGame.Show(PreGameScreen.PreviewDone);
        void IMediaHost.PreviewHistoryUpdated(IReadOnlyList<AttemptRecord> attempts) => preGame.SetHistory(attempts);
        void IMediaHost.SetTailClockRate(double rate) => carrierState.MusicTailClock.SetRate(rate);
        IEnumerable<string?> IMediaHost.DuoProfileIds() => duoPlayers.Select(run => run.ProfileId);

        // --- Поля области, оставшиеся в окне (дополнение к T111f5b): доступ фичи через
        // поверхность. Флаги носителей и поколение пишет сброс при загрузке записи (T112s-c3),
        // звук скорости — SpeedSoundController; остальные — только чтение. ---
        Options IMediaHost.Opts => opts;
        UiMode IMediaHost.UiMode => settingsState.UiMode;
        ProfileStoreState IMediaHost.Profiles => profiles;
        IReadOnlyList<RecordEntry> IMediaHost.Catalog => catalog;
        IReadOnlyList<AttemptRecord> IMediaHost.History => history; // только чтение: дозапись показа — операция владельца (T112s-c5)
        string IMediaHost.HistoryOwner => historyFeature.historyOwner;
        bool IMediaHost.DemoHistory => historyFeature.demoHistory;
        bool IMediaHost.PreviewMode => previewMode; // только чтение: флаг у AttemptFeature, запись — команды (T111f3-lite)
        bool IMediaHost.MediaOk { get => carrierState.MediaOk; set => carrierState.MediaOk = value; }
        bool IMediaHost.VideoOk { get => carrierState.VideoOk; set => carrierState.VideoOk = value; }
        bool IMediaHost.MusicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }
        bool IMediaHost.Media2Ok { get => carrierState.Media2Ok; set => carrierState.Media2Ok = value; }
        int IMediaHost.ViewCount => viewsFeature.ViewCount;
        string? IMediaHost.CurrentMusicFile { get => carrierState.CurrentMusicFile; set => carrierState.CurrentMusicFile = value; }
        int IMediaHost.MediaGeneration { get => carrierState.MediaGeneration; set => carrierState.MediaGeneration = value; }
        double IMediaHost.SpeedFactor => speedFactor;
        ICarrierView IMediaHost.Media2 => carrierView2; // обёртки носителей (T112s-c6d)
        ICarrierView IMediaHost.SpeedMedia => speedCarrierView;
        // VideoPanel, GhostPanel и SecondViewPanel ушли на ISecondSceneView (T112s-c6e);
        // операции панели видео окно даёт на своём поле videoPanel (T112s-c6f)
        void ISecondSceneView.SetVideoPanelColumn(int column, int columnSpan)
        {
            Grid.SetColumn(videoPanel, column);
            Grid.SetColumnSpan(videoPanel, columnSpan);
        }

        void ISecondSceneView.ShowVideoPanel(bool visible) => videoPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        TimeSpan? IMediaHost.PendingRestore { set => carrierState.PendingRestore = value; } // сброс при загрузке записи слот очищает (T112y-b2-b)
        bool IMediaHost.PendingResume { set => carrierState.PendingResume = value; }
        string? IMediaHost.SpeedSoundFile { get => carrierState.SpeedSoundFile; set => carrierState.SpeedSoundFile = value; }
        double IMediaHost.SpeedSoundStep { get => carrierState.SpeedSoundStep; set => carrierState.SpeedSoundStep = value; }
        bool IMediaHost.SpeedSoundOpened { get => carrierState.SpeedSoundOpened; set => carrierState.SpeedSoundOpened = value; }
        string? IMediaHost.SpeedSoundFailedFile { get => carrierState.SpeedSoundFailedFile; set => carrierState.SpeedSoundFailedFile = value; }
        double IMediaHost.SpeedSoundFailedStep { get => carrierState.SpeedSoundFailedStep; set => carrierState.SpeedSoundFailedStep = value; }
        string? IMediaHost.SpeedSoundFailMessage { set => carrierState.SpeedSoundFailMessage = value; }
        DateTime IMediaHost.SpeedSoundAppliedUtc { get => carrierState.SpeedSoundAppliedUtc; set => carrierState.SpeedSoundAppliedUtc = value; }
        string? IMediaHost.SpeedSoundPendingSource { get => carrierState.SpeedSoundPendingSource; set => carrierState.SpeedSoundPendingSource = value; }
        int IMediaHost.SpeedSoundRetries { get => carrierState.SpeedSoundRetries; set => carrierState.SpeedSoundRetries = value; }

        // --- Поверхность проверок IGameChecks (T111f5a2): записи флагов носителей от водителей
        // проверок и снимков. Когда флаги переедут к владельцу (MediaFeature, T111f3-lite),
        // поменяются только эти строки — водители зовут IGameChecks. ---
        void IGameChecks.SetMediaOk(bool value) => carrierState.MediaOk = value;
        void IGameChecks.SetMusicEnded(bool value) => carrierState.MusicEnded = value;
    }
}
