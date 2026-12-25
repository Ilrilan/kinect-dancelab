using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;

namespace DanceLab.Player
{
    /// <summary>
    /// Чтение углов лица из сцены кадра сенсора: вынесено из PlayerSession (T111f8sd4, правило
    /// размеров файлов). Чистые статические функции без состояния; PlayerSession.TryReadFaceAngles
    /// (прежняя внутренняя сигнатура для тестов) делегирует сюда.
    /// </summary>
    internal static class FaceAngleReader
    {
        /// <summary>
        /// Углы лица из кадра сенсора (S132, specs/player/trial-scene-players.md; правка правила T110n):
        /// faceBodyId задан и в кадре есть ключ faceBodyId — истинно, когда сцена привязывает лицо к этому
        /// телу (ключ faceBodyId рядом с углами ставит KinectPoseSource) и несёт faceTracked = true и
        /// конечные faceYawDeg и facePitchDeg (значения лежат как double, float или строка); кадр без
        /// пометки тела (старые записи) — прежнее правило: ровно один человек в кадре. faceBodyId не
        /// задан — то же прежнее правило. Иначе ложь и нули.
        /// Значения углов не меняются: без инверсии знаков и насыщения.
        /// </summary>
        internal static bool TryReadFaceAngles(SkeletonFrame? frame, out double yawDeg, out double pitchDeg, int? faceBodyId = null)
        {
            yawDeg = 0.0;
            pitchDeg = 0.0;
            if (frame == null)
            {
                return false;
            }

            var other = frame.Scene?.Other;
            if (other == null)
            {
                return false;
            }

            if (faceBodyId.HasValue && other.ContainsKey("faceBodyId"))
            {
                // S132: лицо должно быть привязано к телу игрока, сколько бы людей ни было в кадре.
                if (!TryReadFaceBodyId(other, faceBodyId.Value))
                {
                    return false;
                }
            }
            else if (frame.Users.Count != 1)
            {
                // Прежнее правило (номер не задан или кадр без пометки тела — записи до S132):
                // углы только при ровно одном человеке.
                return false;
            }

            if (!other.TryGetValue("faceTracked", out var tracked) || tracked is not true)
            {
                return false;
            }

            if (!TryReadAngle(other, "faceYawDeg", out yawDeg) || !TryReadAngle(other, "facePitchDeg", out pitchDeg))
            {
                yawDeg = 0.0;
                pitchDeg = 0.0;
                return false;
            }

            return true;
        }

        /// <summary>Номер тела лица из сцены: ключ faceBodyId, целое значение (double, float или строка, как углы), равное номеру игрока; ключа нет, значение не читается или чужое — ложь.</summary>
        private static bool TryReadFaceBodyId(IReadOnlyDictionary<string, object> other, int expected)
        {
            if (!other.TryGetValue("faceBodyId", out var raw))
            {
                return false;
            }

            try
            {
                return Convert.ToInt64(raw, CultureInfo.InvariantCulture) == expected;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Число угла из double, float или строки (инвариантная культура); не приводится, NaN или бесконечность — ложь.</summary>
        private static bool TryReadAngle(IReadOnlyDictionary<string, object> other, string key, out double deg)
        {
            deg = 0.0;
            if (!other.TryGetValue(key, out var raw))
            {
                return false;
            }

            double value;
            try
            {
                value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            deg = value;
            return true;
        }
    }
}
