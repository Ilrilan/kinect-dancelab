// T111f8sh1: окно просмотрщика сенсора после разборки. Компоновка в MainWindowControls,
// сеанс сенсора в SensorSessionManager, командная строка в CommandLineRunner, запись в
// RecordingController, воспроизведение в ReplayController, статистика в StatsTextBuilder,
// глубина в DepthImageRenderer. Поведение прежнее.

using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.View;

namespace SensorView
{
    internal sealed class MainWindow : Window
    {
        private readonly ComboBox trackerBox;
        private readonly Button startButton;
        private readonly CheckBox depthBox;
        private readonly CheckBox reconBox;
        private readonly CheckBox ghostBox;
        private readonly TextBox limitBox;
        private readonly TextBox recSecondsBox;
        private readonly TextBox recNameBox;
        private readonly Button recButton;
        private readonly TextBlock status;
        private readonly TextBlock stats;
        private readonly Image depthImage;
        private readonly SkeletonCanvas front;
        private readonly SkeletonCanvas top;
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly DepthImageRenderer depthRenderer;
        private readonly SensorSessionManager manager;
        private readonly RecordingController recording;
        private readonly ReplayController replay;
        private readonly CommandLineRunner commandLine;

        private int tick;
        private bool reconOn = true;
        private double[]? lastFloor;
        private double? lastHFov;

        public MainWindow()
        {
            Title = "DanceLab: просмотр сенсора";
            Width = 1320;
            Height = 780;
            Background = new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14));
            var controls = new MainWindowControls();
            trackerBox = controls.TrackerBox;
            startButton = controls.StartButton;
            depthBox = controls.DepthBox;
            reconBox = controls.ReconBox;
            ghostBox = controls.GhostBox;
            limitBox = controls.LimitBox;
            recSecondsBox = controls.RecSecondsBox;
            recNameBox = controls.RecNameBox;
            recButton = controls.RecButton;
            status = controls.Status;
            stats = controls.Stats;
            depthImage = controls.DepthImage;
            front = controls.Front;
            top = controls.Top;
            depthRenderer = new DepthImageRenderer(depthImage);
            manager = new SensorSessionManager(trackerBox, startButton, depthBox, status, front, top, depthImage, () => reconOn, ResetViewCache);
            recording = new RecordingController(recButton, recSecondsBox, recNameBox, status, front, top, () => manager.Session, () => manager.IsBusy);
            replay = new ReplayController(front, top, status, stats, startButton, trackerBox, () => reconOn, () => lastFloor, v => lastFloor = v, () => tick++);
            commandLine = new CommandLineRunner(replay, trackerBox, depthBox, manager, recSecondsBox, recNameBox, recording.OnRecordButton, () => (FrameworkElement)Content, Close);

            trackerBox.Items.Add("Kinect SDK 2.0");
            trackerBox.Items.Add("Nuitrack нативный");
            trackerBox.Items.Add("Nuitrack AI");
            trackerBox.SelectedIndex = 0;
            trackerBox.SelectionChanged += async (s, e) => await manager.OnTrackerChanged();
            startButton.Click += async (s, e) => await manager.OnStartStop();
            depthBox.Checked += (s, e) => manager.ApplyDepth();
            depthBox.Unchecked += (s, e) => manager.ApplyDepth();
            reconBox.Checked += (s, e) => SetRecon(true);
            reconBox.Unchecked += (s, e) => SetRecon(false);
            ghostBox.Checked += (s, e) => SetGhost(true);
            ghostBox.Unchecked += (s, e) => SetGhost(false);
            recButton.Click += (s, e) => recording.OnRecordButton();
            PreviewKeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter && recording.State != RecordingController.RecState.Idle)
                {
                    e.Handled = true;
                    recording.StopRecordingNow("остановлена по Enter");
                }
            };
            Content = controls.Root;
            status.Text = "Остановлен. Выберите трекер и нажмите Старт. Сенсор без вентиляции: просмотр остановится сам.";
            timer.Tick += (s, e) => OnTick();
            timer.Start();
            Closing += (s, e) =>
            {
                timer.Stop();
                manager.StopNow();
            };
            Loaded += async (s, e) => await commandLine.RunAsync();
        }

        private void ResetViewCache()
        {
            lastFloor = null;
            lastHFov = null;
        }

        private void SetRecon(bool on)
        {
            reconOn = on;
            var s = manager.Session;
            if (s != null)
            {
                s.UseReconstruction = on;
            }
        }

        private void SetGhost(bool on)
        {
            front.ShowGhost = on;
            top.ShowGhost = on;
            front.InvalidateVisual();
            top.InvalidateVisual();
        }

        private double LimitMinutes()
        {
            return double.TryParse(limitBox.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v > 0 ? v : 3;
        }

        private async void OnTick()
        {
            if (replay.Active)
            {
                replay.Tick();
                return;
            }

            var s = manager.Session;
            if (s == null)
            {
                return;
            }

            tick++;
            if (s.Elapsed.TotalSeconds > 8 && s.Snapshot().Total == 0 && !manager.IsBusy && recording.State == RecordingController.RecState.Idle)
            {
                status.Text = "Кадров от трекера нет уже " + ((int)s.Elapsed.TotalSeconds) + " с: сенсор мог остаться занят предыдущей программой или процессом. Нажмите Стоп, подождите несколько секунд и запустите снова.";
            }

            recording.OnRecordTick(s);
            var frame = s.Latest;
            double[]? floor = frame?.Scene?.FloorPlane;
            double? hfov = null;
            if (frame?.Scene?.Other != null && frame.Scene.Other.TryGetValue("depthHFovRad", out var h) && h is double hd)
            {
                hfov = hd;
            }

            if (floor != null)
            {
                lastFloor = floor;
            }

            if (hfov.HasValue)
            {
                lastHFov = hfov;
            }

            front.SetData(frame, s.TrackerId, lastFloor, lastHFov);
            top.SetData(frame, s.TrackerId, lastFloor, lastHFov);
            var face = StatsTextBuilder.FaceText(frame, out var faceOk);
            front.SetFace(face, faceOk);
            top.SetFace(face, faceOk);

            if (tick % 3 == 0)
            {
                stats.Text = StatsTextBuilder.BuildStats(s, frame, depthBox.IsChecked == true, LimitMinutes(), lastFloor);
            }

            if (tick % 4 == 0 && depthBox.IsChecked == true)
            {
                depthRenderer.Draw(s.LatestDepth);
            }

            if (!manager.IsBusy && recording.State == RecordingController.RecState.Idle && s.Elapsed.TotalMinutes >= LimitMinutes())
            {
                manager.WantRunning = false;
                await manager.StopAsync();
                status.Text = "Остановлено по таймеру (" + LimitMinutes().ToString("0.#", CultureInfo.InvariantCulture) + " мин).";
            }
        }
    }
}
