// SceneSetup/SceneSetupState.cs — держатель состояния полной настройки сцены (T111f8mw9):
// этап, выбранная точка и показы, часы и круг настройки, центр и правило приёма показа,
// константы настройки и точки калибровки. Вынесено из MainWindow.cs и MainWindow.Solver.cs;
// окно создаёт держатель вместе с собой, читатели обращаются к держателю напрямую.
using System.Collections.Generic;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed class SceneSetupState
    {
        /// <summary>Точки калибровки в долях игрового поля в порядке показа (S112, T110s2):
        /// центр, левая верхняя, правая верхняя, правая нижняя, левая нижняя; отступ 0,15 на глаз.</summary>
        public static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Сдвиг направления точки остановки за удержание больше этого — удержание
        /// начинается заново, градусы (S112, на глаз). Порог удержания показа — время
        /// удержания из настроек (specs/player/settings.md, S1, T110ae2); прежняя
        /// константа SceneSetupRayHoldSec удалена.</summary>
        public const double SceneSetupHoldDriftDeg = 3.0;

        /// <summary>Сколько секунд игрок непрерывно стоит в зоне места, чтобы начались показы
        /// (S128, на глаз; T110af3b).</summary>
        public const double SetupPlaceSettleSec = 1.0;

        /// <summary>Сколько кругов настройки отводится; дальше — «Точность низка» (S113, на глаз; T110af3b).</summary>
        public const int SetupMaxRounds = 2;

        /// <summary>Задержка кива без выбранной кнопки на шаге «Точность низка» (S130, на глаз):
        /// сразу после показа игрок ещё двигается (T110af3b).</summary>
        public const double AccuracyLowNodDelaySec = 1.5;

        /// <summary>Сколько секунд держится строка «Поправка внесена…» перед вторым кругом (S113, на глаз).</summary>
        public const double SceneSetupPauseSec = 4.0;

        /// <summary>Сколько секунд шаг итога настройки ждёт кивок или кнопку «Готов»,
        /// потом меню открывается само (S126, T110ac).</summary>
        public const double SceneSetupDoneSec = 4.0;

        /// <summary>Полная настройка идёт (S112, T109t2).</summary>
        public bool SceneSetupActive { get; set; }

        public SceneSetupStage Stage { get; set; } = SceneSetupStage.Diagonal;

        /// <summary>Диагональ выбранного шага полной настройки, дюймы; до «Дальше ›» — null.</summary>
        public double? SceneSetupDiagonal { get; set; }

        /// <summary>Место круга, показы которого идут или в зону которого игра требует сместиться
        /// (S113, S128, T110af3b).</summary>
        public SceneSetupPlace Place { get; set; } = SceneSetupPlace.Center;

        /// <summary>Номер подсвеченной точки места, 0..4 (S112).</summary>
        public int SceneSetupPoint { get; set; }

        /// <summary>Экран прошлого решения: действует после поправки (S113).</summary>
        public ScreenPlane? SceneSetupSolved { get; set; }

        /// <summary>Среднее смещение показов прошлого сошедшегося места, м (S113).</summary>
        public double SceneSetupLastMeanM { get; set; } = double.NaN;

        /// <summary>Центр настройки (S128, T110af3b): X и Z середины плеч игрока, среднее по
        /// принятым показам центра первого круга; не определён — NaN.</summary>
        public double SceneSetupCenterX { get; set; } = double.NaN;

        /// <summary>Z центра настройки (S128, T110af3b); не определён — NaN.</summary>
        public double SceneSetupCenterZ { get; set; } = double.NaN;

        /// <summary>Середины плеч кадров принятых показов центра первого круга (S128, T110af3b):
        /// по пяти пробам после показов считается центр; показы места сброшены — пробы тоже.</summary>
        public List<(double X, double Z)> SceneSetupCenterSamples { get; } = new();

        /// <summary>Строка состояния шага показов зовёт вернуться в зону (S128, T110af3b):
        /// игрок вернулся — строка снова «Точка N из 5».</summary>
        public bool SceneSetupZoneAsked { get; set; }

        /// <summary>Момент открытия шага «Точность низка» на часах настройки (S130, T110af3b):
        /// от него ведётся задержка кива без выбранной кнопки; шага нет — NaN.</summary>
        public double SceneSetupAccuracyLowOpenedAt { get; set; } = double.NaN;

        /// <summary>До каких часов настройки держится строка результата перед вторым кругом;
        /// паузы нет — −1 (S113).</summary>
        public double SceneSetupPauseUntil { get; set; } = -1.0;

        /// <summary>Часы полной настройки для трекера луча и удержаний, секунды.</summary>
        public double SceneSetupClock { get; set; }

        /// <summary>Круг настройки, 1..SetupMaxRounds (S113, T110af3b): круг — три места, центр, лево, право.</summary>
        public int SceneSetupRound { get; set; } = 1;

        /// <summary>Правило приёма показа (S112, T110s2): удержание при остановке, дрейф, сдвиг
        /// руки; порог из настройки задаёт конструктор (T110ae2). Умолчание удержания приходит
        /// при сборке параметром конструктора (T112s-b6-b).</summary>
        public SceneSetupShowAccept SceneSetupAccept { get; }

        public SceneSetupState(double acceptHoldSec = TuningSettings.DefaultHoldSec)
        {
            SceneSetupAccept = new SceneSetupShowAccept(acceptHoldSec, SceneSetupHoldDriftDeg);
        }

        /// <summary>Принятые показы всех мест по порядку (S113): показы копятся, решатель идёт по всем сразу.</summary>
        public List<ScreenAim> Aims { get; } = new();

        /// <summary>Принятые показы текущего места (S113): сбрасываются, когда решатель не сошёлся.</summary>
        public List<ScreenAim> PassAims { get; } = new();

        /// <summary>Экран, действовавший в текущем месте: начальное приближение решателя (S112).</summary>
        public ScreenPlane? Acting { get; set; }
    }
}
