// Features/AttemptStopPoseOps.cs — логика позы остановки фичи попытки (тик распознавания,
// пауза по позе, конец показа по позе, сброс трекеров, интервалы эталона) как сущность
// (T111f8af1, specs/player/architecture.md, правило о выделенных сущностях): тела
// переехали из Features/AttemptFeature.cs слово в слово (принцип 11). Данные фичи и окна
// сущность читает через узкую поверхность IAttemptStopPoseHost (реализует AttemptOpsHost),
// индикатор удержания ведёт через IAttemptStopPoseView; владелец наблюдателя StopPoseWatcher
// (T111f8c) — сущность.
using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{

    /// <summary>Узкая поверхность фичи и окна для логики позы остановки (T111f8af1): только
    /// члены, которые читают перенесённые тела. Событие попытки StopPoseFired (B3) сущность
    /// подаёт через хост: команду в автомат ставит фича (правило 9 шаблона выноса).</summary>
    internal interface IAttemptStopPoseHost
    {
        /// <summary>Игра вдвоём.</summary>
        bool DuoAttemptOn();
        /// <summary>Личные данные игроков вдвоём: последние кадры (IAttemptDuoRun.LastFrame).</summary>
        IAttemptDuoRun[] DuoPlayers { get; }
        /// <summary>Личные данные одиночной игры: последний кадр (IAttemptBody.LastFrame).</summary>
        IAttemptBody SoloBody { get; }
        /// <summary>Эталонный трек записи.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Ход на паузе.</summary>
        bool Paused { get; }
        /// <summary>Итоговая карточка показана.</summary>
        bool FinalShown { get; }
        /// <summary>Остаток отсчёта попытки.</summary>
        int CountdownRemaining { get; }
        /// <summary>Скорость носителя.</summary>
        double SpeedFactor { get; }
        /// <summary>Часы трека.</summary>
        double ClockSeconds();
        /// <summary>Позиция носителя.</summary>
        string Pos();
        /// <summary>Конец показа (S106, T109o2).</summary>
        void EndPreview(bool done, double sec);
        /// <summary>Диагностика рестарта.</summary>
        void RestartDiag(string who, string extra);
        /// <summary>Пауза по позе остановки: с отметкой отката и меню паузы (S102).</summary>
        void PauseFromStopPose();
        /// <summary>Часы трека на начало позы: отметка отката паузы по позе (S102), пишет действие PauseByStopPose.</summary>
        double StopPoseStartClock { get; set; }
        /// <summary>Событие попытки StopPoseFired: сработал игрок playerIndex (B3, T111f3b4).</summary>
        void EmitStopPoseFired(int playerIndex);
    }

    /// <summary>Логика позы остановки фичи попытки (T111f8af1): тик распознавания, пауза по
    /// позе, конец показа по позе, сброс трекеров, интервалы эталона. Владелец наблюдателя
    /// StopPoseWatcher (T111f8c). Данные фичи и окна — через IAttemptStopPoseHost, показ —
    /// через IAttemptStopPoseView (принцип 11, specs/player/architecture.md).</summary>
    internal sealed class AttemptStopPoseOps
    {
        private readonly IAttemptStopPoseHost host;
        private readonly IAttemptStopPoseView game; // поверхность показа: индикатор удержания (SetStopPoseHold)
        private readonly StopPoseTracker[] stopPoseTrackers;
        private readonly StopPoseParams stopPoseParams;
        private readonly StopPoseWatcher stopPose;  // сущность «поза остановки» (T111f8c): тики, интервалы, лидер

        /// <summary>Часы позы остановки (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2): наблюдатель
        /// StopPoseWatcher строится из тех же трекеров и параметров, что прежде у фичи (T111f8c).</summary>
        public AttemptStopPoseOps(StopPoseTracker[] stopPoseTrackers, StopPoseParams stopPoseParams,
            IAttemptStopPoseHost host, IAttemptStopPoseView game)
        {
            this.stopPoseTrackers = stopPoseTrackers;
            this.stopPoseParams = stopPoseParams;
            this.host = host;
            this.game = game;
            stopPose = new StopPoseWatcher(stopPoseTrackers, stopPoseParams); // T111f8c: из уже переданных трекеров и параметров
        }

        /// <summary>
        /// Тик позы остановки фичи (S101, S107): собирает кадры игроков в буфер наблюдателя
        /// StopPoseWatcher (тот же экземпляр от тика к тику, T111f8c, T111f8ad) —
        /// тем же каноническим кадром, что идёт в оценку (IAttemptBody.LastFrame из StepUserBody).
        /// По результату тика: вне идущего трека (не пауза, не отсчёт, не итоговая карточка) и на
        /// отрезках эталона — сброс трекеров, при срабатывании — событие StopPoseFired в автомат (B3), иначе —
        /// показ индикатора (S107, T110p): плашка с числом секунд до паузы ведёт видом
        /// (IAttemptStopPoseView.SetStopPoseHold).
        /// </summary>
        internal void UpdateStopPoseTick(double t)
        {
            var duoAttempt = host.DuoAttemptOn();
            if (duoAttempt)
            {
                for (var i = 0; i < stopPose.TickFrames.Length && i < host.DuoPlayers.Length; i++)
                {
                    stopPose.TickFrames[i] = host.DuoPlayers[i].LastFrame;
                }
            }
            else
            {
                stopPose.TickFrames[0] = host.SoloBody.LastFrame;
            }

            var running = !(host.Track == null || host.Paused || host.CountdownRemaining > 0 || host.FinalShown);
            var players = duoAttempt ? Math.Min(stopPoseTrackers.Length, host.DuoPlayers.Length) : 1;
            var tick = stopPose.Update(Clock.UtcNow, t, running, null, players, stopPose.TickFrames);
            if (!tick.Active)
            {
                ResetStopPoseTrackers(); // поза ничего не делает вне идущего трека или на отрезке эталона (S101)
                return;
            }

            if (tick.Fired)
            {
                // Событие попытки (T111f3b4): сработал игрок — команда в автомат с номером
                // игрока в цели, строка Playing/Preview | StopPoseFired; паузу ставит действие
                // PauseByStopPose с номером игрока из цели (совместимый вход FireStopPose снят в B7d-2)
                host.EmitStopPoseFired(tick.PlayerIndex);
                return;
            }

            game.SetStopPoseHold(tick.Holding, tick.Holding ? GameChrome.StopPoseSecondsLeft(tick.LeaderHeldSec, stopPoseParams.HoldSec) : 0);
        }


        /// <summary>Действие строки «PreviewEndByPose» (B4): поза остановки останавливает показ
        /// (S106, T109o2): конец показа без итога; причину «поза остановки танца» ставит
        /// координатор (C1b). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PreviewEndByPose()
        {
            host.EndPreview(done: false, sec: host.ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
        }


        /// <summary>Действие по эффекту строки «PauseByStopPose» (B3): отметка отката и диагностика
        /// позы остановки, пауза с меню; показа здесь нет — его на шаге Preview ведёт действие
        /// PreviewEndByPose (B4); причину «поза остановки танца» ставит координатор (C1b).</summary>
        internal void PauseByStopPose(int playerIndex)
        {
            host.StopPoseStartClock = double.IsNaN(stopPose.HoldStartTrackSec(playerIndex)) ? host.ClockSeconds() : stopPose.HoldStartTrackSec(playerIndex);
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            host.RestartDiag("поза-остановки", "clock=" + host.Pos() + "s начало_позы="
                + host.StopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            host.PauseFromStopPose();
        }


        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).</summary>
        internal void ResetStopPoseTrackers()
        {
            stopPose.Reset(); // трекеры живут в наблюдателе (T111f8c)

            game.SetStopPoseHold(false, 0);
        }


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find. Владелец интервалов — StopPoseWatcher (T111f8c).</summary>
        internal void RecomputeStopPoseIntervals()
        {
            stopPose.RecomputeIntervals(host.Track, host.SpeedFactor);
        }


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        internal bool InReferenceStopPose(double t) => stopPose.InReferenceStopPose(t);


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи; владелец —
        /// наблюдатель StopPoseWatcher (T111f8c). Зовут регрессии через пересылку фичи
        /// (Regression/UiRegression.cs, Regression/DuoRegression.cs).</summary>
        internal IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => stopPose.Intervals;

        /// <summary>Подстановка интервалов эталона для регрессий (T111f8c).</summary>
        internal void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => stopPose.SetIntervals(intervals);
    }
}
