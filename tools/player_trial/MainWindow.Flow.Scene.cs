// MainWindow.Flow.Scene.cs — окно: подписки на события вида семейства Scene (T111f5d2,
// specs/player/trial-architecture.md): проверка сцены (SceneCheckFeature) и настройка
// сцены (SceneSetupFeature); «Параметры сцены» главного меню по экрану кнопки. Строки
// подписок перенесены из MainWindow.cs слово в слово; порядок подписок прежний: вызовы
// методов стоят в MainWindow.cs на местах первых строк блока.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private void SubscribeSceneCheckFlow()
        {
            preGame.SceneCheckSkipped += SkipSceneCheck; // «Позже» на быстрой проверке сцены (S114, T109s)
        }

        private void SubscribeSceneParamsFlow()
        {
            preGame.SceneParamsRequested += () => // «Параметры сцены» главного меню (S116, S117, T109t1)
            {
                preGame.SetScene(scene); // таблица строится по свежей сцене
                preGame.Show(PreGameScreen.SceneParams);
            };
            preGame.SceneParamsSaveRequested += ApplySceneParamsSave; // «Сохранить» диагональ (S117, T109t1)
            preGame.SceneSetupRequested += StartSceneSetup; // «Настройка сцены» главного меню (S116, T109t2)
            preGame.Scene3dRequested += OpenScene3d; // «3D сцена» главного меню (S116, T109t2)
        }

        private void SubscribeSceneSetupFlow()
        {
            preGame.SceneSetupNext += GoSceneSetupNext; // «Дальше ›» диагонали (S112, T109t2)
            preGame.SceneSetupReady += GoSceneSetupReady; // «Готов» края зоны сенсора (S112, T109t2)
            preGame.SceneSetupRetry += RestartSceneSetupShow; // «Повторить показ» (S113, T110s2)
            preGame.SceneSetupRestart += RestartSceneSetup; // «Повторить настройку» (S113, T110s2)
            preGame.SceneSetupKeep += KeepSceneSetupAsIs; // «Сохранить как есть» (S113, T109t2)
            preGame.SceneSetupFinishRequested += () =>
            {
                if (sceneSetupActive && sceneSetupStage == SceneSetupStage.Done)
                {
                    FinishSceneSetup(); // кивок, голос «да» или кнопка «Готов» шага итога (S126, T110ac)
                }
            };
        }
    }
}
