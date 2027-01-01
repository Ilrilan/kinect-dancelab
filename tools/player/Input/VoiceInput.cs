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
    using System.Globalization;
    using DanceLab.Core.Flow;
    using DanceLab.Voice;

    /// <summary>Перевод голосовых фраз в команды одной таблицей соответствия (T111f11b,
    /// specs/player/commands-change.md, S1 и S2): источник не читает экран и ступень окна,
    /// каждая фраза переводится в одну команду независимо от экрана; источник всех команд —
    /// Voice, куда идти — решает таблица переходов.</summary>
    internal sealed class VoiceInput : IDisposable
    {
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
        /// проверка режима оформления, перевод фразы таблицей соответствия (T111f11b) и
        /// подача команды в единый вход; перевода нет — команда ничего не делает.</summary>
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

        /// <summary>Таблица соответствия голосовых фраз и команд (T111f11b,
        /// specs/player/commands-change.md, «Переходники»): «да» → Confirm, «нет» → Cancel,
        /// «назад» → Back, «старт», «продолжить», «сначала», «к трекам», «дальше» и «назад»
        /// экрана положений → одноимённый вид команды с пустой целью, «стиль N» →
        /// Press: Record.Genre:&lt;код&gt; (код пуст — перевода нет), «все», «базовые»,
        /// «продвинутые» → Press целей вкладок класса, «связка N» → Press:
        /// Record.OpenType:&lt;номер&gt; (номера нет — перевода нет), «выбрать профиль» →
        /// Press: Profile.Open, «медленнее», «быстрее», «обычная скорость» → Press целей
        /// скорости, «ракурс N» → Press: Camera:cNN (номера нет — перевода нет),
        /// «два/один ракурс» → Press: PauseViewsCount:2/1; остальные фразы (None и прочее)
        /// перевода не имеют. Состояние окна таблица не читает.</summary>
        internal static FlowCommand? Translate(VoiceCommand command)
        {
            switch (command.Action)
            {
                case VoiceAction.Yes:
                    return new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice); // «да» голосом — тот же Confirm, что кивок (S87, T111f2b3)
                case VoiceAction.No:
                    return new FlowCommand(CommandKind.Cancel, null, FlowSource.Voice); // «нет» голосом — тот же Cancel, что покачивание (S155, T155)
                case VoiceAction.Back:
                    return new FlowCommand(CommandKind.Back, null, FlowSource.Voice); // «назад» — строка Back ведёт, куда ведёт кнопка (S1)
                case VoiceAction.Resume:
                    return new FlowCommand(CommandKind.Resume, null, FlowSource.Voice);
                case VoiceAction.Restart:
                    return new FlowCommand(CommandKind.Restart, null, FlowSource.Voice);
                case VoiceAction.Start:
                    return new FlowCommand(CommandKind.Start, null, FlowSource.Voice);
                case VoiceAction.ToTracks:
                    return new FlowCommand(CommandKind.ToTracks, null, FlowSource.Voice);
                case VoiceAction.PageNext:
                    return new FlowCommand(CommandKind.PageNext, null, FlowSource.Voice); // «дальше» — листание командой (S2, S4)
                case VoiceAction.PagePrev:
                    return new FlowCommand(CommandKind.PagePrev, null, FlowSource.Voice);
                case VoiceAction.Style when !string.IsNullOrEmpty(command.GenreCode):
                    return new FlowCommand(CommandKind.Press, Targets.RecordGenre(command.GenreCode!), FlowSource.Voice); // стиль голосом открывает его записи (S143)
                case VoiceAction.FilterBasic:
                    return new FlowCommand(CommandKind.Press, Targets.RecordClassBasic, FlowSource.Voice);
                case VoiceAction.FilterAdvanced:
                    return new FlowCommand(CommandKind.Press, Targets.RecordClassAdvanced, FlowSource.Voice);
                case VoiceAction.FilterFull:
                    return new FlowCommand(CommandKind.Press, Targets.RecordClassFull, FlowSource.Voice);
                case VoiceAction.OpenType when command.TypeNumber != null:
                    return new FlowCommand(CommandKind.Press, Targets.RecordOpenType(command.TypeNumber.Value), FlowSource.Voice); // «связка N» (S2)
                case VoiceAction.Profile:
                    return new FlowCommand(CommandKind.Press, Targets.ProfileOpen, FlowSource.Voice);
                case VoiceAction.SpeedDown:
                    return new FlowCommand(CommandKind.Press, Targets.SpeedDown, FlowSource.Voice);
                case VoiceAction.SpeedUp:
                    return new FlowCommand(CommandKind.Press, Targets.SpeedUp, FlowSource.Voice);
                case VoiceAction.SpeedNormal:
                    return new FlowCommand(CommandKind.Press, Targets.SpeedNormal, FlowSource.Voice);
                case VoiceAction.ViewAngle when command.TypeNumber != null:
                    return new FlowCommand(
                        CommandKind.Press,
                        Targets.Camera("c" + command.TypeNumber.Value.ToString("00", CultureInfo.InvariantCulture)),
                        FlowSource.Voice);
                case VoiceAction.ViewsTwo:
                    return new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(2), FlowSource.Voice);
                case VoiceAction.ViewsOne:
                    return new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(1), FlowSource.Voice);
                default:
                    return null; // None и прочее: перевода нет (T111f11b)
            }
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
