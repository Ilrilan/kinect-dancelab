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

        int IViewsHost.viewCount { get => viewCount; set => viewCount = value; }
        Grid IViewsHost.views => views;
        Grid IViewsHost.duoViews => duoViews;
        Grid IViewsHost.ghostPanel => ghostPanel;
        Grid IViewsHost.duoCenter => duoCenter;
        Grid IViewsHost.secondViewPanel => secondViewPanel;
        TextBlock IViewsHost.secondViewLabel => secondViewLabel;
        TextBlock IViewsHost.zoomValue => zoomValue;
        Slider IViewsHost.zoomSlider => zoomSlider;
        Canvas IViewsHost.angleRing => angleRing;
        List<Button> IViewsHost.ringButtons => ringButtons;
        MediaElement IViewsHost.media => media;
        MediaElement IViewsHost.media2 => media2;
        GhostCanvas IViewsHost.ghost => ghost;
        GhostCanvas IViewsHost.secondGhost => secondGhost;
        bool IViewsHost.videoOk => videoOk;
        bool IViewsHost.mediaOk => mediaOk;
        bool IViewsHost.paused => paused;
        bool IViewsHost.musicEnded => musicEnded;
        bool IViewsHost.switchingCamera { get => switchingCamera; set => switchingCamera = value; }
        bool IViewsHost.pendingResume { get => pendingResume; set => pendingResume = value; }
        TimeSpan? IViewsHost.pendingRestore { get => pendingRestore; set => pendingRestore = value; }
        DateTime IViewsHost.restartClockGuardUtc { get => restartClockGuardUtc; set => restartClockGuardUtc = value; }
        string? IViewsHost.currentCamera { get => currentCamera; set => currentCamera = value; }
        string? IViewsHost.viewCamera { get => viewCamera; set => viewCamera = value; }
        string? IViewsHost.currentVideoFile { get => currentVideoFile; set => currentVideoFile = value; }
        string? IViewsHost.currentVideoFile2 { get => currentVideoFile2; set => currentVideoFile2 = value; }
        bool IViewsHost.media2Ok { get => media2Ok; set => media2Ok = value; }
        int IViewsHost.secondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string IViewsHost.secondViewCamera { get => secondViewCamera; set => secondViewCamera = value; }
        string IViewsHost.cardSeq => cardSeq;
        string IViewsHost.appearancePath => appearancePath;
        List<RecordEntry> IViewsHost.catalog => catalog;
        UiMode IViewsHost.uiMode => uiMode;
        Brush IViewsHost.Text => Text;
        Brush IViewsHost.RingIdle => RingIdle;
        Brush IViewsHost.RingActive => RingActive;
        Brush IViewsHost.RingActiveText => RingActiveText;
    }
}
