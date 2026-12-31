// T112y-b2: повторные смены ракурса во время незавершённого открытия и повторные события
// открытия не сбрасывают позицию воспроизведения. Цепочку смен тестируем через
// ViewsFeature.SwitchAngle с реальными элементами в STA (FakeHost.Media и Ghost
// устанавливаемые), события открытия — через CarrierEvents с заглушкой
// StubCarrierEventsHost, способ подачи — как в CarrierEventsTests.cs.

using System;
using System.IO;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CarrierOpenRaceTests : IDisposable
    {
        private readonly string root;

        public CarrierOpenRaceTests()
        {
            root = Path.Combine(Path.GetTempPath(), "carrier-open-race-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Фича и хост с реальными элементами в STA: носитель, призрак и два файла
        /// записи c01/c02 в каталоге теста.</summary>
        private (ViewsFeature Feature, FakeHost Host, FakeGame Game, FakeCard Card) MakeWithMedia(string c01, string c02)
        {
            var (feature, host, game, _, card, _, _) = ViewsFeatureTests.Make();
            host.Media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            host.Ghost = new GhostCanvas();
            File.WriteAllText(c01, "x");
            File.WriteAllText(c02, "x");
            host.VideoOk = true;
            host.MediaOk = true;
            host.CurrentVideoFile = c01;
            return (feature, host, game, card);
        }

        /// <summary>(а) Две смены подряд до события открытия: слот хранит позицию и намерение,
        /// сохранённые до первой смены, а не ноль от переоткрывшегося носителя.</summary>
        [Fact]
        public void SwitchAngle_TwiceBeforeOpened_KeepsSlotOfFirstSwitch()
        {
            var c01 = Path.Combine(root, "mXX1c01.mp4");
            var c02 = Path.Combine(root, "mXX1c02.mp4");
            StaRunner.Run(() =>
            {
                var (feature, host, _, card) = MakeWithMedia(c01, c02);
                host.Media.Position = TimeSpan.FromSeconds(1.0);

                feature.SwitchAngle("c02"); // первая смена: слот = позиция открытого носителя

                Assert.Equal(TimeSpan.FromSeconds(1.0), host.PendingRestore);
                Assert.True(host.PendingResume);
                Assert.True(host.SwitchingCamera);
                Assert.Equal(c02, host.CurrentVideoFile);

                host.Media.Position = TimeSpan.Zero; // источник переоткрылся: позиция сброшена
                feature.SwitchAngle("c01"); // вторая смена до события открытия

                Assert.Equal(TimeSpan.FromSeconds(1.0), host.PendingRestore); // слот первой смены сохранён
                Assert.True(host.PendingResume); // намерение «играть» сохранено
                Assert.Equal(c01, host.CurrentVideoFile); // источник сменён на новый ракурс
                Assert.NotEmpty(card.Calls); // строка статуса показана
            });
        }

        /// <summary>Неудачное открытие завершает цепочку (T112y-b2-b): слот и намерение
        /// очищаются вместе со SwitchingCamera, следующее открытие уходит в open, не в restore.</summary>
        [Fact]
        public void MediaFailed_AfterChain_ClearsSlot_NextOpenIsOpenBranch()
        {
            var host = new StubCarrierEventsHost
            {
                PendingRestoreValue = TimeSpan.FromSeconds(1.0),
                PendingResumeValue = true,
                MediaOkValue = true,
                StageValue = Stage.Play,
            };
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened(); // восстановление цепочки: слот израсходован
                host.MediaValue.Position = TimeSpan.FromSeconds(1.2); // трек пошёл дальше

                events.MediaFailed("файл ракурса не открылся");

                Assert.Null(host.PendingRestoreValue);
                Assert.False(host.PendingResumeValue);
                Assert.False(host.SwitchingCameraValue);

                host.MediaOkValue = false; // загрузчик новой записи сбросил флаг (RecordCardLoader.cs:58)
                events.MediaOpened(); // открытие нового источника

                Assert.Contains("ветка=open", host.DiagCalls[host.DiagCalls.Count - 1]); // не restore
                Assert.Null(host.PendingRestoreValue);
                Assert.Equal(TimeSpan.FromSeconds(1.2), host.MediaValue.Position); // позиция новой записи не тронута
            });
        }

        /// <summary>(б) Повторное событие открытия после восстановления на идущем треке:
        /// позиция не откатывается, операции попытки не зовутся.</summary>
        [Fact]
        public void MediaOpened_StaleReopenEvent_KeepsPlayingCarrierState()
        {
            var host = new StubCarrierEventsHost
            {
                PendingRestoreValue = TimeSpan.FromSeconds(1.0),
                PendingResumeValue = true,
                MediaOkValue = true, // как в продукте: смена ракурса флаг открытости не сбрасывает (T112y-b2-b)
                StageValue = Stage.Play,
            };
            var attempt = new StubCarrierAttempt();
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);

                events.MediaOpened(); // восстановление цепочки: позиция 1.0, пуск

                Assert.Null(host.PendingRestoreValue);
                Assert.Contains("ветка=restore", host.DiagCalls[0]); // приоритет восстановления над повторным открытием (T112y-b2-b)
                Assert.Equal(TimeSpan.FromSeconds(1.0), host.MediaValue.Position);
                host.MediaValue.Position = TimeSpan.FromSeconds(1.2); // трек пошёл дальше

                var opsBefore = attempt.Calls.Count;
                events.MediaOpened(); // повторное событие переоткрытия (слот пуст, носитель открыт)

                Assert.Equal(TimeSpan.FromSeconds(1.2), host.MediaValue.Position); // позиция не откатывается
                Assert.Equal(opsBefore, attempt.Calls.Count); // операции попытки повторное событие не зовёт
                Assert.Contains("ветка=dup", host.DiagCalls[host.DiagCalls.Count - 1]);
            });
        }

        /// <summary>(в) Настоящее первое открытие с удержанием на старте (шаг автомата держит
        /// носитель) по-прежнему ставит паузу и ноль.</summary>
        [Fact]
        public void MediaOpened_FirstOpenWithHold_PausesAtZero()
        {
            var host = new StubCarrierEventsHost { MediaOkValue = false, StageValue = Stage.Play };
            var attempt = new StubCarrierAttempt { ApplyStepToCarrierReturnValue = true };
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);
                host.MediaValue.Position = TimeSpan.FromSeconds(4.0);

                events.MediaOpened();

                Assert.Equal(TimeSpan.FromSeconds(0.0), host.MediaValue.Position); // ноль поставлен
                Assert.Contains("ветка=hold", host.DiagCalls[host.DiagCalls.Count - 1]);
                Assert.Contains("ApplyStepToCarrier", attempt.Calls); // решал шаг автомата, не одноразовый слот
            });
        }

        /// <summary>Переоткрытие при «Сначала» (слот пуст, носитель уже открыт, но защита часов
        /// рестарта ставилась) держит ветку удержания: выбранное условие не глотает рестарт.</summary>
        [Fact]
        public void MediaOpened_ReopenAfterRestart_StillRunsHoldBranch()
        {
            var host = new StubCarrierEventsHost
            {
                MediaOkValue = true,
                StageValue = Stage.Play,
                RestartClockGuardUtcValue = DateTime.UtcNow,
            };
            var attempt = new StubCarrierAttempt { ApplyStepToCarrierReturnValue = true };
            StaRunner.Run(() =>
            {
                host.SetupWpf();
                var events = new CarrierEvents(host, () => attempt);
                host.MediaValue.Position = TimeSpan.FromSeconds(3.0);

                events.MediaOpened();

                Assert.Equal(TimeSpan.FromSeconds(0.0), host.MediaValue.Position);
                Assert.Contains("ветка=hold", host.DiagCalls[host.DiagCalls.Count - 1]);
                Assert.Contains("ApplyStepToCarrier", attempt.Calls);
            });
        }

        /// <summary>(г) Одиночная смена на открытом носителе восстанавливает позицию, как
        /// раньше: слот получает позицию и намерение открытого носителя.</summary>
        [Fact]
        public void SwitchAngle_SingleSwitchOnOpenCarrier_SavesPosition()
        {
            var c01 = Path.Combine(root, "mXX1c01.mp4");
            var c02 = Path.Combine(root, "mXX1c02.mp4");
            StaRunner.Run(() =>
            {
                var (feature, host, _, _) = MakeWithMedia(c01, c02);
                host.Media.Position = TimeSpan.FromSeconds(2.5);

                feature.SwitchAngle("c02");

                Assert.Equal(TimeSpan.FromSeconds(2.5), host.PendingRestore);
                Assert.True(host.PendingResume);
                Assert.True(host.SwitchingCamera);
                Assert.Equal(c02, host.CurrentVideoFile);
            });
        }
    }
}
