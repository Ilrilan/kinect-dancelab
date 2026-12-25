using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Профили (S147, T109ld): «Кто играет», «Профиль», «Изменить», «Цвет», «Удалить».</summary>
    public class LayoutFitsProfilesTests
    {
        // ------------------------------------------------------------------
        // Экраны профилей (S147, T109ld): пункт 1 брифа T109lt4 — на каждом
        // состоянии Fits по зонам основного поля истинно, целей не больше 12,
        // в одной ячейке не больше одной цели, плашки шапки проходят ширину,
        // зазор и центр от края. Тест-факт «Профиль» из T109lt2 заменён
        // правилом сетки: экран перестроен (T109ld). Остался фактом только
        // старый экран обучения.
        // ------------------------------------------------------------------

        /// <summary>«Кто играет» с демо-хранилищем (S68: «Демо», «Аня», «Гость») — одна
        /// страница без листания: три карточки ряда 1 и «Новый профиль» в ряду 2.</summary>
        [Fact]
        public void ProfilesScreen_DemoThree_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            AssertFieldFits(layout, "Кто играет: три профиля, одна страница");
            Assert.Equal(4, layout.StripCount); // три карточки и «Новый профиль» (S147, T110y2)
            Assert.Equal(4, layout.FieldCount);
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "Кто играет: три профиля, одна страница");
        }

        /// <summary>«Кто играет» с числом игроков, дающим страницы с листанием (S147; страницы
        /// по пять, T110y2): десять профилей и «Новый профиль» — три страницы (5, 5, 1);
        /// страница 1 — пять карточек полосы, листание у края. Демо-хранилище страниц с
        /// листанием не даёт (три профиля), хранилище из десяти построено тестом через
        /// общедоступные UserProfile.Create и ProfileStoreState.</summary>
        [Fact]
        public void ProfilesScreen_Paged_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 1");
            Assert.Equal(5, layout.StripCount); // пять карточек, «Новый профиль» на последней странице
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на «Кто играет»");
            Assert.Equal(8, layout.TotalCount);
            AssertPlates(layout, "Кто играет: десять профилей, страница 1");
        }

        /// <summary>«Кто играет», страница 2 листания (S147, T110y2): пять карточек полосы,
        /// «Новый профиль» остаётся на третьей странице; листание — TurnPage (тот же путь,
        /// что у листания у края).</summary>
        [Fact]
        public void ProfilesScreen_Paged_SecondPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            }, (chrome, root) => chrome.TurnPage(1));

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 2");
            Assert.Equal(5, layout.StripCount);
            Assert.Equal(8, layout.TotalCount);
            AssertPlates(layout, "Кто играет: десять профилей, страница 2");
        }

        /// <summary>«Профиль» (S147): шесть плиток вокруг выбранного игрока — ряд 1
        /// «Танцевать», «Изменить», «Удалить», ряд 2 «История», «Что потренировать»,
        /// «Мерки»; сводка игрока в строке состояния (вне целей).</summary>
        [Fact]
        public void ProfileScreen_SixTiles_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
            });

            AssertFieldFits(layout, "Профиль: шесть плиток");
            Assert.Equal(6, layout.StripCount); // полоса из шести (S147, T110y2)
            Assert.Equal(6, layout.FieldCount);
            Assert.Equal(9, layout.TotalCount);
            AssertPlates(layout, "Профиль: шесть плиток");
        }

        /// <summary>«Изменить» с полем имени (S147): путь окна — «Профиль», затем
        /// OpenProfileEdit (публичный метод окна для состояний снимков). Сенсор в обычной
        /// игре работает (SetSensor(true)) — «Перезаписать мерки» доступна. Ряд 1 «Цвет ›»,
        /// ряд 2 «Перезаписать мерки», «Сохранить», «Отмена»; поле имени занимает строку
        /// состояния и целью жеста не является (проверяется наличие видимого TextBox).</summary>
        [Fact]
        public void ProfileEditScreen_NameField_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.SetSensor(true); // в обычной игре сенсор работает (S67)
                chrome.OpenProfileEdit();
            });

            AssertFieldFits(layout, "Изменить: поле имени");
            Assert.Equal(4, layout.StripCount); // «Цвет ›», «Перезаписать мерки», «Сохранить», «Отмена»
            Assert.Equal(4, layout.FieldCount);
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.NameFieldFound, "поле имени (TextBox) в строке состояния не найдено");
            AssertPlates(layout, "Изменить: поле имени");
        }

        /// <summary>«Цвет» (S147): шесть крупных пятен палитры, по три в ряду; путь окна —
        /// «Цвет ›» ряда 1 «Изменить» (клик поднимает Click, обработчик вызывает Show).</summary>
        [Fact]
        public void ProfileColoursScreen_SixSpots_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.OpenProfileEdit();
            }, (chrome, root) => chrome.Show(PreGameScreen.ProfileColours)); // «Цвет ›» полосы зовёт тот же Show

            AssertFieldFits(layout, "Цвет: шесть пятен");
            Assert.Equal(6, layout.StripCount); // шесть пятен полосы (S147, T110y2)
            Assert.Equal(6, layout.FieldCount);
            Assert.Equal(9, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Выбран")), "выбранное пятно подсвечено словом «Выбран»: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Цвет: шесть пятен");
        }

        /// <summary>«Удалить» (S147): подтверждение — «Удалить» и «Отмена» ряда 1; путь
        /// окна — плитка «Удалить» на «Профиле» (ставит deleteProfileId и показывает экран).</summary>
        [Fact]
        public void ProfileDeleteScreen_Confirm_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
            }, (chrome, root) => chrome.OpenProfileDelete()); // плитка «Удалить» полосы зовёт тот же путь

            AssertFieldFits(layout, "Удалить: подтверждение");
            Assert.Equal(2, layout.StripCount); // «Удалить» и «Отмена» (S147, T110y2)
            Assert.Equal(2, layout.FieldCount);
            Assert.Equal(5, layout.TotalCount);
            AssertPlates(layout, "Удалить: подтверждение");
        }
    }
}
