// T111f5d2a2 + T111f4d: семейство Scene — строки Press до игры: сцена
// (specs/player/trial-architecture.md, пункт T111f5d2a2; specs/player/trial-pregame-states.md,
// «Настройка сцена»; факты knowledge/status/reports/facts-t111f4-scene.md).
// T111f4d: команды настройки сцены ведутся строками состояния шага: строки шагов
// объявлены StepCell/AddStepRow (PreGameSteps.State(SceneSetup, шаг)), клетки кнопок,
// видимых на одном шаге, ушли из строки экрана SceneSetup на свои шаги; клетки
// SceneSetup.Requested целятся в шаг Diagonal (настройка открывается с него).
// На Diagonal, Ready, Retry и Done команды Cancel строки не имеют. Часть b1: часы
// настройки подают Elapsed (выдержка места, конец паузы круга, автоуход итога), шаг
// экрана меняет действие строки. Часть b2: решатель полной настройки подаёт SceneSolved
// с исходом в TargetId, пять строк шага Points с условиями ведут к действиям шага-цели.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Scene (сцена) в виде
    /// «экран или шаг → (ключ строки → варианты строк)»: Menu 3 клетки, SceneCheck 2,
    /// SceneParams 8, строки шагов SceneSetup 21 вариант на семи шагах; целей
    /// по именам 22 (SceneSetup.Requested на трёх экранах, остальные без повторов).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки Press семейства Scene: кнопки проверки сцены, параметров,
        /// полной настройки и пункты меню сцены.</summary>
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameSceneRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            AddSceneRow(rows, S(PreGameScreen.Menu),
                PressCell(Targets.SceneParamsOpen, S(PreGameScreen.SceneParams), Targets.SceneParamsOpen),
                PressCell(Targets.SceneSetupRequested, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested),
                PressCell(Targets.Scene3dOpen, S(PreGameScreen.Scene3d), Targets.Scene3dOpen));
            AddSceneRow(rows, S(PreGameScreen.SceneCheck),
                BridgeCell(Targets.SceneCheckSkipped, PreGameScreen.SceneCheck, Targets.SceneCheckSkipped),
                PressCell(Targets.SceneSetupRequested, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested));
            AddSceneRow(rows, S(PreGameScreen.SceneParams),
                PressCell(Targets.SceneParamsDiagonalStepPrefix, S(PreGameScreen.SceneParams), Targets.SceneParamsDiagonalStepPrefix),
                PressCell(Targets.SceneParamsHeight, S(PreGameScreen.SceneParams), Targets.SceneParamsHeight),
                PressCell(Targets.SceneParamsSave, S(PreGameScreen.SceneParams), Targets.SceneParamsSave),
                PressCell(Targets.SceneSetupRequested, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested),
                PressCell(Targets.SceneParamsHeightDown, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightDown),
                PressCell(Targets.SceneParamsHeightUp, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightUp),
                PressCell(Targets.SceneParamsHeightBySensor, S(PreGameScreen.SceneParams), Targets.SceneParamsHeightBySensor),
                PressCell(Targets.SceneParamsDiagonalMode, S(PreGameScreen.SceneParams), Targets.SceneParamsDiagonalMode));

            // Строки шагов настройки сцены (T111f4d, «Настройка сцены»): Confirm заменяет
            // клетку экрана на своём шаге, Press-клетки кнопок полосы объявлены на своих
            // шагах; у Confirm на AccuracyLow один вариант с условием AccuracyLowNodAllowed.
            // Часть b1: клетки Elapsed часов — выдержка места, конец паузы круга и автоуход
            // итога ведутся строками, часы пишут данные и подают событие.
            AddStepRow(rows, SceneSetupStep("Diagonal"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Ready"), Targets.SceneSetupNext)),
                StepCell(CommandKind.Press, Targets.SceneSetupNext, (null, SceneSetupStep("Ready"), Targets.SceneSetupNext)),
                StepCell(CommandKind.Press, Targets.SceneSetupDiagonalStepPrefix, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupDiagonalStepPrefix)));
            AddStepRow(rows, SceneSetupStep("Ready"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Points"), Targets.SceneSetupPoints)),
                StepCell(CommandKind.Press, Targets.SceneSetupReady, (null, SceneSetupStep("Points"), Targets.SceneSetupPoints)));
            AddStepRow(rows, SceneSetupStep("Place"),
                StepCell(CommandKind.Elapsed, null, (null, SceneSetupStep("Points"), Targets.SceneSetupPoints)));
            AddStepRow(rows, SceneSetupStep("Points"),
                StepCell(CommandKind.Elapsed, null, (PreGameGuards.SceneSetupPauseOver, SceneSetupStep("Place"), Targets.SceneSetupSecondRound)),
                StepCell(CommandKind.SceneSolved, null,
                    (PreGameGuards.SceneSolvedRetry, SceneSetupStep("Retry"), Targets.SceneSetupRetry),
                    (PreGameGuards.SceneSolvedPlace, SceneSetupStep("Place"), Targets.SceneSetupPlace),
                    (PreGameGuards.SceneSolvedSaved, SceneSetupStep("Done"), Targets.SceneSetupDone),
                    (PreGameGuards.SceneSolvedSecondRound, SceneSetupStep("Points"), Targets.SceneSetupRoundPause),
                    (PreGameGuards.SceneSolvedAccuracyLow, SceneSetupStep("AccuracyLow"), Targets.SceneSetupAccuracyLow)));
            AddStepRow(rows, SceneSetupStep("Retry"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Points"), Targets.SceneSetupPoints)),
                StepCell(CommandKind.Press, Targets.SceneSetupRetry, (null, SceneSetupStep("Points"), Targets.SceneSetupPoints)));
            AddStepRow(rows, SceneSetupStep("AccuracyLow"),
                StepCell(CommandKind.Confirm, null, (PreGameGuards.AccuracyLowNodAllowed, SceneSetupStep("Ready"), Targets.SceneSetupRestart)),
                StepCell(CommandKind.Press, Targets.SceneSetupRestart, (null, SceneSetupStep("Ready"), Targets.SceneSetupRestart)),
                StepCell(CommandKind.Cancel, null, (null, SceneSetupStep("Done"), Targets.SceneSetupKeep)),
                StepCell(CommandKind.Press, Targets.SceneSetupKeep, (null, SceneSetupStep("Done"), Targets.SceneSetupKeep)));
            AddStepRow(rows, SceneSetupStep("Done"),
                StepCell(CommandKind.Confirm, null, (null, S(PreGameScreen.Menu), Targets.SceneSetupFinish)),
                StepCell(CommandKind.Press, Targets.SceneSetupFinish, (null, S(PreGameScreen.Menu), Targets.SceneSetupFinish)),
                StepCell(CommandKind.Elapsed, null, (null, S(PreGameScreen.Menu), Targets.SceneSetupFinish)));
            return rows;
        }

        /// <summary>Состояние шага настройки сцены (T111f4d): имена шагов —
        /// PreGameSteps.SceneSetupSteps.</summary>
        private static FlowState SceneSetupStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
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
