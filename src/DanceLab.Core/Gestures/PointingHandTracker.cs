// Выбор указывающей руки и условие «рука направлена к экрану» (T74).
// Вынесено из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Выбор указывающей руки (specs/player/trial-gesture-menu.md, T74): ровно одна рука
    /// направлена к экрану; рука держится направленной HoldOnSec, прежде чем появится курсор,
    /// опущенная рука держит курсор HoldOffSec. Условие «рука направлена к экрану»: угол
    /// плечо → запястье над горизонтом в пределах PointElevMinRad..PointElevMaxRad, длина
    /// плечо → запястье не меньше ReachMinM и запястье ближе к сенсору, чем плечо, не меньше
    /// ForwardMinM.
    /// </summary>
    internal sealed class PointingHandTracker
    {
        private const double Epsilon = 1e-9;

        private readonly double _pointElevMinRad;
        private readonly double _pointElevMaxRad;
        private readonly double _reachMinM;
        private readonly double _forwardMinM;
        private readonly double _holdOnSec;
        private readonly double _holdOffSec;

        private double? _sinceL;
        private double? _sinceR;
        private PointingHand _hand = PointingHand.None;
        private double? _lastDirectedSec;

        /// <summary>Пороги условия «рука направлена к экрану» и выдержки включения и выключения — из констант GestureTracker (T74).</summary>
        public PointingHandTracker(
            double pointElevMinRad, double pointElevMaxRad, double reachMinM, double forwardMinM,
            double holdOnSec, double holdOffSec)
        {
            _pointElevMinRad = pointElevMinRad;
            _pointElevMaxRad = pointElevMaxRad;
            _reachMinM = reachMinM;
            _forwardMinM = forwardMinM;
            _holdOnSec = holdOnSec;
            _holdOffSec = holdOffSec;
        }

        /// <summary>Полный сброс: указывающая рука и окна направленности возвращаются в исходное.</summary>
        public void Reset()
        {
            _sinceL = null;
            _sinceR = null;
            _hand = PointingHand.None;
            _lastDirectedSec = null;
        }

        /// <summary>
        /// Один кадр: суставы обеих рук; возвращает указывающую руку этого кадра, указывающую
        /// руку прошлого кадра (для окна второй руки) и признак направленной руки кадра.
        /// </summary>
        public (PointingHand Hand, PointingHand HandPrev, bool ArmDirected) Update(
            double tSec, ReconstructedJoint shoulderLeft, ReconstructedJoint wristLeft,
            ReconstructedJoint shoulderRight, ReconstructedJoint wristRight)
        {
            // 1. Наведение: ровно одна рука направлена к экрану; опущенная рука держит курсор HoldOffSec.
            var dirL = Directed(shoulderLeft, wristLeft);
            var dirR = Directed(shoulderRight, wristRight);
            _sinceL = dirL ? (_sinceL ?? tSec) : null;
            _sinceR = dirR ? (_sinceR ?? tSec) : null;
            var hand = PointingHand.None;
            if (dirL != dirR)
            {
                var since = dirL ? _sinceL : _sinceR;
                if (since != null && tSec - since.Value >= _holdOnSec - Epsilon)
                {
                    hand = dirL ? PointingHand.Left : PointingHand.Right;
                    _lastDirectedSec = tSec;
                }
            }
            else if (!dirL && !dirR && _hand != PointingHand.None && _lastDirectedSec != null
                && tSec - _lastDirectedSec.Value <= _holdOffSec)
            {
                hand = _hand;
            }

            var handPrev = _hand;
            _hand = hand;
            var armDirected = hand == PointingHand.Left ? dirL : dirR;
            return (hand, handPrev, armDirected);
        }

        /// <summary>Рука направлена к экрану: угол над горизонтом в пределах, вытянута, кисть ближе к сенсору.</summary>
        private bool Directed(ReconstructedJoint s, ReconstructedJoint w)
        {
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;
            var elev = Math.Atan2(vY, Math.Sqrt((vX * vX) + (vZ * vZ)));
            var len = Math.Sqrt((vX * vX) + (vY * vY) + (vZ * vZ));
            return elev >= _pointElevMinRad && elev <= _pointElevMaxRad
                && len >= _reachMinM && (s.Z - w.Z) >= _forwardMinM;
        }
    }
}
