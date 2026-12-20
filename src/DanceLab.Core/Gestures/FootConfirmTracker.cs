using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Gestures
{
    /// <summary>Нога, выдвинутая вперёд для подтверждения (specs/player/trial-gesture-menu-confirmation.md, S153).</summary>
    public enum FootSide
    {
        /// <summary>Ни одна нога не выдвинута (или поза не позволяет определить).</summary>
        None,

        /// <summary>Выдвинута правая нога — «да».</summary>
        Right,

        /// <summary>Выдвинута левая нога — «нет».</summary>
        Left,
    }

    /// <summary>
    /// Подтверждение ногой (S153, T153a): по позе игрока кадр за кадром распознаёт жест
    /// «выдвинул ногу вперёд и держит». Правая нога — «да», левая — «нет». Класс чистый:
    /// без событий, времени и ввода-вывода, ничего не знает про окно, экраны и ввод — только
    /// поза и время кадра; в состоянии наведения (<see cref="PointingState"/>) не живёт,
    /// указывающая рука жесту не нужна.
    /// </summary>
    /// <remarks>
    /// Вперёд — к экрану, то есть ближе к сенсору: выдвижение ноги — SpineBase.Z − Ankle.Z.
    /// Нога выдвинута, когда её выдвижение не меньше FootOutMinM и выдвижение другой ноги по
    /// модулю не больше FootOtherMaxM (вторая нога стоит на месте — шаги на месте и перенос
    /// веса не считаются). Подтверждение — после FootOutHoldSec непрерывного выдвижения;
    /// новых подтверждений нет, пока нога не возвращена (выдвижение меньше FootRestM) или
    /// человек не пропал из кадра. Кадр без человека, с человеком без таза или без обеих
    /// голеностопов обнуляет накопление. Кадр, где таз или голеностоп не отслежен
    /// (предполагаемый или неизвестный), не растит и не обнуляет накопление, пока такие кадры
    /// подряд идут не больше трети удержания, дольше — обнуляет. Сторона по каноническим
    /// вариантам имени сустава (T153b, как в Canonicalizer): Kinect (AnkleRight/AnkleLeft,
    /// SpineBase), Nuitrack (RightAnkle/LeftAnkle, Waist) — жест работает с любым трекером.
    /// </remarks>
    public sealed class FootConfirmTracker
    {
        /// <summary>Нога выдвинута: её выдвижение не меньше, метров.</summary>
        public const double FootOutMinM = 0.25;

        /// <summary>Вторая нога стоит на месте: её выдвижение по модулю не больше, метров.</summary>
        public const double FootOtherMaxM = 0.08;

        /// <summary>Нога возвращена: выдвижение меньше, метров; после возврата возможны новые подтверждения.</summary>
        public const double FootRestM = 0.08;

        /// <summary>Подтверждение: нога непрерывно выдвинута не меньше, секунд.</summary>
        public const double FootOutHoldSec = 1.2;

        /// <summary>
        /// Доля удержания, которую ещё могут занимать подряд кадры с неотслеженными тазом или
        /// голеностопом, не обнуляя накопления (больше — накопление обнуляется).
        /// </summary>
        public const double FootUntrackedShare = 1.0 / 3.0;

        /// <summary>Варианты имени сустава таза у трекеров (канонический доступ, как в
        /// Canonicalizer): Kinect, Nuitrack и канонический.</summary>
        private static readonly string[] SpineBaseNames = { "SpineBase", "Waist", "root" };

        /// <summary>Варианты имени правого голеностопа: правая нога — «да».</summary>
        private static readonly string[] AnkleRightNames = { "AnkleRight", "RightAnkle", "ankle_r" };

        /// <summary>Варианты имени левого голеностопа: левая нога — «нет».</summary>
        private static readonly string[] AnkleLeftNames = { "AnkleLeft", "LeftAnkle", "ankle_l" };

        /// <summary>Допуск накопления: накопленная сумма кратных 1/30 долей секунды не добирает до 1,2 из-за ошибки double.</summary>
        private const double Epsilon = 1e-9;

        private FootSide _holding = FootSide.None;     // сторона текущей попытки удержания
        private FootSide _lastHolding = FootSide.None; // сторона последней попытки (для взвода по возврату, когда попытки уже нет)
        private double _heldSec;                       // накопленное непрерывное выдвижение попытки, секунды
        private double _untrackedRunSec;               // текущая серия кадров с неотслеженными суставами подряд, секунды
        private double _lastOutM;                      // последнее измеренное выдвижение удерживаемой ноги, метры (для кадров заморозки)
        private bool _confirmed;                       // подтверждение состояло; новые — только после возврата ноги или пропажи человека

        /// <summary>Какая нога выдвинута на текущем кадре; None — ни одна.</summary>
        public FootSide FootOut { get; private set; }

        /// <summary>Насколько выдвинута нога вперёд, метры; 0, когда ни одна не выдвинута.</summary>
        public double FootOutM { get; private set; }

        /// <summary>Сколько подтверждений прошло с начала наведения или после <see cref="Reset"/>.</summary>
        public int ConfirmCount { get; private set; }

        /// <summary>Сторона последнего подтверждения; None — подтверждений не было.</summary>
        public FootSide LastConfirm { get; private set; }

        /// <summary>Полный сброс: начало наведения, пауза. Обнуляет всё, включая ConfirmCount.</summary>
        public void Reset()
        {
            HardReset();
            ConfirmCount = 0;
            LastConfirm = FootSide.None;
        }

        /// <summary>Один кадр: pose null — человека нет; dtSec — длительность кадра, секунды.</summary>
        public void Update(double dtSec, ReconstructedPose? pose)
        {
            var spine = Find(pose, SpineBaseNames);
            var right = Find(pose, AnkleRightNames);
            var left = Find(pose, AnkleLeftNames);

            // Кадр без человека, с человеком без таза или без обеих голеностопов: накопление
            // обнуляется, человек пропал — подтверждение взводится заново.
            if (spine == null || (right == null && left == null))
            {
                HardReset();
                return;
            }

            if (_holding == FootSide.None)
            {
                TryStart(dtSec, spine, right, left);
            }
            else
            {
                Hold(dtSec, spine, right, left);
            }
        }

        /// <summary>
        /// Попытка не идёт: нога, вернувшаяся ниже FootRestM, взводит подтверждение заново;
        /// выдвинутая нога начинает попытку; остальное — пустой кадр. Начать можно только по
        /// полностью отслеженному кадру: выдвижение и «вторая нога на месте» считаются по тазу
        /// и обоим голеностопам.
        /// </summary>
        private void TryStart(double dtSec, ReconstructedJoint spine, ReconstructedJoint? right, ReconstructedJoint? left)
        {
            FootOut = FootSide.None;
            FootOutM = 0.0;

            if (!IsTracked(spine) || right == null || left == null || !IsTracked(right) || !IsTracked(left))
            {
                return;
            }

            // Нога вернулась (выдвижение меньше FootRestM) — подтверждение взводится заново,
            // даже если непрерывность нарушилась раньше, в промежуточной зоне.
            if (_lastHolding != FootSide.None && Ext(_lastHolding, spine, right, left) < FootRestM)
            {
                _confirmed = false;
            }

            var extR = spine.Z - right.Z;
            var extL = spine.Z - left.Z;
            if (extR >= FootOutMinM && Math.Abs(extL) <= FootOtherMaxM)
            {
                Start(dtSec, FootSide.Right, extR);
            }
            else if (extL >= FootOutMinM && Math.Abs(extR) <= FootOtherMaxM)
            {
                Start(dtSec, FootSide.Left, extL);
            }
        }

        /// <summary>Первый кадр выдвинутой ноги: попытка пошла, кадр уже в накоплении.</summary>
        private void Start(double dtSec, FootSide side, double ext)
        {
            _holding = side;
            _lastHolding = side;
            _heldSec = dtSec;
            _untrackedRunSec = 0.0;
            _lastOutM = ext;
            FootOut = side;
            FootOutM = ext;
            ConfirmIfHeld();
        }

        /// <summary>
        /// Попытка идёт: полностью отслеженный кадр растит накопление (условие нарушено —
        /// непрерывность прервана), кадр с неотслеженными тазом или голеностопом замораживает
        /// накопление, пока серия таких кадров не дольше трети удержания, дольше — обнуляет.
        /// </summary>
        private void Hold(double dtSec, ReconstructedJoint spine, ReconstructedJoint? right, ReconstructedJoint? left)
        {
            // Кадр, где таз или голеностоп не отслежен (предполагаемый или неизвестный) либо
            // один из голеностопов не дошёл: не растит и не обнуляет накопление, пока такие
            // кадры подряд идут не больше трети удержания, дольше — обнуляет.
            if (!IsTracked(spine) || right == null || left == null || !IsTracked(right) || !IsTracked(left))
            {
                _untrackedRunSec += dtSec;
                if (_untrackedRunSec > FootUntrackedShare * FootOutHoldSec)
                {
                    BreakAttempt(rearm: false);
                    return;
                }

                // Накопление заморожено: состояние выдвинутой ноги — последнее измеренное.
                FootOut = _holding;
                FootOutM = _lastOutM;
                return;
            }

            var extHeld = Ext(_holding, spine, right, left);
            var extOther = Ext(Other(_holding), spine, right, left);
            if (extHeld >= FootOutMinM && Math.Abs(extOther) <= FootOtherMaxM)
            {
                _untrackedRunSec = 0.0;
                _heldSec += dtSec;
                _lastOutM = extHeld;
                FootOut = _holding;
                FootOutM = extHeld;
                ConfirmIfHeld();
                return;
            }

            // Нога возвращена — подтверждение взводится заново. Промежуточная зона (выдвижение
            // между FootRestM и FootOutMinM) или вторая нога тоже сдвинулась: непрерывность
            // выдвижения нарушена, накопление с нуля; взвод — только по возврату.
            BreakAttempt(rearm: extHeld < FootRestM);
        }

        /// <summary>Подтверждение: накопление дошло до удержания и на этой попытке ещё не было.</summary>
        private void ConfirmIfHeld()
        {
            if (!_confirmed && _heldSec >= FootOutHoldSec - Epsilon)
            {
                _confirmed = true;
                ConfirmCount++;
                LastConfirm = _holding;
            }
        }

        /// <summary>Сброс попытки: накопление с нуля, сторона последней попытки сохранена. rearm — подтверждение взведено заново (нога возвращена).</summary>
        private void BreakAttempt(bool rearm)
        {
            _holding = FootSide.None;
            _heldSec = 0.0;
            _untrackedRunSec = 0.0;
            _lastOutM = 0.0;
            FootOut = FootSide.None;
            FootOutM = 0.0;
            if (rearm)
            {
                _confirmed = false;
            }
        }

        /// <summary>Человек пропал (или без таза, без обеих голеностопов): сброс всего состояния попытки, подтверждение взведено заново.</summary>
        private void HardReset()
        {
            BreakAttempt(rearm: true);
            _lastHolding = FootSide.None;
        }

        /// <summary>Сустав по каноническим вариантам имени (T153b): первый найденный в позе;
        /// Kinect-имя первое — у поз Kinect и Nuitrack вариант ровно один, смешанных поз нет.</summary>
        private static ReconstructedJoint? Find(ReconstructedPose? pose, string[] names)
        {
            if (pose == null)
            {
                return null;
            }

            for (var i = 0; i < names.Length; i++)
            {
                var joint = pose.Find(names[i]);
                if (joint != null)
                {
                    return joint;
                }
            }

            return null;
        }

        /// <summary>Выдвижение стороны: SpineBase.Z − Ankle.Z, метры.</summary>
        private static double Ext(FootSide side, ReconstructedJoint spine, ReconstructedJoint right, ReconstructedJoint left)
        {
            return spine.Z - (side == FootSide.Right ? right.Z : left.Z);
        }

        private static FootSide Other(FootSide side)
        {
            return side == FootSide.Right ? FootSide.Left : FootSide.Right;
        }

        /// <summary>Сустав отслежен: измерен трекером и признан надёжным (Measured); предполагаемый, удержанный или неизвестный — нет.</summary>
        private static bool IsTracked(ReconstructedJoint joint)
        {
            return joint.Origin == JointOrigin.Measured;
        }
    }
}
