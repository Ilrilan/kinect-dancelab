using System;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Поиск микрофонного массива сенсора и проверка модели Vosk
    /// (specs/player/trial-voice-menu.md, S85-S86). Вынесено из VoiceController.cs (T111f8sl13).</summary>
    internal static class VoiceDeviceProbe
    {
        /// <summary>Модель Vosk в каталоге (S85): файлы am/final.mdl и ivector/final.ie.</summary>
        public static bool IsModelPresent(string modelDir)
        {
            return VoiceListener.ModelPresent(modelDir);
        }

        /// <summary>Устройство записи, имя которого содержит DefaultDevicePart (S86); нет: null.</summary>
        public static string? FindDevice()
        {
            try
            {
                foreach (var name in VoiceListener.Devices())
                {
                    if (name.IndexOf(VoiceListener.DefaultDevicePart, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return name;
                    }
                }
            }
            catch (Exception)
            {
                return null; // перечислить устройства не удалось: для окна микрофона нет
            }

            return null;
        }
    }
}
