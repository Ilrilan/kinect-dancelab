// T111f3b1: источник клавиш (specs/player/trial-play-states.md, «Контракт (проект)» →
// «Новое публичное API»): Space → Press с целью PlayPause, R → Restart, источник Keyboard.
// Строку ввода «key» командных клавиш пишет переходник (принцип 3 родительского контракта:
// строку ввода пишет источник), окно оставляет себе некомандные клавиши (F4, F11, G, V) и их
// строку «key». Команды — только на ступени Play (решает окно, оно знает ступень): вне её
// окно сохраняет сегодняшние обработчики Space и R (S12: клавиши дублируют кнопки окна,
// которые работают и в библиотеке), пока шаги экранов до игры не войдут в таблицу (T111f4).
// Режим оформления переходник не проверяет: как сегодня, клавиши работают и в отладочном,
// и в игровом.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Перевод командных клавиш в команды: Space → Press: PlayPause (S102),
    /// R → Restart («Сначала» через ожидание позы, S104), источник Keyboard; подписок на
    /// события нет — освобождения не требует.</summary>
    internal sealed class KeyboardInput
    {
        private readonly UserInput input;
        private readonly SessionJournal? journal;

        public KeyboardInput(UserInput input, SessionJournal? journal)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.journal = journal;
        }

        /// <summary>Space: строку ввода «key» = Space пишет переходник; на ступени Play —
        /// Press: PlayPause в единый вход, вне её — ничего: окно зовёт прежний обработчик.</summary>
        public void PlayPause(bool command)
        {
            journal?.Input("key", "Space");
            if (command)
            {
                input.Press(Targets.PlayPause, FlowSource.Keyboard);
            }
        }

        /// <summary>R: строку ввода «key» = R пишет переходник; на ступени Play — команда
        /// Restart в единый вход, вне её — ничего: окно зовёт прежний обработчик.</summary>
        public void Restart(bool command)
        {
            journal?.Input("key", "R");
            if (command)
            {
                input.Submit(new FlowCommand(CommandKind.Restart, null, FlowSource.Keyboard));
            }
        }
    }
}
