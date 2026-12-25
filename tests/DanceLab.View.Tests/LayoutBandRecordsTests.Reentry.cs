using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandRecordsHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Повторный вход» файла LayoutBandRecordsTests (T111f8u7).</summary>
    public partial class LayoutBandRecordsTests
    {
        // ------------------------------------------------------------------
        // 4. Повторный вход: переводимые элементы отвязаны от прежних хозяев.
        // ------------------------------------------------------------------

        /// <summary>Правило перевоза (дефект T110y2, T110y3a): панель наставника, экран мерок
        /// и кнопки полосы переезжают между корнем прежней рамки и полем содержания —
        /// экран → другой экран → тот же экран снова не бросает «элемент уже является
        /// логическим дочерним». Наставник и «Мерки» исходно лежат в корне, поэтому их
        /// первый вход проверяет отсоединение от корня.</summary>
        [Fact]
        public void Reentry_AfterOtherScreen_DoesNotThrow()
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                    var window = new Grid { Width = RootWidth, Height = RootHeight };
                    var area = new Grid();
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    area.Width = areaWidth;
                    area.Height = areaHeight;
                    area.VerticalAlignment = VerticalAlignment.Top;
                    area.Margin = new Thickness(0, top, 0, 0);
                    RecordsInto(chrome);
                    Arrange(window, RootWidth, RootHeight);
                    foreach (var screen in new[]
                    {
                        PreGameScreen.Records,
                        PreGameScreen.History,
                        PreGameScreen.NextUp,
                        PreGameScreen.Measures,
                        PreGameScreen.Tutorial,
                        PreGameScreen.PreviewOffer,
                        PreGameScreen.PreviewDone,
                    })
                    {
                        chrome.Show(PreGameScreen.Menu); // другой экран рамки
                        chrome.Show(screen); // тот же экран снова
                        Arrange(window, RootWidth, RootHeight);
                        chrome.Show(PreGameScreen.Record); // карточка записи (полоса из шести)
                        chrome.Show(screen); // возврат с экрана вне рамки или карточки
                        Arrange(window, RootWidth, RootHeight);
                    }
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "повторный вход бросает: " + string.Join("; ", failures));
        }
    }
}
