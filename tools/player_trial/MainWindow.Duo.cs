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
    internal sealed partial class MainWindow : Window, IDuoAttemptHost // T111f8du1: поверхность DuoAttemptRunner, реализация явная ниже
    {

        // --- Фича входа: поле области, которое читают оставшиеся в окне методы (шаблон выноса, пункт 5) ---
        private BodyMeasures?[] duoRitualMeasures => login.DuoRitualMeasures;

        // --- Пересылки (шаблон выноса, пункт 5): методы зовутся из других областей окна и из проверок ---
        private void ApplyDuoAnswer(int? place, bool yes) => login.ApplyDuoAnswer(place, yes);
        private void StepDuoHead(int side, double dtSec, ReconstructedPose? pose) => login.StepDuoHead(side, dtSec, pose);
        private static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId) => LoginFeature.CollectBodySpots(frame, trackerId); // зовёт MainWindow.Input.cs:390
        private void EnterSolo(PlayerSide side) => login.EnterSolo(side);
        private void AcceptDuoSlot(PlayerSide side) => login.AcceptDuoSlot(side);
        private void OpenDuoSlotProfiles(PlayerSide side) => login.OpenDuoSlotProfiles(side);
        private void OpenDuoSlotNewProfile(PlayerSide side) => login.OpenDuoSlotNewProfile(side);
        private void SetPlayersCount(int count) => login.SetPlayersCount(count);
        private void StartDuoDemo() => login.StartDuoDemo();
        internal void SetDuoDemoRightBody(int? bodyId) => login.SetDuoDemoRightBody(bodyId); // internal: Regression/DuoPlayerLossRegression (T111f8sr)
        private static ProfileStoreState DuoDemoProfiles() => LoginFeature.DuoDemoProfiles();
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

        /// <summary>Игрок, чьё тело стоит в данном месте (trial-duel, T107d): переходник к DuoAttemptRunner (T111f8du1).</summary>
        private PlayerRun? FindPlayerByBody(int? bodyId) => duoAttempt.FindPlayerByBody(bodyId);

        /// <summary>Второй игрок пары (trial-duel, T107d): переходник к DuoAttemptRunner.</summary>
        private PlayerRun OtherPlayer(PlayerRun run) => duoAttempt.OtherPlayer(run);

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
            videoPanel, ghostPanel, secondViewPanel, duoCenter, views, duoViews, hudPlate,
            duoDividerLayer, duoLeftDivider, duoRightDivider,
            duoAttemptOn: DuoAttemptOn, uiMode: () => uiMode, videoOk: () => videoOk,
            setDuoScreen: on => game.SetDuoScreen(on), applyVideoLayout: ApplyVideoLayout,
            setZoneScore: (index, name, hasScore, running01) => game.SetZoneScore(index, name, hasScore, running01),
            clearZoneGhostLeft: () => zoneGhostLeft.SetUser(null, null),
            clearZoneGhostRight: () => zoneGhostRight.SetUser(null, null));

        /// <summary>Раскладка игрового экрана вдвоём (trial-duel, S4, T107e): переходник
        /// к DuoLayoutView (T111f8du2), зовёт тик окна.</summary>
        private void UpdateDuoLayout() => duoLayout.Update();

        private DuoZoneRenderer? duoZoneField;
        private DuoZoneRenderer duoZone => duoZoneField ??= new DuoZoneRenderer(
            zoneGhostLeft, zoneGhostRight, ghost, mainArea,
            ghostLen: () => ghostLen, track: () => track, duoAttemptOn: DuoAttemptOn,
            playerBySide: side => PlayerBySide(side), coverageOk: comparison => CoverageOk(comparison),
            setZoneLost: (index, lost) => game.SetZoneLost(index, lost),
            setZoneScore: (index, name, hasScore, running01) => game.SetZoneScore(index, name, hasScore, running01),
            duoLostHintSec: DuoLostHintSec);

        /// <summary>Зоны игрового экрана вдвоём (trial-duel, S5, T107e): переходник
        /// к DuoZoneRenderer (T111f8du2), зовёт тик окна.</summary>
        private void UpdateZones(double t) => duoZone.Update(t);

        /// <summary>Узнавание демо-входа вдвоём (T107c, T107c2): позы двух демо-людей одинаковы,
        /// мерки дали бы одно совпадение на обе стороны, поэтому слева принудительно «Аня»,
        /// справа — по варианту (duoDemoMatchKind): «Гость», без совпадения или предложение
        /// с сходством между SuggestAt и KnownAt; в живом входе ProfileMatcher работает как обычно.</summary>
        private ProfileMatch DemoDuoMatch(int side)
        {
            var name = side == 0 ? "Аня" : "Гость";
            UserProfile? profile = null;
            foreach (var p in profiles.Profiles)
            {
                if (p.Name == name)
                {
                    profile = p;
                    break;
                }
            }

            if (side == 0)
            {
                return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }

            switch (duoDemoMatchKind)
            {
                case DuoDemoMatchKind.RightNoMatch:
                    return new ProfileMatch(null, 0.0);
                case DuoDemoMatchKind.RightSuggest:
                    return profile != null
                        ? new ProfileMatch(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)
                        : new ProfileMatch(null, 0.0);
                default:
                    return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }
        }

        /// <summary>«Играть вдвоём» (trial-duel, раздел 4, T107c, T107c2): показывается только когда
        /// за обоими местами закреплены профили; duo истина, оба PlayerRun получают профиль и
        /// мерки своего места, шапка называет обоих, мерки правого места дописываются версией
        /// в его профиль — текущим правый не становится (T107c3), левый игрок становится текущим
        /// в хранилище и входит как сегодня — библиотека открывается.</summary>
        private void EnterDuo()
        {
            // закрепления и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var left = duoSlotProfiles[0];
            var leftMeasures = duoRitualMeasures[0];
            var right = duoSlotProfiles[1];
            var rightMeasures = duoRitualMeasures[1];
            duo = true;
            playersCount = 2;
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                run.Side = i == 0 ? PlayerSide.Left : PlayerSide.Right;
                run.ProfileId = duoSlotProfiles[i]?.Id;
                run.Name = duoSlotProfiles[i]?.Name ?? string.Empty;
                run.BodyId = loginSlots.Slots[i].Id;
                run.Measures = duoRitualMeasures[i];
                run.LegM = run.Measures is { IsValid: true } m && m.LegM > 0
                    ? m.LegM
                    : track?.LegLengthM ?? 0.0;
                // счёт и покрытие попытки: попытки ещё не было (заполняет ход попытки, T107d)
                run.Scorer = null;
                run.LastScore = null;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.LostSinceSec = null;
            }

            // мерки правого места дописываются версией в его профиль, как вход одного
            // (trial-duel, раздел 4, T107c3): без мерок его профиль не узнать в следующий раз;
            // текущим правый не становится, список профилей обновляется
            if (right != null && rightMeasures is { IsValid: true })
            {
                var updated = right.WithVersion(rightMeasures);
                var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            ResetDuoLogin(); // часы и счёт входа — с чистого листа для возможного возврата на вход
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            if (left != null)
            {
                EnterAs(left, leftMeasures); // левый игрок входит, как сегодня (S60, S61)
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }

        /// <summary>Текст плашки шапки для игры вдвоём (trial-duel, S2, T107c): «Аня и Михаил».</summary>
        private string DuoHeaderText()
        {
            var left = duoPlayers[0].Name;
            var right = duoPlayers[1].Name;
            if (left.Length == 0)
            {
                return right;
            }

            if (right.Length == 0)
            {
                return left;
            }

            return left + " и " + right;
        }

        /// <summary>Заполнение демо-игрока пары из профиля (T107c): сторона, профиль, имя, мерки.</summary>
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile)
        {
            var run = duoPlayers[index];
            run.Side = side;
            run.ProfileId = profile?.Id;
            run.Name = profile?.Name ?? string.Empty;
            run.BodyId = null;
            run.Measures = profile?.Reference is { IsValid: true } m ? m : null;
            run.LegM = profile?.Reference is { IsValid: true } r && r.LegM > 0
                ? r.LegM
                : track?.LegLengthM ?? 0.0;
            run.Scorer = null;
            run.LastScore = null;
            run.CoverageSum = 0;
            run.CoverageCount = 0;
            run.LostSinceSec = null;
            run.LastFrame = null;
            run.LastComparison = null;
        }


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
        double IDuoAttemptHost.DuoDemoLagSec => DuoDemoLagSec;
        TrialParams IDuoAttemptHost.TrialParams => trialParams;
        double IDuoAttemptHost.ClockSeconds() => ClockSeconds();
        List<BodySpot> IDuoAttemptHost.AttemptBodySpots() => login.AttemptBodySpots();
        TrialComparison? IDuoAttemptHost.StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score)
            => StepUserBody(body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);
    }
}
