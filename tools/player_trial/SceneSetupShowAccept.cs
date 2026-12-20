using System;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>
    /// Приём показа на точку полной настройки сцены (specs/player/trial-scene.md, S112, T110s2;
    /// правило удержаний — specs/player/trial-gesture-menu.md, «Удержания в игре»): удержание
    /// копится, пока луч руки остановлен (PointingState.Still); в момент начала удержания
    /// запоминается направление точки остановки (StillShoulder → StillWrist); если остановка
    /// кончилась или направление точки остановки отошло от запомненного больше допуска дрейфа,
    /// удержание начинается заново. Показ принят, когда удержание длилось NeedHoldSec подряд.
    /// Показ на следующую точку принимается только после того, как рука сдвинулась
    /// (признак Still падал после приёма). Логика без окна: покрывается безоконным тестом.
    /// </summary>
    internal sealed class SceneSetupShowAccept
    {
        /// <summary>Сколько секунд рука держит остановку до приёма показа (specs/player/trial-settings.md,
        /// «Окно», T110ae2): окно держит его равным настройке и меняет на лету — накопленные
        /// секунды при смене порога сохраняются.</summary>
        public double NeedHoldSec { get; set; }

        private readonly double driftDeg;
        private double holdStartSec = -1.0;
        private Vec3? holdDirection;
        private bool movedAfterAccept = true;

        /// <param name="holdSec">Начальный порог удержания показа (окно держит его равным настройке).</param>
        /// <param name="driftDeg">Сдвиг направления точки остановки за удержание, с которого удержание начинается заново (S112: 3 градуса).</param>
        public SceneSetupShowAccept(double holdSec, double driftDeg)
        {
            NeedHoldSec = holdSec;
            this.driftDeg = driftDeg;
        }

        /// <summary>Накопленное удержание текущего показа, секунды (для кольца заполнения).</summary>
        public double HoldSec { get; private set; }

        /// <summary>Доля заполнения кольца: накопленное удержание к NeedHoldSec, 0..1.</summary>
        public double Progress => NeedHoldSec <= 0.0 ? 0.0 : Math.Min(HoldSec / NeedHoldSec, 1.0);

        /// <summary>Удержание сейчас копится.</summary>
        public bool Holding => holdStartSec >= 0.0;

        /// <summary>Показ с начала: удержание сброшено, рука «сдвинулась» — первую точку можно показывать сразу.</summary>
        public void Reset()
        {
            holdStartSec = -1.0;
            holdDirection = null;
            HoldSec = 0.0;
            movedAfterAccept = true;
        }

        /// <summary>Требовать сдвига руки до следующего показа (зовёт окно после приёма точки).</summary>
        public void RequireMove()
        {
            movedAfterAccept = false;
        }

        /// <summary>
        /// Кадр показа. tSec — часы настройки; still — признак остановки луча трекера жестов
        /// (ложь и когда указывающей руки нет); stopDirection — направление точки остановки
        /// (StillWrist − StillShoulder; когда still ложь, не читается). Возвращает истину один раз,
        /// когда удержание длилось NeedHoldSec; после приёма следующий показ ждёт сдвига руки.
        /// </summary>
        public bool Feed(double tSec, bool still, Vec3 stopDirection)
        {
            if (!still)
            {
                Cancel(); // рука сдвинулась или опущена: удержание начинается заново (S112)
                return false;
            }

            if (holdStartSec < 0.0)
            {
                if (!movedAfterAccept)
                {
                    return false; // показ этой точки принят: ждём, пока рука сдвинется с места
                }

                holdStartSec = tSec; // луч остановился: окно удержания начинается заново
                holdDirection = stopDirection;
                HoldSec = 0.0;
                return false;
            }

            if (AngleDeg(holdDirection!.Value, stopDirection) > driftDeg)
            {
                Cancel(); // точка остановки ушла от запомненного направления: удержание с начала (S112)
                return false;
            }

            HoldSec = tSec - holdStartSec;
            if (HoldSec < NeedHoldSec)
            {
                return false;
            }

            // показ принят: удержание сброшено, следующий показ ждёт сдвига руки (S112)
            holdStartSec = -1.0;
            holdDirection = null;
            HoldSec = 0.0;
            movedAfterAccept = false;
            return true;
        }

        /// <summary>Сброс удержания: счёт с нуля, рука «сдвинулась» — показ можно начинать заново сразу.</summary>
        private void Cancel()
        {
            holdStartSec = -1.0;
            holdDirection = null;
            HoldSec = 0.0;
            movedAfterAccept = true;
        }

        /// <summary>Угол между направлениями в градусах (0..180).</summary>
        public static double AngleDeg(Vec3 a, Vec3 b)
        {
            var dot = Vec3.Dot(a.Normalized(), b.Normalized());
            return Math.Acos(Math.Min(1.0, Math.Max(-1.0, dot))) * 180.0 / Math.PI;
        }
    }
}
