// Features/SceneSetupFeature.cs — фича «настройка сцены»: полная настройка (шаги, места,
// показы, итог) и 3D-сцена (T111f5b). Вынос из MainWindow.SceneSetup.cs по шаблону выноса фичи
// (specs/player/architecture.md, раздел «Фичи»): методы переехали слово в слово (подписи —
// только private→internal); зависимости — две узкие поверхности ISceneSetupView и
// ISceneSetupHost, журнал фича получает напрямую; правило приёма показов (SceneSetupShowAccept)
// передано конструктором — его инициализатор зовёт константу окна (T110ae2). Быстрая проверка
// и параметры сцены — отдельная фича SceneCheckFeature (T111f5b-SceneCheck): запись сцены
// настройка зовёт через узкую поверхность ISceneCheckActions. Вид реализует ISceneSetupView
// в частях PreGameChrome (SceneSetup, Scene, Navigation, PreGameChrome.cs). T111f8sl18: из
// фичи вынесены состояние хода (SceneSetupRoundState), шаг места (SceneSetupPlaceStep), шаг
// показов (SceneSetupPointsStep) и раунды с исходами решателя (SceneSetupRoundSteps);
// T111f8sl36: запуск и перезапуск шагов (SceneSetupStartSteps), тик-диспетчер
// (SceneSetupTickRouter), конец и выход (SceneSetupFinishExit) и живой кадр 3D-сцены
// (Scene3dUserFeed); внутренняя поверхность фичи прежняя — методы ведут к вынесенным типам.
// T112s-b12-a: этап и шаг вида пишет единственный метод EnterStep(имя шага), целевой шаг
// приходит из ребра таблицы (поле To строки). T112s-b12-b: то же для событий часов и
// решателя — второй круг, сохранение как есть, повтор, следующее место, итоги, «Точность
// низка»; писатель передан шагу места и раундам конструктором.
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

namespace DanceLab.Player
{

    /// <summary>Фича «настройка сцены»: владеет ходом полной настройки (шаги, места, показы,
    /// «Точность низка», итог) и 3D-сценой; показывает результат через ISceneSetupView, члены
    /// окна вне области зовёт через ISceneSetupHost, запись сцены — через ISceneCheckActions
    /// фичи быстрой проверки.</summary>
    internal sealed class SceneSetupFeature : ISceneSetupActions, ISceneSetupDriverHost
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame; // T112s-b12-a: вид для писателя этапа EnterStep
        // === Поля области, переехавшие из MainWindow.cs: их читают и пишут только методы этой области. ===

        /// <summary>Трекер руки быстрой проверки (S114, T110s3): тот же GestureTracker, что на
        /// шаге показов полной настройки (T110s2); даёт признак остановки и точку остановки.</summary>
        /// <summary>Свой отслеживатель луча руки полной настройки: независим от часов слоя жестов.</summary>
        private readonly GestureTracker sceneSetupTracker = new GestureTracker();

        // Части области, вынесенные типами (T111f8sl18): состояние хода (круг, пауза, итог,
        // «Принято», выдержка зоны, смещение игрока), шаг места, шаг показов точек, раунды
        // и исходы решателя. Внутренняя поверхность фичи прежняя.
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep placeStep;
        private readonly SceneSetupPointsStep pointsStep;
        private readonly SceneSetupRoundSteps roundSteps;
        private readonly SceneSetupStartSteps startSteps;   // T111f8sl36: запуск и перезапуск шагов
        private readonly SceneSetupTickRouter tickRouter;   // T111f8sl36: тик-диспетчер
        private readonly SceneSetupFinishExit finishExit;   // T111f8sl36: конец и выход
        private readonly Scene3dUserFeed scene3dFeed;       // T111f8sl36: живой кадр 3D-сцены

        // Имена исходов решателя полной настройки (T111f4d, часть b2): решатель подаёт их в
        // TargetId события SceneSolved, условия строк шага Points их читают
        // (PreGameGuards.SceneSolved*), строка ведёт шаг к действию.
        internal const string SolvedRetry = "Retry";
        internal const string SolvedPlace = "Place";
        internal const string SolvedSaved = "Saved";
        internal const string SolvedSecondRound = "SecondRound";
        internal const string SolvedAccuracyLow = "AccuracyLow";

        internal SceneSetupFeature(ISceneSetupHost host, ISceneSetupView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneSetupAccept, ISceneCheckActions sceneCheck, IPreGameFlow flow, IClock? clock = null)
        {
            this.host = host;
            this.preGame = preGame;
            roundState = new SceneSetupRoundState(host);
            placeStep = new SceneSetupPlaceStep(host, preGame, journal, sceneSetupAccept, flow, roundState, EnterStep);
            pointsStep = new SceneSetupPointsStep(host, preGame, journal, sceneSetupAccept, sceneSetupTracker, roundState);
            roundSteps = new SceneSetupRoundSteps(host, preGame, roundState, placeStep, sceneCheck, EnterStep);
            roundSteps.Clock = clock ?? SystemClock.Instance; // шаги раунда живут на часах окна (T112s-a9)
            startSteps = new SceneSetupStartSteps(host, preGame, sceneSetupAccept, sceneSetupTracker, roundState, pointsStep, EnterStep);
            tickRouter = new SceneSetupTickRouter(host, preGame, journal, flow, roundState, placeStep, pointsStep);
            finishExit = new SceneSetupFinishExit(host, preGame, sceneSetupAccept, roundState);
            scene3dFeed = new Scene3dUserFeed(host, preGame);
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): метод
        // остаётся internal, член поверхности ведёт к нему. ---
        bool ISceneSetupActions.SceneSetupActive => sceneSetupActive;

        void ISceneSetupActions.AbandonSceneSetup() => AbandonSceneSetup();

        // --- ISceneSetupDriverHost: узкая поверхность владельца для SceneSetupDriver (T111f8aj,
        // правило 9 шаблона выноса): каждая строка через существующие пересылки фичи ---
        double ISceneSetupDriverHost.ShellWidth => host.ShellWidth;
        double ISceneSetupDriverHost.ShellHeight => host.ShellHeight;
        void ISceneSetupDriverHost.UpdateShellLayout() => host.UpdateShellLayout();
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
        private SceneSettings scene { get => host.Scene; set => host.Scene = value; }
        private ReconstructedPose? gestureDemoPose { get => host.GestureDemoPose; set => host.GestureDemoPose = value; }
        private ReconstructedPose? NearestPoseForGestures() => host.NearestPoseForGestures();
        // --- Поля области, оставшиеся в окне (потребители вне области): строки окна, фича ходит через host. ---
        private bool sceneSetupActive { get => host.SceneSetupActive; set => host.SceneSetupActive = value; }
        private SceneSetupStage sceneSetupStage => host.SceneSetupStage; // только чтение: этап пишет писатель EnterStep (T112s-b12-b, по ревью)
        private List<ScreenAim> sceneSetupAims => host.SceneSetupAims;
        private List<ScreenAim> sceneSetupPassAims => host.SceneSetupPassAims;
        private int sceneSetupRound { get => host.SceneSetupRound; set => host.SceneSetupRound = value; }
        private SceneSetupPlace sceneSetupPlace { get => host.SceneSetupPlace; set => host.SceneSetupPlace = value; }
        private int sceneSetupPoint { get => host.SceneSetupPoint; set => host.SceneSetupPoint = value; }
        private double sceneSetupLastDeviationM => host.SceneSetupLastDeviationM; // только чтение: пишет решатель (T111f4d, часть b2)
        private double sceneSetupCenterX { get => host.SceneSetupCenterX; set => host.SceneSetupCenterX = value; }
        private double sceneSetupCenterZ { get => host.SceneSetupCenterZ; set => host.SceneSetupCenterZ = value; }
        private List<(double X, double Z)> sceneSetupCenterSamples => host.SceneSetupCenterSamples;
        private double sceneSetupPauseUntil { get => host.SceneSetupPauseUntil; set => host.SceneSetupPauseUntil = value; }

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

        /// <summary>Единственный писатель этапа и шага вида (T112s-b12-a): принимает имя шага
        /// из PreGameSteps.SceneSetupSteps, присваивает host.SceneSetupStage и вызывает
        /// preGame.SetSceneSetupStep. Имена шага, SceneSetupStage и SceneSetupStep совпадают
        /// попарно и по порядку, разбор по имени; страж:
        /// SceneSetupFeatureTests.SceneSetupStepNames_MatchTableStepsInOrder.</summary>
        internal void EnterStep(string step)
        {
            host.SceneSetupStage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);
            preGame.SetSceneSetupStep((SceneSetupStep)Enum.Parse(typeof(SceneSetupStep), step));
        }

        // === Методы области настройки сцены: перенесены из MainWindow.SceneSetup.cs слово в слово (T111f5b). ===
        /// <summary>Полная настройка открыта с шага диагонали (S112, T109t2): прежняя ступень
        /// сцены или 65 подсвечена, цели — ступени и «Дальше ›»; выход без сохранения — «‹ Назад».
        /// Целевой шаг приходит из ребра таблицы (T112s-b12-a).
        /// Строка состояния зовёт ответить головой (S121, T110b); Show идёт до неё, иначе
        /// строку состояния сбросит перестройка экрана.</summary>
        internal void StartSceneSetup(string step) => startSteps.StartSceneSetup(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>«3D сцена» главного меню (S116, T109t2): экран строится по свежей сцене.</summary>
        internal void OpenScene3d() => startSteps.OpenScene3d(); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>«Дальше ›» шага диагонали (S112, T109t2): выбранная ступень или ступень
        /// текущей сцены, иначе 65; подсказка встать на своё место. Целевой шаг — из ребра
        /// таблицы (T112s-b12-a).</summary>
        internal void GoSceneSetupNext(string step) => startSteps.GoSceneSetupNext(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>Ступень, совпадающая с внесённой диагональю сцены; не совпала — 65 (S112).
        /// Тело — в SceneSetupDiagonal (T111f8sl2).</summary>
        internal double StepOfCurrentSceneDiagonal() => SceneSetupDiagonal.StepOf(scene.DiagonalIn);

        /// <summary>«Готов» шага готовности (S112, T110s2): игрок встал на своё место; начинаются
        /// показы центра первого круга по пяти точкам. Целевой шаг — из ребра таблицы
        /// (T112s-b12-a). Экран, действовавший в первом месте, — сохранённый экран сцены,
        /// иначе экран по предположению (S120).</summary>
        internal void GoSceneSetupReady(string step) => startSteps.GoSceneSetupReady(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>Начало показов места с первой точки (S112, T110s2; место T110af3b):
        /// подсветка, счётчик, приём показа с начала; шаг экрана — показы. Целевой шаг —
        /// из ребра таблицы (T112s-b12-a).</summary>
        internal void BeginSceneSetupPoints(string step) => startSteps.BeginSceneSetupPoints(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>Начало шага места (S128, T110af3b): игра требует сместиться в зону места;
        /// выдержка зоны с нуля, приём показа сброшен, подсказка места ставится по текущему
        /// кадру. Кивок и покачивание на шаге ничего не делают (S121, в PreGameChrome уже так).
        /// Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginSceneSetupPlace(SceneSetupPlace place, string step) => placeStep.BeginSceneSetupPlace(place, step); // тело — в SceneSetupPlaceStep (T111f8sl18)

        /// <summary>Тик шага места (S128, T110af3b): смещение игрока от центра считается по
        /// кадру; в зоне время выдержки копится, вне зоны и без человека — сбрасывается;
        /// подсказка места обновляется каждый тик. Непрерывные SetupPlaceSettleSec в зоне —
        /// заметка журнала и показы точек этого места с первой точки.</summary>
        internal void StepSceneSetupPlace() => placeStep.StepSceneSetupPlace(); // тело — в SceneSetupPlaceStep (T111f8sl18)

        /// <summary>Подсказка шага места (S128, T110af3b): заголовок — куда сместиться; вторая
        /// строка — «Стойте на месте» в зоне, иначе «Осталось N см» (N округлён вверх до пяти
        /// сантиметров); человека нет — остаётся вся дистанция места. Тело — в
        /// SceneSetupPlaceHint (T111f8sl2).</summary>
        internal void UpdateSceneSetupPlaceHint(double? offsetM) => placeStep.UpdateSceneSetupPlaceHint(offsetM); // тело — в SceneSetupPlaceStep (T111f8sl18)

        /// <summary>Подсветка точки, счётчик и строка круга (S112, T110s2; строка круга T110af3b).</summary>
        internal void UpdateSceneSetupUi() => pointsStep.UpdateSceneSetupUi(); // тело — в SceneSetupPointsStep (T111f8sl18)

        /// <summary>«Повторить показ» (S113, T110s2): решатель не сошёлся — показы этого места
        /// уже сброшены, место идёт заново с первой точки; целевой шаг — из ребра таблицы
        /// (T112s-b12-a); действующий экран прежний.</summary>
        internal void RestartSceneSetupShow(string step) => startSteps.RestartSceneSetupShow(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>Строка круга над точками (S113, T110af3b): «Круг 1 из 2 · центр».
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPassLine() => SceneSetupTexts.PassLine(sceneSetupRound, SetupMaxRounds, sceneSetupPlace);

        /// <summary>Имя места круга для строк и журнала (T110af3b): центр, лево, право.
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupPlaceName(SceneSetupPlace place) => SceneSetupTexts.PlaceName(place);

        /// <summary>Строка состояния возврата в зону на шаге показов (S128, T110af3b).
        /// Тело — в SceneSetupTexts (T111f8aj).</summary>
        internal string SceneSetupZoneReturnText() => SceneSetupTexts.ZoneReturnText(sceneSetupPlace);

        /// <summary>Положение игрока на кадре (S128, T110af3b). Тело — в SceneSetupPoseMath
        /// (T111f8sl2).</summary>
        internal (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition()
            => SceneSetupPoseMath.PlayerPosition(gestureDemoPose ?? NearestPoseForGestures());

        /// <summary>Смещение игрока от центра настройки (S128, T110af3b). Тело — в
        /// SceneSetupPoseMath (T111f8sl2).</summary>
        internal double? SceneSetupPlayerOffset()
            => SceneSetupPoseMath.PlayerOffset(gestureDemoPose ?? NearestPoseForGestures(),
                sceneSetupCenterX, sceneSetupCenterZ);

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
        internal bool SceneSetupAccuracyLowNodAllowed() => roundState.SceneSetupAccuracyLowNodAllowed(); // тело — в SceneSetupRoundState (T111f8sl18)

        /// <summary>«Повторить настройку» при низкой точности (S113, T110s2): все показы
        /// сбрасываются, настройка сначала — шаг готовности, диагональ остаётся выбранной;
        /// целевой шаг — из ребра таблицы (T112s-b12-a).</summary>
        internal void RestartSceneSetup(string step) => startSteps.RestartSceneSetup(step); // тело — в SceneSetupStartSteps (T111f8sl36)

        /// <summary>«Сохранить как есть» при низкой точности (S113, T110s2): последний экран и
        /// последнее среднее смещение пишутся в сцену, показывается шаг итога (S126, T110ac).
        /// Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void KeepSceneSetupAsIs(string step) => roundSteps.KeepSceneSetupAsIs(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Шаг итога настройки (S126, T110ac): экран настройки остаётся с итогом,
        /// в полосе кнопка «Готов»; меню открывается по кивку, голосу или кнопке, а без них
        /// само через SceneSetupDoneSec. Сначала EnterStep — писатель зовёт SetSceneSetupStep,
        /// тот перестраивает экран и ставит кнопку, иначе перестройка сотрёт тексты (как в
        /// StartSceneSetup). Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void ShowSceneSetupDone(string step, string hint, string result) => roundSteps.ShowSceneSetupDone(step, hint, result); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Тик полной настройки (S112, S113, T110s2; место T110af3b): шаг места, приём
        /// показов и пауза между кругами; на шагах диагонали и готовности делать нечего.</summary>
        internal void StepSceneSetup(double dt) => tickRouter.StepSceneSetup(dt); // тело — в SceneSetupTickRouter (T111f8sl36)

        /// <summary>Пауза круга назначена и часы настройки дошли до её конца (T111f4d,
        /// часть b1): условие строки Elapsed шага Points и предикат действия
        /// SceneSetup.SecondRound читают одни данные.</summary>
        internal bool SceneSetupPauseOver() => roundState.SceneSetupPauseOver(); // тело — в SceneSetupRoundState (T111f8sl18)

        /// <summary>Действие строки Elapsed шага Points, цель Place второго круга (T111f4d,
        /// часть b1): событие подаётся каждым тиком, пока действие не отработало, поэтому
        /// проверка конца паузы повторяется. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void StartSecondRound(string step) => roundSteps.StartSecondRound(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

        // --- Шаги после исхода решателя (T111f4d, часть b2): решатель подаёт SceneSolved
        // с исходом, действия строк шага Points зовут эти методы — тексты и значения те же,
        // что решатель писал прежде. ---

        /// <summary>Шаг повтора после неудачи решателя (S113, T110s2): стадия Retry,
        /// подсказка, счётчик с нуля, пустые строки полосы и хода, статус с отклонением
        /// последнего не сошедшегося решателя (sceneSetupLastDeviationM). Целевой шаг —
        /// из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginSceneSetupRetry(string step) => roundSteps.BeginSceneSetupRetry(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Шаг места следующего места круга (S113, T110af3b): порядок внутри
        /// круга — центр, лево, право. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginNextSceneSetupPlace(string step) => roundSteps.BeginNextSceneSetupPlace(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Шаг итога после сохранения сцены (S126, T110ac): «Сцена настроена»
        /// со средним смещением последнего круга (sceneSetupLastMeanM). Целевой шаг —
        /// из ребра таблицы (T112s-b12-b).</summary>
        internal void ShowSceneSetupSolved(string step) => roundSteps.ShowSceneSetupSolved(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Пауза круга (S113, T110af3b): строка результата «Поправка внесена…»
        /// и конец паузы на часах настройки; после паузы — место центра второго круга.</summary>
        internal void StartRoundPause() => roundSteps.StartRoundPause(); // тело — в SceneSetupRoundSteps (T111f8sl18)

        /// <summary>Шаг «Точность низка» после последнего круга вне допуска (S130,
        /// T110af3b): задержка кива ведётся от открытия шага, поле содержания — только
        /// «Точность низка» и инструкция. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginSceneSetupAccuracyLow(string step) => roundSteps.BeginSceneSetupAccuracyLow(step); // тело — в SceneSetupRoundSteps (T111f8sl18)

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
        internal void StepSceneSetupPoints() => pointsStep.StepSceneSetupPoints(); // тело — в SceneSetupPointsStep (T111f8sl18)

        /// <summary>Полная настройка закончена (успех или выход): экран закрывается, главное меню.</summary>
        internal void FinishSceneSetup() => finishExit.FinishSceneSetup(); // тело — в SceneSetupFinishExit (T111f8sl36)

        /// <summary>Выход с полной настройки без сохранения (T109t3): флаг вниз, приём показа
        /// и пауза сброшены. Ничего не решает и в меню не ведёт — ведёт тот, кто зовёт
        /// (кнопка «‹ Главное» шапки; покачивание внутри настройки с T110ac ничего не выключает,
        /// S124).</summary>
        internal void AbandonSceneSetup() => finishExit.AbandonSceneSetup(); // тело — в SceneSetupFinishExit (T111f8sl36)

        /// <summary>3D сцена (S118, T109t2): живых людей из кадра холст получает на каждом тике,
        /// пока экран показан; сцена (телевизор, сенсоры, пол, игрок) уже стоит через RebuildScene3d.</summary>
        internal void UpdateScene3d() => scene3dFeed.UpdateScene3d(); // тело — в Scene3dUserFeed (T111f8sl36)

    }
}
