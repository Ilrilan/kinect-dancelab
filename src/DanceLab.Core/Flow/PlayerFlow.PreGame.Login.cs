// T111f5d2a2, семейство Login: строки Press до игры, вход и вдвоём (specs/player/trial-architecture.md,
// пункт T111f5d2a2). T111f4 (вход без вдвоём, specs/player/trial-pregame-states.md, таблица
// «Вход (экран Login)», поправка 25.12.2026 08:45): клетки входа без вдвоём переехали со строки
// экрана на строки шагов; исход счёта фича входа кладёт в TargetId события LoginOutcome
// (RitualOutcomes), строки шагов Counting и Question читают его условиями RitualRestart,
// RitualDone*, RitualTimedOut* и RitualGreet. Мосты Confirm и Cancel (LegacyHeadYes и
// LegacyHeadNo, PlayerFlow.Screens.cs) держатся до задачи входа вдвоём: они ведут вопрос
// и шаги без клеток Confirm/Cancel. Факты: knowledge/status/reports/facts-t111f4-login-solo.md
// (разделы 1-4).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки семейства Login (вход и вдвоём): строка экрана входа
    /// (клетки вдвоём), строки шагов входа без вдвоём, карточка записи (число игроков).</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameLoginRows()
        {
            // Исход счёта в TargetId события LoginOutcome (поправка 08:45): варианты в порядке
            // таблицы — перезапуск счёта, окончен (три варианта совпадения: данные фича пишет
            // до события — ritualFinished, ritualMeasures, ritualMatch, StepRitual
            // LoginFeature.cs:371-391), не окончен по времени (те же три), приветствие
            // (псевдоцель «Вход»). Клетка одна и та же на шагах Counting и Question.
            var afterLoginEnter = AfterLogin(Targets.LoginEnter);
            var loginOutcome = StepCell(CommandKind.LoginOutcome, null,
                (PreGameGuards.RitualRestart, PreGameSteps.State(PreGameScreen.Login, "Counting"), Targets.LoginRitualRestart),
                (PreGameGuards.RitualDoneKnown, PreGameSteps.State(PreGameScreen.Login, "Done.Known"), Targets.LoginRitualResult),
                (PreGameGuards.RitualDoneSuggest, PreGameSteps.State(PreGameScreen.Login, "Done.Suggest"), Targets.LoginRitualResult),
                (PreGameGuards.RitualDoneNone, PreGameSteps.State(PreGameScreen.Login, "Done.None"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutKnown, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Known"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutSuggest, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Suggest"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutNone, PreGameSteps.State(PreGameScreen.Login, "TimedOut.None"), Targets.LoginRitualResult),
                afterLoginEnter[0],
                afterLoginEnter[1],
                afterLoginEnter[2],
                afterLoginEnter[3]);

            // Вход «Это я» (Done.Known, Done.Suggest, TimedOut.Known, TimedOut.Suggest):
            // кивок и кнопка ведут псевдоцелью «Вход», действие зовёт вход узнанного профиля
            // (EnterAsCurrentProfile, MainWindow.Flow.Login.cs:68-79); путь после входа решают
            // прежние методы ApplyProfiles и OpenSceneCheckAfterLogin (LoginFeature.EnterAs:734-747).
            var thisIsMe = AfterLogin(Targets.LoginThisIsMe);

            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Строка экрана входа: клетки вдвоём (их переводит задача входа вдвоём); клетки
                // входа без вдвоём («Это я», «Новый профиль», «Выбрать профиль») переехали на
                // строки шагов ниже, мост Profile.Close — на шаг Remeasure (T111f4).
                [S(PreGameScreen.Login)] = LoginRow(
                    BridgeCell(Targets.DuoPlay, PreGameScreen.Login, Targets.DuoPlay),
                    BridgeCell(Targets.DuoSoloPrefix, PreGameScreen.Login, Targets.DuoSoloPrefix),
                    PressCell(Targets.DuoSlotAcceptPrefix, S(PreGameScreen.Login), Targets.DuoSlotAcceptPrefix),
                    PressCell(Targets.DuoSlotProfilePrefix, S(PreGameScreen.Profiles), Targets.DuoSlotProfilePrefix),
                    PressCell(Targets.DuoSlotNewProfilePrefix, S(PreGameScreen.ProfileEdit), Targets.DuoSlotNewProfilePrefix),
                    PressCell(Targets.DuoJoin, S(PreGameScreen.Login), Targets.DuoJoin),
                    PressCell(Targets.DuoConfirm, S(PreGameScreen.Login), Targets.DuoConfirm),
                    PressCell(Targets.DuoDecline, S(PreGameScreen.Login), Targets.DuoDecline),
                    PressCell(Targets.PlayersCountPrefix, S(PreGameScreen.Login), Targets.PlayersCountPrefix)),
                [S(PreGameScreen.Record)] = LoginRow(
                    PressCell(Targets.PlayersCountPrefix, S(PreGameScreen.Record), Targets.PlayersCountPrefix)),
            };

            // Строки шагов входа без вдвоём (T111f4, таблица «Вход (экран Login)»; шаг Duo
            // переводит задача входа вдвоём). Список и редактор ведут целью без шага: шаг
            // определяет окно по данным читателя (поправка 08:20, FromLogin).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Counting"), loginOutcome);
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Question"), loginOutcome);

            // Без сенсора: «Выбрать профиль» — единственная кнопка ряда (PreGameChrome.Login.cs:834-837).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "NoSensor"),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile));

            // Счёт окончен, профиль узнан: кивок и «Это я».
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Done.Known"),
                StepCell(CommandKind.Confirm, null, thisIsMe),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, thisIsMe));

            // Счёт окончен, профиль предложен: «Это я» входит, «Выбрать профиль» ведёт в
            // список, «Новый профиль» — в редактор создания со входа (шаг New).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Done.Suggest"),
                StepCell(CommandKind.Confirm, null, thisIsMe),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, thisIsMe),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile),
                PressCell(Targets.LoginNewProfile, PreGameSteps.State(PreGameScreen.ProfileEdit, "New"), Targets.LoginNewProfile));

            // Счёт окончен без совпадения: «Новый профиль» (кивок и кнопка) ведёт в редактор
            // создания со входа, «Выбрать профиль» — в список (PreGameChrome.Login.cs:807-814).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Done.None"),
                StepCell(CommandKind.Confirm, null, (null, PreGameSteps.State(PreGameScreen.ProfileEdit, "New"), Targets.LoginNewProfile)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                PressCell(Targets.LoginNewProfile, PreGameSteps.State(PreGameScreen.ProfileEdit, "New"), Targets.LoginNewProfile),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile));

            // Счёт не окончен по времени: как после оконченного счёта (PreGameChrome.Login.cs:816-833);
            // у шага без совпадения «Выбрать профиль» ведут и кивок, и покачивание.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Known"),
                StepCell(CommandKind.Confirm, null, thisIsMe),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, thisIsMe));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Suggest"),
                StepCell(CommandKind.Confirm, null, thisIsMe),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, thisIsMe),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.None"),
                StepCell(CommandKind.Confirm, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile));

            // Перезапись мерок: «Выбрать профиль» ведёт в список шага Remeasure; отмена
            // (покачивание, клетка Cancel и «Отмена») и событие конца перезаписи ведут на
            // карточку профиля — путь решает FinishRemeasure (LoginFeature.cs:750-763), шаг
            // карточки определяет читатель.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Remeasure"),
                StepCell(CommandKind.LoginOutcome, null,
                    (PreGameGuards.RitualRemeasured, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.LoginRemeasureDone)),
                PressCell(Targets.LoginPickProfile, PreGameSteps.State(PreGameScreen.Profiles, "Remeasure"), Targets.LoginPickProfile),
                StepCell(CommandKind.Confirm, null, (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileClose)),
                StepCell(CommandKind.Cancel, null, (null, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileClose)),
                PressCell(Targets.ProfileClose, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileClose));

            return rows;
        }

        /// <summary>Псевдоцель «Вход» (specs/player/trial-pregame-states.md, «Таблица переходов»):
        /// четыре варианта после входа игрока в порядке таблицы — обучение назначено (первый
        /// шаг Point), сцена без экрана (предложение настройки), сцена с экраном (проверка
        /// точками), без условия главное меню. Условия читают данные до действия: путь после
        /// входа решают прежние методы (ApplyProfiles, OpenSceneCheckAfterLogin).</summary>
        private static (string? Guard, FlowState To, string Action)[] AfterLogin(string action)
        {
            return new (string? Guard, FlowState To, string Action)[]
            {
                (PreGameGuards.TutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), action),
                (PreGameGuards.SceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), action),
                (PreGameGuards.SceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), action),
                (null, S(PreGameScreen.Menu), action),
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
