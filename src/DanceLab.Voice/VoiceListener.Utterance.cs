using System;
using Vosk;

namespace DanceLab.Voice
{
    /// <summary>
    /// Часть VoiceListener: подача байтов в распознаватель (Pump, AcceptFeedChunk, FeedLive),
    /// создание распознавателя (EnsureRecognizer), итог подачи фикстуры (UtteranceFeedResult)
    /// и повтор подачи без захвата (FeedUtteranceCore): фикстуры и регрессия. Жизненный цикл,
    /// события и захват живут в VoiceListener.cs.
    /// </summary>
    public sealed partial class VoiceListener
    {
        /// <summary>Переключатель повтора подачи без захвата: ставят только FeedFixture
        /// игры (tools/player/VoiceController.cs) и тесты фикстур; voice_probe его не ставит
        /// и повторов не получает, живой микрофонный путь не меняется. По умолчанию выключен.</summary>
        public bool FixtureFeedRetry { get; set; }

        /// <summary>Попыток подачи фикстуры до первой команды словаря в FeedUtteranceCore;
        /// обоснование числа в отчёте задачи T112z-b1-e-k, раздел «Механизм и правка».</summary>
        private const int FixtureFeedMaxAttempts = 6;

        /// <summary>Текущая подача фикстуры команду словаря дала (FeedUtteranceCore прекращает повторы).</summary>
        private bool _utteranceMatched;

        /// <summary>Команда словаря текущей попытки подачи: уходит в итог подачи (FeedUtteranceCore).</summary>
        private VoiceCommand? _utteranceCommand;

        /// <summary>Ветка повторов активна: Heard откладывается до принятого результата (HandleResult).</summary>
        private bool _utteranceRetryActive;

        /// <summary>Отложенный Heard текущей попытки: текст и уверенность последнего непустого итога.</summary>
        private string? _utteranceHeardText;
        private double _utteranceHeardConf;

        /// <summary>Итог подачи фикстуры: команда словаря, если пришла, и число сделанных попыток
        /// подачи; строку отказа в журнал сеанса пишет VoiceController.FeedFixture. Обычный
        /// readonly struct: позиционный record struct требует IsExternalInit, которого в
        /// DanceLab.Voice нет (CS0518, проверка сборкой).</summary>
        public readonly struct UtteranceFeedResult
        {
            public UtteranceFeedResult(VoiceCommand? command, int attempts)
            {
                Command = command;
                Attempts = attempts;
            }

            /// <summary>Команда словаря принятой попытки; null, если команда не пришла.</summary>
            public VoiceCommand? Command { get; }

            /// <summary>Сколько попыток подачи сделано.</summary>
            public int Attempts { get; }

            /// <summary>Живой путь с микрофона (Feed при активном захвате): подачи фикстуры не было.</summary>
            public static readonly UtteranceFeedResult Live = default;

            /// <summary>Подача распознана в команду словаря.</summary>
            public bool Matched => Command != null;
        }

        /// <summary>
        /// Повтор подачи фикстуры до первой команды словаря, максимум 6 попыток, каждая на свежем
        /// распознавателе (Stop между попытками освобождает его). Повтор включается только
        /// переключателем FixtureFeedRetry: без него подача без захвата идёт одной попыткой.
        /// Heard зовётся один раз на подачу, за принятый результат: в ветке повторов событие
        /// откладывается до попытки с командой словаря, подписчики получают одну строку на подачу.
        /// Возвращает команду словаря или признак неудачи с числом сделанных попыток: по нему
        /// VoiceController.FeedFixture пишет строку отказа в журнал сеанса.
        /// Доказанный механизм (диагностический прогон 01.01.2027): финальный текст на одних и тех
        /// же байтах dva_rakursa.wav (61600 байт, 1.93 c) нестабилен: из 8 подач без обработки
        /// 6 дали «два курсе» (вариант словаря, T112z-e1) и команду, 2 дали «два ракурсе» (до k-d
        /// этой формы в словаре не было и Parse давал null без команды; вариантом T112z-b1-e-k-d
        /// форма «два ракурсе» добавлена в словарь); тишина 1 c до и/или после подачи текст
        /// не стабилизирует. Живой путь с микрофона (Feed при активном захвате) в повторы
        /// не попадает.
        /// </summary>
        private UtteranceFeedResult FeedUtteranceCore(byte[] pcm16kMono, int length)
        {
            var maxAttempts = FixtureFeedRetry ? FixtureFeedMaxAttempts : 1;
            var attempts = 0;
            try
            {
                for (var attempt = 1; attempt <= maxAttempts; attempt++)
                {
                    attempts = attempt;
                    _utteranceMatched = false;
                    _utteranceCommand = null;
                    _utteranceHeardText = null;
                    _utteranceRetryActive = FixtureFeedRetry;
                    Pump(pcm16kMono, length);
                    Stop();
                    if (_utteranceMatched)
                        break;
                }

                if (_utteranceMatched && _utteranceHeardText != null)
                {
                    Heard?.Invoke(_utteranceHeardText, _utteranceHeardConf); // один Heard на подачу, за принятый результат
                }
            }
            finally
            {
                // ветка повторов гасится при любом исходе, включая исключение подачи или Stop:
                // оставленная включённой, она после сбоя уводила бы живой путь без Heard
                _utteranceRetryActive = false;
            }

            return new UtteranceFeedResult(_utteranceCommand, attempts);
        }

        /// <summary>Живой путь куска захвата (подписка CaptureResampler в конструкторе): при
        /// активном захвате байты идут в Pump. Кусок, вошедший в подачу после Stop (захват уже
        /// обнулён и освобождён), отбрасывается сразу и в фикстурную ветку не идёт: итог такого
        /// куска пуст и событий не нужно (замечание 11 первого контура).</summary>
        private void FeedLive(byte[] pcm16kMono, int length)
        {
            lock (_gate)
            {
                if (_capture == null)
                    return;
                Pump(pcm16kMono, length);
            }
        }

        /// <summary>Подача байтов в распознаватель ровно по 3200 байт.</summary>
        private void Pump(byte[] pcm16kMono, int length)
        {
            EnsureRecognizer();
            var offset = 0;
            while (offset < length)
            {
                var take = Math.Min(FeedChunkBytes - _feedFill, length - offset);
                Buffer.BlockCopy(pcm16kMono, offset, _feedBuffer, _feedFill, take);
                _feedFill += take;
                offset += take;
                if (_feedFill == FeedChunkBytes)
                    AcceptFeedChunk();
            }
        }

        private void AcceptFeedChunk()
        {
            _feedFill = 0;
            if (_recognizer == null)
                return;
            _bytesFed += FeedChunkBytes;
            if (_recognizer.AcceptWaveform(_feedBuffer, FeedChunkBytes))
                HandleResult(_recognizer.Result());
        }

        private void EnsureRecognizer()
        {
            if (_recognizer != null)
                return;
            // Сигнатура пакета принимает Single (частота float), литерал с суффиксом f:
            // неявного преобразования double-константы в C# 10 нет.
            // Без грамматики: пакетная обёртка маршалит строку грамматики в ANSI, на русской
            // Windows (кодовая страница 1251) слова кириллицы искажаются и libvosk не находит
            // их в словаре модели (2026-12-15, прогон: «Ignoring word missing in vocabulary»
            // на каждую фразу). Фразы словаря отбирает VoicePhraseTable.Parse по итоговому
            // тексту; SetWords включает массив result с conf в итоге.
            _recognizer = new VoskRecognizer(_model!, 16000.0f);
            _recognizer.SetWords(true);
        }
    }
}
