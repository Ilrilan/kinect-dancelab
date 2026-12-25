// Features/SceneSetupFeature.cs — фича «настройка сцены»: полная настройка (шаги, места,
// показы, итог) и 3D-сцена (T111f5b). Вынос из MainWindow.SceneSetup.cs по шаблону выноса фичи
// (specs/player/trial-architecture.md, раздел «Фичи»): методы переехали слово в слово (подписи —
// только private→internal); зависимости — две узкие поверхности ISceneSetupView и
// ISceneSetupHost, журнал фича получает напрямую; правило приёма показов (SceneSetupShowAccept)
// передано конструктором — его инициализатор зовёт константу окна (T110ae2). Быстрая проверка
// и параметры сцены — отдельная фича SceneCheckFeature (T111f5b-SceneCheck): запись сцены
// настройка зовёт через узкую поверхность ISceneCheckActions. Вид реализует ISceneSetupView
// в частях PreGameChrome (SceneSetup, Scene, Navigation, PreGameChrome.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace PlayerTrial
{

    /// <summary>Фича «настройка сцены»: владеет ходом полной настройки (шаги, места, показы,
    /// «Точность низка», итог) и 3D-сценой; показывает результат через ISceneSetupView, члены
    /// окна вне области зовёт через ISceneSetupHost, запись сцены — через ISceneCheckActions
    /// фичи быстрой проверки.</summary>
    internal sealed class SceneSetupFeature : ISceneSetupActions, ISceneSetupDriverHost
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SessionJournal? journal;
        private readonly SceneSetupShowAccept sceneSetupAccept; // поле окна: инициализатор зовёт константы окна (T110ae2)
        private readonly ISceneCheckActions sceneCheck;         // фича быстрой проверки: запись сцены (T111f5b-SceneCheck)
        private readonly IPreGameFlow flow;                     // раковина событий до игры: часы подают Elapsed (T111f4d, часть b1)
        // === Поля области, переехавшие из MainWindow.cs: их читают и пишут только методы этой области. ===

        /// <summary>Часы быстрой проверки (S114, T110s3): ведут кадры трекера руки и удержания
        /// приёма — те же часы, что копят удержание.</summary>
        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        /// <summary>Момент входа игрока в зону места на часах настройки (S128, T110af3b);
        /// игрок вне зоны — null.</summary>
        private double? sceneSetupZoneSince;

        /// <summary>Текущее смещение игрока от центра настройки, м со знаком: плюс — в сторону
        /// левой руки игрока (S128, T110af3b); человека нет или центр не определён — NaN.</summary>
        private double sceneSetupPlayerOffsetM = double.NaN;

        /// <summary>До каких часов настройки шаг итога стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        private double sceneSetupDoneUntil = -1.0;

        /// <summary>Свой отслеживатель луча руки полной настройки: независим от часов слоя жестов.</summary>
        private readonly GestureTracker sceneSetupTracker = new GestureTracker();

        /// <summary>До каких часов настройки показывается «Принято» (S112, на глаз: 1,2 с).</summary>
        private double sceneSetupAcceptedUntil = -1.0;

        // Имена исходов решателя полной настройки (T111f4d, часть b2): решатель подаёт их в
        // TargetId события SceneSolved, условия строк шага Points их читают
        // (PreGameGuards.SceneSolved*), строка ведёт шаг к действию.
        internal const string SolvedRetry = "Retry";
        internal const string SolvedPlace = "Place";
        internal const string SolvedSaved = "Saved";
        internal const string SolvedSecondRound = "SecondRound";
        internal const string SolvedAccuracyLow = "AccuracyLow";

        internal SceneSetupFeature(ISceneSetupHost host, ISceneSetupView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneSetupAccept, ISceneCheckActions sceneCheck, IPreGameFlow flow)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.sceneSetupAccept = sceneSetupAccept;
            this.sceneCheck = sceneCheck;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): метод
        // остаётся internal, член поверхности ведёт к нему. ---
        bool ISceneSetupActions.SceneSetupActive => sceneSetupActive;

        void ISceneSetupActions.AbandonSceneSetup() => AbandonSceneSetup();

        // --- ISceneSetupDriverHost: узкая поверхность владельца для SceneSetupDriver (T111f8aj,
        // правило 9 шаблона выноса): каждая строка через существующие пересылки фичи ---
        Grid ISceneSetupDriverHost.Shell => shell;
        SceneSetupStage ISceneSetupDriverHost.Stage => sceneSetupStage;
        int ISceneSetupDriverHost.Point => sceneSetupPoint;
        List<ScreenAim> ISceneSetupDriverHost.PassAims => sceneSetupPassAims;
        SceneSetupPlace ISceneSetupDriverHost.Place => sceneSetupPlace;
        double ISceneSetupDriverHost.PauseUntil => sceneSetupPauseUntil;
        ReconstructedPose? ISceneSetupDriverHost.GestureDemoPose { set => gestureDemoPose = value; }
        int ISceneSetupDriverHost.MaxRounds => SetupMaxRounds;
        (double U, double V)[] ISceneSetupDriverHost.Targets => SceneSetupTargets;
        void ISceneSetupDriverHost.Step(double dt) => StepSceneSetup(dt);

        // --- Члены окна вне области — через ISceneSetupHost: перенесённый код остаётся слово в слово. ---
        private Stage stage => host.Stage;
        private PlayerSession? session => host.Session;
        private bool gesturesFrozen => host.GesturesFrozen;
        private SceneSettings scene { get => host.Scene; set => host.Scene = value; }
        private Grid shell => host.Shell;
        private ReconstructedPose? gestureDemoPose { get => host.GestureDemoPose; set => host.GestureDemoPose = value; }
        private void SayDebug(string line) => host.SayDebug(line);
        private void SolveSceneSetup() => host.SolveSceneSetup();
        private void SaveScene() => sceneCheck.SaveScene(); // запись сцены — владелец SceneCheckFeature (S110, T109s)
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        // --- Поля области, оставшиеся в окне (потребители вне области): строки окна, фича ходит через host. ---
        private bool sceneSetupActive { get => host.SceneSetupActive; set => host.SceneSetupActive = value; }
        private SceneSetupStage sceneSetupStage { get => host.SceneSetupStage; set => host.SceneSetupStage = value; }
        private double? sceneSetupDiagonal { get => host.SceneSetupDiagonal; set => host.SceneSetupDiagonal = value; }
        private List<ScreenAim> sceneSetupAims => host.SceneSetupAims;
        private List<ScreenAim> sceneSetupPassAims => host.SceneSetupPassAims;
        private int sceneSetupRound { get => host.SceneSetupRound; set => host.SceneSetupRound = value; }
        private SceneSetupPlace sceneSetupPlace { get => host.SceneSetupPlace; set => host.SceneSetupPlace = value; }
        private int sceneSetupPoint { get => host.SceneSetupPoint; set => host.SceneSetupPoint = value; }
        private ScreenPlane? sceneSetupActing { get => host.SceneSetupActing; set => host.SceneSetupActing = value; }
        private ScreenPlane? sceneSetupSolved { get => host.SceneSetupSolved; set => host.SceneSetupSolved = value; }
        private double sceneSetupLastMeanM { get => host.SceneSetupLastMeanM; set => host.SceneSetupLastMeanM = value; }
        private double sceneSetupLastDeviationM => host.SceneSetupLastDeviationM; // только чтение: пишет решатель (T111f4d, часть b2)
        private double sceneSetupCenterX { get => host.SceneSetupCenterX; set => host.SceneSetupCenterX = value; }
        private double sceneSetupCenterZ { get => host.SceneSetupCenterZ; set => host.SceneSetupCenterZ = value; }
        private List<(double X, double Z)> sceneSetupCenterSamples => host.SceneSetupCenterSamples;
        private bool sceneSetupZoneAsked { get => host.SceneSetupZoneAsked; set => host.SceneSetupZoneAsked = value; }
        private double sceneSetupAccuracyLowOpenedAt { get => host.SceneSetupAccuracyLowOpenedAt; set => host.SceneSetupAccuracyLowOpenedAt = value; }
        private double sceneSetupPauseUntil { get => host.SceneSetupPauseUntil; set => host.SceneSetupPauseUntil = value; }
        private double sceneSetupClock { get => host.SceneSetupClock; set => host.SceneSetupClock = value; }

        // --- Общие константы области — строки окна, фича читает через host. ---
        private (double U, double V)[] SceneSetupTargets => host.SceneSetupTargets;
        private double SetupPlaceSettleSec => host.SetupPlaceSettleSec;
        private int SetupMaxRounds => host.SetupMaxRounds;
        private double AccuracyLowNodDelaySec => host.AccuracyLowNodDelaySec;
        private double SceneSetupDoneSec => host.SceneSetupDoneSec;
        private double SceneSetupPauseSec => host.SceneSetupPauseSec;
        private string SceneSetupHintDiagonal => host.SceneSetupHintDiagonal;
        private string SceneSetupHintReady => host.SceneSetupHintReady;
        private string SceneSetupHintRetry => host.SceneSetupHintRetry;

        // === Методы области настройки сцены: перенесены из MainWindow.SceneSetup.cs слово в слово (T111f5b). ===
        /// <summary>Полная настройка открыта с шага диагонали (S112, T109t2): прежняя ступень
        /// сцены или 65 подсвечена, цели — ступени и «Дальше ›»; выход без сохранения — «‹ Назад».
        /// Строка состояния зовёт ответить головой (S121, T110b); Show идёт до неё, иначе
        /// строку состояния сбросит перестройка экрана.</summary>
        internal void StartSceneSetup()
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
        internal void OpenScene3d()
        {
            preGame.SetScene(scene);
            preGame.Show(PreGameScreen.Scene3d);
        }

        /// <summary>«Дальше ›» шага диагонали (S112, T109t2): выбранная ступень или ступень
        /// текущей сцены, иначе 65; подсказка встать на своё место.</summary>
        internal void GoSceneSetupNext()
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
        internal double StepOfCurrentSceneDiagonal()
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
        internal void GoSceneSetupReady()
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
        internal void BeginSceneSetupPoints()
        {
            sceneSetupStage = SceneSetupStage.Points;
            sceneSetupPoint = 0;
            sceneSetupZoneAsked = false;
            sceneSetupAccept.Reset();
            sceneSetupPauseUntil = -1.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
            preGame.SetSceneSetupHint(SceneSetupTexts.SceneSetupHintPoints);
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
        internal void BeginSceneSetupPlace(SceneSetupPlace place)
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
        internal void StepSceneSetupPlace()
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
                flow.Emit(CommandKind.Elapsed, null); // выдержка места истекла: шаг ведёт действие строки (T111f4d, часть b1)
            }
        }

        /// <summary>Подсказка шага места (S128, T110af3b): заголовок — куда сместиться; вторая
        /// строка — «Стойте на месте» в зоне, иначе «Осталось N см» (N округлён вверх до пяти
        /// сантиметров); человека нет — остаётся вся дистанция места.</summary>
        internal void UpdateSceneSetupPlaceHint(double? offsetM)
        {
            preGame.SetSceneSetupPlaceHint(
                SceneSetupPlaceTitle(),
                offsetM is { } o && SceneSetupZoneEnter(o)
                    ? SceneSetupTexts.SceneSetupPlaceStay
                    : SceneSetupPlaceRemainingText(SceneSetupPlaceRemainingM(offsetM)));
        }

        /// <summary>Подсветка точки, счётчик и строка круга (S112, T110s2; строка круга T110af3b).</summary>
        internal void UpdateSceneSetupUi()
        {
            preGame.SetSceneSetupPoint(sceneSetupPoint);
            preGame.SetSceneSetupCounter(sceneSetupPoint + 1, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(SceneSetupPassLine());
            preGame.SetSceneSetupStatus("Точка " + (sceneSetupPoint + 1).ToString(CultureInfo.InvariantCulture)
                + " из " + SceneSetupTargets.Length.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>«Повторить показ» (S113, T110s2): решатель не сошёлся — показы этого места
        /// уже сброшены, место идёт заново с первой точки; действующий экран прежний.</summary>
        internal void RestartSceneSetupShow()
        {
            if (!sceneSetupActive || sceneSetupStage != SceneSetupStage.Retry)
            {
                return;
            }

            SayDebug("Настройка сцены: показы места " + SceneSetupPlaceName(sceneSetupPlace)
                + ", круг " + sceneSetupRound.ToString(CultureInfo.InvariantCulture) + " заново");
            BeginSceneSetupPoints();
        }

        /// <summary>Строка круга над точками (S113, T110af3b): «Круг 1 из 2 · центр».
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPassLine() => SceneSetupTexts.PassLine(sceneSetupRound, SetupMaxRounds, sceneSetupPlace);

        /// <summary>Имя места круга для строк и журнала (T110af3b): центр, лево, право.
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPlaceName(SceneSetupPlace place) => SceneSetupTexts.PlaceName(place);

        /// <summary>Заголовок шага места (S128, T110af3b). Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPlaceTitle() => SceneSetupTexts.PlaceTitle(sceneSetupPlace);

        /// <summary>Строка состояния возврата в зону на шаге показов (S128, T110af3b).
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupZoneReturnText() => SceneSetupTexts.ZoneReturnText(sceneSetupPlace);

        /// <summary>Положение игрока на кадре (S128, T110af3b): X и Z середины плеч и
        /// горизонтальный единичный вектор «влево» (от правого плеча к левому); человека нет
        /// или плечи не читаются — null.</summary>
        internal (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition()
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
        internal double? SceneSetupPlayerOffset()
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
        /// дальше разности сдвига и гистерезиса. Тело — в SceneSetupZoneRule (T111f8aj).</summary>
        internal bool SceneSetupZoneEnter(double offsetM) => SceneSetupZoneRule.Enter(sceneSetupPlace, offsetM);

        /// <summary>Игрок в зоне места с гистерезисом на шаге показов (S128, T110af3b): показы
        /// принимаются, пока игрок не вышел из зоны больше чем на SetupPlaceHysteresisM.
        /// Тело — в SceneSetupZoneRule (T111f8aj).</summary>
        internal bool SceneSetupZoneAccept(double offsetM) => SceneSetupZoneRule.Accept(sceneSetupPlace, offsetM);

        /// <summary>Сколько метров до зоны места осталось (S128, T110af3b); человека нет —
        /// вся дистанция места (для центра — его зона). Тело — в SceneSetupZoneRule (T111f8aj).</summary>
        internal double SceneSetupPlaceRemainingM(double? offsetM) => SceneSetupZoneRule.RemainingM(sceneSetupPlace, offsetM);

        /// <summary>Вторая строка шага места (S128, T110af3b): «Осталось N см», N округлён
        /// вверх до пяти сантиметров. Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPlaceRemainingText(double remainingM) => SceneSetupTexts.PlaceRemainingText(remainingM);

        /// <summary>Прошла ли задержка кива без выбранной кнопки на шаге «Точность низка»
        /// (S130, T110af3b): от открытия шага прошло не меньше AccuracyLowNodDelaySec.</summary>
        internal bool SceneSetupAccuracyLowNodAllowed()
        {
            return !double.IsNaN(sceneSetupAccuracyLowOpenedAt)
                && sceneSetupClock - sceneSetupAccuracyLowOpenedAt >= AccuracyLowNodDelaySec;
        }

        /// <summary>«Повторить настройку» при низкой точности (S113, T110s2): все показы
        /// сбрасываются, настройка сначала — шаг готовности, диагональ остаётся выбранной.</summary>
        internal void RestartSceneSetup()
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
        internal void KeepSceneSetupAsIs()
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
        internal void ShowSceneSetupDone(string hint, string result)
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
        internal void StepSceneSetup(double dt)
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
                flow.Emit(CommandKind.Elapsed, null); // итог простоял SceneSetupDoneSec: шаг ведёт действие строки (T111f4d, часть b1)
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
                // второй круг с шага места центра (S113, T110af3b); пока пауза идёт, тик
                // ничего не подаёт, конец паузы подаёт Elapsed — шаг ведёт действие строки
                // (T111f4d, часть b1)
                if (SceneSetupPauseOver())
                {
                    flow.Emit(CommandKind.Elapsed, null);
                }

                return;
            }

            StepSceneSetupPoints();
        }

        /// <summary>Пауза круга назначена и часы настройки дошли до её конца (T111f4d,
        /// часть b1): условие строки Elapsed шага Points и предикат действия
        /// SceneSetup.SecondRound читают одни данные.</summary>
        internal bool SceneSetupPauseOver()
        {
            return sceneSetupPauseUntil > 0.0 && sceneSetupClock >= sceneSetupPauseUntil;
        }

        /// <summary>Действие строки Elapsed шага Points, цель Place второго круга (T111f4d,
        /// часть b1): событие подаётся каждым тиком, пока действие не отработало, поэтому
        /// проверка конца паузы повторяется.</summary>
        internal void StartSecondRound()
        {
            if (!SceneSetupPauseOver())
            {
                return;
            }

            sceneSetupPauseUntil = -1.0;
            sceneSetupRound++;
            BeginSceneSetupPlace(SceneSetupPlace.Center);
        }

        // --- Шаги после исхода решателя (T111f4d, часть b2): решатель подаёт SceneSolved
        // с исходом, действия строк шага Points зовут эти методы — тексты и значения те же,
        // что решатель писал прежде. ---

        /// <summary>Шаг повтора после неудачи решателя (S113, T110s2): стадия Retry,
        /// подсказка, счётчик с нуля, пустые строки полосы и хода, статус с отклонением
        /// последнего не сошедшегося решателя (sceneSetupLastDeviationM).</summary>
        internal void BeginSceneSetupRetry()
        {
            sceneSetupStage = SceneSetupStage.Retry;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
            preGame.SetSceneSetupHint(SceneSetupHintRetry);
            preGame.SetSceneSetupCounter(0, SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus("Кивните: показать точки ещё раз\nОтклонение "
                + (double.IsNaN(sceneSetupLastDeviationM) ? 0.0 : sceneSetupLastDeviationM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }

        /// <summary>Шаг места следующего места круга (S113, T110af3b): порядок внутри
        /// круга — центр, лево, право.</summary>
        internal void BeginNextSceneSetupPlace()
        {
            BeginSceneSetupPlace(sceneSetupPlace == SceneSetupPlace.Center
                ? SceneSetupPlace.Left
                : SceneSetupPlace.Right);
        }

        /// <summary>Шаг итога после сохранения сцены (S126, T110ac): «Сцена настроена»
        /// со средним смещением последнего круга (sceneSetupLastMeanM).</summary>
        internal void ShowSceneSetupSolved()
        {
            ShowSceneSetupDone("Сцена настроена",
                "Среднее смещение "
                + (sceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }

        /// <summary>Пауза круга (S113, T110af3b): строка результата «Поправка внесена…»
        /// и конец паузы на часах настройки; после паузы — место центра второго круга.</summary>
        internal void StartRoundPause()
        {
            preGame.SetSceneSetupResult("Поправка внесена. Среднее смещение "
                + (sceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см. Пройдите круг ещё раз: центр, влево, вправо");
            sceneSetupPauseUntil = sceneSetupClock + SceneSetupPauseSec; // после паузы — Place(Center) второго круга
        }

        /// <summary>Шаг «Точность низка» после последнего круга вне допуска (S130,
        /// T110af3b): задержка кива ведётся от открытия шага, поле содержания — только
        /// «Точность низка» и инструкция.</summary>
        internal void BeginSceneSetupAccuracyLow()
        {
            sceneSetupAccuracyLowOpenedAt = sceneSetupClock; // задержка кива без цели ведётся от открытия шага (S130, T110af3b)
            sceneSetupStage = SceneSetupStage.AccuracyLow;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
            preGame.SetSceneSetupHint(string.Empty); // поле содержания — только «Точность низка» и инструкция (S130, снимок T110af3c)
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult("Точность низка ("
                + (sceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см)");
            preGame.SetSceneSetupStatus("Кивните: повторить настройку\nПокачайте головой: сохранить как есть");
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
        internal void FinishSceneSetup()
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
        internal void AbandonSceneSetup()
        {
            sceneSetupActive = false;
            sceneSetupPauseUntil = -1.0;
            sceneSetupDoneUntil = -1.0; // шага итога нет (S126, T110ac)
            sceneSetupAccept.Reset();
        }

        /// <summary>3D сцена (S118, T109t2): живых людей из кадра холст получает на каждом тике,
        /// пока экран показан; сцена (телевизор, сенсоры, пол, игрок) уже стоит через RebuildScene3d.</summary>
        internal void UpdateScene3d()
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
