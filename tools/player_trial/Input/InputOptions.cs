// T111f2b1: включатели источников на сеанс (specs/player/trial-architecture.md, Contract
// «Переходники: один вход команд»): режим оформления (Game/Debug), жесты, микрофон.
// Меняет включатели только окно при смене режима; сохранение между запусками — не здесь (К15).

namespace PlayerTrial
{
    /// <summary>Включатели источников команд на сеанс.</summary>
    internal sealed class InputOptions
    {
        public UiMode Mode { get; set; }

        public bool Gestures { get; set; }

        public bool Microphone { get; set; }
    }
}
