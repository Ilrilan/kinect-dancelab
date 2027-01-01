// StopwatchLike.cs — мини-часы игры на случай, когда видео не нашлось: призраки
// двигаются по реальному времени с коэффициентом скорости. Вынесено из MainWindow.cs (было
// закрытым вложенным типом окна), задача T111f8f, правило о размерах файлов
// (specs/player/architecture.md, задача T111f8, «Размеры и размещение»).

namespace DanceLab.Player
{
    /// <summary>
    /// Мини-часы на случай, когда видео не нашлось: призраки всё равно двигаются по реальному времени.
    /// Прошедшее время умножается на коэффициент скорости (S17), смена коэффициента не даёт скачка.
    /// </summary>
    internal sealed class StopwatchLike : IMusicClock
    {
        private readonly System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        private double accumulated;
        private double lastMark;
        private double rate = 1.0;

        public double TotalSeconds => accumulated + ((sw.Elapsed.TotalSeconds - lastMark) * rate);

        public void SetRate(double newRate)
        {
            var now = sw.Elapsed.TotalSeconds;
            accumulated += (now - lastMark) * rate;
            lastMark = now;
            rate = newRate;
        }

        public void Restart()
        {
            sw.Restart();
            accumulated = 0;
            lastMark = 0;
        }
    }
}
