// Features/SceneSetupRoundSteps.cs — раунды и исходы решателя полной настройки (T111f8sl18):
// пауза круга и второй круг (T111f4d, часть b1), шаги после исхода решателя — повтор показов,
// следующее место, итог после сохранения, «Точность низка» (T111f4d, часть b2, S113, S126,
// S130) и «Сохранить как есть» (S113, T110s2). Вынесено из Features/SceneSetupFeature.cs
// слово в слово: host-backed поля — напрямую через ISceneSetupHost, состояние хода — через
// SceneSetupRoundState, начало шага места — через SceneSetupPlaceStep, запись сцены — через
// ISceneCheckActions фичи быстрой проверки. T112s-b12-b: целевой шаг приходит параметром
// из ребра таблицы (поле To строки), этап и шаг вида пишет единственный метод фичи
// EnterStep, переданный конструктором.

using System;
using System.Globalization;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Раунды и исходы решателя полной настройки: действия строк таблицы переходов
    /// шага Points и шагов Retry, Done, AccuracyLow.</summary>
    internal sealed class SceneSetupRoundSteps
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupPlaceStep placeStep;
        private readonly ISceneCheckActions sceneCheck;
        private readonly Action<string> enterStep; // T112s-b12-b: единственный писатель этапа и шага вида

        internal SceneSetupRoundSteps(ISceneSetupHost host, ISceneSetupView preGame,
            SceneSetupRoundState roundState, SceneSetupPlaceStep placeStep, ISceneCheckActions sceneCheck,
            Action<string> enterStep)
        {
            this.host = host;
            this.preGame = preGame;
            this.roundState = roundState;
            this.placeStep = placeStep;
            this.sceneCheck = sceneCheck;
            this.enterStep = enterStep ?? throw new ArgumentNullException(nameof(enterStep)); // как у соседнего flow
        }

        /// <summary>Часы всемирного времени (D2, T112s-a8): штампы экрана и проверки в сохранённой сцене.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>«Сохранить как есть» при низкой точности (S113, T110s2): последний экран и
        /// последнее среднее смещение пишутся в сцену, показывается шаг итога (S126, T110ac).
        /// Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void KeepSceneSetupAsIs(string step)
        {
            if (!host.SceneSetupActive || host.SceneSetupStage != SceneSetupStage.AccuracyLow || host.SceneSetupSolved == null)
            {
                return;
            }

            host.Scene = host.Scene.WithDiagonal(host.SceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn)
                .WithScreen(host.SceneSetupSolved, Clock.UtcNow)
                .WithCheck(host.SceneSetupLastMeanM, Clock.UtcNow);
            sceneCheck.SaveScene(); // запись сцены — владелец SceneCheckFeature (S110, T109s)
            ShowSceneSetupDone(step, "Сцена сохранена как есть",
                "Среднее смещение "
                + (host.SceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }

        /// <summary>Шаг итога настройки (S126, T110ac): экран настройки остаётся с итогом,
        /// в полосе кнопка «Готов»; меню открывается по кивку, голосу или кнопке, а без них
        /// само через SceneSetupDoneSec. Сначала EnterStep — писатель зовёт SetSceneSetupStep,
        /// тот перестраивает экран и ставит кнопку, иначе перестройка сотрёт тексты (как в
        /// StartSceneSetup). Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void ShowSceneSetupDone(string step, string hint, string result)
        {
            enterStep(step); // T112s-b12-b: стадия Done и шаг вида из To строки таблицы
            preGame.SetSceneSetupHint(hint);
            preGame.SetSceneSetupCounter(0, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(result);
            preGame.SetSceneSetupStatus("Кивните или нажмите «Готов»");
            roundState.SceneSetupDoneUntil = host.SceneSetupClock + host.SceneSetupDoneSec;
        }

        /// <summary>Действие строки Elapsed шага Points, цель Place второго круга (T111f4d,
        /// часть b1): событие подаётся каждым тиком, пока действие не отработало, поэтому
        /// проверка конца паузы повторяется. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void StartSecondRound(string step)
        {
            if (!roundState.SceneSetupPauseOver())
            {
                return;
            }

            host.SceneSetupPauseUntil = -1.0;
            host.SceneSetupRound++;
            placeStep.BeginSceneSetupPlace(SceneSetupPlace.Center, step);
        }

        // --- Шаги после исхода решателя (T111f4d, часть b2): решатель подаёт SceneSolved
        // с исходом, действия строк шага Points зовут эти методы — тексты и значения те же,
        // что решатель писал прежде. ---

        /// <summary>Шаг повтора после неудачи решателя (S113, T110s2): стадия Retry,
        /// подсказка, счётчик с нуля, пустые строки полосы и хода, статус с отклонением
        /// последнего не сошедшегося решателя (SceneSetupLastDeviationM). Целевой шаг —
        /// из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginSceneSetupRetry(string step)
        {
            enterStep(step); // T112s-b12-b: стадия Retry и шаг вида из To строки таблицы
            preGame.SetSceneSetupHint(host.SceneSetupHintRetry);
            preGame.SetSceneSetupCounter(0, host.SceneSetupTargets.Length);
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus("Кивните: показать точки ещё раз\nОтклонение "
                + (double.IsNaN(host.SceneSetupLastDeviationM) ? 0.0 : host.SceneSetupLastDeviationM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }

        /// <summary>Шаг места следующего места круга (S113, T110af3b): порядок внутри
        /// круга — центр, лево, право. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginNextSceneSetupPlace(string step)
        {
            placeStep.BeginSceneSetupPlace(host.SceneSetupPlace == SceneSetupPlace.Center
                ? SceneSetupPlace.Left
                : SceneSetupPlace.Right, step);
        }

        /// <summary>Шаг итога после сохранения сцены (S126, T110ac): «Сцена настроена»
        /// со средним смещением последнего круга (SceneSetupLastMeanM). Целевой шаг —
        /// из ребра таблицы (T112s-b12-b).</summary>
        internal void ShowSceneSetupSolved(string step)
        {
            ShowSceneSetupDone(step, "Сцена настроена",
                "Среднее смещение "
                + (host.SceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
        }

        /// <summary>Пауза круга (S113, T110af3b): строка результата «Поправка внесена…»
        /// и конец паузы на часах настройки; после паузы — место центра второго круга.</summary>
        internal void StartRoundPause()
        {
            preGame.SetSceneSetupResult("Поправка внесена. Среднее смещение "
                + (host.SceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см. Пройдите круг ещё раз: центр, влево, вправо");
            host.SceneSetupPauseUntil = host.SceneSetupClock + host.SceneSetupPauseSec; // после паузы — Place(Center) второго круга
        }

        /// <summary>Шаг «Точность низка» после последнего круга вне допуска (S130,
        /// T110af3b): задержка кива ведётся от открытия шага, поле содержания — только
        /// «Точность низка» и инструкция. Целевой шаг — из ребра таблицы (T112s-b12-b).</summary>
        internal void BeginSceneSetupAccuracyLow(string step)
        {
            host.SceneSetupAccuracyLowOpenedAt = host.SceneSetupClock; // задержка кива без цели ведётся от открытия шага (S130, T110af3b)
            enterStep(step); // T112s-b12-b: стадия AccuracyLow и шаг вида из To строки таблицы
            preGame.SetSceneSetupHint(string.Empty); // поле содержания — только «Точность низка» и инструкция (S130, снимок T110af3c)
            preGame.SetSceneSetupPassLine(string.Empty);
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult("Точность низка ("
                + (host.SceneSetupLastMeanM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см)");
            preGame.SetSceneSetupStatus("Кивните: повторить настройку\nПокачайте головой: сохранить как есть");
        }
    }
}
