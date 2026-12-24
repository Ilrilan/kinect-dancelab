using System;

namespace DanceLab.Capture
{
    /// <summary>Буфер записи переполнился: запись остановлена, кадры не пропускаются молча.</summary>
    public sealed class CaptureBufferOverflowException : Exception
    {
        public CaptureBufferOverflowException(string message)
            : base(message)
        {
        }
    }
}
