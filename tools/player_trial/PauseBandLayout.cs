// Геометрия экранов ракурсов паузы (T110y2): подложка экрана в рамке снизу, раскладка и
// размеры кнопок полосы по слотам StripMath, боковое поле полосы для индикатора листания
// и его центр по вертикали. Чистые функции от размеров площади, состояния нет (образец:
// StripMath, CameraRowsBuilder). Вынесена из GameChrome.cs — подвид PauseCameraScreens,
// задача T111f8j, правило о размерах файлов (specs/player/trial-architecture.md,
// «Размеры и размещение»).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Геометрия экранов ракурсов паузы (T110y2, T111f8j): подложка экрана в рамке
    /// снизу (BuildPauseScreenHost), раскладка и размеры кнопок полосы (PlacePauseBand,
    /// SizePauseBand), боковое поле полосы для индикатора листания (PauseBandSideMargin)
    /// и его центр по вертикали (PauseIndicatorCenterY). Зовут PauseCameraScreens и
    /// раскладка полосы итоговой карточки GameChrome (SizePauseBand).</summary>
    internal static class PauseBandLayout
    {
        /// <summary>Подложка экрана ракурсов паузы в рамке снизу (S148, T110y2): строка
        /// заголовка, зазор, полоса кнопок и нижнее поле (0,05/0,008/0,164/0,062 H);
        /// над полосой — Canvas индикатора листания (стрелки и кольца в боковых полях).</summary>
        internal static Grid BuildPauseScreenHost(string title, out Grid band)
        {
            var host = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            for (var i = 0; i < 4; i++)
            {
                host.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            var backdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = "no-gesture", // подложка не цель жеста
            };
            Grid.SetRowSpan(backdrop, 4);
            host.Children.Add(backdrop);

            var heading = GameStyle.MakeText(title, 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            heading.HorizontalAlignment = HorizontalAlignment.Center;
            heading.VerticalAlignment = VerticalAlignment.Center;
            heading.Tag = "no-gesture";
            Grid.SetRow(heading, 0);
            host.Children.Add(heading);

            band = new Grid();
            Grid.SetRow(band, 2);
            host.Children.Add(band);
            return host;
        }

        /// <summary>Раскладка кнопок полосы экрана паузы (T110y2): слоты StripMath.Slots, кнопка
        /// TargetButtons.MakeBandButton (тот же вид, что на экранах до трека), Tag «band-target»,
        /// клик мышью и жест зовут одно действие (S74). Размеры площади — аргументы (T111f8j:
        /// прежде поля окна GameChrome).</summary>
        internal static void PlacePauseBand(Grid band, IReadOnlyList<BandItem> items, List<Button> placed,
            double width, double height)
        {
            band.Children.Clear();
            placed.Clear();
            var fallbackHeight = StripMath.BandHeightFrac * Math.Max(1.0, Math.Max(height, 780.0));
            foreach (var item in items)
            {
                if (string.IsNullOrEmpty(item.Text) && item.View == null)
                {
                    continue;
                }

                var button = TargetButtons.MakeBandButton(item.Text, StripMath.BandHeightFrac * Math.Max(1.0, height), fallbackHeight, item.View);
                button.Tag = "band-target";
                if (item.Kind is CommandKind kind)
                {
                    // кнопка с командой (T111f5d2p): мышь и жест ведёт таблица переходов по
                    // объявленным FlowDecl виду и цели; своего обработчика нет — иначе действие
                    // выполнилось бы дважды (образец: Band.SetBand, T111f5d2b)
                    FlowDecl.SetKind(button, kind);
                    FlowDecl.SetTarget(button, item.Target!); // конструктор команды несёт цель
                }
                else
                {
                    var click = item.Click;
                    if (click != null)
                    {
                        button.Click += (s, e) => click();
                        Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)
                    }
                }

                TargetButtons.MarkTargetSelected(button, item.Selected);
                band.Children.Add(button);
                placed.Add(button);
            }
        }

        /// <summary>Размеры кнопок полосы экрана паузы от размеров площади (T110y2): слоты
        /// StripMath.Slots, высота кнопки 0,164 H, шрифт 0,028 H.</summary>
        internal static void SizePauseBand(Grid band, List<Button> buttons, bool paged, double width, double height)
        {
            if (buttons.Count == 0)
            {
                return;
            }

            var slots = StripMath.Slots(buttons.Count, width, height, paged);
            var font = 0.028 * height;
            for (var i = 0; i < buttons.Count && i < slots.Count; i++)
            {
                var button = buttons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }

        /// <summary>Боковое поле полосы положений для индикатора (S149): отступ первого слота
        /// по StripMath.Slots; кнопок нет — 0,113 H на листаемой полосе, иначе 0,062 H.
        /// Число кнопок полосы и признак листания — аргументы (T111f8j: прежде поля подвида).</summary>
        internal static double PauseBandSideMargin(int buttonCount, bool paged, double width, double height)
        {
            return buttonCount > 0
                ? StripMath.Slots(buttonCount, width, height, paged)[0].X
                : (paged ? 0.113 : 0.062) * height;
        }

        /// <summary>Центр полосы экранов паузы от верха подложки (T110y2): 0,05 заголовка +
        /// 0,008 зазор + половина полосы.</summary>
        internal static double PauseIndicatorCenterY(double height)
        {
            return (0.05 + 0.008 + StripMath.BandHeightFrac / 2.0) * height;
        }
    }
}
