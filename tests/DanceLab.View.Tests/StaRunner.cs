using System;
using System.Threading;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Помощник безоконных WPF-тестов (T109lt, specs/player/trial-layout-gesture.md, S141):
    /// действие выполняется в отдельном потоке ApartmentState.STA — WPF-элементы требуют STA.
    /// Окно не создаётся и не показывается. Исключение из действия пробрасывается в тест.
    /// </summary>
    internal static class StaRunner
    {
        public static void Run(Action action)
        {
            Exception? error = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null)
            {
                throw error;
            }
        }
    }
}
