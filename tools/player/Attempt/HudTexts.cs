// Attempt/HudTexts.cs — сущность «тексты показа» (T111f8q, specs/player/architecture.md,
// задача T111f8 «Размеры файлов», перечень AttemptFeature.cs). Построение строк табло (HUD)
// отладки, паузы и чисел игрового экрана вынесено из Features/AttemptFeature.cs
// (UpdateHud, UpdateGameChrome, LegHudLine) слово в слово: тексты проверяются тестами
// без окна (HudTextsTests), фича остаётся владельцем состояния и считает параметры.
using System;
using System.Globalization;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Тексты показа попытки: строки табло отладки и паузы, числа игрового экрана,
    /// строка калибровки ног. Чистые операции над видом — состояние не пишут.</summary>
    internal static class HudTexts
    {
        /// <summary>Строки табло отладки (S15, T18, S22): «без сенсора», «не вижу», пауза и ход.
        /// Параметры вместо чтения состояния фичи: floorLine — оценка пола или «оцениваю» (S15);
        /// legLine — статус калибровки ног, только при видимом пользователе (T18);
        /// paused, livePoseValid/livePose01 — мгновенный процент позы на паузе (S22).</summary>
        internal static void ShowHud(IAttemptHudView game, double t, bool sensorOff, bool seen, string floorLine,
            string? legLine, AttemptScore? score, bool paused, bool livePoseValid, double livePose01)
        {
            var inv = CultureInfo.InvariantCulture;
            var timeLine = "Время: " + TimeSpan.FromSeconds(t).ToString(@"mm\:ss", inv);
            if (sensorOff)
            {
                // S30: пол здесь не оценивается — строки «пол: оцениваю» нет
                game.SetHud("без сенсора" + Environment.NewLine + timeLine);
                return;
            }

            if (!seen || score == null)
            {
                game.SetHud("не вижу" + Environment.NewLine + timeLine + Environment.NewLine + floorLine
                    + (legLine == null ? "" : Environment.NewLine + legLine));
                return;
            }

            if (paused)
            {
                // S22: пауза — режим подгонки позы. Бегущий процент заменён крупной строкой мгновенного
                // процента позы по текущему кадру (сдвиг заморожен с момента паузы); ниже гейта покрытия —
                // «поза: —». Остальные строки (итог, грубые, время, пол) остаются на замороженных значениях.
                var poseText = livePoseValid ? (livePose01 * 100).ToString("0", inv) + "%" : "—";
                var poseLine = "поза: " + poseText + Environment.NewLine;
                var totalLine = "Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine;
                var errorsLine = "Грубые: " + score.Errors.ToString(inv) + Environment.NewLine;
                game.SetPauseHud(poseLine, totalLine, errorsLine, timeLine + Environment.NewLine, floorLine, legLine);
                return;
            }

            game.SetHud("Бегущий: " + (score.Running01 * 100).ToString("0", inv) + "%   Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Грубые: " + score.Errors.ToString(inv) + "   Покрытие: " + (score.Coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Сдвиг: " + score.ShiftSec.ToString("0.00", inv) + " с   " + timeLine + Environment.NewLine
                + floorLine
                + (legLine == null ? "" : Environment.NewLine + legLine));
        }

        /// <summary>Игровой экран (S53, S54): время трека, оценка, «играет» и пауза, скорость.
        /// Кадр здесь не читается и не ставится (T111f12c): показ делает фича ракурсов.</summary>
        internal static void ShowChrome(IAttemptHudView game, double t, double duration, AttemptScore? score,
            bool hasScore, bool paused, double speed)
        {
            game.SetTime(t, duration);
            game.SetScore(hasScore, score?.Running01 ?? 0, score?.Total01 ?? 0, score?.Errors ?? 0);
            game.SetPlaying(!paused);
            game.SetPaused(paused);
            game.SetSpeed(speed);
        }

        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7): сенсор жив и пользователь виден —
        /// пока !Calibrated строка «нога: калибрую N с» (N = прошло из CalibrationSeconds по CalibStart;
        /// перезапуск вырожденного окна сбрасывает CalibStart — счёт снова с нуля), после —
        /// «нога: X.XX м, готово» (LegM, фактически откалиброванная длина ноги).
        /// Без сенсора или без видимого пользователя строки нет.</summary>
        internal static string? LegLine(CultureInfo inv, bool sensorOff, bool seen, BodyCalibration calibration, IClock? clock = null)
        {
            if (sensorOff || !seen)
            {
                return null;
            }

            if (!calibration.Calibrated)
            {
                if (!calibration.CalibStart.HasValue)
                {
                    return null;
                }

                var elapsed = (int)((clock ?? SystemClock.Instance).UtcNow - calibration.CalibStart.Value).TotalSeconds;
                if (elapsed < 0)
                {
                    elapsed = 0;
                }

                if (elapsed > (int)BodyCalibration.CalibrationSeconds)
                {
                    elapsed = (int)BodyCalibration.CalibrationSeconds;
                }

                return "нога: калибрую " + elapsed.ToString(inv) + " с";
            }

            return "нога: " + calibration.LegM.ToString("0.00", inv) + " м, готово";
        }
    }
}
