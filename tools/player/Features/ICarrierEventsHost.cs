// Интерфейс ICarrierEventsHost — вынесен из Features/CarrierEvents.cs без изменения состава
// членов (T112w-d, сценарий SW8): файл обработчиков стоял ровно на пределе 200 строк кода.
// MainWindow реализует интерфейс явно, члены окна остаются на месте.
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
}
