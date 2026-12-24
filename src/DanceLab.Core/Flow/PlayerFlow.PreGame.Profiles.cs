// T111f5d2a2: семейство Profiles — строки Press до игры: профили и история
// (specs/player/trial-architecture.md, пункт T111f5d2a2). Имя действия строки равно
// ключу цели. Экран после действия указан там, где переход один и безусловный (Show
// в действии кнопки вида или один Show в методе, который зовёт подписка); там, где
// путь решает прежний код (закрытие «откуда открыт» S67, создание или правка профиля,
// выбор профиля: вход вдвоём и обучение), строка-мост — цель равна экрану, на котором
// стоит кнопка (facts-t111f5d2-raise.md, разделы 1 и 3).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Profiles (профили и история) в виде
    /// «экран → (ключ строки → варианты строк)».</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameProfilesRows()
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Profile.Open: плашка профиля шапки показана на всех экранах до игры
                // (раздел 1 фактов), один безусловный Show в OpenProfiles — «Кто играет».
                [S(PreGameScreen.Login)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    BridgeCell(Targets.ProfileClose, PreGameScreen.Login, Targets.ProfileClose)), // мост пути: CloseProfiles, путь решает подписка
                [S(PreGameScreen.Menu)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Styles)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Records)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Record)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Camera)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Views)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Profiles)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    BridgeCell(Targets.ProfileClose, PreGameScreen.Profiles, Targets.ProfileClose), // мост пути: «‹ Назад» и покачивание, CloseProfiles
                    PressCell(Targets.ProfileNew, S(PreGameScreen.ProfileEdit), Targets.ProfileNew),
                    PressCell(Targets.ProfileCardPrefix, S(PreGameScreen.Profile), Targets.ProfileCardPrefix)),
                [S(PreGameScreen.Profile)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    BridgeCell(Targets.ProfileSelectPrefix, PreGameScreen.Profile, Targets.ProfileSelectPrefix), // мост пути: вход вдвоём, обучение, меню
                    PressCell(Targets.ProfileDeleteScreen, S(PreGameScreen.ProfileDelete), Targets.ProfileDeleteScreen),
                    PressCell(Targets.ProfileEdit, S(PreGameScreen.ProfileEdit), Targets.ProfileEdit),
                    PressCell(Targets.ProfileHistory, S(PreGameScreen.History), Targets.ProfileHistory),
                    PressCell(Targets.ProfileNextUp, S(PreGameScreen.NextUp), Targets.ProfileNextUp),
                    PressCell(Targets.ProfileMeasures, S(PreGameScreen.Measures), Targets.ProfileMeasures)),
                [S(PreGameScreen.ProfileEdit)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    BridgeCell(Targets.ProfileEditCancel, PreGameScreen.ProfileEdit, Targets.ProfileEditCancel), // мост пути: закрывает профиль или ведёт назад, путь решает вид (T111f5d2z1)
                    BridgeCell(Targets.ProfileSave, PreGameScreen.ProfileEdit, Targets.ProfileSave), // мост пути: создание, правка, вход вдвоём, обучение
                    PressCell(Targets.ProfileColours, S(PreGameScreen.ProfileColours), Targets.ProfileColours)),
                // пятно палитры экрана цветов ведёт на ProfileEdit (выбор цвета возвращает на «Изменить»)
                [S(PreGameScreen.ProfileColours)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    PressCell(Targets.ProfileColourPrefix, S(PreGameScreen.ProfileEdit), Targets.ProfileColourPrefix)),
                [S(PreGameScreen.ProfileDelete)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    PressCell(Targets.ProfileDelete, S(PreGameScreen.Profiles), Targets.ProfileDelete),
                    PressCell(Targets.ProfileDeleteCancel, S(PreGameScreen.Profile), Targets.ProfileDeleteCancel)),
                [S(PreGameScreen.History)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.NextUp)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Measures)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.PreviewOffer)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.PreviewDone)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Tutorial)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.SceneCheck)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.SceneParams)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.SceneSetup)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Scene3d)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Settings)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
                [S(PreGameScreen.Stub)] = PressRow(PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
            };
        }

        /// <summary>Строка экрана из клеток Press: ключ клетки — (Press, цель); повтор
        /// ключа на одном экране ловит сборщик слияния (PlayerFlow.PreGame.cs).</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> PressRow(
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
