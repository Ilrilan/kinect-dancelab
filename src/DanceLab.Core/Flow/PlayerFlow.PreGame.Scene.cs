// T111f5d2a2: семейство Scene — строки Press до игры: сцена
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты
// knowledge/status/reports/facts-t111f5d2-raise.md, разделы 1 и 3).
// Экран после действия указан только там, где подписка в
// tools/player_trial/MainWindow.Flow.Scene.cs или вызванный ею метод фичи зовёт
// один безусловный Show(PreGameScreen.X): «Параметры сцены» (лямбда подписки),
// «Настройка сцены» (SceneSetupFeature.StartSceneSetup) и «3D сцена»
// (SceneSetupFeature.OpenScene3d). Остальные — строки-мосты «тот же экран,
// путь решает действие»; их перечень — в отчёте задачи T111f5d2a2-scene.md.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Scene (сцена) в виде
    /// «экран → (ключ строки → варианты строк)»: Menu 3 клетки, SceneCheck 2,
    /// SceneParams 8, SceneSetup 7; целей по именам 18 (SceneSetup.Requested
    /// на трёх экранах, остальные без повторов).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки Press семейства Scene: кнопки проверки сцены, параметров,
        /// полной настройки и пункты меню сцены.</summary>
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameSceneRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            AddSceneRow(rows, S(PreGameScreen.Menu),
                PressCell(Targets.SceneParamsOpen, S(PreGameScreen.SceneParams), Targets.SceneParamsOpen),
                PressCell(Targets.SceneSetupRequested, S(PreGameScreen.SceneSetup), Targets.SceneSetupRequested),
                PressCell(Targets.Scene3dOpen, S(PreGameScreen.Scene3d), Targets.Scene3dOpen));
            AddSceneRow(rows, S(PreGameScreen.SceneCheck),
                BridgeCell(Targets.SceneCheckSkipped, PreGameScreen.SceneCheck, Targets.SceneCheckSkipped),
                PressCell(Targets.SceneSetupRequested, S(PreGameScreen.SceneSetup), Targets.SceneSetupRequested));
            AddSceneRow(rows, S(PreGameScreen.SceneParams),
                PressCell(Targets.SceneParamsDiagonalStepPrefix, S(PreGameScreen.SceneParams), Targets.SceneParamsDiagonalStepPrefix),
                PressCell(Targets.SceneParamsHeight, S(PreGameScreen.SceneParams), Targets.SceneParamsHeight),
                PressCell(Targets.SceneParamsSave, S(PreGameScreen.SceneParams), Targets.SceneParamsSave),
                PressCell(Targets.SceneSetupRequested, S(PreGameScreen.SceneSetup), Targets.SceneSetupRequested),
                PressCell(Targets.SceneParamsHeightDown, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightDown),
                PressCell(Targets.SceneParamsHeightUp, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightUp),
                PressCell(Targets.SceneParamsHeightBySensor, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightBySensor),
                PressCell(Targets.SceneParamsDiagonalMode, S(PreGameScreen.SceneParams), Targets.SceneParamsDiagonalMode));
            AddSceneRow(rows, S(PreGameScreen.SceneSetup),
                PressCell(Targets.SceneSetupDiagonalStepPrefix, S(PreGameScreen.SceneSetup), Targets.SceneSetupDiagonalStepPrefix),
                PressCell(Targets.SceneSetupNext, S(PreGameScreen.SceneSetup), Targets.SceneSetupNext),
                PressCell(Targets.SceneSetupReady, S(PreGameScreen.SceneSetup), Targets.SceneSetupReady),
                PressCell(Targets.SceneSetupRetry, S(PreGameScreen.SceneSetup), Targets.SceneSetupRetry),
                PressCell(Targets.SceneSetupRestart, S(PreGameScreen.SceneSetup), Targets.SceneSetupRestart),
                PressCell(Targets.SceneSetupKeep, S(PreGameScreen.SceneSetup), Targets.SceneSetupKeep),
                BridgeCell(Targets.SceneSetupFinish, PreGameScreen.SceneSetup, Targets.SceneSetupFinish));
            return rows;
        }

        /// <summary>Строка экрана из клеток Press: ключ клетки — (Press, цель).</summary>
        private static void AddSceneRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows,
            FlowState screen,
            params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
        {
            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>();
            foreach (var cell in cells)
            {
                row.Add(cell.Key, cell.Value);
            }

            rows.Add(screen, row);
        }
    }
}
