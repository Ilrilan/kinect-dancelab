// T111f8sl34: плашка последней голосовой фразы на паузе — подвид вида GameChrome
// (specs/player/trial.md, задача T111f8 «Размеры файлов», шаг третий;
// specs/player/trial-voice-menu.md, S88, T82). Построение и показ — здесь;
// место в оверлее (под таблеткой «Пауза») ведёт вид.

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Плашка последней голосовой фразы на паузе (S88, T82): пластина под
    /// таблеткой «Пауза» с приглушённым текстом фразы; пустая строка или null — скрыта.
    /// Клики сквозь неё не нужны.</summary>
    internal sealed class VoicePhrasePill
    {
        private TextBlock _text = null!;

        private Border _pill = null!;

        /// <summary>Построение: пластина по центру сверху, отступ 60 от верха, скрыта.</summary>
        public VoicePhrasePill()
        {
            _text = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
            _pill = GameStyle.MakePlate();
            _pill.Padding = new Thickness(12, 4, 12, 4);
            _pill.HorizontalAlignment = HorizontalAlignment.Center;
            _pill.VerticalAlignment = VerticalAlignment.Top;
            _pill.Margin = new Thickness(0, 60, 0, 0);
            _pill.IsHitTestVisible = false;
            _pill.Child = _text;
            _pill.Visibility = Visibility.Collapsed;
        }

        /// <summary>Корень плашки — элемент слоя оверлея.</summary>
        public FrameworkElement Root => _pill;

        /// <summary>Последняя голосовая фраза на паузе (S88, T82): пусто или null — пластина скрыта.</summary>
        public void ShowPhrase(string? phrase)
        {
            _text.Text = phrase ?? string.Empty;
            _pill.Visibility = phrase != null && phrase.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
