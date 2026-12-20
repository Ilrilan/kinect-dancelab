// T111f1: таблица переходов уровня экранов до игры (specs/player/trial-architecture.md,
// Contract «Ядро: автомат состояний») — сегодняшнее поведение «да», «нет» и «назад».
// Cancel на экранах без вопроса — сегодняшнее «нет» покачиванием как «назад» (OnGestureShake,
// ветки 6-14); Back — сегодняшняя таблица PreGameChrome.GoBack. Цель, равная самому состоянию
// (CloseProfiles, CancelEditor, мосты Legacy…), состояние не меняет — исполняется только
// действие: у моста путь решает прежний код окна (принцип 11, К2). Menu строк не имеет:
// ключом таблицы не является; Login стал ключом — его Confirm и Cancel ведут в то же
// состояние мостами LegacyHeadYes и LegacyHeadNo, внутренние шаги входа — отдельная
// задача (T111f4). Tutorial и SceneSetup до T111f4 держат «назад» и мосты: у Tutorial
// покачивание (LegacyTutorialShake), у SceneSetup «да» и «нет» экрана-вопроса
// (LegacyHeadYes, LegacyHeadNo). Возврат ряда камеры по Cancel — тоже мост
// (LegacyCameraRowBack): куда ведёт возврат, решает ряд внутри экрана. Так же по Cancel
// ведут закрытие списка профилей (LegacyCloseProfiles: закрыв ведёт туда, откуда открыт,
// ProfileReturnScreen; окно зовёт CloseProfiles) и «Отмена» редактора профиля
// (LegacyCancelEditor: путь решают editBack и editBackCloses). Retry остаётся
// в CommandKind для шагов настройки сцены (отдельная задача), строк в таблице нет.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Таблица переходов пробы игрока и списки действий и состояний — единый источник (принцип 7).</summary>
    public static class PlayerFlow
    {
        private static FlowState S(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        private static IReadOnlyDictionary<CommandKind, FlowEdge> Row(
            params (CommandKind Kind, FlowState To, string Action)[] cells)
        {
            var row = new Dictionary<CommandKind, FlowEdge>(cells.Length);
            foreach (var cell in cells)
            {
                row.Add(cell.Kind, new FlowEdge(cell.To, cell.Action));
            }

            return row;
        }

        // Корень ступени Play: ключ таблицы, пока ход танца не перенесён (T111f3) — строка одна.
        private static readonly FlowState PlayRoot = FlowState.Play(string.Empty);

        private static readonly Dictionary<FlowState, IReadOnlyDictionary<CommandKind, FlowEdge>> TableData =
            new Dictionary<FlowState, IReadOnlyDictionary<CommandKind, FlowEdge>>
        {
            // Мосты (действие начинается с Legacy, цель — то же состояние): путь решает прежний код.
            [S(PreGameScreen.Login)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.Login), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.Login), "LegacyHeadNo")),
            [S(PreGameScreen.Styles)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [S(PreGameScreen.Records)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Styles), "ShowStyles"),
                (CommandKind.Back, S(PreGameScreen.Styles), "ShowStyles")),
            [S(PreGameScreen.Record)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Records), "ShowRecords"),
                (CommandKind.Back, S(PreGameScreen.Records), "LibraryFromCard")),
            [S(PreGameScreen.Camera)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Camera), "LegacyCameraRowBack"),
                (CommandKind.Back, S(PreGameScreen.Camera), "CameraRowBack")),
            [S(PreGameScreen.Views)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Camera), "ShowCamera"),
                (CommandKind.Back, S(PreGameScreen.Camera), "ShowCamera")),
            [S(PreGameScreen.SceneCheck)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.SceneCheck), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.SceneCheck), "LegacyHeadNo"),
                (CommandKind.Back, S(PreGameScreen.Menu), "LeaveSceneCheck")),
            [S(PreGameScreen.SceneParams)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.SceneParams), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [S(PreGameScreen.Scene3d)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [S(PreGameScreen.Settings)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [S(PreGameScreen.Profiles)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profiles), "LegacyCloseProfiles"),
                (CommandKind.Back, S(PreGameScreen.Profiles), "CloseProfiles")),
            [S(PreGameScreen.Profile)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profiles), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profiles), "ProfileBack")),
            [S(PreGameScreen.ProfileEdit)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.ProfileEdit), "LegacyCancelEditor"),
                (CommandKind.Back, S(PreGameScreen.ProfileEdit), "CancelEditor")),
            [S(PreGameScreen.ProfileColours)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.ProfileEdit), "ShowProfileEdit"),
                (CommandKind.Back, S(PreGameScreen.ProfileEdit), "ShowProfileEdit")),
            [S(PreGameScreen.ProfileDelete)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "ProfileBack")),
            [S(PreGameScreen.History)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "ProfileBack")),
            [S(PreGameScreen.NextUp)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "ProfileBack")),
            [S(PreGameScreen.Measures)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "ProfileBack")),
            [S(PreGameScreen.PreviewOffer)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Record), "CardBack"),
                (CommandKind.Back, S(PreGameScreen.Record), "CardBack")),
            [S(PreGameScreen.PreviewDone)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Record), "CardBack"),
                (CommandKind.Back, S(PreGameScreen.Record), "CardBack")),
            [S(PreGameScreen.Tutorial)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Tutorial), "LegacyTutorialShake"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [S(PreGameScreen.SceneSetup)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.SceneSetup), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.SceneSetup), "LegacyHeadNo"),
                (CommandKind.Back, S(PreGameScreen.Menu), "AbandonSceneSetup")),
            [S(PreGameScreen.Stub)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "ShowMenu")),
            [PlayRoot] = Row(
                (CommandKind.Cancel, PlayRoot, "LegacyShake")),
        };

        public static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<CommandKind, FlowEdge>> Table
        {
            get { return TableData; }
        }

        /// <summary>Имена действий, которые называет таблица; собраны из неё же — второго списка нет.</summary>
        public static IReadOnlyList<string> Actions { get; } = CollectActions();

        /// <summary>Все состояния уровня экранов: 24 экрана до игры с пустым шагом и корень ступени Play.</summary>
        public static IReadOnlyList<FlowState> States { get; } = new[]
        {
            S(PreGameScreen.Login),
            S(PreGameScreen.Menu),
            S(PreGameScreen.Styles),
            S(PreGameScreen.Records),
            S(PreGameScreen.Record),
            S(PreGameScreen.Camera),
            S(PreGameScreen.Views),
            S(PreGameScreen.Profiles),
            S(PreGameScreen.Profile),
            S(PreGameScreen.ProfileEdit),
            S(PreGameScreen.ProfileColours),
            S(PreGameScreen.ProfileDelete),
            S(PreGameScreen.History),
            S(PreGameScreen.NextUp),
            S(PreGameScreen.Measures),
            S(PreGameScreen.PreviewOffer),
            S(PreGameScreen.PreviewDone),
            S(PreGameScreen.Tutorial),
            S(PreGameScreen.SceneCheck),
            S(PreGameScreen.SceneParams),
            S(PreGameScreen.SceneSetup),
            S(PreGameScreen.Scene3d),
            S(PreGameScreen.Settings),
            S(PreGameScreen.Stub),
            PlayRoot,
        };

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
