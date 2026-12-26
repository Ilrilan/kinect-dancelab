// T111f4h: имена условий строк шагов семейства Record (specs/player/pregame-states.md,
// «Условия», «Записи и показ (старт попытки)»): таблица называет условия этими именами, окно
// регистрирует проверки по тем же именам в FlowGuards (MainWindow.Flow.Record.cs,
// RegisterRecordFlowGuards); условие читает данные и прежний шаг, ничего не меняет.
// Условие GateWanted новым именем не заводится: строка называет существующее
// PlayGuards.GateWanted, зарегистрированное для ступени Play той же проверкой
// (MainWindow.Input.cs, RegisterFlowGuards: attemptFeature.StartGateWanted()).

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия семейства Record (T111f4h).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Предложение показа ещё не показано и попытки этой записи нет в истории
        /// (specs/player/pregame-states.md, «Условия»); читает запись карточки, а не
        /// загруженную запись: условие строки вычисляется до действия. Предложение один раз
        /// на запись за запуск окна.</summary>
        public const string PreviewOfferWanted = "PreviewOfferWanted";

        /// <summary>Ряд второго ракурса открыт (T111f4, specs/player/pregame-states.md,
        /// «Настройки, ряд ракурса»): тот же признак вида, что читает читатель шага экрана
        /// Camera (MainWindow.Flow.Record.cs, preGame.SecondRowOpen); читает данные вида,
        /// прежний шаг и состояние автомата не читает.</summary>
        public const string CameraSecondRowOpen = "CameraSecondRowOpen";

        /// <summary>На открытой вкладке класса есть исполнение связки с номером из цели
        /// (T111f11a, specs/player/commands-change.md): условие строки «связка N» голосом
        /// на «Записях».</summary>
        public const string RecordTypeAvailable = "RecordTypeAvailable";
    }
}
