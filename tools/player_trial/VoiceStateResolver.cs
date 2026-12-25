namespace PlayerTrial
{
    /// <summary>Чистый расчёт статуса голоса по фактам (specs/player/trial-voice-menu.md, S84, S86, S156).
    /// Вынесено из VoiceController.cs (T111f8sl13).</summary>
    internal static class VoiceStateResolver
    {
        /// <summary>Состояние по фактам: разрешён настройками, включён, модель, устройство, экран.
        /// Голос, выключенный в настройках (S156), — статус «выключен» независимо от остального.</summary>
        public static VoiceStatus Resolve(bool voiceAllowed, bool enabled, bool modelPresent, bool hasDevice, bool allowed)
        {
            return !voiceAllowed || !enabled ? VoiceStatus.Off
                : !modelPresent ? VoiceStatus.NoModel
                : !hasDevice ? VoiceStatus.NoDevice
                : allowed ? VoiceStatus.Listening
                : VoiceStatus.Disabled;
        }
    }
}
