// Группа ключей --replay / --replay-speed / --replay-loop: игра по записи вместо живого
// сенсора. Вынесено из OptionsParser.Parse слово в слово (T111f7f-a, шаг дробления
// OptionsParser.Parse); o.ParseError + return o заменены на return false, а
// OptionsParser.Parse при false возвращает o — очерёдность ошибок ParseError та же.
using System;
using System.Globalization;

namespace DanceLab.Player
{
    /// <summary>Ключи --replay / --replay-speed / --replay-loop (specs/player/replay.md,
    /// раздел «Игра», T111b): Apply возвращает false и заполняет Options.ParseError
    /// при ошибке разбора — консоль и код возврата 2 до открытия окна.</summary>
    internal static class OptionsReplay
    {
        /// <summary>Играть по записи вместо живого сенсора; --replay-speed и --replay-loop
        /// сопровождают --replay. --replay без значения, скорость не число или не больше 0,
        /// --no-sensor вместе с --replay — ошибка.</summary>
        internal static bool Apply(string[] args, Options o)
        {
            var replayAt = Array.IndexOf(args, "--replay");
            if (replayAt >= 0)
            {
                var replayPath = replayAt + 1 < args.Length ? args[replayAt + 1] : null;
                if (string.IsNullOrEmpty(replayPath))
                {
                    o.ParseError = "--replay: не указан путь к записи skeleton.jsonl";
                    return false;
                }

                var replaySpeed = 1.0;
                var replaySpeedAt = Array.IndexOf(args, "--replay-speed");
                if (replaySpeedAt >= 0)
                {
                    var speedText = replaySpeedAt + 1 < args.Length ? args[replaySpeedAt + 1] : null;
                    if (speedText == null
                        || !double.TryParse(speedText, NumberStyles.Float, CultureInfo.InvariantCulture, out replaySpeed)
                        || double.IsNaN(replaySpeed)
                        || replaySpeed <= 0)
                    {
                        o.ParseError = "--replay-speed: ожидается число больше 0, получено «" + (speedText ?? string.Empty) + "»";
                        return false;
                    }
                }

                if (o.NoSensor)
                {
                    o.ParseError = "--replay не работает вместе с --no-sensor";
                    return false;
                }

                o.Replay = replayPath;
                o.ReplaySpeed = replaySpeed;
                o.ReplayLoop = Array.IndexOf(args, "--replay-loop") >= 0;
            }

            return true;
        }
    }
}
