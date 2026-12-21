// T111f2b3 + T155: источник голоса (specs/player/trial-architecture.md, Contract «Переходники:
// один вход команд», правило про VoiceInput): голосовые «да» (Yes → Confirm) и «нет»
// (No → Cancel, S155) идут через единый вход и таблицу переходов — тот же путь, что кивок,
// покачивание и кнопка «Нет» шапки. Голосовые «назад» и все прочие голосовые действия
// остаются прежним маршрутом окна (legacyRouter). Строку ввода «voice» с текстом фразы
// и действием пишет источник (принцип 3) — тот же текст, что писало окно. В отладочном
// оформлении команд нет (К3), строка ввода есть. Проверки зовут тот же путь, что событие
// голоса, открытым методом Command.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;
    using DanceLab.Voice;

    /// <summary>Перевод голосовых фраз в команды: Yes → Confirm(Voice), No → Cancel(Voice)
    /// (S155, T155), остальное — прежнему маршрутизатору окна.</summary>
    internal sealed class VoiceInput : IDisposable
    {
        private readonly VoiceController? voice;
        private readonly UserInput input;
        private readonly SessionJournal? journal;
        private readonly Action<VoiceCommand> legacyRouter;
        private bool disposed;

        /// <summary>Контроллер голоса допускает null: безоконные проверки подают команды
        /// прямым вызовом Command; подписка ставится только на реальный контроллер.</summary>
        public VoiceInput(VoiceController? voice, UserInput input, SessionJournal? journal, Action<VoiceCommand> legacyRouter)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.journal = journal;
            this.legacyRouter = legacyRouter ?? throw new ArgumentNullException(nameof(legacyRouter));
            if (voice != null)
            {
                this.voice = voice;
                voice.Command += Command;
            }
        }

        /// <summary>Голосовая команда (событие контроллера и путь проверок): строка ввода,
        /// проверка режима оформления, «да» — Confirm(Voice) и «нет» — Cancel(Voice) в
        /// единый вход (S155), остальное — прежний маршрут окна.</summary>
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

            legacyRouter(command); // «назад» и прочие — прежний маршрут окна до T111f3/T111f5c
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
