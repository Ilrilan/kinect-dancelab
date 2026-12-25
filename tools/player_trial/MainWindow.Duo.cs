// MainWindow.Duo.cs — вход и попытка вдвоём: места, демо-вход, живой ход пары.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IDuoAttemptHost, IDuoEntryHost // T111f8du1: поверхность DuoAttemptRunner, T111f8du3: поверхность DuoEntryOps; реализации явные ниже
    {

        // --- Пересылки (шаблон выноса, пункт 5): методы зовутся из других областей окна и из проверок ---
        private void ApplyDuoAnswer(int? place, bool yes) => login.ApplyDuoAnswer(place, yes);
        private void StepDuoHead(int side, double dtSec, ReconstructedPose? pose) => login.StepDuoHead(side, dtSec, pose);
        internal static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId) => LoginFeature.CollectBodySpots(frame, trackerId); // зовёт MainWindow.Input.cs:390; internal: InputWindowHost (T111f8in4)
        private void EnterSolo(PlayerSide side) => login.EnterSolo(side);
        private void AcceptDuoSlot(PlayerSide side) => login.AcceptDuoSlot(side);
        private void OpenDuoSlotProfiles(PlayerSide side) => login.OpenDuoSlotProfiles(side);
        private void OpenDuoSlotNewProfile(PlayerSide side) => login.OpenDuoSlotNewProfile(side);
        private void SetPlayersCount(int count) => login.SetPlayersCount(count);
        internal void StartDuoDemo() => login.StartDuoDemo(); // internal: StartupRecordShots (T111f8st2)
        internal void SetDuoDemoRightBody(int? bodyId) => login.SetDuoDemoRightBody(bodyId); // internal: Regression/DuoPlayerLossRegression (T111f8sr)
        internal static ProfileStoreState DuoDemoProfiles() => LoginFeature.DuoDemoProfiles(); // internal: WindowStartup (T111f8st4)
        private void EnterAs(UserProfile profile, BodyMeasures? measures) => login.EnterAs(profile, measures);

        // --- Попытка вдвоём (T111f8du1): тела ушли в Features/DuoAttemptRunner.cs слово в слово,
        // окно держит переходники; данные пары (duoPlayers, attemptSlots) живут в раннере, окно
        // отдаёт те же экземпляры под прежними именами. ---
        private DuoAttemptRunner? duoAttemptField;
        private DuoAttemptRunner duoAttempt => duoAttemptField ??= new DuoAttemptRunner(this);

        /// <summary>Игрок по стороне места (trial-duel, раздел 4): переходник к DuoAttemptRunner (T111f8du1).</summary>
        private PlayerRun PlayerBySide(PlayerSide side) => duoAttempt.PlayerBySide(side);

        /// <summary>Попытка вдвоём в ходу (trial-duel, раздел 4, T107d): игра вдвоём и выбраны два игрока.</summary>
        private bool DuoAttemptOn() => duo && playersCount == 2;

        /// <summary>Кадр демонстрационного игрока на полу (trial-duel, T107f2): переходник к DuoAttemptRunner (T111f8du1).</summary>
        internal static CanonicalFrame DemoFrameOnFloor(CanonicalFrame frame, double groundShift) => DuoAttemptRunner.DemoFrameOnFloor(frame, groundShift); // internal: Regression/DuoGestureFloorRegression (T111f8sr)

        /// <summary>Старт попытки вдвоём с нуля (trial-duel, раздел 4 «Ход попытки», T107d):
        /// переходник к DuoAttemptRunner (T111f8du1).</summary>
        private void StartDuoAttempt() => duoAttempt.StartDuoAttempt();

        /// <summary>Тик попытки вдвоём (trial-duel, раздел 4 «Ход попытки» и «Счёт», T107d):
        /// переходник к DuoAttemptRunner (T111f8du1).</summary>
        private void UpdateLiveDuo(double t) => duoAttempt.UpdateLiveDuo(t);

        // --- Раскладка и зоны (T111f8du2): тела ушли в DuoLayoutView (tools/player_trial/DuoLayoutView.cs)
        // и Features/DuoZoneRenderer.cs слово в слово; окно держит ленивые экземпляры и переходники
        // с прежними именами — их зовут тик окна (MainWindow.Startup.cs) ---
        private DuoLayoutView? duoLayoutField;
        private DuoLayoutView duoLayout => duoLayoutField ??= new DuoLayoutView(
            videoPanel, ghostPanel, secondViewPanel, duoCenter, views, duoScreen.DuoViews, hudPlate,
            duoScreen.DividerLayer, duoScreen.LeftDivider, duoScreen.RightDivider,
            duoAttemptOn: DuoAttemptOn, uiMode: () => settingsState.UiMode, videoOk: () => carrierState.VideoOk,
            setDuoScreen: on => game.SetDuoScreen(on), applyVideoLayout: ApplyVideoLayout,
            setZoneScore: (index, name, hasScore, running01) => game.SetZoneScore(index, name, hasScore, running01),
            clearZoneGhostLeft: () => duoScreen.ZoneGhostLeft.SetUser(null, null),
            clearZoneGhostRight: () => duoScreen.ZoneGhostRight.SetUser(null, null));

        /// <summary>Раскладка игрового экрана вдвоём (trial-duel, S4, T107e): переходник
        /// к DuoLayoutView (T111f8du2), зовёт тик окна.</summary>
        private void UpdateDuoLayout() => duoLayout.Update();

        private DuoZoneRenderer? duoZoneField;
        private DuoZoneRenderer duoZone => duoZoneField ??= new DuoZoneRenderer(
            duoScreen.ZoneGhostLeft, duoScreen.ZoneGhostRight, ghost, mainArea,
            ghostLen: () => ghostLen, track: () => track, duoAttemptOn: DuoAttemptOn,
            playerBySide: side => PlayerBySide(side), coverageOk: comparison => CoverageOk(comparison),
            setZoneLost: (index, lost) => game.SetZoneLost(index, lost),
            setZoneScore: (index, name, hasScore, running01) => game.SetZoneScore(index, name, hasScore, running01),
            duoLostHintSec: WindowLoginState.DuoLostHintSec);

        /// <summary>Зоны игрового экрана вдвоём (trial-duel, S5, T107e): переходник
        /// к DuoZoneRenderer (T111f8du2), зовёт тик окна.</summary>
        private void UpdateZones(double t) => duoZone.Update(t);

        // --- Вход вдвоём (T111f8du3): тела ушли в Features/DuoEntryOps.cs слово в слово; окно держит
        // ленивый экземпляр и переходники с прежними именами, доступностью и сигнатурами — их зовут
        // MainWindow.Flow.Login.cs и фича входа через ILoginHost; состояние окна сущность читает
        // и пишет через узкую поверхность IDuoEntryHost (реализация явная ниже) ---
        private DuoEntryOps? duoEntryOpsField;
        private DuoEntryOps duoEntryOps => duoEntryOpsField ??= new DuoEntryOps(this, preGame);

        /// <summary>Узнавание демо-входа вдвоём (T107c, T107c2): переходник к DuoEntryOps (T111f8du3).</summary>
        private ProfileMatch DemoDuoMatch(int side) => duoEntryOps.DemoDuoMatch(side);

        /// <summary>«Играть вдвоём» (trial-duel, раздел 4, T107c, T107c2): переходник к DuoEntryOps (T111f8du3).</summary>
        private void EnterDuo() => duoEntryOps.EnterDuo();

        /// <summary>Текст плашки шапки для игры вдвоём (trial-duel, S2, T107c): переходник к DuoEntryOps (T111f8du3).</summary>
        private string DuoHeaderText() => duoEntryOps.DuoHeaderText();

        /// <summary>Заполнение демо-игрока пары из профиля (T107c): переходник к DuoEntryOps (T111f8du3).</summary>
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => duoEntryOps.FillDemoPlayer(index, side, profile);


        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        /// <summary>Панель видео: видимое окно следящего кадра (высота окна для клампа и центра панорамы).</summary>
        internal readonly Grid videoPanel = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x0a, 0x0b, 0x0e)), Margin = new Thickness(10, 0, 5, 10), ClipToBounds = true }; // internal: Regression/CatalogBrowseRegression (К16-cat1)
        internal readonly GhostCanvas ghost = new GhostCanvas { UserAtReferenceRoot = true }; // фигура игрока у корня эталона (S123, T110g); internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2), поле только для чтения
        /// <summary>Панель сцены: призрак + HUD + оверлеи; её снимает тур (S34) вместе с HUD.</summary>
        internal readonly Grid ghostPanel = new Grid { Margin = new Thickness(5, 0, 10, 10) }; // internal: Regression/CatalogBrowseRegression (К16-cat1)
        /// <summary>Панель второго вида внутри ghostPanel: правый нижний угол, ширину и высоту
        /// (16:9) ведёт UpdateSecondView; сквозные жесты не ловит. Прячется при одном ракурсе (S136).</summary>
        internal readonly Grid secondViewPanel = new Grid // internal: Regression/UiGameScreensRegression (T111f8sr)
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 8, 8),
            IsHitTestVisible = false,
            Visibility = Visibility.Collapsed,
        };
        /// <summary>Число игроков для запуска попытки (trial-duel, раздел 4): 1 или 2; по умолчанию 2 при duo.</summary>
        internal int playersCount = 1; // internal: Regression/DuoLoginEntranceRegression (T111f8sr)
        /// <summary>Игроки пары: индекс 0 — левое место, 1 — правое (trial-duel, раздел 4, T107c);
        /// только чтение: тот же массив из DuoAttemptRunner (T111f8du1), элементы не переназначаются.</summary>
        internal PlayerRun[] duoPlayers => duoAttempt.DuoPlayers; // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        /// <summary>Места игроков на попытке (trial-duel, раздел 4 «Ход попытки», T107d): экземпляр
        /// попытки, отдельный от мест входа; только чтение: тот же экземпляр из DuoAttemptRunner (T111f8du1).</summary>
        internal PlayerSlots attemptSlots => duoAttempt.AttemptSlots; // internal: Regression/DuoPlayStartRegression, DuoPlayerLossRegression (T111f8sr)
        /// <summary>Профили, закреплённые за местами (trial-duel, раздел 4, T107c2): узнанный
        /// сам при конце счёта, «Это я», выбранный или созданный; «Играть вдвоём» — только
        /// когда закреплены оба. null — место ещё без профиля.</summary>
        internal UserProfile?[] duoSlotProfiles => Profiles.duoSlotProfiles; // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
        /// <summary>Центральная колонка duoViews: то же, что колонка видео одиночной игры —
        /// панель сцены с призраком эталона, поверх неё панель видео, когда запись с видео.</summary>
        internal readonly Grid duoCenter = new Grid(); // internal: Regression/DuoPlayStartRegression (T111f8sr)
        internal readonly Grid views = new Grid(); // internal: Regression/DuoPlayStartRegression, DuoPlaySoloRegression (T111f8sr)
        internal CanonicalTrack? track; // internal: Regression/PreGamePlaybackRegression (T111f8sr)
        private GhostLengths ghostLen { get => attemptFeature.ghostLen; set => attemptFeature.ghostLen = value; } // пересылка: поле переехало в AttemptFeature (T111f5b); зовут Duo и Card

        // --- Явная реализация IDuoAttemptHost (T111f8du1): поверхность DuoAttemptRunner, по одной строке на член ---
        bool IDuoAttemptHost.DuoAttemptOn() => DuoAttemptOn();
        PlayerSession? IDuoAttemptHost.Session => session;
        bool IDuoAttemptHost.NoSensor => opts.NoSensor;
        CanonicalTrack? IDuoAttemptHost.Track => track;
        bool IDuoAttemptHost.PreviewMode => previewMode;
        double IDuoAttemptHost.ReferenceGroundShift => referenceGroundShift;
        double IDuoAttemptHost.DuoDemoLagSec => WindowLoginState.DuoDemoLagSec;
        TrialParams IDuoAttemptHost.TrialParams => settingsState.TrialParams;
        double IDuoAttemptHost.ClockSeconds() => ClockSeconds();
        List<BodySpot> IDuoAttemptHost.AttemptBodySpots() => login.AttemptBodySpots();
        TrialComparison? IDuoAttemptHost.StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score)
            => StepUserBody(body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);

        // --- Явная реализация IDuoEntryHost (T111f8du3): поверхность DuoEntryOps, по одной строке на член ---
        UserProfile?[] IDuoEntryHost.DuoSlotProfiles => duoSlotProfiles;
        BodyMeasures?[] IDuoEntryHost.DuoRitualMeasures => login.DuoRitualMeasures; // пересылка duoRitualMeasures снята: после выноса читателей не осталось
        bool IDuoEntryHost.Duo { set => duo = value; }
        int IDuoEntryHost.PlayersCount { get => playersCount; set => playersCount = value; }
        PlayerRun[] IDuoEntryHost.DuoPlayers => duoPlayers;
        PlayerSlots IDuoEntryHost.LoginSlots => windowLoginState.LoginSlots;
        CanonicalTrack? IDuoEntryHost.Track => track;
        ProfileStoreState IDuoEntryHost.Profiles { get => profiles; set => profiles = value; }
        DuoDemoMatchKind IDuoEntryHost.DuoDemoMatchKind => windowLoginState.DuoDemoMatchKind;
        string? IDuoEntryHost.RemeasureProfileId { set => Profiles.remeasureProfileId = value; }
        void IDuoEntryHost.SaveProfiles() => SaveProfiles();
        void IDuoEntryHost.SetProfiles(ProfileStoreState profiles) => preGame.SetProfiles(profiles);
        void IDuoEntryHost.ResetDuoLogin() => ResetDuoLogin();
        void IDuoEntryHost.EnterAs(UserProfile profile, BodyMeasures? measures) => EnterAs(profile, measures);
        void IDuoEntryHost.ShowPreGame(bool on) => ShowPreGame(on);
    }
}
