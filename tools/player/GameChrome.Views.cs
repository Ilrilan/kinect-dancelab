// GameChrome.Views.cs — объявление поверхности показа IViewsView для фичи ракурсов (T111f5b,
// specs/player/architecture.md, шаблон выноса фичи, п. 3). Файл GameChrome.cs общий с
// параллельными задачами и не правится: класс уже partial, интерфейс объявлен в новой частице.
// T112s-c8a (правило 9): операции кольца ракурсов и азимут призрака — члены узкой части
// IAngleRingView; элементы (холст кольца, кнопки, призрак) принадлежат окну и передаются
// виду один раз (UseAngleRingElements, вызов в конструкторе окна, MainWindow.cs:323, принцип 10
// «окно собирает части»). Тела операций — прежние обращения окна, перенесённые слово в слово.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.View;

namespace DanceLab.Player
{
    internal sealed partial class GameChrome : IViewsView
    {
        // --- элементы кольца ракурсов и призрак (T112s-c8a); имя призрака с префиксом views —
        // у вида есть собственный призрак игрового слоя (attemptGhost в GameChrome.Attempt.cs) ---
        private Canvas viewsAngleRing = null!;
        private List<Button> viewsRingButtons = null!;
        private GhostCanvas viewsGhost = null!;

        /// <summary>Соединение вида с элементами кольца ракурсов и призраком: один вызов окна
        /// при создании фичи ракурсов (T112s-c8a).</summary>
        public void UseAngleRingElements(Canvas angleRing, List<Button> ringButtons, GhostCanvas ghost)
        {
            viewsAngleRing = angleRing;
            viewsRingButtons = ringButtons;
            viewsGhost = ghost;
        }

        /// <summary>Очистить кольцо ракурсов: прежнее тело окна слово в слово.</summary>
        public void ClearAngleRing()
        {
            foreach (var b in viewsRingButtons)
            {
                viewsAngleRing.Children.Remove(b);
            }

            viewsRingButtons.Clear();
        }

        /// <summary>Добавить кнопку ракурса по данным: прежнее тело окна слово в слово, порядок
        /// эффектов прежний (кисти, SetLeft/SetTop, подписка клика, холст, список).</summary>
        public void AddAngleRingButton(string cam, string label, double left, double top, bool selected, Action<string> picked)
        {
            var button = new Button
            {
                Content = label,
                Width = CameraRing.ButtonW,
                Height = CameraRing.ButtonH,
                FontSize = 11,
                Padding = new Thickness(0),
                Tag = cam,
            };
            button.Background = selected ? WindowBrushes.RingActive : WindowBrushes.RingIdle;
            button.Foreground = selected ? WindowBrushes.RingActiveText : WindowBrushes.Text;
            Canvas.SetLeft(button, left);
            Canvas.SetTop(button, top);
            button.Click += (s, e) => picked(cam);
            viewsAngleRing.Children.Add(button);
            viewsRingButtons.Add(button);
        }

        /// <summary>Азимут камеры сцены призрака (S18): пишет GhostCanvas.CameraYawRad.</summary>
        public void SetGhostCameraYaw(double yawRad) => viewsGhost.CameraYawRad = yawRad;

        /// <summary>Подсветка выбранной кнопки кольца (T112s-c8c): прежнее тело цикла
        /// SwitchAngle слово в слово, кисти те же, что в AddAngleRingButton.</summary>
        public void SelectAngleRingButton(string camera)
        {
            foreach (var b in viewsRingButtons)
            {
                var selected = (string)b.Tag == camera;
                b.Background = selected ? WindowBrushes.RingActive : WindowBrushes.RingIdle;
                b.Foreground = selected ? WindowBrushes.RingActiveText : WindowBrushes.Text;
            }
        }
    }
}
