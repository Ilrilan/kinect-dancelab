// Состояние голосовых команд для индикатора шапки; вынесено из VoiceController.cs (T111f8sl13).
namespace PlayerTrial
{
    /// <summary>Состояние голосовых команд для индикатора шапки (specs/player/trial-voice-menu.md, S86, T82).</summary>
    internal enum VoiceStatus
    {
        /// <summary>Голос включён, но экран не входит в список S84: микрофон не слушает.</summary>
        Disabled,

        /// <summary>Файла модели нет на диске.</summary>
        NoModel,

        /// <summary>Микрофонного массива сенсора нет среди устройств записи.</summary>
        NoDevice,

        /// <summary>Выключен клавишей V или кнопкой микрофона.</summary>
        Off,

        /// <summary>Слушает.</summary>
        Listening,
    }
}
