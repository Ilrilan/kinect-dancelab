using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка журнала жестового курсора (T111f2a, specs/player/trial-architecture.md,
    /// принципы 2 и 3): строки о курсоре, голове и наведении пишет сам GestureController.
    /// JournalCursor трёх видов и JournalHead — по буквальному тексту строк окна; строка такта
    /// sensor собирается в WriteSensorLine из вступления окна и частей владельца; размах головы
    /// копится только на тиках, где Step реально вызван; при выборе цели наблюдатель hover пишет
    /// строку состояния со значением подписи цели и причиной «курсор жеста». Окно не создаётся
    /// (StaRunner); журнал — SessionJournal.Start во временном каталоге с часами теста, как в
    /// SessionJournalTests.
    /// </summary>
    public class GestureControllerJournalTests : IDisposable
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Tick = 1.0 / 30.0;

        private readonly string root;

        public GestureControllerJournalTests()
        {
            root = Path.Combine(Path.GetTempPath(), "gesture-journal-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Часы теста: Now двигает сам тест, класс видит Func-секунды.</summary>
        private sealed class FakeClock
        {
            public double Now;
            public Func<double> Seconds => () => Now;
        }

        /// <summary>Чтение строк журнала, пока писатель держит файл открытым: FileShare.ReadWrite
        /// (File.ReadAllLines на net48 открывает с FileShare.Read и получает отказ).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }

        /// <summary>Кнопка-цель в корне раскладки и её границы (как в оконных тестах жестов).</summary>
        private static (Button Button, GestureTarget[] Targets, Point Center) TargetInRoot()
        {
            var root = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            root.Children.Add(button);
            root.Measure(new Size(RootWidth, RootHeight));
            root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            root.UpdateLayout();
            var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
            var center = new Point(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0));
            return (button, new GestureTarget[] { new(button, bounds) }, center);
        }

        [Fact]
        public void JournalCursor_HiddenShownWithTargetShownWithoutTarget_LiteralTexts()
        {
            StaRunner.Run(() =>
            {
                var inv = CultureInfo.InvariantCulture;

                // курсор скрыт: Step ещё не был
                var hidden = new GestureController();
                Assert.Equal("курсор скрыт, целей 0", hidden.JournalCursor());

                var (_, targets, center) = TargetInRoot();
                var aim = GestureDemo.PointAt(center.X, center.Y, RootWidth, RootHeight);

                // показан с целью: наведение в центр кнопки на демо-сцене; первый кадр наведения
                // выдаёт сырой луч без разгона — курсор точно в точке наведения
                var shown = new GestureController();
                for (var i = 0; i < 10; i++)
                {
                    shown.Step(Tick, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(shown.HasTarget, "цель под курсором выбрана");
                Assert.Equal(
                    "курсор " + Math.Round(center.X).ToString("0", inv) + " пикс, "
                    + Math.Round(center.Y).ToString("0", inv) + " пикс ("
                    + (center.X / RootWidth).ToString("0.000", inv) + "; "
                    + (center.Y / RootHeight).ToString("0.000", inv) + "), "
                    + "цель Цель, целей 1",
                    shown.JournalCursor());

                // показан без цели: целей нет, курсор в той же точке луча
                var empty = new GestureController();
                for (var i = 0; i < 10; i++)
                {
                    empty.Step(Tick, aim, Array.Empty<GestureTarget>(), RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(empty.CursorVisible, "курсор показан и без целей");
                Assert.Equal(
                    "курсор " + Math.Round(center.X).ToString("0", inv) + " пикс, "
                    + Math.Round(center.Y).ToString("0", inv) + " пикс ("
                    + (center.X / RootWidth).ToString("0.000", inv) + "; "
                    + (center.Y / RootHeight).ToString("0.000", inv) + "), "
                    + "цели нет, целей 0",
                    empty.JournalCursor());
            });
        }

        [Fact]
        public void JournalHead_WithAndWithoutAngles_LiteralTexts()
        {
            var controller = new GestureController();

            // Step ещё не был: углов нет
            Assert.Equal("голова: углов нет", controller.JournalHead());

            // углы позы, поданной в Step (yawDeg, pitchDeg): наклон — питч, поворот — яв
            controller.Step(Tick, GestureDemo.Stance().WithHeadAngles(3.0, 4.0),
                Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            Assert.Equal("голова наклон 4.0°, поворот 3.0°", controller.JournalHead());

            // поза без углов головы: углов снова нет
            controller.Step(Tick, GestureDemo.Stance(),
                Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            Assert.Equal("голова: углов нет", controller.JournalHead());
        }

        [Fact]
        public void WriteSensorLine_AfterHoverStep_ContainsIntroCursorPixelsAndHead()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            var controller = new GestureController();
            controller.AttachJournal(journal);

            // демо-поза наведения: курсор виден (наведение держим несколько кадров трекера,
            // как в оконных тестах жестов), углов головы в позе нет
            var aim = GestureDemo.PointAt(660, 390, RootWidth, RootHeight);
            for (var i = 0; i < 10; i++)
            {
                controller.Step(Tick, aim, Array.Empty<GestureTarget>(), RootWidth, RootHeight, GestureDemo.Scene);
            }

            controller.WriteSensorLine("кадров/с 30.0, людей 1");

            var sensor = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Single(sensor);
            Assert.StartsWith("кадров/с 30.0, людей 1", sensor[0].Details); // вступление от окна
            Assert.Contains("курсор", sensor[0].Details);
            Assert.Contains("пикс", sensor[0].Details);
            Assert.Contains("голова:", sensor[0].Details);
        }

        [Fact]
        public void WriteSensorLine_SecondCallWithoutStep_HeadRangeNotRepeated()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            var controller = new GestureController();
            controller.AttachJournal(journal);

            // такт с позой с углами головы: размах из пробы этого Step написан
            controller.Step(Tick, GestureDemo.Stance().WithHeadAngles(3.0, 4.0),
                Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            controller.WriteSensorLine("кадров/с 30.0, людей 1");
            var first = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Single(first);
            Assert.Contains("голова: углы лица, наклон 4.0…4.0, поворот 3.0…3.0", first[0].Details);

            // секунда прошла, Step не звали: проба тика потреблена — части головы в такте нет
            clock.Now = 1.0;
            controller.WriteSensorLine("кадров/с 30.0, людей 1");
            var lines = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Equal(2, lines.Count);
            Assert.DoesNotContain("голова:", lines[1].Details);
        }

        [Fact]
        public void AttachJournal_TargetSelected_WritesHoverStateWithLabelAndGestureReason()
        {
            StaRunner.Run(() =>
            {
                var clock = new FakeClock();
                var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
                var controller = new GestureController();
                controller.AttachJournal(journal);
                var (_, targets, center) = TargetInRoot();

                journal.BeginTick(); // первое наблюдение: hover «нет» запоминается без строки
                var aim = GestureDemo.PointAt(center.X, center.Y, RootWidth, RootHeight);
                for (var i = 0; i < 10; i++)
                {
                    controller.Step(Tick, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(controller.HasTarget, "цель под курсором выбрана");
                journal.EndTick(); // наблюдение: hover сменился на подпись цели

                var hover = ParseAll(journal.Path)
                    .Where(l => l.Kind == "state" && l.What == "hover").ToList();
                Assert.Single(hover);
                Assert.Equal("нет", hover[0].From);
                Assert.Equal("Цель", hover[0].To);
                Assert.Equal("курсор жеста", hover[0].Reason);
            });
        }
    }
}
