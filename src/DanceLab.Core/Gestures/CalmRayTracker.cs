// Спокойный луч указания (T110h, T110h3, T110h4): связка сглаживания, заморозки,
// точки остановки и покоя курсора с выданным лучом. Вынесено из GestureTracker
// при дроблении файла (T111f8, задача T111f8sa1).
using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Спокойный луч указания (specs/player/trial-gesture-menu.md, T110h; луч указания —
    /// specs/player/trial-scene-change.md, S127): направление луча (азимут и угол над
    /// горизонтом), точка глаз (начало луча) и длина луча проходят фильтр One Euro
    /// (RaySmoother), затем заморозку с полосой (CursorFreeze); параллельно считаются
    /// признак остановки и точка остановки (StillPointDetector) и покой курсора (CursorCalm) —
    /// в покое выданное направление подтягивается к сглаженному не быстрее PullSpeedDegPerSec.
    /// Смена указывающей руки и потеря руки сбрасывают ступени успокоения.
    /// </summary>
    internal sealed class CalmRayTracker
    {
        /// <summary>
        /// Высота центра экрана в системе сенсора для углов наведения (specs/player/trial-gesture-menu.md,
        /// направление d); курсор считается по лучу руки на экран сцены (specs/player/trial-scene.md, S115).
        /// </summary>
        private const double CenterHeightM = 1.20;

        private readonly double _pullSpeedDegPerSec;
        private readonly RaySmoother _smoother;
        private readonly CursorFreeze _freeze;
        private readonly StillPointDetector _stillDetector;
        private readonly CursorCalm _cursorCalm;

        /// <summary>Выданное направление прошлого кадра (азимут и угол, градусы) — вход покоя курсора (T110h4).</summary>
        private double _issuedAz;
        private double _issuedEl;
        private PointingHand _calmHand = PointingHand.None;
        private bool _lastStill;
        private Vec3 _lastStillOrigin;
        private Vec3 _lastStillTip;
        private double _lastYaw;
        private double _lastPitch;
        private Vec3 _lastOrigin;
        private Vec3 _lastTip;

        /// <summary>Параметры фильтров, заморозки, остановки и покоя — из констант GestureTracker (T110h3, T110h4).</summary>
        public CalmRayTracker(
            double smoothMinCutoffHz, double smoothBeta, double smoothDerivativeCutoffHz,
            double stillDeadbandDeg, double stillDeadbandM,
            double stillSpeedDegPerSec, double stillHoldSec, double stillMeanSec,
            double pullSpeedDegPerSec, double pullEnterSpeedDegPerSec,
            double pullExitSpeedDegPerSec, double pullExitHoldSec, double pullExitLagDeg)
        {
            _pullSpeedDegPerSec = pullSpeedDegPerSec;
            _smoother = new RaySmoother(smoothMinCutoffHz, smoothBeta, smoothDerivativeCutoffHz);
            _freeze = new CursorFreeze(stillDeadbandDeg, stillDeadbandM);
            _stillDetector = new StillPointDetector(stillSpeedDegPerSec, stillHoldSec, stillMeanSec);
            _cursorCalm = new CursorCalm(
                pullEnterSpeedDegPerSec, pullExitSpeedDegPerSec, pullExitHoldSec, pullExitLagDeg);
        }

        /// <summary>Успокоенное направление выданного луча: yaw, радианы (вбок от направления на центр экрана, к правой руке человека положительно).</summary>
        public double YawRad => _lastYaw;

        /// <summary>Успокоенное направление выданного луча: pitch, радианы (вверх положительно).</summary>
        public double PitchRad => _lastPitch;

        /// <summary>Выданное начало луча (точка глаз), система сенсора, метры.</summary>
        public Vec3 Origin => _lastOrigin;

        /// <summary>Выданный конец луча: Origin плюс выданное направление, умноженное на сглаженную длину луча.</summary>
        public Vec3 Tip => _lastTip;

        /// <summary>Луч остановлен: скорость сглаженного направления ниже StillSpeedDegPerSec дольше StillHoldSec (T110h3).</summary>
        public bool Still => _lastStill;

        /// <summary>Начало луча точки остановки — текущее сглаженное значение кадра, метры; луч не остановлен — нулевое (T110h3).</summary>
        public Vec3 StillOrigin => _lastStillOrigin;

        /// <summary>Конец луча точки остановки: начало точки остановки плюс среднее по кадрам остановки направление, умноженное на текущую сглаженную длину луча; луч не остановлен — нулевое (T110h3).</summary>
        public Vec3 StillTip => _lastStillTip;

        /// <summary>Полный сброс: ступени успокоения и выданный луч возвращаются в исходное.</summary>
        public void Reset()
        {
            _lastYaw = 0.0;
            _lastPitch = 0.0;
            _lastOrigin = default;
            _lastTip = default;
            _smoother.Reset();
            _freeze.Reset();
            _stillDetector.Reset();
            _cursorCalm.Reset();
            _issuedAz = 0.0;
            _issuedEl = 0.0;
            _calmHand = PointingHand.None;
            _lastStill = false;
            _lastStillOrigin = default;
            _lastStillTip = default;
        }

        /// <summary>
        /// Указывающая рука потеряна (Hand стало None после HoldOffSec): ступени успокоения
        /// сбрасываются, как при смене руки, — следующий подъём руки будет первым кадром
        /// наведения (T110h3, первый контур). Покой курсора сбрасывается тоже (T110h4).
        /// </summary>
        public void DropHand(PointingHand hand)
        {
            if (hand == PointingHand.None && _calmHand != PointingHand.None)
            {
                _calmHand = PointingHand.None;
                _smoother.Reset();
                _freeze.Reset();
                _stillDetector.Reset();
                _cursorCalm.Reset();
                _issuedAz = 0.0;
                _issuedEl = 0.0;
                _lastStill = false;
                _lastStillOrigin = default;
                _lastStillTip = default;
            }
        }

        /// <summary>
        /// Один кадр наведения: рука указывает и направлена к экрану (armDirected); в остальных
        /// кадрах состояние не меняется. Сырой луч кадра (rawOrigin, rawTip) проходит ступени
        /// успокоения: в покое выданный луч подтягивается к сглаженному не быстрее
        /// PullSpeedDegPerSec (T110h4), в движении идёт по краю полосы заморозки.
        /// </summary>
        public void Update(
            double tSec, double dt, PointingHand hand, bool armDirected, Vec3 rawOrigin, Vec3 rawTip,
            ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            if (hand != PointingHand.None && armDirected)
            {
                if (hand != _calmHand)
                {
                    // Новое наведение (или смена руки): фильтр, заморозка, признак остановки
                    // и покой курсора с начала (T110h4).
                    _calmHand = hand;
                    _smoother.Reset();
                    _freeze.Reset();
                    _stillDetector.Reset();
                    _cursorCalm.Reset();
                    _issuedAz = 0.0;
                    _issuedEl = 0.0;
                }

                var v = rawTip - rawOrigin;
                var rawAz = Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
                var rawEl = Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
                var fresh = !_smoother.Started;
                var sample = _smoother.Filter(tSec, rawAz, rawEl, rawOrigin, v.Length);
                // Покой курсора считается до шага выданного направления: по сглаженному кадра
                // и выданному направлению прошлого кадра (отставание — до подтягивания, T110h4).
                var calm = _cursorCalm.Feed(sample.AzimuthDeg, sample.ElevationDeg, _issuedAz, _issuedEl, dt);
                var frozen = _freeze.Feed(
                    sample.AzimuthDeg, sample.ElevationDeg, sample.Origin,
                    calm, _pullSpeedDegPerSec * dt);
                _issuedAz = frozen.AzimuthDeg;
                _issuedEl = frozen.ElevationDeg;
                var still = _stillDetector.Feed(
                    tSec, dt, sample.AzimuthDeg, sample.ElevationDeg, sample.Origin, sample.LengthM);
                if (fresh)
                {
                    // Первый кадр наведения: луч наружу равен сырому, без разгона фильтра.
                    _lastOrigin = rawOrigin;
                    _lastTip = rawTip;
                    _lastStill = false;
                    _lastStillOrigin = default;
                    _lastStillTip = default;
                }
                else
                {
                    // Наружу идут выданные заморозкой начало луча (точка глаз) и направление;
                    // кончик восстанавливается по выданному направлению и сглаженной длине луча.
                    // Признак остановки и точка остановки на выданный луч не влияют (T110h3).
                    _lastOrigin = frozen.Origin;
                    _lastTip = frozen.Origin
                        + (DirectionVector(frozen.AzimuthDeg, frozen.ElevationDeg) * sample.LengthM);
                    _lastStill = still.Still;
                    if (still.Still)
                    {
                        _lastStillOrigin = still.AnchorOrigin;
                        _lastStillTip = still.AnchorOrigin
                            + (DirectionVector(still.AnchorAzimuthDeg, still.AnchorElevationDeg) * still.AnchorLengthM);
                    }
                    else
                    {
                        _lastStillOrigin = default;
                        _lastStillTip = default;
                    }
                }

                (_lastYaw, _lastPitch) = Direction(_lastOrigin, _lastTip, shoulderLeft, shoulderRight);
            }
        }

        /// <summary>
        /// Направление плечо → запястье против направления на центр экрана: yaw положителен, когда
        /// кисть ушла в сторону правой руки человека (знак через положение плеч), pitch — угол v
        /// над горизонтом минус угол d над горизонтом.
        /// </summary>
        private static (double YawRad, double PitchRad) Direction(
            ReconstructedJoint s, ReconstructedJoint w, ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            return Direction(new Vec3(s.X, s.Y, s.Z), new Vec3(w.X, w.Y, w.Z), shoulderLeft, shoulderRight);
        }

        private static (double YawRad, double PitchRad) Direction(
            Vec3 s, Vec3 w, ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            var dX = 0.0 - s.X;
            var dY = CenterHeightM - s.Y;
            var dZ = 0.0 - s.Z;
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;

            var dhX = dX;
            var dhZ = dZ;
            var vhX = vX;
            var vhZ = vZ;
            var dhLen = Math.Sqrt((dhX * dhX) + (dhZ * dhZ));
            var vhLen = Math.Sqrt((vhX * vhX) + (vhZ * vhZ));
            var sideX = shoulderRight.X - shoulderLeft.X;
            var sideZ = shoulderRight.Z - shoulderLeft.Z;

            var yaw = 0.0;
            if (dhLen > 1e-6 && vhLen > 1e-6)
            {
                var cosA = Clamp(((dhX * vhX) + (dhZ * vhZ)) / (dhLen * vhLen), -1.0, 1.0);
                var signV = Math.Sign((dhZ * vhX) - (dhX * vhZ));
                var signL = Math.Sign((dhZ * sideX) - (dhX * sideZ));
                yaw = Math.Acos(cosA) * signV * signL;
            }

            var pitch = Math.Atan2(vY, vhLen) - Math.Atan2(dY, dhLen);
            return (yaw, pitch);
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        /// <summary>
        /// Единичный вектор направления по азимуту и углу над горизонтом (градусы): азимут 0 —
        /// к экрану (от сенсора, вдоль −Z), положительный — к +X; соответствуют Atan2(vX, −vZ)
        /// и Atan2(vY, горизонтальная длина).
        /// </summary>
        private static Vec3 DirectionVector(double azimuthDeg, double elevationDeg)
        {
            var az = azimuthDeg * Math.PI / 180.0;
            var el = elevationDeg * Math.PI / 180.0;
            var cosEl = Math.Cos(el);
            return new Vec3(cosEl * Math.Sin(az), Math.Sin(el), -cosEl * Math.Cos(az));
        }
    }
}
