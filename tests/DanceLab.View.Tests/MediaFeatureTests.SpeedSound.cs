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
        /// <summary>Факт 6: игровая ступень скорости (T106b) — совпадение со SpeedSteps (0,5/1/1,5/2),
        /// ступень 1 и внеступенчатая скорость — null.</summary>
        [Fact]
        public void SpeedSoundStep_MatchesSpeedStepsOnly()
        {
            Run((feature, _, host, _) =>
            {
                host.SpeedFactorValue = 1.5;
                Assert.Equal(1.5, feature.SpeedSoundStep());
                host.SpeedFactorValue = 1.0;
                Assert.Null(feature.SpeedSoundStep());
                host.SpeedFactorValue = 0.9;
                Assert.Null(feature.SpeedSoundStep());
            });
        }

        /// <summary>Факт 7: каталог ступени (T106b) — без хвостового нуля, инвариантно к культуре.</summary>
        [Fact]
        public void SpeedStepDir_FormatsStep()
        {
            Run((_, _, _, _) =>
            {
                Assert.Equal("0.5", MediaFeature.SpeedStepDir(0.5));
                Assert.Equal("1.5", MediaFeature.SpeedStepDir(1.5));
                Assert.Equal("2", MediaFeature.SpeedStepDir(2));
            });
        }

        /// <summary>Факт 8: имя файла вариантов (T106b) — из файла музыки или токен mXXN из имени записи.</summary>
        [Fact]
        public void SpeedSoundName_FromMusicFileOrSeq()
        {
            Run((feature, _, host, _) =>
            {
                host.CurrentMusicFileValue = Path.Combine(root, "mLO1.wav");
                Assert.Equal("mLO1", feature.SpeedSoundName());
                host.CurrentMusicFileValue = null;
                host.OptsValue = Options.Parse(Array.Empty<string>()); // Seq по умолчанию: ..._mLO5_ch02
                Assert.Equal("mLO5", feature.SpeedSoundName());
            });
        }

        /// <summary>Факт 9: подпись звука в отладочной полосе (S10) — три состояния.</summary>
        [Fact]
        public void UpdateSoundStatusLine_SwitchesCaption()
        {
            Run((feature, _, host, _) =>
            {
                host.SpeedSoundFile = "x.wav";
                feature.UpdateSoundStatusLine();
                Assert.Contains("подготовленный файл", host.SoundValueValue.Text);
                host.SpeedSoundFile = null;
                host.SpeedFactorValue = 1.5;
                feature.UpdateSoundStatusLine();
                Assert.Equal("Звук носителя, тон изменён", host.SoundValueValue.Text);
                host.SpeedFactorValue = 1.0;
                feature.UpdateSoundStatusLine();
                Assert.Equal(string.Empty, host.SoundValueValue.Text);
            });
        }

        /// <summary>Факт 14: снятие подготовленного звука (S10, S12) идемпотентно: без активного
        /// звука состояние остаётся сброшенным.</summary>
        [Fact]
        public void RemoveSpeedSound_WithoutActiveSound_IsNoop()
        {
            Run((feature, _, host, _) =>
            {
                feature.RemoveSpeedSound();
                Assert.Null(host.SpeedSoundFile);
                Assert.Equal(1.0, host.SpeedSoundStep);
                Assert.False(host.SpeedSoundOpened);
                Assert.Null(host.SpeedSoundPendingSource);
            });
        }
    }
}
