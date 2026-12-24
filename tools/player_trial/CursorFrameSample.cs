using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Кадр жестов для честных метрик курсора (T110h5, specs/player/trial-replay.md,
    /// раздел «Спокойный курсор по записи владельца „pointing"»): секунда записи, рука наведения,
    /// выданный луч (плечо и запястье выданного луча), сырой луч (RawOrigin → RawTip),
    /// положение курсора в долях окна и признак направленной руки Directed (T110h6): истина,
    /// только когда трекер выдал новый луч; в кадрах удержания после опускания руки — ложь.
    /// Рука не указывает — лучи нулевые, доли NaN; луч не попал в плоскость экрана — доли NaN.
    /// Вынесен из CursorMetrics.cs без изменений (T111f8sd3, правило размеров файлов).</summary>
    internal readonly struct CursorFrameSample
    {
        public CursorFrameSample(double sec, PointingHand hand, bool directed, Vec3 origin, Vec3 tip,
            Vec3 rawOrigin, Vec3 rawTip, double u, double v)
        {
            Sec = sec;
            Hand = hand;
            Directed = directed;
            Origin = origin;
            Tip = tip;
            RawOrigin = rawOrigin;
            RawTip = rawTip;
            U = u;
            V = v;
        }

        /// <summary>Секунда записи кадра.</summary>
        public double Sec { get; }

        /// <summary>Рука наведения кадра (None — наведения нет).</summary>
        public PointingHand Hand { get; }

        /// <summary>Рука наведения направлена к экрану, и трекер выдал новый луч (PointingState.Directed,
        /// T110h6); ложь в кадрах удержания после опускания руки и при Hand равном None.</summary>
        public bool Directed { get; }

        /// <summary>Плечо выданного луча в системе сенсора, метры; наведения нет — нулевое.</summary>
        public Vec3 Origin { get; }

        /// <summary>Запястье выданного луча в системе сенсора, метры; наведения нет — нулевое.</summary>
        public Vec3 Tip { get; }

        /// <summary>Сырое плечо кадра (PointingState.RawOrigin), метры; наведения нет — нулевое.</summary>
        public Vec3 RawOrigin { get; }

        /// <summary>Сырое запястье кадра (PointingState.RawTip), метры; наведения нет — нулевое.</summary>
        public Vec3 RawTip { get; }

        /// <summary>Курсор по выданному лучу, доля ширины окна; попадания в плоскость нет — NaN.</summary>
        public double U { get; }

        /// <summary>Курсор по выданному лучу, доля высоты окна; попадания в плоскость нет — NaN.</summary>
        public double V { get; }

        /// <summary>Рука кадра указывает на экран.</summary>
        public bool Pointing
        {
            get { return Hand != PointingHand.None; }
        }
    }
}
