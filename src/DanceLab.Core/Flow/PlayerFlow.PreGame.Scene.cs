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
// T111f4c: кнопки полосы «Параметров сцены» ушли из строки экрана на свои шаги
// (Diagonal, Height, NoScene); на шаге NoScene кивок (Confirm) и «Настроить сцену»
// ведут полную настройку с шага Diagonal; мост Confirm строки экрана снят
// (PlayerFlow.Screens.cs); клетка входа Menu (SceneParams.Open) двухвариантная:
// сцены нет — шаг NoScene, иначе диагональ (SceneParamsEntry).
// T111f4 (часть e): быстрая проверка ведётся строками состояния шага: приём точки —
// событие SceneCheckPoint из тика фичи, итог на Point3 выбирает условие
// SceneCheckPassed, автоуход итога — событие Elapsed часов проверки (образец —
// часть b, обучение); кивок и покачивание на NoScreen и Failed ведут строки шагов,
// мосты LegacyHeadYes/LegacyHeadNo строки экрана сняты (PlayerFlow.Screens.cs);
// «Позже» — обычная клетка Press в меню, мост снят.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Scene (сцена) в виде
    /// «экран или шаг → (ключ строки → варианты строк)»: Menu 3 клетки (вход на
    /// «Параметры сцены» двухвариантный), SceneCheck 1, строки шагов быстрой проверки
    /// 11 вариантов на шести шагах (NoScreen 3, Point1 1, Point2 1, Point3 2, Failed 3,
    /// Done 1; T111f4, часть e), строки шагов «Параметров сцены»
    /// 10 клеток на трёх шагах (NoScene 2, Diagonal 3, Height 5), строки шагов SceneSetup
    /// 21 вариант на семи шагах; целей Press по именам 18 (SceneSetup.Requested на Menu,
    /// NoScreen, Failed и NoScene, остальные без повторов).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Строки Press семейства Scene: кнопки проверки сцены, параметров,
        /// полной настройки и пункты меню сцены.</summary>
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameSceneRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            AddSceneRow(rows, S(PreGameScreen.Menu),
                SceneParamsEntry(Targets.SceneParamsOpen), // T111f4c: вход двухвариантный (NoScene при «сцены нет», иначе диагональ)
                PressCell(Targets.SceneSetupRequested, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested),
                PressCell(Targets.Scene3dOpen, S(PreGameScreen.Scene3d), Targets.Scene3dOpen));
            // T111f4 (часть e): строка экрана SceneCheck — только «Позже» и Back (Back в
            // PlayerFlow.Screens.cs): кнопка «Позже» есть на всех шагах, строку экрана
            // сборщик копирует в шаги (ExpandStepRows); мост снят — клетка обычная,
            // ведёт в меню. Клетка SceneSetup.Requested ушла на шаги NoScreen и Failed:
            // кнопка «Настроить сцену» есть только на них. Кивок и покачивание ведут
            // строки шагов (PlayerFlow.Screens.cs: мосты LegacyHeadYes/LegacyHeadNo сняты).
            AddSceneRow(rows, S(PreGameScreen.SceneCheck),
                PressCell(Targets.SceneCheckSkipped, S(PreGameScreen.Menu), Targets.SceneCheckSkipped));

            // Строки шагов быстрой проверки (T111f4, часть e, specs/player/trial-pregame-states.md,
            // «Быстрая проверка (экран SceneCheck)»): приём точки идёт событием
            // SceneCheckPoint (фича подаёт его из тика), шаг ведёт действие строки; на Point3
            // два варианта — условие SceneCheckPassed (средняя ошибка в допуске) ведёт на Done,
            // без условия на Failed; автоуход итога — событие Elapsed часов проверки (часть b:
            // образец обучения). На NoScreen и Failed кивок (Confirm) и покачивание (Cancel)
            // ведут полную настройку и меню строками, как раньше вели мосты ответа вида.
            AddStepRow(rows, SceneCheckStep("NoScreen"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Menu), Targets.SceneCheckSkipped)),
                StepCell(CommandKind.Press, Targets.SceneSetupRequested, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)));
            AddStepRow(rows, SceneCheckStep("Point1"),
                StepCell(CommandKind.SceneCheckPoint, null, (null, SceneCheckStep("Point2"), Targets.SceneCheckPointTaken)));
            AddStepRow(rows, SceneCheckStep("Point2"),
                StepCell(CommandKind.SceneCheckPoint, null, (null, SceneCheckStep("Point3"), Targets.SceneCheckPointTaken)));
            AddStepRow(rows, SceneCheckStep("Point3"),
                StepCell(CommandKind.SceneCheckPoint, null,
                    (PreGameGuards.SceneCheckPassed, SceneCheckStep("Done"), Targets.SceneCheckPassed),
                    (null, SceneCheckStep("Failed"), Targets.SceneCheckFailed)));
            AddStepRow(rows, SceneCheckStep("Failed"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Menu), Targets.SceneCheckSkipped)),
                StepCell(CommandKind.Press, Targets.SceneSetupRequested, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)));
            AddStepRow(rows, SceneCheckStep("Done"),
                StepCell(CommandKind.Elapsed, null, (null, S(PreGameScreen.Menu), Targets.SceneCheckSkipped)));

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

            // Строки шагов «Параметров сцены» (T111f4c, «Параметры сцены»): кнопки полосы
            // ушли из строки экрана на свои шаги; на шаге NoScene кивок (Confirm) и кнопка
            // «Настроить сцену» ведут полную настройку с шага Diagonal; на Diagonal и Height
            // клетки SceneSetup.Requested нет (кнопки на этих шагах нет). Cancel и Back
            // остаются в строке экрана: сборщик копирует их в шаги
            // (ExpandStepRows, PlayerFlow.PreGameSteps.cs).
            AddStepRow(rows, SceneParamsStep("NoScene"),
                StepCell(CommandKind.Confirm, null, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)),
                StepCell(CommandKind.Press, Targets.SceneSetupRequested, (null, SceneSetupStep("Diagonal"), Targets.SceneSetupRequested)));
            AddStepRow(rows, SceneParamsStep("Diagonal"),
                StepCell(CommandKind.Press, Targets.SceneParamsHeight, (null, SceneParamsStep("Height"), Targets.SceneParamsHeight)),
                StepCell(CommandKind.Press, Targets.SceneParamsDiagonalStepPrefix, (null, SceneParamsStep("Diagonal"), Targets.SceneParamsDiagonalStepPrefix)),
                StepCell(CommandKind.Press, Targets.SceneParamsSave, (null, SceneParamsStep("Diagonal"), Targets.SceneParamsSave)));
            AddStepRow(rows, SceneParamsStep("Height"),
                StepCell(CommandKind.Press, Targets.SceneParamsDiagonalMode, (null, SceneParamsStep("Diagonal"), Targets.SceneParamsDiagonalMode)),
                StepCell(CommandKind.Press, Targets.SceneParamsHeightDown, (null, SceneParamsStep("Height"), Targets.SceneParamsHeightDown)),
                StepCell(CommandKind.Press, Targets.SceneParamsHeightUp, (null, SceneParamsStep("Height"), Targets.SceneParamsHeightUp)),
                StepCell(CommandKind.Press, Targets.SceneParamsHeightBySensor, (null, SceneParamsStep("Height"), Targets.SceneParamsHeightBySensor)),
                StepCell(CommandKind.Press, Targets.SceneParamsSave, (null, SceneParamsStep("Height"), Targets.SceneParamsSave)));
            return rows;
        }

        /// <summary>Состояние шага настройки сцены (T111f4d): имена шагов —
        /// PreGameSteps.SceneSetupSteps.</summary>
        private static FlowState SceneSetupStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneSetup, step);
        }

        /// <summary>Состояние шага «Параметров сцены» (T111f4c): имена шагов —
        /// PreGameSteps.SceneParamsSteps.</summary>
        private static FlowState SceneParamsStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneParams, step);
        }

        /// <summary>Состояние шага быстрой проверки (T111f4, часть e): имена шагов —
        /// PreGameSteps.SceneCheckSteps.</summary>
        private static FlowState SceneCheckStep(string step)
        {
            return PreGameSteps.State(PreGameScreen.SceneCheck, step);
        }

        /// <summary>Клетка входа на «Параметры сцены» (T111f4c, «Вход на экран»): сцены нет —
        /// шаг NoScene (полоса «Настроить сцену»), иначе диагональ: при показе экрана полоса
        /// сбрасывается (RebuildSceneParams ставит sceneParamsHeightBand = false). Оба
        /// варианта зовут действие той же цели; порядок вариантов: условие
        /// PreGameGuards.SceneParamsNoScene на данных вида (HasScene), без условия вторым.</summary>
        private static KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>> SceneParamsEntry(string target)
        {
            return new KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>(
                new FlowKey(CommandKind.Press, target),
                new[]
                {
                    new FlowEdge(PreGameGuards.SceneParamsNoScene, SceneParamsStep("NoScene"), target),
                    new FlowEdge(null, SceneParamsStep("Diagonal"), target),
                });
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
