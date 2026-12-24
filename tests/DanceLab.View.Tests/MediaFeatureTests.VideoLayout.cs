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
        private void Run(Action<MediaFeature, StubMediaView, StubMediaHost, StubMediaAttempt> body, bool videoOk = false, int viewCount = 1)
        {
            Card = new StubMediaCard();
            History = new StubMediaHistory(root);
            Login = new StubMediaLogin();
            StaRunner.Run(() =>
            {
                var view = new StubMediaView();
                var host = new StubMediaHost(root);
                host.SetupWpf();
                var attempt = new StubMediaAttempt(host);
                var feature = new MediaFeature(host, view, host.MediaValue, host.SoundValueValue, () => attempt, () => Card, () => History, () => Login);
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
                Assert.Equal(0, Grid.GetColumn(host.VideoPanel));
                Assert.Equal(1, Grid.GetColumn(host.GhostPanel));
                Assert.Equal(Visibility.Visible, host.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.GhostPanel.Visibility);
                Assert.Equal(Visibility.Collapsed, host.SecondViewPanel.Visibility); // viewCount = 1 (S136)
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
                Assert.Equal(0, Grid.GetColumn(host.GhostPanel));
                Assert.Equal(2, Grid.GetColumnSpan(host.GhostPanel));
                Assert.Equal(Visibility.Collapsed, host.VideoPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.GhostPanel.Visibility);
                Assert.Equal(Visibility.Visible, host.SecondViewPanel.Visibility);
            }, viewCount: 2);
        }
    }
}
