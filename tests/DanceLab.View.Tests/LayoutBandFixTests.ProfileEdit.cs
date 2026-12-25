using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandFixTests
    {
        /// <summary>Повторный вход на «Изменить» (правка T110y2f): «Цвет» и возврат, уход на
        /// «Профиль» и снова «Изменить» — без исключения «уже является логическим дочерним»;
        /// поле имени каждый раз в поле содержания, введённый текст сохраняется.</summary>
        [Fact]
        public void ProfileEdit_Reentry_NameFieldStays()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    var window = new Grid { Width = RootWidth, Height = RootHeight };
                    var area = new Grid();
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
                    chrome.Show(PreGameScreen.Profile); // «Профиль» без выбора показывает текущий
                    chrome.OpenProfileEdit();
                    Arrange(window, RootWidth, RootHeight);

                    var box = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(box);
                    Assert.True(HasAncestor(box!, chrome.ContentPanel), "поле имени не в поле содержания");
                    var storedName = box!.Text; // имя профиля: после ухода-возврата поле заполнено им
                    box.Text = "Тест-имя";

                    // путь 1: «Цвет» (выбор возвращает на «Изменить») — второй BuildEditorContent
                    chrome.Show(PreGameScreen.ProfileColours);
                    chrome.Show(PreGameScreen.ProfileEdit);
                    Arrange(window, RootWidth, RootHeight);
                    var boxAfterColours = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(boxAfterColours);
                    Assert.True(HasAncestor(boxAfterColours!, chrome.ContentPanel),
                        "после «Цвета» поле имени не в поле содержания");
                    Assert.Equal("Тест-имя", boxAfterColours!.Text); // правка не теряется в той же сессии

                    // путь 2: уход на «Профиль» и снова «Изменить» — вход заново читает сохранённое
                    // имя профиля (правка без «Сохранить» отбрасывается, как по «Отмене»)
                    chrome.Show(PreGameScreen.Profile);
                    chrome.OpenProfileEdit();
                    Arrange(window, RootWidth, RootHeight);
                    var boxAfterBack = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(boxAfterBack);
                    Assert.True(HasAncestor(boxAfterBack!, chrome.ContentPanel),
                        "после возврата поле имени не в поле содержания");
                    Assert.Equal(storedName, boxAfterBack!.Text);
                    result = ("profile-edit-reentry", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "повторный «Изменить» без окна не проверен: " + string.Join("; ", failures));
            Assert.True(result != null, "повторный «Изменить» не проверен");
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Предок element по цепочке визуальных родителей (замена IsVisible без окна).</summary>
        private static bool HasAncestor(DependencyObject element, DependencyObject ancestor)
        {
            var node = element;
            while (node != null)
            {
                if (ReferenceEquals(node, ancestor))
                {
                    return true;
                }

                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }

            return false;
        }
    }
}
