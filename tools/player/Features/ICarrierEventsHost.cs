// Интерфейс ICarrierEventsHost — вынесен из Features/CarrierEvents.cs без изменения состава
// членов (T112w-d, сценарий SW8): файл обработчиков стоял ровно на пределе 200 строк кода.
// Интерфейс реализует переходник CarrierWindowHost (T111f8mw4), члены окна остаются на месте.
using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для обработчиков событий носителей (T111f8ce1): всё, что тела
    /// читают и пишут у окна; имена — PascalCase варианты прежних членов окна (T112a5-a).
    /// Интерфейс реализует переходник
    /// CarrierWindowHost (T111f8mw4).</summary>
    internal interface ICarrierEventsHost
    {
        // виды носителей (T112s-c6d: MediaElement за поверхностью вида; видимость призрака
        // второго вида пишет ISecondSceneView.SecondGhostVisible, T112s-c6e)
        ICarrierView Media { get; } ICarrierView Media2 { get; }
        ICarrierView SpeedMedia { get; }
        void ShowSecondSceneLayers(); // слои игроков второй сцены (S6, T109ze-b2); видимость слоёв решает окно: только вдвоём (S6, S7, T109ze-a5)

        // флаги открытия носителей, скорость, флаги видео и режима экрана, имена файлов носителей
        // чтение MediaOk и защита часов добавлены T112y-b2: обработчик отличает первое открытие
        // загрузки от повторного (слот пуст, носитель уже открыт, защиты рестарта нет)
        bool MediaOk { get; set; }
        DateTime RestartClockGuardUtc { get; }
        bool Media2Ok { get; set; }
        bool VideoOk { get; }
        double SpeedFactor { get; }
        UiMode UiMode { get; }
        string? CurrentVideoFile { get; } string? CurrentVideoFile2 { get; }

        // восстановление позиции после смены ракурса, ступень, текущий экран до игры, пауза, число видов
        TimeSpan? PendingRestore { get; set; }
        bool PendingResume { get; set; }
        bool SwitchingCamera { set; }
        Stage Stage { get; }
        PreGameScreen CurrentScreen { get; }
        bool Paused { get; }
        int ViewCount { get; }

        // журнал и игровой экран (экраны ракурсов на паузе)
        SessionJournal? Journal { get; }
        bool PauseCameraOpen { get; } bool PauseViewsOpen { get; }

        // конец музыки и конец носителя
        int MediaEndedCount { get; set; }
        double MusicEndSeconds { set; } bool MusicEnded { set; }
        IMusicClock MusicTailClock { get; }

        // подготовленный звук игровых ступеней скорости
        bool SpeedSoundOpened { set; }
        int SpeedSoundRetries { set; }
        int SpeedMediaOpenedCount { get; set; }
        int SpeedMediaFailedCount { get; set; }
        string? SpeedSoundFailMessage { set; }
        string? SpeedSoundFailedFile { get; set; }
        double SpeedSoundFailedStep { set; }
        string? SpeedSoundFile { get; }
        double SpeedSoundStep { get; }

        // операции окна: строка состояния, диагностика рестарта, часы окна, кнопка пуска,
        // закрытие экранов ракурсов, конец носителя, подготовленный звук
        void SetStatus(string text);
        void RestartDiag(string who, string extra);
        void UpdatePlayButton();
        double ClockSeconds();
        void ClosePauseCameraScreens();
        void PauseScreensClosedByWindow();
        void FinishPlayback();
        void ApplySpeedSound();
    }
}
