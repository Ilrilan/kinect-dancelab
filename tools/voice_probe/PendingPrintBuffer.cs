using System;
using System.Globalization;
using DanceLab.Voice;

namespace VoiceProbe
{
    /// <summary>
    /// Печать по Heard (T81): фраза запоминается; секунды конца приходят из Command сразу
    /// после Heard, тогда же фраза печатается; фразы вне словаря печатаются при следующей
    /// фразе или в конце прогона. Печать идёт через делегат, чтобы тип не зависел от
    /// Program. Вынесено из Program (T111f8si1).
    /// </summary>
    internal sealed class PendingPrintBuffer
    {
        private readonly Action<string> _line;
        private readonly object _stateLock = new object();

        private string? _pendingText;
        private double _pendingConfidence;
        private VoiceCommand? _pendingCommand;

        public PendingPrintBuffer(Action<string> line)
        {
            _line = line;
        }

        public void OnHeard(string text, double confidence)
        {
            FlushPending();
            lock (_stateLock)
            {
                _pendingText = text;
                _pendingConfidence = confidence;
                _pendingCommand = null;
            }
        }

        public void OnCommand(VoiceCommand command)
        {
            lock (_stateLock)
            {
                _pendingCommand = command;
            }
            FlushPending();
        }

        /// <summary>Печать одной фразы: секунды конца (если известны), уверенность, текст, действие команды.</summary>
        public void FlushPending()
        {
            string? text;
            double confidence;
            VoiceCommand? command;
            lock (_stateLock)
            {
                text = _pendingText;
                confidence = _pendingConfidence;
                command = _pendingCommand;
                _pendingText = null;
                _pendingCommand = null;
            }
            if (text == null)
                return;
            var conf = confidence.ToString("0.00", CultureInfo.InvariantCulture);
            if (command != null)
            {
                var details = command.Action.ToString();
                if (command.GenreCode != null)
                    details += " " + command.GenreCode;
                if (command.TypeNumber != null)
                    details += " тип " + command.TypeNumber.Value;
                _line("конец " + command.EndSec.ToString("0.00", CultureInfo.InvariantCulture)
                    + " с, уверенность " + conf + ", \"" + text + "\", действие " + details);
            }
            else
            {
                _line("конец -, уверенность " + conf + ", \"" + text + "\"");
            }
        }
    }
}
