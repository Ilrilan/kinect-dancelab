// Обработчики событий носителей — вынесены из конструктора MainWindow при дроблении по правилу
// размеров владельца (T111f8ce1, один тип в файле). Тела семи обработчиков MediaElement перенесены
// слово в слово; сообщения об ошибке открытия приходят параметром, обращения к окну идут через
// ICarrierEventsHost (MainWindow реализует интерфейс явно, члены окна остаются на месте).
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для обработчиков событий носителей (T111f8ce1): всё, что тела
    /// читают и пишут у окна; имена — прежние члены окна. MainWindow реализует интерфейс явно.</summary>
    internal interface ICarrierEventsHost
    {
        // сами элементы воспроизведения и призрак второго вида
        MediaElement media { get; } MediaElement media2 { get; }
        MediaElement speedMedia { get; }
        GhostCanvas secondGhost { get; } GhostCanvas secondUserLeft { get; } GhostCanvas secondUserRight { get; } void ShowSecondSceneLayers(); // слои игроков второй сцены (S6, T109ze-b2); видимость слоёв решает окно: только вдвоём (S6, S7, T109ze-a5)

        // флаги открытия носителей, скорость, флаги видео и режима экрана, имена файлов носителей
        bool mediaOk { set; }
        bool media2Ok { get; set; }
        bool videoOk { get; }
        double speedFactor { get; }
        UiMode uiMode { get; }
        string? currentVideoFile { get; } string? currentVideoFile2 { get; }

        // восстановление позиции после смены ракурса, ступень, текущий экран до игры, пауза, число видов
        TimeSpan? pendingRestore { get; set; }
        bool pendingResume { get; set; }
        bool switchingCamera { set; }
        Stage stage { get; }
        PreGameScreen CurrentScreen { get; }
        bool paused { get; }
        int viewCount { get; }

        // журнал и игровой экран (экраны ракурсов на паузе)
        SessionJournal? journal { get; }
        bool PauseCameraOpen { get; } bool PauseViewsOpen { get; }

        // конец музыки и конец носителя
        int mediaEndedCount { get; set; }
        double musicEndSeconds { set; } bool musicEnded { set; }
        StopwatchLike musicTailClock { get; }

        // подготовленный звук игровых ступеней скорости
        bool speedSoundOpened { set; }
        int speedSoundRetries { set; }
        int speedMediaOpenedCount { get; set; }
        int speedMediaFailedCount { get; set; }
        string? speedSoundFailMessage { set; }
        string? speedSoundFailedFile { get; set; }
        double speedSoundFailedStep { set; }
        string? speedSoundFile { get; }
        double speedSoundStep { get; }

        // операции окна: строка состояния, диагностика рестарта, часы окна, кнопка пуска,
        // закрытие экранов ракурсов, конец носителя, операции носителя, подготовленный звук
        void SetStatus(string text);
        void RestartDiag(string who, string extra);
        void UpdatePlayButton();
        double ClockSeconds();
        void ClosePauseCameraScreens();
        void PauseScreensClosedByWindow();
        void FinishPlayback();
        void ApplySpeedSound();
        bool ApplyStepToCarrier();
        void ResumeOrHold(bool resume);
        bool HoldAtZero(bool previewScreenOpen);
    }

    /// <summary>Обработчики событий носителей (T111f8ce1): подписки MediaElement на открытие,
    /// отказ и конец из конструктора MainWindow; состояние окна читают и пишут через
    /// ICarrierEventsHost.</summary>
    internal sealed class CarrierEvents
    {
        private readonly ICarrierEventsHost host;

        internal CarrierEvents(ICarrierEventsHost host) { this.host = host; }

        internal void MediaOpened()
        {
            host.mediaOk = true; // носитель открыт: видео или музыка (specs/player/sound.md, раздел 2)
            host.media.SpeedRatio = host.speedFactor;
            // видео без звуковой дорожки (specs/player/sound.md, раздел 5): строка состояния
            // называет причину; в игре без имени файла, в отладке с именем
            if (host.videoOk && !host.media.HasAudio)
            {
                host.SetStatus(host.uiMode == UiMode.Game
                    ? "У видео нет звуковой дорожки."
                    : "У видео нет звуковой дорожки. " + Path.GetFileName(host.currentVideoFile ?? string.Empty));
            }

            if (host.pendingRestore.HasValue)
            {
                // переключение ракурса (S13): восстановить позицию; носитель — по шагу автомата на
                // ступени Play (операция «применить шаг к носителю», C1c-2) или по прежнему состоянию
                // носителя вне её — не автоплей с нуля
                host.media.Position = host.pendingRestore.Value;
                host.pendingRestore = null;
                host.switchingCamera = false; // часы призраков снова идут по позиции видео (S19)
                var resume = host.pendingResume;
                host.pendingResume = false;
                bool haltedAfterSwitch;
                if (host.stage == Stage.Play)
                {
                    haltedAfterSwitch = host.ApplyStepToCarrier(); // на ступени Play носитель следует шагу автомата; причина журнала не нужна: паузу ведёт шаг
                }
                else
                {
                    host.ResumeOrHold(resume); // вне ступени Play: операция носителя с прежней причиной «смена ракурса» (T111f3-lite)
                    haltedAfterSwitch = !resume;
                }

                if (haltedAfterSwitch)
                {
                    host.media.Pause();
                }
                else
                {
                    host.media.Play();
                }
            }
            else
            {
                // Ожидание начальной позы (S104, T109n) и экраны показа (S106, T109o2):
                // носитель, открывшийся во время ожидания или за экраном предложения и
                // «Показа закончен», стоит на нуле — автоплей разорвал бы ожидание и звучал
                // бы за экраном показа (остановка на «Старте» не действует на ещё закрытый носитель).
                // На ступени Play носитель следует шагу автомата (C1c-2): на шаге, где носитель стоит,
                // он стоит и после открытия. Вне ступени экран показа считает окно и передаёт
                // команде одним значением (T111f3-lite)
                var holdAtZero = host.stage == Stage.Play
                    ? host.ApplyStepToCarrier()
                    : host.HoldAtZero(host.stage == Stage.PreGame
                        && (host.CurrentScreen == PreGameScreen.PreviewOffer
                            || host.CurrentScreen == PreGameScreen.PreviewDone));
                if (holdAtZero)
                {
                    host.media.Pause();
                    host.media.Position = TimeSpan.Zero;
                }
            }

            if (host.viewCount == 2 && host.media2Ok && host.videoOk)
            {
                // второй вид — на время трека (S131): главный носитель мог восстановить
                // позицию после смены ракурса (pendingRestore выше); состояние пуска и паузы общее
                host.media2.Position = host.media.Position;
                if (host.paused)
                {
                    host.media2.Pause();
                }
                else
                {
                    host.media2.Play();
                }
            }

            host.RestartDiag("музыка-открыта", string.Empty);
            host.UpdatePlayButton();
        }

        internal void MediaFailed(string message)
        {
            host.switchingCamera = false;
            host.journal?.Note("event", "видео не открылось: " + message); // причина закрытия экранов ракурсов: строка хода называет только факт (B7c)
            var pauseScreensWereOpen = host.PauseCameraOpen || host.PauseViewsOpen;
            host.ClosePauseCameraScreens(); // отказ носителя: экраны ракурсов не остаются поверх (S103, T109le3)
            if (pauseScreensWereOpen)
            {
                host.PauseScreensClosedByWindow(); // на ступени Play шаг после закрытия экранов пишет автомат (B7c)
            }

            host.SetStatus("Видео не открылось: " + message);
        }

        internal void Media2Opened()
        {
            host.media2Ok = true;
            host.media2.SpeedRatio = host.speedFactor;
            // позиция на время трека (S131): главный носитель мог уже уйти или стоять
            // на восстановленной после смены ракурса позиции
            host.media2.Position = host.media.Position;
            host.RestartDiag("второй-вид-открыт", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                + " файл=" + Path.GetFileName(host.currentVideoFile2 ?? string.Empty));
            if (host.paused)
            {
                host.media2.Pause();
            }
            else
            {
                host.media2.Play();
            }
        }

        internal void Media2Failed(string message)
        {
            host.media2Ok = false;
            host.SetStatus("Видео второго ракурса не открылось: " + message);
            // S133: без нужной камеры второй вид показывает призрак эталона под углом второй камеры;
            // слои игроков показывает правило окна, видны только в парной игре (S6, S7, T109ze-a5)
            host.media2.Visibility = Visibility.Collapsed;
            host.secondGhost.Visibility = Visibility.Visible;
            host.ShowSecondSceneLayers(); // слои игроков показываются только вдвоём (S6, S7, T109ze-a5)
        }

        internal void MediaEnded()
        {
            host.mediaEndedCount++; // счётчик для регрессии музыки (T98c)
            if (!host.videoOk)
            {
                // конец файла музыки попытку не завершает (S4, T98c, specs/player/sound.md,
                // раздел 3): часы трека идут дальше резервными часами от точки конца файла с текущей
                // скоростью; итог показывает только конец движения (тик окна)
                host.musicEndSeconds = host.media.Position.TotalSeconds;
                host.musicTailClock.Restart();
                host.musicTailClock.SetRate(host.speedFactor);
                host.musicEnded = true;
                return;
            }

            host.FinishPlayback(); // конец носителя: пауза и итог (T20, S28) — только у видео
        }

        // подготовленный звук (T106b): открытие ставит позицию на время трека (файл открывается
        // асинхронно, трек мог уйти), скорость файла вариантов всегда 1; неудача открытия
        // снимает подготовленный звук тем же методом ApplySpeedSound — носитель снова звучит
        internal void SpeedMediaOpened()
        {
            host.speedSoundOpened = true;
            host.speedSoundRetries = 0;
            host.speedMediaOpenedCount++;
            host.speedSoundFailMessage = null;
            var openedPath = host.speedMedia.Source?.LocalPath ?? host.speedMedia.Source?.ToString();
            if (host.speedSoundFailedFile != null && openedPath != null && host.speedSoundFailedFile == openedPath)
            {
                host.speedSoundFailedFile = null; // открылось после отметки неудачи: цель реабилитирована
            }

            if (host.speedSoundFile != null)
            {
                var expectedOpen = host.ClockSeconds() / host.speedSoundStep;
                host.speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedOpen));
                host.RestartDiag("второй-открыт", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expectedOpen.ToString("0.000", CultureInfo.InvariantCulture)
                    + " speedStep=" + host.speedSoundStep.ToString("0.0", CultureInfo.InvariantCulture));
            }
        }

        internal void SpeedMediaFailed(string message)
        {
            host.speedMediaFailedCount++;
            // файл вариантов не открылся (S10): цель помечается неудачей, тот же метод
            // ApplySpeedSound снимает подготовленный звук — носитель снова звучит
            host.speedSoundFailedFile = host.speedSoundFile;
            host.speedSoundFailedStep = host.speedSoundStep;
            host.speedSoundFailMessage = message;
            host.SetStatus("Файл вариантов не открылся: " + message);
            host.ApplySpeedSound();
        }
    }
}
