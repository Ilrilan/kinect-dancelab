// ViewTestPaths.cs — единый владелец пути профилей в тестах View (T112z-th): настоящий
// data/profiles/profiles.json тесты не пишут. Каждое окно, созданное через помощники,
// получает временный путь явно (CreateWindowInGame, WindowSettingsLoaderTests); окна,
// созданные мимо помощников, накрывает перестановка ProfileStore.DefaultPath этого
// тестового процесса на временный путь до любых окон. Продукт не меняется: подмена
// живёт только в тестовой сборке. Перестановку запускает ViewTestFramework: свой
// TestFramework — документированная точка входа xunit v2, конструктор каркаса зовётся
// до перечисления и запуска тестов; ModuleInitializer недоступен (net48, C# 7.3).
using System;
using System.IO;
using System.Reflection;
using DanceLab.Core.Profiles;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

[assembly: TestFramework("DanceLab.View.Tests.ViewTestFramework", "DanceLab.View.Tests")]

namespace DanceLab.View.Tests
{
    internal static class ViewTestPaths
    {
        // путь по умолчанию для всех окон этого прогона: временный, не data репозитория
        private static readonly string defaultProfilesPath = CreateProfilesPath();

        /// <summary>Новый путь profiles.json во временном каталоге: каталог создаётся, файл нет.
        /// Для явной подстановки в помощниках создания окна.</summary>
        internal static string TempProfilesPath()
        {
            return CreateProfilesPath();
        }

        /// <summary>Путь по умолчанию этого прогона, тот же, что стоит в ProfileStore.DefaultPath.</summary>
        internal static string DefaultProfilesPath()
        {
            return defaultProfilesPath;
        }

        private static string CreateProfilesPath()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-view-tests-profiles-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "profiles.json");
        }

        /// <summary>До любых окон: ProfileStore.DefaultPath указывает во временную папку,
        /// поэтому окно с new Options() (без --profiles) не привязывается к настоящему
        /// data-файлу. Повторный вызов безвреден.</summary>
        internal static void RedirectDefaultProfilesPath()
        {
            typeof(ProfileStore)
                .GetField("<DefaultPath>k__BackingField", BindingFlags.NonPublic | BindingFlags.Static)!
                .SetValue(null, defaultProfilesPath);
        }
    }

    /// <summary>Точка входа каркаса тестов: переставляет путь профилей до любых тестов.</summary>
    public sealed class ViewTestFramework : XunitTestFramework
    {
        public ViewTestFramework(IMessageSink messageSink)
            : base(messageSink)
        {
            ViewTestPaths.RedirectDefaultProfilesPath();
        }
    }
}
