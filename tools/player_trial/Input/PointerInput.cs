// T111f2c2: источник мыши (specs/player/trial-architecture.md, Contract «Переходники: один
// вход команд»): нажатие элемента с объявленной командой (FlowDecl.Kind) подаёт команду с
// источником Pointer в единый вход; вид Press даёт Press(цель, Pointer), другой вид — команду
// этого вида. Слушает Click на корне через AddHandler с handledEventsToo (путь один и для
// мыши, и для RaiseEvent проверок); режим оформления не проверяет — мышь работает и в
// отладочном оформлении, как теперь. Кнопка без объявленной команды — ничего: её обработчики
// работают как теперь (временный мост, «Нажатие цели — один путь»).
// T111f5d2i: тот же путь у некнопочного элемента с объявленной командой (карточка записи):
// источник слушает MouseLeftButtonDownEvent на корне (маршрут прямой: при реальном клике
// корень получает своё поднятие с OriginalSource — лист под курсором) и идёт от источника
// вверх по родителям (визуальным, затем логическим) до первого FrameworkElement с
// объявленной командой; кнопка на пути — ничего: кнопку подаёт Click, иначе команда ушла бы
// дважды.

namespace PlayerTrial
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Documents;
    using System.Windows.Input;
    using System.Windows.Media;
    using DanceLab.Core.Flow;

    /// <summary>Перевод нажатий мыши в команды: кнопки с FlowDecl.Kind по Click,
    /// некнопочные элементы с FlowDecl.Kind по MouseLeftButtonDown.</summary>
    internal sealed class PointerInput : IDisposable
    {
        private readonly UIElement root;
        private readonly RoutedEventHandler handler;
        private readonly RoutedEventHandler mouseDown;
        private readonly UserInput input;
        private bool disposed;

        public PointerInput(UIElement root, UserInput input)
        {
            this.root = root ?? throw new ArgumentNullException(nameof(root));
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            handler = OnClick;
            root.AddHandler(Button.ClickEvent, handler, handledEventsToo: true);
            mouseDown = OnMouseDown;
            root.AddHandler(UIElement.MouseLeftButtonDownEvent, mouseDown, handledEventsToo: true);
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
                    Submit(kind.Value, button);
                }
            }
        }

        /// <summary>Нажатие некнопочного элемента (T111f5d2i): от источника события вверх по
        /// родителям до первого FrameworkElement с объявленной командой; кнопка на пути —
        /// ничего (её команду подаёт Click). Источники вне визуального дерева (текстовые
        /// элементы вроде Run) идут по логическим родителям: VisualTreeHelper на них
        /// бросает исключение. Элемент без команды ничего не подаёт: прочие
        /// обработчики MouseLeftButtonDown (PauseScreensView, SceneCanvas) не задеваются.</summary>
        private void OnMouseDown(object sender, RoutedEventArgs e)
        {
            var node = e.OriginalSource as DependencyObject;
            while (node != null)
            {
                if (node is Button)
                {
                    return;
                }

                if (node is FrameworkElement && FlowDecl.GetKind(node) is CommandKind kind)
                {
                    Submit(kind, node);
                    return;
                }

                var parent = node is Visual || node is System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : null;
                if (parent == null && (node is FrameworkElement || node is FrameworkContentElement))
                {
                    parent = LogicalTreeHelper.GetParent(node);
                }

                node = parent;
            }
        }

        /// <summary>Подача команды элемента в единый вход: Press с целью, другой вид —
        /// команда вида; источник Pointer.</summary>
        private void Submit(CommandKind kind, DependencyObject element)
        {
            if (kind == CommandKind.Press)
            {
                input.Press(FlowDecl.GetTarget(element), FlowSource.Pointer);
            }
            else
            {
                input.Submit(new FlowCommand(kind, null, FlowSource.Pointer));
            }
        }

        /// <summary>Снятие подписок корня.</summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            root.RemoveHandler(Button.ClickEvent, handler);
            root.RemoveHandler(UIElement.MouseLeftButtonDownEvent, mouseDown);
        }
    }
}
