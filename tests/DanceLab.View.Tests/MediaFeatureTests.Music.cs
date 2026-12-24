// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IMediaView и IMediaHost; после вызова метода фичи заглушки записали ожидаемые вызовы
// вида и окна с ожидаемыми аргументами, состояние окна (поля области живут в окне) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами
// (EnsureMusicOpenedAsync, ApplySpeedSound, TrackSpeedSound, Pos, Dur), без окна не проверяются.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MediaFeatureTests : IDisposable
    {
        /// <summary>Факт 10: музыка записи (trial-sound, раздел 1) — файл от корня по токену mXXN;
        /// токена или файла нет — null.</summary>
        [Fact]
        public void FindMusic_ResolvesFromRepoRoot()
        {
            Directory.CreateDirectory(Path.Combine(root, "data", "aist", "audio", "wav"));
            File.WriteAllText(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), "wav");
            Run((feature, _, _, _) =>
            {
                Assert.Equal(Path.Combine(root, "data", "aist", "audio", "wav", "mXX1.wav"), feature.FindMusic("mXX1_hogehoge"));
                Assert.Null(feature.FindMusic("hogehoge"));
                Assert.Null(feature.FindMusic("mYY2_hogehoge"));
            });
        }

        /// <summary>Факт 11: музыка из строки каталога (trial-catalog, раздел 1, токен music=):
        /// путь существующего файла; записи нет в каталоге — null.</summary>
        [Fact]
        public void MusicFromCatalog_ResolvesCatalogEntry()
        {
            File.WriteAllText(Path.Combine(root, "music.wav"), "wav");
            Run((feature, _, host, _) =>
            {
                var entry = new RecordEntry("mZZ3_hogehoge", "ZZ", false, "3", "smpl", music: "music.wav");
                host.CatalogValue = new List<RecordEntry> { entry };
                Assert.Equal(Path.Combine(root, "music.wav"), feature.MusicFromCatalog("mZZ3_hogehoge"));
                Assert.Null(feature.MusicFromCatalog("mQQ4_hogehoge")); // записи нет в каталоге
            });
        }
    }
}
