// T111f8sh1: старт и остановка сенсора в просмотрщике (сеанс, флаги busy/wantRunning,
// ApplyDepth, StopNow), вынесено из MainWindow.cs слово в слово. Окно трогается только
// через параметры конструктора: trackerBox, startButton, depthBox, текст status, полотна
// front/top, depthImage, флаг достройки через Func<bool>, сброс кеша видов через Action.
// Поведение прежнее.

using System;
using System.Threading.Tasks;
using System.Windows.Controls;
using DanceLab.View;

namespace SensorView
{
    /// <summary>Жизненный цикл сеанса сенсора: старт, остановка, смена трекера, глубина.</summary>
    internal sealed class SensorSessionManager
    {
        private readonly ComboBox trackerBox;
        private readonly Button startButton;
        private readonly CheckBox depthBox;
        private readonly TextBlock status;
        private readonly SkeletonCanvas front;
        private readonly SkeletonCanvas top;
        private readonly Image depthImage;
        private readonly Func<bool> reconOn;
        private readonly Action resetViewCache;

        private LiveSession? session;
        private bool busy;
        private bool wantRunning;

        public SensorSessionManager(ComboBox trackerBox, Button startButton, CheckBox depthBox, TextBlock status, SkeletonCanvas front, SkeletonCanvas top, Image depthImage, Func<bool> reconOn, Action resetViewCache)
        {
            this.trackerBox = trackerBox;
            this.startButton = startButton;
            this.depthBox = depthBox;
            this.status = status;
            this.front = front;
            this.top = top;
            this.depthImage = depthImage;
            this.reconOn = reconOn;
            this.resetViewCache = resetViewCache;
        }

        /// <summary>Текущий сеанс сенсора (null, если просмотр остановлен).</summary>
        public LiveSession? Session => session;

        /// <summary>Идёт пересоздание сеанса (кнопки заблокированы).</summary>
        public bool IsBusy => busy;

        /// <summary>Просмотр должен работать (после сбоя или ошибки сеанс пересоздаётся).</summary>
        public bool WantRunning { get => wantRunning; set => wantRunning = value; }

        private string SelectedKey => trackerBox.SelectedIndex == 2 ? "nuitrack-ai" : trackerBox.SelectedIndex == 1 ? "nuitrack-native" : "kinect";

        public async Task OnStartStop()
        {
            if (busy)
            {
                return;
            }

            if (wantRunning)
            {
                wantRunning = false;
                await StopAsync();
                return;
            }

            wantRunning = true;
            await StartAsync();
        }

        public async Task OnTrackerChanged()
        {
            if (busy || !wantRunning)
            {
                return;
            }

            await StopAsync();
            await StartAsync();
        }

        public async Task StartAsync()
        {
            busy = true;
            startButton.IsEnabled = false;
            trackerBox.IsEnabled = false;
            var key = SelectedKey;
            resetViewCache();
            status.Text = key == "nuitrack-ai" ? "Запускаю Nuitrack AI (загрузка нейросети, несколько секунд)..." : key == "nuitrack-native" ? "Запускаю Nuitrack нативный..." : "Запускаю Kinect SDK...";
            var withDepth = depthBox.IsChecked == true;
            LiveSession? created = null;
            string? error = null;
            await Task.Run(() =>
            {
                try
                {
                    created = LiveSession.Create(key);
                    created.UseReconstruction = reconOn();
                    created.Start();
                    created.SetDepth(withDepth);
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    try
                    {
                        created?.Dispose();
                    }
                    catch (Exception)
                    {
                        // освобождение после неудачного старта, ошибка уже сохранена
                    }

                    created = null;
                }
            });
            if (error != null || created == null)
            {
                wantRunning = false;
                session = null;
                status.Text = "Не удалось запустить: " + (error ?? "неизвестная ошибка");
                startButton.Content = "Старт";
            }
            else
            {
                session = created;
                startButton.Content = "Стоп";
                status.Text = "Идёт просмотр.";
            }

            busy = false;
            startButton.IsEnabled = true;
            trackerBox.IsEnabled = true;
        }

        public async Task StopAsync()
        {
            busy = true;
            startButton.IsEnabled = false;
            trackerBox.IsEnabled = false;
            status.Text = "Останавливаю, освобождаю сенсор...";
            var old = session;
            session = null;
            await Task.Run(() =>
            {
                try
                {
                    old?.Dispose();
                }
                catch (Exception)
                {
                    // сенсор уже освобождён или недоступен
                }
            });
            front.SetData(null, Topology.Kinect, null, null);
            top.SetData(null, Topology.Kinect, null, null);
            startButton.Content = "Старт";
            if (!wantRunning)
            {
                status.Text = "Остановлен.";
            }

            busy = false;
            startButton.IsEnabled = true;
            trackerBox.IsEnabled = true;
        }

        public void StopNow()
        {
            try
            {
                session?.Dispose();
            }
            catch (Exception)
            {
                // закрытие окна
            }

            session = null;
        }

        public void ApplyDepth()
        {
            var s = session;
            if (s == null || busy)
            {
                return;
            }

            var on = depthBox.IsChecked == true;
            Task.Run(() =>
            {
                try
                {
                    s.SetDepth(on);
                }
                catch (Exception)
                {
                    // сеанс уже остановлен
                }
            });
            if (!on)
            {
                depthImage.Source = null;
            }
        }
    }
}
