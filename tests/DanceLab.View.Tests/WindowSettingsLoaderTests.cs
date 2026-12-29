// WindowSettingsLoaderTests.cs — число ракурсов пишется через SetViewCount (T112a8-b,
// specs/player/arch-critic-t109-change.md, сценарии В6, В7): настройка appearance.json
// согласует панель второго вида, перекрытие параметром запуска --views идёт тем же
// методом после настройки; запись делает WindowSettingsLoader.ApplyViewCount, который
// конструктор окна зовёт после построения частей окна (T112a8-b2). Окно создаётся без
// показа, как в SecondSceneSoloTests; настройка — демонстрационный файл
// data/preview/appearance-demo.json (как в регрессиях и снимках состояний: рабочий
// data/settings/appearance.json не читается и не пишется), файл пишет помощник и после факта возвращает прежнее содержимое, а удаляет файл, если его не было. WPF-элементы требуют STA, факт идёт через StaRunner.
using System;
using System.IO;
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class WindowSettingsLoaderTests
    {
        private static string DemoPath()
        {
            return Path.Combine(MainWindow.RepoRoot(), "data", "preview", "appearance-demo.json");
        }

        private static string DemoAppearanceText(int viewCount)
        {
            return "{\n  \"formatVersion\": 1,\n  \"viewCount\": " + viewCount + ",\n  \"secondCamera\": \"c03\"\n}\n";
        }

        // пишет демонстрационный файл для факта и в finally возвращает прежнее состояние:
        // перед записью запоминаем, был ли файл и его байты; если файла не было, удаляем
        private static void WithDemoAppearanceFile(string text, Action body)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DemoPath())!);
            var existed = File.Exists(DemoPath());
            var previous = existed ? File.ReadAllBytes(DemoPath()) : null;
            try
            {
                File.WriteAllText(DemoPath(), text);
                body();
            }
            finally
            {
                if (existed)
                {
                    File.WriteAllBytes(DemoPath(), previous!); // возвращаем прежнее содержимое
                }
                else
                {
                    File.Delete(DemoPath()); // файла не было, не оставляем после теста
                }
            }
        }

        /// <summary>В6: окно создано с сохранённой настройкой «два ракурса»; число записано
        /// через SetViewCount, поэтому панель второго вида видима сразу после создания.</summary>
        [Fact]
        public void TwoViewsSetting_WritesThroughSetViewCount()
        {
            StaRunner.Run(() =>
            {
                WithDemoAppearanceFile(DemoAppearanceText(2), () =>
                {
                    var window = new MainWindow(new Options { Regress = "views" });

                    Assert.Equal(2, window.viewsFeature.ViewCount);
                    Assert.Equal(Visibility.Visible, window.secondViewPanel.Visibility);
                });
            });
        }

        /// <summary>В7: настройка «один ракурс», параметр запуска --views 2 перекрывает её
        /// тем же методом; порядок «настройка, затем перекрытие» подтверждается итогом:
        /// при обратном порядке осталось бы 1.</summary>
        [Fact]
        public void OneViewSetting_StartupParameterOverrides()
        {
            StaRunner.Run(() =>
            {
                WithDemoAppearanceFile(DemoAppearanceText(1), () =>
                {
                    var window = new MainWindow(new Options { Regress = "views", Views = 2 });

                    Assert.Equal(2, window.viewsFeature.ViewCount);
                    Assert.Equal(Visibility.Visible, window.secondViewPanel.Visibility);
                });
            });
        }

        /// <summary>В7: параметр запуска перекрывает настройку вниз, итоговое состояние
        /// то же, что у одного ракурса (сценарий В7).</summary>
        [Fact]
        public void TwoViewsSetting_StartupParameterOverridesToOne()
        {
            StaRunner.Run(() =>
            {
                WithDemoAppearanceFile(DemoAppearanceText(2), () =>
                {
                    var window = new MainWindow(new Options { Regress = "views", Views = 1 });

                    Assert.Equal(1, window.viewsFeature.ViewCount);
                    Assert.Equal(Visibility.Collapsed, window.secondViewPanel.Visibility);
                });
            });
        }

        /// <summary>В7, отдельный случай: при одном ракурсе без параметра запуска панель
        /// свёрнута.</summary>
        [Fact]
        public void OneViewSetting_KeepsOneView()
        {
            StaRunner.Run(() =>
            {
                WithDemoAppearanceFile(DemoAppearanceText(1), () =>
                {
                    var window = new MainWindow(new Options { Regress = "views" });

                    Assert.Equal(1, window.viewsFeature.ViewCount);
                    Assert.Equal(Visibility.Collapsed, window.secondViewPanel.Visibility);
                });
            });
        }
    }
}
