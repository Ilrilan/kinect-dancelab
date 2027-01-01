using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Voice;

namespace DanceLab.Player
{
    /// <summary>
    /// Голосовые команды окна (specs/player/voice-menu.md, S84-S90, T82): слушает микрофонный массив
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
        private readonly VoicePhraseWindow phraseWindow = new();

        public VoiceController(string repoRoot, IClock? clock = null)
        {
            dispatcher = Dispatcher.CurrentDispatcher;
            phraseWindow.Clock = clock ?? SystemClock.Instance; // окно фраз живёт на часах окна (T112s-a9)
            modelDir = Path.Combine(repoRoot, ModelDir);
            ModelPresent = VoiceDeviceProbe.IsModelPresent(modelDir);
            DeviceName = VoiceDeviceProbe.FindDevice() ?? string.Empty;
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
        public string LastPhrase => phraseWindow.Current;

        /// <summary>Журнал сеанса: FeedFixture пишет в него строку отказа подачи фикстуры
        /// (kind input, what voice, как у распознанных команд, контракт «Ввод»). null —
        /// записи нет. Ставит окно при создании контроллера (WindowCommandInput.MakeVoice).</summary>
        internal SessionJournal? Journal { get; set; }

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
        /// Регрессия (voice-menu, T82): звуковой файл 16 кГц моно 16 бит подаётся в слушатель без микрофона,
        /// в потоке окна. Модели нет: false, ничего не делает. Исключение модели бросает наружу.
        /// Итог подачи идёт в журнал сеанса: при неудаче строка ввода voice «фикстура не
        /// распознана за N попыток» (kind input, what voice); true возвращается и при неудаче
        /// подачи, false только при отсутствии модели.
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
                // повтор подачи фикстуры включается только здесь и в тестах: voice_probe и живой
                // микрофонный путь переключатель FixtureFeedRetry не ставят и повторов не получают
                loaded.FixtureFeedRetry = true;
                Subscribe(loaded);
                listener = loaded;
            }

            // остаточный Stop перед подачей: страховка на случай живого захвата с микрофона у
            // этого слушателя, без него живой звук примешался бы к подаче фикстуры; живой путь
            // с микрофона фикстуры не вызывает, а кусок после Stop отбрасывается (FeedLive слушателя)
            listener.Stop();
            var fed = listener.Feed(pcm16kMono, length);
            if (!fed.Matched)
            {
                // отказ подачи фикстуры: та же строка ввода «voice», что у распознанных команд (контракт «Ввод»)
                Journal?.Input("voice", "фикстура не распознана за " + fed.Attempts + " попыток");
            }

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
            var next = VoiceStateResolver.Resolve(voiceAllowed, enabled, ModelPresent, HasDevice, allowed);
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
                phraseWindow.Set(command.Text);
                Command?.Invoke(command);
            });
            loaded.Heard += (text, confidence) => Post(() => Heard?.Invoke(text, confidence));
            loaded.Level += level => Post(() => Level01 = level);
        }

        private void Post(Action action)
        {
            dispatcher.BeginInvoke(DispatcherPriority.Background, action);
        }
    }
}
