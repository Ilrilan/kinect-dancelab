// MainWindow.Solver.cs — решатель сцены (SolveSceneSetup), метрики курсора, оценка позы.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Гейт покрытия (T14/P0.4): валидных костей в сравнении не меньше MinCoverageBones.</summary>
        private bool CoverageOk(TrialComparison comparison) =>
            (int)Math.Round(comparison.Coverage * CanonicalFrame.BoneCount) >= trialParams.MinCoverageBones;


        /// <summary>Кривая мёртвой зоны/насыщения скорера (TrialParams) на одном среднем отклонении:
        /// 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1) (S22).</summary>
        private double PoseScore01(double meanDevRad)
        {
            var dead = trialParams.DeadZone;
            var sat = trialParams.Saturation;
            var span = Math.Max(sat - dead, 1e-9);
            var clamped = Math.Max(0.0, Math.Min(meanDevRad, sat));
            var x = Math.Max(0.0, Math.Min((clamped - dead) / span, 1.0));
            return 1.0 - x;
        }


        /// <summary>Место завершено пятью показами (S113, T110s2; круги и места T110af3b):
        /// решатель по показам всех принятых мест с начальным приближением — экран,
        /// действовавший в этом месте. Не сошёлся — «Не получилось…», показы этого места
        /// сбрасываются, показы прежних мест остаются. Сошёлся — поправка внесена; место не
        /// последнее в круге — шаг места следующего; место Right — конец круга: среднее
        /// смещение места по решённому экрану в допуске — «Сцена настроена» с сохранением,
        /// после первого круга пауза и второй круг с места центра, после второго —
        /// «Точность низка».</summary>
        private void SolveSceneSetup()
        {
            var diagonal = sceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn;
            var result = ScreenSolver.SolveByTargets(sceneSetupAims, diagonal, sceneSetupActing);
            var placeName = SceneSetupPlaceName(sceneSetupPlace);
            journal?.Note("event", "решатель: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName
                + ", показов всего " + sceneSetupAims.Count.ToString(CultureInfo.InvariantCulture)
                + ", среднее " + (result.MeanResidualM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см, допуск " + (SceneCheckTolM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см → " + (result.Ok ? "сошёлся" : "не сошёлся")); // итог решателя (T110ad2, контракт «Явные причины»)
            SayDebug("Настройка сцены: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName
                + ", показов всего " + sceneSetupAims.Count.ToString(CultureInfo.InvariantCulture)
                + ", остаток " + result.MeanResidualM.ToString("0.000", CultureInfo.InvariantCulture)
                + " м, решатель " + (result.Ok ? "сошёлся" : "не сошёлся"));
            if (!result.Ok || result.Plane == null)
            {
                // «Отклонение N см» показывает число — среднюю ошибку последнего места (S113;
                // правка первого контура T110s2, T110y3b): решатель без экрана даёт NaN, тогда
                // показы места меряются по экрану, действовавшему в месте
                var deviationM = result.MeanResidualM;
                if ((double.IsNaN(deviationM) || double.IsInfinity(deviationM)) && sceneSetupActing is { } acting)
                {
                    var deviationSum = 0.0;
                    foreach (var aim in sceneSetupPassAims)
                    {
                        deviationSum += ScreenSolver.ResidualM(acting, aim);
                    }

                    deviationM = deviationSum / Math.Max(1, sceneSetupPassAims.Count);
                }

                // показы этого места не считаются (S113): показы прежних мест остаются
                sceneSetupAims.RemoveRange(sceneSetupAims.Count - sceneSetupPassAims.Count, sceneSetupPassAims.Count);
                sceneSetupPassAims.Clear();
                sceneSetupCenterSamples.Clear(); // показы места сброшены — пробы центра тоже (T110af3b)
                sceneSetupStage = SceneSetupStage.Retry;
                preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
                preGame.SetSceneSetupHint(SceneSetupHintRetry);
                preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
                preGame.SetSceneSetupPassLine(string.Empty);
                preGame.SetSceneSetupHold(0.0);
                preGame.SetSceneSetupResult(string.Empty);
                preGame.SetSceneSetupStatus("Кивните: показать точки ещё раз\nОтклонение "
                    + (double.IsNaN(deviationM) ? 0.0 : deviationM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
                return;
            }

            sceneSetupSolved = result.Plane;
            var mean = 0.0;
            foreach (var aim in sceneSetupPassAims)
            {
                mean += ScreenSolver.ResidualM(result.Plane, aim);
            }

            mean /= Math.Max(1, sceneSetupPassAims.Count);
            sceneSetupLastMeanM = mean;
            sceneSetupActing = result.Plane; // поправка внесена: новый экран действует дальше (S113)

            // центр настройки (S128, T110af3b; резерв T110af3c): среднее X и Z середины плеч
            // по принятым показам центра первого круга; если ни на одном принятом показе
            // плечи не читались — положение игрока на кадре момента решения (Contract «Окно»),
            // иначе центр остаётся не определён и шаг места ждал бы вечно
            if (sceneSetupRound == 1 && sceneSetupPlace == SceneSetupPlace.Center)
            {
                if (sceneSetupCenterSamples.Count > 0)
                {
                    var sumX = 0.0;
                    var sumZ = 0.0;
                    foreach (var sample in sceneSetupCenterSamples)
                    {
                        sumX += sample.X;
                        sumZ += sample.Z;
                    }

                    sceneSetupCenterX = sumX / sceneSetupCenterSamples.Count;
                    sceneSetupCenterZ = sumZ / sceneSetupCenterSamples.Count;
                    sceneSetupCenterSamples.Clear();
                }
                else if (SceneSetupPlayerPosition() is { } reserve)
                {
                    sceneSetupCenterX = reserve.X;
                    sceneSetupCenterZ = reserve.Z;
                }
            }

            SayDebug("Настройка сцены: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName + ", среднее смещение "
                + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
            if (sceneSetupPlace != SceneSetupPlace.Right)
            {
                // место не последнее в круге (S113, T110af3b): следующий шаг места,
                // порядок внутри круга — центр, лево, право
                BeginSceneSetupPlace(sceneSetupPlace == SceneSetupPlace.Center
                    ? SceneSetupPlace.Left
                    : SceneSetupPlace.Right);
                return;
            }

            // конец круга (S113, T110af3b): место Right, среднее смещение его показов
            // по решённому экрану против допуска
            if (mean <= SceneCheckTolM)
            {
                scene = scene.WithDiagonal(diagonal)
                    .WithScreen(result.Plane, DateTime.UtcNow)
                    .WithCheck(mean, DateTime.UtcNow);
                SaveScene();
                ShowSceneSetupDone("Сцена настроена",
                    "Среднее смещение "
                    + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
                return;
            }

            if (sceneSetupRound < SetupMaxRounds)
            {
                preGame.SetSceneSetupResult("Поправка внесена. Среднее смещение "
                    + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                    + " см. Пройдите круг ещё раз: центр, влево, вправо");
                sceneSetupPauseUntil = sceneSetupClock + SceneSetupPauseSec; // после паузы — Place(Center) второго круга
                return;
            }

            sceneSetupAccuracyLowOpenedAt = sceneSetupClock; // задержка кива без цели ведётся от открытия шага (S130, T110af3b)
            sceneSetupStage = SceneSetupStage.AccuracyLow;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
            preGame.SetSceneSetupHint(string.Empty); // поле содержания — только «Точность низка» и инструкция (S130, снимок T110af3c)
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult("Точность низка ("
                + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см)");
            preGame.SetSceneSetupStatus("Кивните: повторить настройку\nПокачайте головой: сохранить как есть");
        }


        /// <summary>Плоскость экрана и размер окна для расчёта курсора протокола (T111c):
        /// тик окна снимает значения на потоке окна, поток кадров читает снимок.</summary>
        private void SnapshotCapturePlane()
        {
            if (opts.Regress != "capture")
            {
                return;
            }

            capturePlane = GestureScreenPlane();
            captureWidth = shell.ActualWidth;
            captureHeight = shell.ActualHeight;
        }


        /// <summary>Кадр записи в трекер протокола (T111c, поток кадров ReplayPoseSource): кивок и
        /// покачивание — строка на каждый кадр с событием, курсор — строка раз в 0,5 секунды записи,
        /// пока рука указывает; каждый кадр с указывающей рукой идёт в буфер (секунда, азимут,
        /// угол, x, y пикселей). WPF из этого потока не трогается: пиксели по снимку плоскости.</summary>
        private void TrackCaptureGestures()
        {
            var inv = CultureInfo.InvariantCulture;
            var sec = ReplaySec();
            captureLastFrameTicks = DateTime.UtcNow.Ticks;
            var pose = NearestPoseForGestures(hold: false); // поток кадров записи, поле не трогает; поза первого человека кадра — тот же путь, что у жестов окна
            var frame = captureGestures.Update(sec, pose);
            string? nodLine = frame.Nod ? sec.ToString("0.00", inv) + " nod" : null;
            string? shakeLine = frame.Shake ? sec.ToString("0.00", inv) + " shake" : null;
            string? cursorLine = null;
            var sample = new CaptureCursorSample(sec, double.NaN, double.NaN, double.NaN, double.NaN);
            var hasSample = false;
            // T110h5: курсор честных метрик в долях окна (честными считаются только пары,
            // где обе точки внутри экрана); нет попадания луча в плоскость — NaN
            var uFrac = double.NaN;
            var vFrac = double.NaN;
            var plane = capturePlane;
            if (frame.Pointing.Hand != PointingHand.None && plane != null && captureWidth > 0 && captureHeight > 0)
            {
                // направление луча в градусах, как их считает трекер: азимут Atan2(vX, −vZ),
                // угол над горизонтом Atan2(vY, горизонтальная длина) по выданным плечу и запястью
                var v = frame.Pointing.Tip - frame.Pointing.Origin;
                var az = Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
                var el = Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
                var ray = new AimRay(frame.Pointing.Origin, v.Normalized());
                var hit = GestureMath.ToScreen(ray, plane, captureWidth, captureHeight);
                if (hit != null)
                {
                    uFrac = hit.Value.X / captureWidth;
                    vFrac = hit.Value.Y / captureHeight;
                    sample = new CaptureCursorSample(sec, az, el, hit.Value.X, hit.Value.Y);
                    hasSample = true;
                    if (captureCursorLastSec < 0 || sec - captureCursorLastSec >= 0.5)
                    {
                        captureCursorLastSec = sec;
                        cursorLine = sec.ToString("0.00", inv) + " cursor "
                            + hit.Value.X.ToString("0.0", inv) + " " + hit.Value.Y.ToString("0.0", inv) + " "
                            + az.ToString("0.0", inv) + " " + el.ToString("0.0", inv);
                    }
                }
            }

            // T110h5: кадр честных метрик — каждый кадр протокола, включая кадры без руки и без
            // попадания луча: по ним метрики восстанавливают сбросы наведения (пара не честная)
            var frameSample = new CursorFrameSample(sec, frame.Pointing.Hand, frame.Pointing.Directed,
                frame.Pointing.Origin, frame.Pointing.Tip,
                frame.Pointing.RawOrigin, frame.Pointing.RawTip, uFrac, vFrac);

            lock (captureSync)
            {
                if (nodLine != null)
                {
                    captureEvents.Add(nodLine);
                    captureNodSecs.Add(sec);
                }

                if (shakeLine != null)
                {
                    captureEvents.Add(shakeLine);
                    captureShakeSecs.Add(sec);
                }

                if (cursorLine != null)
                {
                    captureEvents.Add(cursorLine);
                }

                if (hasSample)
                {
                    captureCursorBuffer.Add(sample);
                }

                captureCursorFrames.Add(frameSample); // честные метрики курсора (T110h5)
            }
        }
    }
}
