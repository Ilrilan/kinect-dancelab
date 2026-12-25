// T111f5d2a2: семейство Profiles — строки Press до игры: профили и история
// (specs/player/trial-architecture.md, пункт T111f5d2a2). Имя действия строки равно
// ключу цели. Экран после действия указан там, где переход один и безусловный (Show
// в действии кнопки вида или один Show в методе, который зовёт подписка); там, где
// путь решает прежний код (создание или правка профиля, выбор профиля: вход вдвоём
// и обучение), строка-мост — цель равна экрану, на котором стоит кнопка
// (facts-t111f5d2-raise.md, разделы 1 и 3). T111f4: закрытие списка «откуда открыт»
// больше не мост — строки Back, Cancel и Press Profile.Close объявлены на шагах
// списка (specs/player/trial-pregame-states.md, «Профили и редактор»).

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Profiles (профили и история) в виде
    /// «экран → (ключ строки → варианты строк)».</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameProfilesRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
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
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)), // T111f4: мост Profile.Close и клетки New/Card переехали на шаги списка
                [S(PreGameScreen.Profile)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen),
                    // T111f4: мост Profile.Select переехал на шаги карточки профиля (ниже)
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

            // Строки шагов списка «Кто играет» (T111f4, specs/player/trial-pregame-states.md,
            // «Профили и редактор»): закрытие списка — Back, Cancel и Press Profile.Close
            // с шага Plain ведут на экран, откуда список открыт (по одному условию на
            // каждый экран вне поддерева профилей, кроме Login), с FromLogin и DuoSlot —
            // на вход, с Remeasure — на карточку профиля; «Новый профиль» ведёт в редактор
            // создания из списка на любом шаге списка (поправка 08:51: на шаге Remeasure
            // кнопка «Новый профиль» есть и ведёт в редактор создания из списка),
            // карточка игрока — на карточку профиля.
            var closeVariants = PlainCloseVariants();
            var profileEditNewFromList = PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList");
            var profilePlain = PreGameSteps.State(PreGameScreen.Profile, "Plain");
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profiles, "Plain"),
                StepCell(CommandKind.Cancel, null, closeVariants),
                StepCell(CommandKind.Back, null, closeVariants),
                StepCell(CommandKind.Press, Targets.ProfileClose, closeVariants),
                PressCell(Targets.ProfileNew, profileEditNewFromList, Targets.ProfileNew),
                PressCell(Targets.ProfileCardPrefix, profilePlain, Targets.ProfileCardPrefix));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profiles, "FromLogin"),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                StepCell(CommandKind.Back, null, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                StepCell(CommandKind.Press, Targets.ProfileClose, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                PressCell(Targets.ProfileNew, profileEditNewFromList, Targets.ProfileNew),
                PressCell(Targets.ProfileCardPrefix, profilePlain, Targets.ProfileCardPrefix));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profiles, "DuoSlot"),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                StepCell(CommandKind.Back, null, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                StepCell(CommandKind.Press, Targets.ProfileClose, (null, S(PreGameScreen.Login), Targets.ProfileClose)),
                PressCell(Targets.ProfileNew, profileEditNewFromList, Targets.ProfileNew),
                PressCell(Targets.ProfileCardPrefix, PreGameSteps.State(PreGameScreen.Profile, "DuoSlot"), Targets.ProfileCardPrefix));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profiles, "Remeasure"),
                StepCell(CommandKind.Cancel, null, (null, profilePlain, Targets.ProfileClose)),
                StepCell(CommandKind.Back, null, (null, profilePlain, Targets.ProfileClose)),
                StepCell(CommandKind.Press, Targets.ProfileClose, (null, profilePlain, Targets.ProfileClose)),
                PressCell(Targets.ProfileNew, profileEditNewFromList, Targets.ProfileNew), // поправка 08:51: «Новый профиль» видима на любом шаге списка
                PressCell(Targets.ProfileCardPrefix, profilePlain, Targets.ProfileCardPrefix));

            // Шаги карточки профиля (T111f4, таблица шагов Profile): выбор профиля строкой
            // с условием вместо моста: выбор для места входа вдвоём возвращает на вход
            // вдвоём, обычный выбор ведёт в обучение (первый шаг Point) или меню
            // (ProfilesFeature.SelectProfile, ApplyProfiles).
            AddStepRow(rows, profilePlain,
                StepCell(CommandKind.Press, Targets.ProfileSelectPrefix,
                    (PreGameGuards.TutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.ProfileSelectPrefix),
                    (null, S(PreGameScreen.Menu), Targets.ProfileSelectPrefix)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profile, "DuoSlot"),
                StepCell(CommandKind.Press, Targets.ProfileSelectPrefix,
                    (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileSelectPrefix)));
            return rows;
        }

        /// <summary>Варианты закрытия списка с шага Plain (T111f4): по одному условному
        /// варианту на каждый экран, для которого PreGameGuards.ProfilesReturn даёт
        /// константу, в порядке перечисления PreGameScreen; цель — тот экран, действие
        /// одно.</summary>
        private static (string? Guard, FlowState To, string Action)[] PlainCloseVariants()
        {
            var variants = new List<(string? Guard, FlowState To, string Action)>();
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var guard = PreGameGuards.ProfilesReturn(screen);
                if (guard != null)
                {
                    variants.Add((guard, S(screen), Targets.ProfileClose));
                }
            }

            return variants.ToArray();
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
