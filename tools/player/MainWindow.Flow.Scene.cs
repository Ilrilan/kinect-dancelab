// MainWindow.Flow.Scene.cs — окно: подписки на события вида семейства Scene (T111f5d2,
// specs/player/architecture.md): проверка сцены (SceneCheckFeature) и настройка
// сцены (SceneSetupFeature); «Параметры сцены» главного меню по экрану кнопки. Строки
// подписок перенесены из MainWindow.cs слово в слово; порядок подписок прежний: вызовы
// методов стоят в MainWindow.cs на местах первых строк блока. T111f5d2a3: те же тела
// зовут регистрации действий таблицы (RegisterSceneFlowActions). T111f5d2g: заглушки тел
// полосы высоты и ступеней диагонали заменены вызовами методов вида; подписки не сняты:
// у событий остались подъёмы вне переведённых кнопок (кивки, покачивания, пункты меню
// другой задачи). «Сохранить» параметров подаёт команду SceneParams.Save, прежнее условие
// «только при выбранной ступени» стоит в реализации узла (читает HasSceneParamsChoice);
// подписка снята: подъёмов у события нет, объявление живёт до задачи z, компиляцию держит
// читатель поля события в PreGameChrome.SceneParams.cs (CS0067 как ошибка).
// T111f5d2m: подписки SceneParamsRequested и Scene3dRequested сняты — единственные подъёмы
// были на кнопках главного меню, те подают команды таблицы; объявления событий сняты вместе
// с последними подъёмами (читателей не осталось). Подписки SceneCheckSkipped и
// SceneSetupRequested сняты вместе с событиями (T111f4k3a): единственные подъёмы были
// в паре ответов вида, строка шага зовёт тот же код узла.
// T111f4d (часть a): настройка сцена идёт строками состояния шага
// (specs/player/pregame-states.md, «Настройка сцены»): подписки на шесть событий
// шагов настройки сняты вместе с парами ответов и самими событиями, читатель шага
// регистрируется здесь (стадия настройки), условие AccuracyLowNodAllowed и действия
// строк (SceneSetup.Next, SceneSetup.Points, SceneSetup.Restart, SceneSetup.Keep,
// SceneSetup.Finish) зарегистрированы в RegisterSceneFlowGuards/RegisterSceneFlowActions.
// T111f4 (часть e): быстрая проверка идёт строками состояния шага: читатель шага
// SceneCheck читает Step() фичи, условие SceneCheckPassed — лямбда на данных фичи,
// события точки и автоухода подаёт фича через IPreGameFlow, действия строк
// (SceneCheck.PointTaken, SceneCheck.Passed, SceneCheck.Failed) зовут узел.
// T112s-b12-a: действия строк шагов настройки передают в узел целевой шаг из ребра
// (step.To.Step), этап и шаг вида пишет единственный писатель фичи EnterStep.
// T112s-b12-b: то же для строк событий часов и решателя — Keep, SecondRound, Retry,
// Place, Done, AccuracyLow; Keep ведёт прямо к фиче, приватная обёртка окна снята.
using System.Globalization;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность узла семейства Scene для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface ISceneFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void SkipSceneCheck();

        /// <summary>Действие SceneCheck.PointTaken строки события точки (T111f4, часть e):
        /// счётчик точек плюс один, экран обновляется.</summary>
        void TakeSceneCheckPoint();

        /// <summary>Действие SceneCheck.Passed строки события точки шага Point3 (T111f4,
        /// часть e): итог «сцена верна».</summary>
        void FinishPassed();

        /// <summary>Действие SceneCheck.Failed строки события точки шага Point3 (T111f4,
        /// часть e): итог «точность ниже допуска».</summary>
        void FinishFailed();
        void OpenSceneParams();
        void ApplySceneParamsSave();
        void ShowSceneParamsHeight();

        /// <summary>Кнопки полосы высоты «Параметров сцены» (T111f5d2ze): прежние локальные
        /// функции вида, теперь их зовут действия таблицы.</summary>
        void StepSensorHeightDown();
        void StepSensorHeightUp();
        void SelectHeightBySensor();
        void ShowDiagonalBand();
        void SelectSceneParamsDiagonal(string step);

        /// <summary>Целевой шаг передаётся параметром из ребра таблицы, поле To строки
        /// (T112s-b12-a); этап и шаг вида пишет писатель фичи EnterStep.</summary>
        void StartSceneSetup(string step);
        void OpenScene3d();
        void GoSceneSetupNext(string step);
        void GoSceneSetupReady(string step);
        void RestartSceneSetupShow(string step);
        void RestartSceneSetup(string step);
        void KeepSceneSetupAsIs(string step); // T112s-b12-b: цель из To строки Cancel, Press Keep шага AccuracyLow
        void FinishSceneSetupAtDone();
        void SelectSceneSetupDiagonal(string step);

        /// <summary>Условие AccuracyLowNodAllowed строки Confirm шага AccuracyLow (T111f4d):
        /// задержка кивка истекла; зовёт метод фичи с тем же именем.</summary>
        bool SceneSetupAccuracyLowNodAllowed();

        /// <summary>Условие SceneSetupPauseOver строки Elapsed шага Points (T111f4d, часть b1):
        /// пауза круга назначена и часы настройки дошли до её конца.</summary>
        bool SceneSetupPauseOver();

        /// <summary>Действие SceneSetup.SecondRound строки Elapsed шага Points (T111f4d,
        /// часть b1): конец паузы круга, место второго круга; цель из To строки
        /// (T112s-b12-b).</summary>
        void StartSecondRound(string step);

        /// <summary>Действие SceneSetup.Points строки Elapsed шага Place (T111f4d, часть b1):
        /// выдержка места истекла, показы этого места начинаются; целевой шаг — из ребра
        /// таблицы (T112s-b12-a).</summary>
        void BeginSceneSetupPoints(string step);

        /// <summary>Действия строк SceneSolved шага Points (T111f4d, часть b2): шаг повтора,
        /// шаг места следующего места, шаг итога, пауза круга, шаг низкой точности; зовут
        /// методы фичи с теми же текстами, что писал решатель прежде.</summary>
        void BeginSceneSetupRetry(string step); // T112s-b12-b: цели четырёх строк SceneSolved шага Points из To
        void BeginNextSceneSetupPlace(string step);
        void ShowSceneSetupSolved(string step);
        void StartRoundPause(); // без смены шага: строку результата и срок паузы пишет тело (место 30)
        void BeginSceneSetupAccuracyLow(string step);
    }

    internal sealed partial class MainWindow : ISceneFlowNode
    {
        internal void SubscribeSceneCheckFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка SceneCheckSkipped снята (T111f4k3a): «Позже» ведёт строка шага,
            // действие то же (node.SkipSceneCheck)
            // Читатель шага быстрой проверки (T111f4, часть e, «Механизм» п.1): линза читает
            // Step() фичи — NoScreen, Point1-3, Failed, Done.
            stepReaders.Register(PreGameScreen.SceneCheck, () => sceneCheckFeature.Step());
            // Условие строки шага Point3 (T111f4, часть e, правило связки): лямбда на данных
            // фичи, без нового члена ISceneFlowNode (образец: SceneParamsNoScene выше).
            guards.Register(PreGameGuards.SceneCheckPassed, step => sceneCheckFeature.SceneCheckPassed());
        }

        internal void SubscribeSceneParamsFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписки SceneParamsRequested и Scene3dRequested сняты (T111f5d2m): единственные
            // подъёмы были на кнопках главного меню, те подают команды таблицы; подписка
            // SceneParamsSaveRequested снята раньше (T111f5d2g): «Сохранить» подаёт команду
            // SceneParams.Save, подъёмов у события не осталось; объявление события живёт до
            // задачи z, компиляцию держит читатель поля в PreGameChrome.SceneParams.cs
            // подписка SceneSetupRequested снята (T111f4k3a): событие снято, полную настройку
            // с шага Diagonal ведёт строка шага с тем же действием (node.StartSceneSetup)
            // Читатель шага «Параметров сцены» (T111f4c, «Механизм» п.1): линза читает данные
            // вида — сцены нет, шаг NoScene; полоса высоты — Height; иначе диагональ.
            stepReaders.Register(PreGameScreen.SceneParams,
                () => !preGame.HasScene ? "NoScene" : preGame.HeightBandOpen ? "Height" : "Diagonal");
            // Условие входа на экран (T111f4c, правило связки): лямбда на данных вида,
            // без новых членов ISceneFlowNode (образец: TutorialNext* в
            // MainWindow.Flow.Misc.cs); регистрация SceneParamsHeightBand снята:
            // константы у строк таблицы нет, полосу высоты читает читатель шага.
            guards.Register(PreGameGuards.SceneParamsNoScene, step => !preGame.HasScene);
        }

        internal void SubscribeSceneSetupFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписки на шесть событий шагов настройки сняты (T111f4d, часть a): кивок и
            // покачивание идут командами Confirm и Cancel, кнопки полосы — Press, их ведут
            // строки шагов; события сняты вместе с парами ответов и подъёмами.
            // Читатель шага (T111f4, «Механизм» п.1): линза читает стадию настройки.
            stepReaders.Register(PreGameScreen.SceneSetup, () => sceneSetupState.Stage.ToString());
        }

        /// <summary>Тело подписки SceneParamsRequested (T111f5d2a3): таблица строится по
        /// свежей сцене.</summary>
        private void OpenSceneParams()
        {
            preGame.SetScene(scene);
            preGame.Show(PreGameScreen.SceneParams);
        }

        /// <summary>Тело подписки SceneSetupFinishRequested (T111f5d2a3): кивок, голос «да»
        /// или кнопка «Готов» шага итога (S126, T110ac).</summary>
        private void FinishSceneSetupAtDone()
        {
            if (sceneSetupState.SceneSetupActive && sceneSetupState.Stage == SceneSetupStage.Done)
            {
                FinishSceneSetup();
            }
        }

        /// <summary>Условия строк семейства Scene до игры (T111f4d, часть a и часть b1):
        /// AccuracyLowNodAllowed строки Confirm шага AccuracyLow: источник не жест
        /// (голосовое «да» задержки не имеет, как сегодня), либо задержка кивка истекла
        /// (SceneSetupFeature.SceneSetupAccuracyLowNodAllowed); SceneSetupPauseOver строки
        /// Elapsed шага Points: конец паузы круга.</summary>
        internal static void RegisterSceneFlowGuards(FlowGuards guards, ISceneFlowNode node)
        {
            guards.Register(PreGameGuards.AccuracyLowNodAllowed, step =>
                step.Command.Source != FlowSource.Gesture || node.SceneSetupAccuracyLowNodAllowed());
            guards.Register(PreGameGuards.SceneSetupPauseOver, step => node.SceneSetupPauseOver()); // часть b1
            guards.Register(PreGameGuards.SceneSolvedRetry, step => step.Command.TargetId == SceneSetupFeature.SolvedRetry); // часть b2
            guards.Register(PreGameGuards.SceneSolvedPlace, step => step.Command.TargetId == SceneSetupFeature.SolvedPlace);
            guards.Register(PreGameGuards.SceneSolvedSaved, step => step.Command.TargetId == SceneSetupFeature.SolvedSaved);
            guards.Register(PreGameGuards.SceneSolvedSecondRound, step => step.Command.TargetId == SceneSetupFeature.SolvedSecondRound);
            guards.Register(PreGameGuards.SceneSolvedAccuracyLow, step => step.Command.TargetId == SceneSetupFeature.SolvedAccuracyLow);
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Scene
        /// (T111f5d2a3, specs/player/architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки. Регистрации никто не зовёт:
        /// поведение игры не меняется (перевод кнопок — следующие задачи семейств).</summary>
        internal static void RegisterSceneFlowActions(FlowActions actions, ISceneFlowNode node)
        {
            actions.Register(Targets.SceneCheckSkipped, step => node.SkipSceneCheck()); // «Позже»: обычная клетка Press в меню (T111f4, часть e)
            actions.Register(Targets.SceneCheckPointTaken, step => node.TakeSceneCheckPoint()); // событие точки: счётчик и экран (T111f4, часть e)
            actions.Register(Targets.SceneCheckPassed, step => node.FinishPassed()); // Point3 в допуске: итог «сцена верна» (T111f4, часть e)
            actions.Register(Targets.SceneCheckFailed, step => node.FinishFailed()); // Point3 вне допуска: итог «ниже допуска» (T111f4, часть e)
            actions.Register(Targets.SceneParamsOpen, step => node.OpenSceneParams());
            actions.Register(Targets.SceneParamsSave, step => node.ApplySceneParamsSave()); // мост: без Show
            actions.Register(Targets.SceneParamsHeight, step => node.ShowSceneParamsHeight());
            actions.Register(Targets.SceneParamsHeightDown, step => node.StepSensorHeightDown()); // полоса высоты: «− 1 см» (T111f5d2ze)
            actions.Register(Targets.SceneParamsHeightUp, step => node.StepSensorHeightUp()); // полоса высоты: «+ 1 см» (T111f5d2ze)
            actions.Register(Targets.SceneParamsHeightBySensor, step => node.SelectHeightBySensor()); // полоса высоты: «по сенсору» (T111f5d2ze)
            actions.Register(Targets.SceneParamsDiagonalMode, step => node.ShowDiagonalBand()); // полоса высоты: «‹ Диагональ» (T111f5d2ze)
            actions.Register(Targets.SceneParamsDiagonalStepPrefix, step => node.SelectSceneParamsDiagonal(Targets.AfterColon(step)));
            actions.Register(Targets.SceneSetupRequested, step => node.StartSceneSetup(step.To.Step)); // вход: цель ребра, шаг Diagonal живёт только в To строки (T112s-b12-a)
            actions.Register(Targets.Scene3dOpen, step => node.OpenScene3d());

            // Действия строк шагов настройки (T111f4d, часть a): цель показа берётся из
            // step.To.Step, прежний шаг из step.From.Step; состояние автомата тела не читают.
            // T112s-b12-a: целевой шаг передаётся в узел из ребра, телам он приходит
            // параметром, этап и шаг вида пишет писатель фичи EnterStep.
            // Часть b1: часы настройки подают Elapsed, шаг экрана ведёт действие строки.
            // Часть b2: решатель подаёт SceneSolved с исходом, его шаги ведут действия строк.
            actions.Register(Targets.SceneSetupNext, step => node.GoSceneSetupNext(step.To.Step)); // шаг Diagonal: кивок и «Дальше ›» ведут на Ready
            actions.Register(Targets.SceneSetupPoints, step =>
            {
                if (step.From.Step == "Ready")
                {
                    node.GoSceneSetupReady(step.To.Step); // прежний шаг Ready: «Готов» начинает показы
                }
                else if (step.From.Step == "Place")
                {
                    node.BeginSceneSetupPoints(step.To.Step); // прежний шаг Place: выдержка места истекла, показы начинаются (T111f4d, часть b1)
                }
                else
                {
                    node.RestartSceneSetupShow(step.To.Step); // прежний шаг Retry: «Повторить показ» начинает показы заново
                }
            });
            actions.Register(Targets.SceneSetupRestart, step => node.RestartSceneSetup(step.To.Step)); // шаг AccuracyLow: «Повторить настройку» ведёт на Ready
            actions.Register(Targets.SceneSetupKeep, step => node.KeepSceneSetupAsIs(step.To.Step)); // шаг AccuracyLow: «Сохранить как есть» ведёт на Done, цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupFinish, step => node.FinishSceneSetupAtDone()); // шаг Done: «Готов» ведёт в меню, Show(Menu) под условием: проверка в FinishSceneSetupAtDone ниже по этому файлу, тело выхода в SceneSetupFinishExit.cs; цель To не потребляет: уход на экран Menu (место 32)
            actions.Register(Targets.SceneSetupSecondRound, step => node.StartSecondRound(step.To.Step)); // шаг Points: конец паузы круга, место второго круга (T111f4d, часть b1), цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupRetry, step => node.BeginSceneSetupRetry(step.To.Step)); // шаг Points: решатель не сошёлся (T111f4d, часть b2), цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupPlace, step => node.BeginNextSceneSetupPlace(step.To.Step)); // шаг Points: место решено, в круге есть следующее (часть b2), цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupDone, step => node.ShowSceneSetupSolved(step.To.Step)); // шаг Points: конец круга в допуске, сцена записана (часть b2), цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupRoundPause, step => node.StartRoundPause()); // шаг Points: конец круга вне допуска, пауза круга (часть b2); без смены шага, To не потребляет (место 30)
            actions.Register(Targets.SceneSetupAccuracyLow, step => node.BeginSceneSetupAccuracyLow(step.To.Step)); // шаг Points: конец круга вне допуска, круг последний (часть b2), цель из To (T112s-b12-b)
            actions.Register(Targets.SceneSetupDiagonalStepPrefix, step => node.SelectSceneSetupDiagonal(Targets.AfterColon(step)));
        }

        // Явные реализации узла семейства Scene (T111f5d2a3): переход к методам окна.
        // T112s-b12-a: методы шагов настройки ведут прямо к фиче с целевым шагом из ребра;
        // обёртки окна с теми же именами остались прямым вызовам вне потока (Regression,
        // StartupProfileShots), они берут цель из таблицы.
        void ISceneFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void ISceneFlowNode.SkipSceneCheck() => SkipSceneCheck();
        void ISceneFlowNode.TakeSceneCheckPoint() => sceneCheckFeature.PointTaken(); // счётчик точек и экран (T111f4, часть e)
        void ISceneFlowNode.FinishPassed() => sceneCheckFeature.FinishPassed(); // итог «сцена верна» (T111f4, часть e)
        void ISceneFlowNode.FinishFailed() => sceneCheckFeature.FinishFailed(); // итог «точность ниже допуска» (T111f4, часть e)
        void ISceneFlowNode.OpenSceneParams() => OpenSceneParams();
        void ISceneFlowNode.ApplySceneParamsSave()
        {
            if (!preGame.HasSceneParamsChoice)
            {
                return; // прежнее условие кнопки «Сохранить»: без выбранной ступени ничего (S117, S133)
            }

            ApplySceneParamsSave();
        }
        void ISceneFlowNode.StartSceneSetup(string step) => sceneSetupFeature.StartSceneSetup(step);
        void ISceneFlowNode.OpenScene3d() => OpenScene3d();
        void ISceneFlowNode.GoSceneSetupNext(string step) => sceneSetupFeature.GoSceneSetupNext(step);
        void ISceneFlowNode.GoSceneSetupReady(string step) => sceneSetupFeature.GoSceneSetupReady(step);
        void ISceneFlowNode.RestartSceneSetupShow(string step) => sceneSetupFeature.RestartSceneSetupShow(step);
        void ISceneFlowNode.RestartSceneSetup(string step) => sceneSetupFeature.RestartSceneSetup(step);
        void ISceneFlowNode.KeepSceneSetupAsIs(string step) => sceneSetupFeature.KeepSceneSetupAsIs(step); // «Сохранить как есть» с целью из ребра (T112s-b12-b); приватная обёртка окна снята: звал её только узел
        void ISceneFlowNode.FinishSceneSetupAtDone() => FinishSceneSetupAtDone();
        void ISceneFlowNode.ShowSceneParamsHeight() => preGame.OpenHeightBand(); // прежнее действие кнопки «Высота сенсора ›» (T111f5d2g)
        void ISceneFlowNode.StepSensorHeightDown() => preGame.StepSensorHeightDown(); // «− 1 см» полосы высоты (T111f5d2ze)
        void ISceneFlowNode.StepSensorHeightUp() => preGame.StepSensorHeightUp(); // «+ 1 см» полосы высоты (T111f5d2ze)
        void ISceneFlowNode.SelectHeightBySensor() => preGame.SelectHeightBySensor(); // «по сенсору» полосы высоты (T111f5d2ze)
        void ISceneFlowNode.ShowDiagonalBand() => preGame.ShowDiagonalBand(); // «‹ Диагональ» полосы высоты (T111f5d2ze)

        void ISceneFlowNode.SelectSceneParamsDiagonal(string step)
        {
            if (double.TryParse(step, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                preGame.SelectDiagonalStep(value); // прежнее действие кнопки ступени «Параметров» (T111f5d2g)
            }
        }

        void ISceneFlowNode.SelectSceneSetupDiagonal(string step)
        {
            if (double.TryParse(step, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                preGame.SelectSetupDiagonalStep(value); // прежнее действие кнопки ступени настройки (T111f5d2g)
            }
        }

        bool ISceneFlowNode.SceneSetupAccuracyLowNodAllowed() => SceneSetupAccuracyLowNodAllowed(); // метод фичи с тем же именем (T111f4d)
        bool ISceneFlowNode.SceneSetupPauseOver() => sceneSetupFeature.SceneSetupPauseOver(); // конец паузы круга (T111f4d, часть b1)
        void ISceneFlowNode.StartSecondRound(string step) => sceneSetupFeature.StartSecondRound(step); // второй круг с места центра, цель из ребра (T111f4d часть b1, T112s-b12-b)
        void ISceneFlowNode.BeginSceneSetupPoints(string step) => sceneSetupFeature.BeginSceneSetupPoints(step); // показы места начинаются (T111f4d, часть b1)
        void ISceneFlowNode.BeginSceneSetupRetry(string step) => sceneSetupFeature.BeginSceneSetupRetry(step); // шаг повтора после неудачи решателя, цель из ребра (T111f4d часть b2, T112s-b12-b)
        void ISceneFlowNode.BeginNextSceneSetupPlace(string step) => sceneSetupFeature.BeginNextSceneSetupPlace(step); // шаг места следующего места, цель из ребра (часть b2, T112s-b12-b)
        void ISceneFlowNode.ShowSceneSetupSolved(string step) => sceneSetupFeature.ShowSceneSetupSolved(step); // шаг итога после сохранения, цель из ребра (часть b2, T112s-b12-b)
        void ISceneFlowNode.StartRoundPause() => sceneSetupFeature.StartRoundPause(); // пауза круга (часть b2), без смены шага
        void ISceneFlowNode.BeginSceneSetupAccuracyLow(string step) => sceneSetupFeature.BeginSceneSetupAccuracyLow(step); // шаг низкой точности, цель из ребра (часть b2, T112s-b12-b)
    }
}
