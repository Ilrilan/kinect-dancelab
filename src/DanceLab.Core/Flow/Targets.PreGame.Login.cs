// T111f5d2a2, семейство Login: имена целей нажатия до игры, вход и вдвоём
// (specs/player/trial-architecture.md, пункт T111f5d2a2). Правило имени: <Область>.<Кнопка>,
// первый сегмент с приставкой семейства (Login, Ritual, Duo, Players); цель с аргументом
// строится функцией, ключ строки для неё оканчивается двоеточием, аргумент двоеточия не
// содержит — по образцу PauseCameraPrefix и PauseCamera в Targets.cs. Источники:
// knowledge/status/reports/facts-t111f5d2-raise.md (разделы 1 и 3), подписки окна в
// tools/player_trial/MainWindow.Flow.Login.cs.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Globalization;

    /// <summary>Части класса Targets: семейство Login (вход и вдвоём) — кнопки экрана
    /// входа, рядов мест вдвоём, вопроса «Играем вдвоём?», ряда «Новый профиль» и
    /// перезаписи мерок (T111f5d2a2).</summary>
    public static partial class Targets
    {
        /// <summary>«Это я» на входе (действие строки таблицы переходов).</summary>
        public const string LoginThisIsMe = "Login.ThisIsMe";

        /// <summary>«Новый профиль» ряда входа (раздел 3 фактов: PreGameChrome.Login.cs:786, 793).</summary>
        public const string LoginNewProfile = "Login.NewProfile";

        /// <summary>«Выбрать профиль» ряда входа (действие строки таблицы переходов).</summary>
        public const string LoginPickProfile = "Login.PickProfile";

        /// <summary>Действие строки события LoginOutcome «перезапуск счёта» (T111f4, вход
        /// без вдвоём; specs/player/trial-pregame-states.md, поправка 25.12.2026 08:45).</summary>
        public const string LoginRitualRestart = "Login.RitualRestart";

        /// <summary>Действие строк события LoginOutcome «счёт окончен» и «счёт не окончен
        /// по времени» (T111f4): данные исхода фича пишет до события.</summary>
        public const string LoginRitualResult = "Login.RitualResult";

        /// <summary>Действие строк события LoginOutcome «приветствие» (T111f4): вход
        /// узнанного профиля.</summary>
        public const string LoginEnter = "Login.Enter";

        /// <summary>Действие строки события LoginOutcome шага Remeasure (T111f4): конец
        /// перезаписи мерок.</summary>
        public const string LoginRemeasureDone = "Login.RemeasureDone";

        /// <summary>Действие строки события LoginOutcome шага Login.Duo (T111f4, вход
        /// вдвоём): тела мест пропали из кадра, вход вдвоём выключается.</summary>
        public const string LoginDuoLost = "Login.DuoLost";

        /// <summary>Действие строки Confirm шага Login.Duo (T111f4, вход вдвоём, поправка
        /// 25.12.2026 11:20): голосовое «да» без места идёт в правило ответов мест.</summary>
        public const string DuoVoiceYes = "Duo.VoiceYes";

        /// <summary>Действие строки Cancel шага Login.Duo (T111f4, вход вдвоём, поправка
        /// 25.12.2026 11:20): голосовое «нет» без места идёт в правило ответов мест.</summary>
        public const string DuoVoiceNo = "Duo.VoiceNo";

        /// <summary>«Перезаписать мерки» экрана профиля (событие RitualRequested).</summary>
        public const string RemeasureMeasures = "Ritual.RemeasureMeasures";

        /// <summary>«Играть вдвоём» на входе (событие DuoPlayRequested).</summary>
        public const string DuoPlay = "Duo.Play";

        /// <summary>«Войти вдвоём» с одиночного входа (событие DuoJoinRequested).</summary>
        public const string DuoJoin = "Duo.Join";

        /// <summary>«Да, вдвоём» вопроса входа (действие строки таблицы шагов).</summary>
        public const string DuoConfirm = "Duo.Confirm";

        /// <summary>«Нет, один» вопроса входа (действие строки таблицы шагов).</summary>
        public const string DuoDecline = "Duo.Decline";

        /// <summary>Ключ строки таблицы для «Войти одному» места: Duo.Solo:&lt;сторона&gt;.</summary>
        public const string DuoSoloPrefix = "Duo.Solo:";

        /// <summary>Ключ строки таблицы для «Это я» места: Duo.SlotAccept:&lt;сторона&gt;.</summary>
        public const string DuoSlotAcceptPrefix = "Duo.SlotAccept:";

        /// <summary>Ключ строки таблицы для «Выбрать профиль» места: Duo.SlotProfile:&lt;сторона&gt;.</summary>
        public const string DuoSlotProfilePrefix = "Duo.SlotProfile:";

        /// <summary>Ключ строки таблицы для «Новый профиль» места: Duo.SlotNewProfile:&lt;сторона&gt;.</summary>
        public const string DuoSlotNewProfilePrefix = "Duo.SlotNewProfile:";

        /// <summary>Ключ строки таблицы для вопроса «войти одному?» места: Duo.AskSolo:&lt;сторона&gt;
        /// (T111f4, вход вдвоём; единственный источник строки — Program, кнопки с такой целью нет).</summary>
        public const string DuoAskSoloPrefix = "Duo.AskSolo:";

        /// <summary>Ключ строки таблицы для числа игроков: Players.Count:&lt;n&gt;.</summary>
        public const string PlayersCountPrefix = "Players.Count:";

        /// <summary>Полная цель «Войти одному» места: Duo.Solo:Left или Duo.Solo:Right.</summary>
        public static string DuoSolo(string side)
        {
            return Checked(DuoSoloPrefix, side);
        }

        /// <summary>Полная цель «Это я» места: Duo.SlotAccept:Left или Duo.SlotAccept:Right.</summary>
        public static string DuoSlotAccept(string side)
        {
            return Checked(DuoSlotAcceptPrefix, side);
        }

        /// <summary>Полная цель «Выбрать профиль» места: Duo.SlotProfile:Left или Duo.SlotProfile:Right.</summary>
        public static string DuoSlotProfile(string side)
        {
            return Checked(DuoSlotProfilePrefix, side);
        }

        /// <summary>Полная цель «Новый профиль» места: Duo.SlotNewProfile:Left или Duo.SlotNewProfile:Right.</summary>
        public static string DuoSlotNewProfile(string side)
        {
            return Checked(DuoSlotNewProfilePrefix, side);
        }

        /// <summary>Полная цель вопроса «войти одному?» места: Duo.AskSolo:Left или
        /// Duo.AskSolo:Right (T111f4, вход вдвоём).</summary>
        public static string DuoAskSolo(string side)
        {
            return Checked(DuoAskSoloPrefix, side);
        }

        /// <summary>Полная цель числа игроков: Players.Count:n, число инвариантной культурой.</summary>
        public static string PlayersCount(int count)
        {
            return Checked(PlayersCountPrefix, count.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Приставка и аргумент цели: аргумент обязан быть непустым и без
        /// двоеточий (T111f5d2a2, проверка тестом).</summary>
        private static string Checked(string prefix, string argument)
        {
            if (string.IsNullOrEmpty(argument) || argument.IndexOf(':') >= 0)
            {
                throw new ArgumentException("Target argument must be non-empty and without colons", nameof(argument));
            }

            return prefix + argument;
        }
    }
}
