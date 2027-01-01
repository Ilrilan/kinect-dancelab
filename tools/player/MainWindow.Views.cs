// MainWindow.Views.cs — ракурсы: кольцо камер, второй ракурс, внешний вид.
// Члены области переехали в Features/ViewsFeature.cs (T111f5b, specs/player/architecture.md,
// шаблон выноса фичи, принципы 6 и 11). Здесь остались ленивое создание фичи (конструктор окна
// не правится), пересылки методов для чужих областей окна и проверок (Regression/, Shots/)
// и явная реализация IViewsHost.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, IViewsHost, ISecondSceneView
    {
        private ViewsFeature? _viewsFeature;

        /// <summary>Фича области ракурсов и второго вида (T111f5b): создаётся лениво при первом
        /// обращении — конструктор окна не знает о фиче (шаблон выноса фичи, п. 4). Вид второго
        /// вида окно передаёт фиче в конструкторе (правило 9, T112s-c6b), элементы кольца и
        /// призрак — хрому один раз в конструкторе окна (T112s-c8a, ревью).</summary>
        internal ViewsFeature viewsFeature => _viewsFeature ??= new ViewsFeature(this, this, game, preGame, // internal: читатели напрямую (T111f8mw7)
            () => recordCard, () => attemptFeature, () => mediaFeature);

        // --- Пересылки: методы области зовут другие области окна и проверки; вызывающий
        // код в чужих файлах не менялся (шаблон выноса фичи, п. 5) ---
        private void UpdateSecondView() => viewsFeature.UpdateSecondView();
        internal void SetViewCount(int count) => viewsFeature.SetViewCount(count);
        internal void SetViewsCount(int count) => viewsFeature.SetViewsCount(count); // internal: Regression/UiPauseVoiceViewsRegression.cs (T111f8sr)
        internal void PickSecondView(int number) => viewsFeature.PickSecondView(number); // internal: WindowFlowActions (T111f8in3)
        internal void SwitchAngle(string cam) => viewsFeature.SwitchAngle(cam); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
        internal bool AngleAvailable(string cam) => viewsFeature.AngleAvailable(cam); // internal: WindowFlowActions (T111f8in3)
        private void PickCardView(int number) => viewsFeature.PickCardView(number);
        internal void OnZoomChanged(double value) => viewsFeature.OnZoomChanged(value); // вход обоих ползков кадра и стартовое значение, WindowChromeSetup и WindowViewParts (T111f12d)
        internal void UpdateCardViewCamera() => viewsFeature.UpdateCardViewCamera(); // internal: InputWindowHost (T111f8in4)
        internal string AngleButtonLabel(string cam) => viewsFeature.AngleButtonLabel(cam); // internal: InputWindowHost (T111f8in4)
        internal void VoiceViewAngle(int number) => viewsFeature.VoiceViewAngle(number); // internal: MainWindow.Flow.Record.cs (T111f11b)

        // --- IViewsHost: окно отдаёт фиче общее состояние и члены вне области; явная
        // реализация — поля окна остаются закрытыми ---
        void IViewsHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);

        void IViewsHost.ShowZoom(double value, string text)
        {
            debugPanel.ZoomSlider.Value = value;
            debugPanel.ZoomValue.Text = text;
        }

        void IViewsHost.ShowSecondSceneLayers() => ShowSecondSceneLayers(); // правило окна слоёв (S137, T109ze-a7, T112a8-a)

        ICarrierView IViewsHost.Media => carrierView; // обёртки носителей (T112s-c6d)
        ICarrierView IViewsHost.Media2 => carrierView2;
        bool IViewsHost.VideoOk => carrierState.VideoOk;
        bool IViewsHost.MediaOk => carrierState.MediaOk;
        bool IViewsHost.Paused => paused;
        bool IViewsHost.MusicEnded => carrierState.MusicEnded;
        bool IViewsHost.SwitchingCamera { get => carrierState.SwitchingCamera; set => carrierState.SwitchingCamera = value; }
        bool IViewsHost.PendingResume { get => carrierState.PendingResume; set => carrierState.PendingResume = value; }
        TimeSpan? IViewsHost.PendingRestore { get => carrierState.PendingRestore; set => carrierState.PendingRestore = value; }
        DateTime IViewsHost.RestartClockGuardUtc { get => restartState.ClockGuardUtc; set => restartState.ClockGuardUtc = value; }
        string? IViewsHost.ViewCamera { get => viewCamera; set => viewCamera = value; }
        string? IViewsHost.CurrentVideoFile { get => carrierState.CurrentVideoFile; set => carrierState.CurrentVideoFile = value; }
        string? IViewsHost.CurrentVideoFile2 { get => carrierState.CurrentVideoFile2; set => carrierState.CurrentVideoFile2 = value; }
        bool IViewsHost.Media2Ok { get => carrierState.Media2Ok; set => carrierState.Media2Ok = value; }
        int IViewsHost.SecondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string IViewsHost.CardSeq => cardSeq;
        string IViewsHost.AppearancePath => settingsState.AppearancePath;
        List<RecordEntry> IViewsHost.Catalog => catalog;
        UiMode IViewsHost.UiMode => settingsState.UiMode;

        // --- ISecondSceneView: вид второго вида (T112s-c6b) — тот же код, что стоял в правых
        // частях пересылающих свойств IViewsHost; поведение продукта не меняется ---
        bool ISecondSceneView.SecondViewVisible => secondViewPanel.Visibility == Visibility.Visible;
        bool ISecondSceneView.ViewsVisible => views.Visibility == Visibility.Visible;
        bool ISecondSceneView.DuoViewsVisible => duoScreen.DuoViews.Visibility == Visibility.Visible;
        bool ISecondSceneView.SecondGhostVisible { set => secondGhost.Visibility = value ? Visibility.Visible : Visibility.Collapsed; }
        string ISecondSceneView.SecondViewLabelText { set => secondViewLabel.Text = value; }
        double ISecondSceneView.SecondGhostHeight { set => secondGhost.Height = value; }
        void ISecondSceneView.SetSecondViewSize(double width, double height)
        {
            secondViewPanel.Width = width;
            secondViewPanel.Height = height;
        }

        bool ISecondSceneView.SecondViewInDuoCenter => secondViewPanel.Parent == duoCenter;
        double ISecondSceneView.DuoCenterHeight => duoCenter.ActualHeight;
        double ISecondSceneView.GhostAreaWidth => ghostPanel.ActualWidth;
        double ISecondSceneView.GhostAreaHeight => ghostPanel.ActualHeight;
        IReadOnlyList<IGhostCanvasView> ISecondSceneView.SecondSceneLayers => secondSceneCanvases; // те же холсты списком окна (T112a3), GhostCanvas реализует IGhostCanvasView (T112s-c7)
        void ISecondSceneView.ShowSecondGhost(bool visible) => secondGhost.Visibility = visible ? Visibility.Visible : Visibility.Collapsed; // тот же элемент (T112s-c6e)
        void ISecondSceneView.SetGhostPanelColumn(int column, int columnSpan)
        {
            Grid.SetColumn(ghostPanel, column);
            Grid.SetColumnSpan(ghostPanel, columnSpan);
        }

        void ISecondSceneView.ShowGhostPanel(bool visible) => ghostPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        void ISecondSceneView.ShowSecondViewPanel(bool visible) => secondViewPanel.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
    }
}
