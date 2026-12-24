// T111f8sc6 (дробление ImageRun.cs): результат проверки свободной памяти перед записью.

namespace DanceLab.Capture
{
    public sealed class PreflightResult
    {
        public PreflightResult(bool ok, long needBytes, long freeBytes, long toFreeBytes)
        {
            Ok = ok;
            NeedBytes = needBytes;
            FreeBytes = freeBytes;
            ToFreeBytes = toFreeBytes;
        }

        public bool Ok { get; }
        public long NeedBytes { get; }
        public long FreeBytes { get; }

        /// <summary>Сколько памяти нужно освободить, если проверка не пройдена.</summary>
        public long ToFreeBytes { get; }
    }
}
