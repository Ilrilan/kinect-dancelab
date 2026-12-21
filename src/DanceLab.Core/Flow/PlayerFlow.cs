// T111f1+T111f2c1+T111f3a2: таблица переходов уровня экранов до игры и ступени Play
// (specs/player/trial-architecture.md, Contract «Ядро: автомат состояний»; строки ступени
// Play — specs/player/trial-play-states.md) — сегодняшнее поведение «да», «нет» и «назад».
// Таблица собрана из частей, чтобы параллельные задачи добавляли строки в разные файлы:
// строки экранов до игры — PlayerFlow.Screens.cs, строки ступени Play — PlayerFlow.Play*.cs;
// этот файл один раз при первом обращении собирает Table, Actions и States по всем частям.
// Ключ строки — FlowKey: вид команды, для Press — цель (К8); Press-строки ступени Play есть
// (T111f3a), цели нажатия экранов до игры — T111f5b. Cancel на экранах
// без вопроса — сегодняшнее «нет» покачиванием как «назад» (OnGestureShake, ветки 6-14);
// строки Back (ключ (Back, null)) — кнопка «‹ Назад» шапки: GoBack()
// (PreGameChrome.cs:4404-4456) на экранах с безусловным выходом зовёт Show(...) одного
// экрана — действие одной строкой HeaderBack; условные выходы — мосты Legacy…: Camera
// (возврат по ряду — CameraRowBack), Profiles (закрытие туда, откуда открыт,
// ProfileReturnScreen), ProfileEdit (путь решают editBack и editBackCloses). Цель, равная
// самому состоянию (мосты Legacy…), состояние не меняет — исполняется только действие:
// у моста путь решает прежний код окна (принцип 11, К2). Menu строк не имеет: ключом
// таблицы не является; Login стал ключом — его Confirm и Cancel ведут в то же состояние
// мостами LegacyHeadYes и LegacyHeadNo, внутренние шаги входа — отдельная задача (T111f4).
// Tutorial и SceneSetup до T111f4 держат «да» и «нет» экрана-вопроса мостами
// (LegacyHeadYes, LegacyHeadNo); у Tutorial, кроме того, покачивание (LegacyTutorialShake).
// Retry остаётся в CommandKind для шагов настройки сцены (отдельная задача), строк в
// таблице нет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>
    /// Таблица переходов пробы игрока и списки действий и состояний — единый источник
    /// (принцип 7). Таблица собирается из частей один раз при первом обращении: экраны до
    /// игры — PlayerFlow.Screens.cs, ступень Play — PlayerFlow.Play*.cs (T111f3a2); внешняя
    /// поверхность не меняется (T111f2c1).
    /// </summary>
    public static partial class PlayerFlow
    {
        private static FlowState S(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        /// <summary>Строка из клеток: ключ клетки — (вид, null) для всех видов, кроме Press
        /// (Press-клетки с целью — строки ступени Play, T111f3a; цели нажатия экранов до
        /// игры — T111f5b).</summary>
        private static IReadOnlyDictionary<FlowKey, FlowEdge> Row(
            params (CommandKind Kind, FlowState To, string Action)[] cells)
        {
            var row = new Dictionary<FlowKey, FlowEdge>(cells.Length);
            foreach (var cell in cells)
            {
                // не-Press: цель в ключ не входит (Send её тоже отбрасывает)
                row.Add(new FlowKey(cell.Kind, null), new FlowEdge(cell.To, cell.Action));
            }

            return row;
        }

        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> TableData;

        static PlayerFlow()
        {
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>>();
            foreach (var pair in ScreensRows)
            {
                table.Add(pair.Key, pair.Value);
            }

            foreach (var pair in PlayRows)
            {
                table.Add(pair.Key, pair.Value);
            }

            TableData = table;
            Actions = CollectActions();
            States = CollectStates();
        }

        /// <summary>Таблица переходов: состояние → (ключ строки → строка).</summary>
        public static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> Table
        {
            get { return TableData; }
        }

        /// <summary>Имена действий, которые называет таблица; собраны из неё же — второго списка нет.</summary>
        public static IReadOnlyList<string> Actions { get; }

        /// <summary>Все состояния уровня экранов: 24 экрана до игры с пустым шагом и
        /// 14 именованных шагов ступени Play (корня у ступени Play больше нет, T111f3b0);
        /// собираются по всем частям таблицы, состояния без строк тоже (Menu).</summary>
        public static IReadOnlyList<FlowState> States { get; }

        // Состояния без строк: Menu — ключом таблицы не является (шапка файла).
        private static readonly FlowState[] RowlessStates = { S(PreGameScreen.Menu) };

        private static IReadOnlyList<FlowState> CollectStates()
        {
            var states = new List<FlowState>();
            AppendKeys(states, ScreensRows);
            AppendKeys(states, PlayRows);
            foreach (var state in RowlessStates)
            {
                if (!states.Contains(state))
                {
                    states.Add(state);
                }
            }

            return states;
        }

        private static void AppendKeys(
            List<FlowState> states,
            IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> rows)
        {
            foreach (var key in rows.Keys)
            {
                if (!states.Contains(key))
                {
                    states.Add(key);
                }
            }
        }

        private static IReadOnlyList<string> CollectActions()
        {
            var names = new List<string>();
            foreach (var row in TableData.Values)
            {
                foreach (var edge in row.Values)
                {
                    if (!names.Contains(edge.Action))
                    {
                        names.Add(edge.Action);
                    }
                }
            }

            return names;
        }
    }
}
