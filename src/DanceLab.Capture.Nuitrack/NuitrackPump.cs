using System;
using System.Threading;
using nuitrack;

namespace DanceLab.Capture.Nuitrack
{
    /// <summary>
    /// Поток-насос Nuitrack: Nuitrack отдаёт события только внутри Nuitrack.Update, поэтому цикл
    /// крутит Update, пока источник работает. Лицензионная ошибка останавливает насос, прочие
    /// ошибки пишутся и цикл продолжается с паузой. Вынесено из NuitrackPoseSource (T111f8sc5,
    /// правило размеров файлов); состояние источника передано делегатами.
    /// </summary>
    internal static class NuitrackPump
    {
        /// <param name="isRunning">Признак работы источника (volatile-чтение у владельца).</param>
        /// <param name="onFatal">Остановка источника с сообщением (лицензия не получена).</param>
        /// <param name="onError">Сообщение о разовой ошибке Update.</param>
        internal static void Run(Func<bool> isRunning, Action<string> onFatal, Action<string> onError)
        {
            while (isRunning())
            {
                try
                {
                    nuitrack.Nuitrack.Update();
                }
                catch (LicenseNotAcquiredException)
                {
                    onFatal("Лицензия Nuitrack не получена (пробная лицензия требует активации в Nuitrack.exe).");
                    return;
                }
                catch (System.Exception ex)
                {
                    onError(ex.Message);
                    Thread.Sleep(10);
                }
            }
        }
    }
}
