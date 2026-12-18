using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>Рука, указывающая на экран (specs/player/trial-gesture-menu.md, T74).</summary>
    public enum PointingHand
    {
        /// <summary>Курсор не показан.</summary>
        None,

        /// <summary>Указывает левая рука человека.</summary>
        Left,

        /// <summary>Указывает правая рука человека.</summary>
        Right,
    }

    /// <summary>Состояние наведения на одном кадре (specs/player/trial-gesture-menu.md, T74).</summary>
    public sealed class PointingState
    {
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible)
            : this(hand, yawRad, pitchRad, personVisible, default, default)
        {
        }

        /// <summary>
        /// Полный конструктор (specs/player/trial-scene.md, «Ядро: луч руки и курсор по сцене»):
        /// shoulder и wrist — плечо и запястье указывающей руки в системе сенсора, метры;
        /// рука не указывает — оба нулевые.
        /// </summary>
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible, Vec3 shoulder, Vec3 wrist)
        {
            Hand = hand;
            YawRad = yawRad;
            PitchRad = pitchRad;
            PersonVisible = personVisible;
            Shoulder = shoulder;
            Wrist = wrist;
        }

        /// <summary>Рука, указывающая на экран; None: курсор не показан.</summary>
        public PointingHand Hand { get; }

        /// <summary>Вбок от направления на центр экрана, к правой руке человека положительно.</summary>
        public double YawRad { get; }

        /// <summary>Вверх положительно.</summary>
        public double PitchRad { get; }

        /// <summary>Голова, оба плеча, оба локтя и оба запястья на месте.</summary>
        public bool PersonVisible { get; }

        /// <summary>Плечо указывающей руки в системе сенсора, метры; рука не указывает — нулевое.</summary>
        public Vec3 Shoulder { get; }

        /// <summary>Запястье указывающей руки в системе сенсора, метры; рука не указывает — нулевое.</summary>
        public Vec3 Wrist { get; }
    }

    /// <summary>Состояние жестов на одном кадре (specs/player/trial-gesture-menu.md, T74).</summary>
    public sealed class GestureFrame
    {
        public GestureFrame(PointingState pointing, bool nod, bool shake)
        {
            Pointing = pointing;
            Nod = nod;
            Shake = shake;
        }

        /// <summary>Наведение: рука и направление курсора.</summary>
        public PointingState Pointing { get; }

        /// <summary>На этом кадре распознан кивок.</summary>
        public bool Nod { get; }

        /// <summary>На этом кадре распознано покачивание.</summary>
        public bool Shake { get; }
    }

    /// <summary>
    /// Отслеживатель жестов (specs/player/trial-gesture-menu.md, T74): наведение руки на экран
    /// (углы плечо → запястье, удержание включения и выключения), кивок и покачивание головы
    /// относительно скользящей базы, пропуски кадров с запасом GraceSec. Кадры подаются по
    /// одному через Update.
    /// </summary>
    public sealed class GestureTracker
    {
        /// <summary>Центр экрана: там же, где сенсор, на этой высоте.</summary>
        public const double ScreenCenterHeightM = 1.20;

        /// <summary>Рука к экрану: угол плечо → запястье над горизонтом не ниже.</summary>
        public const double PointElevMinRad = -0.40;

        /// <summary>Рука к экрану: угол плечо → запястье над горизонтом не выше.</summary>
        public const double PointElevMaxRad = 0.75;

        /// <summary>Рука вытянута: плечо → запястье не короче.</summary>
        public const double ReachMinM = 0.45;

        /// <summary>Кисть вынесена к экрану: запястье ближе к сенсору, чем плечо, не меньше чем.</summary>
        public const double ForwardMinM = 0.10;

        /// <summary>Рука поднята столько, прежде чем появится курсор, секунды.</summary>
        public const double HoldOnSec = 0.25;

        /// <summary>Рука опущена столько, прежде чем курсор пропадёт, секунды.</summary>
        public const double HoldOffSec = 0.40;

        /// <summary>Вбок: такой угол ведёт курсор до края окна.</summary>
        public const double YawHalfRad = 0.70;

        /// <summary>Вверх: такой угол ведёт курсор до края окна.</summary>
        public const double PitchUpRad = 0.44;

        /// <summary>Вниз: такой угол ведёт курсор до края окна.</summary>
        public const double PitchDownRad = 0.35;

        /// <summary>Кивок: голова относительно базы опускается не меньше чем, метры.</summary>
        public const double NodMinM = 0.07;

        /// <summary>Покачивание: в каждую сторону не меньше чем, метры.</summary>
        public const double ShakeMinM = 0.07;

        /// <summary>Обе стороны покачивания в пределах этого времени, секунды.</summary>
        public const double ShakeWindowSec = 1.0;

        /// <summary>«Ровная голова»: постоянная времени скользящей базы, секунды.</summary>
        public const double BaselineSec = 1.5;

        /// <summary>Дальше этого от базы голова базу не сдвигает, метры.</summary>
        public const double BaselineFreezeM = 0.03;

        /// <summary>После кивка или покачивания новые жесты не распознаются, секунды.</summary>
        public const double CooldownSec = 0.8;

        /// <summary>Человека нет столько: полный сброс, секунды.</summary>
        public const double GraceSec = 0.5;

        private const double Epsilon = 1e-9;

        private double? _lastSec;
        private double? _absentSince;
        private double? _sinceL;
        private double? _sinceR;
        private PointingHand _hand = PointingHand.None;
        private double? _lastDirectedSec;
        private double _lastYaw;
        private double _lastPitch;
        private Vec3 _lastShoulder;
        private Vec3 _lastWrist;
        private double? _baseX;
        private double? _baseY;
        private bool _nodArmed = true;
        private bool _shakeArmed = true;
        private int _shakeSide;
        private double? _shakeSideSec;
        private double? _lastGestureSec;

        /// <summary>Полный сброс: наведение, база головы и взводы жестов возвращаются в исходное.</summary>
        public void Reset()
        {
            _lastSec = null;
            _absentSince = null;
            _sinceL = null;
            _sinceR = null;
            _hand = PointingHand.None;
            _lastDirectedSec = null;
            _lastYaw = 0.0;
            _lastPitch = 0.0;
            _lastShoulder = default;
            _lastWrist = default;
            _baseX = null;
            _baseY = null;
            _nodArmed = true;
            _shakeArmed = true;
            _shakeSide = 0;
            _shakeSideSec = null;
            _lastGestureSec = null;
        }

        /// <summary>Один кадр: pose null означает «человека нет».</summary>
        public GestureFrame Update(double tSec, ReconstructedPose? pose)
        {
            var head = pose?.Find("Head");
            var shoulderLeft = pose?.Find("ShoulderLeft");
            var shoulderRight = pose?.Find("ShoulderRight");
            var elbowLeft = pose?.Find("ElbowLeft");
            var elbowRight = pose?.Find("ElbowRight");
            var wristLeft = pose?.Find("WristLeft");
            var wristRight = pose?.Find("WristRight");
            var human = head != null && shoulderLeft != null && shoulderRight != null
                && elbowLeft != null && elbowRight != null && wristLeft != null && wristRight != null
                && head.Origin != JointOrigin.Invalid && shoulderLeft.Origin != JointOrigin.Invalid
                && shoulderRight.Origin != JointOrigin.Invalid && elbowLeft.Origin != JointOrigin.Invalid
                && elbowRight.Origin != JointOrigin.Invalid && wristLeft.Origin != JointOrigin.Invalid
                && wristRight.Origin != JointOrigin.Invalid;
            if (!human)
            {
                if (_absentSince == null)
                {
                    _absentSince = _lastSec ?? tSec;
                }

                if (tSec - _absentSince.Value > GraceSec)
                {
                    Reset();
                }

                return new GestureFrame(new PointingState(PointingHand.None, 0.0, 0.0, false), false, false);
            }

            var dt = _lastSec == null ? 0.0 : Math.Max(0.0, tSec - _lastSec.Value);
            _lastSec = tSec;
            _absentSince = null;

            // 1. Наведение: ровно одна рука направлена к экрану; опущенная рука держит курсор HoldOffSec.
            var dirL = Directed(shoulderLeft!, wristLeft!);
            var dirR = Directed(shoulderRight!, wristRight!);
            _sinceL = dirL ? (_sinceL ?? tSec) : null;
            _sinceR = dirR ? (_sinceR ?? tSec) : null;
            var hand = PointingHand.None;
            if (dirL != dirR)
            {
                var since = dirL ? _sinceL : _sinceR;
                if (since != null && tSec - since.Value >= HoldOnSec - Epsilon)
                {
                    hand = dirL ? PointingHand.Left : PointingHand.Right;
                    _lastDirectedSec = tSec;
                }
            }
            else if (!dirL && !dirR && _hand != PointingHand.None && _lastDirectedSec != null
                && tSec - _lastDirectedSec.Value <= HoldOffSec)
            {
                hand = _hand;
            }

            _hand = hand;
            var armDirected = hand == PointingHand.Left ? dirL : dirR;
            if (hand != PointingHand.None && armDirected)
            {
                var s = hand == PointingHand.Left ? shoulderLeft! : shoulderRight!;
                var w = hand == PointingHand.Left ? wristLeft! : wristRight!;
                (_lastYaw, _lastPitch) = Direction(s, w, shoulderLeft!, shoulderRight!);
                _lastShoulder = new Vec3(s.X, s.Y, s.Z);
                _lastWrist = new Vec3(w.X, w.Y, w.Z);
            }

            var pointing = new PointingState(
                hand,
                hand != PointingHand.None ? _lastYaw : 0.0,
                hand != PointingHand.None ? _lastPitch : 0.0,
                true,
                hand != PointingHand.None ? _lastShoulder : default,
                hand != PointingHand.None ? _lastWrist : default);

            // 2. Кивок и покачивание: голова относительно середины плеч и скользящей базы.
            var midX = (shoulderLeft!.X + shoulderRight!.X) / 2.0;
            var midY = (shoulderLeft.Y + shoulderRight.Y) / 2.0;
            var headX = head!.X - midX;
            var headY = head.Y - midY;
            double baseX;
            double baseY;
            if (_baseX == null || _baseY == null)
            {
                baseX = headX;
                baseY = headY;
                _baseX = baseX;
                _baseY = baseY;
            }
            else
            {
                baseX = _baseX.Value;
                baseY = _baseY.Value;
            }

            var baseDx = headX - baseX;
            var baseDy = headY - baseY;
            if (Math.Sqrt((baseDx * baseDx) + (baseDy * baseDy)) <= BaselineFreezeM)
            {
                var k = 1.0 - Math.Exp(-dt / BaselineSec);
                baseX += baseDx * k;
                baseY += baseDy * k;
                _baseX = baseX;
                _baseY = baseY;
            }

            var dx = headX - baseX;
            var dy = headY - baseY;
            var cooled = _lastGestureSec == null || tSec - _lastGestureSec.Value >= CooldownSec - Epsilon;
            var nod = false;
            var shake = false;
            if (_nodArmed && dy <= -NodMinM)
            {
                if (cooled)
                {
                    nod = true;
                    _lastGestureSec = tSec;
                }

                _nodArmed = false;
            }
            else if (!_nodArmed && dy >= -NodMinM / 2.0)
            {
                _nodArmed = true;
            }

            var side = dx >= ShakeMinM ? 1 : dx <= -ShakeMinM ? -1 : 0;
            if (side != 0)
            {
                if (_shakeArmed && _shakeSide != 0 && side != _shakeSide && _shakeSideSec != null
                    && tSec - _shakeSideSec.Value <= ShakeWindowSec)
                {
                    if (cooled)
                    {
                        shake = true;
                        _lastGestureSec = tSec;
                    }

                    _shakeArmed = false;
                    _shakeSide = 0;
                    _shakeSideSec = null;
                }
                else if (_shakeSide != side)
                {
                    _shakeSide = side;
                    _shakeSideSec = tSec;
                }
            }

            if (!_shakeArmed && Math.Abs(dx) <= ShakeMinM / 2.0)
            {
                _shakeArmed = true;
                _shakeSide = 0;
                _shakeSideSec = null;
            }

            return new GestureFrame(pointing, nod, shake);
        }

        /// <summary>Рука направлена к экрану: угол над горизонтом в пределах, вытянута, кисть ближе к сенсору.</summary>
        private static bool Directed(ReconstructedJoint s, ReconstructedJoint w)
        {
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;
            var elev = Math.Atan2(vY, Math.Sqrt((vX * vX) + (vZ * vZ)));
            var len = Math.Sqrt((vX * vX) + (vY * vY) + (vZ * vZ));
            return elev >= PointElevMinRad && elev <= PointElevMaxRad
                && len >= ReachMinM && (s.Z - w.Z) >= ForwardMinM;
        }

        /// <summary>
        /// Направление плечо → запястье против направления на центр экрана: yaw положителен, когда
        /// кисть ушла в сторону правой руки человека (знак через положение плеч), pitch — угол v
        /// над горизонтом минус угол d над горизонтом.
        /// </summary>
        private static (double YawRad, double PitchRad) Direction(
            ReconstructedJoint s, ReconstructedJoint w, ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            var dX = 0.0 - s.X;
            var dY = ScreenCenterHeightM - s.Y;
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
    }
}
