// Features/TutorialStepTicker.cs — ход шага обучения по тикам (T111f8sl19, дробление
// TutorialFeature): реальное время между тиками (S80), часы наставника, зачёт шага
// наведения и счёт позы остановки (S137, T109ze), уход из обучения.
// Часы шага живут здесь; флаги фичи (tutorialOn, tutorialFrozen), кадр человека,
// показ шага и возврат маски фича передаёт при вызове.
using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Ход шага обучения по тикам (S80, S81): реальное время между тиками,
    /// часы наставника внутри шага, зачёт шага наведения, счёт позы остановки,
    /// уход из обучения.</summary>
    internal sealed class TutorialStepTicker
    {
        private readonly ITutorialHost host;
        private readonly ITutorialView preGame;
        private readonly ITutorialGestures gestures;
        private readonly SessionJournal? journal;
        private readonly StopPoseTracker tutorialStopTracker; // передан из окна: создаётся в его конструкторе с общими параметрами (T110ae2)
        private readonly TutorialSpeaker tutorialSpeaker;
        private readonly IPreGameFlow flow;                    // раковина событий до игры: шаги ведут событиями (T111f4f, часть b)
        private readonly Func<CanonicalFrame?> userFrame;
        private readonly Action showStep;
        private readonly Action restoreMask;

        private double tutorialT;            // часы наставника внутри шага, секунды
        private double tutorialPointSec;     // шаг наведения: курсор показан непрерывно столько
        private double tutorialStopWallSec;  // реальное время шага остановки, секунды
        private DateTime tutorialLastTickUtc = DateTime.MinValue;

        /// <summary>Ход шага запоминает партнёров фичи и её процедуры показа и возврата маски,
        /// сам ничего не считает (шаблон выноса, п. 2).</summary>
        internal TutorialStepTicker(ITutorialHost host, ITutorialView preGame, ITutorialGestures gestures,
            SessionJournal? journal, StopPoseTracker tutorialStopTracker, TutorialSpeaker tutorialSpeaker,
            IPreGameFlow flow, Func<CanonicalFrame?> userFrame, Action showStep, Action restoreMask)
        {
            this.host = host;
            this.preGame = preGame;
            this.gestures = gestures;
            this.journal = journal;
            this.tutorialStopTracker = tutorialStopTracker;
            this.tutorialSpeaker = tutorialSpeaker;
            this.flow = flow;
            this.userFrame = userFrame;
            this.showStep = showStep;
            this.restoreMask = restoreMask;
        }

        /// <summary>Часы всемирного времени (D2, T112s-a8): интервал между тиками.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Часы наставника внутри шага, секунды: их читает показ шага.</summary>
        internal double T => tutorialT;

        /// <summary>Начало шага: часы с нуля (S80, S81) — наставник, счёт наведения и счёт остановки.</summary>
        internal void ResetStep()
        {
            tutorialT = 0.0;
            tutorialPointSec = 0.0;
            tutorialStopWallSec = 0.0;
        }

        /// <summary>Реальное время между тиками обучения, не больше 0.1 секунды (S80).</summary>
        internal double Dt()
        {
            var now = Clock.UtcNow;
            var dt = tutorialLastTickUtc == DateTime.MinValue ? 0.0 : (now - tutorialLastTickUtc).TotalSeconds;
            tutorialLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }

        /// <summary>Один шаг обучения: часы наставника, показ, зачёт шага наведения (S80, S81).
        /// Возвращает true, если обучение покинуто иначе, чем по шагам или «Пропустить» (S80):
        /// фича снимает флаг tutorialOn.</summary>
        internal bool Step(double dt, bool tutorialOn, bool tutorialFrozen, TutorialStep tutorialStep)
        {
            if (!tutorialOn)
            {
                return false;
            }

            // уход из обучения иначе, чем по шагам или «Пропустить»: обучение не отмечается (S80)
            if (host.UiMode != UiMode.Game || host.Stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Tutorial)
            {
                tutorialSpeaker.Stop();
                restoreMask(); // обрыв, в том числе «назад»: маска — к настройкам (S157, T157)
                return true;
            }

            if (tutorialFrozen)
            {
                return false;
            }

            tutorialT += dt;
            showStep();
            if (tutorialStep == TutorialStep.Point)
            {
                // наведение засчитывается, когда курсор показан непрерывно время удержания
                // из настроек (S80, specs/player/settings.md, T110ae2)
                tutorialPointSec = gestures.CursorVisible ? tutorialPointSec + dt : 0.0;
                if (tutorialPointSec >= host.Tuning.HoldSec)
                {
                    flow.Emit(CommandKind.Elapsed, null); // выдержка наведения истекла: шаг ведёт строка таблицы (T111f4f, часть b)
                }
            }
            else if (tutorialStep == TutorialStep.Stop)
            {
                // «Остановка танца» (S137, T109ze): трекер позы с HoldSec из настройки
                // ведёт счёт по реальному времени на кадре игрока; сработал — шаг засчитан
                tutorialStopWallSec += dt;
                if (tutorialStopTracker.Update(tutorialStopWallSec, tutorialT, userFrame())
                    == StopPoseState.Fired)
                {
                    journal?.Reason("обучение пройдено"); // последний шаг засчитан, завершение не от ввода (T110ad4)
                    flow.Emit(CommandKind.StopPoseFired, null); // поза остановки сработала: шаг ведёт строка таблицы (T111f4f, часть b)
                }
            }

            return false;
        }
    }
}
