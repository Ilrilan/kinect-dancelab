// LoginFeature.cs — фича входа: ритуал, места, вход вдвоём (specs/player/architecture.md,
// раздел «Фичи», шаблон выноса, T111f5b). Методы и поля области перенесены из
// MainWindow.Login.cs / MainWindow.Ritual.cs / MainWindow.Duo.cs слово в слово; окно и вид
// общаются с фичей через ILoginHost и ILoginView. Поведение игры не меняется. Счёт
// «три счёта» — тип Login/LoginRitual с правилом ядра LoginRitualRule, вход вдвоём —
// типы Login/DuoLogin и Login/DuoLoginText (T111f8k); фича — обвязка показа, журнала
// и действий окна.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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

namespace DanceLab.Player
{

    /// <summary>Фича входа (T111f5b): состояние и методы области «вход» — ритуал, места,
    /// вход вдвоём; демо-вход. Показ — через ILoginView, общее состояние окна — через
    /// ILoginHost, чужие фичи — через узкие поверхности из конструктора: ISceneCheckActions
    /// и ленивая IProfilesActions — окно передаёт Func, потому что фича профилей зовёт вход
    /// в ответ (правило 9, T111f5b3).</summary>
    internal sealed class LoginFeature : ILoginActions, ILoginRitualCount, IDuoAnswersActions
    {
        private readonly ILoginHost host;
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут вход в ответ (T111f5b3)
        private readonly ISceneCheckActions sceneCheck; // открытие проверки и калибровка — владелец SceneCheckFeature
        private readonly IPreGameFlow flow; // раковина событий до игры: исходы счёта подают события (T111f4)

        /// <summary>Фича профилей: resolving в момент вызова, не в конструкторе (T111f5b3).</summary>
        private IProfilesActions Profiles => profilesFactory();

        /// <summary>Меры входа вдвоём: их читают оставшиеся в окне методы входа (EnterDuo, EnterSolo).</summary>
        internal BodyMeasures?[] DuoRitualMeasures => duoLogin.DuoRitualMeasures;
        private readonly ILoginView preGame;
        private readonly SessionJournal? journal;

        // --- Состояние области (перенесено из MainWindow.cs, слово в слово) ---
        private LoginRitual ritualCount = new LoginRitual(); // счёт «три счёта» (T111f8k); запись шагу счёта — через ILoginRitualCount (T111f8lf1)
        private readonly DuoLogin duoLogin = new DuoLogin(); // вход вдвоём: места, счёт, ответы мест (T111f8k)
        private readonly LoginSoloStep solo; // шаг счёта соло: тик и исходы события LoginOutcome (T111f8lf1)
        private readonly LoginDuoStep duoStep; // шаг счёта и панель вдвоём: тик и пересчёт панели (T111f8lf2)
        private readonly LoginDuoAnswers answers; // ответы мест и вход сторон: тела в типе LoginDuoAnswers (T111f8lf3)
        private readonly LoginEntryStep entry; // вход, смена режима и тик входа: тела в типе LoginEntryStep (T111f8lf4)

        /// <summary>Часы фичи входа (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        public LoginFeature(ILoginHost host, ILoginView preGame, SessionJournal? journal,
            Func<IProfilesActions> profiles, ISceneCheckActions sceneCheck, IPreGameFlow flow, IClock? clock = null)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.profilesFactory = profiles;
            this.sceneCheck = sceneCheck;
            this.flow = flow;
            solo = new LoginSoloStep(host, preGame, flow, journal, sceneCheck, this); // фича сама — ILoginRitualCount (T111f8lf1)
            duoStep = new LoginDuoStep(host, preGame, flow, journal, duoLogin); // счёт мест — общее данное фичи (T111f8lf2)
            answers = new LoginDuoAnswers(host, preGame, flow, journal, duoLogin, this); // ответы мест зовут фичу через явную поверхность (T111f8lf3)
            entry = new LoginEntryStep(host, preGame, journal, ritualCount, duoLogin, solo, duoStep, answers); // вход, режим и тик — тела в LoginEntryStep (T111f8lf4)
            entry.Clock = Clock = clock ?? SystemClock.Instance; // часы окна у самой фичи и шага входа (T112s-a9)
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void ILoginActions.UpdateDuoLoginPanel() => UpdateDuoLoginPanel();

        BodyMeasures? ILoginActions.LoginMeasures() => LoginMeasures();

        double ILoginActions.ProfileLegM() => ProfileLegM();

        void ILoginActions.ShowPreGame(bool on) => ShowPreGame(on);

        // --- Поверхность для ответов мест: явная реализация IDuoAnswersActions (T111f8lf3);
        // методы остаются у фичи или ведут к соседям и окну-фичам. ---
        void IDuoAnswersActions.UpdateDuoLoginPanel() => UpdateDuoLoginPanel();

        void IDuoAnswersActions.ResetDuoLogin() => ResetDuoLogin();

        void IDuoAnswersActions.EnterAs(UserProfile profile, BodyMeasures? measures) => EnterAs(profile, measures);

        void IDuoAnswersActions.ShowPreGame(bool on) => ShowPreGame(on);

        void IDuoAnswersActions.SwitchLoginMode(bool toDuo) => SwitchLoginMode(toDuo);

        void IDuoAnswersActions.OpenProfiles() => OpenProfiles();

        // --- Счётчик ритуала для шага счёта соло: явная реализация поверхности (T111f8lf1) ---
        LoginRitual ILoginRitualCount.RitualCount { get => ritualCount; set => ritualCount = value; }

        // --- Общее состояние окна: читается и пишется через ILoginHost (шаблон выноса, пункт 3) ---
        private PlayerSession? session => host.Session;
        private Options opts => host.Opts;
        private ProfileStoreState profiles => host.Profiles; // только чтение: записи — операции владельца профилей (T112s-c5)
        private CanonicalTrack? track => host.Track;
        private bool duo { get => host.Duo; set => host.Duo = value; }
        private int playersCount { get => host.PlayersCount; set => host.PlayersCount = value; }
        private bool ritualFinished { get => host.RitualFinished; set => host.RitualFinished = value; }
        private BodyMeasures? ritualMeasures { get => host.RitualMeasures; set => host.RitualMeasures = value; }
        private string? remeasureProfileId { get => host.RemeasureProfileId; set => host.RemeasureProfileId = value; }
        private int? duoDemoRightBodyId { get => host.DuoDemoRightBodyId; set => host.DuoDemoRightBodyId = value; }
        private int DuoDemoLeftId => host.DuoDemoLeftId;

        // --- Члены окна, оставшиеся в окне: доступны через ILoginHost ---
        private string DuoHeaderText() => host.DuoHeaderText();
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) => host.FillDemoPlayer(index, side, profile);
        private void OpenProfiles() => Profiles.OpenProfiles();
        private void ApplyProfiles(bool openLibrary) => Profiles.ApplyProfiles(openLibrary);
        private void OpenSceneCheckAfterLogin() => sceneCheck.OpenSceneCheckAfterLogin();

        // --- Вход, смена режима и тик входа: тела — в типе LoginEntryStep (T111f8lf4); здесь
        // переходники с прежними именами, сигнатурами и доступностью; их зовут окно, узел потока
        // входа, регрессии, тесты и явные реализации поверхностей фичи. ---

        /// <summary>Ступень окна (specs/player/pre-game.md, S69, T68) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void ShowPreGame(bool on) => entry.ShowPreGame(on);

        /// <summary>Видимость ступеней по полю stage (specs/player/pre-game.md, S66, T70) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void ApplyStage() => entry.ApplyStage();

        /// <summary>Экран входа (S58, S59): ритуал начинается заново — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void ShowLogin() => entry.ShowLogin();

        /// <summary>Сброс входа вдвоём (duel, раздел 4, T107c) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void ResetDuoLogin() => entry.ResetDuoLogin();

        /// <summary>Тик ритуала: шаг по реальному времени, только на экране входа в игре — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void UpdateRitual() => entry.UpdateRitual();

        /// <summary>Вход вдвоём активен (duel, раздел 4, T107c, T107c2) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal bool DuoLoginEngaged() => entry.DuoLoginEngaged();

        /// <summary>Смена режима входа по числу людей (duel, раздел 4, T107c2) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void UpdateLoginMode(double dt) => entry.UpdateLoginMode(dt);

        /// <summary>Число людей на входе ведёт вопрос и «Войти вдвоём» (duel, T110z1) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void ApplyLoginPeople(int people) => entry.ApplyLoginPeople(people);

        /// <summary>Смена режима входа (duel, раздел 4, T107c2) — тело в LoginEntryStep (T111f8lf4).</summary>
        internal void SwitchLoginMode(bool toDuo) => entry.SwitchLoginMode(toDuo);

        // --- Счёт соло: тик и исходы события LoginOutcome — в типе LoginSoloStep (T111f8lf1);
        // здесь переходники с прежними именами, сигнатурами и доступностью; вход и перезапись
        // (EnterAs, FinishRemeasure) шаг зовёт через параметры-делегаты. ---

        /// <summary>Один шаг ритуала: человек из сенсора (или демо), отслеживатель, часы руководителя, узнавание,
        /// сцена и блок состояния (S58-S63) — тик ведёт LoginSoloStep (T111f8lf1).</summary>
        internal void StepRitual(double dt) => solo.StepRitual(dt);

        /// <summary>Действие Login.RitualRestart строки события LoginOutcome — исход ведёт LoginSoloStep (T111f8lf1).</summary>
        internal void RitualRestart() => solo.RitualRestart();

        /// <summary>Действие Login.RitualResult строки события LoginOutcome — исход ведёт LoginSoloStep (T111f8lf1).</summary>
        internal void RitualResult() => solo.RitualResult();

        /// <summary>Действие Login.Enter строки события LoginOutcome — данные у LoginSoloStep,
        /// вход (EnterAs) ведёт фича (T111f8lf1).</summary>
        internal void RitualEnter() => solo.RitualEnter(EnterAs);

        /// <summary>Действие Login.RemeasureDone строки события LoginOutcome — калибровка у LoginSoloStep,
        /// перезапись мерок (FinishRemeasure) ведёт фича (T111f8lf1).</summary>
        internal void RitualRemeasured() => solo.RitualRemeasured(FinishRemeasure);

        /// <summary>Совпадение профиля после счёта — считает LoginSoloStep (T111f8lf1).</summary>
        internal string MatchKind() => solo.MatchKind();

        /// <summary>Вычисление совпадения профиля после счёта — переходник (T111f8lf1): вид
        /// (PreGameChrome.Login.cs) и тесты зовут фичу, считает LoginSoloStep.</summary>
        internal static (bool Final, bool Known, bool Suggest) LoginMatch(RitualState state, ProfileMatch match, bool remeasureMode) => LoginSoloStep.LoginMatch(state, match, remeasureMode);

        /// <summary>
        /// Один шаг входа вдвоём (specs/player/duel.md, раздел 4, T107c): тела кадра собирает
        /// DuoLoginText.CollectBodySpots, счёт мест ведёт DuoLogin; показ и записи в состояние
        /// окна ведёт LoginDuoStep (T111f8lf2), ответы мест (ApplyDuoAnswer) фича передаёт параметром.
        /// </summary>
        internal void StepRitualDuo(double dt) => duoStep.StepRitualDuo(dt, ApplyDuoAnswer);

        /// <summary>Блок состояния входа вдвоём (duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, кнопки мест по результату счёта и «Играть вдвоём» — пересчёт ведёт
        /// LoginDuoStep (T111f8lf2).</summary>
        internal void UpdateDuoLoginPanel() => duoStep.UpdateDuoLoginPanel();

        // --- Ответы мест и вход сторон: тела — в типе LoginDuoAnswers (T111f8lf3); здесь
        // переходники с прежними именами, сигнатурами и доступностью; зовущие — LoginDuoStep,
        // узел потока входа (MainWindow.Flow.Login.cs), MainWindow.Duo.cs, MainWindow.Input.cs,
        // регрессии и тесты. ---

        /// <summary>Ответ «да»/«нет» места входа вдвоём или без места — голос (T110aa, S18-S23):
        /// решение принимает DuoLogin (DuoLoginAnswers.Decide), исход исполняет строка таблицы:
        /// команда Press с источником Program на цель кнопки места — ведёт LoginDuoAnswers
        /// (T111f8lf3).</summary>
        internal void ApplyDuoAnswer(int? place, bool yes) => answers.ApplyDuoAnswer(place, yes);

        /// <summary>Действие Duo.AskSolo строки Press Duo.AskSolo:&lt;место&gt; (T111f4, вход
        /// вдвоём) — ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void AskSolo(PlayerSide side) => answers.AskSolo(side);

        /// <summary>Действие Login.DuoLost строки события LoginOutcome с условием
        /// RitualBodiesLost (T111f4, вход вдвоём) — ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void DuoLost() => answers.DuoLost();

        /// <summary>Условия DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen и DuoSoloSceneCheckWanted строки Press Duo.Solo:&lt;место&gt; (T111f4, вход
        /// вдвоём, поправка 25.12.2026 11:20): за местом закреплён профиль — читает LoginDuoAnswers (T111f8lf3).</summary>
        internal bool DuoSlotProfilePinned(PlayerSide side) => answers.DuoSlotProfilePinned(side);

        /// <summary>Один тик смотрителя головы места (T110aa): сработавший кивок — «да» места,
        /// покачивание — «нет» — ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void StepDuoHead(int side, double dtSec, ReconstructedPose? pose) => answers.StepDuoHead(side, dtSec, pose);

        /// <summary>Тела кадра для мест и попытки: зовут окно и попытка (MainWindow.Duo.cs,
        /// AttemptBodySpots); вычисление — DuoLoginText (T111f8k).</summary>
        internal static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId)
        {
            return DuoLoginText.CollectBodySpots(frame, trackerId);
        }

        /// <summary>«Войти одному» под именем места (duel, раздел 4, T107c, T107c2): вход
        /// одного — ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void EnterSolo(PlayerSide side) => answers.EnterSolo(side);

        /// <summary>«Это я» под строкой места (duel, раздел 4, T107c2) —
        /// ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void AcceptDuoSlot(PlayerSide side) => answers.AcceptDuoSlot(side);

        /// <summary>«Выбрать профиль» под строкой места (duel, раздел 4, T107c2) —
        /// ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void OpenDuoSlotProfiles(PlayerSide side) => answers.OpenDuoSlotProfiles(side);

        /// <summary>«Новый профиль» под строкой места (duel, раздел 4, T107c2) —
        /// ведёт LoginDuoAnswers (T111f8lf3).</summary>
        internal void OpenDuoSlotNewProfile(PlayerSide side) => answers.OpenDuoSlotNewProfile(side);

        /// <summary>Выбор числа игроков на карточке записи (duel, раздел 4, T107c): действует
        /// на запуск попытки — 2 попытка вдвоём (экран — T107d), 1 одиночная попытка, как сегодня.</summary>
        internal void SetPlayersCount(int count)
        {
            playersCount = count == 2 ? 2 : 1;
            preGame.SetPlayersSwitch(duo, playersCount);
        }

        /// <summary>Демонстрация вдвоём без сенсора (--players 2, duel, S12, T107c): duo
        /// включён, игроки — «Аня» (слева) и «Гость» (справа) из DemoProfiles, без входа.</summary>
        internal void StartDuoDemo()
        {
            duo = true;
            playersCount = 2;
            FillDemoPlayer(0, PlayerSide.Left, profiles.Profiles.FirstOrDefault(p => p.Name == DemoProfiles.DemoProfileName));
            FillDemoPlayer(1, PlayerSide.Right, profiles.Profiles.FirstOrDefault(p => p.Name == DemoProfiles.GuestProfileName));
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            preGame.Show(PreGameScreen.Menu); // демо вдвоём стартует в главном меню (S140)
        }

        /// <summary>Тела кадра для попытки (duel, раздел 4, T107d): сенсор — CollectBodySpots;
        /// без сенсора — демонстрационные тела: левое всегда (идентификатор DuoDemoLeftId, X минус
        /// 0,6 м, Z 2,5 м), правое (X плюс 0,6 м) — когда не убрано, с идентификатором
        /// duoDemoRightBodyId (S12, T107d; управляемость — T107f).</summary>
        internal List<BodySpot> AttemptBodySpots()
        {
            var s = session;
            var frame = s?.Latest;
            if (!opts.NoSensor && s != null && frame != null)
            {
                return DuoLoginText.CollectBodySpots(frame, s.TrackerId);
            }

            var spots = new List<BodySpot> { new BodySpot(DuoDemoLeftId, -0.6, 2.5) };
            if (duoDemoRightBodyId != null)
            {
                spots.Add(new BodySpot(duoDemoRightBodyId.Value, 0.6, 2.5));
            }

            return spots;
        }

        /// <summary>Управление правым демонстрационным телом (duel, S8/S12, T107f): null —
        /// тело убрано (место правого пустеет, подсказка «игрока не видно» через секунду), число —
        /// тело вернулось с этим идентификатором (прежним или новым). Для регрессии потери и
        /// состояния снимка game-duo-lost.</summary>
        internal void SetDuoDemoRightBody(int? bodyId)
        {
            duoDemoRightBodyId = bodyId;
        }

        /// <summary>Демо-хранилище для снимка record-duo (T107c): текущий — «Аня», левый игрок.</summary>
        internal static ProfileStoreState DuoDemoProfiles()
        {
            var demo = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            foreach (var p in demo.Profiles)
            {
                if (p.Name == DemoProfiles.DemoProfileName)
                {
                    return new ProfileStoreState(demo.Profiles, p.Id);
                }
            }

            return demo;
        }

        /// <summary>Вход выполнен (S60, S61): мерки дописываются версией, профиль становится текущим, библиотека открывается.</summary>
        internal void EnterAs(UserProfile profile, BodyMeasures? measures)
        {
            var updated = profile.WithLastUsed(Clock.UtcNow);
            if (measures is { IsValid: true })
            {
                updated = updated.WithVersion(measures);
            }

            Profiles.ReplaceProfile(updated); // запись хранилища — владелец профилей (T112s-c5)
            Profiles.SetCurrent(updated.Id);
            remeasureProfileId = null;
            ApplyProfiles(openLibrary: true);
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены после входа (S114, T109s)
        }

        /// <summary>Перезапись мерок профиля (S67): версия дописывается, возврат на экран профиля.</summary>
        private void FinishRemeasure()
        {
            var id = remeasureProfileId;
            var measures = ritualMeasures;
            remeasureProfileId = null;
            if (id != null && measures is { IsValid: true })
            {
                var stale = profiles.Profiles.FirstOrDefault(p => p.Id == id);
                if (stale != null)
                {
                    Profiles.ReplaceProfile(stale.WithVersion(measures)); // запись хранилища — владелец профилей (T112s-c5)
                }

                ApplyProfiles(openLibrary: false);
            }

            preGame.Show(PreGameScreen.Profile);
        }

        /// <summary>Длина ноги до собственной калибровки (S61): из текущего профиля, иначе из эталона.</summary>
        internal double ProfileLegM()
        {
            var reference = profiles.Current?.Reference;
            return reference is { IsValid: true } && reference.LegM > 0 ? reference.LegM : track!.LegLengthM;
        }

        /// <summary>Мерки входа для профиля, созданного или выбранного из списка со входа после ритуала (S61); иначе null.</summary>
        internal BodyMeasures? LoginMeasures()
        {
            return preGame.ProfileReturnScreen == PreGameScreen.Login && ritualFinished && ritualMeasures is { IsValid: true }
                ? ritualMeasures
                : null;
        }

    }
}
