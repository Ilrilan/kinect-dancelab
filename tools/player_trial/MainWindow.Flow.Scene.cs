// MainWindow.Flow.Scene.cs — окно: подписки на события вида семейства Scene (T111f5d2,
// specs/player/trial-architecture.md): проверка сцены (SceneCheckFeature) и настройка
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
// с последними подъёмами (читателей не осталось). Подписка SceneSetupRequested остаётся:
// кивки проверки и параметров поднимают событие дальше.
using System.Globalization;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность узла семейства Scene для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface ISceneFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void SkipSceneCheck();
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
        void StartSceneSetup();
        void OpenScene3d();
        void GoSceneSetupNext();
        void GoSceneSetupReady();
        void RestartSceneSetupShow();
        void RestartSceneSetup();
        void KeepSceneSetupAsIs();
        void FinishSceneSetupAtDone();
        void SelectSceneSetupDiagonal(string step);
    }

    internal sealed partial class MainWindow : ISceneFlowNode
    {
        private void SubscribeSceneCheckFlow()
        {
            preGame.SceneCheckSkipped += SkipSceneCheck; // «Позже» на быстрой проверке сцены (S114, T109s)
        }

        private void SubscribeSceneParamsFlow()
        {
            // подписки SceneParamsRequested и Scene3dRequested сняты (T111f5d2m): единственные
            // подъёмы были на кнопках главного меню, те подают команды таблицы; подписка
            // SceneParamsSaveRequested снята раньше (T111f5d2g): «Сохранить» подаёт команду
            // SceneParams.Save, подъёмов у события не осталось; объявление события живёт до
            // задачи z, компиляцию держит читатель поля в PreGameChrome.SceneParams.cs
            preGame.SceneSetupRequested += StartSceneSetup; // «Настройка сцены» главного меню (S116, T109t2): у события остались подъёмы кивков вне меню (T111f5d2m)
        }

        private void SubscribeSceneSetupFlow()
        {
            preGame.SceneSetupNext += GoSceneSetupNext; // «Дальше ›» диагонали (S112, T109t2)
            preGame.SceneSetupReady += GoSceneSetupReady; // «Готов» края зоны сенсора (S112, T109t2)
            preGame.SceneSetupRetry += RestartSceneSetupShow; // «Повторить показ» (S113, T110s2)
            preGame.SceneSetupRestart += RestartSceneSetup; // «Повторить настройку» (S113, T110s2)
            preGame.SceneSetupKeep += KeepSceneSetupAsIs; // «Сохранить как есть» (S113, T109t2)
            preGame.SceneSetupFinishRequested += FinishSceneSetupAtDone;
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
            if (sceneSetupActive && sceneSetupStage == SceneSetupStage.Done)
            {
                FinishSceneSetup();
            }
        }

        /// <summary>Условия строк семейства Scene до игры (T111f4c-j) регистрируются здесь.</summary>
        internal static void RegisterSceneFlowGuards(FlowGuards guards, ISceneFlowNode node)
        {
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Scene
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки. Регистрации никто не зовёт:
        /// поведение игры не меняется (перевод кнопок — следующие задачи семейств).</summary>
        internal static void RegisterSceneFlowActions(FlowActions actions, ISceneFlowNode node)
        {
            actions.Register(Targets.SceneCheckSkipped, step => node.SkipSceneCheck()); // мост: Show(Menu) под условием (SceneCheckFeature.cs:517)
            actions.Register(Targets.SceneParamsOpen, step => node.OpenSceneParams());
            actions.Register(Targets.SceneParamsSave, step => node.ApplySceneParamsSave()); // мост: без Show
            actions.Register(Targets.SceneParamsHeight, step => node.ShowSceneParamsHeight());
            actions.Register(Targets.SceneParamsHeightDown, step => node.StepSensorHeightDown()); // полоса высоты: «− 1 см» (T111f5d2ze)
            actions.Register(Targets.SceneParamsHeightUp, step => node.StepSensorHeightUp()); // полоса высоты: «+ 1 см» (T111f5d2ze)
            actions.Register(Targets.SceneParamsHeightBySensor, step => node.SelectHeightBySensor()); // полоса высоты: «по сенсору» (T111f5d2ze)
            actions.Register(Targets.SceneParamsDiagonalMode, step => node.ShowDiagonalBand()); // полоса высоты: «‹ Диагональ» (T111f5d2ze)
            actions.Register(Targets.SceneParamsDiagonalStepPrefix, step => node.SelectSceneParamsDiagonal(Targets.AfterColon(step)));
            actions.Register(Targets.SceneSetupRequested, step => node.StartSceneSetup()); // Menu, SceneCheck и SceneParams: один безусловный Show(SceneSetup) (SceneSetupFeature.cs:168)
            actions.Register(Targets.Scene3dOpen, step => node.OpenScene3d());
            actions.Register(Targets.SceneSetupNext, step => node.GoSceneSetupNext()); // мост: шаг меняется внутри экрана
            actions.Register(Targets.SceneSetupReady, step => node.GoSceneSetupReady()); // мост: без Show
            actions.Register(Targets.SceneSetupRetry, step => node.RestartSceneSetupShow()); // мост: без Show
            actions.Register(Targets.SceneSetupRestart, step => node.RestartSceneSetup()); // мост: без Show
            actions.Register(Targets.SceneSetupKeep, step => node.KeepSceneSetupAsIs()); // мост: без Show
            actions.Register(Targets.SceneSetupFinish, step => node.FinishSceneSetupAtDone()); // мост: Show(Menu) под условием (SceneSetupFeature.cs:646-649)
            actions.Register(Targets.SceneSetupDiagonalStepPrefix, step => node.SelectSceneSetupDiagonal(Targets.AfterColon(step)));
        }

        // Явные реализации узла семейства Scene (T111f5d2a3): переход к методам окна.
        void ISceneFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void ISceneFlowNode.SkipSceneCheck() => SkipSceneCheck();
        void ISceneFlowNode.OpenSceneParams() => OpenSceneParams();
        void ISceneFlowNode.ApplySceneParamsSave()
        {
            if (!preGame.HasSceneParamsChoice)
            {
                return; // прежнее условие кнопки «Сохранить»: без выбранной ступени ничего (S117, S133)
            }

            ApplySceneParamsSave();
        }
        void ISceneFlowNode.StartSceneSetup() => StartSceneSetup();
        void ISceneFlowNode.OpenScene3d() => OpenScene3d();
        void ISceneFlowNode.GoSceneSetupNext() => GoSceneSetupNext();
        void ISceneFlowNode.GoSceneSetupReady() => GoSceneSetupReady();
        void ISceneFlowNode.RestartSceneSetupShow() => RestartSceneSetupShow();
        void ISceneFlowNode.RestartSceneSetup() => RestartSceneSetup();
        void ISceneFlowNode.KeepSceneSetupAsIs() => KeepSceneSetupAsIs();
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
    }
}
