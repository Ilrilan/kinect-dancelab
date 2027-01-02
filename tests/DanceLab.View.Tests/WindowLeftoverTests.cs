// T112s-c6h (п. 8): оконные проверки трёх остатков круга T112s (facts-t112s-drill.md: d8, п. 23, 28):
// (g) PreGameChrome.IsPracticeButton; (h) MainWindow.RunOnUi из другого потока; (i) GameChrome.SelectAngleRingButton
// на настоящем MainWindow без показа окна.

using System;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Оконные проверки остатков круга T112s без показа окна (T112s-c6h).</summary>
    public class WindowLeftoverTests
    {
        /// <summary>(g) PreGameChrome.IsPracticeButton: настоящая кнопка тренировки этого
        /// PreGameChrome даёт true, другая Button, чужая кнопка тренировки и null — false.</summary>
        [Fact]
        public void PreGameChrome_IsPracticeButton_RecognizesOwnPracticeButtonOnly()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var other = new PreGameChrome();
                Assert.NotNull(chrome.TutorialPracticeButton);
                Assert.True(chrome.IsPracticeButton(chrome.TutorialPracticeButton));
                Assert.False(chrome.IsPracticeButton(new Button()));
                Assert.False(chrome.IsPracticeButton(other.TutorialPracticeButton));
                Assert.False(chrome.IsPracticeButton(null!));
            });
        }

        /// <summary>(h) MainWindow.RunOnUi: действие из другого потока выполняется в потоке
        /// интерфейса (идентификатор потока совпадает с потоком теста STA); прямой вызов из
        /// потока интерфейса выполняется сразу.</summary>
        [Fact]
        public void MainWindow_RunOnUi_FromBackgroundThread_RunsOnUiThread()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                var advisorHost = (INextUpAdvisorHost)window;
                var uiThread = Thread.CurrentThread.ManagedThreadId;
                Assert.True(window.Dispatcher.CheckAccess());

                var directThread = -1;
                advisorHost.RunOnUi(() => directThread = Thread.CurrentThread.ManagedThreadId);
                Assert.Equal(uiThread, directThread);

                using var ran = new ManualResetEventSlim(false);
                var workerThread = -1;
                var actionThread = -1;
                var worker = new Thread(() =>
                {
                    workerThread = Thread.CurrentThread.ManagedThreadId;
                    advisorHost.RunOnUi(() =>
                    {
                        actionThread = Thread.CurrentThread.ManagedThreadId;
                        ran.Set();
                    });
                });
                worker.Start();
                Assert.True(worker.Join(TimeSpan.FromSeconds(5)), "фоновый поток не завершил вызов RunOnUi");
                Assert.NotEqual(uiThread, workerThread);
                PumpDispatcherUntil(ran, TimeSpan.FromSeconds(5));
                Assert.True(ran.IsSet, "действие RunOnUi не выполнилось на диспетчере UI-потока");
                Assert.Equal(uiThread, actionThread);
            });
        }

        /// <summary>(i) Выбор кнопки кольца ракурсов (SelectAngleRingButton, T112s-c8c) на
        /// настоящем MainWindow выделяет только кнопку выбранной камеры.</summary>
        [Fact]
        public void MainWindow_SelectAngleRingButton_HighlightsOnlyMatchingButton()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                window.game.ClearAngleRing();
                window.game.AddAngleRingButton("c01", "1", 0, 0, selected: true, _ => { });
                window.game.AddAngleRingButton("c04", "4", 10, 10, selected: false, _ => { });
                window.game.AddAngleRingButton("c07", "7", 20, 20, selected: false, _ => { });
                window.game.SelectAngleRingButton("c04");

                var active = Assert.IsType<SolidColorBrush>(WindowBrushes.RingActive).Color;
                var idle = Assert.IsType<SolidColorBrush>(WindowBrushes.RingIdle).Color;
                var activeText = Assert.IsType<SolidColorBrush>(WindowBrushes.RingActiveText).Color;
                var idleText = Assert.IsType<SolidColorBrush>(WindowBrushes.Text).Color;
                Assert.Equal(3, window.ringButtons.Count);
                foreach (var button in window.ringButtons)
                {
                    var isSelected = (string?)button.Tag == "c04";
                    Assert.Equal(isSelected ? active : idle, Assert.IsType<SolidColorBrush>(button.Background).Color);
                    Assert.Equal(isSelected ? activeText : idleText, Assert.IsType<SolidColorBrush>(button.Foreground).Color);
                }
            });
        }

        private static void PumpDispatcherUntil(ManualResetEventSlim done, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (!done.IsSet && DateTime.UtcNow < deadline)
            {
                Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, new Action(() => { }));
                if (!done.IsSet)
                {
                    Thread.Sleep(1);
                }
            }
        }
    }
}
