// T111f8sd9: безоконная проверка снимка в PNG (выделено из Regression/Drivers.cs):
// Save пишет PNG-файл с подписью формата для измеренного элемента и создаёт
// недостающие каталоги по полному пути. Элемент строится в потоке STA (StaData
// через StaRunner), окно не создаётся.

using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Рендер содержимого в PNG (PngSnapshot.Save), без окна.</summary>
    public class PngSnapshotTests : IDisposable
    {
        private readonly string root;

        public PngSnapshotTests()
        {
            root = Path.Combine(Path.GetTempPath(), "png-snapshot-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Измеренный элемент-заглушка (сетка с текстом) для рендера.</summary>
        private static Grid MeasuredHost()
        {
            var host = new Grid { Width = 120, Height = 40 };
            host.Children.Add(new TextBlock { Text = "Проверка" });
            host.Measure(new Size(120, 40));
            host.Arrange(new Rect(0, 0, 120, 40));
            return host;
        }

        [Fact]
        public void Save_WritesPngSignature()
        {
            var path = Path.Combine(root, "shot.png");
            string? error = null;
            StaRunner.Run(() =>
            {
                try
                {
                    PngSnapshot.Save(MeasuredHost(), path);
                }
                catch (Exception ex)
                {
                    error = ex.ToString();
                }
            });
            Assert.True(error == null, "рендер упал: " + error);
            var bytes = File.ReadAllBytes(path);
            Assert.True(bytes.Length > 8, "файл пустой");
            Assert.Equal(0x89, bytes[0]);
            Assert.Equal(0x50, bytes[1]); // «P»
            Assert.Equal(0x4E, bytes[2]); // «N»
            Assert.Equal(0x47, bytes[3]); // «G»
        }

        [Fact]
        public void Save_CreatesMissingDirectories()
        {
            var path = Path.Combine(root, "shots", "sub", "shot.png");
            string? error = null;
            StaRunner.Run(() =>
            {
                try
                {
                    PngSnapshot.Save(MeasuredHost(), path);
                }
                catch (Exception ex)
                {
                    error = ex.ToString();
                }
            });
            Assert.True(error == null, "рендер упал: " + error);
            Assert.True(File.Exists(path), "файл не записан");
        }
    }
}
