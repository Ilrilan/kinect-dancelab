// T111f4b2: общая проверка «на шаге есть строки для видимых команд»
// (specs/player/trial-pregame-states.md): задачи семейств (T111f4c-j) зовут её на своих
// шагах. Проверка: шаг читателя окна равен названному; каждая видимая цель жеста
// с командой Press имеет строку таблицы на состоянии (экран, шаг); каждый названный
// вид строки имеет строку на том же состоянии. Поведение игры не меняет.

using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Общая проверка шага экрана до игры (T111f4b2): реестр читателей шага,
    /// цели жеста и строки таблицы согласованы; цели собираются правилом окна.</summary>
    internal static class PreGameStepRowsCoverage
    {
        /// <summary>Проверка шага (T111f4b2): читатель шага экрана даёт step; для каждой
        /// цели жеста корня GestureRoot с командой Press строка таблицы на состоянии
        /// (экран, шаг) не пуста (машина отдаёт строки по текущему состоянию, потому
        /// состояние ставится Jump); для каждого вида из answered строка не пуста.
        /// Чужой шаг читателя — InvalidOperationException (реестр читателей); пустая
        /// строка — отказ xUnit.</summary>
        internal static void Check(MainWindow window, PreGameScreen screen, string step, params CommandKind[] answered)
        {
            Assert.Equal(step, window.stepReaders.Read(screen));

            window.machine.Jump(FlowState.PreGame(screen, step));

            var preGame = (PreGameChrome)typeof(MainWindow).GetField(
                "preGame", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
            var gestureRoot = preGame.GestureRoot;
            if (gestureRoot == null)
            {
                return; // экран входа: целей жеста на входе нет (MainWindow.Input)
            }

            var targets = LayoutFitsTargets.CollectTargets(gestureRoot, preGame.Root);
            foreach (var element in targets)
            {
                if (FlowDecl.GetKind(element) == CommandKind.Press)
                {
                    var command = new FlowCommand(CommandKind.Press, FlowDecl.GetTarget(element), FlowSource.Program);
                    Assert.NotEmpty(window.machine.Rows(command));
                }
            }

            foreach (var kind in answered)
            {
                Assert.NotEmpty(window.machine.Rows(new FlowCommand(kind, null, FlowSource.Program)));
            }
        }
    }
}
