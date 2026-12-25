// Features/WindowLoginState.cs — держатель состояния входа и игры вдвоём (T111f8mw8): слоты игроков,
// трекеры ритуала вдвоём с их состояниями, совпадениями и завершениями, номера демо-тел и вариант
// узнавания демо-входа, признак отказа от подтверждения, приёмник реплик журнала, константы лага
// и подсказки. Вынесено из MainWindow.cs; окно создаёт держатель вместе с собой, читатели обращаются
// к держателю напрямую.
using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Вариант узнавания демо-входа вдвоём (снимки и регрессия, T107c2): обычный —
    /// «Аня» слева и «Гость» справа; правый без совпадения — «выберите профиль»; правый
    /// с предложением — «похоже, вы Гость». В живом входе не действует.</summary>
    internal enum DuoDemoMatchKind
    {
        Normal,

        RightNoMatch,

        RightSuggest,
    }

    internal sealed class WindowLoginState
    {
        /// <summary>Идентификаторы демо-людей входа вдвоём (синтетика снимков и регрессии, не сенсор).</summary>
        public const int DuoDemoLeftId = 9001;

        public const int DuoDemoRightId = 9002;

        /// <summary>Идентификатор, с которым правое демонстрационное тело возвращается в регрессии
        /// потери (S8, T107f): сенсор мог выдать вернувшемуся человеку новый идентификатор.</summary>
        public const int DuoDemoReturnId = 9003;

        /// <summary>Отказ на вопросе «Играем вдвоём?» (trial-duel-change, T110z1, S13): «нет»
        /// запоминается, пока в кадре двое и больше; людей меньше двух — сбрасывается, вопрос
        /// появится снова (S14).</summary>
        public bool DuoConfirmDeclined { get; set; }

        /// <summary>Места входа вдвоём: тела кадра раскладывает PlayerSlots (trial-duel, раздел 4).</summary>
        public PlayerSlots LoginSlots { get; set; } = new PlayerSlots();

        /// <summary>Счёт «Три счёта» входа вдвоём: экземпляр на место (trial-duel, раздел 4);
        /// создаётся в конструкторе в темпе настройки (T110ae2).</summary>
        public RitualTracker[] DuoRitual { get; set; } = null!;

        public RitualState[] DuoRitualState { get; } =
        {
            new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
            new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
        };

        public ProfileMatch[] DuoRitualMatch { get; } =
        {
            new ProfileMatch(null, 0.0),
            new ProfileMatch(null, 0.0),
        };

        public bool[] DuoRitualFinished { get; } = { false, false };

        public DuoDemoMatchKind DuoDemoMatchKind { get; set; } = DuoDemoMatchKind.Normal;

        /// <summary>Отставание правого демонстрационного игрока, секунд (trial-duel, S12, T107e):
        /// контракт уточнён по T107d — при 0,3 с скорер почти догонял (разница 1-2 %).</summary>
        public const double DuoDemoLagSec = 2.0;

        /// <summary>Сколько секунд место должно пустовать, прежде чем в зоне покажется подсказка
        /// «игрока не видно» (trial-duel, S8, T107f): чтобы не мигать на одиночных пропущенных кадрах.</summary>
        public const double DuoLostHintSec = 1.0;

        /// <summary>Тело правого демонстрационного игрока (S12, T107f): null — тело убрано (регрессия
        /// потери и состояние снимка game-duo-lost), число — идентификатор, каким оно вернулось.
        /// Меняет метод SetDuoDemoRightBody; читает AttemptBodySpots.</summary>
        public int? DuoDemoRightBodyId { get; set; } = DuoDemoRightId;

        /// <summary>Места для жестов на экранах до трека (trial-duel, S10, T107f): тела кадра идут
        /// через тот же PlayerSlots.Update на тиках меню; попытка ещё не идёт, attemptSlots не тикает.</summary>
        public PlayerSlots GestureMenuSlots { get; } = new PlayerSlots();

        /// <summary>
        /// Журнал окна (specs/player/trial-labels.md, S3, раздел 5): куда уходят строки Say из кода
        /// окна; в обычном прогоне журнала нет (null — строка не пишется), регрессия pregame
        /// подставляет свой Say, и строки попадают в её лог.
        /// </summary>
        public Action<string>? SaySink { get; set; }

        /// <summary>Зацепка проверок без сенсора (trial-duel-change, T110z1, S16): число людей на
        /// экране входа в демо — его ведут UpdateLoginMode и StepRitual; −1 (по умолчанию) — число
        /// людей не подменяется, демо-вход ведут состояния снимков и регрессия, как прежде.</summary>
        public int LoginDemoPeople { get; set; } = -1;
    }
}
