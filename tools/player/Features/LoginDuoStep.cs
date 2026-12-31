// LoginDuoStep.cs — шаг счёта и панель входа вдвоём (T111f8lf2, specs/player/architecture.md,
// перечень сущностей Features/LoginFeature.cs). Тела перенесены из Features/LoginFeature.cs
// слово в слово: тик StepRitualDuo и пересчёт панели UpdateDuoLoginPanel. Ответы мест
// (ApplyDuoAnswer) остаются у фичи до шага 3 цепочки: тик зовёт их параметром-делегатом,
// как LoginSoloStep зовёт вход (RitualEnter, T111f8lf1). Объект DuoLogin остаётся полем
// фичи — его читают сбросы и ответы мест — и передаётся конструктором. Показ — через
// ILoginView, общее состояние окна — через ILoginDuoStepHost. Поведение игры не меняется.
using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Шаг счёта и панель входа вдвоём (T111f8lf2): тик StepRitualDuo — раскладка тел
    /// по местам (PlayerSlots), счёт мест ведёт DuoLogin, показ сцены вдвоём и записи в состояние
    /// окна — здесь; UpdateDuoLoginPanel — пересчёт блока состояния входа вдвоём вне тика.
    /// Показ — через ILoginView, общее состояние окна — через ILoginDuoStepHost, счёт мест —
    /// переданный объект DuoLogin, ответы мест — параметр-делегат от фичи.</summary>
    internal sealed class LoginDuoStep
    {
        private readonly ILoginDuoStepHost host;
        private readonly ILoginView preGame;
        private readonly IPreGameFlow flow; // раковина событий до игры: исходы счёта подают события (T111f4)
        private readonly SessionJournal? journal;
        private readonly DuoLogin duoLogin; // вход вдвоём: места, счёт, ответы мест (T111f8k); поле фичи передаётся конструктором

        public LoginDuoStep(ILoginDuoStepHost host, ILoginView preGame, IPreGameFlow flow,
            SessionJournal? journal, DuoLogin duoLogin)
        {
            this.host = host;
            this.preGame = preGame;
            this.flow = flow;
            this.journal = journal;
            this.duoLogin = duoLogin;
        }

        // --- Общее состояние окна: читается и пишется через ILoginDuoStepHost (шаблон выноса, пункт 3) ---
        private double ritualT { get => host.RitualT; set => host.RitualT = value; }
        private double leaderT { get => host.LeaderT; set => host.LeaderT = value; }
        private bool ritualDemo => host.RitualDemo;
        private bool ritualDemoStand => host.RitualDemoStand;
        private double floorYm => host.FloorYm;
        private PlayerSession? session => host.Session;
        private ProfileStoreState profiles => host.Profiles;
        private PlayerSlots loginSlots => host.LoginSlots;
        private RitualTracker[] duoRitual => host.DuoRitual;
        private RitualState[] duoRitualState => host.DuoRitualState;
        private ProfileMatch[] duoRitualMatch => host.DuoRitualMatch;
        private bool[] duoRitualFinished => host.DuoRitualFinished;
        private UserProfile?[] duoSlotProfiles => host.DuoSlotProfiles;
        private bool[] duoSoloAsked => host.DuoSoloAsked;
        private Action<string>? saySink => host.SaySink;
        private RitualLeader ritualLeader => host.RitualLeader;
        private int DuoDemoLeftId => host.DuoDemoLeftId;
        private int DuoDemoRightId => host.DuoDemoRightId;

        // --- Член окна, оставшийся в окне: доступен через ILoginDuoStepHost ---
        private ProfileMatch DemoDuoMatch(int side) => host.DemoDuoMatch(side);

        /// <summary>
        /// Один шаг входа вдвоём (specs/player/duel.md, раздел 4, T107c): тела кадра собирает
        /// DuoLoginText.CollectBodySpots, счёт мест ведёт DuoLogin; показ и записи в состояние
        /// окна — здесь (T111f8k). Ответы мест (ApplyDuoAnswer) остаются у фичи до шага 3
        /// (T111f8lf2): фича передаёт их параметром, как вход в LoginSoloStep.RitualEnter.
        /// </summary>
        internal void StepRitualDuo(double dt, Action<int?, bool> applyDuoAnswer)
        {
            preGame.SetLoginDuo(true); // сцена и блок состояния переключаются на вход вдвоём
            ritualT += dt;
            var floor = ritualDemo ? 0.0 : floorYm;
            var spots = new List<BodySpot>();
            var poses = new Dictionary<int, ReconstructedPose>();
            if (ritualDemo)
            {
                // демо: два человека повторяют руководителя (тот же призрак), по одному на сторону
                var demoPose = ritualDemoStand ? RitualDemo.PoseAt(0.0, ritualLeader) : RitualDemo.PoseAt(leaderT, ritualLeader);
                spots.Add(new BodySpot(DuoDemoLeftId, -0.9, 2.5));
                spots.Add(new BodySpot(DuoDemoRightId, 0.9, 2.5));
                poses[DuoDemoLeftId] = demoPose;
                poses[DuoDemoRightId] = demoPose;
            }
            else
            {
                var s = session;
                var frame = s?.Latest;
                if (s != null && frame != null)
                {
                    spots = DuoLoginText.CollectBodySpots(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (s.TryGetUser(u.Id, out var live, out _))
                        {
                            poses[u.Id] = live;
                        }
                    }
                }
            }

            var tick = duoLogin.Step(dt, loginSlots, ritualT, floor, spots, poses, ritualDemo, leaderT,
                duoRitual, duoRitualFinished, profiles.Profiles, DemoDuoMatch);
            leaderT = tick.LeaderT;
            if (tick.SwitchedSolo)
            {
                // тел нет дольше GraceSec (T107c2): исход ведёт строка события LoginOutcome
                // шага Duo с условием RitualBodiesLost (T111f4, вход вдвоём), действие DuoLost
                flow.Emit(CommandKind.LoginOutcome, RitualOutcomes.BodiesLost);
                return;
            }

            for (var i = 0; i < 2; i++)
            {
                duoRitualState[i] = tick.States[i];
                if (!tick.JustFinished[i])
                {
                    continue;
                }

                duoRitualFinished[i] = true;
                duoRitualMatch[i] = tick.Matches[i];
                if (tick.Pin[i] != null)
                {
                    duoSlotProfiles[i] = tick.Pin[i];
                    duoSoloAsked[i] = false;
                }

                saySink?.Invoke(DuoLoginText.SimilarityLine(i == 0 ? "слева " : "справа ", duoRitualMatch[i]));
                journal?.Note("event", DuoLoginText.RecognitionLine(i == 0 ? "слева" : "справа", duoRitualMatch[i])); // решение узнавания места (T110ad2, контракт «Явные причины»)
            }

            // ответы мест исполняются после счёта обоих: действие может переключить экран
            // (EnterDuo, EnterSolo), счёт и панель этого тика уже записаны (T110aa). Если ответ
            // первого места переключил экран или режим (вход выполнен, открыты экраны профилей
            // или карточка создания), ответ второго места в этом же тике исполнять нельзя —
            // иначе двойной EnterDuo или действие по уже сменённому состоянию
            for (var i = 0; i < 2; i++)
            {
                if (preGame.CurrentScreen != PreGameScreen.Login || !preGame.LoginDuoMode)
                {
                    break; // вход уже сменился ответом первого места: второе в этом тике не отвечает
                }

                if (tick.HeadNod[i])
                {
                    applyDuoAnswer(i, true);
                }

                if (tick.HeadShake[i])
                {
                    applyDuoAnswer(i, false);
                }
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualSceneDuo(
                ritualLeader.PoseAt(leaderT),
                tick.LeftFrame,
                tick.RightFrame,
                count, caption);

            duoLogin.Remember(tick.Views, poses); // последние виды и позы мест — после ответов, как в прежнем тике (T107c2)
            UpdateDuoLoginPanel();
        }

        /// <summary>Блок состояния входа вдвоём (duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, кнопки мест по результату счёта и «Играть вдвоём» — только когда за обоими
        /// местами закреплены профили (T107c2). Пересчитывается и вне тика: после закрепления
        /// профиля, смены режима. Тексты мест и кнопки считает DuoLoginText (T111f8k).</summary>
        internal void UpdateDuoLoginPanel()
        {
            var noSensor = !ritualDemo && session == null; // без сенсора причину называет сам экран (как в одиночном входе)
            // подсказка про ответ головой (T110aa, S25): когда хоть одно место закончило счёт
            preGame.SetRitualDuo(noSensor ? DuoLoginText.NoSensorHeading
                : DuoLoginText.DuoFinalHeading(duoRitualFinished[0], duoRitualState[0].Phase, duoRitualFinished[1], duoRitualState[1].Phase),
                DuoLoginText.PanelNote(noSensor, duoRitualFinished[0] || duoRitualFinished[1]),
                DuoLoginText.DuoLineText(0, duoRitualState[0], duoRitualFinished[0], duoSoloAsked[0],
                    duoSlotProfiles[0], duoRitualMatch[0], duoLogin.LastView(0), duoLogin.LastPoses),
                duoRitualState[0].Progress01,
                DuoLoginText.DuoSlotButtonsFor(duoRitualFinished[0], duoSlotProfiles[0], duoRitualMatch[0]),
                DuoLoginText.DuoLineText(1, duoRitualState[1], duoRitualFinished[1], duoSoloAsked[1],
                    duoSlotProfiles[1], duoRitualMatch[1], duoLogin.LastView(1), duoLogin.LastPoses),
                duoRitualState[1].Progress01,
                DuoLoginText.DuoSlotButtonsFor(duoRitualFinished[1], duoSlotProfiles[1], duoRitualMatch[1]),
                duoSlotProfiles[0] != null && duoSlotProfiles[1] != null);
        }
    }
}
