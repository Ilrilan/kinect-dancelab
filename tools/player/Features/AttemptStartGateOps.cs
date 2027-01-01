// Features/AttemptStartGateOps.cs — логика ожидания начальной позы фичи попытки (тик ожидания,
// условие включения, сброс удержания; владелец наблюдателя StartGateWatcher) как сущность
// (T111f8af2, specs/player/architecture.md, правило о выделенных сущностях): тела
// переехали из Features/AttemptFeature.cs слово в слово (принцип 11). Данные фичи и окна
// сущность читает через узкую поверхность IAttemptStartGateHost (реализует держатель
// AttemptOpsHost),
// надпись, подсказку и полосу удержания ведёт через IAttemptGateView.
using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи и окна для логики ожидания начальной позы (T111f8af2):
    /// только члены, которые читают перенесённые тела. Событие попытки StartPoseHeld (T111f3b4)
    /// сущность подаёт через хост: команду в автомат ставит фича (правило 9 шаблона выноса).</summary>
    internal interface IAttemptStartGateHost
    {
        /// <summary>Игра вдвоём.</summary>
        bool DuoAttemptOn();
        /// <summary>Личные данные игроков вдвоём: последние кадры и имена (IAttemptDuoRun).</summary>
        IAttemptDuoRun[] DuoPlayers { get; }
        /// <summary>Личные данные одиночной игры: последний кадр (IAttemptBody.LastFrame).</summary>
        IAttemptBody SoloBody { get; }
        /// <summary>Эталонный трек записи.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Ход в ожидании начальной позы.</summary>
        bool StartGate { get; }
        /// <summary>Предварительные пороги оценки: мёртвая зона условия.</summary>
        ScoringParams AttemptParams { get; }
        /// <summary>Настройка игры: время удержания.</summary>
        TuningSettings Tuning { get; }
        /// <summary>Источник позы есть: сеанс сенсора или демонстрационный кадр; выбор кадра
        /// с подстановкой делает обёртка держателя (T112a6-b).</summary>
        bool HasPoseSource { get; }
        /// <summary>Событие попытки StartPoseHeld: условие удержано всеми игроками (T111f3b4).</summary>
        void EmitStartPoseHeld();
    }

    /// <summary>Логика ожидания начальной позы фичи попытки (T111f8af2): тик ожидания, условие
        /// включения, сброс удержания. Владелец наблюдателя StartGateWatcher (T111f8h). Данные фичи
        /// и окна — через IAttemptStartGateHost, показ — через IAttemptGateView (принцип 11,
        /// specs/player/architecture.md). Кадры игроков приходят через данные игроков
        /// (IAttemptDuoRun/IAttemptBody): подстановку делает обёртка держателя (T112a6-b).</summary>
    internal sealed class AttemptStartGateOps
    {
        private readonly IAttemptStartGateHost host;
        private readonly IAttemptGateView game; // поверхность ворот; имя прежнее — тела методов не менялись
        private readonly StartGateWatcher startGateWatcher; // сущность «ожидание начальной позы» (T111f8h): удержание, подсказки, время удержания

        /// <summary>Часы ожидания начальной позы (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2): наблюдатель
        /// StartGateWatcher строится с правилом покрытия от фичи (CoverageOk), как прежде у фичи;
        /// буферы тика — в собственности наблюдателя (T111f8ad).</summary>
        public AttemptStartGateOps(Func<AttemptComparison, bool> coverageOk, IAttemptStartGateHost host, IAttemptGateView game)
        {
            this.host = host;
            this.game = game;
            startGateWatcher = new StartGateWatcher(coverageOk); // T111f8h: правило покрытия — от фичи; буферы тика — в собственности наблюдателей (T111f8ad)
        }

        /// <summary>Ожидание начальной позы включается, когда есть источник позы
        /// (host.HasPoseSource): сеанс сенсора или суррогат для регрессий; подстановку кадра
        /// делает обёртка держателя (T112a6-b), сущность кадр не выбирает.</summary>
        internal bool StartGateWanted() => host.HasPoseSource;

        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        internal void ResetStartGateHold()
        {
            startGateWatcher.Reset(); // состояние удержания — у наблюдателя StartGateWatcher (T111f8h)
        }


        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): сравнение кадров игроков с позой
        /// track.Sample(0), непрерывное удержание каждого игрока и строки подсказки ведёт
        /// StartGateWatcher (T111f8h) — результат тика значением; кадр игрока приходит через
        /// данные игроков. Здесь — решения о ходе танца: надпись и подсказка
        /// живут, пока идёт ожидание; полосу удержания ведёт SetStartGateProgress (доля —
        /// время, которое условие держится, к времени удержания из настроек, правило
        /// удержаний, T110v, specs/player/settings.md, T110ae2); когда условие
        /// удержано у каждого игрока, ожидание закрывается и идёт обычный отсчёт попытки
        /// (по его конце RestartFromZero пускает трек с нуля). Экран ожидания рисует
        /// GameChrome (надпись, подсказка, полоса), целей жеста он не создаёт.
        /// </summary>
        internal void UpdateStartGateTick()
        {
            if (!host.StartGate || host.Track == null)
            {
                return;
            }

            var start = host.Track.Sample(0);
            var players = 1;
            if (host.DuoAttemptOn())
            {
                players = host.DuoPlayers.Length;
                for (var i = 0; i < players; i++)
                {
                    startGateWatcher.TickFrames[i] = host.DuoPlayers[i].LastFrame;
                    startGateWatcher.TickNames[i] = host.DuoPlayers[i].Name;
                }
            }
            else
            {
                startGateWatcher.TickFrames[0] = host.SoloBody.LastFrame;
                startGateWatcher.TickNames[0] = null;
            }

            var tick = startGateWatcher.Update(Clock.UtcNow, start, host.AttemptParams.DeadZone, players,
                startGateWatcher.TickFrames, startGateWatcher.TickNames);
            game.SetStartGateHint(string.Join(Environment.NewLine, tick.Hints));
            game.ShowStartGate(true); // надпись и подсказка живут, пока идёт ожидание
            if (!tick.AllReady)
            {
                game.SetStartGateProgress(0); // условие пропало: заполнения нет (T110v)
                return;
            }

            game.SetStartGateProgress(tick.HeldSec / host.Tuning.HoldSec); // доля удержания, предел 0..1 ставит GameChrome (T110v)
            if (tick.HeldSec >= host.Tuning.HoldSec)
            {
                // Событие попытки (T111f3b4): условие удержано — команда в автомат, строка
                // WaitStartPose | StartPoseHeld; выход из ожидания и отсчёт ведёт действие
                // CountdownRestart, когда автомат прочитал шаг WaitStartPose
                host.EmitStartPoseHeld();
            }
        }
    }
}
