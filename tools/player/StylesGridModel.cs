// StylesGridModel.cs — сетка стилей экрана «Стиль» (T111f8sl9, правило размеров файлов):
// число страниц по пять стилей и элементы страницы в порядке RecordCatalog.GenreOrder с
// подсветкой выбранного стиля. Вынесено из PreGameChrome.Styles.cs (тело CountStylesPages
// и блок страницы RebuildStyles); состояние страницы остаётся в PreGameChrome.

using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Модель страницы экрана «Стиль» (S143, рамка редакции 3, T110y1): все стили в порядке
    /// GenreOrder страницами по пять; текущий стиль подсвечен.
    /// </summary>
    internal static class StylesGridModel
    {
        /// <summary>Элементы страницы стилей: кнопки полосы, названия кнопок в порядке
        /// (проверки регрессии, S143), название выбранной кнопки — нет — null.</summary>
        public sealed class PageItems
        {
            public PageItems(List<BandItem> items, List<string> titles, string? selectedTitle)
            {
                Items = items;
                Titles = titles;
                SelectedTitle = selectedTitle;
            }

            public List<BandItem> Items { get; }

            public List<string> Titles { get; }

            public string? SelectedTitle { get; }
        }

        /// <summary>Число страниц стилей (S143): девятнадцать стилей страницами по пять.</summary>
        public static int PageCount(int perPage)
        {
            return (RecordCatalog.GenreOrder.Length + perPage - 1) / perPage;
        }

        /// <summary>Элементы страницы номера page (T110y1): до perPage стилей с начала страницы,
        /// выбор стиля открывает «Записи» (S143): команда таблицы (T111f5d2z1), действие окна
        /// зарегистрировано (Record.Genre, MainWindow.Flow.Record.cs); выбранная кнопка по
        /// genreCode.</summary>
        public static PageItems Items(int page, int perPage, string genreCode)
        {
            var titles = new List<string>();
            var items = new List<BandItem>();
            string? selectedTitle = null;
            var start = page * perPage;
            var codes = RecordCatalog.GenreOrder;
            for (var i = 0; i < perPage && start + i < codes.Length; i++)
            {
                var code = codes[start + i];
                var name = RecordCatalog.GenreName(code);
                var selected = code == genreCode;
                titles.Add(name);
                if (selected)
                {
                    selectedTitle = name;
                }

                items.Add(new BandItem(name, CommandKind.Press, Targets.RecordGenre(code), selected));
            }

            return new PageItems(items, titles, selectedTitle);
        }
    }
}
