// T111f1+T111f2c1+T111f3a2: таблица переходов уровня экранов до игры и ступени Play
// (specs/player/architecture.md, Contract «Ядро: автомат состояний»; строки ступени
// Play — specs/player/play-states.md) — сегодняшнее поведение «да», «нет» и «назад».
// Таблица собрана из частей, чтобы параллельные задачи добавляли строки в разные файлы:
// строки экранов до игры — PlayerFlow.Screens.cs, строки ступени Play — PlayerFlow.Play*.cs;
// этот файл один раз при первом обращении собирает Table, Actions, Guards и States по всем
// частям. Ключ строки — FlowKey: вид команды, для Press — цель (К8); Press-строки ступени
// Play есть (T111f3a), цели нажатия экранов до игры — T111f5b. Cancel на экранах
// без вопроса — сегодняшнее «нет» покачиванием как «назад» (OnGestureShake, ветки 6-14);
// строки Back (ключ (Back, null)) — кнопка «‹ Назад» шапки: GoBack()
// (PreGameChrome.cs:4404-4456) на экранах с безусловным выходом зовёт Show(...) одного
// экрана — действие одной строкой HeaderBack; условные выходы — строки Cancel и Back
// шагов: Camera (возврат по ряду — CameraRowBack), Profiles (закрытие туда, откуда
// открыт, ProfileReturnScreen), ProfileEdit (путь решают editBack и editBackCloses)
// (T111f4k3a: регистрации мостов Legacy… сняты). Цель, равная самому состоянию (мосты
// Legacy…), состояние не меняет — исполняется только действие: у моста путь решает
// прежний код окна (принцип 11, К2). Menu в этом файле строк не имеет: строки меню приносят семейства Record и Profiles (T111f5d2a2);
// строка экрана Login с мостами LegacyHeadYes и LegacyHeadNo снята (T111f4k2): кивок и
// покачивание на входе ведут строки шагов Counting и Question. Tutorial и SceneSetup
// до T111f4 держали «да» и «нет» экрана-вопроса мостами (LegacyHeadYes, LegacyHeadNo),
// Tutorial ещё и покачивание (LegacyTutorialShake); ответ головой ведут Confirm и Cancel
// строк шагов (T111f4k3a).
// Retry остаётся в CommandKind для шагов настройки сцены (отдельная задача), строк в
// таблице нет. Изменение architecture-change.md, этап A (задача A1): на каждый ключ
// — упорядоченный список вариантов строк, применяемая строка идёт первой; на этапе A
// каждый ключ держит ровно один вариант с пустым условием. Шаги экранов до игры
// (T111f4, specs/player/pregame-states.md): строка экрана копируется в каждый
// его шаг при сборке; строка шага, объявленная семейством, заменяет клетку экрана
// с тем же ключом (ExpandStepRows, PlayerFlow.PreGameSteps.cs).

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Таблица переходов игры и списки действий, условий и состояний — единый
    /// источник (принцип 7). Таблица собирается из частей один раз при первом обращении:
    /// экраны до игры — PlayerFlow.Screens.cs, ступень Play — PlayerFlow.Play*.cs
    /// (T111f3a2); внешняя поверхность не меняется (T111f2c1). На каждый ключ —
    /// упорядоченный список вариантов строк (изменение architecture-change.md,
    /// этап A); применяется первый вариант с истинным условием.
    /// </summary>
    public static partial class PlayerFlow
    {
        private static FlowState S(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        /// <summary>Строка из клеток: ключ клетки — (вид, null) для всех видов, кроме Press
        /// (Press-клетки с целью — строки ступени Play, T111f3a; цели нажатия экранов до
        /// игры — T111f5b). На каждый ключ кладётся список ровно из одной строки (этап A:
        /// вариантов у клетки пока нет). Пометка Bridge по приставке Legacy снята
        /// (T111f4k2): строк-мостов Legacy… в таблице больше нет.</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> Row(
            params (CommandKind Kind, FlowState To, string Action)[] cells)
        {
            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
            foreach (var cell in cells)
            {
                // не-Press: цель в ключ не входит (Send её тоже отбрасывает)
                row.Add(
                    new FlowKey(cell.Kind, null),
                    new[] { new FlowEdge(null, cell.To, cell.Action) });
            }

            return row;
        }

        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> TableData;

        static PlayerFlow()
        {
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            foreach (var pair in ScreensRows)
            {
                table.Add(pair.Key, pair.Value);
            }

            // строки Press до игры (T111f5d2a): семейства сливаются сборщиком, результат
            // вливается в таблицу; у экрана без строк строка создаётся, у остальных ключи
            // добавляются к существующим; повтор ключа на одном экране — ошибка сборки.
            // С пустыми наборами семейств таблица прежняя.
            foreach (var pair in MergePreGameFamilies(PreGameFamilies()))
            {
                if (table.ContainsKey(pair.Key))
                {
                    table[pair.Key] = MergeScreenRow(pair.Key, table[pair.Key], ScreensFamily, pair.Value, PreGameFamily);
                }
                else
                {
                    table.Add(pair.Key, pair.Value);
                }
            }

            // шаги экранов до игры (T111f4a): копия строки экрана в каждый шаг, поверх —
            // клетки шага, объявленные семействами
            ExpandStepRows(table);

            foreach (var pair in PlayRows)
            {
                table.Add(pair.Key, pair.Value);
            }

            TableData = table;
            Actions = CollectActions();
            Guards = CollectGuards();
            States = CollectStates();
        }

        /// <summary>Таблица вариантов переходов: состояние → (ключ строки → список строк,
        /// применяемая строка первая).</summary>
        public static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Table
        {
            get { return TableData; }
        }

        /// <summary>Имена действий, которые называет таблица; собраны из неё же — второго списка нет.</summary>
        public static IReadOnlyList<string> Actions { get; }

        /// <summary>Имена условий, которые называет таблица; собраны из неё же — второго
        /// списка нет (Guard строки — имя из этого списка или null, условия нет); на этапе A
        /// изменения (architecture-change.md) список пуст.</summary>
        public static IReadOnlyList<string> Guards { get; }

        /// <summary>Все состояния уровня экранов: 24 экрана до игры с пустым шагом, 48 шагов
        /// экранов с шагами (T111f4a) и 14 именованных шагов ступени Play (корня у ступени
        /// Play больше нет, T111f3b0); собираются по ключам собранной таблицы, состояния
        /// без строк тоже (Menu).</summary>
        public static IReadOnlyList<FlowState> States { get; }

        // Состояния без строк в этом файле: Menu (его строки приносят семейства Record и Profiles, T111f5d2a2).
        private static readonly FlowState[] RowlessStates = { S(PreGameScreen.Menu) };

        private static IReadOnlyList<FlowState> CollectStates()
        {
            var states = new List<FlowState>();
            AppendKeys(states, TableData);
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
            IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows)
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
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (!names.Contains(edge.Action))
                        {
                            names.Add(edge.Action);
                        }
                    }
                }
            }

            return names;
        }

        private static IReadOnlyList<string> CollectGuards()
        {
            var names = new List<string>();
            foreach (var row in TableData.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.Guard != null && !names.Contains(edge.Guard))
                        {
                            names.Add(edge.Guard);
                        }
                    }
                }
            }

            return names;
        }
    }
}
