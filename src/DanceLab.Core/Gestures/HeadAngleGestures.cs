// Кивок и покачивание по углам лица (T110m, T110m2).
// Вынесено из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Кивок и покачивание по углам лица (T110m, T110m2): путь работает, когда у позы есть оба
    /// угла головы. Базы yaw и pitch — экспоненциальное среднее с постоянной времени
    /// BaselineSec, обновляются только в покое: размах угла за окно HeadQuietWindowSec не
    /// больше HeadQuietRangeDeg. Кивок — наклон опустился относительно базы не меньше
    /// NodPitchDeg; вне наведения (рука не показана) кивок требует ещё неподвижной головы:
    /// размах yaw за NodYawGateSec не больше NodYawMovingDeg и yaw отстоит от базы не дальше
    /// NodYawOffsetDeg. Покачивание — уход не меньше ShakeYawDeg в одну сторону, затем в
    /// другую в пределах ShakeWindowSec. Кадры без углов (NoteAnglesAbsent) в пределах
    /// AngleGraceSec подряд не сбрасывают базу и взводы, дольше — сбрасывают.
    /// </summary>
    internal sealed class HeadAngleGestures
    {
        private const double Epsilon = 1e-9;

        private readonly double _headQuietRangeDeg;
        private readonly double _headQuietWindowSec;
        private readonly double _nodPitchDeg;
        private readonly double _nodYawGateSec;
        private readonly double _nodYawMovingDeg;
        private readonly double _nodYawOffsetDeg;
        private readonly double _shakeYawDeg;
        private readonly double _shakeWindowSec;
        private readonly double _baselineSec;
        private readonly double _angleGraceSec;
        private readonly GestureCooldown _cooldown;

        private double? _baseYaw;
        private double? _basePitch;
        private bool _angleNodArmed = true;
        private bool _angleShakeArmed = true;
        private int _angleShakeSide;
        private double? _angleShakeSideSec;

        /// <summary>
        /// Сэмплы с углами головы (время, yaw, pitch) для окон размаха: покой базы
        /// (HeadQuietWindowSec) и гейт кивка (NodYawGateSec); кадры без углов окно обнуляют (T110m2).
        /// </summary>
        private readonly List<(double TSec, double YawDeg, double PitchDeg)> _angleSamples
            = new List<(double, double, double)>();

        /// <summary>Время первого кадра подряд без углов головы; на кадре с углами снова — null (T110m2).</summary>
        private double? _angleAbsentSince;

        /// <summary>Пороги, окна и постоянная времени базы — из констант GestureTracker (T110m2); кулдаун общий с путём по сдвигу точки.</summary>
        public HeadAngleGestures(
            double headQuietRangeDeg, double headQuietWindowSec, double nodPitchDeg,
            double nodYawGateSec, double nodYawMovingDeg, double nodYawOffsetDeg,
            double shakeYawDeg, double shakeWindowSec, double baselineSec, double angleGraceSec,
            GestureCooldown cooldown)
        {
            _headQuietRangeDeg = headQuietRangeDeg;
            _headQuietWindowSec = headQuietWindowSec;
            _nodPitchDeg = nodPitchDeg;
            _nodYawGateSec = nodYawGateSec;
            _nodYawMovingDeg = nodYawMovingDeg;
            _nodYawOffsetDeg = nodYawOffsetDeg;
            _shakeYawDeg = shakeYawDeg;
            _shakeWindowSec = shakeWindowSec;
            _baselineSec = baselineSec;
            _angleGraceSec = angleGraceSec;
            _cooldown = cooldown;
        }

        /// <summary>Сброс баз и взводов углов головы (T110m): первый кадр с углами ставит базу в углы, окно размаха обнуляется (T110m2).</summary>
        public void Reset()
        {
            _baseYaw = null;
            _basePitch = null;
            _angleNodArmed = true;
            _angleShakeArmed = true;
            _angleShakeSide = 0;
            _angleShakeSideSec = null;
            _angleSamples.Clear();
            _angleAbsentSince = null;
        }

        /// <summary>
        /// Кадр без углов головы (T110m2): окно размаха обнуляется — после возврата углов оно
        /// считается заново; в пределах AngleGraceSec подряд база и взводы сохраняются, дольше —
        /// сбрасываются, как раньше (первый кадр с углами поставит базу заново).
        /// </summary>
        public void NoteAnglesAbsent(double tSec)
        {
            _angleSamples.Clear();
            if (_angleAbsentSince == null)
            {
                _angleAbsentSince = tSec;
            }

            if (tSec - _angleAbsentSince.Value > _angleGraceSec)
            {
                Reset();
            }
        }

        /// <summary>
        /// Один кадр с углами головы: поза с углами и указывающая рука этого кадра; возвращает
        /// кивок и покачивание этого кадра. Первый кадр с углами ставит базу в углы.
        /// </summary>
        public (bool Nod, bool Shake) Update(double tSec, double dt, ReconstructedPose? pose, PointingHand hand)
        {
            _angleAbsentSince = null;

            var yaw = pose!.HeadYawDeg;
            var pitch = pose.HeadPitchDeg;
            double baseYaw;
            double basePitch;
            if (_baseYaw == null || _basePitch == null)
            {
                // Первый кадр с углами: база равна углам.
                baseYaw = yaw;
                basePitch = pitch;
                _baseYaw = baseYaw;
                _basePitch = basePitch;
            }
            else
            {
                baseYaw = _baseYaw.Value;
                basePitch = _basePitch.Value;
            }

            // Окно размаха: сэмплы с углами за последние HeadQuietWindowSec, включая
            // текущий кадр; кадр без углов окно обнуляет (NoteAnglesAbsent), поэтому после
            // паузы размах считается с чистого листа.
            _angleSamples.Add((tSec, yaw, pitch));
            var sampleCutoff = tSec - _headQuietWindowSec - Epsilon;
            _angleSamples.RemoveAll(s => s.TSec < sampleCutoff);

            // База каждого угла — экспоненциальное среднее с постоянной времени BaselineSec
            // и обновляется только в покое: размах угла за последние HeadQuietWindowSec не
            // больше HeadQuietRangeDeg (T110m2). Заморозки по расстоянию больше нет: она
            // позволяла базе волочиться за медленным движением и прилипать у крайнего
            // положения (по записи базы уходили на −9,5 градуса по наклону и на +27 и −28
            // по повороту, из-за чего пропадали кивки и не собиралось ни одно покачивание).
            var k = 1.0 - Math.Exp(-dt / _baselineSec);
            if (PeakToPeak(_headQuietWindowSec, isYaw: true) <= _headQuietRangeDeg + Epsilon)
            {
                baseYaw += (yaw - baseYaw) * k;
                _baseYaw = baseYaw;
            }

            if (PeakToPeak(_headQuietWindowSec, isYaw: false) <= _headQuietRangeDeg + Epsilon)
            {
                basePitch += (pitch - basePitch) * k;
                _basePitch = basePitch;
            }

            var cooled = _cooldown.IsCool(tSec);
            var nod = DetectNod(tSec, yaw, pitch, baseYaw, basePitch, hand, cooled);
            var shake = DetectShake(tSec, yaw, baseYaw, cooled);
            return (nod, shake);
        }

        /// <summary>
        /// Кивок: наклон опустился относительно базы не меньше чем на NodPitchDeg;
        /// повторно после возврата ближе половины порога и не раньше CooldownSec.
        /// Вне наведения (рука не показана) кивок требует ещё неподвижной головы:
        /// размах yaw за NodYawGateSec не больше NodYawMovingDeg и yaw отстоит от базы
        /// не дальше NodYawOffsetDeg (T110m2: при повороте связка углов лица даёт провал
        /// наклона до −11…−13 градусов, который без условия считался кивком; при
        /// наведении голова повёрнута к кнопке, условие не действует). Если на кадре
        /// фронта условие не выполнено, фронт не засчитан и взвод не тратится: кивок
        /// сработает, когда голова успокоится в наклоне.
        /// </summary>
        private bool DetectNod(
            double tSec, double yaw, double pitch, double baseYaw, double basePitch,
            PointingHand hand, bool cooled)
        {
            var nod = false;
            var nodDrop = basePitch - pitch;
            if (_angleNodArmed && nodDrop >= _nodPitchDeg)
            {
                var nodGateOk = true;
                if (hand == PointingHand.None)
                {
                    nodGateOk = PeakToPeak(_nodYawGateSec, isYaw: true) <= _nodYawMovingDeg + Epsilon
                        && Math.Abs(yaw - baseYaw) <= _nodYawOffsetDeg + Epsilon;
                }

                if (nodGateOk)
                {
                    if (cooled)
                    {
                        nod = true;
                        _cooldown.Fire(tSec);
                    }

                    _angleNodArmed = false;
                }
            }
            else if (!_angleNodArmed && nodDrop <= _nodPitchDeg / 2.0)
            {
                _angleNodArmed = true;
            }

            return nod;
        }

        /// <summary>
        /// Покачивание: поворот ушёл от базы не меньше чем на ShakeYawDeg в одну сторону,
        /// затем в другую в пределах ShakeWindowSec; повторно после возврата ближе
        /// половины порога и не раньше CooldownSec.
        /// </summary>
        private bool DetectShake(double tSec, double yaw, double baseYaw, bool cooled)
        {
            var shake = false;
            var dYaw = yaw - baseYaw;
            var side = dYaw >= _shakeYawDeg ? 1 : dYaw <= -_shakeYawDeg ? -1 : 0;
            if (side != 0)
            {
                if (_angleShakeArmed && _angleShakeSide != 0 && side != _angleShakeSide && _angleShakeSideSec != null
                    && tSec - _angleShakeSideSec.Value <= _shakeWindowSec)
                {
                    if (cooled)
                    {
                        shake = true;
                        _cooldown.Fire(tSec);
                    }

                    _angleShakeArmed = false;
                    _angleShakeSide = 0;
                    _angleShakeSideSec = null;
                }
                else if (_angleShakeSide != side)
                {
                    _angleShakeSide = side;
                    _angleShakeSideSec = tSec;
                }
            }

            if (!_angleShakeArmed && Math.Abs(dYaw) <= _shakeYawDeg / 2.0)
            {
                _angleShakeArmed = true;
                _angleShakeSide = 0;
                _angleShakeSideSec = null;
            }

            return shake;
        }

        /// <summary>
        /// Размах (максимум минус минимум) yaw или pitch по сэмплам за последние windowSec,
        /// включая текущий кадр; сэмплы старше окна не учитываются (T110m2).
        /// </summary>
        private double PeakToPeak(double windowSec, bool isYaw)
        {
            var nowSec = _angleSamples[_angleSamples.Count - 1].TSec;
            var lo = double.MaxValue;
            var hi = double.MinValue;
            foreach (var s in _angleSamples)
            {
                if (nowSec - s.TSec > windowSec + Epsilon)
                {
                    continue;
                }

                var v = isYaw ? s.YawDeg : s.PitchDeg;
                lo = Math.Min(lo, v);
                hi = Math.Max(hi, v);
            }

            return hi - lo;
        }
    }
}
