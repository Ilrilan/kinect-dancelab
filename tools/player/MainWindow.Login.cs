// MainWindow.Login.cs — ступени входа: pregame, логин, режимы входа.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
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
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.Player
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
        RitualState ILoginHost.LastRitualState { get => ritualState.LastRitualState; set => ritualState.LastRitualState = value; }
        Options ILoginHost.Opts => opts;
        PlayerSession? ILoginHost.Session => session;
        UiMode ILoginHost.UiMode => settingsState.UiMode;
        ProfileStoreState ILoginHost.Profiles { get => profiles; set => profiles = value; }
        CanonicalTrack? ILoginHost.Track => track;
        bool ILoginHost.Duo { get => duo; set => duo = value; }
        int ILoginHost.PlayersCount { get => playersCount; set => playersCount = value; }
        PlayerSlots ILoginHost.LoginSlots { get => windowLoginState.LoginSlots; set => windowLoginState.LoginSlots = value; }
        RitualTracker ILoginHost.Ritual => ritualState.Ritual;
        double ILoginHost.RitualT { get => ritualState.RitualT; set => ritualState.RitualT = value; }
        double ILoginHost.LeaderT { get => ritualState.LeaderT; set => ritualState.LeaderT = value; }
        bool ILoginHost.RitualFinished { get => ritualState.RitualFinished; set => ritualState.RitualFinished = value; }
        bool ILoginHost.RitualFrozen { get => ritualFrozen; set => ritualFrozen = value; }
        DateTime ILoginHost.RitualLastTickUtc { get => ritualState.RitualLastTickUtc; set => ritualState.RitualLastTickUtc = value; }
        ProfileMatch ILoginHost.RitualMatch { get => ritualState.RitualMatch; set => ritualState.RitualMatch = value; }
        BodyMeasures? ILoginHost.RitualMeasures { get => ritualState.RitualMeasures; set => ritualState.RitualMeasures = value; }
        bool ILoginHost.RitualDemo => ritualState.RitualDemo;
        bool ILoginHost.RitualDemoStand => ritualState.RitualDemoStand;
        string? ILoginHost.RemeasureProfileId { get => Profiles.remeasureProfileId; set => Profiles.remeasureProfileId = value; }
        double ILoginHost.FloorYm => sceneFeature.FloorYm;
        double ILoginHost.RitualFacingRad { get => ritualState.RitualFacingRad; set => ritualState.RitualFacingRad = value; }
        DanceLab.Core.Scene.Vec3? ILoginHost.RitualRootPos { get => ritualState.RitualRootPos; set => ritualState.RitualRootPos = value; }
        RitualTracker[] ILoginHost.DuoRitual => windowLoginState.DuoRitual;
        RitualState[] ILoginHost.DuoRitualState => windowLoginState.DuoRitualState;
        ProfileMatch[] ILoginHost.DuoRitualMatch => windowLoginState.DuoRitualMatch;
        bool[] ILoginHost.DuoRitualFinished => windowLoginState.DuoRitualFinished;
        UserProfile?[] ILoginHost.DuoSlotProfiles => duoSlotProfiles;
        bool[] ILoginHost.DuoSoloAsked => Profiles.duoSoloAsked;
        int? ILoginHost.DuoSlotChoosing { get => duoSlotChoosing; set => duoSlotChoosing = value; }
        int? ILoginHost.DuoSlotCreating { get => duoSlotCreating; set => duoSlotCreating = value; }
        bool ILoginHost.DuoConfirmDeclined { get => windowLoginState.DuoConfirmDeclined; set => windowLoginState.DuoConfirmDeclined = value; }
        bool ILoginHost.DuoLoginDemo => duoLoginDemo;
        int? ILoginHost.DuoDemoRightBodyId { get => windowLoginState.DuoDemoRightBodyId; set => windowLoginState.DuoDemoRightBodyId = value; }
        Action<string>? ILoginHost.SaySink => windowLoginState.SaySink;
        int ILoginHost.LoginDemoPeople => windowLoginState.LoginDemoPeople;
        System.Windows.Controls.DockPanel ILoginHost.PlayRoot => hudShell.PlayRoot;
        RitualLeader ILoginHost.RitualLeader => ritualState.RitualLeader;
        int ILoginHost.DuoDemoLeftId => WindowLoginState.DuoDemoLeftId;
        int ILoginHost.DuoDemoRightId => WindowLoginState.DuoDemoRightId;
        ProfileMatch ILoginHost.DemoDuoMatch(int side) => DemoDuoMatch(side);
        void ILoginHost.EnterDuo() => EnterDuo();
        string ILoginHost.DuoHeaderText() => DuoHeaderText();
        void ILoginHost.FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => FillDemoPlayer(index, side, profile);
        void ILoginHost.ApplyKnownBuilds() => ApplyKnownBuilds();
        int? ILoginHost.PlayerId => playerPicker.PlayerId;

        // --- Пересылки (шаблон выноса, пункт 5): методы зовутся из других областей окна и из проверок ---
        internal void ShowPreGame(bool on) // internal: Regression/UiStartGateRegression.cs, Regression/DuoPlayStartRegression, (T111f8sr)
        {
            login.ShowPreGame(on);
            coordinator.WindowMoved(); // смена ступени вне действия строки пишется строкой перехода (T111f6b)
        }
        internal void ApplyStage() => login.ApplyStage(); // internal: InputWindowHost (T111f8in4)
        internal void ShowLogin() => login.ShowLogin(); // internal: Regression/PreGameLoginRegression (К16-d)
        private void ResetDuoLogin() => login.ResetDuoLogin();
        internal void UpdateRitual() => login.UpdateRitual(); // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        private bool DuoLoginEngaged() => login.DuoLoginEngaged();
        internal void UpdateLoginMode(double dt) => login.UpdateLoginMode(dt); // internal: StartupDuoShots (T111f8st2)
        internal void SwitchLoginMode(bool toDuo) => login.SwitchLoginMode(toDuo); // internal: Regression/DuoLoginConfirmRegression (T111f8sr)

        // --- Возврат в начало по программе (S131, T131b2): тело — в части фичи входа LoginReturn
        // (T111f6b); пересылка нужна, пока метод зовёт наблюдатель новичка (MainWindow.Capture.cs) ---

        private LoginReturn? _loginReturn;

        private void ReturnToStart(string reason) => (_loginReturn ??= new LoginReturn(
                this, journal, () => Profiles, BackToLibrary, () => login.ShowLogin(), coordinator)).ReturnToStart(reason);
    }
}
