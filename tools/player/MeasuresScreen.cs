// MeasuresScreen.cs — экран «Мерки»: таблица мерок выбранного игрока в поле содержания.
// Вынесено из PreGameChrome.Profiles.cs (T111f8sl25, правило размеров файлов): код
// перенесён без изменений; сетка экрана, выбор игрока и общие элементы рамки остаются
// в PreGameChrome и передаются параметрами конструктора и методов.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «Мерки» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет, таблица
    /// мерок выбранного игрока в поле содержания, целей нет, кроме шапки; мерок нет —
    /// как они измеряются. Сетка экрана (measuresScreen) принадлежит PreGameChrome: её
    /// видимость ведёт навигация — она передаётся параметром (T111f8sl25).
    /// </summary>
    internal sealed class MeasuresScreen
    {
        private readonly Panel contentPanel;
        private readonly List<FrameworkElement?> contentRowElements;
        private readonly List<Button> contentRowButtons;
        private readonly Action<TextBlock?> setContentRowLabel;
        private readonly Action<bool, BandItem[]> setBand;
        private readonly List<FrameworkElement> cardsRowElements;
        private readonly Grid measuresScreen;
        private readonly Func<string, UserProfile?> profileById;

        public MeasuresScreen(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            List<FrameworkElement> cardsRowElements,
            Grid measuresScreen,
            Func<string, UserProfile?> profileById)
        {
            this.contentPanel = contentPanel;
            this.contentRowElements = contentRowElements;
            this.contentRowButtons = contentRowButtons;
            this.setContentRowLabel = setContentRowLabel;
            this.setBand = setBand;
            this.cardsRowElements = cardsRowElements;
            this.measuresScreen = measuresScreen;
            this.profileById = profileById;
        }

        /// <summary>Экран «Мерки» (S147, T109ld; рамка редакции 3, T110y3a): тело
        /// RebuildMeasures из PreGameChrome.Profiles.cs без изменений (T111f8sl25).
        /// selectedProfileId — выбор игрока экранов профилей.</summary>
        public void Rebuild(string? selectedProfileId)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            cardsRowElements.Clear();
            setBand(false, Array.Empty<BandItem>()); // полосы нет: поле содержания растянуто (T110y3a)
            // таблица стоит в поле содержания: экран мерок переносят из корня прежней рамки
            // (правило перевоза: отвязать от прежнего хозяина перед добавлением)
            TargetButtons.DetachFromParent(measuresScreen);
            contentPanel.Children.Add(measuresScreen);
            measuresScreen.Children.Clear();
            var selected = selectedProfileId == null ? null : profileById(selectedProfileId);
            if (selected == null)
            {
                measuresScreen.Children.Add(MeasureRows.CenteredText("Выберите профиль или создайте новый", GameStyle.DimColor));
                return;
            }

            var table = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 420,
            };
            if (selected.Reference.IsValid)
            {
                var reference = selected.Reference;
                MeasureRows.AddMeasureRow(table, "Рост", ProfileTexts.Cm(reference.HeightM));
                MeasureRows.AddMeasureRow(table, "Плечи", ProfileTexts.Cm(reference.ShoulderM));
                MeasureRows.AddMeasureRow(table, "Таз", ProfileTexts.Cm(reference.HipM));
                MeasureRows.AddMeasureRow(table, "Руки", ProfileTexts.Cm(reference.ArmM));
                MeasureRows.AddMeasureRow(table, "Ноги", ProfileTexts.Cm(reference.LegM));
                MeasureRows.AddMeasureRow(table, "Торс", ProfileTexts.Cm(reference.TorsoM));
            }
            else
            {
                var empty = MeasureRows.CenteredText(
                    "Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком",
                    GameStyle.DimColor);
                empty.HorizontalAlignment = HorizontalAlignment.Center;
                table.Children.Add(empty);
            }

            measuresScreen.Children.Add(table);
        }
    }
}
