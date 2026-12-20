// T110ah2 + T153b: безоконная проверка новых способов подтверждения (specs/player/
// trial-gesture-menu-change.md, «Окно: слой жестов»; specs/player/trial-gesture-menu-
// confirmation.md, S153 «Подача в игру»): реальный GestureController с демо-позами
// GestureDemo.WithSideArm и GestureDemo.WithFootOut (трекеры GestureTracker и
// FootConfirmTracker — как в окне) подаёт SideArm и Foot в GestureInput. Вторая рука без
// цели → Confirm(Gesture), с наведённой целью → Activated с целью и Click по кнопке без
// объявленной команды (тем же путём, что кивок), LastConfirmSource «side-arm»; нога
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
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Новые способы подтверждения через источник жестов, без окна: команды в
    /// раковину, строки ввода side-arm/foot — от контроллера.</summary>
    public class GestureSideArmFootInputTests : IDisposable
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

        /// <summary>Поза наведения на цель с выдвинутой ногой side: рука указывает в ту же точку.</summary>
        private static ReconstructedPose AimingWithFoot(GestureTarget target, FootSide side)
        {
            var aim = AimPose(target);
            return GestureDemo.WithFootOut(aim, side, FootOutMetres);
        }

        /// <summary>Поза наведения на цель со второй рукой в стороне под 90 градусов.</summary>
        private static ReconstructedPose AimingWithSideArm(GestureTarget target)
        {
            return GestureDemo.WithSideArm(AimPose(target), 90.0);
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

        /// <summary>Цель с кнопкой 220 на 64 в левом верхнем квадранте и счётчиком Click.</summary>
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

        private static void AssertConfirm(List<FlowCommand> commands)
        {
            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Confirm, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        private static void AssertCancel(List<FlowCommand> commands)
        {
            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Cancel, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        private static JournalLine SingleInput(SessionJournal journal, string what)
        {
            return Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == what));
        }

        [Fact]
        public void SideArm_NoTarget_GameMode_OneConfirmAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            SideArmOut(controller, SideArmConfirmFrames); // HoldOnSec 8 кадров + окно 0,3 с: подтверждение на 18-м кадре

            AssertConfirm(commands);
            Assert.Equal(1, controller.SideArmConfirmCount);
            Assert.Equal(string.Empty, controller.LastConfirmSource); // нажатия цели не было

            var line = SingleInput(journal, "side-arm");
            Assert.StartsWith("вторая рука в сторону; ", line.Details);
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "nod");
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void SideArm_HeldLonger_StillOneConfirm_SecondAfterReturn()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            SideArmOut(controller, 90); // держится 3 секунды: по одному подтверждению на выдвижение
            Assert.Equal(1, controller.SideArmConfirmCount);
            AssertConfirm(commands);

            commands.Clear();
            Stance(controller); // рука опущена: следующее выдвижение взводится заново
            SideArmOut(controller, SideArmConfirmFrames);

            Assert.Equal(2, controller.SideArmConfirmCount);
            AssertConfirm(commands);
            var sideArmLines = ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "side-arm").ToArray();
            Assert.Equal(2, sideArmLines.Length);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void SideArm_WithTarget_ActivatesTargetAndClick_NoConfirm()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);
            var activations = 0;
            FrameworkElement? activated = null;
            controller.Activated += element =>
            {
                activations++;
                activated = element;
            };

            StaRunner.Run(() =>
            {
                var (targets, button, clicks) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 15); // 0,5 с в стороне: одно подтверждение

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Single(clicks); // кнопка без объявленной команды: Click, как по кивку
                Assert.Equal("side-arm", controller.LastConfirmSource);
                Assert.Equal(1, controller.SideArmConfirmCount);
                Assert.Empty(commands); // нажатие цели — путь контроллера, команды «да» нет
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "side-arm");

                // держится в стороне 2 секунды — по-прежнему одно нажатие (проверка (а) спеки T110ah)
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 60);
                Assert.Equal(1, activations);
                Assert.Single(clicks);
            });
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootRight_NoTarget_GameMode_OneConfirmAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Right, 40); // удержание 1,2 с: подтверждение на 36-м кадре

            AssertConfirm(commands);

            var line = SingleInput(journal, "foot");
            Assert.StartsWith("нога правая; ", line.Details);
            Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "foot").ToArray());
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootRight_HeldLonger_StillOneConfirm_SecondAfterReturn()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Right, 90); // нога выдвинута 3 секунды: подтверждение одно
            AssertConfirm(commands);

            commands.Clear();
            Stance(controller); // нога возвращена: выдвижение взводится заново
            FootExtended(controller, FootSide.Right, 40);

            AssertConfirm(commands); // правая — «да»: второе подтверждение после возврата
            var footLines = ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "foot").ToArray();
            Assert.Equal(2, footLines.Length);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootLeft_NoTarget_GameMode_OneCancel()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Left, 40);

            AssertCancel(commands);
            var line = SingleInput(journal, "foot");
            Assert.StartsWith("нога левая; ", line.Details);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootRight_WithTarget_ActivatesTarget_NoConfirmCommand()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);
            var activations = 0;
            FrameworkElement? activated = null;
            controller.Activated += element =>
            {
                activations++;
                activated = element;
            };

            StaRunner.Run(() =>
            {
                var (targets, button, clicks) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Right), targets, 40);

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Single(clicks);
                Assert.Equal("foot", controller.LastConfirmSource);
                Assert.Empty(commands); // наведённая цель нажата ногой, команды «да» нет
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "foot");
            });
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootLeft_WithTarget_NeverActivates_Cancel()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, clicks) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Left), targets, 40);

                Assert.Equal(0, activations); // левая нога — всегда «нет», цель не нажимает
                Assert.Empty(clicks);
                AssertCancel(commands);
                var line = SingleInput(journal, "foot");
                Assert.StartsWith("нога левая; ", line.Details);
            });
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void DebugMode_NoCommands_InputLinesFromController()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Debug);

            Stance(controller);
            SideArmOut(controller, SideArmConfirmFrames);
            Stance(controller);
            FootExtended(controller, FootSide.Right, 40);

            Assert.Empty(commands); // в отладочном оформлении источники команд не подают (К3)

            var whats = ParseAll(journal.Path).Where(l => l.Kind == "input").Select(l => l.What).ToArray();
            Assert.Contains("side-arm", whats);
            Assert.Contains("foot", whats);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void Dispose_Unsubscribes_NoCommands_ControllerLinesRemain()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            source.Dispose(); // подписки источника сняты
            commands.Clear();
            SideArmOut(controller, SideArmConfirmFrames);
            Stance(controller);
            FootExtended(controller, FootSide.Right, 40);

            Assert.Empty(commands); // команды нет: источник отписан

            // строки ввода пишет контроллер (владелец), они остаются и не дублируются источником
            Assert.StartsWith("вторая рука в сторону; ", SingleInput(journal, "side-arm").Details);
            Assert.StartsWith("нога правая; ", SingleInput(journal, "foot").Details);
            journal.Dispose();
        }
    }
}
