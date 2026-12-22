// Изменение specs/player/trial-architecture-change.md, этап B, задача B2 (рестарт и
// старт): имена условий строк ступени Play для PlayerFlow.Guards. Единый источник имён
// условий — принцип 7 родительского контракта (specs/player/trial-architecture.md);
// по образцу Targets.cs.

namespace DanceLab.Core.Flow
{
    /// <summary>
    /// Единый источник имён условий строк ступени Play (изменение
    /// specs/player/trial-architecture-change.md, «Contract (дельта)», этап B, задача B2):
    /// таблица называет условия этими именами, окно регистрирует проверки по тем же
    /// именам в FlowGuards; условие читает данные и прежний шаг, ничего не меняет.
    /// </summary>
    public static class PlayGuards
    {
        /// <summary>Нужна начальная поза: ожидание включено, когда есть сенсорная сессия
        /// или её суррогат (S104, T109n).</summary>
        public const string GateWanted = "GateWanted";

        /// <summary>Таймер отсчёта попытки идёт (T109m5).</summary>
        public const string CountdownRunning = "CountdownRunning";

        /// <summary>После тика отсчёт ещё не нулевой: остаток больше 1 (S14).</summary>
        public const string CountdownNotLastTick = "CountdownNotLastTick";

        /// <summary>Носитель открыт (данные носителя, MediaOk); только читает (B1).</summary>
        public const string CarrierOpen = "CarrierOpen";

        /// <summary>Носитель не открыт — обратное к CarrierOpen; отдельное имя нужно там, где
        /// закрытый носитель даёт свой эффект (конец отсчёта «Приготовиться» без пуска, B1).</summary>
        public const string CarrierClosed = "CarrierClosed";

        /// <summary>Носитель на конце файла (MediaQuirks.IsAtEnd, T23); только читает (B1).</summary>
        public const string CarrierAtEnd = "CarrierAtEnd";

        /// <summary>Музыка кончилась, идёт хвост (S4, T98c); только читает (B1).</summary>
        public const string MusicEnded = "MusicEnded";

        /// <summary>Носитель идёт (не на паузе); имеет смысл только под итоговой карточкой,
        /// где шаг не говорит о носителе (B1).</summary>
        public const string CarrierMoving = "CarrierMoving";

        /// <summary>Пауза после позы остановки: шаг несёт суффикс .Stop — чистый предикат
        /// шага (S102); продолжение с такой паузы ведёт отсчёт «Приготовиться» (B1).</summary>
        public const string Rollback = "Rollback";

        /// <summary>Окно в игровом оформлении: экраны ракурсов паузы существуют только в игре (S148); только читает (B5).</summary>
        public const string GameUi = "GameUi";

        /// <summary>Экран положений можно открыть на идущем треке: игровое оформление, ступень Play и носитель открыт (S103, T109le3); только читает (B5).</summary>
        public const string CameraScreensOnPlay = "CameraScreensOnPlay";

        /// <summary>Ракурс из команды доступен для текущей записи: есть файл другого ракурса, запись без видео или выбран текущий ракурс (S13, S55); только читает (B5).</summary>
        public const string AngleAvailable = "AngleAvailable";
    }
}
