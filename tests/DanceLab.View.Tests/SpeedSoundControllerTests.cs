// T111f8sd8: безоконная проверка сущности «подготовленный звук скорости» (SpeedSoundController),
// вынесенной из MediaFeature по правилу размеров владельца. Заглушки поверхностей — те же, что у
// MediaFeatureTests; сущность создаётся и вызывается в одном STA-потоке StaRunner (владение WPF),
// окно не создаётся, настоящие носители видео и файлы вариантов не открываются: методы
// ApplySpeedSound и TrackSpeedSound требуют конвейера носителя и без окна не проверяются.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сущность подготовленного звука скорости без окна (T111f8sd8): игровая ступень,
    /// каталог ступени, имя файла вариантов, подпись звука, идемпотентное снятие.</summary>
    public class SpeedSoundControllerTests
    {
        /// <summary>Сущность с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private static void Run(Action<SpeedSoundController, StubMediaHost> body)
        {
            StaRunner.Run(() =>
            {
                var host = new StubMediaHost(Path.GetTempPath());
                host.SetupWpf();
                var attempt = new StubMediaAttempt(host);
                var speed = new SpeedSoundController(host, host.MediaValue, host.SoundValueValue, () => attempt);
                body(speed, host);
            });
        }

        /// <summary>Факт 1: игровая ступень скорости (T106b) — совпадение со SpeedSteps
        /// (0,5/1/1,5/2), ступень 1 и внеступенчатая скорость — null.</summary>
        [Fact]
        public void SpeedSoundStep_MatchesSpeedStepsOnly()
        {
            Run((speed, host) =>
            {
                host.SpeedFactorValue = 1.5;
                Assert.Equal(1.5, speed.SpeedSoundStep());
                host.SpeedFactorValue = 1.0;
                Assert.Null(speed.SpeedSoundStep());
                host.SpeedFactorValue = 0.9;
                Assert.Null(speed.SpeedSoundStep());
            });
        }

        /// <summary>Факт 2: каталог ступени (T106b) — без хвостового нуля, инвариантно к культуре.</summary>
        [Fact]
        public void SpeedStepDir_FormatsStep()
        {
            Assert.Equal("0.5", SpeedSoundController.SpeedStepDir(0.5));
            Assert.Equal("1.5", SpeedSoundController.SpeedStepDir(1.5));
            Assert.Equal("2", SpeedSoundController.SpeedStepDir(2));
        }

        /// <summary>Факт 3: имя файла вариантов (T106b, контракт 1) — из файла музыки или токен
        /// mXXN из имени записи.</summary>
        [Fact]
        public void SpeedSoundName_FromMusicFileOrSeq()
        {
            Run((speed, host) =>
            {
                host.CurrentMusicFileValue = Path.Combine(Path.GetTempPath(), "mLO1.wav");
                Assert.Equal("mLO1", speed.SpeedSoundName());
                host.CurrentMusicFileValue = null;
                host.OptsValue = Options.Parse(Array.Empty<string>()); // Seq по умолчанию: ..._mLO5_ch02
                Assert.Equal("mLO5", speed.SpeedSoundName());
            });
        }

        /// <summary>Факт 4: подпись звука в отладочной полосе (S10) — три состояния.</summary>
        [Fact]
        public void UpdateSoundStatusLine_SwitchesCaption()
        {
            Run((speed, host) =>
            {
                host.SpeedSoundFile = "x.wav";
                speed.UpdateSoundStatusLine();
                Assert.Contains("подготовленный файл", host.SoundValueValue.Text);
                host.SpeedSoundFile = null;
                host.SpeedFactorValue = 1.5;
                speed.UpdateSoundStatusLine();
                Assert.Equal("Звук носителя, тон изменён", host.SoundValueValue.Text);
                host.SpeedFactorValue = 1.0;
                speed.UpdateSoundStatusLine();
                Assert.Equal(string.Empty, host.SoundValueValue.Text);
            });
        }

        /// <summary>Факт 5: снятие подготовленного звука (S10, S12) идемпотентно: без активного
        /// звука состояние остаётся сброшенным.</summary>
        [Fact]
        public void RemoveSpeedSound_WithoutActiveSound_IsNoop()
        {
            Run((speed, host) =>
            {
                speed.RemoveSpeedSound();
                Assert.Null(host.SpeedSoundFile);
                Assert.Equal(1.0, host.SpeedSoundStep);
                Assert.False(host.SpeedSoundOpened);
                Assert.Null(host.SpeedSoundPendingSource);
            });
        }
    }
}
