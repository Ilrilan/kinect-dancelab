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
            IReadOnlyList<string>? sensors = null,
            double? sensorHeightManualM = null)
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
            SensorHeightManualM = sensorHeightManualM;
        }

        /// <summary>Диагональ телевизора в дюймах; внесена руками.</summary>
        public double DiagonalIn { get; }

        /// <summary>Экран в системе координат сенсора; null: полная настройка не сделана.</summary>
        public ScreenPlane? Screen { get; }

        /// <summary>Пол в системе координат сенсора; null: сенсор пола не дал. Когда высота
        /// внесена руками (S133), SensorHeightM равен внесённой, наклон и крен — от сенсора.</summary>
        public FloorInfo? Floor { get; }

        /// <summary>Высота сенсора от пола до середины камеры, внесённая руками (S133), м;
        /// null: не внесена — пол по сенсору. Хранится в файле сцены и входит в версии.</summary>
        public double? SensorHeightManualM { get; }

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
            return new SceneSettings(diagonalIn, Screen, Floor, FacingDeg, PlayerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors, SensorHeightManualM);
        }

        /// <summary>Экран после удачной полной настройки; utc — дата калибровки.</summary>
        public SceneSettings WithScreen(ScreenPlane screen, DateTime utc)
        {
            if (screen == null)
            {
                throw new ArgumentNullException(nameof(screen));
            }

            return new SceneSettings(DiagonalIn, screen, Floor, FacingDeg, PlayerStart, CheckErrorM, utc, CheckedUtc, Sensors, SensorHeightManualM);
        }

        public SceneSettings WithFloor(FloorInfo floor)
        {
            if (floor == null)
            {
                throw new ArgumentNullException(nameof(floor));
            }

            return new SceneSettings(DiagonalIn, Screen, floor, FacingDeg, PlayerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors, SensorHeightManualM);
        }

        /// <summary>Высота сенсора, внесённая руками (S133); null — «по сенсору». Сам пол не
        /// меняет: высоту пола пишет окно вместе с внесением (FloorGeometry.WithManualHeight).</summary>
        public SceneSettings WithSensorHeightManual(double? sensorHeightManualM)
        {
            return new SceneSettings(DiagonalIn, Screen, Floor, FacingDeg, PlayerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors, sensorHeightManualM);
        }

        /// <summary>Направление корпуса и точка игрока из ритуала «Три счёта».</summary>
        public SceneSettings WithFacing(double facingDeg, Vec3 playerStart)
        {
            return new SceneSettings(DiagonalIn, Screen, Floor, facingDeg, playerStart, CheckErrorM, CalibratedUtc, CheckedUtc, Sensors, SensorHeightManualM);
        }

        /// <summary>Результат проверки точек; utc — дата проверки.</summary>
        public SceneSettings WithCheck(double errorM, DateTime utc)
        {
            return new SceneSettings(DiagonalIn, Screen, Floor, FacingDeg, PlayerStart, errorM, CalibratedUtc, utc, Sensors, SensorHeightManualM);
        }

        /// <summary>На глаз: экран по предположению в 2,5 м перед точкой игрока (S120).</summary>
        public const double AssumedDistanceM = 2.5;

        /// <summary>На глаз: центр экрана по предположению в метре над полом (S120).</summary>
        public const double AssumedCenterHeightM = 1.0;

        /// <summary>
        /// Экран по предположению (S120, T110a): вертикальный (наклон 0), перпендикулярно
        /// направлению корпуса игрока, в AssumedDistanceM метрах перед точкой, где он стоял;
        /// центр по горизонтали на луче направления корпуса, по высоте на −Floor.SensorHeightM +
        /// AssumedCenterHeightM; нормаль смотрит на игрока (YawDeg = FacingDeg + 180, приведено
        /// к промежутку от −180 включительно до 180 не включительно); стороны из DiagonalIn и
        /// ScreenSolver.Aspect, как GestureDemo.DemoScene(). Направление корпуса d = (sin F; 0;
        /// cos F), F = FacingDeg в радианах (договорённость ритуала: азимут atan2(x, z) переда
        /// торса, вперёд вдоль оси Z сенсора, положительный поворот к оси X). Сцену не меняет:
        /// Screen остаётся null. null, пока нет пола, точки игрока или направления корпуса
        /// (FacingDeg NaN). Хранилище не пишется: экран по предположению в сцену не попадает.
        /// </summary>
        public ScreenPlane? AssumedScreen()
        {
            if (Floor == null || PlayerStart == null || double.IsNaN(FacingDeg))
            {
                return null;
            }

            var facingRad = FacingDeg * Math.PI / 180.0;
            var centerX = PlayerStart.Value.X + (AssumedDistanceM * Math.Sin(facingRad));
            var centerZ = PlayerStart.Value.Z + (AssumedDistanceM * Math.Cos(facingRad));
            var centerY = -Floor!.SensorHeightM + AssumedCenterHeightM;
            var diagonalM = DiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            // Нормализация v = FacingDeg + 180 к промежутку [−180; 180): 360 → 0, 270 → −90, 180 → −180.
            var yawRaw = FacingDeg + 180.0;
            var yawDeg = yawRaw - (360.0 * Math.Floor((yawRaw + 180.0) / 360.0));
            return new ScreenPlane(new Vec3(centerX, centerY, centerZ), yawDeg, 0.0, widthM, heightM);
        }
    }
}
