// T156 (S156): безоконная проверка маски способов подтверждения (specs/player/
// trial-gesture-menu-confirmation.md, раздел Contract «Включатели способов в „Настройках“»):
// реальный GestureController с демо-позами GestureDemo (как в GestureHoldTests и
// GestureSideArmFootInputTests), журнал во временном каталоге. Выключенный способ не даёт
// ни нажатия, ни события, ни строки ввода: кивок — ни нажатия цели, ни FreeNod; покачивание
// — ни события Shake; вторая рука и нога — ни события, ни нажатия наведённой цели, ни строк
// side-arm/foot, счётчик второй руки не растёт; удержание курсора — ни нажатия, ни
// накопления, ни строки hold. Все способы включены — работают как прежде. Окно не создаётся
// (StaRunner).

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
    /// <summary>Маска способов подтверждения: нажатия, события и строки ввода по включателям.</summary>
    public class ConfirmMethodsMaskTests : IDisposable
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Насколько выдвинута нога для подтверждения (как в GestureSideArmFootInputTests:
        /// порог FootOutMinM 0,25 м, демо-выдвижение 0,30 м).</summary>
        private const double FootOutMetres = 0.30;

        private readonly string root;

        public ConfirmMethodsMaskTests()
        {
            root = Path.Combine(Path.GetTempPath(), "confirm-methods-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в GestureHoldTests).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            while (reader.ReadLine() is { } line)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        /// <summary>Контроллер с журналом во временном каталоге (строки ввода пишет владелец).</summary>
        private (GestureController Controller, SessionJournal Journal) Setup(ConfirmMethods methods)
        {
            var journal = SessionJournal.Start(root, string.Empty)!;
            var controller = new GestureController { HoldSec = 2.5, Methods = methods };
            controller.AttachJournal(journal);
            return (controller, journal);
        }

        /// <summary>Маска: единственный способ on включён, остальные выключены.</summary>
        private static ConfirmMethods Only(bool nod, bool shake, bool sideArm, bool foot, bool cursorHold)
        {
            return new ConfirmMethods
            {
                Nod = nod,
                Shake = shake,
                SideArm = sideArm,
                Foot = foot,
                CursorHold = cursorHold
            };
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

        private static void StepFrames(GestureController controller, ReconstructedPose pose, GestureTarget[] targets, int frames)
        {
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }
        }

        private static ReconstructedPose AimPose(GestureTarget target)
        {
            var bounds = target.Bounds;
            return GestureDemo.PointAt(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0), RootWidth, RootHeight);
        }

        /// <summary>Наведение на первую цель: курсор показан, элемент выбран (как в GestureHoldTests).</summary>
        private static void Hover(GestureController controller, GestureTarget[] targets)
        {
            StepFrames(controller, AimPose(targets[0]), targets, 10);
            Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");
            Assert.Equal(targets[0].Element, controller.ActiveElement);
        }

        /// <summary>Поза наведения с головой, опущенной на dyM: кивок, не отпуская наведения.</summary>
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

        private static ReconstructedPose AimingWithSideArm(GestureTarget target)
        {
            return GestureDemo.WithSideArm(AimPose(target), 90.0);
        }

        private static ReconstructedPose AimingWithFoot(GestureTarget target, FootSide side)
        {
            return GestureDemo.WithFootOut(AimPose(target), side, FootOutMetres);
        }

        /// <summary>Цель с кнопкой в левом верхнем квадранте и счётчиком Click (как в GestureSideArmFootInputTests).</summary>
        private static (GestureTarget[] Targets, Button Button, List<int> Clicks) BuildTarget()
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            rootGrid.Children.Add(button);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var bounds = button.TransformToAncestor(rootGrid).TransformBounds(new Rect(button.RenderSize));
            var clicks = new List<int>();
            button.Click += (_, _) => clicks.Add(1);
            return (new GestureTarget[] { new(button, bounds) }, button, clicks);
        }

        /// <summary>Строки ввода журнала по виду (what): сколько их написано.</summary>
        private static int InputLines(SessionJournal journal, string what)
        {
            return ReadAll(journal.Path).Select(JournalLine.Parse)
                .Count(l => l.Kind == "input" && l.What == what);
        }

        [Fact]
        public void Defaults_AllMethodsEnabled()
        {
            var controller = new GestureController();

            Assert.True(controller.Methods.Nod);
            Assert.True(controller.Methods.Shake);
            Assert.True(controller.Methods.SideArm);
            Assert.True(controller.Methods.Foot);
            Assert.True(controller.Methods.CursorHold);
        }

        [Fact]
        public void NodDisabled_NoPress_NoFreeNod_NoPhantomAfterEnable()
        {
            // удержание в этой проверке выключено: нажатия держит только кивок
            var (controller, journal) = Setup(Only(nod: false, shake: true, sideArm: true, foot: true, cursorHold: false));
            var freeNods = 0;
            var activations = 0;
            controller.FreeNod += () => freeNods++;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, clicks) = BuildTarget();

                // стойка первой: база головы трекера равна первому кадру — с неё кивок и замечается
                Stance(controller, 30);

                // кивок без цели: FreeNod не зовётся
                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(0, freeNods);
                Stance(controller, 30);

                // кивок с наведённой целью: нажатия нет
                Hover(controller, targets);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 20);
                Assert.Equal(0, activations);
                Assert.Empty(clicks);

                // включение кивка на продолжающемся кивке не даёт фантомного нажатия:
                // сигнал nodWasOn вёлся и при выключенном способе (S156)
                controller.Methods = Only(nod: true, shake: true, sideArm: true, foot: true, cursorHold: false);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 20);
                Assert.Equal(0, activations);
                Assert.Empty(clicks);

                // новый кивок после возврата головы нажимает цель, как прежде
                StepFrames(controller, AimPose(targets[0]), targets, 45);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 60);
                Assert.Equal(1, activations);
                Assert.Single(clicks);
            });
            journal.Dispose();
        }

        [Fact]
        public void ShakeDisabled_NoEvent_NoPhantomAfterEnable()
        {
            var (controller, _) = Setup(Only(nod: true, shake: false, sideArm: true, foot: true, cursorHold: true));
            var shakes = 0;
            controller.Shake += () => shakes++;

            Stance(controller, 30); // пауза стойкой перед покачиванием (как в GestureHeadTests)

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            Assert.Equal(0, shakes);

            // включённое покачивание работает, как прежде: пауза стойкой длиннее кулдауна
            // трекера (CooldownSec 0,8 с) и окна покачивания (ShakeWindowSec 1,4 с)
            controller.Methods = ConfirmMethods.All;
            Stance(controller, 60);
            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
            }

            Assert.Equal(1, shakes);
        }

        [Fact]
        public void SideArmDisabled_NoEvent_NoPress_NoInputLine_NoCounter()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: false, foot: true, cursorHold: true));
            var sideArms = 0;
            var activations = 0;
            controller.SideArm += () => sideArms++;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                // без цели: ни события SideArm, ни строки ввода side-arm, ни счётчика
                var pose = GestureDemo.WithSideArm(GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight), 90.0);
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, pose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(0, sideArms);
                Assert.Equal(0, controller.SideArmConfirmCount);
                Assert.Equal(0, InputLines(journal, "side-arm"));

                // с наведённой целью: нажатия нет, но включённое удержание нажимает — источник hold
                var (targets, _, clicks) = BuildTarget();
                Hover(controller, targets);
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 30);
                Assert.Equal(0, sideArms);
                StepFrames(controller, AimPose(targets[0]), targets, 80);
                Assert.Equal(1, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Single(clicks); // нажатие удержанием идёт путём кивка: Click цели (S154)
            });
            journal.Dispose();
        }

        [Fact]
        public void FootDisabled_NoEvent_NoPress_NoInputLine()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: true, foot: false, cursorHold: true));
            var foots = new List<FootSide>();
            var activations = 0;
            controller.Foot += side => foots.Add(side);
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                // без цели: ни события Foot, ни строки ввода foot
                var pose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, pose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                var poseLeft = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Left, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, poseLeft, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Empty(foots);
                Assert.Equal(0, InputLines(journal, "foot"));

                // с наведённой целью правая нога цели не нажимает
                var (targets, _, clicks) = BuildTarget();
                Hover(controller, targets);
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Right), targets, 45);
                Assert.Equal(0, activations);
                Assert.Empty(clicks);
            });
            journal.Dispose();
        }

        [Fact]
        public void CursorHoldDisabled_NoHoldPress_NoAccumulation_NoInputLine()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: true, foot: true, cursorHold: false));
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, clicks) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 100); // дольше полного удержания 2,5 с

                Assert.Equal(0, activations);
                Assert.Empty(clicks);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.Equal(0.0, controller.HoldProgress);
                Assert.Equal(0, InputLines(journal, "hold"));

                // включённый кивок на той же цели нажимает её: удержание мешать не должно
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15);
                Assert.Equal(1, activations);
                Assert.Equal("nod", controller.LastConfirmSource);
            });
            journal.Dispose();
        }

        /// <summary>Все способы включены — как прежде (S156): кивок нажимает цель, покачивание
        /// и события второй руки и ноги поднимаются, удержание нажимает, строки пишутся.</summary>
        [Fact]
        public void AllEnabled_WorksAsBefore()
        {
            var (controller, journal) = Setup(ConfirmMethods.All);
            var freeNods = 0;
            var shakes = 0;
            var sideArms = 0;
            var footSides = new List<FootSide>();
            var activations = 0;
            controller.FreeNod += () => freeNods++;
            controller.Shake += () => shakes++;
            controller.SideArm += () => sideArms++;
            controller.Foot += side => footSides.Add(side);
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, clicks) = BuildTarget();

                // кивок с целью: нажатие
                Hover(controller, targets);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15);
                Assert.Equal(1, activations);
                Assert.Single(clicks);

                // покачивание: пауза стойкой длиннее кулдауна трекера (CooldownSec 0,8 с)
                Stance(controller, 60);
                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(1, shakes);

                // вторая рука без цели
                Stance(controller, 60);
                var sidePose = GestureDemo.WithSideArm(GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight), 90.0);
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, sidePose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(1, sideArms);
                Assert.True(controller.SideArmConfirmCount >= 1, "счётчик второй руки растёт");

                // нога без цели
                Stance(controller, 60);
                var footPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, footPose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Single(footSides);
                Assert.Equal(FootSide.Right, footSides[0]);

                // удержание с целью
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 80);
                Assert.Equal(2, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(2, clicks.Count);

                Assert.Equal(1, InputLines(journal, "side-arm"));
                Assert.Equal(1, InputLines(journal, "foot"));
                Assert.Equal(1, InputLines(journal, "hold"));
            });
            journal.Dispose();
        }
    }
}
