// T111f8sh1: разбор командной строки просмотрщика и снимок окна по запросу
// (RunAsync = ApplyCommandLine, IndexOfTracker, ShotIfRequested), вынесено из
// MainWindow.cs слово в слово. Окно трогается только через параметры конструктора:
// replay, trackerBox, depthBox, manager сеанса, поля записи, делегаты содержимого
// и закрытия окна. Поведение прежнее.

using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SensorView
{
    /// <summary>Параметры для проверок без участия человека и снимок окна по запросу.</summary>
    internal sealed class CommandLineRunner
    {
        private readonly ReplayController replay;
        private readonly ComboBox trackerBox;
        private readonly CheckBox depthBox;
        private readonly SensorSessionManager manager;
        private readonly TextBox recSecondsBox;
        private readonly TextBox recNameBox;
        private readonly Action startRecording;
        private readonly Func<FrameworkElement> getContent;
        private readonly Action close;

        public CommandLineRunner(ReplayController replay, ComboBox trackerBox, CheckBox depthBox, SensorSessionManager manager, TextBox recSecondsBox, TextBox recNameBox, Action startRecording, Func<FrameworkElement> getContent, Action close)
        {
            this.replay = replay;
            this.trackerBox = trackerBox;
            this.depthBox = depthBox;
            this.manager = manager;
            this.recSecondsBox = recSecondsBox;
            this.recNameBox = recNameBox;
            this.startRecording = startRecording;
            this.getContent = getContent;
            this.close = close;
        }

        /// <summary>Параметры для проверок без участия человека: --tracker kinect|nuitrack, --depth, --shot файл.png, --shot-after секунды (по умолчанию 8), после снимка окно закрывается.</summary>
        public async Task RunAsync()
        {
            var args = Environment.GetCommandLineArgs();
            string? Opt(string name)
            {
                var i = Array.IndexOf(args, name);
                return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
            }

            var replayPath = Opt("--replay");
            if (replayPath != null)
            {
                replay.Load(replayPath, double.TryParse(Opt("--replay-from"), NumberStyles.Float, CultureInfo.InvariantCulture, out var from) ? from : 0);
                await ShotIfRequested(Opt);
                return;
            }

            var tracker = Opt("--tracker");
            if (tracker == null)
            {
                return;
            }

            trackerBox.SelectedIndex = IndexOfTracker(tracker);
            if (Array.IndexOf(args, "--depth") >= 0)
            {
                depthBox.IsChecked = true;
            }

            manager.WantRunning = true;
            var startWatch = System.Diagnostics.Stopwatch.StartNew();
            await manager.StartAsync();
            var created = startWatch.Elapsed.TotalSeconds;
            while (startWatch.Elapsed.TotalSeconds < 60 && manager.Session?.Latest == null)
            {
                await Task.Delay(50);
            }

            var startLog = Opt("--start-log");
            if (startLog != null)
            {
                System.IO.File.WriteAllText(startLog, tracker + ": сеанс создан за " + created.ToString("0.0", CultureInfo.InvariantCulture) + " с, первый кадр скелета через " + startWatch.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " с" + Environment.NewLine);
            }

            var autoRecord = Opt("--auto-record");
            if (autoRecord != null)
            {
                recSecondsBox.Text = autoRecord;
                recNameBox.Text = Opt("--record-name") ?? "autotest";
                startRecording();
            }

            var switchTo = Opt("--switch-to");
            if (switchTo != null)
            {
                await Task.Delay(5000);
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var target = IndexOfTracker(switchTo);
                var before = manager.Session;
                trackerBox.SelectedIndex = target;
                while (manager.IsBusy || manager.Session == before || manager.Session == null)
                {
                    await Task.Delay(50);
                    if (sw.Elapsed.TotalSeconds > 60)
                    {
                        break;
                    }
                }

                var gotFrame = false;
                while (sw.Elapsed.TotalSeconds < 60 && !gotFrame)
                {
                    gotFrame = manager.Session?.Latest != null;
                    await Task.Delay(50);
                }

                System.IO.File.WriteAllText(Opt("--switch-log") ?? "switch.txt", "переключение на " + switchTo + ": сеанс создан за " + sw.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " с (первый кадр скелета: " + (gotFrame ? "получен" : "нет") + ")" + Environment.NewLine);
            }

            await ShotIfRequested(Opt);
        }

        private async Task ShotIfRequested(Func<string, string?> opt)
        {
            var shot = opt("--shot");
            if (shot == null)
            {
                return;
            }

            var after = double.TryParse(opt("--shot-after"), NumberStyles.Float, CultureInfo.InvariantCulture, out var a) ? a : 8;
            await Task.Delay(TimeSpan.FromSeconds(after));
            var content = getContent();
            var bmp = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(content);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = System.IO.File.Create(shot))
            {
                enc.Save(fs);
            }

            close();
        }

        /// <summary>Значения параметров --tracker и --switch-to: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        internal static int IndexOfTracker(string name) => name == "nuitrack-native" ? 1 : name == "nuitrack" || name == "nuitrack-ai" ? 2 : 0;
    }
}
