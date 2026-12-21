using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Voice;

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

    /// <summary>
    /// Голосовые команды окна (specs/player/trial-voice-menu.md, S84-S90, T82): слушает микрофонный массив
    /// сенсора, когда голос включён, модель и устройство есть и экран входит в список S84. Модель грузится
    /// в фоновой задаче; события слушателя приходят в потоке захвата и передаются в поток окна.
    /// </summary>
    internal sealed class VoiceController : IDisposable
    {
        /// <summary>Каталог модели относительно корня репозитория.</summary>
        public const string ModelDir = "data/models/vosk-model-ru-0.42";

        /// <summary>Сколько показывать последнюю фразу после команды, секунды.</summary>
        public const double PhraseShowSec = 4.0;

        private readonly Dispatcher dispatcher;
        private readonly string modelDir;
        private VoiceListener? listener;
        private bool loading;
        private bool enabled = true;
        private bool allowed;
        private bool voiceAllowed = true;
        private string lastPhrase = string.Empty;
        private DateTime lastPhraseUtc = DateTime.MinValue;

        public VoiceController(string repoRoot)
        {
            dispatcher = Dispatcher.CurrentDispatcher;
            modelDir = Path.Combine(repoRoot, ModelDir);
            ModelPresent = VoiceListener.ModelPresent(modelDir);
            DeviceName = FindDevice() ?? string.Empty;
            HasDevice = DeviceName.Length > 0;
        }

        /// <summary>Фраза из словаря: маршрутизация по экранам делает окно.</summary>
        public event Action<VoiceCommand>? Command;

        /// <summary>Любая итоговая фраза (текст, уверенность).</summary>
        public event Action<string, double>? Heard;

        public event Action<VoiceStatus>? StatusChanged;

        public bool ModelPresent { get; private set; }

        public bool HasDevice { get; private set; }

        /// <summary>Имя устройства записи микрофонного массива; пусто, если его нет.</summary>
        public string DeviceName { get; }

        public VoiceStatus Status { get; private set; } = VoiceStatus.Disabled;

        /// <summary>Уровень звука 0..1 из последнего события слушателя.</summary>
        public double Level01 { get; private set; }

        /// <summary>Последняя услышанная фраза, пока не прошло PhraseShowSec; иначе пусто.</summary>
        public string LastPhrase => DateTime.UtcNow - lastPhraseUtc <= TimeSpan.FromSeconds(PhraseShowSec)
            ? lastPhrase
            : string.Empty;

        /// <summary>Клавиша V и кнопка микрофона (S90); по умолчанию включён.</summary>
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value)
                {
                    return;
                }

                enabled = value;
                UpdateState();
            }
        }

        /// <summary>Голос разрешён настройками игры (S156, T156): окно — единственный писатель —
        /// ставит из TuningSettings.Voice при старте и в ApplyTuning. Ложь — голосовое управление
        /// отключено целиком: клавиша V и кнопка микрофона не действуют (проверка в ToggleVoice),
        /// слушатель остановлен, статус «выключен»; кнопки микрофона в шапке нет. По умолчанию
        /// включён.</summary>
        public bool VoiceAllowed
        {
            get => voiceAllowed;
            set
            {
                if (voiceAllowed == value)
                {
                    return;
                }

                voiceAllowed = value;
                UpdateState();
            }
        }

        /// <summary>Экран входит в список S84 (меню или пауза): там слушает, иначе остановлен.</summary>
        public void SetAllowed(bool value)
        {
            if (allowed == value)
            {
                return;
            }

            allowed = value;
            UpdateState();
        }

        /// <summary>
        /// Регрессия (trial-voice-menu, T82): звуковой файл 16 кГц моно 16 бит подаётся в слушатель без микрофона,
        /// в потоке окна. Модели нет: false, ничего не делает. Исключение модели бросает наружу.
        /// </summary>
        public bool FeedFixture(byte[] pcm16kMono, int length)
        {
            if (!ModelPresent)
            {
                return false;
            }

            if (listener == null)
            {
                var loaded = new VoiceListener(modelDir, VoicePhraseTable.Default);
                Subscribe(loaded);
                listener = loaded;
            }

            listener.Feed(pcm16kMono, length);
            listener.Stop();
            return true;
        }

        public void Dispose()
        {
            listener?.Dispose();
        }

        /// <summary>Состояние по фактам: разрешён настройками, включён, модель, устройство, экран.
        /// Голос, выключенный в настройках (S156), — статус «выключен» независимо от остального.</summary>
        private void UpdateState()
        {
            var next = !voiceAllowed || !enabled ? VoiceStatus.Off
                : !ModelPresent ? VoiceStatus.NoModel
                : !HasDevice ? VoiceStatus.NoDevice
                : allowed ? VoiceStatus.Listening
                : VoiceStatus.Disabled;
            Status = next;
            try
            {
                if (Status != VoiceStatus.Listening)
                {
                    listener?.Stop();
                }
                else if (listener == null)
                {
                    LoadListener();
                }
                else
                {
                    listener.Start();
                }
            }
            catch (Exception)
            {
                // устройство пропало или не открылось: причина видна в индикаторе, остальная работа окна не страдает (S86)
                HasDevice = false;
                Status = VoiceStatus.NoDevice;
            }

            StatusChanged?.Invoke(Status);
        }

        /// <summary>Модель грузится один раз, в фоновой задаче; по готовности состояние пересчитывается.</summary>
        private void LoadListener()
        {
            if (loading || !ModelPresent)
            {
                return;
            }

            loading = true;
            Task.Run(() =>
            {
                VoiceListener? loaded;
                try
                {
                    loaded = new VoiceListener(modelDir, VoicePhraseTable.Default);
                }
                catch (Exception)
                {
                    loaded = null; // модель не загрузилась: для окна её нет, причина в выводе отладчика
                }

                dispatcher.BeginInvoke(new Action(() =>
                {
                    loading = false;
                    if (loaded == null)
                    {
                        ModelPresent = false; // модель не загрузилась: для окна её нет
                        Status = VoiceStatus.NoModel;
                        StatusChanged?.Invoke(Status);
                        return;
                    }

                    Subscribe(loaded);
                    listener = loaded;
                    UpdateState();
                }));
            });
        }

        private void Subscribe(VoiceListener loaded)
        {
            loaded.Command += command => Post(() =>
            {
                lastPhrase = command.Text;
                lastPhraseUtc = DateTime.UtcNow;
                Command?.Invoke(command);
            });
            loaded.Heard += (text, confidence) => Post(() => Heard?.Invoke(text, confidence));
            loaded.Level += level => Post(() => Level01 = level);
        }

        private void Post(Action action)
        {
            dispatcher.BeginInvoke(DispatcherPriority.Background, action);
        }

        /// <summary>Устройство записи, имя которого содержит DefaultDevicePart (S86); нет: null.</summary>
        private static string? FindDevice()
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
