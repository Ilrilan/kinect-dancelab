// Features/ISecondSceneView.cs — узкая поверхность вида второго вида (T112s-c6b, критик D
// второго круга, находка 1; правило 9 шаблона выноса, specs/player/architecture.md:265;
// приём T111f5e): SecondViewController не знает элементов окна — показ второй сцены,
// надпись и раскладка идут данными (bool, double, string), слои — узкие поверхности
// холстов IGhostCanvasView. Реализует окно явной реализацией интерфейса: прежние члены —
// в MainWindow.Views.cs тем же кодом, что стоял в правых частях пересылающих свойств
// IViewsHost; операции панели видео (T112s-c6f) — в MainWindow.Media.cs:80-86; носители
// (Media, Media2) остаются на IViewsHost за ICarrierView (T112s-c6d).

using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Вид второго вида (S131, S136, S137): панель окна второго вида, призрак
    /// эталона, надпись «Ракурс N» и холсты второй сцены. Каждый член — то же чтение или
    /// то же присваивание того же элемента окна, что было у SecondViewController напрямую;
    /// поведение продукта не меняется.</summary>
    internal interface ISecondSceneView
    {
        /// <summary>Панель второго вида видима (secondViewPanel.Visibility == Visible).</summary>
        bool SecondViewVisible { get; }

        /// <summary>Вид игрового экрана виден (views.Visibility == Visible).</summary>
        bool ViewsVisible { get; }

        /// <summary>Duo-вид игрового экрана виден (duoViews.Visibility == Visible).</summary>
        bool DuoViewsVisible { get; }

        /// <summary>Показ или сворачивание призрака эталона второй сцены
        /// (secondGhost.Visibility: true — Visible, false — Collapsed).</summary>
        bool SecondGhostVisible { set; }

        /// <summary>Текст надписи второго вида (secondViewLabel.Text).</summary>
        string SecondViewLabelText { set; }

        /// <summary>Высота призрака эталона второй сцены (secondGhost.Height).</summary>
        double SecondGhostHeight { set; }

        /// <summary>Размер панели второго вида: ширину и высоту контроллер ставит вместе
        /// (secondViewPanel.Width и Height, S131).</summary>
        void SetSecondViewSize(double width, double height);

        /// <summary>Панель второго вида прицеплена к центральной колонке парной игры
        /// (secondViewPanel.Parent == duoCenter).</summary>
        bool SecondViewInDuoCenter { get; }

        /// <summary>Фактическая высота центральной колонки парной игры
        /// (duoCenter.ActualHeight).</summary>
        double DuoCenterHeight { get; }

        /// <summary>Фактическая ширина панели сцены (ghostPanel.ActualWidth).</summary>
        double GhostAreaWidth { get; }

        /// <summary>Фактическая высота панели сцены (ghostPanel.ActualHeight).</summary>
        double GhostAreaHeight { get; }

        /// <summary>Холсты второй сцены (T112a3), порядок прежний: призрак эталона, слой
        /// левого игрока, слой правого игрока; узкие поверхности над теми же холстами
        /// (GhostCanvas реализует IGhostCanvasView, T112s-c7).</summary>
        IReadOnlyList<IGhostCanvasView> SecondSceneLayers { get; }

        /// <summary>Колонка и протяжение панели сцены в сетке views
        /// (Grid.SetColumn и Grid.SetColumnSpan, T96).</summary>
        void SetGhostPanelColumn(int column, int columnSpan); // T112s-c6e

        /// <summary>Панель сцены видима (ghostPanel.Visibility: true — Visible, false — Collapsed).</summary>
        void ShowGhostPanel(bool visible); // T112s-c6e

        /// <summary>Колонка и протяжение панели видео в сетке views (Grid.SetColumn и
        /// Grid.SetColumnSpan, T96): элемент остаётся у окна (правило 9 шаблона, T112s-c6f).</summary>
        void SetVideoPanelColumn(int column, int columnSpan); // T112s-c6f

        /// <summary>Панель видео видима (videoPanel.Visibility: true — Visible, false — Collapsed,
        /// T96): элемент остаётся у окна (правило 9 шаблона, T112s-c6f).</summary>
        void ShowVideoPanel(bool visible); // T112s-c6f

        /// <summary>Панель второго вида видима (secondViewPanel.Visibility: true — Visible,
        /// false — Collapsed, S136).</summary>
        void ShowSecondViewPanel(bool visible); // T112s-c6e
    }
}
