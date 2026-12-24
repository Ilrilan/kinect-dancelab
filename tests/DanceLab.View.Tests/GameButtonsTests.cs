// T111f8sd5: безоконные проверки фабрик кнопок GameButtons (вынесены из GameStyle,
// specs/player/trial-architecture.md, «Размеры файлов»). Поток STA (StaRunner),
// окно не создаётся.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фабрики кнопок GameButtons (T111f8sd5): размеры и глиф круглой кнопки,
    /// метки и высота главной и вторичной, размер сегментной, выделение сегмента,
    /// триггеры шаблона и делегирование одноимённых членов GameStyle.</summary>
    public class GameButtonsTests
    {
        /// <summary>(а) Круглая кнопка: размер 48 по умолчанию, глиф TextBlock лежит и в Content,
        /// и в Tag, кегль глифа 0.42 размера, курсор — рука; шаблон несёт hover/pressed/disabled.</summary>
        [Fact]
        public void MakeRoundButton_BuildsGlyphButton()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakeRoundButton("+");
                Assert.Equal(48.0, button.Width);
                Assert.Equal(48.0, button.Height);
                var glyph = Assert.IsType<TextBlock>(button.Content);
                Assert.Equal("+", glyph.Text);
                Assert.Equal(48.0 * 0.42, glyph.FontSize);
                Assert.Same(glyph, button.Tag);
                Assert.Same(Cursors.Hand, button.Cursor);
                Assert.Equal(3, button.Template.Triggers.Count);
            });
        }

        /// <summary>(б) Круглая кнопка с явным размером 64: ширина, высота и кегль глифа по нему.</summary>
        [Fact]
        public void MakeRoundButton_UsesExplicitSize()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakeRoundButton("-", 64.0);
                Assert.Equal(64.0, button.Width);
                Assert.Equal(64.0, button.Height);
                Assert.Equal(64.0 * 0.42, ((TextBlock)button.Content).FontSize);
            });
        }

        /// <summary>(в) Главная кнопка: высота 44 и переданная ширина, метка 18 SemiBold с текстом;
        /// шаблон несёт hover/pressed/disabled.</summary>
        [Fact]
        public void MakePrimaryButton_LabelAndSize()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakePrimaryButton("Старт", 160.0);
                Assert.Equal(160.0, button.Width);
                Assert.Equal(44.0, button.Height);
                var label = Assert.IsType<TextBlock>(button.Content);
                Assert.Equal("Старт", label.Text);
                Assert.Equal(18.0, label.FontSize);
                Assert.Equal(FontWeights.SemiBold, label.FontWeight);
                Assert.Equal(3, button.Template.Triggers.Count);
            });
        }

        /// <summary>(г) Вторичная кнопка: высота 44 и переданная ширина, метка 18 SemiBold;
        /// шаблон несёт hover/pressed/disabled.</summary>
        [Fact]
        public void MakeSecondaryButton_LabelAndSize()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakeSecondaryButton("К трекам", 120.0);
                Assert.Equal(120.0, button.Width);
                Assert.Equal(44.0, button.Height);
                var label = Assert.IsType<TextBlock>(button.Content);
                Assert.Equal("К трекам", label.Text);
                Assert.Equal(FontWeights.SemiBold, label.FontWeight);
                Assert.Equal(3, button.Template.Triggers.Count);
            });
        }

        /// <summary>(д) Сегментная кнопка: 44 на 32, кегль 13, шаблон без триггеров — фон ведёт
        /// привязка TemplateBinding и выделение SetSegmentSelected.</summary>
        [Fact]
        public void MakeSegmentButton_SizeAndPlainTemplate()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakeSegmentButton("1x");
                Assert.Equal(44.0, button.Width);
                Assert.Equal(32.0, button.Height);
                Assert.Equal(13.0, ((TextBlock)button.Content).FontSize);
                Assert.Empty(button.Template.Triggers);
            });
        }

        /// <summary>(е) Выделение сегмента: SetSegmentSelected(true) красит фон акцентом и текст
        /// тёмным акцентным, (false) возвращает фон трека и обычный текст; одноимённые члены
        /// GameStyle ведут к тем же фабрикам.</summary>
        [Fact]
        public void SetSegmentSelected_TogglesColors_GameStyleDelegates()
        {
            StaRunner.Run(() =>
            {
                var button = GameButtons.MakeSegmentButton("1x");
                GameButtons.SetSegmentSelected(button, true);
                Assert.Equal(GameStyle.AccentColor, ((SolidColorBrush)button.Background).Color);
                Assert.Equal(GameStyle.AccentTextColor, ((SolidColorBrush)((TextBlock)button.Content).Foreground).Color);
                GameButtons.SetSegmentSelected(button, false);
                Assert.Equal(GameStyle.TrackColor, ((SolidColorBrush)button.Background).Color);
                Assert.Equal(GameStyle.TextColor, ((SolidColorBrush)((TextBlock)button.Content).Foreground).Color);

                var viaFacade = GameStyle.MakeSegmentButton("2x");
                Assert.Equal(44.0, viaFacade.Width);
                Assert.Equal(48.0, GameStyle.MakeRoundButton("+").Width);
                Assert.Equal(44.0, GameStyle.MakePrimaryButton("Старт", 100.0).Height);
                Assert.Equal(44.0, GameStyle.MakeSecondaryButton("К трекам", 100.0).Height);
            });
        }
    }
}
