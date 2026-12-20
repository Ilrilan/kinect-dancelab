// MainWindow.SceneSetup.cs — настройка сцены: шаги, места, показы.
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

        /// <summary>Полная настройка открыта с шага диагонали (S112, T109t2): прежняя ступень
        /// сцены или 65 подсвечена, цели — ступени и «Дальше ›»; выход без сохранения — «‹ Назад».
        /// Строка состояния зовёт ответить головой (S121, T110b); Show идёт до неё, иначе
        /// строку состояния сбросит перестройка экрана.</summary>
        private void StartSceneSetup()
        {
            sceneSetupActive = true;
            sceneSetupStage = SceneSetupStage.Diagonal;
            sceneSetupDiagonal = null;
            preGame.ResetSetupDiagonal(); // по умолчанию — ступень текущей сцены, не выбор прошлых входов
            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupRound = 1;
            sceneSetupPlace = SceneSetupPlace.Center;
            sceneSetupCenterX = double.NaN;
            sceneSetupCenterZ = double.NaN;
            sceneSetupCenterSamples.Clear();
            sceneSetupZoneSince = null;
            sceneSetupZoneAsked = false;
            sceneSetupAccuracyLowOpenedAt = double.NaN;
            sceneSetupPoint = 0;
            sceneSetupActing = null;
            sceneSetupSolved = null;
            sceneSetupLastMeanM = double.NaN;
            sceneSetupPauseUntil = -1.0;
            sceneSetupDoneUntil = -1.0; // шага итога ещё нет (S126, T110ac)
            sceneSetupAccept.Reset();
            sceneSetupAcceptedUntil = -1.0;
            // T110i2: новый заход настройки — трекер луча с нуля: унаследованная остановка
            // (Still) приняла бы первый показ, пока луч ещё едет к новой позе
            sceneSetupTracker.Reset();
            sceneSetupClock = 0.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Diagonal);
            preGame.SetSceneSetupHint(SceneSetupHintDiagonal);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.Show(PreGameScreen.SceneSetup);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Дальше ›»");
        }


        /// <summary>«3D сцена» главного меню (S116, T109t2): экран строится по свежей сцене.</summary>
        private void OpenScene3d()
        {
            preGame.SetScene(scene);
            preGame.Show(PreGameScreen.Scene3d);
        }


        /// <summary>«Дальше ›» шага диагонали (S112, T109t2): выбранная ступень или ступень
        /// текущей сцены, иначе 65; подсказка встать на своё место.</summary>
        private void GoSceneSetupNext()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Diagonal)
            {
                return;
            }

            sceneSetupDiagonal = preGame.SelectedSetupDiagonalStep
                ?? StepOfCurrentSceneDiagonal();
            sceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }


        /// <summary>Ступень, совпадающая с внесённой диагональю сцены; не совпала — 65 (S112).</summary>
        private double StepOfCurrentSceneDiagonal()
        {
            foreach (var step in new[] { 43.0, 50.0, 55.0, 65.0 })
            {
                if (Math.Abs(scene.DiagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return SceneSettings.DefaultDiagonalIn;
        }


        /// <summary>«Готов» шага готовности (S112, T110s2): игрок встал на своё место; начинаются
        /// показы центра первого круга по пяти точкам. Экран, действовавший в первом месте, —
        /// сохранённый экран сцены, иначе экран по предположению (S120).</summary>
        private void GoSceneSetupReady()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Ready)
            {
                return;
            }

            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupRound = 1;
            sceneSetupPlace = SceneSetupPlace.Center;
            sceneSetupCenterX = double.NaN; // центр измеряется заново по показам центра (S128, T110af3b)
            sceneSetupCenterZ = double.NaN;
            sceneSetupCenterSamples.Clear();
            sceneSetupZoneSince = null;
            sceneSetupZoneAsked = false;
            sceneSetupActing = scene.Screen ?? scene.AssumedScreen();
            BeginSceneSetupPoints();
        }


        /// <summary>Начало показов места с первой точки (S112, T110s2; место T110af3b):
        /// подсветка, счётчик, приём показа с начала; шаг экрана — показы.</summary>
        private void BeginSceneSetupPoints()
        {
            sceneSetupStage = SceneSetupStage.Points;
            sceneSetupPoint = 0;
            sceneSetupZoneAsked = false;
            sceneSetupAccept.Reset();
            sceneSetupPauseUntil = -1.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
            preGame.SetSceneSetupHint(SceneSetupHintPoints);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            UpdateSceneSetupUi();
            SayDebug("Настройка сцены: шаг показы, круг "
                + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupPlaceName(sceneSetupPlace));
        }


        /// <summary>Начало шага места (S128, T110af3b): игра требует сместиться в зону места;
        /// выдержка зоны с нуля, приём показа сброшен, подсказка места ставится по текущему
        /// кадру. Кивок и покачивание на шаге ничего не делают (S121, в PreGameChrome уже так).</summary>
        private void BeginSceneSetupPlace(SceneSetupPlace place)
        {
            sceneSetupPlace = place;
            sceneSetupStage = SceneSetupStage.Place;
            sceneSetupPoint = 0;
            sceneSetupZoneSince = null;
            sceneSetupZoneAsked = false;
            sceneSetupAccept.Reset();
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
            preGame.SetSceneSetupPassLine(SceneSetupPassLine());
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus(string.Empty); // подсказку места ведёт панель поля содержания
            UpdateSceneSetupPlaceHint(SceneSetupPlayerOffset());
            SayDebug("Настройка сцены: шаг места, круг "
                + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupPlaceName(sceneSetupPlace));
        }


        /// <summary>Тик шага места (S128, T110af3b): смещение игрока от центра считается по
        /// кадру; в зоне время выдержки копится, вне зоны и без человека — сбрасывается;
        /// подсказка места обновляется каждый тик. Непрерывные SetupPlaceSettleSec в зоне —
        /// заметка журнала и показы точек этого места с первой точки.</summary>
        private void StepSceneSetupPlace()
        {
            var offset = SceneSetupPlayerOffset();
            sceneSetupPlayerOffsetM = offset ?? double.NaN;
            if (offset is { } inZoneOffset && SceneSetupZoneEnter(inZoneOffset))
            {
                sceneSetupZoneSince ??= sceneSetupClock; // вошёл в зону: выдержка пошла
            }
            else
            {
                sceneSetupZoneSince = null; // вне зоны или человека нет — выдержка с начала
            }

            UpdateSceneSetupPlaceHint(offset);
            if (sceneSetupZoneSince is { } since && sceneSetupClock - since >= SetupPlaceSettleSec)
            {
                journal?.Note("event", "место: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                    + ", " + SceneSetupPlaceName(sceneSetupPlace)
                    + ", игрок в зоне, смещение "
                    + offset!.Value.ToString("0.00", CultureInfo.InvariantCulture) + " м"); // зона выдержана (T110af3b, контракт «Явные причины»)
                BeginSceneSetupPoints();
            }
        }


        /// <summary>Подсказка шага места (S128, T110af3b): заголовок — куда сместиться; вторая
        /// строка — «Стойте на месте» в зоне, иначе «Осталось N см» (N округлён вверх до пяти
        /// сантиметров); человека нет — остаётся вся дистанция места.</summary>
        private void UpdateSceneSetupPlaceHint(double? offsetM)
        {
            preGame.SetSceneSetupPlaceHint(
                SceneSetupPlaceTitle(),
                offsetM is { } o && SceneSetupZoneEnter(o)
                    ? SceneSetupPlaceStay
                    : SceneSetupPlaceRemainingText(SceneSetupPlaceRemainingM(offsetM)));
        }


        /// <summary>Подсветка точки, счётчик и строка круга (S112, T110s2; строка круга T110af3b).</summary>
        private void UpdateSceneSetupUi()
        {
            preGame.SetSceneSetupPoint(sceneSetupPoint);
            preGame.SetSceneSetupCounter(sceneSetupPoint + 1, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(SceneSetupPassLine());
            preGame.SetSceneSetupStatus("Точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture)
                + " из " + SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture));
        }


        /// <summary>«Повторить показ» (S113, T110s2): решатель не сошёлся — показы этого места
        /// уже сброшены, место идёт заново с первой точки; действующий экран прежний.</summary>
        private void RestartSceneSetupShow()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Retry)
            {
                return;
            }

            SayDebug("Настройка сцены: показы места " + SceneSetupPlaceName(sceneSetupPlace)
                + ", круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture) + " заново");
            BeginSceneSetupPoints();
        }


        /// <summary>Строка круга над точками (S113, T110af3b): «Круг 1 из 2 · центр».</summary>
        private string SceneSetupPassLine()
        {
            return "Круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + " из " + SetupMaxRounds.ToString(CultureInfo.InvariantCulture)
                + " · " + SceneSetupPlaceName(sceneSetupPlace);
        }


        /// <summary>Имя места круга для строк и журнала (T110af3b): центр, лево, право.</summary>
        private string SceneSetupPlaceName(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => "лево",
                SceneSetupPlace.Right => "право",
                _ => "центр",
            };
        }


        /// <summary>Заголовок шага места (S128, T110af3b).</summary>
        private string SceneSetupPlaceTitle()
        {
            return sceneSetupPlace switch
            {
                SceneSetupPlace.Left => SceneSetupPlaceTitleLeft,
                SceneSetupPlace.Right => SceneSetupPlaceTitleRight,
                _ => SceneSetupPlaceTitleCenter,
            };
        }


        /// <summary>Строка состояния возврата в зону на шаге показов (S128, T110af3b).</summary>
        private string SceneSetupZoneReturnText()
        {
            return sceneSetupPlace switch
            {
                SceneSetupPlace.Left => SceneSetupZoneReturnLeft,
                SceneSetupPlace.Right => SceneSetupZoneReturnRight,
                _ => SceneSetupZoneReturnCenter,
            };
        }


        /// <summary>Положение игрока на кадре (S128, T110af3b): X и Z середины плеч и
        /// горизонтальный единичный вектор «влево» (от правого плеча к левому); человека нет
        /// или плечи не читаются — null.</summary>
        private (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition()
        {
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var left = pose?.Find("ShoulderLeft");
            var right = pose?.Find("ShoulderRight");
            if (left == null || right == null
                || left.Origin == JointOrigin.Invalid || right.Origin == JointOrigin.Invalid)
            {
                return null;
            }

            var dx = left.X - right.X;
            var dz = left.Z - right.Z;
            var len = Math.Sqrt((dx * dx) + (dz * dz));
            if (len < 1e-6)
            {
                return null; // плечи слились — направления нет
            }

            return (((left.X + right.X) / 2.0, (left.Z + right.Z) / 2.0, dx / len, dz / len));
        }


        /// <summary>Смещение игрока от центра настройки (S128, T110af3b): скалярное
        /// произведение (положение − центр) на вектор «влево»; плюс — в сторону левой руки
        /// игрока. Человека нет или центр ещё не определён — null.</summary>
        private double? SceneSetupPlayerOffset()
        {
            if (double.IsNaN(sceneSetupCenterX) || double.IsNaN(sceneSetupCenterZ))
            {
                return null;
            }

            if (SceneSetupPlayerPosition() is not { } player)
            {
                return null;
            }

            return ((player.X - sceneSetupCenterX) * player.LeftX)
                + ((player.Z - sceneSetupCenterZ) * player.LeftZ);
        }


        /// <summary>Игрок в зоне места на шаге места (S128, T110af3b): лево — смещение не
        /// меньше SetupPlaceShiftM, право — не больше минус SetupPlaceShiftM, центр — не
        /// дальше разности сдвига и гистерезиса.</summary>
        private bool SceneSetupZoneEnter(double offsetM)
        {
            return sceneSetupPlace switch
            {
                SceneSetupPlace.Left => offsetM >= SetupPlaceShiftM,
                SceneSetupPlace.Right => offsetM <= -SetupPlaceShiftM,
                _ => Math.Abs(offsetM) <= SetupPlaceShiftM - SetupPlaceHysteresisM,
            };
        }


        /// <summary>Игрок в зоне места с гистерезисом на шаге показов (S128, T110af3b): показы
        /// принимаются, пока игрок не вышел из зоны больше чем на SetupPlaceHysteresisM.</summary>
        private bool SceneSetupZoneAccept(double offsetM)
        {
            return sceneSetupPlace switch
            {
                SceneSetupPlace.Left => offsetM >= SetupPlaceShiftM - SetupPlaceHysteresisM,
                SceneSetupPlace.Right => offsetM <= -(SetupPlaceShiftM - SetupPlaceHysteresisM),
                _ => Math.Abs(offsetM) <= SetupPlaceShiftM,
            };
        }


        /// <summary>Сколько метров до зоны места осталось (S128, T110af3b); человека нет —
        /// вся дистанция места (для центра — его зона).</summary>
        private double SceneSetupPlaceRemainingM(double? offsetM)
        {
            if (offsetM is { } o)
            {
                return sceneSetupPlace switch
                {
                    SceneSetupPlace.Left => Math.Max(0.0, SetupPlaceShiftM - o),
                    SceneSetupPlace.Right => Math.Max(0.0, -SetupPlaceShiftM - o),
                    _ => Math.Max(0.0, Math.Abs(o) - (SetupPlaceShiftM - SetupPlaceHysteresisM)),
                };
            }

            return sceneSetupPlace == SceneSetupPlace.Center
                ? SetupPlaceShiftM - SetupPlaceHysteresisM
                : SetupPlaceShiftM;
        }


        /// <summary>Вторая строка шага места (S128, T110af3b): «Осталось N см», N округлён
        /// вверх до пяти сантиметров.</summary>
        private string SceneSetupPlaceRemainingText(double remainingM)
        {
            var cm = Math.Ceiling((remainingM * 100.0) / 5.0) * 5.0;
            return "Осталось " + cm.ToString("0", CultureInfo.InvariantCulture) + " см";
        }


        /// <summary>Прошла ли задержка кива без выбранной кнопки на шаге «Точность низка»
        /// (S130, T110af3b): от открытия шага прошло не меньше AccuracyLowNodDelaySec.</summary>
        private bool SceneSetupAccuracyLowNodAllowed()
        {
            return !double.IsNaN(sceneSetupAccuracyLowOpenedAt)
                && sceneSetupClock - sceneSetupAccuracyLowOpenedAt >= AccuracyLowNodDelaySec;
        }


        /// <summary>Проход показов места для снимка и регрессии (S113, T110s2; места T110af3c):
        /// точки SceneSetupTargets с текущей точки места, offsetXpx — горизонтальный сдвиг
        /// демо-луча в пикселях окна с чередованием знака по точкам внутри места (точки 1, 3, 5 —
        /// со сдвигом, точки 2, 4 — в другую сторону; ноль — все точки точные), shiftXM — сдвиг
        /// демо-человека в зону места (S128): тот же человек стоит в зоне и показывает.
        /// Остановка луча наступает через StillHoldSec 0,3 с
        /// после смены позы, приём — ещё через время удержания из настроек (S125, T110ac,
        /// T110ae2): 180 тиков (6 с) на точку покрывают запасом. UpdateGestures рядом с тиком
        /// настройки не зовётся: на шаге показов курсор спрятан.</summary>
        private void DriveSceneSetupPass(double offsetXpx, double shiftXM)
        {
            shell.UpdateLayout();
            for (var i = 0; i < SceneSetupTargets.Length
                && sceneSetupStage == SceneSetupStage.Points && sceneSetupPoint < SceneSetupTargets.Length; i++)
            {
                var pointBefore = sceneSetupPoint;
                var (targetU, targetV) = SceneSetupTargets[pointBefore];
                var aimsBefore = sceneSetupPassAims.Count;
                var pointOffsetPx = pointBefore % 2 == 0 ? offsetXpx : -offsetXpx; // точки 1, 3, 5 — со сдвигом, 2, 4 — в другую сторону
                gestureDemoPose = GestureDemo.PointAt(
                    (targetU * shell.ActualWidth) + pointOffsetPx,
                    (1.0 - targetV) * shell.ActualHeight,
                    shell.ActualWidth, shell.ActualHeight, shiftXM);
                for (var ticks = 0; ticks < 180 && sceneSetupPassAims.Count == aimsBefore; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                StepSceneSetup(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
            }
        }


        /// <summary>Демо-сдвиг в зону места (S128, T110af3c): лево 0,60 м в сторону левого
        /// плеча, право 0,60 м в сторону правого, центр 0 — на 0,20 м за порогом зоны
        /// SetupPlaceShiftM 0,40. «Влево» для игрока — положительный shiftXM: в демо-скелете
        /// суставы «Left» на положительном X, смещение считает вдоль вектора от правого плеча
        /// к левому (SceneSetupPlayerOffset).</summary>
        private double SceneSetupDemoShiftM(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => SetupPlaceShiftM + 0.20,
                SceneSetupPlace.Right => -(SetupPlaceShiftM + 0.20),
                _ => 0.0,
            };
        }


        /// <summary>Ожидание шага места для снимка и регрессии (S128, T110af3c): демо-человек
        /// встаёт в зону текущего места, 1,1 секунды тиков настройки (33 тика по 1/30 с) —
        /// непрерывные SetupPlaceSettleSec 1,0 в зоне открывают показы. Поза остаётся: показы
        /// места идут тем же сдвинутым человеком.</summary>
        private void DriveSceneSetupPlaceWait()
        {
            if (sceneSetupStage != SceneSetupStage.Place)
            {
                return;
            }

            gestureDemoPose = GestureDemo.PointAt(
                shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                shell.ActualWidth, shell.ActualHeight, SceneSetupDemoShiftM(sceneSetupPlace));
            for (var ticks = 0; ticks < 33 && sceneSetupStage == SceneSetupStage.Place; ticks++)
            {
                StepSceneSetup(1.0 / 30.0);
            }
        }


        /// <summary>Шесть мест двух кругов со смещением до шага «Точность низка» (T110y3b;
        /// места T110af3c): перед показами каждого места демо-человек в зоне этого места
        /// (S128), показы ±0,20 ширины экрана демо-сцены с чередованием знака по точкам
        /// внутри места, паузы кругов тикаются.</summary>
        private void DriveSceneSetupLowShot()
        {
            var shiftPx = 0.20 / GestureDemo.Scene.WidthM * shell.ActualWidth;
            for (var pass = 0; pass < SetupMaxRounds * 3; pass++)
            {
                DriveSceneSetupPlaceWait();
                DriveSceneSetupPass(shiftPx, SceneSetupDemoShiftM(sceneSetupPlace));
                for (var ticks = 0; ticks < 150 && sceneSetupPauseUntil > 0.0; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }
            }
        }


        /// <summary>«Повторить настройку» при низкой точности (S113, T110s2): все показы
        /// сбрасываются, настройка сначала — шаг готовности, диагональ остаётся выбранной.</summary>
        private void RestartSceneSetup()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.AccuracyLow)
            {
                return;
            }

            sceneSetupAims.Clear();
            sceneSetupPassAims.Clear();
            sceneSetupRound = 1;
            sceneSetupPlace = SceneSetupPlace.Center;
            sceneSetupCenterX = double.NaN;
            sceneSetupCenterZ = double.NaN;
            sceneSetupCenterSamples.Clear();
            sceneSetupZoneSince = null;
            sceneSetupZoneAsked = false;
            sceneSetupAccuracyLowOpenedAt = double.NaN;
            sceneSetupActing = null;
            sceneSetupSolved = null;
            sceneSetupLastMeanM = double.NaN;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            sceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }


        /// <summary>«Сохранить как есть» при низкой точности (S113, T110s2): последний экран и
        /// последнее среднее смещение пишутся в сцену, показывается шаг итога (S126, T110ac).</summary>
        private void KeepSceneSetupAsIs()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.AccuracyLow || sceneSetupSolved == null)
            {
                return;
            }

            scene = scene.WithDiagonal(sceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn)
                .WithScreen(sceneSetupSolved, DateTime.UtcNow)
                .WithCheck(sceneSetupLastMeanM, DateTime.UtcNow);
            SaveScene();
            ShowSceneSetupDone("Сцена сохранена как есть",
                "Среднее смещение "
                + (sceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }


        /// <summary>Шаг итога настройки (S126, T110ac): экран настройки остаётся с итогом,
        /// в полосе кнопка «Готов»; меню открывается по кивку, голосу или кнопке, а без них
        /// само через SceneSetupDoneSec. Сначала SetSceneSetupStep — он перестраивает экран
        /// и ставит кнопку, иначе перестройка сотрёт тексты (как в StartSceneSetup).</summary>
        private void ShowSceneSetupDone(string hint, string result)
        {
            sceneSetupStage = SceneSetupStage.Done;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done);
            preGame.SetSceneSetupHint(hint);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(result);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов»");
            sceneSetupDoneUntil = sceneSetupClock + SceneSetupDoneSec;
        }


        /// <summary>Тик полной настройки (S112, S113, T110s2; место T110af3b): шаг места, приём
        /// показов и пауза между кругами; на шагах диагонали и готовности делать нечего.</summary>
        private void StepSceneSetup(double dt)
        {
            if (gesturesFrozen || !sceneSetupActive || stage != Stage.PreGame
                || preGame.CurrentScreen != PreGameScreen.SceneSetup)
            {
                return;
            }

            sceneSetupClock += dt;
            if (sceneSetupAcceptedUntil > 0 && sceneSetupClock > sceneSetupAcceptedUntil
                && preGame.SceneSetupResultText == "Принято")
            {
                preGame.SetSceneSetupResult(string.Empty); // «Принято» гаснет (S112)
                sceneSetupAcceptedUntil = -1.0;
            }

            if (sceneSetupStage == SceneSetupStage.Done && sceneSetupClock >= sceneSetupDoneUntil)
            {
                journal?.Reason("часы: итог настройки"); // автоуход итога не от ввода (T110ad4)
                FinishSceneSetup(); // итог простоял SceneSetupDoneSec — меню открывается само (S126, T110ac)
                return;
            }

            if (sceneSetupStage == SceneSetupStage.Place)
            {
                StepSceneSetupPlace(); // шаг места (S128, T110af3b): зона, выдержка, подсказка
                return;
            }

            if (sceneSetupStage != SceneSetupStage.Points)
            {
                return;
            }

            if (sceneSetupPauseUntil > 0.0)
            {
                // «Поправка внесена…» держится SceneSetupPauseSec на часах настройки, затем
                // второй круг с шага места центра (S113, T110af3b)
                if (sceneSetupClock >= sceneSetupPauseUntil)
                {
                    sceneSetupPauseUntil = -1.0;
                    sceneSetupRound++;
                    BeginSceneSetupPlace(SceneSetupPlace.Center);
                }

                return;
            }

            StepSceneSetupPoints();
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
        private void StepSceneSetupPoints()
        {
            var pose = gestureDemoPose ?? NearestPoseForGestures();
            var frame = sceneSetupTracker.Update(sceneSetupClock, pose);
            var pointing = frame.Pointing;
            var still = pointing.Hand != PointingHand.None && pointing.Still;
            var stopDir = still
                ? (pointing.StillTip - pointing.StillOrigin).Normalized()
                : new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0);

            // Зона места (S128, T110af3b): первое место — центр первого круга — без зоны,
            // игрок стоит, где показывал; остальные места принимают показы только в зоне
            var offset = SceneSetupPlayerOffset();
            sceneSetupPlayerOffsetM = offset ?? double.NaN;
            if (!(sceneSetupRound == 1 && sceneSetupPlace == SceneSetupPlace.Center))
            {
                if (offset is { } inZoneOffset && SceneSetupZoneAccept(inZoneOffset))
                {
                    if (sceneSetupZoneAsked)
                    {
                        sceneSetupZoneAsked = false;
                        UpdateSceneSetupUi(); // вернулся в зону: строка состояния снова «Точка N из 5»
                    }
                }
                else
                {
                    sceneSetupZoneAsked = true;
                    sceneSetupAccept.Reset(); // приём не кормится, удержание после возвращения с начала (S128)
                    preGame.SetSceneSetupHold(0.0); // кольцо удержания нулевое
                    preGame.SetSceneSetupStatus(SceneSetupZoneReturnText());
                    return;
                }
            }

            var accepted = sceneSetupAccept.Feed(sceneSetupClock, still, stopDir);
            preGame.SetSceneSetupHold(sceneSetupAccept.Progress); // кольцо заполнения (S112)
            if (!accepted)
            {
                return;
            }

            var (u, v) = SceneSetupTargets[sceneSetupPoint];
            var aim = new ScreenAim(u, v, new AimRay(
                pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized()));
            sceneSetupAims.Add(aim);
            sceneSetupPassAims.Add(aim);
            // центр настройки (S128, T110af3b): середина плеч кадра принятого показа центра первого круга
            if (sceneSetupRound == 1 && sceneSetupPlace == SceneSetupPlace.Center
                && SceneSetupPlayerPosition() is { } player)
            {
                sceneSetupCenterSamples.Add((player.X, player.Z));
            }

            var tip = pointing.StillTip - pointing.StillOrigin;
            var az = Math.Atan2(tip.X, -tip.Z) * 180.0 / Math.PI;
            var el = Math.Atan2(tip.Y, Math.Sqrt((tip.X * tip.X) + (tip.Z * tip.Z))) * 180.0 / Math.PI;
            SayDebug("Настройка сцены: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupPlaceName(sceneSetupPlace)
                + ", точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture) + " из "
                + SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture) + " принята, направление "
                + az.ToString("0.0", CultureInfo.InvariantCulture) + " " + el.ToString("0.0", CultureInfo.InvariantCulture)
                + " градусов");
            var offsetM = sceneSetupActing is { } actingPlane ? ScreenSolver.ResidualM(actingPlane, aim) : double.NaN;
            journal?.Note("event", "точка принята: круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupPlaceName(sceneSetupPlace)
                + ", точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture)
                + ", луч " + az.ToString("0.0", CultureInfo.InvariantCulture) + "° "
                + el.ToString("0.0", CultureInfo.InvariantCulture) + "°, смещение "
                + (double.IsNaN(offsetM) ? "нет" : (offsetM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см")); // приём точки (T110ad2, контракт «Явные причины»)
            preGame.SetSceneSetupResult("Принято");
            sceneSetupAcceptedUntil = sceneSetupClock + 1.2;
            System.Media.SystemSounds.Asterisk.Play();
            sceneSetupPoint++;
            if (sceneSetupPoint < SceneSetupTargets.Length)
            {
                UpdateSceneSetupUi();
                return;
            }

            SolveSceneSetup();
        }


        /// <summary>Полная настройка закончена (успех или выход): экран закрывается, главное меню.</summary>
        private void FinishSceneSetup()
        {
            sceneSetupActive = false;
            sceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            if (preGame.CurrentScreen == PreGameScreen.SceneSetup)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }


        /// <summary>Выход с полной настройки без сохранения (T109t3): флаг вниз, приём показа
        /// и пауза сброшены. Ничего не решает и в меню не ведёт — ведёт тот, кто зовёт
        /// (кнопка «‹ Главное» шапки; покачивание внутри настройки с T110ac ничего не выключает,
        /// S124).</summary>
        private void AbandonSceneSetup()
        {
            sceneSetupActive = false;
            sceneSetupPauseUntil = -1.0;
            sceneSetupDoneUntil = -1.0; // шага итога нет (S126, T110ac)
            sceneSetupAccept.Reset();
        }


        /// <summary>3D сцена (S118, T109t2): живых людей из кадра холст получает на каждом тике,
        /// пока экран показан; сцена (телевизор, сенсоры, пол, игрок) уже стоит через RebuildScene3d.</summary>
        private void UpdateScene3d()
        {
            if (stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Scene3d)
            {
                return;
            }

            var s = session;
            var users = new List<(int id, ReconstructedPose pose)>();
            var frame = s?.Latest;
            if (s != null && frame != null)
            {
                foreach (var u in frame.Users)
                {
                    if (s.TryGetUser(u.Id, out var pose, out _))
                    {
                        users.Add((u.Id, pose));
                    }
                }
            }

            preGame.Scene3dCanvas.TrackerId = s?.TrackerId ?? Topology.Kinect;
            preGame.Scene3dCanvas.SetUsers(users);
        }
    }
}
