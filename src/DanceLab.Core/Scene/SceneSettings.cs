using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Сцена комнаты (specs/player/trial-scene.md, Contract, S110): телевизор, пол, направление и точка
    /// игрока, результат последней проверки. Неизменяемый: With-методы возвращают копию.
    /// </summary>
    public sealed class SceneSettings
    {
        /// <summary>Диагональ по умолчанию, пока владелец не внёс свою; её же предлагает экран настройки.</summary>
        public const double DefaultDiagonalIn = 65.0;

        private static readonly IReadOnlyList<string> DefaultSensors = new[] { "kinect" };

        public SceneSettings(
            double diagonalIn,
            ScreenPlane? screen,
            FloorInfo? floor,
            double facingDeg,
            Vec3? playerStart,
            double checkErrorM,
            DateTime? calibratedUtc,
            DateTime? checkedUtc,
            IReadOnlyList<string>? sensors = null)
        {
            DiagonalIn = diagonalIn;
            Screen = screen;
            Floor = floor;
            FacingDeg = facingDeg;
            PlayerStart = playerStart;
            CheckErrorM = checkErrorM;
            CalibratedUtc = calibratedUtc;
            CheckedUtc = checkedUtc;
            Sensors = sensors == null ? DefaultSensors : new List<string>(sensors);
        }

        /// <summary>Диагональ телевизора в дюймах; внесена руками.</summary>
        public double DiagonalIn { get; }

        /// <summary>Экран в системе координат сенсора; null: полная настройка не сделана.</summary>
        public ScreenPlane? Screen { get; }

        /// <summary>Пол в системе координат сенсора; null: сенсор пола не дал.</summary>
        public FloorInfo? Floor { get; }

        /// <summary>Азимут корпуса игрока, стоящего лицом к экрану, в системе сенсора; NaN: ритуал не калибровал.</summary>
        public double FacingDeg { get; }

        /// <summary>Где стоял игрок (корень), м; null: ритуал не калибровал.</summary>
        public Vec3? PlayerStart { get; }

        /// <summary>Средняя ошибка последней проверки точек, м; NaN: проверки не было.</summary>
        public double CheckErrorM { get; }

        /// <summary>Когда настройка экрана удалась; null: не было.</summary>
        public DateTime? CalibratedUtc { get; }

        /// <summary>Когда была последняя проверка; null: не было.</summary>
        public DateTime? CheckedUtc { get; }

        /// <summary>Имена сенсоров комнаты; сейчас один элемент.</summary>
        public IReadOnlyList<string> Sensors { get; }

        /// <summary>Сцена без калибровки: диагональ по умолчанию, экран и пол неизвестны.</summary>
        public static SceneSettings Empty { get; } = new SceneSettings(
            DefaultDiagonalIn, null, null, double.NaN, null, double.NaN, null, null, null);

        public SceneSettings WithDiagonal(double diagonalIn)
        {
            return new SceneSettings(diagonalIn, Screen, Floor, FacingDeg, PlayerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors);
        }

        /// <summary>Экран после удачной полной настройки; utc — дата калибровки.</summary>
        public SceneSettings WithScreen(ScreenPlane screen, DateTime utc)
        {
            if (screen == null)
            {
                throw new ArgumentNullException(nameof(screen));
            }

            return new SceneSettings(DiagonalIn, screen, Floor, FacingDeg, PlayerStart, CheckErrorM, utc, CheckedUtc, Sensors);
        }

        public SceneSettings WithFloor(FloorInfo floor)
        {
            if (floor == null)
            {
                throw new ArgumentNullException(nameof(floor));
            }

            return new SceneSettings(DiagonalIn, Screen, floor, FacingDeg, PlayerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors);
        }

        /// <summary>Направление корпуса и точка игрока из ритуала «Три счёта».</summary>
        public SceneSettings WithFacing(double facingDeg, Vec3 playerStart)
        {
            return new SceneSettings(DiagonalIn, Screen, Floor, facingDeg, playerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors);
        }

        /// <summary>Результат проверки точек; utc — дата проверки.</summary>
        public SceneSettings WithCheck(double errorM, DateTime utc)
        {
            return new SceneSettings(DiagonalIn, Screen, Floor, FacingDeg, PlayerStart, errorM, CalibratedUtc, utc, Sensors);
        }
    }
}
