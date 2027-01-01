// ViewTestPaths.cs: единый владелец пути профилей в тестах View (T112z-th): настоящий
// data/profiles/profiles.json тесты не пишут. Каждое окно, созданное через помощники,
// получает временный путь явно (CreateWindowInGame, WindowSettingsLoaderTests); окна,
// созданные мимо помощников, накрывает явная точка настройки продукта: каркас до любых
// окон задаёт DANCELAB_DATA_ROOT (ProfileStore.DataRootEnvironmentVariable) на временный
// каталог этого прогона. Запуск делает ViewTestFramework: свой TestFramework,
// документированная точка входа xunit v2, конструктор каркаса зовётся до перечисления
// и запуска тестов; ModuleInitializer недоступен (net48, C# 7.3).
using System;
using System.IO;
using DanceLab.Core.Profiles;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

[assembly: TestFramework("DanceLab.View.Tests.ViewTestFramework", "DanceLab.View.Tests")]

namespace DanceLab.View.Tests
{
    internal static class ViewTestPaths
    {
        // корень данных этого прогона: один временный каталог на процесс тестов
        internal static readonly string DataRoot = CreateDataRoot();

        /// <summary>Новый путь profiles.json во временном каталоге: каталог создаётся, файл нет.
        /// Для явной подстановки в помощниках создания окна.</summary>
        internal static string TempProfilesPath()
        {
            return CreateProfilesPath();
        }

        private static string CreateDataRoot()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-view-tests-data-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        private static string CreateProfilesPath()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-view-tests-profiles-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "profiles.json");
        }

        /// <summary>До любых окон: DANCELAB_DATA_ROOT указывает во временную папку, поэтому
        /// ProfileStore.DefaultPath окна с new Options() (без --profiles) не привязывается
        /// к настоящему data-файлу. Повторный вызов безвреден.</summary>
        internal static void RedirectDefaultProfilesPath()
        {
            Environment.SetEnvironmentVariable(ProfileStore.DataRootEnvironmentVariable, DataRoot);
        }
    }

    /// <summary>Точка входа каркаса тестов: задаёт корень данных прогона до любых тестов.</summary>
    public sealed class ViewTestFramework : XunitTestFramework
    {
        public ViewTestFramework(IMessageSink messageSink)
            : base(messageSink)
        {
            ViewTestPaths.RedirectDefaultProfilesPath();
        }
    }
}
