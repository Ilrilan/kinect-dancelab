using System;
using System.Runtime.InteropServices;

// T111f8sc6 (дробление ImageRun.cs): оценка объёма кадров и проверка свободной физической памяти.

namespace DanceLab.Capture
{
    /// <summary>Проверка свободной памяти перед записью глубины и цвета в память.</summary>
    public static class MemoryPreflight
    {
        public const double DefaultFactor = 1.5;

        public static int BytesPerPixel(string format)
        {
            switch (format.ToLowerInvariant())
            {
                case "depth16":
                case "yuy2":
                    return 2;
                case "rgb24":
                    return 3;
                case "bgra":
                case "rgba":
                    return 4;
                default:
                    throw new ArgumentException("Неизвестный формат пикселя: " + format, nameof(format));
            }
        }

        public static long FrameBytes(FrameSize size) => (long)size.Width * size.Height * BytesPerPixel(size.Format);

        public static long EstimateBytes(int depthFrames, long depthFrameBytes, int colorFrames, long colorFrameBytes) =>
            (depthFrames * depthFrameBytes) + (colorFrames * colorFrameBytes);

        public static PreflightResult Check(long needBytes, long freeBytes, double factor = DefaultFactor)
        {
            var required = (long)Math.Ceiling(needBytes * factor);
            var ok = freeBytes >= required;
            return new PreflightResult(ok, needBytes, freeBytes, ok ? 0 : required - freeBytes);
        }

        public static long GetFreePhysicalBytes()
        {
            var s = new MemoryStatusEx();
            s.dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatusEx));
            if (!GlobalMemoryStatusEx(ref s))
            {
                throw new InvalidOperationException("GlobalMemoryStatusEx не сработала.");
            }

            return (long)s.ullAvailPhys;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatusEx
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
    }
}
