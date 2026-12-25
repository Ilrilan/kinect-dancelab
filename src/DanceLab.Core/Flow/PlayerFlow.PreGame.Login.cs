// T111f5d2a2, семейство Login: строки Press до игры, вход и вдвоём (specs/player/architecture.md,
// пункт T111f5d2a2). T111f4 (вход без вдвоём, specs/player/pregame-states.md, таблица
// «Вход (экран Login)», поправки 25.12.2026 08:45 и 10:10): клетки входа без вдвоём стоят на
// строках шагов, у каждого шага своя клетка события LoginOutcome (RitualOutcomes). Фича подаёт
// событие до того, как вид узнал о финальной фазе счёта, поэтому на окончании счёта читатель
// шага даёт Counting или NoSensor; перезапуск счёта встаёт через 1,5 секунды и приходит с шага
// «время вышло», с вопроса или с перезаписи мерок; приветствие готово у узнанного профиля и
// приходит с шага Done.Known (или с вопроса, если в кадре стало двое). Ответ головой на входе
// идёт строками шагов (T111f4k2): на вопросе «Играем вдвоём?» кивок и покачивание ведут
// клетки Confirm и Cancel шагов Counting и Question с условием DuoConfirmOffer, мосты
// LegacyHeadYes и LegacyHeadNo строки экрана сняты. Факты: knowledge/status/reports/facts-t111f4-login-solo.md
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
            var variants = LoginVariantLists();
            var rows = LoginScreenRows(variants);
            LoginCountingStepRows(rows, variants);
            LoginOutcomeStepRows(rows, variants);
            LoginRemeasureStepRow(rows);
            LoginDuoStepRow(rows, variants);
            return rows;
        }

        /// <summary>Носитель семи общих списков вариантов входа (закрытый класс только для
        /// чтения): списки собираются один раз и переиспользуются клетками нескольких строк.</summary>
        private sealed class LoginVariants
        {
            public readonly (string? Guard, FlowState To, string Action)[] ThisIsMe;
            public readonly (string? Guard, FlowState To, string Action)[] RitualResults;
            public readonly (string? Guard, FlowState To, string Action)[] LoginEnter;
            public readonly (string? Guard, FlowState To, string Action)[] RestartCounting;
            public readonly (string? Guard, FlowState To, string Action)[] RestartQuestion;
            public readonly (string? Guard, FlowState To, string Action)[] DuoPlayEnter;
            public readonly (string? Guard, FlowState To, string Action)[] DuoSoloEnter;

            public LoginVariants((string? Guard, FlowState To, string Action)[] thisIsMe,
                (string? Guard, FlowState To, string Action)[] ritualResults, (string? Guard, FlowState To, string Action)[] loginEnter,
                (string? Guard, FlowState To, string Action)[] restartCounting, (string? Guard, FlowState To, string Action)[] restartQuestion,
                (string? Guard, FlowState To, string Action)[] duoPlayEnter, (string? Guard, FlowState To, string Action)[] duoSoloEnter)
            {
                ThisIsMe = thisIsMe;
                RitualResults = ritualResults;
                LoginEnter = loginEnter;
                RestartCounting = restartCounting;
                RestartQuestion = restartQuestion;
                DuoPlayEnter = duoPlayEnter;
                DuoSoloEnter = duoSoloEnter;
            }
        }

        /// <summary>Семь общих списков вариантов входа: собираются один раз, порядок и
        /// состав в порядке таблицы.</summary>
        private static LoginVariants LoginVariantLists()
        {
            // Вход «Это я» (Done.Known, Done.Suggest, TimedOut.Known, TimedOut.Suggest):
            // кивок и кнопка ведут псевдоцелью «Вход», действие зовёт вход узнанного профиля
            // (EnterAsCurrentProfile, MainWindow.Flow.Login.cs:68-79); путь после входа решают
            // прежние методы ApplyProfiles и OpenSceneCheckAfterLogin (LoginFeature.EnterAs:734-747).
            var thisIsMe = AfterLogin(Targets.LoginThisIsMe);

            // Событие LoginOutcome: клетка своя у каждого шага (поправка 10:10), варианты
            // собраны один раз: шесть результатов счёта (данные фича пишет до события —
            // ritualFinished, ritualMeasures, ritualMatch, StepRitual LoginFeature.cs:371-391)
            // и четыре варианта псевдоцели «Вход» в порядке таблицы.
            var ritualResults = new (string? Guard, FlowState To, string Action)[]
            {
                (PreGameGuards.RitualDoneKnown, PreGameSteps.State(PreGameScreen.Login, "Done.Known"), Targets.LoginRitualResult),
                (PreGameGuards.RitualDoneSuggest, PreGameSteps.State(PreGameScreen.Login, "Done.Suggest"), Targets.LoginRitualResult),
                (PreGameGuards.RitualDoneNone, PreGameSteps.State(PreGameScreen.Login, "Done.None"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutKnown, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Known"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutSuggest, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Suggest"), Targets.LoginRitualResult),
                (PreGameGuards.RitualTimedOutNone, PreGameSteps.State(PreGameScreen.Login, "TimedOut.None"), Targets.LoginRitualResult),
            };
            var loginEnter = AfterLogin(Targets.LoginEnter);
            var restartCounting = new (string? Guard, FlowState To, string Action)[]
            {
                (PreGameGuards.RitualRestart, PreGameSteps.State(PreGameScreen.Login, "Counting"), Targets.LoginRitualRestart),
            };
            var restartQuestion = new (string? Guard, FlowState To, string Action)[]
            {
                (PreGameGuards.RitualRestart, PreGameSteps.State(PreGameScreen.Login, "Question"), Targets.LoginRitualRestart),
            };

            // Клетки вдвоём строки экрана и шага Duo ведут одними списками вариантов
            // (T111f4k1): «Играть вдвоём» — четыре варианта псевдоцели «Вход», «Войти
            // одному» — свои условия с закреплённым профилем места (поправка 12:10).
            var duoPlayEnter = AfterLogin(Targets.DuoPlay);
            var duoSoloEnter = new (string? Guard, FlowState To, string Action)[]
            {
                (PreGameGuards.DuoSoloTutorialDue, PreGameSteps.State(PreGameScreen.Tutorial, "Point"), Targets.DuoSoloPrefix),
                (PreGameGuards.DuoSoloSceneCheckNoScreen, PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), Targets.DuoSoloPrefix),
                (PreGameGuards.DuoSoloSceneCheckWanted, PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), Targets.DuoSoloPrefix),
                (null, S(PreGameScreen.Menu), Targets.DuoSoloPrefix),
            };

            return new LoginVariants(
                thisIsMe, ritualResults, loginEnter, restartCounting, restartQuestion, duoPlayEnter, duoSoloEnter);
        }

        /// <summary>Строки экранов: вход (клетки вдвоём) и карточка записи (число игроков).</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> LoginScreenRows(LoginVariants v)
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Строка экрана входа: клетки вдвоём ведут строками с условиями, теми же,
                // что на шаге Duo (T111f4k1); клетки входа без вдвоём («Это я», «Новый
                // профиль», «Выбрать профиль») переехали на строки шагов ниже, мост
                // Profile.Close — на шаг Remeasure (T111f4).
                [S(PreGameScreen.Login)] = LoginRow(
                    StepCell(CommandKind.Press, Targets.DuoPlay, v.DuoPlayEnter),
                    StepCell(CommandKind.Press, Targets.DuoSoloPrefix, v.DuoSoloEnter),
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

            return rows;
        }

        /// <summary>Строки шагов входа без вдвоём: счёт (Counting, Question) и экран без
        /// сенсора (NoSensor); шаг Duo ведёт строкой ниже (T111f4 вход вдвоём).</summary>
        private static void LoginCountingStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows, LoginVariants v)
        {
            // Строки шагов входа без вдвоём (T111f4, таблица «Вход (экран Login)»; шаг Duo
            // ведёт строкой ниже, T111f4 вход вдвоём). Список и редактор ведут целью без шага: шаг
            // определяет окно по данным читателя (поправка 08:20, FromLogin). Счёт идёт:
            // перезапуск ведёт на шаг, где счёт снова идёт (на вопросе — вопрос остаётся).
            // Кивок и покачивание на вопросе «Играем вдвоём?» (T111f4k2): клетки Confirm и
            // Cancel под условием DuoConfirmOffer — «да» ведёт на шаг Duo (Duo.Confirm),
            // «нет» возвращает счёт (Duo.Decline); без вопроса строки отказаны по условию.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Counting"),
                StepCell(CommandKind.Confirm, null, (PreGameGuards.DuoConfirmOffer, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoConfirm)),
                StepCell(CommandKind.Cancel, null, (PreGameGuards.DuoConfirmOffer, PreGameSteps.State(PreGameScreen.Login, "Counting"), Targets.DuoDecline)),
                StepCell(CommandKind.LoginOutcome, null, Joined(v.RestartCounting, v.RitualResults, v.LoginEnter)));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Question"),
                StepCell(CommandKind.Confirm, null, (PreGameGuards.DuoConfirmOffer, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoConfirm)),
                StepCell(CommandKind.Cancel, null, (PreGameGuards.DuoConfirmOffer, PreGameSteps.State(PreGameScreen.Login, "Counting"), Targets.DuoDecline)),
                StepCell(CommandKind.LoginOutcome, null, Joined(v.RestartQuestion, v.RitualResults, v.LoginEnter)));

            // Без сенсора: «Выбрать профиль» — единственная кнопка ряда (PreGameChrome.Login.cs:834-837);
            // окончание счёта, которого вид не заметил, приходит событием с этого шага.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "NoSensor"),
                StepCell(CommandKind.LoginOutcome, null, v.RitualResults),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile));
        }

        /// <summary>Строки шести шагов исходов счёта: Done.Known, Done.Suggest, Done.None,
        /// TimedOut.Known, TimedOut.Suggest, TimedOut.None.</summary>
        private static void LoginOutcomeStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows, LoginVariants v)
        {
            // Счёт окончен, профиль узнан: кивок и «Это я»; приветствие готово и приходит
            // с этого шага событием приветствия (исход RitualGreet в TargetId).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Done.Known"),
                StepCell(CommandKind.Confirm, null, v.ThisIsMe),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, v.ThisIsMe),
                StepCell(CommandKind.LoginOutcome, null, v.LoginEnter));

            // Счёт окончен, профиль предложен: «Это я» входит, «Выбрать профиль» ведёт в
            // список, «Новый профиль» — в редактор создания со входа (шаг New).
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Done.Suggest"),
                StepCell(CommandKind.Confirm, null, v.ThisIsMe),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, v.ThisIsMe),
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
            // у шага без совпадения «Выбрать профиль» ведут и кивок, и покачивание; перезапуск
            // счёта встаёт через 1,5 секунды и приходит событием с этих шагов.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Known"),
                StepCell(CommandKind.Confirm, null, v.ThisIsMe),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, v.ThisIsMe),
                StepCell(CommandKind.LoginOutcome, null, v.RestartCounting));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.Suggest"),
                StepCell(CommandKind.Confirm, null, v.ThisIsMe),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Press, Targets.LoginThisIsMe, v.ThisIsMe),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile),
                StepCell(CommandKind.LoginOutcome, null, v.RestartCounting));
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "TimedOut.None"),
                StepCell(CommandKind.Confirm, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Profiles), Targets.LoginPickProfile)),
                PressCell(Targets.LoginPickProfile, S(PreGameScreen.Profiles), Targets.LoginPickProfile),
                StepCell(CommandKind.LoginOutcome, null, v.RestartCounting));
        }

        /// <summary>Строка шага перезаписи мерок: исход ведёт на карточку профиля, «Выбрать
        /// профиль» — в список шага Remeasure, «Отмена» ряда — Press Profile.Close.</summary>
        private static void LoginRemeasureStepRow(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows)
        {
            // Перезапись мерок: «Выбрать профиль» ведёт в список шага Remeasure; кивок и
            // покачивание в перезаписи сегодня ничего не делают (клеток Confirm и Cancel
            // нет); кнопку «Отмена» ряда ведёт клетка Press Profile.Close, команда объявлена
            // видом (T111f5d2z1). Событие конца перезаписи ведёт на
            // карточку профиля — путь решает FinishRemeasure (LoginFeature.cs:750-763), шаг
            // карточки определяет читатель; перезапуск счёта и его таймаут возвращают на
            // этот же шаг.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Remeasure"),
                StepCell(CommandKind.LoginOutcome, null,
                    (PreGameGuards.RitualRemeasured, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.LoginRemeasureDone),
                    (PreGameGuards.RitualRestart, PreGameSteps.State(PreGameScreen.Login, "Remeasure"), Targets.LoginRitualRestart),
                    (PreGameGuards.RitualTimedOutNone, PreGameSteps.State(PreGameScreen.Login, "Remeasure"), Targets.LoginRitualResult)),
                PressCell(Targets.LoginPickProfile, PreGameSteps.State(PreGameScreen.Profiles, "Remeasure"), Targets.LoginPickProfile),
                PressCell(Targets.ProfileClose, PreGameSteps.State(PreGameScreen.Profile, "Plain"), Targets.ProfileClose));
        }

        /// <summary>Строка шага входа вдвоём: кнопки мест, голос и исход потери тел
        /// (T111f4, таблица «Вход (экран Login)», поправка 25.12.2026 11:20).</summary>
        private static void LoginDuoStepRow(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows, LoginVariants v)
        {
            // Вход вдвоём (T111f4, таблица «Вход (экран Login)», поправка 25.12.2026 11:20):
            // кнопки мест ведут строкой шага (клетки строки экрана с теми же ключами заменяются);
            // кивок, покачивание тела места и голос без места фича подаёт командами тех же
            // целей кнопок через правило ответов мест («Механизм», пункт 8). Кивок и покачивание
            // головы без места на этом шаге идут Confirm и Cancel в строки голоса.
            AddStepRow(rows, PreGameSteps.State(PreGameScreen.Login, "Duo"),
                // «Это я» места (AcceptDuoSlot): предложенный профиль закрепляется за местом
                PressCell(Targets.DuoSlotAcceptPrefix, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoSlotAcceptPrefix),
                // «Выбрать профиль» места (OpenDuoSlotProfiles): цель без шага — шаг окна
                // решает читатель по данным (duoSlotChoosing), возврат на вход вдвоём
                PressCell(Targets.DuoSlotProfilePrefix, S(PreGameScreen.Profiles), Targets.DuoSlotProfilePrefix),
                // «Новый профиль» места (OpenDuoSlotNewProfile): карточка создания со входа вдвоём
                PressCell(Targets.DuoSlotNewProfilePrefix, PreGameSteps.State(PreGameScreen.ProfileEdit, "DuoNew"), Targets.DuoSlotNewProfilePrefix),
                // «Войти одному» места (EnterSolo): с закреплённым профилем — путь после входа
                // решают условия вариантов (поправка 12:10: у варианта своё условие), без
                // профиля и во всех прочих случаях — главное меню (S140)
                StepCell(CommandKind.Press, Targets.DuoSoloPrefix, v.DuoSoloEnter),
                // «Играть вдвоём» (EnterDuo): оба места закрепили профили — вход вдвоём, четыре варианта «Вход»
                StepCell(CommandKind.Press, Targets.DuoPlay, v.DuoPlayEnter),
                // Вопрос места «войти одному?» (AskSolo): команду подаёт только фича; у клетки
                // строки способа ограничить источник нет — строка без ограничения (кнопки
                // с такой целью нет, T111f4)
                PressCell(Targets.DuoAskSoloPrefix, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoAskSoloPrefix),
                // Голос «да» и «нет» без места (ApplyDuoAnswer с местом null): путь решает
                // правило ответов мест (DuoLoginAnswers.Decide)
                StepCell(CommandKind.Confirm, null, (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoVoiceYes)),
                StepCell(CommandKind.Cancel, null, (null, PreGameSteps.State(PreGameScreen.Login, "Duo"), Targets.DuoVoiceNo)),
                // Тела мест пропали из кадра дольше допустимого (SwitchedSolo): вход вдвоём
                // выключается, счёт начинается заново
                StepCell(CommandKind.LoginOutcome, null,
                    (PreGameGuards.RitualBodiesLost, PreGameSteps.State(PreGameScreen.Login, "Counting"), Targets.LoginDuoLost)));
        }

        /// <summary>Псевдоцель «Вход» (specs/player/pregame-states.md, «Таблица переходов»):
        /// четыре варианта после входа игрока в порядке таблицы — обучение назначено (первый
        /// шаг Point), сцена без экрана (предложение настройки), сцена с экраном (проверка
        /// точками), без условия главное меню. Условия читают данные до действия: путь после
        /// входа решают прежние методы (ApplyProfiles, OpenSceneCheckAfterLogin). Строка
        /// Duo.Solo вариантов не переиспользует: у её варианта своё условие с закреплённым
        /// профилем места (PreGameGuards.Login.cs, поправка 12:10).</summary>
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

        /// <summary>Варианты клетки из собранных частей: части идут в порядке перечисления,
        /// собранные списки переиспользуются клетками нескольких шагов.</summary>
        private static (string? Guard, FlowState To, string Action)[] Joined(
            params (string? Guard, FlowState To, string Action)[][] parts)
        {
            var length = 0;
            foreach (var part in parts)
            {
                length += part.Length;
            }

            var all = new (string? Guard, FlowState To, string Action)[length];
            var at = 0;
            foreach (var part in parts)
            {
                part.CopyTo(all, at);
                at += part.Length;
            }

            return all;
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
