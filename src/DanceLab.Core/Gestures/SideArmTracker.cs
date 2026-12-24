// Подтверждение второй рукой в сторону (S152, T110ah1).
// Вынесено из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Подтверждение второй рукой в сторону (specs/player/trial-gesture-menu-change.md,
    /// S152, T110ah1): пока одна рука указывает на экран, вторая (противоположная
    /// указывающей), отведённая от тела вбок и вытянутая, подтверждает — как кивок. Жест
    /// засчитывается один раз, когда рука непрерывно в стороне не меньше SideArmSettleSec;
    /// чтобы подтвердить снова, руку опускают (угол меньше SideArmRestDeg) и отводят заново.
    /// </summary>
    internal sealed class SideArmTracker
    {
        private const double Epsilon = 1e-9;

        private readonly double _sideArmMinDeg;
        private readonly double _sideArmMaxDeg;
        private readonly double _sideArmReachMinM;
        private readonly double _sideArmOutMin;
        private readonly double _sideArmRestDeg;
        private readonly double _sideArmSettleSec;

        // Вторая рука в стороне (T110ah1): окно непрерывного SideArmOut, признак «была
        // опущена» после предыдущего подтверждения и счётчик подтверждений.
        private double? _sideArmOutSince;
        private bool _sideArmWasRest = true;
        private int _sideArmConfirmCount;

        /// <summary>Пороги условия «рука в стороне» и окно распознавания — из констант GestureTracker (T110ah1).</summary>
        public SideArmTracker(
            double sideArmMinDeg, double sideArmMaxDeg, double sideArmReachMinM,
            double sideArmOutMin, double sideArmRestDeg, double sideArmSettleSec)
        {
            _sideArmMinDeg = sideArmMinDeg;
            _sideArmMaxDeg = sideArmMaxDeg;
            _sideArmReachMinM = sideArmReachMinM;
            _sideArmOutMin = sideArmOutMin;
            _sideArmRestDeg = sideArmRestDeg;
            _sideArmSettleSec = sideArmSettleSec;
        }

        /// <summary>Сколько раз засчитано подтверждение второй рукой; растёт на единицу на кадре (S152, T110ah1).</summary>
        public int ConfirmCount => _sideArmConfirmCount;

        /// <summary>Полный сброс: окно, взвод и счётчик подтверждений возвращаются в исходное.</summary>
        public void Reset()
        {
            _sideArmOutSince = null;
            _sideArmWasRest = true;
            _sideArmConfirmCount = 0;
        }

        /// <summary>Человека нет: рука не в стороне, окно сброшено (счётчик и взвод сохраняются).</summary>
        public void NoteAbsent()
        {
            _sideArmOutSince = null;
        }

        /// <summary>
        /// Один кадр: указывающая рука этого кадра и прошлого, суставы обеих рук; возвращает
        /// SideArmOut этого кадра. При Hand равном None (включая кадры памяти указывания
        /// HoldOffSec) ложь, окно распознавания сброшено. Начало наведения и смена
        /// указывающей руки: вторая рука считается «бывшей опущенной», окно начинается
        /// с этого кадра.
        /// </summary>
        public bool Update(
            double tSec, PointingHand hand, PointingHand handPrev,
            ReconstructedJoint shoulderLeft, ReconstructedJoint wristLeft,
            ReconstructedJoint shoulderRight, ReconstructedJoint wristRight)
        {
            var sideArmOut = false;
            if (hand != PointingHand.None)
            {
                if (handPrev == PointingHand.None || handPrev != hand)
                {
                    _sideArmWasRest = true;
                    _sideArmOutSince = null;
                }

                var sideShoulder = hand == PointingHand.Left ? shoulderRight : shoulderLeft;
                var sideWrist = hand == PointingHand.Left ? wristRight : wristLeft;
                sideArmOut = SideArmOut(new Vec3(sideShoulder.X, sideShoulder.Y, sideShoulder.Z),
                    new Vec3(sideWrist.X, sideWrist.Y, sideWrist.Z),
                    new Vec3(shoulderLeft.X, shoulderLeft.Y, shoulderLeft.Z),
                    new Vec3(shoulderRight.X, shoulderRight.Y, shoulderRight.Z));
                if (sideArmOut)
                {
                    _sideArmOutSince ??= tSec;
                    if (_sideArmWasRest && tSec - _sideArmOutSince.Value >= _sideArmSettleSec - Epsilon)
                    {
                        _sideArmConfirmCount++;
                        _sideArmWasRest = false;
                    }
                }
                else
                {
                    // Окно начинается заново при следующем входе в сторону; рука опущена —
                    // взвод подтверждения возвращается.
                    _sideArmOutSince = null;
                    if (ArmAngleDeg(new Vec3(sideShoulder.X, sideShoulder.Y, sideShoulder.Z),
                            new Vec3(sideWrist.X, sideWrist.Y, sideWrist.Z)) < _sideArmRestDeg)
                    {
                        _sideArmWasRest = true;
                    }
                }
            }
            else
            {
                _sideArmOutSince = null;
            }

            return sideArmOut;
        }

        /// <summary>Угол «плечо → запястье» от вертикали вниз, градусы (T110ah1).</summary>
        private double ArmAngleDeg(Vec3 s, Vec3 w)
        {
            var v = w - s;
            var len = v.Length;
            return len < Epsilon ? 0.0 : Math.Acos(Clamp(-v.Y / len, -1.0, 1.0)) * 180.0 / Math.PI;
        }

        /// <summary>
        /// Вторая рука отведена от тела вбок и вытянута (T110ah1): угол «плечо → запястье»
        /// от вертикали вниз в пределах SideArmMinDeg..SideArmMaxDeg, длина не меньше
        /// SideArmReachMinM и проекция горизонтальной проекции «плечо → запястье» на
        /// единичный горизонтальный вектор «наружу от тела» не меньше SideArmOutMin,
        /// умноженного на длину этой горизонтальной проекции.
        /// </summary>
        private bool SideArmOut(Vec3 s, Vec3 w, Vec3 shoulderLeft, Vec3 shoulderRight)
        {
            var v = w - s;
            var len = v.Length;
            if (len < _sideArmReachMinM)
            {
                return false;
            }

            var deg = ArmAngleDeg(s, w);
            if (deg < _sideArmMinDeg || deg > _sideArmMaxDeg)
            {
                return false;
            }

            var midX = (shoulderLeft.X + shoulderRight.X) / 2.0;
            var midZ = (shoulderLeft.Z + shoulderRight.Z) / 2.0;
            var outX = s.X - midX;
            var outZ = s.Z - midZ;
            var outLen = Math.Sqrt((outX * outX) + (outZ * outZ));
            var hLen = Math.Sqrt((v.X * v.X) + (v.Z * v.Z));
            if (outLen < 1e-6 || hLen < 1e-6)
            {
                return false;
            }

            var dot = ((v.X * outX) + (v.Z * outZ)) / outLen;
            return dot >= _sideArmOutMin * hLen;
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}
