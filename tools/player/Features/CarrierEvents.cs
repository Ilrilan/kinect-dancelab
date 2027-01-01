// Обработчики событий носителей — вынесены из конструктора MainWindow при дроблении по правилу
// размеров владельца (T111f8ce1, один тип в файле). Тела семи обработчиков MediaElement перенесены
// слово в слово; сообщения об ошибке открытия приходят параметром, обращения к окну идут через
// ICarrierEventsHost (интерфейс реализует переходник CarrierWindowHost, члены окна остаются на месте),
// показ призрака второго вида — операцией вида ISecondSceneView (T112s-c6e).
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Обработчики событий носителей (T111f8ce1): подписки MediaElement на открытие,
    /// отказ и конец из конструктора MainWindow; состояние окна читают и пишут через
    /// ICarrierEventsHost.</summary>
    internal sealed class CarrierEvents
    {
        private readonly ICarrierEventsHost host;
        private readonly ISecondSceneView secondScene; // вид второго вида: показ призрака операцией поверхности (T112s-c6e)
        private readonly Func<IAttemptActions> attemptFactory; // лениво: операции попытки зовутся при открытии носителя (правило 9, T111f3-lite)

        /// <summary>Фича хода танца: resolving в момент вызова, не в конструкторе (как Func&lt;IProfilesActions&gt;).</summary>
        private IAttemptActions Attempt => attemptFactory();

        internal CarrierEvents(ICarrierEventsHost host, ISecondSceneView secondScene, Func<IAttemptActions> attempt)
        {
            this.host = host;
            this.secondScene = secondScene;
            this.attemptFactory = attempt;
        }

        internal void MediaOpened()
        {
            // Повторное открытие отличаем от первого до записи флага (T112y-b2): ложь — настоящее
            // первое открытие загрузки: флаг открытости сбрасывает загрузчик записи
            // (RecordCardLoader.cs:58) раньше назначения источника, сторож музыки переоткрывает
            // только при уже сброшенном флаге (MediaFeature.cs:113-116); истина — переоткрытие:
            // смена ракурса флаг не сбрасывает, рестарт «Сначала» у музыки тоже (RestartMedia.cs:73,
            // назначение источника :75)
            var reopened = host.MediaOk;
            host.MediaOk = true; // носитель открыт: видео или музыка (specs/player/sound.md, раздел 2)
            host.Media.Speed = host.SpeedFactor; // скорость операцией вида (T112s-c6d)
            // видео без звуковой дорожки (specs/player/sound.md, раздел 5): строка состояния
            // называет причину; в игре без имени файла, в отладке с именем
            if (host.VideoOk && !host.Media.HasAudio)
            {
                host.SetStatus(host.UiMode == UiMode.Game
                    ? "У видео нет звуковой дорожки."
                    : "У видео нет звуковой дорожки. " + Path.GetFileName(host.CurrentVideoFile ?? string.Empty));
            }

            // строка диагностики общего выхода (SW8): ветка и запрошенная позиция запоминаются
            // до ветвления — ветка restore обнуляет PendingRestore (T112w-d)
            var requestedRestore = host.PendingRestore;
            var branch = "open";
            if (host.PendingRestore.HasValue)
            {
                branch = "restore";
                // переключение ракурса (S13): восстановить позицию; носитель — по шагу автомата на
                // ступени Play (операция «применить шаг к носителю», C1c-2) или по прежнему состоянию
                // носителя вне её — не автоплей с нуля
                host.Media.Position = host.PendingRestore.Value;
                host.PendingRestore = null;
                host.SwitchingCamera = false; // часы призраков снова идут по позиции видео (S19)
                var resume = host.PendingResume;
                host.PendingResume = false;
                bool haltedAfterSwitch;
                if (host.Stage == Stage.Play)
                {
                    haltedAfterSwitch = Attempt.ApplyStepToCarrier(); // на ступени Play носитель следует шагу автомата; причина журнала не нужна: паузу ведёт шаг
                }
                else
                {
                    Attempt.ResumeOrHold(resume); // вне ступени Play: операция носителя с прежней причиной «смена ракурса» (T111f3-lite)
                    haltedAfterSwitch = !resume;
                }

                if (haltedAfterSwitch)
                {
                    host.Media.Pause();
                }
                else
                {
                    host.Media.Play();
                }
            }
            else if (reopened && host.RestartClockGuardUtc == DateTime.MinValue)
            {
                // Повторное или устаревшее событие переоткрытия (T112y-b2): слот восстановления
                // уже израсходован, а защита часов рестарта не ставилась (смена ракурса пишет
                // MinValue, переоткрытие музыки при «Сначала» — текущее время, RestartMedia).
                // Состояние носителя не меняется: позиция не откатывается, пауза и ноль
                // не ставятся на идущем треке
                branch = "dup";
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
                var holdAtZero = host.Stage == Stage.Play
                    ? Attempt.ApplyStepToCarrier()
                    : Attempt.HoldAtZero(host.Stage == Stage.PreGame
                        && (host.CurrentScreen == PreGameScreen.PreviewOffer
                            || host.CurrentScreen == PreGameScreen.PreviewDone));
                if (holdAtZero)
                {
                    branch = "hold";
                    host.Media.Pause();
                    host.Media.Position = TimeSpan.Zero;
                }
            }

            if (host.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && host.Media2Ok && host.VideoOk)
            {
                // второй вид — на время трека (S131): главный носитель мог восстановить
                // позицию после смены ракурса (PendingRestore выше); состояние пуска и паузы общее
                host.Media2.Position = host.Media.Position;
                if (host.Paused)
                {
                    host.Media2.Pause();
                }
                else
                {
                    host.Media2.Play();
                }
            }

            host.RestartDiag("музыка-открыта", "ветка=" + branch
                + " pendingRestore=" + (requestedRestore.HasValue
                    ? requestedRestore.Value.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                    : "нет")
                + " pos=" + host.Media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture));
            host.UpdatePlayButton();
        }

        internal void MediaFailed(string message)
        {
            host.SwitchingCamera = false;
            host.PendingRestore = null; // неудачное открытие завершает цепочку (T112y-b2-b): слот и намерение не восстановят устаревшую позицию следующим открытием
            host.PendingResume = false;
            host.Journal?.Note("event", "видео не открылось: " + message); // причина закрытия экранов ракурсов: строка хода называет только факт (B7c)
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
            host.Media2Ok = true;
            host.Media2.Speed = host.SpeedFactor; // скорость операцией вида (T112s-c6d)
            // позиция на время трека (S131): главный носитель мог уже уйти или стоять
            // на восстановленной после смены ракурса позиции
            host.Media2.Position = host.Media.Position;
            host.RestartDiag("второй-вид-открыт", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                + " файл=" + Path.GetFileName(host.CurrentVideoFile2 ?? string.Empty));
            if (host.Paused)
            {
                host.Media2.Pause();
            }
            else
            {
                host.Media2.Play();
            }
        }

        internal void Media2Failed(string message)
        {
            host.Media2Ok = false;
            host.SetStatus("Видео второго ракурса не открылось: " + message);
            // S133: без нужной камеры второй вид показывает призрак эталона под углом второй камеры;
            // слои игроков показывает правило окна, видны только в парной игре (S6, S7, T109ze-a5)
            host.Media2.Visible = false; // носитель скрыт операцией вида (T112s-c6d)
            secondScene.ShowSecondGhost(true); // призрак эталона второй сцены виден операцией вида (T112s-c6e)
            host.ShowSecondSceneLayers(); // слои игроков показываются только вдвоём (S6, S7, T109ze-a5)
        }

        internal void MediaEnded()
        {
            host.MediaEndedCount++; // счётчик для регрессии музыки (T98c)
            if (!host.VideoOk)
            {
                // конец файла музыки попытку не завершает (S4, T98c, specs/player/sound.md,
                // раздел 3): часы трека идут дальше резервными часами от точки конца файла с текущей
                // скоростью; итог показывает только конец движения (тик окна)
                host.MusicEndSeconds = host.Media.Position.TotalSeconds;
                host.MusicTailClock.Restart();
                host.MusicTailClock.SetRate(host.SpeedFactor);
                host.MusicEnded = true;
                return;
            }

            host.FinishPlayback(); // конец носителя: пауза и итог (T20, S28) — только у видео
        }

        // подготовленный звук (T106b): открытие ставит позицию на время трека (файл открывается
        // асинхронно, трек мог уйти), скорость файла вариантов всегда 1; неудача открытия
        // снимает подготовленный звук тем же методом ApplySpeedSound — носитель снова звучит
        internal void SpeedMediaOpened()
        {
            host.SpeedSoundOpened = true;
            host.SpeedSoundRetries = 0;
            host.SpeedMediaOpenedCount++;
            host.SpeedSoundFailMessage = null;
            var openedPath = host.SpeedMedia.Source?.LocalPath ?? host.SpeedMedia.Source?.ToString();
            if (host.SpeedSoundFailedFile != null && openedPath != null && host.SpeedSoundFailedFile == openedPath)
            {
                host.SpeedSoundFailedFile = null; // открылось после отметки неудачи: цель реабилитирована
            }

            if (host.SpeedSoundFile != null)
            {
                var expectedOpen = host.ClockSeconds() / host.SpeedSoundStep;
                host.SpeedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedOpen));
                host.RestartDiag("второй-открыт", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expectedOpen.ToString("0.000", CultureInfo.InvariantCulture)
                    + " speedStep=" + host.SpeedSoundStep.ToString("0.0", CultureInfo.InvariantCulture));
            }
        }

        internal void SpeedMediaFailed(string message)
        {
            host.SpeedMediaFailedCount++;
            // файл вариантов не открылся (S10): цель помечается неудачей, тот же метод
            // ApplySpeedSound снимает подготовленный звук — носитель снова звучит
            host.SpeedSoundFailedFile = host.SpeedSoundFile;
            host.SpeedSoundFailedStep = host.SpeedSoundStep;
            host.SpeedSoundFailMessage = message;
            host.SetStatus("Файл вариантов не открылся: " + message);
            host.ApplySpeedSound();
        }
    }
}
