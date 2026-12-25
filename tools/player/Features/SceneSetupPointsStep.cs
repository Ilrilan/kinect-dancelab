// Features/SceneSetupPointsStep.cs — шаг показов точек полной настройки (T111f8sl18): рука
// читается из кадра трекера настройки, показы места, кроме центра первого круга, принимаются
// только в зоне места с гистерезисом и по правилу удержания SceneSetupShowAccept (S112,
// T110s2; зона S128, T110af3b). Вынесено из Features/SceneSetupFeature.cs слово в слово:
// host-backed поля — напрямую через ISceneSetupHost, состояние хода — через
// SceneSetupRoundState; приём показа и трекер луча переданы конструктором (тот же экземпляр,
// что у фичи: их сброс ведёт фича — StartSceneSetup, шаги и выходы).

using System.Globalization;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Шаг показов точек (S112, T110s2): подсветка точки, счётчик, кольцо удержания,
    /// приём показа и строка состояния зоны; пять принятых показов — решатель места.</summary>
    internal sealed class SceneSetupPointsStep
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SessionJournal? journal;
        private readonly SceneSetupShowAccept sceneSetupAccept;
        private readonly GestureTracker sceneSetupTracker;
        private readonly SceneSetupRoundState roundState;

        internal SceneSetupPointsStep(ISceneSetupHost host, ISceneSetupView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneSetupAccept, GestureTracker sceneSetupTracker, SceneSetupRoundState roundState)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.sceneSetupAccept = sceneSetupAccept;
            this.sceneSetupTracker = sceneSetupTracker;
            this.roundState = roundState;
        }

        /// <summary>Подсветка точки, счётчик и строка круга (S112, T110s2; строка круга T110af3b).</summary>
        internal void UpdateSceneSetupUi()
        {
            preGame.SetSceneSetupPoint(host.SceneSetupPoint);
            preGame.SetSceneSetupCounter(host.SceneSetupPoint + 1, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(SceneSetupPassLine());
            preGame.SetSceneSetupStatus("Точка " + (host.SceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture)
                + " из " + host.SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Тик шага показов (S112, T110s2; зона места S128, T110af3b): рука читается из кадра
        /// трекера настройки; показы места, кроме центра первого круга, принимаются только в зоне
        /// с гистерезисом SetupPlaceHysteresisM — вне зоны приём не кормится, кольцо нулевое,
        /// строка состояния зовёт вернуться, после возвращения удержание идёт с начала. Правило
        /// приёма ведёт SceneSetupShowAccept — удержание копится, пока луч остановлен, показ
        /// принят через время удержания из настроек с дрейфом не больше SceneSetupHoldDriftDeg, следующий
        /// показ ждёт сдвига руки. Принятый показ — ScreenAim с долями точки и лучом точки
        /// остановки; сигнал «Принято» (акцент и звук, 1,2 с); кольцо заполнения — по накоплению.
        /// Пять принятых показов — решатель места (SolveSceneSetup).
        /// </summary>
        internal void StepSceneSetupPoints()
        {
            var pose = host.GestureDemoPose ?? host.NearestPoseForGestures();
            var frame = sceneSetupTracker.Update(host.SceneSetupClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillTip - pointing.StillOrigin).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);

            // Зона места (S128, T110af3b): первое место — центр первого круга — без зоны,
            // игрок стоит, где показывал; остальные места принимают показы только в зоне
            var offset = SceneSetupPlayerOffset();
            roundState.SceneSetupPlayerOffsetM = offset ?? double.NaN;
            if (!(host.SceneSetupRound == 1 && host.SceneSetupPlace == SceneSetupPlace.Center))
            {
                if (offset is { } inZoneOffset && SceneSetupZoneAccept(inZoneOffset))
                {
                    if (host.SceneSetupZoneAsked)
                    {
                        host.SceneSetupZoneAsked = false;
                        UpdateSceneSetupUi(); // вернулся в зону: строка состояния снова «Точка N из 5»
                    }
                }
                else
                {
                    host.SceneSetupZoneAsked = true;
                    sceneSetupAccept.Reset(); // приём не кормится, удержание после возвращения с начала (S128)
                    preGame.SetSceneSetupHold(0.0); // кольцо удержания нулевое
                    preGame.SetSceneSetupStatus(SceneSetupZoneReturnText());
                    return;
                }
            }

            var accepted = sceneSetupAccept.Feed(host.SceneSetupClock, still, stopDir);
            preGame.SetSceneSetupHold(sceneSetupAccept.Progress); // кольцо заполнения (S112)
            if (!accepted)
            {
                return;
            }

            var (u, v) = host.SceneSetupTargets[host.SceneSetupPoint];
            var aim = new ScreenAim(u, v, new AimRay(
                pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized()));
            host.SceneSetupAims.Add(aim);
            host.SceneSetupPassAims.Add(aim);
            // центр настройки (S128, T110af3b): середина плеч кадра принятого показа центра первого круга
            if (host.SceneSetupRound == 1 && host.SceneSetupPlace == SceneSetupPlace.Center
                && SceneSetupPlayerPosition() is { } player)
            {
                host.SceneSetupCenterSamples.Add((player.X, player.Z));
            }

            var tip = pointing.StillTip - pointing.StillOrigin;
            var offsetM = host.SceneSetupActing is { } actingPlane ? ScreenSolver.ResidualM(actingPlane, aim) : double.NaN;
            var report = SceneSetupPointReport.Lines(tip, host.SceneSetupRound, host.SceneSetupPlace, host.SceneSetupPoint,
                host.SceneSetupTargets.Length, offsetM);
            SayDebug(report.Debug);
            journal?.Note("event", report.Journal); // приём точки (T110ad2, контракт «Явные причины»)
            preGame.SetSceneSetupResult("Принято");
            roundState.SceneSetupAcceptedUntil = host.SceneSetupClock + 1.2;
            System.Media.SystemSounds.Asterisk.Play();
            host.SceneSetupPoint++;
            if (host.SceneSetupPoint < host.SceneSetupTargets.Length)
            {
                UpdateSceneSetupUi();
                return;
            }

            host.SolveSceneSetup();
        }

        // --- Узкие пересылки, те же, что у фичи (T111f8aj, T111f8sl2) ---
        private void SayDebug(string line) => host.SayDebug(line);

        /// <summary>Строка круга над точками (S113, T110af3b). Тело — в SceneSetupTexts (T111f8aj).</summary>
        private string SceneSetupPassLine() => SceneSetupTexts.PassLine(host.SceneSetupRound, host.SetupMaxRounds, host.SceneSetupPlace);

        /// <summary>Игрок в зоне места с гистерезисом на шаге показов (S128, T110af3b). Тело — в SceneSetupZoneRule (T111f8aj).</summary>
        private bool SceneSetupZoneAccept(double offsetM) => SceneSetupZoneRule.Accept(host.SceneSetupPlace, offsetM);

        /// <summary>Строка состояния возврата в зону на шаге показов (S128, T110af3b). Тело — в SceneSetupTexts (T111f8aj).</summary>
        private string SceneSetupZoneReturnText() => SceneSetupTexts.ZoneReturnText(host.SceneSetupPlace);

        /// <summary>Положение игрока на кадре (S128, T110af3b). Тело — в SceneSetupPoseMath (T111f8sl2).</summary>
        private (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition()
            => SceneSetupPoseMath.PlayerPosition(host.GestureDemoPose ?? host.NearestPoseForGestures());

        /// <summary>Смещение игрока от центра настройки (S128, T110af3b). Тело — в SceneSetupPoseMath (T111f8sl2).</summary>
        private double? SceneSetupPlayerOffset()
            => SceneSetupPoseMath.PlayerOffset(host.GestureDemoPose ?? host.NearestPoseForGestures(),
                host.SceneSetupCenterX, host.SceneSetupCenterZ);
    }
}
