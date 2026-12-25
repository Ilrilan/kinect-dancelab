// MainWindow.Login.cs — ступени входа: pregame, логин, режимы входа.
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
    internal sealed partial class MainWindow : Window, ILoginHost
    {

        // --- Фича входа (шаблон выноса, T111f5b, пункт 4): ленивое создание, конструктор окна не правится.
        // Чужие фичи — узкие поверхности (правило 9, T111f5b3): профили — лениво через Func,
        // фичи профилей и входа зовут друг друга в ответ. ---
        private LoginFeature? _login;
        private LoginFeature login => _login ??= new LoginFeature(this, preGame, journal, () => Profiles, sceneCheckFeature, preGameFlow); // раковина событий передана фиче (T111f4)

        // --- ILoginHost: явная реализация окна (шаблон выноса, пункт 3; члены окна остаются на месте) ---
        Stage ILoginHost.Stage { get => stage; set => stage = value; }
        RitualState ILoginHost.LastRitualState { get => lastRitualState; set => lastRitualState = value; }
        Options ILoginHost.Opts => opts;
        PlayerSession? ILoginHost.Session => session;
        UiMode ILoginHost.UiMode => settingsState.UiMode;
        ProfileStoreState ILoginHost.Profiles { get => profiles; set => profiles = value; }
        CanonicalTrack? ILoginHost.Track => track;
        bool ILoginHost.Duo { get => duo; set => duo = value; }
        int ILoginHost.PlayersCount { get => playersCount; set => playersCount = value; }
        PlayerSlots ILoginHost.LoginSlots { get => loginSlots; set => loginSlots = value; }
        RitualTracker ILoginHost.Ritual => ritual;
        double ILoginHost.RitualT { get => ritualT; set => ritualT = value; }
        double ILoginHost.LeaderT { get => leaderT; set => leaderT = value; }
        bool ILoginHost.RitualFinished { get => ritualFinished; set => ritualFinished = value; }
        bool ILoginHost.RitualFrozen { get => ritualFrozen; set => ritualFrozen = value; }
        DateTime ILoginHost.RitualLastTickUtc { get => ritualLastTickUtc; set => ritualLastTickUtc = value; }
        ProfileMatch ILoginHost.RitualMatch { get => ritualMatch; set => ritualMatch = value; }
        BodyMeasures? ILoginHost.RitualMeasures { get => ritualMeasures; set => ritualMeasures = value; }
        bool ILoginHost.RitualDemo => ritualDemo;
        bool ILoginHost.RitualDemoStand => ritualDemoStand;
        string? ILoginHost.RemeasureProfileId { get => Profiles.remeasureProfileId; set => Profiles.remeasureProfileId = value; }
        double ILoginHost.FloorYm => sceneFeature.FloorYm;
        double ILoginHost.RitualFacingRad { get => ritualFacingRad; set => ritualFacingRad = value; }
        DanceLab.Core.Scene.Vec3? ILoginHost.RitualRootPos { get => ritualRootPos; set => ritualRootPos = value; }
        RitualTracker[] ILoginHost.DuoRitual => duoRitual;
        RitualState[] ILoginHost.DuoRitualState => duoRitualState;
        ProfileMatch[] ILoginHost.DuoRitualMatch => duoRitualMatch;
        bool[] ILoginHost.DuoRitualFinished => duoRitualFinished;
        UserProfile?[] ILoginHost.DuoSlotProfiles => duoSlotProfiles;
        bool[] ILoginHost.DuoSoloAsked => Profiles.duoSoloAsked;
        int? ILoginHost.DuoSlotChoosing { get => duoSlotChoosing; set => duoSlotChoosing = value; }
        int? ILoginHost.DuoSlotCreating { get => duoSlotCreating; set => duoSlotCreating = value; }
        bool ILoginHost.DuoConfirmDeclined { get => duoConfirmDeclined; set => duoConfirmDeclined = value; }
        bool ILoginHost.DuoLoginDemo => duoLoginDemo;
        int? ILoginHost.DuoDemoRightBodyId { get => duoDemoRightBodyId; set => duoDemoRightBodyId = value; }
        Action<string>? ILoginHost.SaySink => saySink;
        int ILoginHost.LoginDemoPeople => LoginDemoPeople;
        System.Windows.Controls.DockPanel ILoginHost.PlayRoot => hudShell.PlayRoot;
        RitualLeader ILoginHost.RitualLeader => ritualLeader;
        int ILoginHost.DuoDemoLeftId => DuoDemoLeftId;
        int ILoginHost.DuoDemoRightId => DuoDemoRightId;
        ProfileMatch ILoginHost.DemoDuoMatch(int side) => DemoDuoMatch(side);
        void ILoginHost.EnterDuo() => EnterDuo();
        string ILoginHost.DuoHeaderText() => DuoHeaderText();
        void ILoginHost.FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => FillDemoPlayer(index, side, profile);
        void ILoginHost.ApplyKnownBuilds() => ApplyKnownBuilds();
        int? ILoginHost.PlayerId => playerPicker.PlayerId;

        // --- Пересылки (шаблон выноса, пункт 5): методы зовутся из других областей окна и из проверок ---
        internal void ShowPreGame(bool on) => login.ShowPreGame(on); // internal: Regression/UiStartGateRegression.cs, Regression/DuoPlayStartRegression, (T111f8sr)
        internal void ApplyStage() => login.ApplyStage(); // internal: InputWindowHost (T111f8in4)
        internal void ShowLogin() => login.ShowLogin(); // internal: Regression/PreGameLoginRegression (К16-d)
        private void ResetDuoLogin() => login.ResetDuoLogin();
        internal void UpdateRitual() => login.UpdateRitual(); // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        private bool DuoLoginEngaged() => login.DuoLoginEngaged();
        internal void UpdateLoginMode(double dt) => login.UpdateLoginMode(dt); // internal: StartupDuoShots (T111f8st2)
        internal void SwitchLoginMode(bool toDuo) => login.SwitchLoginMode(toDuo); // internal: Regression/DuoLoginConfirmRegression (T111f8sr)

        // --- Возврат в начало (T131b2, specs/player/trial-scene-players.md, «Возврат в начало») ---

        /// <summary>Возврат в начало по программе (S131, T131b2): выбранный игрок пропал, а в центре
        /// дольше NewcomerSec стоит человек, не совпадающий по меркам ни с одним игроком, — пришедшего
        /// игра возвращает в начало: экран входа, режим и профили, ритуал «три счёта». Шедшую попытку
        /// (stage == Stage.Play) сбрасывает «К трекам» (BackToLibrary: тело — RecordCardFeature,
        /// пересылка — MainWindow.Card.cs), поведение «К трекам» не меняется. Текущего профиля больше
        /// нет (список остаётся: пришедший выберет существующий или создаст новый), ApplyProfiles
        /// снимает калибровку тела и заново задаёт сложения — их станет ноль (правило входа); ShowLogin
        /// показывает экран входа и сбрасывает ритуал и места входа. Строк таблицы в начало нет
        /// (facts-t131b, раздел D) — переход пишет координатор программной записью NoteProgram;
        /// окончание «окно осталось» в строке не появляется: окно само показывает экран входа.</summary>
        private void ReturnToStart(string reason)
        {
            var from = ReadFlowState(); // «откуда» — линза состояния окна, снимается до любых сбросов
            if (stage == Stage.Play)
            {
                journal?.Reason("возврат в начало: " + reason); // причина смены ступени и экрана (T110ad2)
                BackToLibrary(); // сброс попытки тем же кодом, что «К трекам» (S66, S140): экран Menu
            }

            journal?.Reason("возврат в начало: " + reason); // причина смены экрана на вход (T110ad2)
            profiles = new ProfileStoreState(profiles.Profiles, null); // текущего нет, список остаётся
            ApplyProfiles(openLibrary: false); // калибровка тела снята, сложения пикеру — ноль
            ShowLogin(); // экран входа: ритуал «три счёта», места входа — с чистого листа (S58)
            coordinator.NoteProgram(from, ReadFlowState(), reason);
        }
    }
}
