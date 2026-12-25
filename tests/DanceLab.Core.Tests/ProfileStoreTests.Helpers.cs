using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class ProfileStoreTests : IDisposable
    {

        /// <summary>Временный каталог под файлы теста, удаляется в Dispose.</summary>
        private readonly string _dir;

        public ProfileStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dancelab-profile-tests-" + Guid.NewGuid().ToString("N"));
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
    }

    /// <summary>Общий построитель времени UTC для тестов хранилища профилей (T111f8u9).</summary>
    internal static class ProfileStoreHelpers
    {

        internal static DateTime Utc(int year, int month, int day, int hour, int minute, int second)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }
    }
}