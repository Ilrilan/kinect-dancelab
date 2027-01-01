// RecordsCardFactory.cs — карточка записи на «Записях» (T111f8sl9, правило размеров файлов):
// название в две строки, длительность, шкала сложности, подсветка наведения и команда
// Record.Open. Вынесено из PreGameChrome.Styles.cs (тело MakeRecordsCard); длительность и
// звёзды подставляются делегатами (RecordCardStars.FormatDuration и RecordCardStars.MakeStars через RecordsLibrary), первая
// запись связки — параметром вместо приватной карточки RecordCard.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Карточка записи на «Записях» (S144; T110y3a): название в две строки, длительность и шкала
    /// сложности; мышь и жест открывают карточку командой Record.Open:Seq (T111f5d2i). Геометрию
    /// слота ряда ставит PlaceCardsRow.
    /// </summary>
    internal sealed class RecordsCardFactory
    {
        private readonly Func<double, string> formatDuration;
        private readonly Func<int?, FrameworkElement> makeStars;

        public RecordsCardFactory(Func<double, string> formatDuration, Func<int?, FrameworkElement> makeStars)
        {
            this.formatDuration = formatDuration;
            this.makeStars = makeStars;
        }

        /// <summary>Строит карточку первой записи связки (S144): длительность из Stats записи,
        /// шкала сложности — параметр сборки (T112s-b6-b); без передачи — умолчание ядра
        /// DifficultyScale.Default; Stats нет — прочерк.</summary>
        public FrameworkElement Create(RecordEntry first, string title, DifficultyScale? difficultyScale = null)
        {
            var scale = difficultyScale ?? DifficultyScale.Default;
            var body = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10),
            };
            var titleLabel = GameStyle.MakeText(title, 22, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            titleLabel.TextWrapping = TextWrapping.Wrap; // название в две строки (S144)
            titleLabel.TextAlignment = TextAlignment.Center;
            titleLabel.MaxHeight = 70; // две строки шрифта 22: длинные названия обрезаются, целиком в подсказке
            titleLabel.TextTrimming = TextTrimming.CharacterEllipsis;
            titleLabel.ToolTip = title;
            body.Children.Add(titleLabel);
            var duration = GameStyle.MakeText(
                    first.Stats == null ? "—" : formatDuration(first.Stats.DurationSec),
                    15,
                    GameStyle.Solid(GameStyle.DimColor));
            duration.HorizontalAlignment = HorizontalAlignment.Center;
            duration.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(duration);
            var stars = makeStars(first.Stats?.Difficulty(scale));
            stars.HorizontalAlignment = HorizontalAlignment.Center;
            stars.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(stars);

            var cardBorder = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Cursor = Cursors.Hand,
                Child = body,
            };

            // при наведении рамка акцента: триггер свойства можно задать только стилем (S70, T68)
            var style = new Style(typeof(Border));
            style.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.PanelBorder)));
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.AccentColor)));
            style.Triggers.Add(hover);
            cardBorder.Style = style;

            FlowDecl.SetKind(cardBorder, CommandKind.Press); // команда карточки (T111f5d2i): мышь и жест ведёт таблица, как у кнопок
            FlowDecl.SetTarget(cardBorder, Targets.RecordOpen(first.Seq));
            return cardBorder;
        }
    }
}
