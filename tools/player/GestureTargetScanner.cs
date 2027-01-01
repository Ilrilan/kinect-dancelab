// GestureTargetScanner.cs — сбор целей жестов: обход визуального дерева корня
// (видимые кнопки и элементы с прикреплённым действием, в границах окна) и цели паузы
// и итогов (корень полосы итогов, экраны паузы, кнопка «Нет» шапки первой). Сущность
// вынесена из MainWindow.Input.cs слово в слово (T111f8in1, specs/player/architecture.md,
// принцип 11); состояние окна сущность читает через узкую поверхность IGestureScanHost.
// T112s-c8 (решение по ревью): переходник слоя окна, не фича — файл перенесён из Features/
// в корень tools/player/ рядом с InputWindowHost.cs, его единственным хостом.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для сбора целей жестов (T111f8in1): только члены,
    /// которые читают перенесённые тела (разведка facts-input-members, G1).</summary>
    internal interface IGestureScanHost
    {
        /// <summary>Показана итоговая карточка (вуаль итогов): цели — её полоса.</summary>
        bool FinalShown { get; }
        /// <summary>Корень полосы итоговой карточки.</summary>
        Panel FinalBandRoot { get; }
        /// <summary>Открыт экран «Ракурсы эталона» паузы.</summary>
        bool PauseViewsOpen { get; }
        /// <summary>Корень экрана «Ракурсы эталона».</summary>
        Panel PauseViewsRoot { get; }
        /// <summary>Открыт экран положений паузы.</summary>
        bool PauseCameraOpen { get; }
        /// <summary>Корень экрана положений.</summary>
        Panel PauseCameraRoot { get; }
        /// <summary>Корень меню паузы.</summary>
        Panel PauseMenuRoot { get; }
        /// <summary>Кнопка «Нет» шапки: первая цель, когда видима (S155).</summary>
        Button NoButton { get; }
        /// <summary>Меню паузы открыто: без открытых экранов цели — его кнопки.</summary>
        bool PauseMenuOpen { get; }
        /// <summary>Корень игровой площади: координаты целей меряются от него (S74).
        /// Разрешённый остаток типа окна (T112s-c6f): цели переводятся в систему координат
        /// оболочки через TransformToAncestor(host.Shell) — нужна сама ось-предок, числами
        /// её не заменить; сужение этого входа — отдельный пункт списка доработок.</summary>
        Grid Shell { get; }
    }

    /// <summary>Сбор целей жестов (S74, S103, S148, S151, T109le, T110y4): выбор корня паузы
    /// или итогов и обход визуального дерева. Обход дерева и геометрия чистые: тестируются
    /// без окна на фиктивном дереве.</summary>
    internal sealed class GestureTargetScanner
    {
        private readonly IGestureScanHost host;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public GestureTargetScanner(IGestureScanHost host)
        {
            this.host = host;
        }

        /// <summary>Цели жестов на паузе и итогах (S103, S148, S151 layout-gesture.md,
        /// T109le, T110y4): на итоговой карточке — только две кнопки полосы итогов («Старт» и
        /// «К трекам», жесты работают как на паузе); открытый экран «Ракурсы эталона» — только
        /// его кнопки, открытый экран положений — только его кнопки; иначе открытое меню паузы —
        /// четыре главные кнопки по центру. Исключение из «полосы HUD вне жестов» (решение
        /// ведущего, S155: кнопка «работает с любым способом подтверждения»): кнопка «Нет»
        /// шапки — первая цель, когда видима (все ветки паузы: меню, экран положений,
        /// «Ракурсы эталона»); на итогах и в танце она скрыта и среди целей её нет. Полосы HUD
        /// прочие целей не имеют (Tag «no-gesture» целиком).</summary>
        internal List<GestureTarget> CollectPauseGestureTargets()
        {
            var targets = host.FinalShown
                ? CollectGestureTargets(host.FinalBandRoot) // итоги: две кнопки полосы (S151)
                : host.PauseViewsOpen
                    ? CollectGestureTargets(host.PauseViewsRoot)
                    : host.PauseCameraOpen
                        ? CollectGestureTargets(host.PauseCameraRoot)
                        : host.PauseMenuOpen
                            ? CollectGestureTargets(host.PauseMenuRoot)
                            : new List<GestureTarget>(); // без меню паузы целей жеста нет (S148)
            if (host.NoButton.Visibility == Visibility.Visible)
            {
                try
                {
                    targets.Insert(0, new GestureTarget(host.NoButton,
                        host.NoButton.TransformToAncestor(host.Shell).TransformBounds(new Rect(host.NoButton.RenderSize))));
                }
                catch (InvalidOperationException)
                {
                    // ещё не в визуальном дереве корня: цели нет
                }
            }

            return targets;
        }


        /// <summary>Цели жестов видимого экрана: кнопки и элементы с прикреплённым действием, в границах окна (S74).</summary>
        internal List<GestureTarget> CollectGestureTargets(DependencyObject root)
        {
            var list = new List<GestureTarget>();
            CollectGestureTargets(root, list);
            return list;
        }

        private void CollectGestureTargets(DependencyObject node, List<GestureTarget> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && element.IsVisible
                    && (element.Tag as string) != BandItem.NoGestureTag
                    && ((element is Button button && button.IsEnabled) || FlowDecl.GetKind(element) != null)) // некнопочный с командой — тоже цель (T111f5d2i)
                {
                    try
                    {
                        var bounds = element.TransformToAncestor(host.Shell).TransformBounds(new Rect(element.RenderSize));
                        if (bounds.Width > 0 && bounds.Height > 0)
                        {
                            list.Add(new GestureTarget(element, bounds));
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // элемент ещё не в визуальном дереве корня: цели нет
                    }
                }

                if (child is Visual || child is Visual3D)
                {
                    CollectGestureTargets(child, list);
                }
            }
        }
    }
}
