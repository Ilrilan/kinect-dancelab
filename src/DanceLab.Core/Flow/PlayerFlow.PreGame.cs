// T111f5d2a: сборщик строк Press до игры (specs/player/trial-architecture.md, пункт
// T111f5d2a). Строки Press объявляются по семействам в PlayerFlow.PreGame.<семейство>.cs;
// этот файл собирает наборы семейств (PreGameFamilies), сливает их в один словарь
// (MergePreGameFamilies) и строит клетки строк Press (PressCell). Вливание результата
// в таблицу делает статический конструктор PlayerFlow.cs через MergeScreenRow: у экрана
// без строк (Menu) строка создаётся, у остальных ключи добавляются к существующим
// (Confirm, Cancel, Back из PlayerFlow.Screens.cs); повтор ключа на одном экране —
// InvalidOperationException с именем экрана, ключа и обоих семейств. Поведение игры не
// меняется: с пустыми наборами семейств таблица прежняя.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Часть таблицы: сборка строк Press до игры по семействам и помощники
    /// слияния (T111f5d2a).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Имя семейства существующих строк экранов (PlayerFlow.Screens.cs):
        /// называется в ошибке повтора ключа.</summary>
        private const string ScreensFamily = "Screens";

        /// <summary>Имя слитого набора строк Press до игры (PlayerFlow.PreGame.*.cs):
        /// называется в ошибке повтора ключа.</summary>
        private const string PreGameFamily = "PreGame";

        /// <summary>Наборы семейств до игры: имя семейства и его строки Press в виде
        /// «экран → (ключ строки → варианты строк)». Настоящие имена и строки приносят
        /// задачи семейств (T111f5d2a d…h), каждая только в своих файлах.</summary>
        private static (string Family, IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Rows)[] PreGameFamilies()
        {
            return new (string, IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>)[]
            {
                ("Record", PreGameRecordRows()),
                ("Login", PreGameLoginRows()),
                ("Profiles", PreGameProfilesRows()),
                ("Scene", PreGameSceneRows()),
                ("Misc", PreGameMiscRows()),
            };
        }

        /// <summary>Копия строки экрана: правится копия, вход не меняется (конструктор
        /// копии Dictionary принимает IDictionary, IReadOnlyDictionary не подходит).</summary>
        private static Dictionary<FlowKey, IReadOnlyList<FlowEdge>> CopyRow(IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> source)
        {
            var copy = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>();
            foreach (var item in source)
            {
                copy.Add(item.Key, item.Value);
            }

            return copy;
        }

        /// <summary>Слияние наборов семейств в один словарь «экран → (ключ → варианты)».
        /// Входные наборы не меняются; повтор ключа на одном экране —
        /// InvalidOperationException с именем экрана, ключа и обоих семейств.</summary>
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> MergePreGameFamilies(
            params (string Family, IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Rows)[] families)
        {
            var merged = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            var owners = new Dictionary<FlowState, Dictionary<FlowKey, string>>();
            foreach (var (family, rows) in families)
            {
                foreach (var pair in rows)
                {
                    if (!merged.ContainsKey(pair.Key))
                    {
                        var firstOwners = new Dictionary<FlowKey, string>();
                        foreach (var key in pair.Value.Keys)
                        {
                            firstOwners.Add(key, family);
                        }

                        merged.Add(pair.Key, pair.Value);
                        owners.Add(pair.Key, firstOwners);
                        continue;
                    }

                    // экран уже собран из других семейств: повтор ключа — ошибка сборки
                    // таблицы с именем экрана, ключа и обоих семейств
                    var row = CopyRow(merged[pair.Key]);
                    var screenOwners = owners[pair.Key];
                    foreach (var added in pair.Value)
                    {
                        if (screenOwners.TryGetValue(added.Key, out var owner))
                        {
                            throw new InvalidOperationException(
                                $"{pair.Key.Name}: ключ {added.Key} задан дважды: семейства {owner} и {family}");
                        }

                        row.Add(added.Key, added.Value);
                        screenOwners.Add(added.Key, family);
                    }

                    merged[pair.Key] = row;
                }
            }

            return merged;
        }

        /// <summary>Вливание добавляемых ключей семейства addedFamily в строку экрана
        /// (Confirm, Cancel, Back из PlayerFlow.Screens.cs). Входная строка не меняется;
        /// повтор ключа — та же ошибка: имя экрана, ключ и оба семейства.</summary>
        internal static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> MergeScreenRow(
            FlowState screen,
            IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> existing,
            string existingFamily,
            IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> added,
            string addedFamily)
        {
            var row = CopyRow(existing);
            foreach (var addedPair in added)
            {
                if (row.ContainsKey(addedPair.Key))
                {
                    throw new InvalidOperationException(
                        $"{screen.Name}: ключ {addedPair.Key} задан дважды: семейства {existingFamily} и {addedFamily}");
                }

                row.Add(addedPair.Key, addedPair.Value);
            }

            return row;
        }

        /// <summary>Клетка строки Press: ключ (Press, цель) и варианты строки — состояние
        /// после действия, имя действия передаётся явно, имя условия необязательно
        /// (null — безусловный вариант). Зовут задачи семейств при сборке своих строк.</summary>
        internal static KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>> PressCell(
            string target,
            FlowState to,
            string action,
            string? guard = null)
        {
            var variants = new[] { new FlowEdge(guard, to, action) };
            return new KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>(new FlowKey(CommandKind.Press, target), variants);
        }

        /// <summary>Клетка-мост пути (T111f5d2a4): та же клетка, что у PressCell (ключ Press
        /// с целью, один безусловный вариант), строка ведёт на тот же экран и несёт
        /// Bridge = true: экран после действия решает действие, сверки исхода нет.</summary>
        internal static KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>> BridgeCell(
            string target,
            PreGameScreen screen,
            string action)
        {
            var variants = new[] { new FlowEdge(null, S(screen), action) { Bridge = true } };
            return new KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>(new FlowKey(CommandKind.Press, target), variants);
        }
    }
}
