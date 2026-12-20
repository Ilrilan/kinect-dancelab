using System;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Параметры позы остановки (specs/player/trial-dance-flow.md, Contract). Все пороги «на глаз»:
    /// калибруются владельцем на живом прогоне.
    /// </summary>
    public sealed class StopPoseParams
    {
        public double HoldSec = TuningSettings.DefaultHoldSec; // поза держится столько, прежде чем сработать (умолчание настроек, specs/player/trial-settings.md; трекер читает на каждом шаге)
        public double GraceSec = 0.3;             // условие может нарушаться не дольше (на глаз)
        public double ArmMinDeg = 30.0;           // правое плечо от вертикали мира: не меньше (на глаз)
        public double ArmMaxDeg = 65.0;           // ...и не больше (на глаз)
        public double ArmSidewaysMin = 0.5;       // доля длины плеча в сторону от тела, не вперёд и не назад (на глаз)
        public double OtherArmMaxDeg = 30.0;      // левое плечо от вертикали не больше (на глаз)
        public double TorsoLeanMaxDeg = 15.0;     // наклон торса от вертикали не больше (на глаз)
        public double LegsMaxDeg = 25.0;          // бедро и голень от вертикали не больше (на глаз)
        public double StillDeg = 8.0;             // размах угла любой кости за время удержания не больше (на глаз)
        public double StillRootM = 0.18;          // перемещение корня за время удержания не больше, доли длины ноги (около 0,15 метра; корень канонического кадра хранится в долях длины ноги, CanonicalFrame; на глаз; правка 18.12.2026 по критику ядра)
    }

    /// <summary>Состояние позы остановки: None — позы нет, Holding — держится, Fired — сработало (держится до Reset).</summary>
    public enum StopPoseState { None, Holding, Fired }

    /// <summary>
    /// Распознаватель позы остановки (specs/player/trial-dance-flow.md, Contract). Условие позы и
    /// неподвижность на кадре считает StopPoseCondition; удержание идёт по реальному времени wallSec
    /// (не зависит от скорости трека), нарушение условия короче GraceSec не сбрасывает счёт,
    /// выход кости или корня за неподвижность начинает счёт заново. Update возвращает Fired ровно
    /// один кадр — тот, где удержание достигло HoldSec; свойство State держит Fired до Reset.
    /// </summary>
    public sealed class StopPoseTracker
    {
        private readonly StopPoseParams _parameters;
        private StopPoseState _hold = StopPoseState.None; // живое состояние удержания (без Sticky-Fired)
        private bool _fired;                              // срабатывание состояло; State держит Fired до Reset
        private double _holdStartWallSec;
        private double _holdStartTrackSec = double.NaN;
        private double _heldSec;
        private double? _violationSinceWallSec;           // начало текущего нарушения условия, null если его нет
        private readonly Vec3?[] _anchorBones = new Vec3?[CanonicalFrame.BoneCount];
        private double _anchorRootForward;
        private double _anchorRootSide;

        public StopPoseTracker()
            : this(new StopPoseParams())
        {
        }

        public StopPoseTracker(StopPoseParams parameters)
        {
            _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
        }

        /// <summary>Состояние после последнего кадра; Fired держится от срабатывания до Reset.</summary>
        public StopPoseState State => _fired ? StopPoseState.Fired : _hold;

        /// <summary>Сколько держится поза в реальных секундах; 0, пока удержание не идёт.</summary>
        public double HeldSec => _hold == StopPoseState.Holding ? _heldSec : 0.0;

        /// <summary>Часы трека на кадре, с которого держится текущая попытка удержания; NaN, пока поза не началась.</summary>
        public double HoldStartTrackSec => _holdStartTrackSec;

        /// <summary>Полный сброс: поза не держится, срабатывание снято, счёт и отметка начала очищены.</summary>
        public void Reset()
        {
            BreakHold();
            _fired = false;
        }

        /// <summary>
        /// Один кадр: user null означает «человека нет». wallSec — реальное время (удержание не зависит
        /// от скорости трека), trackSec — часы трека кадра. Возвращает состояние после кадра; Fired
        /// ровно один кадр, затем State держит Fired до Reset, а кадры снова дают Holding или None.
        /// </summary>
        public StopPoseState Update(double wallSec, double trackSec, CanonicalFrame? user)
        {
            var poseOk = StopPoseCondition.PoseHolds(user, _parameters);

            // Затянувшееся нарушение сбрасывает попытку; если поза в этом кадре уже вернулась,
            // ниже начинается новая попытка с этого же кадра.
            if (_hold == StopPoseState.Holding && _violationSinceWallSec != null
                && wallSec - _violationSinceWallSec.Value > _parameters.GraceSec)
            {
                BreakHold();
            }

            if (_hold == StopPoseState.None)
            {
                if (poseOk)
                {
                    StartHold(wallSec, trackSec, user!);
                }
            }
            else if (!poseOk)
            {
                if (_violationSinceWallSec == null)
                {
                    _violationSinceWallSec = wallSec;
                }
            }
            else
            {
                _violationSinceWallSec = null;
                if (StopPoseCondition.StillnessBroken(user!, _anchorBones, _anchorRootForward, _anchorRootSide, _parameters))
                {
                    // Поза сместилась за пределы неподвижности: счёт удержания начинается заново.
                    StartHold(wallSec, trackSec, user!);
                }
                else
                {
                    _heldSec = wallSec - _holdStartWallSec;
                    if (!_fired && _heldSec >= _parameters.HoldSec)
                    {
                        _fired = true;
                        return StopPoseState.Fired; // ровно один кадр
                    }
                }
            }

            return _hold;
        }

        /// <summary>Новая попытка удержания с текущего кадра (первый кадр позы или сброс неподвижности).</summary>
        private void StartHold(double wallSec, double trackSec, CanonicalFrame frame)
        {
            _hold = StopPoseState.Holding;
            _holdStartWallSec = wallSec;
            _holdStartTrackSec = trackSec;
            _heldSec = 0.0;
            _violationSinceWallSec = null;
            StopPoseCondition.Anchor(frame, _anchorBones, out _anchorRootForward, out _anchorRootSide);
        }

        /// <summary>Сброс попытки: состояние None, счёт и отметка начала очищены.</summary>
        private void BreakHold()
        {
            _hold = StopPoseState.None;
            _holdStartTrackSec = double.NaN;
            _heldSec = 0.0;
            _violationSinceWallSec = null;
            for (var i = 0; i < _anchorBones.Length; i++)
            {
                _anchorBones[i] = null;
            }

            _anchorRootForward = 0.0;
            _anchorRootSide = 0.0;
        }
    }

    /// <summary>
    /// Условие позы и неподвижность на одном кадре; общее для StopPoseTracker и StopPoseSearch.
    /// Кости единичные в системе торса; вертикаль мира в системе торса — транспонированная матрица
    /// torso.basis (оси торса — её столбцы) на (0, 1, 0), то есть Y-компоненты осей left, up, fwd;
    /// ось «право» тела — минус x торса (x ведёт в сторону левого бедра), «перед» — плюс z, те же
    /// соглашения, что у TrialComparer. Оси торса берутся из TorsoFrame(): по torso.basis, при его
    /// отсутствии — по lean/roll/heading. Угол кости с вертикалью считается с вертикальной прямой
    /// (acos |dot|): рука, висящая вдоль тела, даёт угол у нуля.
    /// </summary>
    internal static class StopPoseCondition
    {
        /// <summary>Половина длины кости: составляющие правого плеча вперёд и назад меньше неё.</summary>
        private const double HalfLength = 0.5;

        /// <summary>Индексы обязательных костей: uArmR, uArmL, thighL, thighR, shinL, shinR.</summary>
        private static readonly int[] RequiredBones = { 1, 0, 4, 5, 6, 7 };

        /// <summary>Кадр выполняет условие позы; кадр без человека или без нужных костей — нарушает.</summary>
        internal static bool PoseHolds(CanonicalFrame? frame, StopPoseParams p)
        {
            if (frame == null)
            {
                return false;
            }

            foreach (var index in RequiredBones)
            {
                if (!frame.BoneValid[index])
                {
                    return false;
                }
            }

            var torso = frame.TorsoFrame();
            var vertical = new Vec3(torso.Left.Y, torso.Up.Y, torso.Forward.Y); // вертикаль мира в системе торса
            var deg = Math.PI / 180.0;

            // Наклон торса от вертикали мира: угол оси вверх торса.
            if (Math.Acos(Clamp01(torso.Up.Y)) > p.TorsoLeanMaxDeg * deg)
            {
                return false;
            }

            // Правое плечо: окно от вертикали, вбок от тела (в сторону правой руки — минус x),
            // не вперёд и не назад (плюс и минус z меньше половины длины).
            var right = Bone(frame, 1);
            var rightAngle = LineAngle(right, vertical);
            if (rightAngle < p.ArmMinDeg * deg || rightAngle > p.ArmMaxDeg * deg)
            {
                return false;
            }

            if (-right.X < p.ArmSidewaysMin || Math.Abs(right.Z) >= HalfLength)
            {
                return false;
            }

            // Левое плечо у тела; бедро и голень каждой ноги почти вертикальны.
            if (LineAngle(Bone(frame, 0), vertical) > p.OtherArmMaxDeg * deg)
            {
                return false;
            }

            for (var i = 4; i <= 7; i++)
            {
                if (LineAngle(Bone(frame, i), vertical) > p.LegsMaxDeg * deg)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Запоминает первое значение каждой кости и корня: точка отсчёта неподвижности.</summary>
        internal static void Anchor(CanonicalFrame frame, Vec3?[] anchorBones, out double rootForward, out double rootSide)
        {
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                anchorBones[i] = frame.BoneValid[i]
                    ? new Vec3(frame.Bones[i * 3], frame.Bones[(i * 3) + 1], frame.Bones[(i * 3) + 2])
                    : (Vec3?)null;
            }

            rootForward = frame.RootForward;
            rootSide = frame.RootSide;
        }

        /// <summary>
        /// Неподвижность нарушена: какая-то кость ушла от своего первого значения больше StillDeg
        /// или корень (root.forward, root.side) — дальше StillRootM. Сравниваются только кости,
        /// валидные и в точке отсчёта, и сейчас; невалидная кость условие позы нарушает отдельно.
        /// </summary>
        internal static bool StillnessBroken(CanonicalFrame frame, Vec3?[] anchorBones, double anchorRootForward, double anchorRootSide, StopPoseParams p)
        {
            var stillDeg = p.StillDeg * Math.PI / 180.0;
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                if (anchorBones[i] == null || !frame.BoneValid[i])
                {
                    continue;
                }

                var current = new Vec3(frame.Bones[i * 3], frame.Bones[(i * 3) + 1], frame.Bones[(i * 3) + 2]);
                if (Vec3.Angle(anchorBones[i]!.Value, current) > stillDeg)
                {
                    return true;
                }
            }

            var forward = frame.RootForward - anchorRootForward;
            var side = frame.RootSide - anchorRootSide;
            return Math.Sqrt((forward * forward) + (side * side)) > p.StillRootM;
        }

        private static Vec3 Bone(CanonicalFrame frame, int index)
        {
            return new Vec3(frame.Bones[index * 3], frame.Bones[(index * 3) + 1], frame.Bones[(index * 3) + 2]);
        }

        /// <summary>Угол с вертикальной прямой, радианы: вектор, висящий вниз, даёт угол у нуля.</summary>
        private static double LineAngle(Vec3 bone, Vec3 vertical)
        {
            return Math.Atan2(Vec3.Cross(bone, vertical).Length, Math.Abs(Vec3.Dot(bone, vertical)));
        }

        private static double Clamp01(double value)
        {
            return Math.Max(0.0, Math.Min(1.0, value));
        }
    }
}
