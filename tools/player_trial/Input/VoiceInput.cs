// T111f2b3 + T111f3b2: источник голоса (specs/player/trial-architecture.md, Contract «Переходники:
// один вход команд», правило про VoiceInput; specs/player/trial-play-states.md, «Контракт» →
// «Изменения существующего API», пункт VoiceInput): голосовые «да» (Yes → Confirm) и «нет»
// (No → Cancel, S155) идут через единый вход и таблицу переходов — тот же путь, что кивок,
// покачивание и кнопка «Нет» шапки. На ступени Play команды паузы и итогов («продолжить»,
// «сначала», «старт», «к трекам», «ракурс N», «два/один ракурс», «дальше» и «назад» на экране
// положений) решает таблица PlayCommandOf: переходник подаёт команду в общий вход с источником
// Voice, куда идти — таблица. Голосовой «старт» на карточке записи тоже идёт таблицей:
// команда Press цели Record:Start с источником Voice в единый вход (T111f4k3b). Голосовое
// «назад» и остальные команды экранов до игры остаются прежним маршрутом окна (legacyRouter)
// — до решения владельца (заметка под T111f2b2) и до T111f4.
// Строку ввода «voice» с текстом фразы и действием пишет источник (принцип 3) — тот же текст,
// что писало окно. В отладочном оформлении команд нет (К3), строка ввода есть. Проверки зовут
// тот же путь, что событие голоса, открытым методом Command.

namespace PlayerTrial
{
    using System;
    using System.Globalization;
    using DanceLab.Core.Flow;
    using DanceLab.Voice;

    /// <summary>Перевод голосовых фраз в команды: Yes → Confirm(Voice), No → Cancel(Voice)
    /// (S155, T155); на ступени Play — команды паузы и итогов по таблице PlayCommandOf
    /// (T111f3b2); на карточке записи «старт» — командой Press цели Record:Start
    /// (T111f4k3b); для неперенесённых команд («назад», остальные экраны до игры) —
    /// прежнему маршрутизатору окна.</summary>
    internal sealed class VoiceInput : IDisposable
    {
        private readonly VoiceController? voice;
        private readonly UserInput input;
        private readonly SessionJournal? journal;
        private readonly Action<VoiceCommand> legacyRouter;
        private readonly Func<bool> onPlayStage;
        private readonly Func<bool> onRecordCard;
        private bool disposed;

        /// <summary>Контроллер голоса допускает null: безоконные проверки подают команды
        /// прямым вызовом Command; подписка ставится только на реальный контроллер.
        /// onPlayStage — проверка окна «автомат на ступени Play» (T111f3b2): окно передаёт
        /// () =&gt; stage == Stage.Play. onRecordCard — проверка окна «карточка записи»
        /// (T111f4k3b): окно передаёт () =&gt; stage == Stage.PreGame &amp;&amp;
        /// preGame.CurrentScreen == PreGameScreen.Record; null — карточки нет (проверки
        /// источника без окна).</summary>
        public VoiceInput(VoiceController? voice, UserInput input, SessionJournal? journal, Action<VoiceCommand> legacyRouter, Func<bool> onPlayStage, Func<bool>? onRecordCard = null)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.journal = journal;
            this.legacyRouter = legacyRouter ?? throw new ArgumentNullException(nameof(legacyRouter));
            this.onPlayStage = onPlayStage ?? throw new ArgumentNullException(nameof(onPlayStage));
            this.onRecordCard = onRecordCard ?? (() => false);
            if (voice != null)
            {
                this.voice = voice;
                voice.Command += Command;
            }
        }

        /// <summary>Голосовая команда (событие контроллера и путь проверок): строка ввода,
        /// проверка режима оформления, «да» — Confirm(Voice) и «нет» — Cancel(Voice) в
        /// единый вход (S155), на ступени Play — команда паузы и итогов по таблице
        /// PlayCommandOf (T111f3b2), на карточке записи «старт» — Press цели Record:Start
        /// (T111f4k3b), остальное — прежний маршрут окна.</summary>
        public void Command(VoiceCommand command)
        {
            journal?.Input("voice", "«" + command.Text + "»: " + command.Action); // фраза и действие команды (T110ad2, контракт «Ввод»)
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            if (command.Action == VoiceAction.Yes)
            {
                input.Confirm(FlowSource.Voice); // «да» голосом — тот же Confirm, что кивок (S87, T111f2b3)
                return;
            }

            if (command.Action == VoiceAction.No)
            {
                input.Cancel(FlowSource.Voice); // «нет» голосом — тот же Cancel, что покачивание и кнопка «Нет» (S155, T155)
                return;
            }

            if (onPlayStage() && PlayCommandOf(command, out var flowCommand))
            {
                input.Submit(flowCommand); // команду ступени Play решает таблица: переходник только переводит фразу (T111f3b2)
                return;
            }

            if (onRecordCard() && command.Action == VoiceAction.Start)
            {
                input.Submit(new FlowCommand(CommandKind.Press, Targets.RecordStart, FlowSource.Voice)); // «старт» на карточке — строка Press цели Record:Start, решает таблица (T111f4k3b)
                return;
            }

            legacyRouter(command); // «назад» и остальные команды экранов до игры — прежний маршрут окна до T111f4
        }

        /// <summary>Таблица голосовых команд ступени Play (T111f3b2, specs/player/trial-play-states.md,
        /// «Команды и события ступени Play» и «Таблица переходов ступени Play»): «продолжить» →
        /// Resume, «сначала» → Restart, «старт» → Start, «к трекам» → ToTracks, «дальше» и «назад»
        /// на экране положений → PageNext/PagePrev, «ракурс N» → Press: Camera:cNN, «два ракурса» →
        /// Press: PauseViewsCount:2, «один ракурс» → Press: PauseViewsCount:1; источник каждой
        /// команды — Voice. Команды без строк на ступени Play («назад», «стиль», фильтры,
        /// «тип N», «профиль», «скорость») возвращают false — прежний маршрут окна.</summary>
        internal static bool PlayCommandOf(VoiceCommand command, out FlowCommand flowCommand)
        {
            switch (command.Action)
            {
                case VoiceAction.Resume:
                    flowCommand = new FlowCommand(CommandKind.Resume, null, FlowSource.Voice);
                    return true;
                case VoiceAction.Restart:
                    flowCommand = new FlowCommand(CommandKind.Restart, null, FlowSource.Voice);
                    return true;
                case VoiceAction.Start:
                    flowCommand = new FlowCommand(CommandKind.Start, null, FlowSource.Voice);
                    return true;
                case VoiceAction.ToTracks:
                    flowCommand = new FlowCommand(CommandKind.ToTracks, null, FlowSource.Voice);
                    return true;
                case VoiceAction.PageNext:
                    flowCommand = new FlowCommand(CommandKind.PageNext, null, FlowSource.Voice);
                    return true;
                case VoiceAction.PagePrev:
                    flowCommand = new FlowCommand(CommandKind.PagePrev, null, FlowSource.Voice);
                    return true;
                case VoiceAction.ViewAngle when command.TypeNumber != null:
                    flowCommand = new FlowCommand(
                        CommandKind.Press,
                        Targets.Camera("c" + command.TypeNumber.Value.ToString("00", CultureInfo.InvariantCulture)),
                        FlowSource.Voice);
                    return true;
                case VoiceAction.ViewsTwo:
                    flowCommand = new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(2), FlowSource.Voice);
                    return true;
                case VoiceAction.ViewsOne:
                    flowCommand = new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(1), FlowSource.Voice);
                    return true;
                default:
                    flowCommand = default;
                    return false;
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
            }
        }
    }
}
