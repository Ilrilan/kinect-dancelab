// SecondViewControllerTests.cs — второй вид и число ракурсов без окна (T111f8sl1): ранние
// выходы UpdateSecondView, подпись окна второго вида в отладке, согласование раскладки при
// неизменном числе ракурсов, состав окна из двух частей и правило высоты (T109ze-a).
// Носители — заглушки вида StubCarrierView (T112s-c6d); с T112s-c6b элементы окна за
// ISecondSceneView: большая часть фактов — на записывающей заглушке StubSecondSceneView,
// элементов WPF нет и StaRunner не нужен. Два факта раскладки (Measure и Arrange настоящих
// элементов GhostPanel/SecondViewPanel) остаются на ViewsPaneHost — красны на этой машине
// по среде (RegisterClassEx), как в базовой линии.
using System;
using System.IO;
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewControllerTests
    {
        [Fact]
        public void SetViewCount_SameCount_AppliesLayoutOnly()
        {
            var (_, controller, media, _) = MakeStub();

            controller.SetViewCount(1); // число ракурсов не меняется: носитель второго вида не трогается

            Assert.Contains("ApplyVideoLayout", media.Calls); // видимость панели согласована
            Assert.Equal(1, controller.ViewCount);
        }

        [Fact]
        public void State_Properties_RoundTrip()
        {
            var (_, controller, _, _) = MakeStub();

            controller.ViewCount = 2;
            controller.SecondViewCamera = "c07";

            Assert.Equal(2, controller.ViewCount);
            Assert.Equal("c07", controller.SecondViewCamera); // хранилище ракурсов живёт в контроллере
        }

        [Fact]
        public void UpdateSecondView_OneView_DoesNothing()
        {
            var (view, controller, media, _) = MakeStub();

            controller.UpdateSecondView(); // один ракурс: ранний выход, панели и подпись не трогаются

            Assert.DoesNotContain("ApplyVideoLayout", media.Calls);
            Assert.Null(view.LastLabelText); // подпись не писалась
        }

        [Fact]
        public void UpdateSecondView_TwoViews_WritesLabel_AndWaitsForVideo()
        {
            var (view, controller, _, _) = MakeStub();
            controller.ViewCount = 2;
            view.SecondViewVisible = true;
            view.ViewsVisible = true;
            view.DuoViewsVisible = false;

            controller.UpdateSecondView(); // видео нет: только подпись, носители не трогаются

            Assert.Equal("Ракурс c03", view.LastLabelText); // отладка: код камеры, второй ракурс по умолчанию c03
        }

        [Fact]
        public void UpdateSecondView_SceneMode_HiddenPanels_DoesNothing()
        {
            var (view, controller, _, _) = MakeStub();
            controller.ViewCount = 2;
            view.SecondViewVisible = true;
            view.ViewsVisible = false;
            view.DuoViewsVisible = false;

            controller.UpdateSecondView(); // режим сцены: панели сцены скрыты, вести нечего

            Assert.Null(view.LastLabelText);
        }

        [Fact]
        public void ApplySecondViewSource_TwoViews_WithCameraFile_ShowsVideoOverSecondScene()
        {
            var dir = Path.Combine(Path.GetTempPath(), "second-view-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                var main = Path.Combine(dir, "mXX1_c05_video.mp4");
                var camera2 = Path.Combine(dir, "mXX1_c03_video.mp4"); // второй ракурс по умолчанию c03
                File.WriteAllText(main, string.Empty);
                File.WriteAllText(camera2, string.Empty);
                var (view, controller, _, host) = MakeStub();
                host.VideoOk = true;
                host.CurrentVideoFile = main;
                controller.ViewCount = 2;
                host.Media2.Visible = false; // заглушка видима по умолчанию: начальное состояние задаёт тест, показ умеет падать (дополнение ревью)

                controller.ApplySecondViewSource();

                Assert.Equal(camera2, host.CurrentVideoFile2); // файл второй камеры найден по имени основного
                Assert.NotNull(host.Media2.Source); // носитель открыт
                Assert.True(host.Media2.Visible); // сверху видео второй камеры (S1)
                Assert.True(view.LastGhostVisible == true); // под ним вторая сцена (S1)
            }
            finally
            {
                try
                {
                    Directory.Delete(dir, recursive: true);
                }
                catch (Exception)
                {
                    // занятый носителем файл не роняет тесты: временный каталог останется
                }
            }
        }

        [Fact]
        public void ApplySecondViewSource_TwoViews_WithoutCameraFile_ShowsSecondSceneOnly()
        {
            var (view, controller, _, host) = MakeStub();
            controller.ViewCount = 2;

            controller.ApplySecondViewSource(); // запись без видео: файла второй камеры нет

            Assert.Null(host.Media2.Source); // носитель закрыт
            Assert.False(host.Media2.Visible); // и свёрнут (S1)
            Assert.True(view.LastGhostVisible == true); // одна вторая сцена (S1)
            Assert.Null(host.CurrentVideoFile2);
        }

        [Fact]
        public void ApplySecondViewSource_TwoViews_VideoWithoutCameraFile_ShowsSecondSceneOnly()
        {
            StaRunner.Run(() =>
            {
                var dir = Path.Combine(Path.GetTempPath(), "second-view-tests-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(dir);
                try
                {
                    var main = Path.Combine(dir, "mXX1_c05_video.mp4"); // видео записи есть
                    File.WriteAllText(main, string.Empty);
                    var (host, controller, media) = MakePane();
                    host.VideoOk = true;
                    host.CurrentVideoFile = main;
                    controller.ViewCount = 2;

                    controller.ApplySecondViewSource(); // файла второй камеры нет: FindVideo тоже молчит

                    Assert.Null(host.CurrentVideoFile2);
                    Assert.Null(host.Media2.Source); // носитель закрыт
                    Assert.False(host.Media2.Visible); // свёрнут: одна вторая сцена (S1)
                    Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility);

                    // размеры одной части (T109ze-a3): UpdateSecondView размеряет окно и призрака
                    host.SecondViewPanel.Visibility = Visibility.Visible;
                    host.Views.Visibility = Visibility.Visible;
                    host.DuoViews.Visibility = Visibility.Collapsed;
                    host.GhostPanel.Measure(new Size(400, 300));
                    host.GhostPanel.Arrange(new Rect(0, 0, 400, 300)); // без ужатия: ширина 128, часть (128 − 4) × 9 / 16 = 69,75
                    controller.UpdateSecondView();
                    host.SecondViewPanel.Children.Add(host.SecondGhost); // как в окне: призрак внутри панели
                    host.SecondViewPanel.Measure(new Size(host.SecondViewPanel.Width, host.SecondViewPanel.Height));
                    host.SecondViewPanel.Arrange(new Rect(0, 0, host.SecondViewPanel.Width, host.SecondViewPanel.Height));
                    Assert.True(Math.Abs((host.SecondGhost.ActualWidth - SecondViewLayout.FrameBorderPx) * 9.0 / 16.0 - host.SecondGhost.Height) <= 1.0,
                        "высота призрака второй сцены равна 16:9 ширины содержимого окна");
                    Assert.True(Math.Abs(host.SecondViewPanel.Height
                        - (host.SecondGhost.Height + SecondViewLayout.FrameBorderPx)) <= 1.0,
                        "высота окна равна высоте призрака плюс 4 пикселя рамки");
                }
                finally
                {
                    try
                    {
                        Directory.Delete(dir, recursive: true);
                    }
                    catch (Exception)
                    {
                        // занятый носителем файл не роняет тесты: временный каталог останется
                    }
                }
            });
        }

        [Fact]
        public void UpdateSecondView_TwoParts_NarrowScenePanel_LimitsHeightAndShrinksWidth()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, media) = MakePane();
                controller.ViewCount = 2;
                host.SecondViewPanel.Visibility = Visibility.Visible;
                host.Views.Visibility = Visibility.Visible;
                host.DuoViews.Visibility = Visibility.Collapsed;
                host.Media2.Visible = true; // файл второй камеры: частей две
                host.GhostPanel.Measure(new Size(400, 100));
                host.GhostPanel.Arrange(new Rect(0, 0, 400, 100)); // узкая панель сцены: ActualWidth 400, ActualHeight 100

                controller.UpdateSecondView();

                // без ограничения ширина 128 (32 процента панели), две части 16:9 от содержимого
                // с рамкой дают окно 143,5 выше границы 90 процентов панели сцены (90): ширина
                // ужата до 80,444, высота части 43 и окна ровно на границе (S5, T109ze-a4)
                Assert.Equal(80.444, host.SecondViewPanel.Width, 3);
                Assert.Equal(43.0, host.Media2.Height, 3); // Auto-строки окна размеряет высота части
                Assert.Equal(90.0, host.SecondViewPanel.Height, 3);
                // обе части одной высоты, окно — части плюс рамка (T109ze-a3)
                Assert.True(Math.Abs(host.SecondGhost.Height - host.Media2.Height) <= 1.0,
                    "высота призрака второй сцены равна высоте media2");
                Assert.True(Math.Abs(host.SecondViewPanel.Height
                    - (host.Media2.Height + host.SecondGhost.Height + SecondViewLayout.FrameBorderPx)) <= 1.0,
                    "высота окна равна media2 плюс призрак плюс 4 пикселя рамки");
            });
        }

        /// <summary>Безоконная тройка: заглушка вида второго вида (T112s-c6b), окно без
        /// элементов (носители — StubCarrierView) и заглушка действий носителя.</summary>
        private static (StubSecondSceneView View, SecondViewController Controller, FakeMedia Media, ViewsPaneHost Host) MakeStub()
        {
            var host = new ViewsPaneHost();
            var view = new StubSecondSceneView();
            var media = new FakeMedia();
            return (view, new SecondViewController(host, view, () => media), media, host);
        }

        /// <summary>Факты раскладки с настоящими элементами (Measure и Arrange): поверхность
        /// второго вида — сам ViewsPaneHost над теми же ленивыми элементами (T112s-c6b).</summary>
        private static (ViewsPaneHost Host, SecondViewController Controller, FakeMedia Media) MakePane()
        {
            var host = new ViewsPaneHost();
            var media = new FakeMedia();
            return (host, new SecondViewController(host, host, () => media), media);
        }
    }
}
