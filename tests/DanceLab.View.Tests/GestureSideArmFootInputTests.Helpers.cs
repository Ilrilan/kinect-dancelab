// Разборка T111f8u6: общие помощники исходного GestureSideArmFootInputTests.cs.
// T110ah2 + T153b: безоконная проверка новых способов подтверждения (specs/player/
// gesture-menu-change.md, «Окно: слой жестов»; specs/player/gesture-menu.md,
// S153 «Подача в игру»): реальный GestureController с демо-позами
// GestureDemo.WithSideArm и GestureDemo.WithFootOut (трекеры GestureTracker и
// FootConfirmTracker — как в окне) подаёт SideArm и Foot в GestureInput. Вторая рука без
// цели → Confirm(Gesture), с наведённой целью → Activated с целью и Press с целью
// (T111f12a: один путь нажатия), LastConfirmSource «side-arm»; нога
// правая без цели → Confirm(Gesture), с целью → нажатие цели, нога левая → Cancel(Gesture)
// и цель не нажимает; строки ввода side-arm и foot пишет контроллер, источник их не
// дублирует; в отладочном оформлении команд нет; по одному подтверждению на выдвижение.
// Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся (StaRunner).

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
    /// <summary>Новые способы подтверждения через источник жестов, без окна: команды в
    /// раковину, строки ввода side-arm/foot — от контроллера.</summary>
    public partial class GestureSideArmFootInputTests : IDisposable
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Выдвижение ноги для подтверждения, метры (больше FootOutMinM 0,25).</summary>
        private const double FootOutMetres = 0.30;

        /// <summary>Кадров до подтверждения второй рукой с новым наведением: Hand становится
        /// Right через HoldOnSec 0,25 с (8 кадров), окно SideArmSettleSec 0,3 с — подтверждение
        /// на 18-м кадре позы (9/30 после первого кадра с SideArmOut, как в GestureSideArmTests).</summary>
        private const int SideArmConfirmFrames = 20;

        private readonly string root;

        public GestureSideArmFootInputTests()
        {
            root = Path.Combine(Path.GetTempPath(), "gesture-side-arm-foot-tests-" + Guid.NewGuid().ToString("N"));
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

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }

        /// <summary>Вход для теста: раковина-сборщик, маршалер «исполнить сразу», журнал
        /// во временном каталоге; источник подписан на Shake, FreeNod, SideArm и Foot контроллера.</summary>
        private (GestureInput Source, GestureController Controller, List<FlowCommand> Commands, SessionJournal Journal) Setup(
            UiMode mode)
        {
            var commands = new List<FlowCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode, Gestures = true });
            var controller = new GestureController();
            controller.AttachJournal(journal); // строки side-arm/foot пишет контроллер — владелец (как в окне)
            var source = new GestureInput(controller, input, journal);
            return (source, controller, commands, journal);
        }

        /// <summary>Тик стойки: часы трекера идут, нога стоит, подтверждений нет.</summary>
        private static void Stance(GestureController controller)
        {
            var noTargets = Array.Empty<GestureTarget>();
            for (var i = 0; i < 30; i++)
            {
                controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
            }
        }

        /// <summary>Вторая рука в стороне (90 градусов) при правой руке, указывающей в центр окна.
        /// Подтверждение: Hand становится Right через HoldOnSec 0,25 с (8 кадров), окно
        /// SideArmSettleSec 0,3 с — на 18-м кадре позы (как в GestureSideArmTests, кадр 17 от нуля).</summary>
        private static void SideArmOut(GestureController controller, int frames)
        {
            var noTargets = Array.Empty<GestureTarget>();
            var pose = GestureDemo.WithSideArm(GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight), 90.0);
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, noTargets, RootWidth, RootHeight, null);
            }
        }

        /// <summary>Нога выдвинута вперёд: подтверждение через 1,2 секунды удержания — 36-й кадр
        /// (как в FootConfirmTests).</summary>
        private static void FootExtended(GestureController controller, FootSide side, int frames)
        {
            var noTargets = Array.Empty<GestureTarget>();
            var pose = GestureDemo.WithFootOut(GestureDemo.Stance(), side, FootOutMetres);
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, noTargets, RootWidth, RootHeight, null);
            }
        }

        /// <summary>Наведение руки на цель по её ореолу: курсор показан, элемент выбран (как в GestureHeadTests).</summary>
        private static void Hover(GestureController controller, GestureTarget[] targets)
        {
            var bounds = targets[0].Bounds;
            var aim = GestureDemo.PointAt(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0), RootWidth, RootHeight);
            for (var i = 0; i < 10; i++)
            {
                controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");
            Assert.Equal(targets[0].Element, controller.ActiveElement);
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

        /// <summary>Цель с кнопкой 220 на 64 в левом верхнем квадранте: объявленная
        /// команда Press с целью, честная цель жеста (T111f12a).</summary>
        private static (GestureTarget[] Targets, Button Button) BuildTarget()
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, "input-target");
            rootGrid.Children.Add(button);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var bounds = button.TransformToAncestor(rootGrid).TransformBounds(new Rect(button.RenderSize));
            return (new GestureTarget[] { new(button, bounds) }, button);
        }

        private static void AssertConfirm(List<FlowCommand> commands)
        {
            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Confirm, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        private static JournalLine SingleInput(SessionJournal journal, string what)
        {
            return Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == what));
        }
    }
}
