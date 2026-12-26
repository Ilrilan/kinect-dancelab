using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class GestureHoldTests : IDisposable

    {

        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Время удержания из настроек игры для тестов (TuningSettings.DefaultHoldSec).</summary>
        private const double HoldSec = 2.5;

        /// <summary>Кадров удержания до нажатия: 2,5 с по 1/30 — накопление растёт тактами,
        /// нажатие на 75-76-м такте (граница суммы 1/30).</summary>
        private const int HoldFrames = 80;

        private readonly string root;

        public GestureHoldTests()
        {
            root = Path.Combine(Path.GetTempPath(), "gesture-hold-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в SessionJournalTests).</summary>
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

        /// <summary>Контроллер с журналом во временном каталоге (строку ввода hold пишет владелец),
        /// HoldSec — 2,5 из настроек игры.</summary>
        private (GestureController Controller, SessionJournal Journal) Setup()
        {
            var journal = SessionJournal.Start(root, string.Empty)!;
            var controller = new GestureController { HoldSec = HoldSec };
            controller.AttachJournal(journal);
            return (controller, journal);
        }

        /// <summary>Кадр стойки: часы трекера идут, указывающей руки нет — курсор пропал.</summary>
        private static void Stance(GestureController controller, int frames)
        {
            var noTargets = Array.Empty<GestureTarget>();
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
            }
        }

        /// <summary>Поза указывания в центр цели (по лучу руки на плоскость демо-сцены, S115).</summary>
        private static ReconstructedPose AimPose(GestureTarget target)
        {
            var bounds = target.Bounds;
            return GestureDemo.PointAt(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0), RootWidth, RootHeight);
        }

        private static void StepFrames(GestureController controller, ReconstructedPose pose, GestureTarget[] targets, int frames)
        {
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }
        }

        /// <summary>Наведение на первую цель: курсор показан, элемент выбран (как в GestureSideArmFootInputTests).</summary>
        private static void Hover(GestureController controller, GestureTarget[] targets)
        {
            StepFrames(controller, AimPose(targets[0]), targets, 10);
            Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");
            Assert.Equal(targets[0].Element, controller.ActiveElement);
        }

        /// <summary>Две цели с кнопками по краям окна: объявленная команда Press с целью
        /// (честные цели жеста, T111f12a) и счётчики события Activated по элементу.</summary>
        private static (GestureTarget[] Targets, Button Left, Button Right, List<int> LeftActivations, List<int> RightActivations) BuildTargets(GestureController controller)
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var left = new Button { Width = 220, Height = 64, Content = "Лево", HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(60, 300, 0, 0) };
            var right = new Button { Width = 220, Height = 64, Content = "Право", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 300, 60, 0) };
            FlowDecl.SetKind(left, CommandKind.Press);
            FlowDecl.SetTarget(left, "hold-left");
            FlowDecl.SetKind(right, CommandKind.Press);
            FlowDecl.SetTarget(right, "hold-right");
            rootGrid.Children.Add(left);
            rootGrid.Children.Add(right);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var targets = new[]
            {
                new GestureTarget(left, left.TransformToAncestor(rootGrid).TransformBounds(new Rect(left.RenderSize))),
                new GestureTarget(right, right.TransformToAncestor(rootGrid).TransformBounds(new Rect(right.RenderSize))),
            };
            var leftActivations = new List<int>();
            var rightActivations = new List<int>();
            controller.Activated += element =>
            {
                if (element == left)
                {
                    leftActivations.Add(1);
                }

                if (element == right)
                {
                    rightActivations.Add(1);
                }
            };
            return (targets, left, right, leftActivations, rightActivations);
        }

    }
}
