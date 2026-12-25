// T111f8sl24: надпись «Показ» игрового HUD — подвид GameChrome (S106,
// trial-dance-flow.md, T109o2): таблетка на месте таблетки «Пауза» — в режиме показа
// паузы нет; показывает и прячет вид (SetPreview).
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Надпись «Показ» (S106, T109o2) — подвид GameChrome (T111f8sl24).</summary>
    internal sealed class PreviewPillView
    {
        private readonly Border _pill = null!;

        public PreviewPillView()
        {
            // Надпись «Показ» (S106, trial-dance-flow.md, T109o2): таблетка на месте таблетки
            // «Пауза» — в режиме показа паузы нет (поза остановки не ставит паузу, а останавливает
            // показ); показывается только в режиме показа (SetPreview)
            _pill = GameStyle.MakePlate();
            _pill.Padding = new Thickness(16, 6, 16, 6);
            _pill.HorizontalAlignment = HorizontalAlignment.Center;
            _pill.VerticalAlignment = VerticalAlignment.Top;
            _pill.Margin = new Thickness(0, 12, 0, 0);
            _pill.IsHitTestVisible = false;
            _pill.Child = GameStyle.MakeText("Показ", 16, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _pill.Visibility = Visibility.Collapsed;
        }

        /// <summary>Надпись «Показ» — элемент слоя Overlay.</summary>
        public FrameworkElement Root => _pill;

        /// <summary>Показать или спрятать надпись режима показа.</summary>
        public void SetVisible(bool on)
        {
            _pill.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
