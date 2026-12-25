// ProfileDeleteView.cs — экран «Удалить»: подтверждение удаления профиля (текст в поле
// содержания, полоса «Удалить» и «Отмена») и действия кнопок. Вынесено из
// PreGameChrome.Profiles.cs (T111f8pr1, правило размеров файлов): код перенесён без
// изменений; поле содержания и полоса остаются в PreGameChrome и передаются параметрами
// конструктора; идентификатор удаляемого профиля уехал с экраном, пишет его
// PreGameChrome.OpenProfileDelete.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «Удалить» (S147, T109ld; рамка редакции 3, T110y2): текст подтверждения
    /// в поле содержания, полоса из двух «Удалить», «Отмена» (trial-history, S4).
    /// </summary>
    internal sealed class ProfileDeleteView
    {
        private readonly Panel contentPanel;
        private readonly List<FrameworkElement?> contentRowElements;
        private readonly List<Button> contentRowButtons;
        private readonly Action<TextBlock?> setContentRowLabel;
        private readonly Action<bool, BandItem[]> setBand;
        private readonly Func<List<Button>> bandButtons;
        private readonly Func<double> layoutHeight;
        private readonly Func<string, UserProfile?> profileById;
        private readonly Action<PreGameScreen> show;
        private readonly Action<string> profileDeleted;

        /// <summary>Профиль, для которого открыто подтверждение удаления (S67, T71);
        /// пишет PreGameChrome.OpenProfileDelete (T111f8pr1).</summary>
        internal string? deleteProfileId;

        public ProfileDeleteView(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            Func<List<Button>> bandButtons,
            Func<double> layoutHeight,
            Func<string, UserProfile?> profileById,
            Action<PreGameScreen> show,
            Action<string> profileDeleted)
        {
            this.contentPanel = contentPanel;
            this.contentRowElements = contentRowElements;
            this.contentRowButtons = contentRowButtons;
            this.setContentRowLabel = setContentRowLabel;
            this.setBand = setBand;
            this.bandButtons = bandButtons;
            this.layoutHeight = layoutHeight;
            this.profileById = profileById;
            this.show = show;
            this.profileDeleted = profileDeleted;
        }

        /// <summary>Экран «Удалить» (S147, T109ld; рамка редакции 3, T110y2): текст подтверждения
        /// в поле содержания, полоса из двух «Удалить», «Отмена» (trial-history, S4). Тело из
        /// PreGameChrome.Profiles.cs без изменений (T111f8pr1).</summary>
        public void RebuildProfileDelete()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            var profile = deleteProfileId == null ? null : profileById(deleteProfileId);

            // «Удалить» и «Отмена» с командами (T111f5d2f): мышь и жест ведёт таблица
            // переходов, своих обработчиков нет; прежние действия кнопок —
            // ConfirmProfileDelete и CancelProfileDelete, зовёт действие окна.
            setBand(false, new BandItem[]
            {
                new BandItem("Удалить", CommandKind.Press, Targets.ProfileDelete),
                new BandItem("Отмена", CommandKind.Press, Targets.ProfileDeleteCancel)});
            if (bandButtons().Count > 0 && bandButtons()[0].Content is TextBlock deleteLabel)
            {
                deleteLabel.Foreground = GameStyle.Solid(Color.FromRgb(0xE5, 0x39, 0x35)); // красная кнопка, как прежде (S67, T71)
            }

            // текст подтверждения в поле содержания (S147, T110y2)
            var height = layoutHeight();
            var text = GameStyle.MakeText(
                "Удалить профиль " + (profile == null ? string.Empty : profile.Name)
                + "? История попыток профиля будет удалена.",
                0.028 * height, GameStyle.Solid(GameStyle.TextColor));
            text.TextAlignment = TextAlignment.Center;
            text.TextWrapping = TextWrapping.Wrap;
            text.VerticalAlignment = VerticalAlignment.Center;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.Margin = new Thickness(0.12 * height, 0, 0.12 * height, 0);
            contentPanel.Children.Add(text);
        }
        /// <summary>«Удалить» подтверждения как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — наружу идентификатор удаляемого профиля (окно удаляет профиль и историю),
        /// затем список «Кто играет».</summary>
        public void ConfirmProfileDelete()
        {
            if (deleteProfileId != null)
            {
                profileDeleted(deleteProfileId); // окно удаляет профиль и его историю (trial-history, S4)
            }

            deleteProfileId = null;
            show(PreGameScreen.Profiles); // список перестроен SetProfiles: профиль удалён
        }
        /// <summary>«Отмена» подтверждения как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — сброс выбранного на удаление и возврат на «Профиль».</summary>
        public void CancelProfileDelete()
        {
            deleteProfileId = null;
            show(PreGameScreen.Profile);
        }
    }
}
