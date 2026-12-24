using System;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>Состояние жестов на одном кадре (specs/player/trial-gesture-menu.md, T74).</summary>
    public sealed class GestureFrame
    {
        public GestureFrame(PointingState pointing, bool nod, bool shake)
        {
            Pointing = pointing;
            Nod = nod;
            Shake = shake;
        }

        /// <summary>Наведение: рука и направление курсора.</summary>
        public PointingState Pointing { get; }

        /// <summary>На этом кадре распознан кивок.</summary>
        public bool Nod { get; }

        /// <summary>На этом кадре распознано покачивание.</summary>
        public bool Shake { get; }
    }

    /// <summary>
    /// Отслеживатель жестов (specs/player/trial-gesture-menu.md, T74): наведение руки на экран
    /// (углы плечо → запястье, удержание включения и выключения), кивок и покачивание головы —
    /// по углам из позы, когда они есть, иначе по сдвигу точки относительно скользящей базы
    /// (T110m), пропуски кадров с запасом GraceSec. Кадры подаются по одному через Update.
    /// Изолированные части логики живут в соседних файлах: PointingHandTracker (выбор
    /// указывающей руки), CalmRayTracker (спокойный луч), SideArmTracker (вторая рука),
    /// HeadAngleGestures и HeadPointGestures (кивок и покачивание), GestureCooldown,
    /// PointingState (состояние наведения) — T111f8, задача T111f8sa1.
    /// </summary>
    public sealed class GestureTracker
    {
        /// <summary>Рука к экрану: угол плечо → запястье над горизонтом не ниже.</summary>
        public const double PointElevMinRad = -0.40;

        /// <summary>Рука к экрану: угол плечо → запястье над горизонтом не выше.</summary>
        public const double PointElevMaxRad = 0.75;

        /// <summary>Рука вытянута: плечо → запястье не короче.</summary>
        public const double ReachMinM = 0.45;

        /// <summary>Кисть вынесена к экрану: запястье ближе к сенсору, чем плечо, не меньше чем.</summary>
        public const double ForwardMinM = 0.10;

        /// <summary>Рука поднята столько, прежде чем появится курсор, секунды.</summary>
        public const double HoldOnSec = 0.25;

        /// <summary>Рука опущена столько, прежде чем курсор пропадёт, секунды.</summary>
        public const double HoldOffSec = 0.40;

        // T110h, спокойный курсор (правка 19.12.2026 по записи владельца и моделированию на ней,
        // T110h3; луч указания — specs/player/trial-scene-change.md, S127): направление луча
        // (азимут и угол над горизонтом), точка глаз (начало луча) и длина луча проходят
        // фильтр One Euro (SmoothMinCutoffHz, SmoothBeta; оценка скорости сглаживается с частотой
        // SmoothDerivativeCutoffHz), затем заморозка с полосой StillDeadbandDeg (точка глаз —
        // StillDeadbandM): пока сглаженный луч не вышел из полосы вокруг выданного, выданный луч
        // не меняется; при выходе выданный луч идёт по краю полосы, отставая ровно на полосу,
        // без скачка. Признак остановки (Still) и точка остановки нужны настройке сцены
        // (specs/player/trial-scene.md, S112): скорость сглаженного направления ниже
        // StillSpeedDegPerSec дольше StillHoldSec, точка остановки — среднее по кадрам остановки
        // направление с текущими сглаженными началом и длиной луча кадра (T110i4); на выданный
        // луч они не влияют. Числа по записи
        // владельца data/captures/20261219-173636_kinect_pointing (2698 спокойных кадров,
        // 1297 кадров движения; 41 пиксель на градус): доля шагов курсора больше 10 пикселей
        // 19,5% у сырого луча, 4,9% после сглаживания, 0,4% с заморозкой; отставание при повороте
        // 30 градусов в секунду около 1,5 градуса (лаг фильтра 1,2 и полоса 0,3). Прежние числа
        // (полоса 5 градусов, beta 0,02) давали отставание 10 градусов и полосу в три высоты
        // кнопки.

        /// <summary>Полоса заморозки курсора (12 пикселей), градусы, по записи владельца (T110h3).</summary>
        public const double StillDeadbandDeg = 0.3;

        /// <summary>Скорость, ниже которой рука считается остановившейся, градусы в секунду, на глаз (T110h).</summary>
        public const double StillSpeedDegPerSec = 12.0;

        /// <summary>Сколько скорость держится ниже порога, секунды, на глаз (T110h).</summary>
        public const double StillHoldSec = 0.30;

        /// <summary>Окно среднего для точки остановки, секунды, на глаз (T110h).</summary>
        public const double StillMeanSec = 1.5;

        /// <summary>One Euro: сглаживание при медленном движении, Гц, на глаз (T110h).</summary>
        public const double SmoothMinCutoffHz = 0.3;

        /// <summary>One Euro: меньше сглаживания при быстром движении, по записи владельца (T110h3).</summary>
        public const double SmoothBeta = 0.15;

        /// <summary>One Euro: сглаживание оценки скорости, Гц, по записи владельца (T110h3).</summary>
        public const double SmoothDerivativeCutoffHz = 0.25;

        /// <summary>Точка глаз (начало луча) ушла от выданного дальше этой полосы — движение, метры, по записи владельца (T110h3).</summary>
        public const double StillDeadbandM = 0.02;

        // T110h4, подтягивание к центру дрожания (владелец, 19.12.2026; разборы
        // knowledge/status/reports/T110-cursor-check.md и T110-glitches-check.md): в покое
        // курсора полоса заморозки не действует, выданное направление идёт к сглаженному
        // со скоростью не больше PullSpeedDegPerSec.

        /// <summary>В покое выданный луч идёт к сглаженному не быстрее, градусы в секунду, по записи владельца (T110h4).</summary>
        public const double PullSpeedDegPerSec = 10.0;

        /// <summary>Скорость сглаженного направления ниже — покой курсора, градусы в секунду, по записи владельца (T110h4).</summary>
        public const double PullEnterSpeedDegPerSec = 12.0;

        /// <summary>Скорость сглаженного направления не ниже — выход из покоя, градусы в секунду, по записи владельца (T110h4).</summary>
        public const double PullExitSpeedDegPerSec = 20.0;

        /// <summary>Сколько держится скорость выхода (всплеск в 1–3 кадра покой не рвёт), секунды, по записи владельца (T110h4).</summary>
        public const double PullExitHoldSec = 0.15;

        /// <summary>Выданный отстал от сглаженного дальше этого — выход из покоя, градусы, по записи владельца (T110h4).</summary>
        public const double PullExitLagDeg = 0.5;

        // T110x, листание у края экрана (решение владельца 19.12.2026; правило „Листание у края
        // экрана“): курсор выносят за край окна и держат неподвижно — страница переворачивается;
        // константы читают окно и тесты EdgePager (specs/player/trial-layout-gesture.md, S149).

        /// <summary>Зона листания: курсор за краем окна дальше чем на эту долю ширины; на глаз (T110x).
        /// Время удержания у края из константы переведено в настройку игры (specs/player/trial-settings.md,
        /// T110ae1); окно и тесты подают его в EdgePager из TuningSettings.</summary>
        public const double PageEdgeZone = 0.03;

        /// <summary>Кивок: голова относительно базы опускается не меньше чем, метры.</summary>
        public const double NodMinM = 0.07;

        /// <summary>Покачивание: в каждую сторону не меньше чем, метры.</summary>
        public const double ShakeMinM = 0.07;

        /// <summary>Обе стороны покачивания в пределах этого времени, секунды (T110m2: 1,4 по записи владельца «movements», общая с путём по сдвигу точки).</summary>
        public const double ShakeWindowSec = 1.4;

        /// <summary>
        /// Кивок по углам: наклон головы вниз от базы не меньше чем, градусы (T110m, на глаз,
        /// по записи владельца «movements»: настоящий кивок меняет углы лица на 20–45 градусов).
        /// </summary>
        public const double NodPitchDeg = 12.0;

        /// <summary>Покачивание по углам: в каждую сторону не меньше чем, градусы (T110m2: 12 по записи владельца «movements», было 15).</summary>
        public const double ShakeYawDeg = 12.0;

        /// <summary>
        /// База углов головы обновляется, только когда размах угла за последние
        /// HeadQuietWindowSec не больше этого, градусы (T110m2, по записи владельца
        /// «movements»: покой не больше 7 градусов по 95-му процентилю, движения от 15).
        /// </summary>
        public const double HeadQuietRangeDeg = 14.0;

        /// <summary>Окно размаха углов головы для покоя, секунды (T110m2, по записи владельца).</summary>
        public const double HeadQuietWindowSec = 0.5;

        /// <summary>Кадры без углов головы не дольше этого подряд не сбрасывают базу и взводы, секунды (T110m2, на глаз).</summary>
        public const double AngleGraceSec = 0.5;

        /// <summary>
        /// Кивок вне наведения: размах yaw за NodYawGateSec не больше этого, градусы (T110m2,
        /// по записи владельца: при повороте связка углов лица даёт провал наклона
        /// до −11…−13 градусов, который без условия считался кивком).
        /// </summary>
        public const double NodYawMovingDeg = 10.0;

        /// <summary>Окно размаха yaw для условия кивка вне наведения, секунды (T110m2, по записи владельца).</summary>
        public const double NodYawGateSec = 0.3;

        /// <summary>Кивок вне наведения: yaw отстоит от базы не больше чем на это, градусы (T110m2, по записи владельца).</summary>
        public const double NodYawOffsetDeg = 15.0;

        /// <summary>«Ровная голова»: постоянная времени скользящей базы, секунды.</summary>
        public const double BaselineSec = 1.5;

        /// <summary>Дальше этого от базы голова базу не сдвигает, метры.</summary>
        public const double BaselineFreezeM = 0.03;

        /// <summary>После кивка или покачивания новые жесты не распознаются, секунды.</summary>
        public const double CooldownSec = 0.8;

        /// <summary>Человека нет столько: полный сброс, секунды.</summary>
        public const double GraceSec = 0.5;

        // T110ah, подтверждение второй рукой в сторону (specs/player/trial-gesture-menu-change.md,
        // S152, T110ah1; числа на глаз — калибруются живой пробой): пока одна рука указывает на
        // экран, вторая (противоположная указывающей), отведённая от тела вбок и вытянутая,
        // подтверждает — как кивок. Жест засчитывается один раз, когда рука непрерывно в стороне
        // не меньше SideArmSettleSec; чтобы подтвердить снова, руку опускают (угол меньше
        // SideArmRestDeg) и отводят заново. В начале наведения и при смене указывающей руки
        // вторая рука считается «бывшей опущенной»: если она уже в стороне, подтверждение
        // засчитывается через окно.

        /// <summary>Вторая рука в стороне: угол «плечо → запястье» от вертикали вниз не ниже, градусы.</summary>
        public const double SideArmMinDeg = 45.0;

        /// <summary>Вторая рука в стороне: угол «плечо → запястье» от вертикали вниз не выше, градусы.</summary>
        public const double SideArmMaxDeg = 115.0;

        /// <summary>Вторая рука вытянута: плечо → запястье не короче, метры.</summary>
        public const double SideArmReachMinM = ReachMinM;

        /// <summary>
        /// Доля бокового направления: проекция горизонтальной проекции «плечо → запястье» на
        /// единичный горизонтальный вектор «наружу от тела» (горизонтальная проекция
        /// «середина плеч → это плечо», нормализованная; длина меньше 1e-6 — вектор нулевой
        /// и рука не в стороне) не меньше этой доли длины горизонтальной проекции
        /// «плечо → запястье».
        /// </summary>
        public const double SideArmOutMin = 0.5;

        /// <summary>Вторая рука считается опущенной, когда её угол от вертикали вниз меньше, градусы.</summary>
        public const double SideArmRestDeg = 35.0;

        /// <summary>Окно распознавания: рука непрерывно в стороне столько, прежде чем подтверждение засчитано, секунды.</summary>
        public const double SideArmSettleSec = 0.3;

        private double? _lastSec;
        private double? _absentSince;
        private readonly GestureCooldown _cooldown;
        private readonly PointingHandTracker _pointing;
        private readonly CalmRayTracker _calm;
        private readonly HeadAngleGestures _headAngles;
        private readonly HeadPointGestures _headPoints;
        private readonly SideArmTracker _sideArm;

        public GestureTracker()
        {
            _cooldown = new GestureCooldown(CooldownSec);
            _pointing = new PointingHandTracker(
                PointElevMinRad, PointElevMaxRad, ReachMinM, ForwardMinM, HoldOnSec, HoldOffSec);
            _calm = new CalmRayTracker(
                SmoothMinCutoffHz, SmoothBeta, SmoothDerivativeCutoffHz,
                StillDeadbandDeg, StillDeadbandM, StillSpeedDegPerSec, StillHoldSec, StillMeanSec,
                PullSpeedDegPerSec, PullEnterSpeedDegPerSec, PullExitSpeedDegPerSec, PullExitHoldSec,
                PullExitLagDeg);
            _headAngles = new HeadAngleGestures(
                HeadQuietRangeDeg, HeadQuietWindowSec, NodPitchDeg, NodYawGateSec, NodYawMovingDeg,
                NodYawOffsetDeg, ShakeYawDeg, ShakeWindowSec, BaselineSec, AngleGraceSec, _cooldown);
            _headPoints = new HeadPointGestures(
                NodMinM, ShakeMinM, ShakeWindowSec, BaselineSec, BaselineFreezeM, _cooldown);
            _sideArm = new SideArmTracker(
                SideArmMinDeg, SideArmMaxDeg, SideArmReachMinM, SideArmOutMin, SideArmRestDeg,
                SideArmSettleSec);
        }

        /// <summary>Полный сброс: наведение, база головы и взводы жестов возвращаются в исходное.</summary>
        public void Reset()
        {
            _lastSec = null;
            _absentSince = null;
            _pointing.Reset();
            _calm.Reset();
            _cooldown.Reset();
            _headPoints.Reset();
            _headAngles.Reset();
            _sideArm.Reset();
        }

        /// <summary>Один кадр: pose null означает «человека нет».</summary>
        public GestureFrame Update(double tSec, ReconstructedPose? pose)
        {
            var head = pose?.Find("Head");
            var shoulderLeft = pose?.Find("ShoulderLeft");
            var shoulderRight = pose?.Find("ShoulderRight");
            var elbowLeft = pose?.Find("ElbowLeft");
            var elbowRight = pose?.Find("ElbowRight");
            var wristLeft = pose?.Find("WristLeft");
            var wristRight = pose?.Find("WristRight");
            var human = head != null && shoulderLeft != null && shoulderRight != null
                && elbowLeft != null && elbowRight != null && wristLeft != null && wristRight != null
                && head.Origin != JointOrigin.Invalid && shoulderLeft.Origin != JointOrigin.Invalid
                && shoulderRight.Origin != JointOrigin.Invalid && elbowLeft.Origin != JointOrigin.Invalid
                && elbowRight.Origin != JointOrigin.Invalid && wristLeft.Origin != JointOrigin.Invalid
                && wristRight.Origin != JointOrigin.Invalid;
            if (!human)
            {
                return AbsentFrame(tSec);
            }

            var dt = _lastSec == null ? 0.0 : Math.Max(0.0, tSec - _lastSec.Value);
            _lastSec = tSec;
            _absentSince = null;

            var (hand, handPrev, armDirected) = _pointing.Update(
                tSec, shoulderLeft!, wristLeft!, shoulderRight!, wristRight!);
            _calm.DropHand(hand);

            // Сырой луч указания кадра (specs/player/trial-scene-change.md, S127): кончик кисти
            // по запасу (PointingRay.Tip), начало — точка глаз (PointingRay.Eye); идут наружу в
            // PointingState.RawOrigin/RawTip; указывающей руки нет — нулевые.
            Vec3 rawOrigin = default;
            Vec3 rawTip = default;
            if (hand != PointingHand.None)
            {
                var tip = PointingRay.Tip(pose!, hand);
                if (tip.HasValue)
                {
                    rawTip = tip.Value;
                    var s = hand == PointingHand.Left ? shoulderLeft! : shoulderRight!;
                    rawOrigin = PointingRay.Eye(new Vec3(head!.X, head.Y, head.Z), new Vec3(s.X, s.Y, s.Z), rawTip);
                }
            }

            _calm.Update(tSec, dt, hand, armDirected, rawOrigin, rawTip, shoulderLeft!, shoulderRight!);

            // 1b. Подтверждение второй рукой (S152, T110ah1): Hand не None — вторая рука
            // противоположна указывающей; Hand None (включая кадры памяти HoldOffSec) —
            // SideArmOut ложь, окно распознавания сброшено. Начало наведения и смена
            // указывающей руки: вторая рука считается «бывшей опущенной», окно начинается
            // с этого кадра.
            var sideArmOut = _sideArm.Update(
                tSec, hand, handPrev, shoulderLeft!, wristLeft!, shoulderRight!, wristRight!);

            var pointing = new PointingState(
                hand,
                hand != PointingHand.None ? _calm.YawRad : 0.0,
                hand != PointingHand.None ? _calm.PitchRad : 0.0,
                true,
                hand != PointingHand.None ? _calm.Origin : default,
                hand != PointingHand.None ? _calm.Tip : default,
                hand != PointingHand.None && _calm.Still,
                hand != PointingHand.None && _calm.Still ? _calm.StillOrigin : default,
                hand != PointingHand.None && _calm.Still ? _calm.StillTip : default,
                rawOrigin,
                rawTip,
                hand != PointingHand.None && armDirected,
                sideArmOut,
                _sideArm.ConfirmCount);

            // 2. Кивок и покачивание (T110m): когда у позы есть оба угла головы — только по углам;
            // хотя бы одного угла нет — прежний путь по сдвигу точки относительно середины плеч.
            var hasAngles = pose != null
                && !double.IsNaN(pose.HeadYawDeg) && !double.IsNaN(pose.HeadPitchDeg);
            bool nod;
            bool shake;
            if (hasAngles)
            {
                // Путь по сдвигу точки не работает: его база и взводы сбрасываются, чтобы после
                // пропадания углов не сработал старый взвод. Таймер CooldownSec общий (T110m).
                _headPoints.Reset();
                (nod, shake) = _headAngles.Update(tSec, dt, pose, hand);
            }
            else
            {
                // Углов нет (T110m2): в пределах AngleGraceSec подряд база и взводы углов
                // сохраняются, дольше — сбрасываются (NoteAnglesAbsent); работает путь по
                // сдвигу точки, первый кадр с углами поставит базу углов заново.
                _headAngles.NoteAnglesAbsent(tSec);
                (nod, shake) = _headPoints.Update(tSec, dt, head, shoulderLeft, shoulderRight);
            }

            return new GestureFrame(pointing, nod, shake);
        }

        /// <summary>Кадр без человека: окно второй руки сброшено, угловое окно обнулено; при пропадании дольше GraceSec полный сброс.</summary>
        private GestureFrame AbsentFrame(double tSec)
        {
            _headAngles.NoteAnglesAbsent(tSec);
            if (_absentSince == null)
            {
                _absentSince = _lastSec ?? tSec;
            }

            if (tSec - _absentSince.Value > GraceSec)
            {
                Reset();
            }

            // Человека нет: рука не в стороне, окно сброшено; счётчик наружу идёт
            // последним значением (пока Reset по GraceSec не обнулил его), чтобы окно
            // не увидело ложный рост после короткого пропадания человека.
            _sideArm.NoteAbsent();
            return new GestureFrame(new PointingState(
                PointingHand.None, 0.0, 0.0, false, default, default, false, default, default,
                default, default, false, false, _sideArm.ConfirmCount), false, false);
        }
    }
}
