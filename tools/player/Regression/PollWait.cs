// Regression/PollWait.cs — ожидание условия с таймаутом (T111f8sd9, выделено из
// Regression/Drivers.cs): опрос раз в 100 мс, итоговая проверка после таймаута.
// Окна не читает.
using System;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Ожидание условия с таймаутом для регрессий и снимков.</summary>
    internal static class PollWait
    {
        /// <summary>Ожидание условия с таймаутом (опрос раз в 100 мс); возвращает итоговую проверку.</summary>
        internal static async Task<bool> Until(Func<bool> condition, TimeSpan timeout)
        {
            var until = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < until)
            {
                if (condition())
                {
                    return true;
                }

                await Task.Delay(100);
            }

            return condition();
        }
    }
}
