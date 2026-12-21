// T154a (S154): безоконная проверка подтверждения удержанием курсора (specs/player/
// trial-gesture-menu-confirmation.md, раздел Contract «Жестовый курсор: подтверждение
// удержанием»): реальный GestureController с демо-позой наведения GestureDemo.PointAt,
// HoldSec = 2,5, время тактами по 1/30 с. Наведение и удержание 2,5 с — одно нажатие
// (Activated один раз), второе — только после ухода и возврата курсора; уход на один такт
// обнуляет накопление; кивок при удержании — нажатие кивком, заполнение сброшено и
// удержание не срабатывает, пока курсор не уйдёт; смена цели обнуляет; без цели удержание
// ничего не делает; HoldProgress растёт от 0 к 1 за время удержания; строку ввода hold
// пишет контроллер — владелец; повторного нажатия без ухода курсора нет. Окно не создаётся
// (StaRunner), как в GestureSideArmFootInputTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подтверждение удержанием курсора: состояние контроллера и нажатия целей.</summary>
    public class GestureHoldTests : IDisposable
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

        /// <summary>Поза наведения с головой, опущенной на dyM: кивок, не отпуская наведения (T76).</summary>
        private static ReconstructedPose AimingWithNod(GestureTarget target, double dyM)
        {
            var pose = AimPose(target);
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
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

        /// <summary>Две цели с кнопками по краям окна и счётчиками Click.</summary>
        private static (GestureTarget[] Targets, Button Left, Button Right, List<int> LeftClicks, List<int> RightClicks) BuildTargets()
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var left = new Button { Width = 220, Height = 64, Content = "Лево", HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(60, 300, 0, 0) };
            var right = new Button { Width = 220, Height = 64, Content = "Право", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 300, 60, 0) };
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
            var leftClicks = new List<int>();
            var rightClicks = new List<int>();
            left.Click += (_, _) => leftClicks.Add(1);
            right.Click += (_, _) => rightClicks.Add(1);
            return (targets, left, right, leftClicks, rightClicks);
        }

        [Fact]
        public void Hold_FullTime_PressesOnce_SecondOnlyAfterLeaveAndReturn()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            FrameworkElement? activated = null;
            controller.Activated += element =>
            {
                activations++;
                activated = element;
            };

            StaRunner.Run(() =>
            {
                var (targets, left, _, leftClicks, rightClicks) = BuildTargets();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(1, activations); // удержание 2,5 с — одно нажатие
                Assert.Equal(left, activated);
                Assert.Single(leftClicks); // кнопка без команды: Click тем же путём, что кивок
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.False(controller.HoldArmed); // разряжено до ухода курсора

                // держимся дальше без ухода: повторного нажатия нет (S154)
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);
                Assert.Equal(1, activations);
                Assert.Single(leftClicks);
                Assert.Empty(rightClicks);

                // уход (стойка, один такт) и возврат: нажатие той же цели снова
                Stance(controller, 1);
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(2, activations);
                Assert.Equal(2, leftClicks.Count);

                var holdLines = ReadAll(journal.Path).Select(JournalLine.Parse)
                    .Where(l => l.Kind == "input" && l.What == "hold").ToArray();
                Assert.Equal(2, holdLines.Length); // строку ввода hold пишет контроллер — владелец
                Assert.All(holdLines, l => Assert.StartsWith("удержание курсора: ", l.Details));
            });
            journal.Dispose();
        }

        [Fact]
        public void Hold_ShortLeave_ResetsAccumulation()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // 1,33 с: накопление без нажатия
                Assert.Equal(0, activations);

                Stance(controller, 1); // уход на один такт: накопление обнулено, удержание взведено
                Assert.Null(controller.HoldTarget);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.True(controller.HoldArmed);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 43); // 1,43 с после возврата

                Assert.Equal(0, activations); // без сброса 40+43 такта превысили бы 2,5 с
            });
            journal.Dispose();
        }

        [Fact]
        public void NodDuringHold_PressesByNod_HoldReset_UntilCursorLeaves()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, left, _, leftClicks, _) = BuildTargets();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // накопление 1,33 с
                Assert.True(controller.HoldProgress > 0.0, "накоплению нужен ненулевой прогресс");

                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15); // кивок при удержании

                Assert.Equal(1, activations); // нажал кивок
                Assert.Single(leftClicks);
                Assert.Equal("nod", controller.LastConfirmSource);
                Assert.Equal(0.0, controller.HoldProgress); // заполнение сброшено (S154)

                // та же поза с кивком: додержать не нажимает — сброс при нажатии кивком или
                // уход курсора (сдвиг головы ведёт луч) держит удержание без нажатия (S154)
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, HoldFrames);
                Assert.Equal(1, activations);
                Assert.Single(leftClicks);

                // уход (стойка, один такт) и возврат: удержание снова может нажать
                Stance(controller, 1);
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(2, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(2, leftClicks.Count);
            });
            journal.Dispose();
        }

        [Fact]
        public void Hold_TargetChange_ResetsAccumulation()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // 1,33 с на первой цели
                Assert.Equal(0, activations);

                // курсор на другую цель: накопление заново (S154)
                StepFrames(controller, AimPose(targets[1]), targets, 40);

                Assert.Equal(targets[1].Element, controller.ActiveElement);
                Assert.Equal(targets[1].Element, controller.HoldTarget);
                Assert.True(controller.HoldElapsedSec < 1.4, "смена цели обнуляет накопление");
                Assert.Equal(0, activations); // без сброса 40+40 такта превысили бы 2,5 с
            });
            journal.Dispose();
        }

        [Fact]
        public void Hold_WithoutTarget_DoesNothing()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            // указывающая рука есть, целей нет: курсора и выбора нет — удержанию не на чём копиться
            var noTargets = Array.Empty<GestureTarget>();
            var aim = GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight);
            for (var i = 0; i < 10; i++)
            {
                controller.Step(Step, aim, noTargets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.True(controller.CursorVisible);
            Assert.Null(controller.ActiveElement);
            for (var i = 0; i < 100; i++)
            {
                controller.Step(Step, aim, noTargets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.Equal(0, activations);
            Assert.Null(controller.HoldTarget);
            Assert.Equal(0.0, controller.HoldProgress);
            Assert.DoesNotContain(ReadAll(journal.Path).Select(JournalLine.Parse), l => l.Kind == "input" && l.What == "hold");
            journal.Dispose();
        }

        [Fact]
        public void HoldProgress_GrowsFromZeroToOne_OverHoldTime()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;
            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets();

                Hover(controller, targets);
                var start = controller.HoldProgress;
                Assert.True(start > 0.0, "заполнение видно с первого такта накопления (S154)");

                StepFrames(controller, AimPose(targets[0]), targets, 5);
                var early = controller.HoldProgress;
                Assert.True(early > start, "прогресс растёт");

                // накопление до 2,35 с: прогресс 0,94…, нажатия ещё нет
                var frames = 0;
                while (controller.HoldElapsedSec < 2.35 && frames < 200)
                {
                    StepFrames(controller, AimPose(targets[0]), targets, 1);
                    frames++;
                }

                Assert.True(controller.HoldElapsedSec >= 2.35, "накопление дошло до 2,35 с");
                Assert.InRange(controller.HoldProgress, 0.9, 0.999);
                Assert.Equal(0, activations);

                // додержать: нажатие на границе времени удержания, заполнение сброшено
                while (activations == 0 && frames < 300)
                {
                    StepFrames(controller, AimPose(targets[0]), targets, 1);
                    frames++;
                }

                Assert.Equal(1, activations); // нажатие одно
                Assert.Equal(0.0, controller.HoldProgress); // нажатие удержанием сбрасывает заполнение
            });
            journal.Dispose();
        }

        [Fact]
        public void Reset_ClearsHoldState()
        {
            var (controller, journal) = Setup();
            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40);
                Assert.True(controller.HoldProgress > 0.0);

                controller.Reset();

                Assert.Null(controller.HoldTarget);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.Equal(0.0, controller.HoldProgress);
                Assert.True(controller.HoldArmed);
            });
            journal.Dispose();
        }
    }
}
