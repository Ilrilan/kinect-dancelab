// MainWindow.Views.cs — ракурсы: кольцо камер, второй ракурс, внешний вид.
// Члены области переехали в Features/ViewsFeature.cs (T111f5b, specs/player/trial-architecture.md,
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, IViewsHost
    {
        private ViewsFeature? _viewsFeature;

        /// <summary>Фича области ракурсов и второго вида (T111f5b): создаётся лениво при первом
        /// обращении — конструктор окна не знает о фиче (шаблон выноса фичи, п. 4).</summary>
        private ViewsFeature viewsFeature => _viewsFeature ??= new ViewsFeature(this, game, preGame);

        // --- Пересылки: методы области зовут другие области окна и проверки; вызывающий
        // код в чужих файлах не менялся (шаблон выноса фичи, п. 5) ---
        private void UpdateSecondView() => viewsFeature.UpdateSecondView();
        private void SetViewCount(int count) => viewsFeature.SetViewCount(count);
        private void SetViewsCount(int count) => viewsFeature.SetViewsCount(count);
        private void PickSecondView(int number) => viewsFeature.PickSecondView(number);
        private void SwitchAngle(string cam) => viewsFeature.SwitchAngle(cam);
        private void PickCardView(int number) => viewsFeature.PickCardView(number);
        private void OnZoomChanged() => viewsFeature.OnZoomChanged();
        private void UpdateCardViewCamera() => viewsFeature.UpdateCardViewCamera();
        private string AngleButtonLabel(string cam) => viewsFeature.AngleButtonLabel(cam);
        private void ApplySecondViewSource() => viewsFeature.ApplySecondViewSource();
        private void PopulateAngles(string? videoPath) => viewsFeature.PopulateAngles(videoPath);
        private List<int> CardViewCameras() => viewsFeature.CardViewCameras();
        private static int CameraNumber(string? camera) => ViewsFeature.CameraNumber(camera);
        private void VoiceViewAngle(int number, bool onPause) => viewsFeature.VoiceViewAngle(number, onPause);
        private static double YawRad(string cam) => ViewsFeature.YawRad(cam);

        // --- IViewsHost: окно отдаёт фиче общее состояние и члены вне области; явная
        // реализация — поля окна остаются закрытыми ---
        void IViewsHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        string? IViewsHost.FindVideo(string? fileName) => FindVideo(fileName);
        void IViewsHost.ApplyVideoLayout() => ApplyVideoLayout();
        void IViewsHost.ClosePauseCameraScreens() => ClosePauseCameraScreens();
        void IViewsHost.SetStatus(string text) => SetStatus(text);

        int IViewsHost.ViewCount { get => viewCount; set => viewCount = value; }
        Grid IViewsHost.Views => views;
        Grid IViewsHost.DuoViews => duoViews;
        Grid IViewsHost.GhostPanel => ghostPanel;
        Grid IViewsHost.DuoCenter => duoCenter;
        Grid IViewsHost.SecondViewPanel => secondViewPanel;
        TextBlock IViewsHost.SecondViewLabel => secondViewLabel;
        TextBlock IViewsHost.ZoomValue => zoomValue;
        Slider IViewsHost.ZoomSlider => zoomSlider;
        Canvas IViewsHost.AngleRing => angleRing;
        List<Button> IViewsHost.RingButtons => ringButtons;
        MediaElement IViewsHost.Media => media;
        MediaElement IViewsHost.Media2 => media2;
        GhostCanvas IViewsHost.Ghost => ghost;
        GhostCanvas IViewsHost.SecondGhost => secondGhost;
        bool IViewsHost.VideoOk => videoOk;
        bool IViewsHost.MediaOk => mediaOk;
        bool IViewsHost.Paused => paused;
        bool IViewsHost.MusicEnded => musicEnded;
        bool IViewsHost.SwitchingCamera { get => switchingCamera; set => switchingCamera = value; }
        bool IViewsHost.PendingResume { get => pendingResume; set => pendingResume = value; }
        TimeSpan? IViewsHost.PendingRestore { get => pendingRestore; set => pendingRestore = value; }
        DateTime IViewsHost.RestartClockGuardUtc { get => restartClockGuardUtc; set => restartClockGuardUtc = value; }
        string? IViewsHost.CurrentCamera { get => currentCamera; set => currentCamera = value; }
        string? IViewsHost.ViewCamera { get => viewCamera; set => viewCamera = value; }
        string? IViewsHost.CurrentVideoFile { get => currentVideoFile; set => currentVideoFile = value; }
        string? IViewsHost.CurrentVideoFile2 { get => currentVideoFile2; set => currentVideoFile2 = value; }
        bool IViewsHost.Media2Ok { get => media2Ok; set => media2Ok = value; }
        int IViewsHost.SecondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string IViewsHost.SecondViewCamera { get => secondViewCamera; set => secondViewCamera = value; }
        string IViewsHost.CardSeq => cardSeq;
        string IViewsHost.AppearancePath => appearancePath;
        List<RecordEntry> IViewsHost.Catalog => catalog;
        UiMode IViewsHost.UiMode => uiMode;
        Brush IViewsHost.Text => Text;
        Brush IViewsHost.RingIdle => RingIdle;
        Brush IViewsHost.RingActive => RingActive;
        Brush IViewsHost.RingActiveText => RingActiveText;
    }
}
