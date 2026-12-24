// Состояние наведения на кадре (T74, S127): контракт кадра наведения трекера жестов.
// Вынесено из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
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

    /// <summary>Состояние наведения на одном кадре (specs/player/trial-gesture-menu.md, T74; луч указания — specs/player/trial-scene-change.md, S127).</summary>
    public sealed class PointingState
    {
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible)
            : this(hand, yawRad, pitchRad, personVisible, default, default)
        {
        }

        /// <summary>
        /// Полный конструктор (specs/player/trial-scene-change.md, «Ядро: состояние наведения»):
        /// origin и tip — успокоенные начало (точка глаз) и конец (кончик кисти) луча указания
        /// в системе сенсора, метры; рука не указывает — оба нулевые.
        /// </summary>
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible, Vec3 origin, Vec3 tip)
            : this(hand, yawRad, pitchRad, personVisible, origin, tip, false, default, default)
        {
        }

        /// <summary>
        /// Полный конструктор с точкой остановки (specs/player/trial-gesture-menu.md, T110h3):
        /// still — луч остановлен (скорость сглаженного направления ниже StillSpeedDegPerSec
        /// дольше StillHoldSec); stillOrigin и stillTip — начало и конец луча точки остановки
        /// (начало и длина — текущие сглаженные значения кадра, направление — среднее по
        /// кадрам остановки), луч не остановлен — оба нулевые. Признак остановки и точка
        /// остановки на выданный луч не влияют. Сырые начало и конец — нулевые.
        /// </summary>
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible, Vec3 origin, Vec3 tip, bool still, Vec3 stillOrigin, Vec3 stillTip)
            : this(hand, yawRad, pitchRad, personVisible, origin, tip, still, stillOrigin, stillTip, default, default, false)
        {
        }

        /// <summary>
        /// Полный конструктор с сырым лучом (specs/player/trial-scene-change.md, «Ядро: состояние
        /// наведения»): rawOrigin и rawTip — точка глаз и кончик кисти кадра по PointingRay из
        /// суставов кадра в системе сенсора, по ним регрессия считает отставание курсора в
        /// движении (trial-replay.md, раздел о записи «pointing»); указывающей руки нет — оба
        /// нулевые. directed — признак направленной руки кадра (T110h6, свойство Directed).
        /// </summary>
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible, Vec3 origin, Vec3 tip, bool still, Vec3 stillOrigin, Vec3 stillTip, Vec3 rawOrigin, Vec3 rawTip, bool directed)
            : this(hand, yawRad, pitchRad, personVisible, origin, tip, still, stillOrigin, stillTip, rawOrigin, rawTip, directed, false, 0)
        {
        }

        /// <summary>
        /// Полный конструктор со второй рукой (specs/player/trial-gesture-menu-change.md,
        /// T110ah1): sideArmOut — вторая (не указывающая) рука отведена от тела вбок и
        /// вытянута; sideArmConfirmCount — сколько раз засчитано подтверждение второй рукой.
        /// </summary>
        public PointingState(PointingHand hand, double yawRad, double pitchRad, bool personVisible, Vec3 origin, Vec3 tip, bool still, Vec3 stillOrigin, Vec3 stillTip, Vec3 rawOrigin, Vec3 rawTip, bool directed, bool sideArmOut, int sideArmConfirmCount)
        {
            Hand = hand;
            YawRad = yawRad;
            PitchRad = pitchRad;
            PersonVisible = personVisible;
            Origin = origin;
            Tip = tip;
            Still = still;
            StillOrigin = stillOrigin;
            StillTip = stillTip;
            RawOrigin = rawOrigin;
            RawTip = rawTip;
            Directed = directed;
            SideArmOut = sideArmOut;
            SideArmConfirmCount = sideArmConfirmCount;
        }

        /// <summary>Рука, указывающая на экран; None: курсор не показан.</summary>
        public PointingHand Hand { get; }

        /// <summary>Вбок от направления на центр экрана, к правой руке человека положительно.</summary>
        public double YawRad { get; }

        /// <summary>Вверх положительно.</summary>
        public double PitchRad { get; }

        /// <summary>Голова, оба плеча, оба локтя и оба запястья на месте.</summary>
        public bool PersonVisible { get; }

        /// <summary>
        /// Успокоенное начало луча указания (точка глаз) в системе сенсора, метры; рука не
        /// указывает — нулевое (specs/player/trial-scene-change.md, S127).
        /// </summary>
        public Vec3 Origin { get; }

        /// <summary>
        /// Успокоенный конец луча указания (кончик кисти): Origin плюс выданное направление,
        /// умноженное на сглаженную длину луча; рука не указывает — нулевое.
        /// </summary>
        public Vec3 Tip { get; }

        /// <summary>
        /// Луч остановлен: скорость сглаженного направления ниже StillSpeedDegPerSec дольше
        /// StillHoldSec (T110h3); на выданный луч не влияет.
        /// </summary>
        public bool Still { get; }

        /// <summary>Начало луча точки остановки — текущее сглаженное значение кадра, метры; луч не остановлен — нулевое (T110h3).</summary>
        public Vec3 StillOrigin { get; }

        /// <summary>
        /// Конец луча точки остановки: начало точки остановки плюс среднее по кадрам остановки
        /// направление, умноженное на текущую сглаженную длину луча кадра; луч не остановлен —
        /// нулевое (T110h3).
        /// </summary>
        public Vec3 StillTip { get; }

        /// <summary>
        /// Сырая точка глаз кадра (PointingRay.Eye из суставов кадра) в системе сенсора, метры;
        /// указывающей руки нет — нулевая (T110h4). Не сглаженная и не выданная: суставы позы
        /// кадра как есть.
        /// </summary>
        public Vec3 RawOrigin { get; }

        /// <summary>
        /// Сырой кончик кисти кадра (PointingRay.Tip по запасу) в системе сенсора, метры;
        /// указывающей руки нет — нулевой (T110h4). Не сглаженный и не выданный: суставы позы
        /// кадра как есть.
        /// </summary>
        public Vec3 RawTip { get; }

        /// <summary>
        /// Рука наведения направлена к экрану в этом кадре, и трекер выдал новый луч; ложь
        /// в кадрах удержания после опускания руки (Hand ещё не None, выданный луч стоит
        /// на последних значениях, задержка HoldOffSec) и при Hand равном None (T110h6).
        /// </summary>
        public bool Directed { get; }

        /// <summary>
        /// Вторая (не указывающая) рука отведена от тела вбок и вытянута (S152, T110ah1):
        /// угол «плечо → запястье» от вертикали вниз в пределах SideArmMinDeg..SideArmMaxDeg,
        /// длина не меньше SideArmReachMinM и доля бокового направления не меньше
        /// SideArmOutMin. При Hand равном None (включая кадры памяти указывания HoldOffSec)
        /// ложь.
        /// </summary>
        public bool SideArmOut { get; }

        /// <summary>Сколько раз засчитано подтверждение второй рукой; растёт на единицу на кадре (S152, T110ah1).</summary>
        public int SideArmConfirmCount { get; }
    }
}
