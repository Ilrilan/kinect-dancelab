// Features/SceneSetupTickRouter.cs — тик полной настройки (T111f8sl36): разбор шага по стадии
// (автоуход итога, шаг места, пауза круга, шаг показов), гашение «Принято» и подача Elapsed
// раковине событий до игры (S112, S113, T110s2, T110af3b, T111f4d часть b1). Вынесено из
// Features/SceneSetupFeature.cs слово в слово: host-backed поля — напрямую через
// ISceneSetupHost, состояние хода — через SceneSetupRoundState, шаг места и шаг показов —
// через SceneSetupPlaceStep и SceneSetupPointsStep; журнал и раковина событий переданы
// конструктором.

using System;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Тик полной настройки (S112, S113): по стадии ведёт шаг места, шаг показов,
    /// паузу круга и автоуход итога; на шагах диагонали и готовности делать нечего.</summary>
    internal sealed class SceneSetupTickRouter
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SessionJournal? journal;
        private readonly IPreGameFlow flow; // раковина событий до игры: итог и конец паузы подают Elapsed (T111f4d, часть b1)
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep placeStep;
        private readonly SceneSetupPointsStep pointsStep;

        internal SceneSetupTickRouter(ISceneSetupHost host, ISceneSetupView preGame, SessionJournal? journal,
            IPreGameFlow flow, SceneSetupRoundState roundState, SceneSetupPlaceStep placeStep,
            SceneSetupPointsStep pointsStep)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            this.roundState = roundState;
            this.placeStep = placeStep;
            this.pointsStep = pointsStep;
        }

        /// <summary>Тик полной настройки (S112, S113, T110s2; место T110af3b): шаг места, приём
        /// показов и пауза между кругами; на шагах диагонали и готовности делать нечего.</summary>
        internal void StepSceneSetup(double dt)
        {
            if (host.GesturesFrozen || !host.SceneSetupActive || host.Stage != Stage.PreGame
                || preGame.CurrentScreen != PreGameScreen.SceneSetup)
            {
                return;
            }

            host.SceneSetupClock += dt;
            if (roundState.SceneSetupAcceptedUntil > 0 && host.SceneSetupClock > roundState.SceneSetupAcceptedUntil
                && preGame.SceneSetupResultText == "Принято")
            {
                preGame.SetSceneSetupResult(string.Empty); // «Принято» гаснет (S112)
                roundState.SceneSetupAcceptedUntil = -1.0;
            }

            if (host.SceneSetupStage == SceneSetupStage.Done && host.SceneSetupClock >= roundState.SceneSetupDoneUntil)
            {
                journal?.Reason("часы: итог настройки"); // автоуход итога не от ввода (T110ad4)
                flow.Emit(CommandKind.Elapsed, null); // итог простоял SceneSetupDoneSec: шаг ведёт действие строки (T111f4d, часть b1)
                return;
            }

            if (host.SceneSetupStage == SceneSetupStage.Place)
            {
                placeStep.StepSceneSetupPlace(); // шаг места (S128, T110af3b): зона, выдержка, подсказка
                return;
            }

            if (host.SceneSetupStage != SceneSetupStage.Points)
            {
                return;
            }

            if (host.SceneSetupPauseUntil > 0.0)
            {
                // «Поправка внесена…» держится SceneSetupPauseSec на часах настройки, затем
                // второй круг с шага места центра (S113, T110af3b); пока пауза идёт, тик
                // ничего не подаёт, конец паузы подаёт Elapsed — шаг ведёт действие строки
                // (T111f4d, часть b1)
                if (roundState.SceneSetupPauseOver())
                {
                    flow.Emit(CommandKind.Elapsed, null);
                }

                return;
            }

            pointsStep.StepSceneSetupPoints();
        }
    }
}
