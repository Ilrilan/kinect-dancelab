// MainWindow.SceneCheck.cs — быстрая проверка сцены и параметры сцены.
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

        /// <summary>
        /// Ритуал калибрует сцену (specs/player/trial-scene.md, S111, T109s): направление корпуса и
        /// точка игрока из стойки, пол — из плоскости пола сенсора в кадре, если она есть; запись в
        /// файл сцены этого запуска. В профиль по-прежнему пишутся только мерки.
        /// </summary>
        private void CalibrateSceneFromRitual(SceneInfo? frameScene)
        {
            var updated = scene;
            var changed = false;
            if (!double.IsNaN(ritualFacingRad) && ritualRootPos is { } start)
            {
                updated = updated.WithFacing(ritualFacingRad * 180.0 / Math.PI, start);
                changed = true;
            }

            var plane = frameScene?.FloorPlane;
            if (plane is { Length: 4 })
            {
                try
                {
                    var measuredFloor = DanceLab.Core.Scene.FloorGeometry.FromPlane(plane[0], plane[1], plane[2], plane[3]);
                    preGame.SetMeasuredSensorHeight(measuredFloor.SensorHeightM); // измеренная для «рядом» на параметрах (S133)
                    // внесённая высота есть — высота пола сцены равна внесённой, наклон и крен от сенсора (S133)
                    updated = updated.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(measuredFloor, scene.SensorHeightManualM));
                    changed = true;
                }
                catch (ArgumentException)
                {
                    // вырожденная плоскость пола: высоту и наклоны не пишем
                }
            }

            if (!changed)
            {
                return;
            }

            scene = updated;
            SaveScene();
        }


        /// <summary>Пишет сцену в файл этого запуска (S110, T109s): прежняя версия сохраняется,
        /// новая становится текущей; неудача — строка в отладке, окно продолжает работать.</summary>
        private void SaveScene()
        {
            if (scenePath.Length == 0)
            {
                return;
            }

            try
            {
                var previous = SceneStore.Load(scenePath);
                var versions = new List<SceneSettings>(previous.Versions) { previous.Current };
                SceneStore.Save(scenePath, new SceneStoreState(scene, versions));
                preGame.SetScene(scene); // экран «Параметры сцены» показывает свежую сцену (S117, T109t1)
                journal?.Note("event", "сцена сохранена: версия " + versions.Count.ToString(CultureInfo.InvariantCulture)
                    + ", экран " + (scene.Screen != null ? "записан" : "не записан")); // сохранение сцены (T110ad2)
            }
            catch (Exception ex)
            {
                SayDebug("Сцена не сохранена (" + scenePath + "): " + ex.Message);
            }
        }


        /// <summary>«Сохранить» на параметрах сцены (S117, T109t1; S133): выбранная ступень диагонали
        /// и/или выбранная высота сенсора пишутся в сцену и в хранилище; ничего не выбрано — кнопка
        /// ничего не меняет. Внесённая высота становится высотой пола сцены (наклон и крен от
        /// сенсора); «по сенсору» возвращает полу измеренную высоту под камерой.</summary>
        private void ApplySceneParamsSave()
        {
            var changed = false;
            if (preGame.SelectedDiagonalStep is { } diagonal)
            {
                scene = scene.WithDiagonal(diagonal);
                changed = true;
            }

            if (preGame.SelectedSensorHeightStep.HasValue || preGame.SelectedSensorHeightBySensor)
            {
                var manual = preGame.SelectedSensorHeightStep;
                preGame.SetMeasuredSensorHeight(measuredFloorHeightM); // измеренная для показа «рядом» (S133)
                var measuredFloor = scene.Floor;
                scene = scene.WithSensorHeightManual(manual);
                if (measuredFloor is { } floor)
                {
                    scene = scene.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(floor, manual));
                    if (!manual.HasValue && !double.IsNaN(measuredFloorHeightM))
                    {
                        // «по сенсору»: полу возвращается измеренная высота, наклон и крен прежние
                        scene = scene.WithFloor(new FloorInfo(measuredFloorHeightM, floor.PitchDeg, floor.RollDeg));
                    }
                }

                changed = true;
            }

            if (!changed)
            {
                return;
            }

            SaveScene();
        }


        /// <summary>Известная сцена для снимка «Параметров сцены» (trial-scene S119, T109t1):
        /// демо-экран 65 дюймов из GestureDemo.Scene, пол 1,2 метра, ритуал дал направление 0 и
        /// точку (0; 0,95; 0), проверка 0,05 метра.</summary>
        private static SceneSettings DemoSceneParams()
        {
            var utc = DateTime.UtcNow;
            return SceneSettings.Empty
                .WithScreen(GestureDemo.Scene, utc)
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                .WithCheck(0.05, utc);
        }


        /// <summary>
        /// Быстрая проверка сцены открывается после входа с пройденным ритуалом (S114) и после
        /// обучения (T110d: прежде для профиля без пройденного обучения она не показывалась
        /// никогда). Экран сцены есть: проверка трёх точек (specs/player/trial-scene.md, S114,
        /// T109s). Экрана нет: проверка не идёт — предложение «Настроить сцену»/«Позже» с ответом
        /// головой (S114, S121, T110b). Если после входа открылось обучение, ни то ни другое его
        /// не перебивает. Без сенсорной сессии ни проверка, ни предложение не открываются (S114:
        /// проверка после ритуала, а ритуал есть только с сенсором; без сенсора нет и ожидания
        /// начальной позы, S105): EnterAs из регрессий и входа без сенсора ничего не открывает.
        /// </summary>
        private void OpenSceneCheckAfterLogin()
        {
            if (session == null || preGame.CurrentScreen != PreGameScreen.Menu)
            {
                return;
            }

            if (scene.Screen == null)
            {
                // Экрана сцены нет (S114, T110b): не оставлять игрока в меню — предложение настройки
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                return;
            }

            StartSceneCheck();
        }


        /// <summary>Запуск быстрой проверки (S114, T109s): игрок стоит в точке ритуала, игра
        /// подсвечивает первую точку и ждёт показ остановленной рукой; «Позже» пропускает.</summary>
        private void StartSceneCheck()
        {
            preGame.SetSceneCheckNoScreen(false); // обычная проверка точками, не предложение (T110b)
            preGame.SetSceneCheckOverTolerance(false); // обычная проверка, не результат выше допуска (T110s3)
            sceneCheckActive = true;
            sceneCheckIndex = 0;
            sceneCheckClock = 0.0;
            sceneCheckTracker.Reset();
            sceneCheckAccept.Reset();
            preGame.SetSceneCheckHold(0.0);
            Array.Clear(sceneCheckErrors, 0, sceneCheckErrors.Length);
            preGame.Show(PreGameScreen.SceneCheck);
            UpdateSceneCheckUi();
        }


        /// <summary>
        /// Тик быстрой проверки (specs/player/trial-scene.md, S114, T110s3): курсор жеста на этом
        /// экране спрятан, руку читает трекер проверки из кадра жестов. Приём показа — тот же
        /// механизм, что на шаге показов полной настройки (T110s2): удержание копится, пока луч
        /// остановлен (Pointing.Still), время удержания из настроек (S125, T110ac, T110ae2), сброс при
        /// дрейфе точки остановки больше SceneSetupHoldDriftDeg; вокруг точки растёт кольцо заполнения.
        /// Кружок стоит на макете в долях SceneCheckPoints; образец — положение кружка в системе
        /// координат курсора (u = x/ширина площади, v = 1 − y/высота). Ошибка точки —
        /// ScreenSolver.ResidualM по экрану, которым играл бы курсор (GestureScreenPlane()).
        /// После третьей точки средняя ошибка решает (FinishSceneCheck).
        /// </summary>
        private void StepSceneCheck(double dt)
        {
            if (sceneCheckDoneUntil > 0.0)
            {
                // итог проверки простаивает на экране с результатом (S126, T110ac):
                // часы проверки идут, по достижении срока меню открывается само
                sceneCheckClock += dt;
                if (sceneCheckClock >= sceneCheckDoneUntil)
                {
                    journal?.Reason("часы: итог проверки"); // автоуход итога не от ввода (T110ad4)
                    sceneCheckDoneUntil = -1.0;
                    preGame.Show(PreGameScreen.Menu);
                }

                return;
            }

            if (gesturesFrozen || !sceneCheckActive || preGame.CurrentScreen != PreGameScreen.SceneCheck)
            {
                return;
            }

            journal?.Reason("часы: быстрая проверка"); // шаги проверки ведут часы (T110ad2, таблица контракта)
            var mock = preGame.SceneCheckViewRect();
            if (mock.IsEmpty || mock.Width <= 0 || mock.Height <= 0)
            {
                return; // макет ещё не размечен: кадры не идут, удержание не копится
            }

            sceneCheckClock += dt;
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneCheckTracker.Update(sceneCheckClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillTip - pointing.StillOrigin).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);
            var accepted = sceneCheckAccept.Feed(sceneCheckClock, still, stopDir);
            preGame.SetSceneCheckHold(sceneCheckAccept.Progress); // кольцо заполнения (S114, T110s3)
            if (!accepted)
            {
                return;
            }

            // образец: кружок на макете в долях SceneCheckPoints, в системе координат курсора
            // (та же площадь, в которой ходит курсор жеста, S114, T110s3)
            var (targetU, targetV) = SceneCheckPoints[sceneCheckIndex];
            var circleX = mock.Left + (targetU * mock.Width);
            var circleY = mock.Top + ((1.0 - targetV) * mock.Height);
            var aim = new ScreenAim(
                circleX / shell.ActualWidth,
                1.0 - (circleY / shell.ActualHeight),
                new AimRay(pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized()));
            var plane = GestureScreenPlane();
            sceneCheckErrors[sceneCheckIndex] = plane == null
                ? double.NaN
                : ScreenSolver.ResidualM(plane, aim);
            System.Media.SystemSounds.Asterisk.Play(); // сигнал приёма, как в полной настройке (T110s2)
            sceneCheckIndex++;
            if (sceneCheckIndex < SceneCheckPoints.Length)
            {
                UpdateSceneCheckUi();
                return;
            }

            FinishSceneCheck();
        }


        /// <summary>Итог быстрой проверки (S114, T110s3): средняя ошибка по ResidualM не больше
        /// SceneCheckTolM — сцена верна, результат пишется в файл сцены и открывается главное
        /// меню. Иначе — «точность ниже допуска», кнопки «Настроить сцену» и «Позже» с ответом
        /// головой (те же, что на варианте без экрана); запись проверки в файл не делается.</summary>
        private void FinishSceneCheck()
        {
            var mean = 0.0;
            foreach (var error in sceneCheckErrors)
            {
                mean += error;
            }

            mean /= sceneCheckErrors.Length;
            var passed = mean <= SceneCheckTolM;
            journal?.Note("event", "проверка: средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см → " + (passed ? "верна" : "неверна")); // итог быстрой проверки (T110ad2, контракт «Явные причины»)
            var result = "Средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см — "
                + (passed ? "сцена верна" : "точность ниже допуска");
            sceneCheckActive = false;
            if (passed)
            {
                preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
                scene = scene.WithCheck(mean, DateTime.UtcNow);
                SaveScene();
                sceneCheckDoneUntil = sceneCheckClock + SceneCheckDoneSec; // итог стоит с результатом, меню само (S126, T110ac)
                return;
            }

            // ошибка выше допуска (S114, T110s3): предложение полной настройки теми же
            // кнопками и ответом головой, что на варианте без экрана; перестройка экрана
            // стирает счётчик и результат — результат ставится следом
            preGame.SetSceneCheckOverTolerance(true);
            preGame.SetSceneCheck(0, SceneCheckPoints.Length, result);
        }


        /// <summary>«Позже» на быстрой проверке (S114, T109s): пропуск без записи, главное меню;
        /// состояние «ошибка выше допуска» сбрасывается (T110s3).</summary>
        private void SkipSceneCheck()
        {
            sceneCheckActive = false;
            preGame.SetSceneCheckOverTolerance(false);
            if (preGame.CurrentScreen == PreGameScreen.SceneCheck)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }


        /// <summary>Экран быстрой проверки: подсвеченная точка и счётчик «1 из 3» (S114, T109s).</summary>
        private void UpdateSceneCheckUi()
        {
            var (u, v) = SceneCheckPoints[sceneCheckIndex];
            preGame.SetSceneCheckPoint(u, v);
            preGame.SetSceneCheck(sceneCheckIndex + 1, SceneCheckPoints.Length, string.Empty);
        }
    }
}
