// T111f8sh2: состояние и решения записи просмотрщика сенсора, вынесены из MainWindow.cs
// (ожидание с отсчётом, старт, остановка, тексты статуса). Окно трогается только через
// параметры конструктора: recButton, recSecondsBox, recNameBox, текст status, полотна
// front/top (только SetOverlay), сеанс через Func<LiveSession?> (используются только
// StartRecording, StopRecording, Recorder). Поведение прежнее.

using System;
using System.Globalization;
using System.Windows.Controls;

namespace SensorView
{
    /// <summary>Состояние записи и решения: отсчёт с отменой, старт, остановка, тексты статуса.</summary>
    internal sealed class RecordingController
    {
        public enum RecState
        {
            Idle,
            Countdown,
            Recording,
        }

        private const double RecCountdownSeconds = 5;
        private RecState recState = RecState.Idle;
        private DateTime recPhaseStart;
        private double recSeconds = 30;
        private string recScenario = "viewer";

        private readonly Button recButton;
        private readonly TextBox recSecondsBox;
        private readonly TextBox recNameBox;
        private readonly TextBlock status;
        private readonly SkeletonCanvas front;
        private readonly SkeletonCanvas top;
        private readonly Func<LiveSession?> session;
        private readonly Func<bool> busy;

        public RecordingController(Button recButton, TextBox recSecondsBox, TextBox recNameBox, TextBlock status, SkeletonCanvas front, SkeletonCanvas top, Func<LiveSession?> session, Func<bool> busy)
        {
            this.recButton = recButton;
            this.recSecondsBox = recSecondsBox;
            this.recNameBox = recNameBox;
            this.status = status;
            this.front = front;
            this.top = top;
            this.session = session;
            this.busy = busy;
        }

        /// <summary>Текущее состояние записи (Idle, Countdown, Recording).</summary>
        public RecState State => recState;

        public void OnRecordButton()
        {
            if (recState != RecState.Idle)
            {
                StopRecordingNow("остановлена кнопкой");
                return;
            }

            if (session() == null || busy())
            {
                status.Text = "Сначала запустите просмотр (Старт), затем запись.";
                return;
            }

            recSeconds = double.TryParse(recSecondsBox.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v >= 1 ? v : 30;
            var raw = string.IsNullOrWhiteSpace(recNameBox.Text) ? "viewer" : recNameBox.Text.Trim();
            var bad = System.IO.Path.GetInvalidFileNameChars();
            recScenario = new string(Array.ConvertAll(raw.ToCharArray(), c => Array.IndexOf(bad, c) >= 0 || c == ' ' ? '-' : c));
            recState = RecState.Countdown;
            recPhaseStart = DateTime.UtcNow;
            recButton.Content = "Отмена (Enter)";
            recSecondsBox.IsEnabled = false;
            recNameBox.IsEnabled = false;
        }

        public void StopRecordingNow(string reason)
        {
            var was = recState;
            recState = RecState.Idle;
            recButton.Content = "Старт записи";
            recSecondsBox.IsEnabled = true;
            recNameBox.IsEnabled = true;
            front.SetOverlay(null, false);
            top.SetOverlay(null, false);
            if (was == RecState.Countdown)
            {
                status.Text = "Запись отменена до начала.";
                return;
            }

            if (was != RecState.Recording)
            {
                return;
            }

            try
            {
                var r = session()?.StopRecording();
                status.Text = r == null ? "Запись остановлена." : "Запись " + reason + ": " + r.Value.Frames + " кадров, папка " + System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(r.Value.Path) ?? r.Value.Path);
            }
            catch (Exception ex)
            {
                status.Text = "Ошибка при сохранении записи: " + ex.Message;
            }
        }

        public void OnRecordTick(LiveSession s)
        {
            if (recState == RecState.Countdown)
            {
                var left = RecCountdownSeconds - (DateTime.UtcNow - recPhaseStart).TotalSeconds;
                if (left > 0)
                {
                    var n = Math.Ceiling(left).ToString("0", CultureInfo.InvariantCulture);
                    front.SetOverlay("Запись через " + n, false);
                    top.SetOverlay("Отойдите от сенсора", false);
                    status.Text = "Запись начнётся через " + n + " с, Enter: отмена.";
                    return;
                }

                try
                {
                    var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                    var dir = System.IO.Path.Combine(RepoRoot(), "data", "captures", stamp + "_" + s.Key + "_" + recScenario);
                    s.StartRecording(dir, recScenario);
                    recState = RecState.Recording;
                    recPhaseStart = DateTime.UtcNow;
                    recButton.Content = "Стоп записи (Enter)";
                }
                catch (Exception ex)
                {
                    StopRecordingNow("не началась");
                    status.Text = "Не удалось начать запись: " + ex.Message;
                }

                return;
            }

            if (recState == RecState.Recording)
            {
                var elapsed = (DateTime.UtcNow - recPhaseStart).TotalSeconds;
                var left = recSeconds - elapsed;
                if (left <= 0)
                {
                    StopRecordingNow("завершена");
                    return;
                }

                var text = "● ЗАПИСЬ, осталось " + Math.Ceiling(left).ToString("0", CultureInfo.InvariantCulture) + " с";
                front.SetOverlay(text, true);
                top.SetOverlay("Enter: остановить", true);
                status.Text = text + " (" + (s.Recorder?.FramesWritten ?? 0) + " кадров), Enter: остановить раньше.";
            }
        }

        private static string RepoRoot()
        {
            var dir = new System.IO.DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null && !System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "DanceLab.sln")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }
    }
}
