// Features/SettingsWindowChrome.cs — применение настроек к оформлению окна фичи
// «настройки игры»: размеры игровой площади (PlayArea.Layout, T109lf) и полный экран
// (specs/player/fullscreen.md). Вынесено из Features/SettingsFeature.cs слово
// в слово (T111f8sl8, правило о размерах файлов): изолированная часть логики без
// состояния, члены окна читаются и пишутся через ISettingsHost в момент вызова —
// как их читала SettingsFeature. Публичные методы SettingsFeature остались обёртками.
// T112s-c8 (правило 9 шаблона): размер обёртки читается двумя double, площадка задаётся
// операцией SetPlayAreaSize (ширина, высота, отступы четырьмя double) — типов окна
// (Grid, Thickness) в сигнатурах поверхности нет.
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>Применение настроек к оформлению окна (T111f8sl8): размеры игровой площади
    /// и полный экран. Состояния нет: окно подаётся поверхностями ISettingsHost и
    /// IPlayAreaView (T112s-c8a), члены окна читаются в момент вызова — поведение прежнее.</summary>
    internal sealed class SettingsWindowChrome
    {
        private readonly ISettingsHost host;
        private readonly IPlayAreaView playArea; // площадка окна: владелец — HudShellView (T112s-c8a)

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение в момент
        // вызова через поверхность, имена сохранены — перенесённые тела не менялись
        private double playAreaHostWidth => playArea.PlayAreaHostWidth;
        private double playAreaHostHeight => playArea.PlayAreaHostHeight;
        private double normalMaxWidth => host.NormalMaxWidth;
        private double normalMaxHeight => host.NormalMaxHeight;
        private double MaxWidth { set => host.MaxWidth = value; }
        private double MaxHeight { set => host.MaxHeight = value; }
        private System.Windows.WindowStyle WindowStyle { set => host.WindowStyle = value; }
        private System.Windows.ResizeMode ResizeMode { set => host.ResizeMode = value; }
        private System.Windows.WindowState WindowState { set => host.WindowState = value; }

        /// <summary>Конструктор запоминает host и площадь: члены окна читаются и пишутся
        /// в момент вызова, как это делала SettingsFeature.</summary>
        internal SettingsWindowChrome(ISettingsHost host, IPlayAreaView playArea)
        {
            this.host = host;
            this.playArea = playArea;
        }

        /// <summary>Размеры игровой площади в окне (T109lf): считает PlayArea.
        /// Окно не уже 1,65 к 1 — площадь равна окну; окно уже — площадь ниже и по центру
        /// по вертикали, сверху и снизу полосы цвета фона окна (фон окна и так заливает).
        /// Значения те же, порядок эффектов прежний: ширина, высота, отступ (T112s-c8).</summary>
        internal void ApplyPlayArea()
        {
            var (width, height, top) = PlayArea.Layout(playAreaHostWidth, playAreaHostHeight);
            playArea.SetPlayAreaSize(width, height, 0, top, 0, 0);
        }

        /// <summary>
        /// Полный экран (specs/player/fullscreen.md, контракт): при истине окно без стиля,
        /// без изменения размера, развёрнутое на максимум — закрывает экран целиком; при лжи —
        /// обычное окно: рамка и заголовок, прежние MaxWidth и MaxHeight из конструктора (S2).
        /// </summary>
        internal void ApplyFullScreen(bool on)
        {
            if (on)
            {
                MaxWidth = double.PositiveInfinity;
                MaxHeight = double.PositiveInfinity;
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
            }
            else
            {
                MaxWidth = normalMaxWidth;
                MaxHeight = normalMaxHeight;
                WindowStyle = WindowStyle.SingleBorderWindow;
                ResizeMode = ResizeMode.CanResize;
                WindowState = WindowState.Normal;
            }
        }
    }
}
