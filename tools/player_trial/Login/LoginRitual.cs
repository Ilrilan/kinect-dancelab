// Login/LoginRitual.cs — сущность «счёт „три счёта“» (T111f8k, specs/player/trial-architecture.md,
// задача T111f8, перечень сущностей Features/LoginFeature.cs). Состояние счёта и тик — внутри
// типа, результат тика возвращается значением (LoginRitualStep); показ сцены и блока состояния,
// журнал и действия окна (CalibrateSceneFromRitual, FinishRemeasure, EnterAs) остаются во фиче
// (Features/LoginFeature.cs): та же последовательность вызовов, что до выноса. Тело тика
// перенесено из StepRitual слово в слово; отличия — только имена полей и параметров
// (таблица в отчёте T111f8k).
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Чем тик счёта закончился: действия окна по результату исполняет фича.</summary>
    internal enum LoginRitualOutcome
    {
        /// <summary>Счёт идёт: фича только показывает сцену и блок состояния.</summary>
        Counting,

        /// <summary>Счёт окончен (Done или TimedOut): фича пишет совпадение, сходство в журнал окна.</summary>
        Finished,

        /// <summary>Счёт окончен в перезаписи мерок: фича калибрует сцену и закрывает перезапись.</summary>
        RemeasureFinished,

        /// <summary>Приветствие удержано GreetHoldSec: фича входит узнанным профилем.</summary>
        GreetReady,

        /// <summary>После таймаута прошло RitualRestartSec: фича перезапускает счёт.</summary>
        RestartDue,
    }

    /// <summary>Результат одного тика счёта: данные, которые StepRitual пишет в поля фичи
    /// и читает показ. Тик возвращает значение с полями; конструктор вместо инициализатора —
    /// поля readonly-структуры только для записи в конструкторе (как StartGateTick).</summary>
    internal readonly struct LoginRitualStep
    {
        public LoginRitualStep(LoginRitualOutcome outcome, RitualState state, double leaderT,
            bool hasFacing, double facingRad, DanceLab.Core.Scene.Vec3? rootPos,
            CanonicalFrame? userFrame, string hint, ProfileMatch match)
        {
            Outcome = outcome;
            State = state;
            LeaderT = leaderT;
            HasFacing = hasFacing;
            FacingRad = facingRad;
            RootPos = rootPos;
            UserFrame = userFrame;
            Hint = hint;
            Match = match;
        }

        public readonly LoginRitualOutcome Outcome;
        public readonly RitualState State;                 // → lastRitualState
        public readonly double LeaderT;                    // → leaderT
        public readonly bool HasFacing;                    // Settle/Done при человеке: фича пишет азимут и корень
        public readonly double FacingRad;                  // → ritualFacingRad
        public readonly DanceLab.Core.Scene.Vec3? RootPos; // → ritualRootPos
        public readonly CanonicalFrame? UserFrame;         // → SetRitualScene
        public readonly string Hint;                       // → SetRitual
        public readonly ProfileMatch Match;                // → ritualMatch (Finished)
    }

    /// <summary>Сущность «счёт „три счёта“» (S58-S63, S111): часы отсутствия человека, часы
    /// завершения, узнавание по меркам состояния, приветствие и перезапуск после таймаута.
    /// Чистый тип: не показывает и не решает ход входа — результат тика возвращает значением.</summary>
    internal sealed class LoginRitual
    {
        /// <summary>Приветствие узнанного держится столько секунд часов ритуала, затем вход выполняется сам (S60).</summary>
        private const double GreetHoldSec = 2.0;

        /// <summary>Через сколько секунд после таймаута ритуал начинается сам (S111, на глаз).</summary>
        private const double RitualRestartSec = 1.5;

        /// <summary>Подсказка после таймаута ритуала (S111, T109s).</summary>
        private const string RitualRestartHint = "Встаньте в кадр и повторите";

        private double leaderAbsentSec;                        // человека нет, секунды (часы призрака)
        private double ritualDoneT;                            // часы ритуала в момент завершения

        /// <summary>Часы отсутствия и часы завершения — с чистого листа (ShowLogin, SwitchLoginMode).</summary>
        internal void Reset()
        {
            leaderAbsentSec = 0;
            ritualDoneT = 0;
        }

        /// <summary>
        /// Один шаг счёта (S58-S63): отслеживатель, канонический кадр, азимут и корень стойки,
        /// часы руководителя, узнавание, приветствие и перезапуск после таймаута. Входные
        /// собирает фича (сессия и демо — окно): <paramref name="ritualT"/> уже с шагом
        /// <paramref name="dt"/>, <paramref name="pose"/> — человек кадра, <paramref name="hint"/> —
        /// начальная подсказка ветки входа, <paramref name="match"/> — текущее совпадение.
        /// </summary>
        internal LoginRitualStep Step(double dt, RitualTracker ritual, double ritualT, bool finished,
            ReconstructedPose? pose, string hint, double floor, double leaderT, bool remeasure,
            ProfileMatch match, IReadOnlyList<UserProfile> profiles)
        {
            var state = ritual.Update(ritualT, pose, floor);
            CanonicalFrame? userFrame = null;
            if (pose != null)
            {
                try
                {
                    userFrame = Canonicalizer.ToCanonical(pose, null, 0.85, floor);
                }
                catch (Exception)
                {
                    userFrame = null;
                }
            }

            // стойка калибрует сцену (specs/player/trial-scene.md, S111, T109s): в фазе стойки и на
            // финише окно запоминает азимут корпуса (heading канонического корня) и корень; в профиль
            // по-прежнему пишутся только мерки
            var hasFacing = false;
            var facingRad = double.NaN;
            DanceLab.Core.Scene.Vec3? rootPos = null;
            if ((state.Phase == RitualPhase.Settle || state.Phase == RitualPhase.Done)
                && pose != null && userFrame != null)
            {
                hasFacing = true;
                facingRad = userFrame.HeadingRad;
                rootPos = LoginRitualRule.RitualRootPosition(pose);
            }

            // часы руководителя (S59, S63): идут, пока человек в кадре (фаза не Waiting);
            // человека нет дольше GraceSec — обнуляются, и счёт начнётся заново с появлением человека
            if (state.Phase == RitualPhase.Waiting)
            {
                leaderAbsentSec += dt;
                if (leaderAbsentSec > RitualTracker.GraceSec)
                {
                    leaderT = 0;
                }
            }
            else
            {
                leaderAbsentSec = 0;
                leaderT += dt;
            }

            if (state.Phase == RitualPhase.Waiting && hint.Length == 0 && pose != null)
            {
                hint = LoginRitualRule.LegsMissing(pose) ? "Отойдите на шаг назад" : "Войдите в кадр целиком";
            }

            if (state.Phase == RitualPhase.TimedOut && hint.Length == 0)
            {
                hint = RitualRestartHint; // ритуал перезапустится сам (S111, T109s)
            }

            var outcome = LoginRitualOutcome.Counting;
            var newMatch = match;
            if ((state.Phase == RitualPhase.Done || state.Phase == RitualPhase.TimedOut) && !finished)
            {
                if (state.Phase == RitualPhase.Done && remeasure)
                {
                    // перезапись мерок: фича калибрует сцену и закрывает перезапись (S111, S67)
                    return new LoginRitualStep(LoginRitualOutcome.RemeasureFinished, state, leaderT,
                        hasFacing, facingRad, rootPos, userFrame, hint, match);
                }

                // узнавание по меркам состояния: Done — медиана «в стороны», TimedOut — мерки стойки (S60, S63)
                newMatch = !remeasure && state.Measures is { IsValid: true } measures
                    ? ProfileMatcher.Match(measures, profiles)
                    : new ProfileMatch(null, 0.0);
                ritualDoneT = ritualT;
                outcome = LoginRitualOutcome.Finished;
            }

            // приветствие узнанного держится GreetHoldSec, затем вход выполняется сам (S60); «Это я» — сразу
            if (finished && state.Phase == RitualPhase.Done && !remeasure
                && newMatch.Profile != null && newMatch.Similarity >= ProfileMatcher.KnownAt
                && ritualT - ritualDoneT >= GreetHoldSec)
            {
                return new LoginRitualStep(LoginRitualOutcome.GreetReady, state, leaderT,
                    hasFacing, facingRad, rootPos, userFrame, hint, newMatch);
            }

            // таймаут перезапускает ритуал сам через 1,5 секунды (specs/player/trial-scene.md, S111,
            // T109s): Reset и снова Waiting; кнопки «Повторить» на входе больше нет
            if (state.Phase == RitualPhase.TimedOut && ritualT - ritualDoneT >= RitualRestartSec)
            {
                leaderAbsentSec = 0;
                return new LoginRitualStep(LoginRitualOutcome.RestartDue, state, leaderT: 0,
                    hasFacing, facingRad, rootPos, userFrame, hint, newMatch);
            }

            return new LoginRitualStep(outcome, state, leaderT,
                hasFacing, facingRad, rootPos, userFrame, hint, newMatch);
        }
    }
}
