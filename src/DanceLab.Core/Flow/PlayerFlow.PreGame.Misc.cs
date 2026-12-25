// T111f5d2a2: семейство Misc — строки Press до игры: обучение и настройка
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты facts-t111f5d2-raise.md,
// разделы 1 и 3). Клетка на каждом экране, где кнопка показана; экран после действия
// указан, только если переход один и безусловный, иначе строка-мост: тот же экран,
// путь решает действие. Имя действия равно ключу цели, у строителя — приставка
// с двоеточием (образец: строки ступени Play, PlayerFlow.PlayScreens.cs).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Misc (обучение и настройка) в виде
    /// «экран → (ключ строки → варианты строк)».</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameMiscRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            void AddRow(FlowState screen, params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
            {
                var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
                foreach (var cell in cells)
                {
                    row.Add(cell.Key, cell.Value);
                }

                rows.Add(screen, row);
            }

            // Главное меню: «Обучение» — после действия состояние шага Tutorial.Point
            // (T111f4f: OpenTutorial -> StartTutorialStep(Point), TutorialFeature.cs:191;
            // ранний выход OpenTutorial — инвариант режима и ступени, у видимой кнопки они
            // всегда выполнены); «Настройки» — подписка прямо зовёт
            // Show(PreGameScreen.Settings) (MainWindow.Flow.Misc.cs:21), цель — шаг Hold:
            // показ экрана ставит первую страницу (T111f4, PreGameChrome.Settings.cs).
            AddRow(S(PreGameScreen.Menu),
                PressCell(Targets.TutorialOpen, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.TutorialOpen),
                PressCell(Targets.SettingsOpen, PreGameSteps.State(PreGameScreen.Settings, "Hold"), Targets.SettingsOpen));

            // Экран обучения (T111f4f, specs/player/trial-pregame-states.md, таблица
            // «Обучение»): строки шагов. «Пропустить» на каждом из семи шагов ведёт целью
            // «Вход» (псевдоцель «Вход», спека строка 72): варианты в порядке таблицы —
            // сцена без экрана (предложение настройки), сцена с экраном (проверка точками),
            // без условия главное меню; путь после FinishTutorial решает прежний код
            // (TutorialFeature.cs:403-425). Поправка контракта (T111f4f): вариант с
            // TutorialDue снят — обучение только что пройдено или пропущено, FinishTutorial
            // показывает меню и зовёт OpenSceneCheckAfterLogin, заново оно не открывается.
            // Покачивание («нет») ведёт в шаг Stop только на шаге Shake, действием
            // Tutorial.Step. Клетка Back (Menu, HeaderBack) остаётся в строке экрана
            // (PlayerFlow.Screens.cs) и действует на всех шагах: её копирует в шаги
            // сборщик (ExpandStepRows).
            // T111f4f (часть b): переходы между шагами идут событиями — фича подаёт Elapsed
            // (таймер точки), TutorialStepDone (шаги «да») и StopPoseFired (поза остановки
            // на шаге Stop), строка шага условиями TutorialNext* выбирает следующий
            // включённый шаг плана, без условия — Shake (действие всех вариантов шага
            // Tutorial.Step). На Shake клетку события не получают: покачивание («нет»)
            // ведёт строкой Cancel, других источников шага нет.
            var tutorialSkip = StepCell(CommandKind.Press, Targets.TutorialSkip,
                (PreGameGuards.SceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), Targets.TutorialFinish),
                (PreGameGuards.SceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), Targets.TutorialFinish),
                (null, S(PreGameScreen.Menu), Targets.TutorialFinish));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), tutorialSkip,
                StepCell(CommandKind.Elapsed, null,
                    (PreGameGuards.TutorialNextNod, PreGameSteps.State(PreGameScreen.Tutorial, "Nod"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextSideArm, PreGameSteps.State(PreGameScreen.Tutorial, "SideArm"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextFoot, PreGameSteps.State(PreGameScreen.Tutorial, "Foot"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextHold, PreGameSteps.State(PreGameScreen.Tutorial, "Hold"), Targets.TutorialStep),
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Nod"), tutorialSkip,
                StepCell(CommandKind.TutorialStepDone, null,
                    (PreGameGuards.TutorialNextSideArm, PreGameSteps.State(PreGameScreen.Tutorial, "SideArm"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextFoot, PreGameSteps.State(PreGameScreen.Tutorial, "Foot"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextHold, PreGameSteps.State(PreGameScreen.Tutorial, "Hold"), Targets.TutorialStep),
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "SideArm"), tutorialSkip,
                StepCell(CommandKind.TutorialStepDone, null,
                    (PreGameGuards.TutorialNextFoot, PreGameSteps.State(PreGameScreen.Tutorial, "Foot"), Targets.TutorialStep),
                    (PreGameGuards.TutorialNextHold, PreGameSteps.State(PreGameScreen.Tutorial, "Hold"), Targets.TutorialStep),
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Foot"), tutorialSkip,
                StepCell(CommandKind.TutorialStepDone, null,
                    (PreGameGuards.TutorialNextHold, PreGameSteps.State(PreGameScreen.Tutorial, "Hold"), Targets.TutorialStep),
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Hold"), tutorialSkip,
                StepCell(CommandKind.TutorialStepDone, null,
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Shake"), tutorialSkip,
                StepCell(CommandKind.Cancel, null,
                    (null, PreGameSteps.State(PreGameScreen.Tutorial, "Stop"), Targets.TutorialStep)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Tutorial, "Stop"), tutorialSkip,
                StepCell(CommandKind.StopPoseFired, null,
                    (PreGameGuards.SceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), Targets.TutorialFinish),
                    (PreGameGuards.SceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), Targets.TutorialFinish),
                    (null, S(PreGameScreen.Menu), Targets.TutorialFinish)));

            // Экран настроек (T111f4c, specs/player/trial-pregame-states.md, «Настройки, ряд
            // ракурса»): кнопки страниц и кнопки страниц ведут именованными шагами (строки
            // шагов ниже). Строки Cancel и Back экрана (PlayerFlow.Screens.cs:49-51, ShowMenu
            // и HeaderBack) остаются в строке экрана и на обоих шагах: их копирует в шаг
            // сборщик (ExpandStepRows, PlayerFlow.PreGameSteps.cs).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Settings, "Hold"),
                PressCell(Targets.SettingsMethodsPage, PreGameSteps.State(PreGameScreen.Settings, "Methods"), Targets.SettingsMethodsPage),
                PressCell(Targets.SettingsHoldStepPrefix, PreGameSteps.State(PreGameScreen.Settings, "Hold"), Targets.SettingsHoldStepPrefix));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Settings, "Methods"),
                PressCell(Targets.SettingsHoldPage, PreGameSteps.State(PreGameScreen.Settings, "Hold"), Targets.SettingsHoldPage),
                PressCell(Targets.SettingsMethodTogglePrefix, PreGameSteps.State(PreGameScreen.Settings, "Methods"), Targets.SettingsMethodTogglePrefix));

            return rows;
        }
    }
}
