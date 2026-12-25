using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AttemptHistoryTests : IDisposable
    {
        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public AttemptHistoryTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-trial-history-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_dir, true);
            }
            catch
            {
                // каталог во временной папке: мгновенная занятость Windows не должна ломать тест
            }
        }

        /// <summary>Попытка напрямую: время, итог, признак окончания и стиль переменные, остальное — постоянные поля.</summary>
        internal static AttemptRecord A(DateTime t, double total, bool done = true, string style = "lock")
        {
            return new AttemptRecord(t, "fd052", style, "basic", "3", "Metallic Funk", total, 2, 0.8, 120.5, 1.0, done);
        }

        internal static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}
