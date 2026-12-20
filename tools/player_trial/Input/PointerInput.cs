// T111f2c2: источник мыши (specs/player/trial-architecture.md, Contract «Переходники: один
// вход команд»): нажатие элемента с объявленной командой (FlowDecl.Kind) подаёт команду с
// источником Pointer в единый вход; вид Press даёт Press(цель, Pointer), другой вид — команду
// этого вида. Слушает Click на корне через AddHandler с handledEventsToo (путь один и для
// мыши, и для RaiseEvent проверок); режим оформления не проверяет — мышь работает и в
// отладочном оформлении, как теперь. Кнопка без объявленной команды — ничего: её обработчики
// работают как теперь (временный мост, «Нажатие цели — один путь»).

namespace PlayerTrial
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using DanceLab.Core.Flow;

    /// <summary>Перевод нажатий мыши в команды: только кнопки с FlowDecl.Kind.</summary>
    internal sealed class PointerInput : IDisposable
    {
        private readonly UIElement root;
        private readonly RoutedEventHandler handler;
        private readonly UserInput input;
        private bool disposed;

        public PointerInput(UIElement root, UserInput input)
        {
            this.root = root ?? throw new ArgumentNullException(nameof(root));
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            handler = OnClick;
            root.AddHandler(Button.ClickEvent, handler, handledEventsToo: true);
        }

        /// <summary>Нажатие кнопки (Click поднимает сама кнопка: Source и OriginalSource — она):
        /// с объявленной командой — команда в единый вход, без неё — ничего (её собственные
        /// обработчики Click действуют, как теперь).</summary>
        private void OnClick(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is Button button)
            {
                var kind = FlowDecl.GetKind(button);
                if (kind.HasValue)
                {
                    if (kind.Value == CommandKind.Press)
                    {
                        input.Press(FlowDecl.GetTarget(button), FlowSource.Pointer);
                    }
                    else
                    {
                        input.Submit(new FlowCommand(kind.Value, null, FlowSource.Pointer));
                    }
                }
            }
        }

        /// <summary>Снятие подписки на Click корня.</summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            root.RemoveHandler(Button.ClickEvent, handler);
        }
    }
}
