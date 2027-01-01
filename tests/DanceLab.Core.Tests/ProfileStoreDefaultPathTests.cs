using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// T112z-th-b: явная точка настройки корня данных в ProfileStore (DANCELAB_DATA_ROOT).
    /// Класс сериализован с ProfileStoreTests: переменная задаётся процессно, и параллельные
    /// тесты не должны читать DefaultPath при заданном значении.
    /// </summary>
    [Collection("DanceLab.Core.Tests.ProfileStoreTests")]
    public class ProfileStoreDefaultPathTests
    {
        [Fact]
        public void DefaultPath_WithConfiguredDataRoot_LiesUnderIt()
        {
            var root = Path.Combine(Path.GetTempPath(), "dancelab-core-tests-data-" + Guid.NewGuid().ToString("N"));
            Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, root);
            try
            {
                Assert.StartsWith(root, ProfileStore.DefaultPath);
            }
            finally
            {
                Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, null);
            }
        }

        [Fact]
        public void DefaultPath_WithoutVariable_EndsWithProfilesProfilesJson()
        {
            var was = Environment.GetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable);
            Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, null);
            try
            {
                Assert.EndsWith(Path.Combine("profiles", "profiles.json"), ProfileStore.DefaultPath, StringComparison.Ordinal);
            }
            finally
            {
                Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, was);
            }
        }
    }
}
