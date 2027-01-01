// WindowSettingsLoaderTests.cs — число ракурсов пишется через SetViewCount (T112a8-b,
// specs/player/arch-critic-t109-change.md, сценарии В6, В7): настройка appearance.json
// согласует панель второго вида, перекрытие параметром запуска --views идёт тем же
// методом после настройки; запись делает WindowSettingsLoader.ApplyViewCount, который
// конструктор окна зовёт после построения частей окна (T112a8-b2). Окно создаётся без
// показа, как в SecondSceneSoloTests; настройка — демонстрационный файл appearance-demo.json
// во временной папке прогона (T112z-th: настоящий data/preview/appearance-demo.json тест
// не пишет и не восстанавливает); путь окно получает через Options.AppearanceDemoPath,
// профили окна идут во временную папку через ViewTestPaths. Файл пишет помощник и после
// факта возвращает прежнее содержимое, а удаляет файл, если его не было. WPF-элементы
// требуют STA, факт идёт через StaRunner.
using System;
using System.IO;
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class WindowSettingsLoaderTests
    {
        private static string? demoPath;

        private static string DemoPath()
        {
            // демонстрационный файл настройки в отдельной временной папке прогона:
            // настоящий data/preview/appearance-demo.json тест не трогает (T112z-th)
            if (demoPath == null)
            {
                var dir = Path.Combine(Path.GetTempPath(), "appearance-demo-tests-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(dir);
                demoPath = Path.Combine(dir, "appearance-demo.json");
            }

            return demoPath;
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
                    var window = new MainWindow(new Options
                    {
                        Regress = "views",
                        AppearanceDemoPath = DemoPath(),
                        Profiles = ViewTestPaths.TempProfilesPath(),
                    });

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
                    var window = new MainWindow(new Options
                    {
                        Regress = "views",
                        Views = 2,
                        AppearanceDemoPath = DemoPath(),
                        Profiles = ViewTestPaths.TempProfilesPath(),
                    });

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
                    var window = new MainWindow(new Options
                    {
                        Regress = "views",
                        Views = 1,
                        AppearanceDemoPath = DemoPath(),
                        Profiles = ViewTestPaths.TempProfilesPath(),
                    });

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
                    var window = new MainWindow(new Options
                    {
                        Regress = "views",
                        AppearanceDemoPath = DemoPath(),
                        Profiles = ViewTestPaths.TempProfilesPath(),
                    });

                    Assert.Equal(1, window.viewsFeature.ViewCount);
                    Assert.Equal(Visibility.Collapsed, window.secondViewPanel.Visibility);
                });
            });
        }
    }
}
