// T111f8sl16: полоса итоговой карточки — подвид вида GameChrome
// (specs/player/architecture.md, задача T111f8 «Размеры файлов»): тёмная подложка,
// строка подсказки жестов и полоса из двух кнопок «Старт» и «К трекам» (S151, T110y4).
// Построение (бывший кусок GameChrome.BuildOverlay) и раскладка от игровой площади
// (бывший GameChrome.UpdateFinalBandLayout) — здесь; показ и скрытие полосы и правило
// видимости нижней полосы HUD остаются за видом.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Полоса итоговой карточки (S151, редакция 3, T110y4): та же рамка снизу,
    /// что у меню паузы — строка подсказки жестов над полосой из двух кнопок «Старт»
    /// (повторить попытку) и «К трекам» по StripMath.Slots(2, W, H, false), кнопки
    /// не шире 0,50 H, ряд по центру; под ними тёмная подложка. Кнопки — цели жеста
    /// (ореолы рисует слой жестов, S95); команду объявляет кнопка (T111f5d2p).</summary>
    internal sealed class FinalBand
    {
        private TextBlock _finalHint = null!;
        private Grid _finalBand = null!;
        private readonly Button[] _finalBandButtons = new Button[2];

        /// <summary>Корень полосы: панель целей жестов на итогах (S151) — видимость
        /// и место в оверлее ведёт вид.</summary>
        public Grid Root { get; private set; } = null!;

        /// <summary>Строка подсказки полосы — для безоконных тестов подвида.</summary>
        internal TextBlock HintText => _finalHint;

        /// <summary>Кнопки полосы в порядке «Старт», «К трекам» — для безоконных тестов.</summary>
        internal IReadOnlyList<Button> Buttons => _finalBandButtons;

        /// <summary>Построение полосы итогов (бывший кусок GameChrome.BuildOverlay).</summary>
        public Grid Build()
        {
            var finalBandGrid = new Grid
            {
                VerticalAlignment = VerticalAlignment.Bottom,
                Visibility = Visibility.Collapsed,
            };
            Root = finalBandGrid;
            for (var i = 0; i < 4; i++)
            {
                finalBandGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            // тёмная подложка под строкой подсказки и полосой (S151): кадр игры над ней виден
            var finalBackdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xD9, 0x0A, 0x0E, 0x14)),
                Tag = BandItem.NoGestureTag, // подложка не цель жеста
            };
            Grid.SetRowSpan(finalBackdrop, 4);
            finalBandGrid.Children.Add(finalBackdrop);

            _finalHint = GameStyle.MakeText(GestureHints.GestureHintFinal, 18, GameStyle.Solid(GameStyle.DimColor));
            _finalHint.VerticalAlignment = VerticalAlignment.Center;
            _finalHint.Tag = BandItem.NoGestureTag; // строка подсказки целей не даёт («Считалка»)
            // тёмная подложка строки подсказки (правка первого контура T110y3f): серый текст
            // поверх светлого кадра читается плохо — плашка цветом панели (PanelColor, alpha
            // 0xE6 ≈ 0,9) со скруглением плашек, шириной по строке текста с полями 12 px;
            // текст и его положение не меняются (строка 0, слева, отступ 16)
            var finalHintPlate = GameStyle.MakePlate();
            finalHintPlate.Padding = new Thickness(12, 0, 12, 0);
            finalHintPlate.HorizontalAlignment = HorizontalAlignment.Left;
            finalHintPlate.VerticalAlignment = VerticalAlignment.Center;
            finalHintPlate.Margin = new Thickness(16, 0, 0, 0);
            finalHintPlate.Tag = BandItem.NoGestureTag; // подложка целей не даёт
            finalHintPlate.Child = _finalHint;
            Grid.SetRow(finalHintPlate, 0);
            finalBandGrid.Children.Add(finalHintPlate);

            _finalBand = new Grid();
            Grid.SetRow(_finalBand, 2);
            finalBandGrid.Children.Add(_finalBand);

            var finalBandHandlers = new[]
            {
                (Text: CommandLabels.Start, Kind: CommandKind.Retry),
                (Text: "К трекам", Kind: CommandKind.ToTracks),
            };
            for (var i = 0; i < finalBandHandlers.Length; i++)
            {
                // кнопка полосы: тот же вид, что у кнопок экранов до трека (T110y1); размер ведёт
                // UpdateFinalBandLayout по слотам StripMath.Slots(2, W, H, false). Команду объявляет
                // кнопка (T111f5d2p): вид без цели (T111f5d2b), мышь и жест ведёт таблица переходов
                var button = TargetButtons.MakeBandButton(
                    finalBandHandlers[i].Text, 390.0, StripMath.BandHeightFrac * 780.0);
                button.Tag = BandItem.BandTargetTag; // цель жеста с ореолом (S151, T110y4)
                FlowDecl.SetKind(button, finalBandHandlers[i].Kind); // без цели, как GameChrome.NoButton.cs
                _finalBandButtons[i] = button;
                _finalBand.Children.Add(button);
            }

            return finalBandGrid;
        }

        /// <summary>Размеры полосы от игровой площади (S151, редакция 3, T110y4; бывший
        /// GameChrome.UpdateFinalBandLayout): строки в долях H — подсказка 0,033, зазор
        /// StripMath.BandGapFrac (S148, ревью T112z-e5-c), полоса, нижнее поле, панель
        /// по нижнему краю; кнопки полосы по StripMath.Slots(2, W, H, false), высота
        /// кнопки BandHeightFrac · H, шрифт 0,023 H.</summary>
        public void Layout(double width, double height)
        {
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            var root = Root;
            // строки: подсказка, зазор из одного места (S148, ревью T112z-e5-c — строка
            // подсказки целиком выше ореолов полосы, как на паузе), полоса, нижнее поле
            root.Height = (0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062) * height;
            var rows = new[] { 0.033, StripMath.BandGapFrac, StripMath.BandHeightFrac, 0.062 };
            for (var i = 0; i < rows.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(rows[i] * height);
            }

            _finalHint.FontSize = 0.023 * height;
            PauseBandLayout.SizePauseBand(_finalBand, new List<Button>(_finalBandButtons), false, width, height);
        }
    }
}
