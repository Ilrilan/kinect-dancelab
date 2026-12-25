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
}
