// T111f2c2: объявление команды на элементе вида (specs/player/architecture.md,
// Contract «Переходники: один вход команд», правило «PointerInput» и «Нажатие цели — один
// путь»): присоединённые свойства FlowDecl.Kind и FlowDecl.Target; вид читает их, источники
// (PointerInput, GestureInput) по ним подают команду. Логики нет: только Get и Set.

namespace DanceLab.Player
{
    using System.Windows;
    using DanceLab.Core.Flow;

    /// <summary>Присоединённые свойства «какая команда объявлена на элементе»:
    /// Kind — вид команды (null — команды нет), Target — идентификатор цели для Press.</summary>
    internal static class FlowDecl
    {
        /// <summary>Вид команды элемента; по умолчанию null — команды нет.</summary>
        public static readonly DependencyProperty KindProperty = DependencyProperty.RegisterAttached(
            "Kind", typeof(CommandKind?), typeof(FlowDecl), new PropertyMetadata(null));

        /// <summary>Идентификатор цели для Press (из Targets); у остальных видов не читается.</summary>
        public static readonly DependencyProperty TargetProperty = DependencyProperty.RegisterAttached(
            "Target", typeof(string), typeof(FlowDecl), new PropertyMetadata(null));

        /// <summary>Плашка шапки экранов до игры (T112z-e4-a): по ней HaloLayout.Build строит
        /// зону полосы шапки «Считалки» (0-0,17 H, ширина не меньше 0,25 H); Tag не годится —
        /// его переключает UpdateHeaderTargetTags. Ставит TargetButtons.MakePlateButton.</summary>
        public static readonly DependencyProperty HeaderPlateProperty = DependencyProperty.RegisterAttached(
            "HeaderPlate", typeof(bool), typeof(FlowDecl), new PropertyMetadata(false));

        public static bool GetHeaderPlate(DependencyObject element)
        {
            return (bool)element.GetValue(HeaderPlateProperty);
        }

        public static void SetHeaderPlate(DependencyObject element, bool value)
        {
            element.SetValue(HeaderPlateProperty, value);
        }

        public static CommandKind? GetKind(DependencyObject element)
        {
            return (CommandKind?)element.GetValue(KindProperty);
        }

        public static void SetKind(DependencyObject element, CommandKind? value)
        {
            element.SetValue(KindProperty, value);
        }

        public static string GetTarget(DependencyObject element)
        {
            return (string)element.GetValue(TargetProperty);
        }

        public static void SetTarget(DependencyObject element, string value)
        {
            element.SetValue(TargetProperty, value);
        }
    }
}
