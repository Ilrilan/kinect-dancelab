using System;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>
    /// Якорь фигуры игрока (S123, T110j): первый непустой кадр после ResetFrame или после перерыва
    /// без игрока дольше ResetSec (0,5 с); краткие пропадания трекинга якорь не трогают. Часы
    /// (IClock) подставляются для безоконных тестов, в игре окно передаёт часы окна (T112s-a9).
    /// Плюс чистая функция DisplayRoot —
    /// корень фигуры игрока у корня эталона (S123, T110f). Вынесено из GhostCanvas (задача T111f8ea1),
    /// тела перенесены слово в слово.
    /// </summary>
    internal sealed class GhostUserAnchor
    {
        /// <summary>Якорь фигуры игрока (S123): первый непустой кадр после ResetFrame или после перерыва
        /// без игрока дольше ResetSec (T110j); сбрасывается в Reset.</summary>
        private CanonicalFrame? anchor;

        /// <summary>Момент последнего непустого кадра игрока (T110j): от него считается перерыв якоря; null — непустого кадра ещё не было.</summary>
        private DateTime? lastUserUtc;

        /// <summary>Часы для перерыва якоря (T110j, T112s-a9): тесты подставляют свои; в игре — часы окна.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>
        /// Перерыв в трекинге игрока, после которого якорь ставится заново (S123, T110j): игрок может
        /// отойти от сенсора и вернуться в другое место, и без сброса фигура стояла бы в стороне от
        /// эталона; краткие пропадания трекинга (короче этого времени) якорь не трогают.
        /// </summary>
        internal double ResetSec { get; set; } = 0.5;

        /// <summary>Якорь фигуры игрока для безоконных тестов (T110j): какой кадр стал якорем.</summary>
        internal CanonicalFrame? Anchor => anchor;

        /// <summary>Непустой кадр игрока (тело перенесено из GhostCanvas.SetUser слово в слово):
        /// ставит якорь, если его ещё не было или был перерыв дольше ResetSec.</summary>
        internal void Observe(CanonicalFrame frame)
        {
            var now = Clock.UtcNow;
            if (lastUserUtc.HasValue)
            {
                var gap = (now - lastUserUtc.Value).TotalSeconds;
                if (gap < 0)
                {
                    gap = 0; // часы пошли назад: перерыва нет (T110j)
                }

                if (anchor == null || gap > ResetSec)
                {
                    anchor = frame; // якорь (S123): первый кадр после ResetFrame или после перерыва дольше ResetSec (T110j)
                }
            }
            else
            {
                anchor = frame; // якорь (S123): непустого кадра ещё не было
            }

            lastUserUtc = now;
        }

        /// <summary>Сброс якоря для нового прогона сглаживания (тело перенесено из GhostCanvas.ResetFrame слово в слово):
        /// тур (S34) пересоздаёт следящий кадр и прокручивает сглаживание заново.</summary>
        internal void Reset()
        {
            anchor = null; // якорь (S123): следующий непустой кадр игрока задаёт его заново
            lastUserUtc = null; // перерыв (T110j): отсчёт тоже с нуля — следующий кадр ставит якорь независимо от времени
        }

        /// <summary>
        /// Корень фигуры игрока для рисования (S123, T110f): корень эталона плюс перемещение игрока от
        /// якоря — первого показанного кадра после ResetFrame. Чистая функция без состояния, проверяется числами.
        /// </summary>
        internal static (double RootForward, double RootSide) DisplayRoot(CanonicalFrame user, CanonicalFrame reference, CanonicalFrame anchor)
        {
            return (reference.RootForward + (user.RootForward - anchor.RootForward),
                    reference.RootSide + (user.RootSide - anchor.RootSide));
        }

        /// <summary>
        /// Кадр игрока для рисования (S123, T110f): при включённом userAtReferenceRoot, когда есть якорь
        /// и эталон, — копия кадра игрока с корнем из DisplayRoot (высота корня RootHeight остаётся своей);
        /// иначе кадр как прежде. Пользователя нет — null. Тело перенесено из GhostCanvas.DrawnUserFrame.
        /// </summary>
        internal static CanonicalFrame? DrawnFrame(CanonicalFrame? user, CanonicalFrame? reference, CanonicalFrame? anchor, bool userAtReferenceRoot)
        {
            if (user == null)
            {
                return null;
            }

            if (!userAtReferenceRoot || reference == null || anchor == null)
            {
                return user;
            }

            var (fwd, side) = DisplayRoot(user, reference, anchor);
            return new CanonicalFrame(user.TSec, user.Bones, user.BoneValid, user.TorsoLeanRad, user.TorsoTurnRad, user.HeadTiltRad,
                    fwd, side, user.RootHeight, user.HeadingRad, user.TorsoRollRad, user.TorsoBasis);
        }
    }
}
