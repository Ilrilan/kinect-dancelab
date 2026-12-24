// T111f5d2a2, семейство Login: строки Press до игры, вход и вдвоём
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты
// knowledge/status/reports/facts-t111f5d2-raise.md, разделы 1 и 3). Экран после действия
// указан только там, где переход один и безусловный (ShowLogin, OpenProfiles,
// OpenNewProfileScreen); у клеток, чей дальнейший экран решает действие окна, строка —
// мост пути (BridgeCell, T111f5d2a4); остальные клетки с тем же экраном остаются
// PressCell — сверка координатора их проверяет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Login (вход и вдвоём): экран входа
    /// (12 клеток), экран профиля (перезапись мерок), карточка записи (число игроков).</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameLoginRows()
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [S(PreGameScreen.Login)] = LoginRow(
                    BridgeCell(Targets.LoginThisIsMe, PreGameScreen.Login, Targets.LoginThisIsMe),
                    BridgeCell(Targets.DuoPlay, PreGameScreen.Login, Targets.DuoPlay),
                    BridgeCell(Targets.DuoSoloPrefix, PreGameScreen.Login, Targets.DuoSoloPrefix),
                    PressCell(Targets.DuoSlotAcceptPrefix, S(PreGameScreen.Login), Targets.DuoSlotAcceptPrefix),
                    PressCell(Targets.DuoSlotProfilePrefix, S(PreGameScreen.Profiles), Targets.DuoSlotProfilePrefix),
                    PressCell(Targets.DuoSlotNewProfilePrefix, S(PreGameScreen.ProfileEdit), Targets.DuoSlotNewProfilePrefix),
                    PressCell(Targets.DuoJoin, S(PreGameScreen.Login), Targets.DuoJoin),
                    PressCell(Targets.DuoConfirm, S(PreGameScreen.Login), Targets.DuoConfirm),
                    PressCell(Targets.DuoDecline, S(PreGameScreen.Login), Targets.DuoDecline),
                    PressCell(Targets.PlayersCountPrefix, S(PreGameScreen.Login), Targets.PlayersCountPrefix),
                    PressCell(Targets.LoginNewProfile, S(PreGameScreen.ProfileEdit), Targets.LoginNewProfile),
                    PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                [S(PreGameScreen.ProfileEdit)] = LoginRow(
                    PressCell(Targets.RemeasureMeasures, S(PreGameScreen.Login), Targets.RemeasureMeasures)),
                [S(PreGameScreen.Record)] = LoginRow(
                    PressCell(Targets.PlayersCountPrefix, S(PreGameScreen.Record), Targets.PlayersCountPrefix)),
            };
        }

        /// <summary>Строка экрана из клеток Press: разворот пар в словарь (инициализатор
        /// словаря пару из PressCell не принимает).</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> LoginRow(
            params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
        {
            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
            foreach (var cell in cells)
            {
                row.Add(cell.Key, cell.Value);
            }

            return row;
        }
    }
}
