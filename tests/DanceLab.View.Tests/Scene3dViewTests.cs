// T111f8pg3: безоконные проверки подвида экрана 3D сцены (S118, T109t2): холст и подпись
// на экране в этом порядке, начальный текст подписи. Поток STA (StaRunner), окно
// не создаётся — как в TutorialViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид экрана 3D сцены (T111f8pg3): построение подписи.</summary>
    public class Scene3dViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF); экран и холст приходят
        /// параметрами.</summary>
        private static void Run(Action<Scene3dView, Grid, SceneCanvas> body)
        {
            StaRunner.Run(() =>
            {
                var screen = new Grid();
                var canvas = new SceneCanvas("3D сцена");
                var view = new Scene3dView(screen, canvas);
                body(view, screen, canvas);
            });
        }

        /// <summary>(а) В экране холст и подпись в этом порядке (S118, T109t2).</summary>
        [Fact]
        public void Build_ScreenHoldsCanvasThenCaption()
        {
            Run((view, screen, canvas) =>
            {
                Assert.Equal(2, screen.Children.Count);
                Assert.Same(canvas, screen.Children[0]);
                Assert.Same(view.Caption, screen.Children[1]);
            });
        }

        /// <summary>(б) Начальный текст подписи «Сцена не настроена», по центру.</summary>
        [Fact]
        public void Caption_InitialTextIsSceneNotConfigured()
        {
            Run((view, screen, canvas) =>
            {
                Assert.Equal("Сцена не настроена", view.Caption.Text);
                Assert.Equal(HorizontalAlignment.Center, view.Caption.HorizontalAlignment);
                Assert.Equal(VerticalAlignment.Center, view.Caption.VerticalAlignment);
            });
        }
    }
}
