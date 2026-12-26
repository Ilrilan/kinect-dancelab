namespace DanceLab.Player
{
    /// <summary>Длины костей и тулова для отрисовки призрака, метры. До калибровки — предварительные доли длины ноги.</summary>
    internal struct GhostLengths
    {
        /// <summary>Предварительные доли длины ноги (L = бедро + голень): это прототип, пропорции зафиксированы константами до калибровки.</summary>
        private const double ThighFrac = 0.50;
        private const double ShinFrac = 0.50;
        private const double UpperArmFrac = 0.35;
        private const double LowerArmFrac = 0.28;
        private const double HalfShoulderFrac = 0.18;
        private const double HalfHipFrac = 0.10;
        private const double TorsoFrac = 0.50;
        private const double NeckToHeadFrac = 0.23;
        private const double HeadRFrac = 0.11;

        public double UpperArm;
        public double LowerArm;
        public double Thigh;
        public double Shin;
        public double HalfShoulder;
        public double HalfHip;
        public double TorsoLen;
        public double NeckToHead;
        public double HeadR;

        public double LegLength => Thigh + Shin;

        /// <summary>Рост фигуры призрака в метрах.</summary>
        public double HeightM => Thigh + Shin + TorsoLen + NeckToHead + (2 * HeadR);

        /// <summary>Предварительные доли от заданной длины ноги (до калибровки — длина ноги эталона из track.LegLengthM).</summary>
        public static GhostLengths FromLeg(double legM)
        {
            var l = new GhostLengths
            {
                Thigh = ThighFrac * legM,
                Shin = ShinFrac * legM,
                UpperArm = UpperArmFrac * legM,
                LowerArm = LowerArmFrac * legM,
                HalfShoulder = HalfShoulderFrac * legM,
                HalfHip = HalfHipFrac * legM,
                TorsoLen = TorsoFrac * legM,
                NeckToHead = NeckToHeadFrac * legM,
                HeadR = HeadRFrac * legM,
            };
            return l;
        }
    }
}
