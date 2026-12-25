// T111f8sl24: таблетка «Пауза» игрового HUD — подвид GameChrome (S54): построение
// таблетки и правило видимости. Соседние элементы вида (отсчёт, карточка результатов,
// меню паузы, экраны ракурсов, ожидание начальной позы) вид передаёт функциями;
// состояние паузы — свойство Paused (T111f8gc1); кнопка «Нет» обновляется видом после подвида.
// Спека: specs/player/player.md, раздел «Игровой экран (S50-S57)».

using System;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>
    /// Таблетка «Пауза» (S54) — подвид GameChrome (T111f8sl24): построение и правило
    /// видимости у подвида; состояние паузы — свойство Paused, ставит его SetPaused вида (T111f8gc1).
    /// </summary>
    internal sealed class PausePillView
    {
        private readonly Border _pill = null!;

        // Соседние элементы вида — читаются правилом Update; состояние паузы — свойство ниже.
        private readonly Func<Visibility> _countdownVisibility;
        private readonly Func<Visibility> _finalCardVisibility;
        private readonly Func<Visibility> _pauseMenuVisibility;
        private readonly Func<bool> _cameraOpen;
        private readonly Func<bool> _viewsOpen;
        private readonly Func<Visibility> _startGateVisibility;

        public PausePillView(Func<Visibility> countdownVisibility,
            Func<Visibility> finalCardVisibility, Func<Visibility> pauseMenuVisibility,
            Func<bool> cameraOpen, Func<bool> viewsOpen, Func<Visibility> startGateVisibility)
        {
            _countdownVisibility = countdownVisibility;
            _finalCardVisibility = finalCardVisibility;
            _pauseMenuVisibility = pauseMenuVisibility;
            _cameraOpen = cameraOpen;
            _viewsOpen = viewsOpen;
            _startGateVisibility = startGateVisibility;

            // Таблетка «Пауза» вверху по центру; клики сквозь неё не нужны.
            _pill = GameStyle.MakePlate();
            _pill.Padding = new Thickness(16, 6, 16, 6);
            _pill.HorizontalAlignment = HorizontalAlignment.Center;
            _pill.VerticalAlignment = VerticalAlignment.Top;
            _pill.Margin = new Thickness(0, 12, 0, 0);
            _pill.IsHitTestVisible = false;
            _pill.Child = GameStyle.MakeText("Пауза", 16, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _pill.Visibility = Visibility.Collapsed;
        }

        /// <summary>Таблетка «Пауза» — элемент слоя Overlay.</summary>
        public FrameworkElement Root => _pill;

        /// <summary>Состояние паузы: ставит SetPaused вида, читает правило Update (S54, T111f8gc1).</summary>
        public bool Paused { get; set; }

        /// <summary>Таблетка «Пауза» (S54): видна только при паузе без отсчёта, без карточки
        /// результатов, без меню паузы — у открытого меню свой заголовок «Пауза» (S103) —, без
        /// экранов ракурсов паузы (S148, T109le: у экрана свой заголовок) и без ожидания
        /// начальной позы: у него своя надпись «Встаньте, как призрак» (S104).</summary>
        public void Update()
        {
            _pill.Visibility = Paused
                && _countdownVisibility() != Visibility.Visible
                && _finalCardVisibility() != Visibility.Visible
                && _pauseMenuVisibility() != Visibility.Visible
                && !_cameraOpen()
                && !_viewsOpen()
                && _startGateVisibility() != Visibility.Visible
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
