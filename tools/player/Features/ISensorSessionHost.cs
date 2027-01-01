// Поверхность окна для контроллера сеанса сенсора (T111f8cv1) — отдельный файл по брифу.
// Члены — прежние имена и куски состояния окна, которые читают и пишут тела контроллера
// (OnModeChanged, OnTrackerChanged, OnSensorButton, StartAsync, StopAsync, WatchAttemptSession,
// RestartAttemptSessionAsync); MainWindow реализует интерфейс явно, по одной строке на член.
// Панели видов и сцены — операции показа ShowViews/ShowSceneView на узкой поверхности
// ISensorSessionView (правило 9 шаблона выноса, T112s-c7, T112s-c8a): типы окна в показе нет.
using System;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для контроллера сеанса сенсора (T111f8cv1). MainWindow
    /// реализует интерфейс явно; хост подаётся параметром метода (как solver.Solve(this)).</summary>
    internal interface ISensorSessionHost
    {
        // элементы окна: боксы режима и трекера (кнопка сенсора ушла в операции SetSensorButton*, T112s-c6f)
        ComboBox ModeBox { get; }
        ComboBox TrackerBox { get; }

        // режим окна (S16: игра либо сцена сенсора; AppMode — внутренний тип в AppMode.cs (T111f8mw10),
        // поэтому наружу идёт узкий флаг), сеанс сенсора, ключ трекера, Opts, журнал,
        // запись скелета сеанса, время последнего кадра сенсора
        bool SceneMode { get; set; }
        PlayerSession? Session { get; set; } // окно держит сеанс полем: прежний читатель отражением (FlowTutorialStepsTests)
        string SelectedKey { get; }
        Options Opts { get; }
        SessionJournal? Journal { get; }
        LiveRecorder? SessionRecorder { set; }
        DateTime LastSensorFrameUtc { set; }

        // операции окна: строка состояния, калибровка тела, часы воспроизведения, подписки кадров,
        // запись скелета сеанса, запись кнопкой, кнопка сенсора, индикатор сенсора, поверхность сцены
        void SetStatus(string text);
        void ResetBodyCalibration();
        void ResetReplayClock();
        void TrackFloorY(SkeletonFrame frame);
        void TrackReplayFrame(SkeletonFrame frame);
        void StopSessionRecorder();
        int StopRecorder();
        /// <summary>Индикатор сенсора и доступность «Перезаписать мерки»: реализует MainWindow через
        /// PreGameChrome.SetSensor; контроллеру класс вида не отдаётся (T112a2-a).</summary>
        void SetSensorIndicator(bool running);
        /// <summary>Доступность кнопки сенсора (sensorButton.IsEnabled): элемент остаётся у окна,
        /// контроллер зовёт операцию с данными (правило 9 шаблона, T112s-c6f).</summary>
        void SetSensorButtonEnabled(bool enabled);
        /// <summary>Текст кнопки сенсора (sensorButton.Content): элемент остаётся у окна,
        /// контроллер зовёт операцию с данными (правило 9 шаблона, T112s-c6f).</summary>
        void SetSensorButtonText(string text);
        /// <summary>Узкая поверхность фичи сцены: реализует SceneFeature явно; контроллер
        /// сбрасывает сырой пол при остановке сенсора (T112a2-a).</summary>
        ISceneActions SceneActions { get; }

        // фигура человека у призрака и второй сцены (S135, T109ze-a2): тот же канал, каким
        // фича попытки кормит холсты (game.SetGhostUser), чтобы человек исчезал в обеих сценах
        void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad);
    }
}
