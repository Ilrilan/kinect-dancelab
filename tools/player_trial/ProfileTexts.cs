// ProfileTexts.cs — тексты профиля: время последнего входа, строка мерок, метры в сантиметрах.
// Вынесено из PreGameChrome.Profiles.cs (T111f8sl21, правило размеров файлов): статические
// помощники без состояния, код перенесён слово в слово, поведение не меняется.

using System;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>
    /// Тексты профиля: «заходил …» по времени Москвы, сводка мерок, метры в сантиметрах
    /// (S67, T71; specs/player/trial-labels.md, раздел 5). Вынесено из PreGameChrome.Profiles.cs
    /// без изменения кода (T111f8sl21).
    /// </summary>
    internal static class ProfileTexts
    {
        /// <summary>«15.12 13:40» по времени Москвы; любой сбой — время UTC с пометкой (S67, T71).</summary>
        internal static string FormatLastUsed(DateTime utc)
        {
            try
            {
                var moscow = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utc, moscow).ToString("dd.MM HH:mm");
            }
            catch (Exception)
            {
                return utc.ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture) + " UTC";
            }
        }
        /// <summary>Строка мерок профиля (S67, T71; specs/player/trial-labels.md, раздел 5): метры в
        /// сантиметры с округлением до целого, без числа образцов (оно в файле профиля); мерок нет —
        /// как они измеряются.</summary>
        internal static string MeasuresText(UserProfile profile)
        {
            if (!profile.Reference.IsValid)
            {
                return "Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком";
            }

            var reference = profile.Reference;
            return "Рост " + Cm(reference.HeightM)
                + " см · плечи " + Cm(reference.ShoulderM)
                + " см · таз " + Cm(reference.HipM)
                + " см · руки " + Cm(reference.ArmM)
                + " см · ноги " + Cm(reference.LegM)
                + " см · торс " + Cm(reference.TorsoM) + " см";
        }
        /// <summary>Метры в сантиметрах с округлением до целого (S67, T71).</summary>
        internal static string Cm(double meters)
        {
            return Math.Round(meters * 100).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
