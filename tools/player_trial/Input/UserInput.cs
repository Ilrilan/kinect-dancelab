// T111f2b1: единственный вход команд в игру (specs/player/trial-architecture.md, Contract
// «Переходники: один вход команд»): источники вызывают методы; получить команды может только
// тот, кому UserInput отдан при создании (раковина), второго подписчика нет по построению.
// Команда всегда исполняется в потоке интерфейса: раковине она передаётся через маршалер (К9).

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Единственный вход команд: Confirm/Cancel/Back/Press и прямая подача
    /// команды; виды-события попытки принимаются только с источником Program (T111f3b0).</summary>
    internal sealed class UserInput
    {
        private readonly Action<FlowCommand> sink;
        private readonly Action<Action> marshalToUi;

        public UserInput(Action<FlowCommand> sink, Action<Action> marshalToUi, InputOptions options)
        {
            this.sink = sink ?? throw new ArgumentNullException(nameof(sink));
            this.marshalToUi = marshalToUi ?? throw new ArgumentNullException(nameof(marshalToUi));
            Options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>Включатели источников: тот же экземпляр, что передан при создании;
        /// источники зависят только от UserInput (Contract «Переходники»).</summary>
        public InputOptions Options { get; }

        /// <summary>«Да»: кивок, голосовое «да», кнопка подтверждения.</summary>
        public void Confirm(FlowSource source)
        {
            Submit(new FlowCommand(CommandKind.Confirm, null, source));
        }

        /// <summary>«Нет»: покачивание, кнопка отказа.</summary>
        public void Cancel(FlowSource source)
        {
            Submit(new FlowCommand(CommandKind.Cancel, null, source));
        }

        /// <summary>«Назад»: шапка, клавиша.</summary>
        public void Back(FlowSource source)
        {
            Submit(new FlowCommand(CommandKind.Back, null, source));
        }

        /// <summary>Нажатие цели: идентификатор из Targets; пустая цель — ArgumentException,
        /// в раковину ничего не уходит (Contract «Переходники»).</summary>
        public void Press(string targetId, FlowSource source)
        {
            if (string.IsNullOrEmpty(targetId))
            {
                throw new ArgumentException("цель нажатия пуста", nameof(targetId));
            }

            Submit(new FlowCommand(CommandKind.Press, targetId, source));
        }

        /// <summary>Прямая подача команды: в раковину уходит только через маршалер —
        /// ровно один вызов маршалера на команду (Contract «Переходники»). Виды-события
        /// попытки (T111f3b0) принимаются только с источником Program — источники ввода
        /// подать их не могут (спека trial-play-states.md, «Команды и события ступени Play»);
        /// чужой источник — ArgumentException, в раковину ничего не уходит.</summary>
        public void Submit(in FlowCommand command)
        {
            if (IsAttemptEvent(command.Kind) && command.Source != FlowSource.Program)
            {
                throw new ArgumentException(
                    "событие попытки подаётся только с источником Program: " + command.Kind,
                    nameof(command));
            }

            var copy = command; // параметр in нельзя замкнуть в лямбде
            marshalToUi(() => sink(copy));
        }

        /// <summary>Вид команды — событие попытки: единственный источник — Program.</summary>
        private static bool IsAttemptEvent(CommandKind kind)
        {
            return kind == CommandKind.CountdownTick
                || kind == CommandKind.StartPoseHeld
                || kind == CommandKind.PlaybackEnded
                || kind == CommandKind.StopPoseFired
                || kind == CommandKind.PauseScreensClosed; // окно закрыло экраны паузы само (B7c)
        }
    }
}
