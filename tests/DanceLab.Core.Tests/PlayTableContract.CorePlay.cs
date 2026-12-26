// T111f3a2+этап B (B2, B1, B3, B5, B4): буквальный список строк таблицы ступени Play — данные для
// PlayTableTests (specs/player/play-states.md, «Таблица переходов ступени Play»;
// изменение specs/player/architecture-change.md): 244 строки канонического вида
// «шаг | вид[:цель] | [условие] действие -> исход» (у безусловного
// варианта скобок нет) и заполнители ключей-префиксов составных целей; тела массивов
// дословные, собраны ведущим из таблицы контракта, меняются только вместе с таблицей
// ядра: с B2 семейство рестарта и старта, с B1 и B3 плей/пауза, продолжение с паузы,
// тик «Приготовиться» и поза остановки, с B5 экраны ракурсов паузы и выбор ракурса,
// с B4 показ и конец носителя — вариантами с условиями.
// С B7c событие PauseScreensClosed (окно закрыло экраны паузы само) ведёт с шагов экранов в
// меню паузы.
// С B8 у каждой строки ровно одна цель: запасные исходы и составные цели сняты.
// С T111f11a ступень скорости голосом и полосой — Press Speed: на шагах до попытки и
// показа, цель тот же шаг (specs/player/commands-change.md).

using DanceLab.Core.Flow;
using System.Linq;

namespace DanceLab.Core.Tests
{
    /// <summary>Буквальный список строк ступени Play из контракта — второй копии
    /// нет (принцип 7): сверяется тестом PlayTableTests.</summary>
internal static partial class PlayTableContract
    {

        /// <summary>Заполнители канонического вида ключей-префиксов составных целей.</summary>
        internal static readonly (string Prefix, string View)[] TargetViews =
        {
            (Targets.PauseCameraPrefix, "PauseCamera:<cNN>"),
            (Targets.PauseSecondPrefix, "PauseSecond:<n>"),
            (Targets.PauseViewsCountPrefix, "PauseViewsCount:<n>"),
            (Targets.CameraPrefix, "Camera:<cNN>"),
            (Targets.SpeedPrefix, "Speed:<значение>"), // T111f11a
        };

        /// <summary>Строки шагов ядра: WaitStartPose, Countdown, Prepare, Playing.</summary>
        private static readonly string[] CorePlay =
        {
            "WaitStartPose | Restart | [GateWanted] RestartHeld -> WaitStartPose",
            "WaitStartPose | Restart | [CountdownRunning] RestartCountdown -> Countdown",
            "WaitStartPose | Restart | Restart -> Playing",
            "WaitStartPose | Start | [GateWanted] StartHeld -> WaitStartPose",
            "WaitStartPose | Start | Start -> Countdown",
            "WaitStartPose | ToTracks | LeaveAttempt -> PreGame.Menu",
            "WaitStartPose | StartPoseHeld | CountdownRestart -> Countdown",
            "WaitStartPose | Press:Camera:<cNN> | SwitchAngle -> WaitStartPose",
            "WaitStartPose | Press:PauseViewsCount:<n> | PauseViewsCount -> WaitStartPose",
            "WaitStartPose | Press:Speed:<значение> | Speed: -> WaitStartPose", // T111f11a
            "Countdown | Restart | [GateWanted] RestartHeld -> WaitStartPose",
            "Countdown | Restart | [CountdownRunning] RestartCountdown -> Countdown",
            "Countdown | Restart | Restart -> Playing",
            "Countdown | Start | [GateWanted] StartHeld -> WaitStartPose",
            "Countdown | Start | Start -> Countdown",
            "Countdown | ToTracks | LeaveAttempt -> PreGame.Menu",
            "Countdown | CountdownTick | [CountdownNotLastTick] CountdownTickStep -> Countdown",
            "Countdown | CountdownTick | CountdownEnd -> Playing",
            "Countdown | PlaybackEnded | AttemptFinish -> Final",
            "Countdown | Press:Speed:<значение> | Speed: -> Countdown", // T111f11a
            "Prepare | Restart | [GateWanted] RestartHeld -> WaitStartPose",
            "Prepare | Restart | [CountdownRunning] RestartCountdown -> Countdown",
            "Prepare | Restart | Restart -> Playing",
            "Prepare | Start | [GateWanted] StartHeld -> WaitStartPose",
            "Prepare | Start | Start -> Countdown",
            "Prepare | ToTracks | LeaveAttempt -> PreGame.Menu",
            "Prepare | CountdownTick | [CountdownNotLastTick] CountdownTickStep -> Prepare",
            "Prepare | CountdownTick | [CarrierClosed] PrepareEndHalted -> Paused",
            "Prepare | CountdownTick | [MusicEnded] PrepareEndTail -> Playing",
            "Prepare | CountdownTick | [CarrierAtEnd] PrepareEndRestart -> Playing",
            "Prepare | CountdownTick | PrepareEnd -> Playing",
            "Prepare | PlaybackEnded | AttemptFinish -> Final",
            "Prepare | Press:Speed:<значение> | Speed: -> Prepare", // T111f11a
            "Playing | Press:PlayPause | [CarrierOpen] Pause -> PauseMenu",
            "Playing | Restart | [GateWanted] RestartHeld -> WaitStartPose",
            "Playing | Restart | [CountdownRunning] RestartCountdown -> Countdown",
            "Playing | Restart | Restart -> Playing",
            "Playing | Start | [GateWanted] StartHeld -> WaitStartPose",
            "Playing | Start | Start -> Countdown",
            "Playing | Press:PauseCameraScreen | [CameraScreensOnPlay] PauseAndOpenPauseCamera -> PauseCamera",
            "Playing | ToTracks | LeaveAttempt -> PreGame.Menu",
            "Playing | StopPoseFired | [CarrierOpen] PauseByStopPose -> PauseMenu.Stop",
            "Playing | PlaybackEnded | AttemptFinish -> Final",
            "Playing | Press:Speed:<значение> | Speed: -> Playing", // T111f11a
        };

        /// <summary>Ожидаемые строки 14 шагов — буквальный список контракта (244 строки).</summary>
        internal static string[] Expected =>
            CorePlay.Concat(PauseScreens).Concat(AngleScreens).Concat(FinalPreview).ToArray();
    }
}
