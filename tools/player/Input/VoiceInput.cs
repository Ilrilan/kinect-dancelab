// T111f11b (specs/player/commands-change.md, S1 и S2): источник голоса не читает экран
// и ступень окна: каждая фраза переводится одной таблицей соответствия Translate в одну
// команду с источником Voice — путь решает таблица переходов. Команда, не подходящая
// к экрану, ничего не делает (подходящей строки нет). Старый маршрут окна снят:
// «назад», «стиль», фильтры, «тип N», «профиль», скорость, ракурс и листание до игры
// идут тем же единым входом, что «да», «нет» и команды паузы.
// Строку ввода «voice» с текстом фразы и действием пишет источник (принцип 3) — тот же текст,
// что писало окно. В отладочном оформлении команд нет (К3), строка ввода есть. Проверки зовут
// тот же путь, что событие голоса, открытым методом Command.

namespace DanceLab.Player
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using DanceLab.Core.Flow;
    using DanceLab.Voice;

    /// <summary>Перевод голосовых фраз в команды одной таблицей (T111f11b,
    /// specs/player/commands-change.md, S1 и S2; T112s-b4): источник не читает экран и
    /// ступень окна, каждая фраза переводится в одну команду независимо от экрана;
    /// источник всех команд — Voice, куда идти — решает таблица переходов.</summary>
    internal sealed class VoiceInput : IDisposable
    {
        /// <summary>Таблица обработчиков VoiceAction (T112s-b4, specs/player/architecture.md:
        /// «одна таблица в одном месте»): действие и команда в одной записи, таблица строится
        /// один раз, обработчики ничего не захватывают, данные вызова приходят параметром
        /// command. Новая голосовая команда: фраза в VoicePhraseTable, значение VoiceAction,
        /// запись здесь.</summary>
        internal static readonly IReadOnlyDictionary<VoiceAction, Func<VoiceCommand, FlowCommand?>> Handlers =
            new Dictionary<VoiceAction, Func<VoiceCommand, FlowCommand?>>
        {
            [VoiceAction.Yes] = command => new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice), // «да» голосом — тот же Confirm, что кивок (S87, T111f2b3)
            [VoiceAction.No] = command => new FlowCommand(CommandKind.Cancel, null, FlowSource.Voice), // «нет» голосом — тот же Cancel, что покачивание (S155, T155)
            [VoiceAction.Back] = command => new FlowCommand(CommandKind.Back, null, FlowSource.Voice), // «назад» — строка Back ведёт, куда ведёт кнопка (S1)
            [VoiceAction.Resume] = command => new FlowCommand(CommandKind.Resume, null, FlowSource.Voice),
            [VoiceAction.Restart] = command => new FlowCommand(CommandKind.Restart, null, FlowSource.Voice),
            [VoiceAction.Start] = command => new FlowCommand(CommandKind.Start, null, FlowSource.Voice),
            [VoiceAction.ToTracks] = command => new FlowCommand(CommandKind.ToTracks, null, FlowSource.Voice),
            [VoiceAction.PageNext] = command => new FlowCommand(CommandKind.PageNext, null, FlowSource.Voice), // «дальше» — листание командой (S2, S4)
            [VoiceAction.PagePrev] = command => new FlowCommand(CommandKind.PagePrev, null, FlowSource.Voice),
            [VoiceAction.Style] = command => string.IsNullOrEmpty(command.GenreCode)
                ? null // стиль без кода — перевода нет, как прежняя default-ветка
                : new FlowCommand(CommandKind.Press, Targets.RecordGenre(command.GenreCode!), FlowSource.Voice), // стиль голосом открывает его записи (S143)
            [VoiceAction.FilterBasic] = command => new FlowCommand(CommandKind.Press, Targets.RecordClassBasic, FlowSource.Voice),
            [VoiceAction.FilterAdvanced] = command => new FlowCommand(CommandKind.Press, Targets.RecordClassAdvanced, FlowSource.Voice),
            [VoiceAction.FilterFull] = command => new FlowCommand(CommandKind.Press, Targets.RecordClassFull, FlowSource.Voice),
            [VoiceAction.OpenType] = command => command.TypeNumber == null
                ? null // «связка» без номера — перевода нет, как прежняя default-ветка
                : new FlowCommand(CommandKind.Press, Targets.RecordOpenType(command.TypeNumber.Value), FlowSource.Voice),
            [VoiceAction.Profile] = command => new FlowCommand(CommandKind.Press, Targets.ProfileOpen, FlowSource.Voice),
            [VoiceAction.SpeedDown] = command => new FlowCommand(CommandKind.Press, Targets.SpeedDown, FlowSource.Voice),
            [VoiceAction.SpeedUp] = command => new FlowCommand(CommandKind.Press, Targets.SpeedUp, FlowSource.Voice),
            [VoiceAction.SpeedNormal] = command => new FlowCommand(CommandKind.Press, Targets.SpeedNormal, FlowSource.Voice),
            [VoiceAction.ViewAngle] = command => command.TypeNumber == null
                ? null // «ракурс» без номера — перевода нет, как прежняя default-ветка
                : new FlowCommand(
                    CommandKind.Press,
                    Targets.Camera("c" + command.TypeNumber.Value.ToString("00", CultureInfo.InvariantCulture)),
                    FlowSource.Voice),
            [VoiceAction.ViewsTwo] = command => new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(2), FlowSource.Voice),
            [VoiceAction.ViewsOne] = command => new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(1), FlowSource.Voice),
        };

        private readonly VoiceController? voice;
        private readonly UserInput input;
        private readonly SessionJournal? journal;
        private bool disposed;

        /// <summary>Контроллер голоса допускает null: безоконные проверки подают команды
        /// прямым вызовом Command; подписка ставится только на реальный контроллер.</summary>
        public VoiceInput(VoiceController? voice, UserInput input, SessionJournal? journal)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.journal = journal;
            if (voice != null)
            {
                this.voice = voice;
                voice.Command += Command;
                voice.Heard += HeardPhrase;
            }
        }

        /// <summary>Итоговый текст, не переведённый в команду (диагностика T112z-b1-e-k): строка
        /// в журнал тем же каналом Note, что статусы голоса («голос: ...»); окно не меняется.</summary>
        private void HeardPhrase(string text, double confidence)
        {
            if (VoicePhraseTable.Default.Parse(text, confidence, 0.0) != null)
            {
                return; // команда из фразы есть: её пишет Command строкой ввода «voice»
            }

            journal?.Note("event", "голос услышал: «" + text + "» (уверенность "
                + confidence.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ")");
        }

        /// <summary>Голосовая команда (событие контроллера и путь проверок): строка ввода,
        /// проверка режима оформления, перевод фразы таблицей (T111f11b) и подача команды
        /// в единый вход; перевода нет — команда ничего не делает.</summary>
        public void Command(VoiceCommand command)
        {
            journal?.Input("voice", "«" + command.Text + "»: " + command.Action); // фраза и действие команды (T110ad2, контракт «Ввод»)
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            var flowCommand = Translate(command);
            if (flowCommand.HasValue)
            {
                input.Submit(flowCommand.Value); // куда идти — решает таблица переходов (T111f11b)
            }
        }

        /// <summary>Таблица обработчиков (T112s-b4): запись по действию даёт команду вида
        /// и цель, данные вызова обработчик берёт из command; действия без записи в таблице
        /// (None и прочее) перевода не имеют (T111f11b). Состояние окна таблица не читает.</summary>
        internal static FlowCommand? Translate(VoiceCommand command)
        {
            return Handlers.TryGetValue(command.Action, out var handler)
                ? handler(command)
                : null; // действия без записи в таблице: перевода нет (T111f11b)
        }

        /// <summary>Снятие подписки на событие контроллера.</summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            if (voice != null)
            {
                voice.Command -= Command;
                voice.Heard -= HeardPhrase;
            }
        }
    }
}
