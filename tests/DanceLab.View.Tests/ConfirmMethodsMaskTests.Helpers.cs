// Разборка T111f8u6: общие помощники исходного ConfirmMethodsMaskTests.cs.
// T156 (S156): безоконная проверка маски способов подтверждения (specs/player/
// gesture-menu.md, раздел Contract «Включатели способов в „Настройках“»):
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
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Маска способов подтверждения: нажатия, события и строки ввода по включателям.</summary>
    public partial class ConfirmMethodsMaskTests : IDisposable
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

        /// <summary>Цель с кнопкой в левом верхнем квадранте: счётчик события Activated
        /// по кнопке (T111f12a, как в GestureHoldTests).</summary>
        private static (GestureTarget[] Targets, Button Button, List<int> Activations) BuildTarget(GestureController controller)
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            rootGrid.Children.Add(button);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var bounds = button.TransformToAncestor(rootGrid).TransformBounds(new Rect(button.RenderSize));
            var activations = new List<int>();
            controller.Activated += element =>
            {
                if (element == button)
                {
                    activations.Add(1);
                }
            };
            return (new GestureTarget[] { new(button, bounds) }, button, activations);
        }

        /// <summary>Строки ввода журнала по виду (what): сколько их написано.</summary>
        private static int InputLines(SessionJournal journal, string what)
        {
            return ReadAll(journal.Path).Select(JournalLine.Parse)
                .Count(l => l.Kind == "input" && l.What == what);
        }
    }
}
