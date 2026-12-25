// Ключи прогона без окна: --scan, --stats, --advisor-check, --scan-stop-pose,
// --scan-still, --scene-check (Apply) и окно скана --scan-window (ApplyScanWindow).
// Вынесено из OptionsParser.Parse слово в слово (T111f7f-a, шаг дробления
// OptionsParser.Parse).
using System;
using System.Text.RegularExpressions;

namespace DanceLab.Player
{
    /// <summary>Ключи прогона без окна вместо GUI (S49, S65/T64, T103d1, T109l, T109x,
    /// T109s): Apply разбирает ключи прогона, ApplyScanWindow — окно скана в пикселях.</summary>
    internal static class OptionsHeadless
    {
        /// <summary>Прогон по всей длине (--scan), таблица показателей (--stats), проверка
        /// локальной модели для советов (--advisor-check), поза остановки в эталонах
        /// (--scan-stop-pose), неподвижный игрок по каталогу (--scan-still) и печать
        /// параметров сцены (--scene-check [путь]).</summary>
        internal static void Apply(string[] args, Options o)
        {
            // --scan <каталог> (S49): прогон по всей длине без окна вместо GUI
            o.Scan = OptionsParser.Opt(args, "--scan");

            // --stats <файл> (S65/T64): таблица показателей по набору без окна вместо GUI
            o.Stats = OptionsParser.Opt(args, "--stats");

            // --advisor-check (T103d1, S9-S10): проверка локальной модели для советов без окна
            o.AdvisorCheck = Array.IndexOf(args, "--advisor-check") >= 0;

            // --scan-stop-pose (T109l): измерение позы остановки в эталонах без окна
            o.ScanStopPose = Array.IndexOf(args, "--scan-stop-pose") >= 0;

            // --scan-still (specs/player/scoring-motion.md, T109x): измерение неподвижного
            // игрока по всему игровому каталогу без окна
            o.ScanStill = Array.IndexOf(args, "--scan-still") >= 0;

            // --scene-check [путь] (specs/player/scene.md, контракт, T109s): печать параметров
            // сцены из файла в консоль без окна; путь относительный считается от корня репозитория,
            // без значения — data/scene/scene.json
            var sceneCheckAt = Array.IndexOf(args, "--scene-check");
            if (sceneCheckAt >= 0)
            {
                o.SceneCheck = true;
                if (sceneCheckAt + 1 < args.Length && !args[sceneCheckAt + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    o.SceneCheckPath = args[sceneCheckAt + 1];
                }
            }
        }

        /// <summary>--scan-window &lt;ширина&gt;x&lt;высота&gt; (S49): окно скана в пикселях;
        /// вне формата или диапазона — игнор, по умолчанию панель окна отладки.</summary>
        internal static void ApplyScanWindow(string[] args, Options o)
        {
            // --scan-window <ширина>x<высота> (S49): окно скана в пикселях; по умолчанию панель окна отладки
            var scanWindow = OptionsParser.Opt(args, "--scan-window");
            var swm = string.IsNullOrEmpty(scanWindow)
                    ? null
                    : Regex.Match(scanWindow, @"^(\d+(?:\.\d+)?)x(\d+(?:\.\d+)?)$", RegexOptions.CultureInvariant);
            if (swm != null && swm.Success
                    && double.TryParse(swm.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var scanW)
                    && double.TryParse(swm.Groups[2].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var scanH)
                    && scanW > 0 && scanH > 0)
            {
                o.ScanWindowW = scanW;
                o.ScanWindowH = scanH;
            }
        }
    }
}
