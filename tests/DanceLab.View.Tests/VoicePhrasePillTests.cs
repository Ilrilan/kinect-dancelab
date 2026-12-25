// T111f8sl34: безоконные проверки подвида плашки голосовой фразы на паузе
// (specs/player/trial.md, specs/player/trial-voice-menu.md, S88, T82): пластина под
// таблеткой «Пауза» с приглушённым текстом, по умолчанию скрыта; пустая строка или null —
// скрыта. Поток STA (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид плашки голосовой фразы (T111f8sl34): построение и показ.</summary>
    public class VoicePhrasePillTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<VoicePhrasePill> body)
        {
            StaRunner.Run(() => body(new VoicePhrasePill()));
        }

        /// <summary>(а) Построение: пластина скрыта, не ловит клики, текст пуст.</summary>
        [Fact]
        public void Build_GivesCollapsedPlateWithoutHitTest()
        {
            Run(pill =>
            {
                var plate = (Border)pill.Root;
                Assert.Equal(Visibility.Collapsed, plate.Visibility);
                Assert.False(plate.IsHitTestVisible);
                Assert.Equal(string.Empty, ((TextBlock)plate.Child).Text);
            });
        }

        /// <summary>(б) Положение: по центру сверху, отступ 60 от верха оверлея.</summary>
        [Fact]
        public void Root_IsTopCenteredWithOffset()
        {
            Run(pill =>
            {
                var plate = (Border)pill.Root;
                Assert.Equal(VerticalAlignment.Top, plate.VerticalAlignment);
                Assert.Equal(HorizontalAlignment.Center, plate.HorizontalAlignment);
                Assert.Equal(new Thickness(0, 60, 0, 0), plate.Margin);
            });
        }

        /// <summary>(в) Фраза показывается: пластина видна, текст фразы на месте (S88).</summary>
        [Fact]
        public void ShowPhrase_ShowsText()
        {
            Run(pill =>
            {
                pill.ShowPhrase("шаг вправо");
                var plate = (Border)pill.Root;
                Assert.Equal(Visibility.Visible, plate.Visibility);
                Assert.Equal("шаг вправо", ((TextBlock)plate.Child).Text);
            });
        }

        /// <summary>(г) Пустая строка прячет пластину (S88, T82).</summary>
        [Fact]
        public void ShowPhrase_EmptyString_Hides()
        {
            Run(pill =>
            {
                pill.ShowPhrase("шаг вправо");
                pill.ShowPhrase(string.Empty);
                Assert.Equal(Visibility.Collapsed, ((Border)pill.Root).Visibility);
            });
        }

        /// <summary>(д) Null прячет пластину и очищает текст.</summary>
        [Fact]
        public void ShowPhrase_Null_HidesAndClearsText()
        {
            Run(pill =>
            {
                pill.ShowPhrase("шаг вправо");
                pill.ShowPhrase(null);
                var plate = (Border)pill.Root;
                Assert.Equal(Visibility.Collapsed, plate.Visibility);
                Assert.Equal(string.Empty, ((TextBlock)plate.Child).Text);
            });
        }
    }
}
