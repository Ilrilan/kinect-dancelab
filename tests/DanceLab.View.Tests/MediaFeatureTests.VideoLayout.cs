// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/architecture.md,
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
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича «носители» без окна (T111f5b): поведение показа, скорости и поиска музыки;
    /// состояние — в заглушке окна.</summary>
    public partial class MediaFeatureTests : IDisposable
    {
        private readonly string root;

        public MediaFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "media-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        // Поверхности чужих фич этой попытки (правило 9, T111f5b3-2): без WPF — создаются вне STA.
        private StubMediaCard Card = null!;
        private StubMediaHistory History = null!;
        private StubMediaLogin Login = null!;

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<MediaFeature, StubMediaView, StubMediaHost, StubMediaAttempt> body, bool videoOk = false, int viewCount = 1,
            string? filesRoot = null)
        {
            Card = new StubMediaCard();
            History = new StubMediaHistory(root);
            Login = new StubMediaLogin();
            StaRunner.Run(() =>
            {
                var view = new StubMediaView();
                var host = new StubMediaHost(root);
                host.SetupWpf();
                History.Own(host); // дозапись показа идёт в список памяти окна-заглушки (T112s-c5)
                var attempt = new StubMediaAttempt(host);
                // хранилище поиска файлов строит окно-аналог и передаёт фиче (T112s-c6c);
                // filesRoot задаёт чужой корень для факта работы с переданным хранилищем
                var files = new MediaFiles(filesRoot == null ? host : new StubMediaHost(filesRoot));
                var feature = new MediaFeature(host, view, host.MediaValue, host.SecondScene, host.SoundValueValue, () => attempt, () => Card, () => History, () => Login, files);
                host.VideoOkValue = videoOk;
                host.ViewCountValue = viewCount;
                body(feature, view, host, attempt);
            });
        }

        /// <summary>Факт 1: раскладка с видео (T96) — видео в колонке 0, призрак в 1, обе панели видимы.</summary>
        [Fact]
        public void ApplyVideoLayout_WithVideo_PlacesVideoAndGhost()
        {
            Run((feature, _, host, _) =>
            {
                feature.ApplyVideoLayout();
                Assert.Equal(0, host.SecondScene.LastVideoPanelColumn); // панель видео в колонке 0 операцией вида (T112s-c6f)
                Assert.Equal(1, host.SecondScene.LastVideoPanelColumnSpan);
                Assert.True(host.SecondScene.LastShowVideoPanel); // панель видео видима операцией вида (T112s-c6f)
                Assert.Equal(1, host.SecondScene.LastGhostPanelColumn); // панель сцены в колонке 1 операцией вида (T112s-c6e)
                Assert.Equal(1, host.SecondScene.LastGhostPanelColumnSpan);
                Assert.True(host.SecondScene.LastShowGhostPanel); // панель сцены видима операцией вида (T112s-c6e)
                Assert.False(host.SecondScene.LastShowSecondViewPanel); // viewCount = 1 (S136)
            }, videoOk: true);
        }

        /// <summary>Факт 2: раскладка без видео (T96) — призрак занимает обе колонки views, панель видео скрыта;
        /// при двух ракурсах панель второго вида видима (S136).</summary>
        [Fact]
        public void ApplyVideoLayout_WithoutVideo_GhostTakesViews_TwoViewsShowsSecondPanel()
        {
            Run((feature, _, host, _) =>
            {
                feature.ApplyVideoLayout();
                Assert.Equal(0, host.SecondScene.LastGhostPanelColumn); // призрак занимает обе колонки операцией вида (T112s-c6e)
                Assert.Equal(2, host.SecondScene.LastGhostPanelColumnSpan);
                Assert.Equal(0, host.SecondScene.LastVideoPanelColumn); // панель видео операцией вида (T112s-c6f)
                Assert.Equal(1, host.SecondScene.LastVideoPanelColumnSpan);
                Assert.False(host.SecondScene.LastShowVideoPanel); // панель видео скрыта операцией вида (T112s-c6f)
                Assert.True(host.SecondScene.LastShowGhostPanel);
                Assert.True(host.SecondScene.LastShowSecondViewPanel); // два ракурса, панель второго вида видима (S136)
            }, viewCount: 2);
        }

        /// <summary>Факт 3 (T112s-c6c): фича ищет файлы переданным ей хранилищем. Хранилище
        /// построено от чужого корня и музыка лежит только там: путь нашёлся — работает с
        /// переданным; своей сборки хранилища в фиче больше нет, потеря передачи упала бы
        /// как NRE или null.</summary>
        [Fact]
        public void FindMusic_UsesFilesPassedFromWindow()
        {
            var filesRoot = Path.Combine(Path.GetTempPath(), "media-feature-files-" + Guid.NewGuid().ToString("N"));
            var music = Path.Combine(filesRoot, "data", "aist", "audio", "wav", "mXX1.wav");
            Directory.CreateDirectory(Path.GetDirectoryName(music)!);
            File.WriteAllText(music, "wav");
            try
            {
                Run((feature, _, _, _) =>
                {
                    Assert.Equal(music, feature.FindMusic("mXX1_hogehoge"));
                    Assert.Null(feature.FindMusic("hogehoge")); // токена в имени нет — null
                }, filesRoot: filesRoot);
            }
            finally
            {
                try { Directory.Delete(filesRoot, recursive: true); } catch (Exception) { } // занятый файл не роняет тесты
            }
        }
    }
}
