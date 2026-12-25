// T111f5d2a2: семейство Profiles — строки Press до игры: профили и история
// (specs/player/architecture.md, пункт T111f5d2a2). Имя действия строки равно
// ключу цели. Экран после действия указан там, где переход один и безусловный (Show
// в действии кнопки вида или один Show в методе, который зовёт подписка); там, где
// путь решает прежний код (создание или правка профиля, выбор профиля: вход вдвоём
// и обучение), строка-мост — цель равна экрану, на котором стоит кнопка
// (facts-t111f5d2-raise.md, разделы 1 и 3). T111f4: закрытие списка «откуда открыт»
// больше не мост — строки Back, Cancel и Press Profile.Close объявлены на шагах
// списка (specs/player/pregame-states.md, «Профили и редактор»).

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
            var rows = ProfileScreenRows();
            ProfileListStepRows(rows);
            ProfileCardStepRows(rows);
            ProfileEditorStepRows(rows);
            return rows;
        }

        /// <summary>Строки экранов поддерева профилей и остальных экранов до игры:
        /// плашка профиля шапки ведёт на «Кто играет» с каждого экрана.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> ProfileScreenRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Profile.Open: плашка профиля шапки показана на всех экранах до игры
                // (раздел 1 фактов), один безусловный Show в OpenProfiles — «Кто играет».
                // T111f4 (вход без вдвоём): мост Profile.Close переехал со строки экрана
                // входа на строку шага Remeasure (PlayerFlow.PreGame.Login.cs).
                [S(PreGameScreen.Login)] = PressRow(
                    PressCell(Targets.ProfileOpen, S(PreGameScreen.Profiles), Targets.ProfileOpen)),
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
                    // T111f4: мосты Profile.Save и Profile.EditCancel переехали на шаги
                    // редактора (ниже); «Отмена» и «Назад» ведут строками вместо мостов
                    // (CancelEditor: создание со входа и карточка места закрывают профили,
                    // правка и создание из списка ведут на editBack, PreGameChrome.Profiles.cs)
                    // T111f4: перезапись мерок переехала из строк входа (PlayerFlow.PreGame.Login.cs),
                    // цель — шаг Remeasure входа: путь решает флаг перезаписи вида
                    PressCell(Targets.RemeasureMeasures, PreGameSteps.State(PreGameScreen.Login, "Remeasure"), Targets.RemeasureMeasures),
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

            return rows;
        }

        /// <summary>Строки шагов списка «Кто играет» (T111f4): закрытие по месту открытия,
        /// «Новый профиль» и карточка игрока на каждом шаге списка.</summary>
        private static void ProfileListStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows)
        {
            // Строки шагов списка «Кто играет» (T111f4, specs/player/pregame-states.md,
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
        }

        /// <summary>Строки шагов карточки профиля (T111f4): выбор профиля строкой
        /// с условием вместо моста.</summary>
        private static void ProfileCardStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows)
        {
            // Шаги карточки профиля (T111f4, таблица шагов Profile): выбор профиля строкой
            // с условием вместо моста: выбор для места входа вдвоём возвращает на вход
            // вдвоём, обычный выбор ведёт в обучение (первый шаг Point) или меню
            // (ProfilesFeature.SelectProfile, ApplyProfiles).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profile, "Plain"),
                StepCell(CommandKind.Press, Targets.ProfileSelectPrefix,
                    (PreGameGuards.TutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.ProfileSelectPrefix),
                    (null, S(PreGameScreen.Menu), Targets.ProfileSelectPrefix)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Profile, "DuoSlot"),
                StepCell(CommandKind.Press, Targets.ProfileSelectPrefix,
                    (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileSelectPrefix)));
        }

        /// <summary>Строки шагов редактора профиля (T111f4): «Сохранить» с условием,
        /// «Отмена» и «Назад» строками вместо мостов.</summary>
        private static void ProfileEditorStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows)
        {
            // Шаги редактора профиля (T111f4, таблица шагов ProfileEdit): «Сохранить»
            // строкой с условием: правка ведёт на карточку профиля (ProfileEdited, экран
            // Profile), создание — в обучение (TutorialDue, первый шаг Point) или меню
            // (ProfileCreated, дальше фича: карточка места — на вход, иначе ApplyProfiles);
            // для места входа вдвоём — на вход вдвоём (LoginFeature.CreateProfile).
            // «Отмена» и «Назад» ведут строками вместо мостов: создание со входа и карточка
            // места закрывают профили (ProfileClosed), правка и создание из списка — на
            // editBack; у списка и карточки окно шага по данным читателя не называет
            // (правило 3 контракта). «Сохранить» при пустом имени недоступна, строки
            // для отказа по имени нет.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.ProfileEdit, "New"),
                StepCell(CommandKind.Press, Targets.ProfileSave,
                    (PreGameGuards.TutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.ProfileSave),
                    (null, S(PreGameScreen.Menu), Targets.ProfileSave)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Login), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Back, null, (null, S(PreGameScreen.Login), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Press, Targets.ProfileEditCancel, (null, S(PreGameScreen.Login), Targets.ProfileEditCancel)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.ProfileEdit, "DuoNew"),
                StepCell(CommandKind.Press, Targets.ProfileSave,
                    (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileSave)),
                StepCell(CommandKind.Cancel, null, (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Back, null, (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Press, Targets.ProfileEditCancel, (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.ProfileEditCancel)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList"),
                StepCell(CommandKind.Press, Targets.ProfileSave,
                    (PreGameGuards.TutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.ProfileSave),
                    (null, S(PreGameScreen.Menu), Targets.ProfileSave)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Back, null, (null, S(PreGameScreen.Profiles), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Press, Targets.ProfileEditCancel, (null, S(PreGameScreen.Profiles), Targets.ProfileEditCancel)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.ProfileEdit, "Edit"),
                StepCell(CommandKind.Press, Targets.ProfileSave,
                    (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileSave)),
                StepCell(CommandKind.Cancel, null, (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Back, null, (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileEditCancel)),
                StepCell(CommandKind.Press, Targets.ProfileEditCancel, (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileEditCancel)));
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
