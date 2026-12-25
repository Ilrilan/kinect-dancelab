// ProfilesListScreen.cs — экран «Кто играет»: построение и листание списка профилей
// страницами по пять. Вынесено из PreGameChrome.Profiles.cs (T111f8sl25, правило размеров
// файлов): код перенесён без изменений; элементы и состояние рамки профильных экранов
// (поле содержания, полоса, строка состояния, страницы, карточки) остаются в PreGameChrome
// и передаются параметрами конструктора и методов.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «Кто играет» (S147, T109ld; рамка редакции 3, T110y2): полоса страницами
    /// по пять — карточки игроков (имя и цвет, текущий отмечен) и последней кнопкой
    /// «Новый профиль»; кнопок страниц нет — листание у края (S149); выбор карточки
    /// открывает «Профиль». Состояние (страница, имена и кнопки карточек, отмеченная
    /// карточка) принадлежит PreGameChrome: его читает навигация и регрессия — оно
    /// передаётся параметрами (T111f8sl25).
    /// </summary>
    internal sealed class ProfilesListScreen
    {
        private readonly Panel contentPanel;
        private readonly List<FrameworkElement?> contentRowElements;
        private readonly List<Button> contentRowButtons;
        private readonly Action<TextBlock?> setContentRowLabel;
        private readonly Action<bool, BandItem[]> setBand;
        private readonly Action<bool, bool, double, double> setPageIndicator;
        private readonly Action<string> setStatusLine;
        private readonly Func<IReadOnlyList<string>> bandTitles;
        private readonly Func<List<Button>> bandButtons;
        private readonly List<string> profileCardNames;
        private readonly Dictionary<string, Button> profileCardButtons;
        private readonly Action<string?> setMarkedProfileCard;

        public ProfilesListScreen(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            Action<bool, bool, double, double> setPageIndicator,
            Action<string> setStatusLine,
            Func<IReadOnlyList<string>> bandTitles,
            Func<List<Button>> bandButtons,
            List<string> profileCardNames,
            Dictionary<string, Button> profileCardButtons,
            Action<string?> setMarkedProfileCard)
        {
            this.contentPanel = contentPanel;
            this.contentRowElements = contentRowElements;
            this.contentRowButtons = contentRowButtons;
            this.setContentRowLabel = setContentRowLabel;
            this.setBand = setBand;
            this.setPageIndicator = setPageIndicator;
            this.setStatusLine = setStatusLine;
            this.bandTitles = bandTitles;
            this.bandButtons = bandButtons;
            this.profileCardNames = profileCardNames;
            this.profileCardButtons = profileCardButtons;
            this.setMarkedProfileCard = setMarkedProfileCard;
        }

        /// <summary>Число страниц «Кто играет» (S147, T110y2): карточки игроков и «Новый
        /// профиль» последняя — страницами по пять.</summary>
        public int CountPages(ProfileStoreState state, int profilesPerPage)
        {
            return (state.Profiles.Count + 1 + profilesPerPage - 1) / profilesPerPage;
        }

        /// <summary>Экран «Кто играет» (S147, T109ld; рамка редакции 3, T110y2): тело
        /// RebuildProfiles из PreGameChrome.Profiles.cs без изменений; возвращает страницу
        /// с поправкой на выход за конец списка (T111f8sl25).</summary>
        public int Rebuild(ProfileStoreState state, int page, int profilesPerPage)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            profileCardNames.Clear();
            profileCardButtons.Clear();
            setMarkedProfileCard(null);
            var all = state.Profiles;
            var totalItems = all.Count + 1; // карточки игроков и «Новый профиль» последней (S147)
            var pageCount = (totalItems + profilesPerPage - 1) / profilesPerPage;
            if (page >= pageCount)
            {
                page = Math.Max(0, pageCount - 1);
            }

            var start = page * profilesPerPage;
            var end = Math.Min(totalItems, start + profilesPerPage);
            var items = new List<BandItem>();
            for (var i = start; i < Math.Min(end, all.Count); i++)
            {
                var profile = all[i];
                var selected = profile.Id == state.CurrentId;
                items.Add(PlayerCardItem(profile, selected));
                profileCardNames.Add(profile.Name);
                if (selected)
                {
                    setMarkedProfileCard(profile.Name);
                }
            }

            if (end == totalItems)
            {
                items.Add(new BandItem("Новый профиль", CommandKind.Press, Targets.ProfileNew));
            }

            setBand(pageCount > 1, items.ToArray());
            // индикатор (S149): «›» — есть следующая страница, «‹» — есть предыдущая;
            // прогресс колец ведёт окно листанием у края
            setPageIndicator(page < pageCount - 1, page > 0, 0.0, 0.0);
            for (var i = 0; i < bandTitles().Count && i < bandButtons().Count; i++)
            {
                foreach (var name in profileCardNames)
                {
                    if (name == bandTitles()[i])
                    {
                        profileCardButtons[name] = bandButtons()[i];
                        break;
                    }
                }
            }

            setStatusLine("Игроков " + all.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + (state.Current != null ? " · текущий: " + state.Current.Name : string.Empty));
            return page;
        }

        /// <summary>Листание страницы «Кто играет» (S147, T109ld): шаг −1 или +1, за
        /// границей — ничего. Возвращает страницу после шага, перестройку ведёт Rebuild.</summary>
        public int Turn(ProfileStoreState state, int page, int step, int profilesPerPage)
        {
            var totalItems = state.Profiles.Count + 1;
            var pageCount = (totalItems + profilesPerPage - 1) / profilesPerPage;
            var next = page + step;
            if (next < 0 || next >= pageCount)
            {
                return page;
            }

            return Rebuild(state, next, profilesPerPage);
        }

        /// <summary>Карточка игрока в полосе «Кто играет» (S147, T109ld; T110y2): BandItem с
        /// содержимым карточки; команду Profile.Card ведёт таблица переходов, своего
        /// обработчика нет; текущий игрок отмечен.</summary>
        private BandItem PlayerCardItem(UserProfile profile, bool isCurrent)
        {
            return new BandItem(profile.Name, CommandKind.Press, Targets.ProfileCard(profile.Id),
                PlayerCardFactory.PlayerCardContent(profile, isCurrent), isCurrent);
        }
    }
}
