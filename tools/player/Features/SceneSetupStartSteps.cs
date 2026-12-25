// Features/SceneSetupStartSteps.cs — запуск и перезапуск шагов полной настройки (T111f8sl36):
// вход в настройку с шага диагонали, «3D сцена», «Дальше ›» диагонали, «Готов» готовности,
// начало показов с первой точки, повтор показов на шаге Retry и «Повторить настройку» при
// низкой точности (S112, S113, S116, T109t2, T110s2, T110af3b). Вынесено из
// Features/SceneSetupFeature.cs слово в слово: host-backed поля — напрямую через
// ISceneSetupHost, состояние хода — через SceneSetupRoundState; приём показа и трекер луча
// переданы конструктором (те же экземпляры, что у фичи и шага показов: их сброс ведут запуск,
// повторы и выходы), подсветка точки и счётчик — через SceneSetupPointsStep.

using System.Globalization;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Запуск и перезапуск шагов полной настройки (S112, S113): диагональ,
    /// готовность, показы, повтор; вид показывает результат через ISceneSetupView.</summary>
    internal sealed class SceneSetupStartSteps
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SceneSetupShowAccept sceneSetupAccept;
        private readonly GestureTracker sceneSetupTracker;
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPointsStep pointsStep;

        /// <summary>Часть окно отдаёт в конструкторе: приём показа и трекер луча — те же
        /// экземпляры, что у фичи и шага показов.</summary>
        internal SceneSetupStartSteps(ISceneSetupHost host, ISceneSetupView preGame,
            SceneSetupShowAccept sceneSetupAccept, GestureTracker sceneSetupTracker,
            SceneSetupRoundState roundState, SceneSetupPointsStep pointsStep)
        {
            this.host = host;
            this.preGame = preGame;
            this.sceneSetupAccept = sceneSetupAccept;
            this.sceneSetupTracker = sceneSetupTracker;
            this.roundState = roundState;
            this.pointsStep = pointsStep;
        }

        /// <summary>Полная настройка открыта с шага диагонали (S112, T109t2): прежняя ступень
        /// сцены или 65 подсвечена, цели — ступени и «Дальше ›»; выход без сохранения — «‹ Назад».
        /// Строка состояния зовёт ответить головой (S121, T110b); Show идёт до неё, иначе
        /// строку состояния сбросит перестройка экрана.</summary>
        internal void StartSceneSetup()
        {
            host.SceneSetupActive = true;
            host.SceneSetupStage = SceneSetupStage.Diagonal;
            host.SceneSetupDiagonal = null;
            preGame.ResetSetupDiagonal(); // по умолчанию — ступень текущей сцены, не выбор прошлых входов
            roundState.ResetProgress(); // показы пусты, первый круг с центра, центр измеряется заново (T111f8sl18)
            host.SceneSetupAccuracyLowOpenedAt = double.NaN;
            host.SceneSetupPoint = 0;
            host.SceneSetupActing = null;
            host.SceneSetupSolved = null;
            host.SceneSetupLastMeanM = double.NaN;
            host.SceneSetupPauseUntil = -1.0;
            roundState.SceneSetupDoneUntil = -1.0; // шага итога ещё нет (S126, T110ac)
            sceneSetupAccept.Reset();
            roundState.SceneSetupAcceptedUntil = -1.0;
            // T110i2: новый заход настройки — трекер луча с нуля: унаследованная остановка
            // (Still) приняла бы первый показ, пока луч ещё едет к новой позе
            sceneSetupTracker.Reset();
            host.SceneSetupClock = 0.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Diagonal);
            preGame.SetSceneSetupHint(host.SceneSetupHintDiagonal);
            preGame.SetSceneSetupCounter(0, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.Show(PreGameScreen.SceneSetup);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Дальше ›»");
        }

        /// <summary>«3D сцена» главного меню (S116, T109t2): экран строится по свежей сцене.</summary>
        internal void OpenScene3d()
        {
            preGame.SetScene(host.Scene);
            preGame.Show(PreGameScreen.Scene3d);
        }

        /// <summary>«Дальше ›» шага диагонали (S112, T109t2): выбранная ступень или ступень
        /// текущей сцены, иначе 65; подсказка встать на своё место.</summary>
        internal void GoSceneSetupNext()
        {
            if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.Diagonal)
            {
                return;
            }

            host.SceneSetupDiagonal = preGame.SelectedSetupDiagonalStep
                ?? SceneSetupDiagonal.StepOf(host.Scene.DiagonalIn);
            host.SceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(host.SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }

        /// <summary>«Готов» шага готовности (S112, T110s2): игрок встал на своё место; начинаются
        /// показы центра первого круга по пяти точкам. Экран, действовавший в первом месте, —
        /// сохранённый экран сцены, иначе экран по предположению (S120).</summary>
        internal void GoSceneSetupReady()
        {
            if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.Ready)
            {
                return;
            }

            roundState.ResetProgress(); // показы пусты, центр измеряется заново по показам центра (S128, T110af3b; T111f8sl18)
            host.SceneSetupActing = host.Scene.Screen ?? host.Scene.AssumedScreen();
            BeginSceneSetupPoints();
        }

        /// <summary>Начало показов места с первой точки (S112, T110s2; место T110af3b):
        /// подсветка, счётчик, приём показа с начала; шаг экрана — показы.</summary>
        internal void BeginSceneSetupPoints()
        {
            host.SceneSetupStage = SceneSetupStage.Points;
            host.SceneSetupPoint = 0;
            host.SceneSetupZoneAsked = false;
            sceneSetupAccept.Reset();
            host.SceneSetupPauseUntil = -1.0;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
            preGame.SetSceneSetupHint(SceneSetupTexts.SceneSetupHintPoints);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            pointsStep.UpdateSceneSetupUi();
            SayDebug("Настройка сцены: шаг показы, круг "
                + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupTexts.PlaceName(host.SceneSetupPlace));
        }

        /// <summary>«Повторить показ» (S113, T110s2): решатель не сошёлся — показы этого места
        /// уже сброшены, место идёт заново с первой точки; действующий экран прежний.</summary>
        internal void RestartSceneSetupShow()
        {
            if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.Retry)
            {
                return;
            }

            SayDebug("Настройка сцены: показы места " + SceneSetupTexts.PlaceName(host.SceneSetupPlace)
                + ", круг " + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture) + " заново");
            BeginSceneSetupPoints();
        }

        /// <summary>«Повторить настройку» при низкой точности (S113, T110s2): все показы
        /// сбрасываются, настройка сначала — шаг готовности, диагональ остаётся выбранной.</summary>
        internal void RestartSceneSetup()
        {
            if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.AccuracyLow)
            {
                return;
            }

            roundState.ResetProgress(); // показы пусты, первый круг с центра (T111f8sl18)
            host.SceneSetupAccuracyLowOpenedAt = double.NaN;
            host.SceneSetupActing = null;
            host.SceneSetupSolved = null;
            host.SceneSetupLastMeanM = double.NaN;
            host.SceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            host.SceneSetupStage = SceneSetupStage.Ready;
            preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            preGame.SetSceneSetupHint(host.SceneSetupHintReady);
            preGame.SetSceneSetupCounter(0, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
        }

        // --- Узкая пересылка, та же, что у фичи (T111f8aj, T111f8sl2) ---
        private void SayDebug(string line) => host.SayDebug(line);
    }
}
