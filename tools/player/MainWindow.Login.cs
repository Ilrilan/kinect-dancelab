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

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ILoginHost
    {

        // --- Фича входа (шаблон выноса, T111f5b, пункт 4): ленивое создание, конструктор окна не правится.
        // Чужие фичи — узкие поверхности (правило 9, T111f5b3): профили — лениво через Func,
        // фичи профилей и входа зовут друг друга в ответ. ---
        private LoginFeature? _login;
        private LoginFeature login => _login ??= new LoginFeature(this, preGame, journal, () => Profiles, sceneCheckFeature, preGameFlow, Clock); // раковина событий передана фиче (T111f4), часы окна (T112s-a9)

        // --- ILoginHost и пять поверхностей входа: явная реализация окна (шаблон выноса,
        // пункт 3; T112a5-c, T112a5-c3). Тело члена одно, несёт его носитель: поверхность,
        // объявившая член и пишущая его; остальные поверхности, объявившие тот же член,
        // переходят к носителю приведением. ILoginHost повторно объявляет пять членов
        // (Session, RitualFinished и RitualMeasures объявлены в нескольких поверхностях,
        // RemeasureProfileId нужен с сеттером; Profiles только на чтение — записи идут
        // операциями владельца, T112s-c5); Duo, PlayersCount и DuoDemoLeftId
        // сняты с повтора, их несёт узкая поверхность. ---
        Options ILoginHost.Opts => opts;
        PlayerSession? ILoginHost.Session => session;
        CanonicalTrack? ILoginHost.Track => track;
        ProfileStoreState ILoginHost.Profiles => profiles; // только чтение: записи — операции владельца (T112s-c5)
        bool ILoginHost.RitualFinished { get => ritualState.RitualFinished; set => ritualState.RitualFinished = value; }
        BodyMeasures? ILoginHost.RitualMeasures { get => ritualState.RitualMeasures; set => ritualState.RitualMeasures = value; }
        string? ILoginHost.RemeasureProfileId { get => Profiles.remeasureProfileId; set => Profiles.remeasureProfileId = value; }
        int? ILoginHost.DuoDemoRightBodyId { get => windowLoginState.DuoDemoRightBodyId; set => windowLoginState.DuoDemoRightBodyId = value; }
        string ILoginHost.DuoHeaderText() => DuoHeaderText();
        void ILoginHost.FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => FillDemoPlayer(index, side, profile);
        Stage ILoginReturnHost.Stage => ((ILoginEntryStepHost)this).Stage;
        PlayerSession? ILoginSoloStepHost.Session => ((ILoginHost)this).Session;
        ProfileStoreState ILoginSoloStepHost.Profiles => ((ILoginHost)this).Profiles;
        RitualTracker ILoginSoloStepHost.Ritual => ritualState.Ritual;
        RitualState ILoginSoloStepHost.LastRitualState { get => ritualState.LastRitualState; set => ritualState.LastRitualState = value; }
        double ILoginSoloStepHost.RitualT { get => ritualState.RitualT; set => ritualState.RitualT = value; }
        double ILoginSoloStepHost.LeaderT { get => ritualState.LeaderT; set => ritualState.LeaderT = value; }
        bool ILoginSoloStepHost.RitualFinished { get => ((ILoginHost)this).RitualFinished; set => ((ILoginHost)this).RitualFinished = value; }
        ProfileMatch ILoginSoloStepHost.RitualMatch { get => ritualState.RitualMatch; set => ritualState.RitualMatch = value; }
        BodyMeasures? ILoginSoloStepHost.RitualMeasures { get => ((ILoginHost)this).RitualMeasures; set => ((ILoginHost)this).RitualMeasures = value; }
        bool ILoginSoloStepHost.RitualDemo => ritualState.RitualDemo;
        bool ILoginSoloStepHost.RitualDemoStand => ritualState.RitualDemoStand;
        string? ILoginSoloStepHost.RemeasureProfileId => ((ILoginHost)this).RemeasureProfileId;
        double ILoginSoloStepHost.FloorYm => sceneFeature.FloorYm;
        double ILoginSoloStepHost.RitualFacingRad { get => ritualState.RitualFacingRad; set => ritualState.RitualFacingRad = value; }
        DanceLab.Core.Scene.Vec3? ILoginSoloStepHost.RitualRootPos { get => ritualState.RitualRootPos; set => ritualState.RitualRootPos = value; }
        Action<string>? ILoginSoloStepHost.SaySink => windowLoginState.SaySink;
        int ILoginSoloStepHost.LoginDemoPeople => windowLoginState.LoginDemoPeople;
        RitualLeader ILoginSoloStepHost.RitualLeader => ritualState.RitualLeader;
        int? ILoginSoloStepHost.PlayerId => playerPicker.PlayerId;
        bool ILoginDuoAnswersHost.Duo { get => duo; set => duo = value; }
        int ILoginDuoAnswersHost.PlayersCount { get => playersCount; set => playersCount = value; }
        string? ILoginDuoAnswersHost.RemeasureProfileId { get => ((ILoginHost)this).RemeasureProfileId; set => ((ILoginHost)this).RemeasureProfileId = value; }
        ProfileMatch[] ILoginDuoAnswersHost.DuoRitualMatch => windowLoginState.DuoRitualMatch;
        UserProfile?[] ILoginDuoAnswersHost.DuoSlotProfiles => duoSlotProfiles;
        bool[] ILoginDuoAnswersHost.DuoSoloAsked => Profiles.duoSoloAsked;
        bool[] ILoginDuoAnswersHost.DuoRitualFinished => windowLoginState.DuoRitualFinished;
        int? ILoginDuoAnswersHost.DuoSlotChoosing { get => duoSlotChoosing; set => duoSlotChoosing = value; }
        int? ILoginDuoAnswersHost.DuoSlotCreating { get => duoSlotCreating; set => duoSlotCreating = value; }
        Stage ILoginEntryStepHost.Stage { get => stage; set => stage = value; }
        PlayerSession? ILoginEntryStepHost.Session => ((ILoginHost)this).Session;
        UiMode ILoginEntryStepHost.UiMode => settingsState.UiMode;
        PlayerSlots ILoginEntryStepHost.LoginSlots { get => windowLoginState.LoginSlots; set => windowLoginState.LoginSlots = value; }
        RitualTracker ILoginEntryStepHost.Ritual => ((ILoginSoloStepHost)this).Ritual;
        RitualState ILoginEntryStepHost.LastRitualState { get => ((ILoginSoloStepHost)this).LastRitualState; set => ((ILoginSoloStepHost)this).LastRitualState = value; }
        double ILoginEntryStepHost.RitualT { get => ((ILoginSoloStepHost)this).RitualT; set => ((ILoginSoloStepHost)this).RitualT = value; }
        double ILoginEntryStepHost.LeaderT { get => ((ILoginSoloStepHost)this).LeaderT; set => ((ILoginSoloStepHost)this).LeaderT = value; }
        bool ILoginEntryStepHost.RitualFinished { get => ((ILoginHost)this).RitualFinished; set => ((ILoginHost)this).RitualFinished = value; }
        bool ILoginEntryStepHost.RitualFrozen { get => ritualFrozen; set => ritualFrozen = value; }
        DateTime ILoginEntryStepHost.RitualLastTickUtc { get => ritualState.RitualLastTickUtc; set => ritualState.RitualLastTickUtc = value; }
        ProfileMatch ILoginEntryStepHost.RitualMatch { get => ((ILoginSoloStepHost)this).RitualMatch; set => ((ILoginSoloStepHost)this).RitualMatch = value; }
        BodyMeasures? ILoginEntryStepHost.RitualMeasures { get => ((ILoginHost)this).RitualMeasures; set => ((ILoginHost)this).RitualMeasures = value; }
        bool ILoginEntryStepHost.RitualDemo => ((ILoginSoloStepHost)this).RitualDemo;
        string? ILoginEntryStepHost.RemeasureProfileId => ((ILoginHost)this).RemeasureProfileId;
        RitualTracker[] ILoginEntryStepHost.DuoRitual => windowLoginState.DuoRitual;
        RitualState[] ILoginEntryStepHost.DuoRitualState => windowLoginState.DuoRitualState;
        ProfileMatch[] ILoginEntryStepHost.DuoRitualMatch => ((ILoginDuoAnswersHost)this).DuoRitualMatch;
        bool[] ILoginEntryStepHost.DuoRitualFinished => ((ILoginDuoAnswersHost)this).DuoRitualFinished;
        UserProfile?[] ILoginEntryStepHost.DuoSlotProfiles => ((ILoginDuoAnswersHost)this).DuoSlotProfiles;
        bool[] ILoginEntryStepHost.DuoSoloAsked => ((ILoginDuoAnswersHost)this).DuoSoloAsked;
        int? ILoginEntryStepHost.DuoSlotChoosing { get => ((ILoginDuoAnswersHost)this).DuoSlotChoosing; set => ((ILoginDuoAnswersHost)this).DuoSlotChoosing = value; }
        int? ILoginEntryStepHost.DuoSlotCreating { get => ((ILoginDuoAnswersHost)this).DuoSlotCreating; set => ((ILoginDuoAnswersHost)this).DuoSlotCreating = value; }
        bool ILoginEntryStepHost.DuoConfirmDeclined { get => windowLoginState.DuoConfirmDeclined; set => windowLoginState.DuoConfirmDeclined = value; }
        bool ILoginEntryStepHost.DuoLoginDemo => duoLoginDemo;
        int ILoginEntryStepHost.LoginDemoPeople => ((ILoginSoloStepHost)this).LoginDemoPeople;
        void ILoginEntryStepHost.ShowGameRoot(bool on) => hudShell.PlayRoot.Visibility = on ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed; // корень игры у окна (T112s-c8)
        RitualLeader ILoginEntryStepHost.RitualLeader => ((ILoginSoloStepHost)this).RitualLeader;
        void ILoginEntryStepHost.ApplyKnownBuilds() => ApplyKnownBuilds();
        PlayerSession? ILoginDuoStepHost.Session => ((ILoginHost)this).Session;
        ProfileStoreState ILoginDuoStepHost.Profiles => ((ILoginHost)this).Profiles;
        PlayerSlots ILoginDuoStepHost.LoginSlots => ((ILoginEntryStepHost)this).LoginSlots;
        double ILoginDuoStepHost.RitualT { get => ((ILoginSoloStepHost)this).RitualT; set => ((ILoginSoloStepHost)this).RitualT = value; }
        double ILoginDuoStepHost.LeaderT { get => ((ILoginSoloStepHost)this).LeaderT; set => ((ILoginSoloStepHost)this).LeaderT = value; }
        bool ILoginDuoStepHost.RitualDemo => ((ILoginSoloStepHost)this).RitualDemo;
        bool ILoginDuoStepHost.RitualDemoStand => ((ILoginSoloStepHost)this).RitualDemoStand;
        double ILoginDuoStepHost.FloorYm => ((ILoginSoloStepHost)this).FloorYm;
        RitualTracker[] ILoginDuoStepHost.DuoRitual => ((ILoginEntryStepHost)this).DuoRitual;
        RitualState[] ILoginDuoStepHost.DuoRitualState => ((ILoginEntryStepHost)this).DuoRitualState;
        ProfileMatch[] ILoginDuoStepHost.DuoRitualMatch => ((ILoginDuoAnswersHost)this).DuoRitualMatch;
        bool[] ILoginDuoStepHost.DuoRitualFinished => ((ILoginDuoAnswersHost)this).DuoRitualFinished;
        UserProfile?[] ILoginDuoStepHost.DuoSlotProfiles => ((ILoginDuoAnswersHost)this).DuoSlotProfiles;
        bool[] ILoginDuoStepHost.DuoSoloAsked => ((ILoginDuoAnswersHost)this).DuoSoloAsked;
        Action<string>? ILoginDuoStepHost.SaySink => ((ILoginSoloStepHost)this).SaySink;
        RitualLeader ILoginDuoStepHost.RitualLeader => ((ILoginSoloStepHost)this).RitualLeader;
        int ILoginDuoStepHost.DuoDemoLeftId => WindowLoginState.DuoDemoLeftId;
        int ILoginDuoStepHost.DuoDemoRightId => WindowLoginState.DuoDemoRightId;
        ProfileMatch ILoginDuoStepHost.DemoDuoMatch(int side) => DemoDuoMatch(side);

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

        // --- Возврат в начало по программе (S131, T131b2): координатор держит слой потока
        // (LoginReturnStep, T112s-c9), тело — часть фичи входа LoginReturn (T111f6b); пересылка
        // нужна, пока метод зовёт наблюдатель новичка (MainWindow.Capture.cs) ---

        private LoginReturn? _loginReturn;
        private LoginReturnStep? _loginReturnStep;

        private void ReturnToStart(string reason)
        {
            _loginReturn ??= new LoginReturn(this, journal, () => Profiles, BackToLibrary, () => login.ShowLogin());
            (_loginReturnStep ??= new LoginReturnStep(coordinator, _loginReturn)).ReturnToStart(reason);
        }
    }
}
