using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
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
    /// </summary>
    public sealed class GestureTracker
    {
        /// <summary>
        /// Высота центра экрана в системе сенсора для углов наведения (specs/player/trial-gesture-menu.md,
        /// направление d); курсор считается по лучу руки на экран сцены (specs/player/trial-scene.md, S115).
        /// </summary>
        private const double CenterHeightM = 1.20;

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

        private const double Epsilon = 1e-9;

        private double? _lastSec;
        private double? _absentSince;
        private double? _sinceL;
        private double? _sinceR;
        private PointingHand _hand = PointingHand.None;
        private double? _lastDirectedSec;
        private double _lastYaw;
        private double _lastPitch;
        private Vec3 _lastOrigin;
        private Vec3 _lastTip;
        private readonly RaySmoother _smoother = new RaySmoother(SmoothMinCutoffHz, SmoothBeta, SmoothDerivativeCutoffHz);
        private readonly CursorFreeze _freeze = new CursorFreeze(StillDeadbandDeg, StillDeadbandM);
        private readonly StillPointDetector _stillDetector = new StillPointDetector(
            StillSpeedDegPerSec, StillHoldSec, StillMeanSec);

        /// <summary>
        /// Покой курсора (T110h4): в покое полоса заморозки не действует, выданное направление
        /// подтягивается к сглаженному со скоростью не больше PullSpeedDegPerSec.
        /// </summary>
        private readonly CursorCalm _cursorCalm = new CursorCalm(
            PullEnterSpeedDegPerSec, PullExitSpeedDegPerSec, PullExitHoldSec, PullExitLagDeg);

        /// <summary>Выданное направление прошлого кадра (азимут и угол, градусы) — вход покоя курсора (T110h4).</summary>
        private double _issuedAz;
        private double _issuedEl;
        private PointingHand _calmHand = PointingHand.None;
        private bool _lastStill;
        private Vec3 _lastStillOrigin;
        private Vec3 _lastStillTip;
        private double? _baseX;
        private double? _baseY;
        private bool _nodArmed = true;
        private bool _shakeArmed = true;
        private int _shakeSide;
        private double? _shakeSideSec;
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
        private double? _lastGestureSec;

        // Вторая рука в стороне (T110ah1): окно непрерывного SideArmOut, признак «была
        // опущена» после предыдущего подтверждения и счётчик подтверждений.
        private double? _sideArmOutSince;
        private bool _sideArmWasRest = true;
        private int _sideArmConfirmCount;

        /// <summary>Полный сброс: наведение, база головы и взводы жестов возвращаются в исходное.</summary>
        public void Reset()
        {
            _lastSec = null;
            _absentSince = null;
            _sinceL = null;
            _sinceR = null;
            _hand = PointingHand.None;
            _lastDirectedSec = null;
            _lastYaw = 0.0;
            _lastPitch = 0.0;
            _lastOrigin = default;
            _lastTip = default;
            _smoother.Reset();
            _freeze.Reset();
            _stillDetector.Reset();
            _cursorCalm.Reset();
            _issuedAz = 0.0;
            _issuedEl = 0.0;
            _calmHand = PointingHand.None;
            _lastStill = false;
            _lastStillOrigin = default;
            _lastStillTip = default;
            _baseX = null;
            _baseY = null;
            _nodArmed = true;
            _shakeArmed = true;
            _shakeSide = 0;
            _shakeSideSec = null;
            ResetAngleState();
            _lastGestureSec = null;
            _sideArmOutSince = null;
            _sideArmWasRest = true;
            _sideArmConfirmCount = 0;
        }

        /// <summary>Сброс баз и взводов углов головы (T110m): первый кадр с углами ставит базу в углы, окно размаха обнуляется (T110m2).</summary>
        private void ResetAngleState()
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
        private void NoteAnglesAbsent(double tSec)
        {
            _angleSamples.Clear();
            if (_angleAbsentSince == null)
            {
                _angleAbsentSince = tSec;
            }

            if (tSec - _angleAbsentSince.Value > AngleGraceSec)
            {
                ResetAngleState();
            }
        }

        /// <summary>Сброс базы и взводов пути по сдвигу точки (T110m): путь работает, когда углов нет.</summary>
        private void ResetPointState()
        {
            _baseX = null;
            _baseY = null;
            _nodArmed = true;
            _shakeArmed = true;
            _shakeSide = 0;
            _shakeSideSec = null;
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
                NoteAnglesAbsent(tSec);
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
                _sideArmOutSince = null;
                return new GestureFrame(new PointingState(
                    PointingHand.None, 0.0, 0.0, false, default, default, false, default, default,
                    default, default, false, false, _sideArmConfirmCount), false, false);
            }

            var dt = _lastSec == null ? 0.0 : Math.Max(0.0, tSec - _lastSec.Value);
            _lastSec = tSec;
            _absentSince = null;

            // 1. Наведение: ровно одна рука направлена к экрану; опущенная рука держит курсор HoldOffSec.
            var dirL = Directed(shoulderLeft!, wristLeft!);
            var dirR = Directed(shoulderRight!, wristRight!);
            _sinceL = dirL ? (_sinceL ?? tSec) : null;
            _sinceR = dirR ? (_sinceR ?? tSec) : null;
            var hand = PointingHand.None;
            if (dirL != dirR)
            {
                var since = dirL ? _sinceL : _sinceR;
                if (since != null && tSec - since.Value >= HoldOnSec - Epsilon)
                {
                    hand = dirL ? PointingHand.Left : PointingHand.Right;
                    _lastDirectedSec = tSec;
                }
            }
            else if (!dirL && !dirR && _hand != PointingHand.None && _lastDirectedSec != null
                && tSec - _lastDirectedSec.Value <= HoldOffSec)
            {
                hand = _hand;
            }

            var handPrev = _hand;
            _hand = hand;
            var armDirected = hand == PointingHand.Left ? dirL : dirR;
            if (hand == PointingHand.None && _calmHand != PointingHand.None)
            {
                // Указывающая рука потеряна (Hand стало None после HoldOffSec): ступени успокоения
                // сбрасываются, как при смене руки, — следующий подъём руки будет первым кадром
                // наведения (T110h3, первый контур). Покой курсора сбрасывается тоже (T110h4).
                _calmHand = PointingHand.None;
                _smoother.Reset();
                _freeze.Reset();
                _stillDetector.Reset();
                _cursorCalm.Reset();
                _issuedAz = 0.0;
                _issuedEl = 0.0;
                _lastStill = false;
                _lastStillOrigin = default;
                _lastStillTip = default;
            }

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

            if (hand != PointingHand.None && armDirected)
            {
                if (hand != _calmHand)
                {
                    // Новое наведение (или смена руки): фильтр, заморозка, признак остановки
                    // и покой курсора с начала (T110h4).
                    _calmHand = hand;
                    _smoother.Reset();
                    _freeze.Reset();
                    _stillDetector.Reset();
                    _cursorCalm.Reset();
                    _issuedAz = 0.0;
                    _issuedEl = 0.0;
                }

                var v = rawTip - rawOrigin;
                var rawAz = Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
                var rawEl = Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
                var fresh = !_smoother.Started;
                var sample = _smoother.Filter(tSec, rawAz, rawEl, rawOrigin, v.Length);
                // Покой курсора считается до шага выданного направления: по сглаженному кадра
                // и выданному направлению прошлого кадра (отставание — до подтягивания, T110h4).
                var calm = _cursorCalm.Feed(sample.AzimuthDeg, sample.ElevationDeg, _issuedAz, _issuedEl, dt);
                var frozen = _freeze.Feed(
                    sample.AzimuthDeg, sample.ElevationDeg, sample.Origin,
                    calm, PullSpeedDegPerSec * dt);
                _issuedAz = frozen.AzimuthDeg;
                _issuedEl = frozen.ElevationDeg;
                var still = _stillDetector.Feed(
                    tSec, dt, sample.AzimuthDeg, sample.ElevationDeg, sample.Origin, sample.LengthM);
                if (fresh)
                {
                    // Первый кадр наведения: луч наружу равен сырому, без разгона фильтра.
                    _lastOrigin = rawOrigin;
                    _lastTip = rawTip;
                    _lastStill = false;
                    _lastStillOrigin = default;
                    _lastStillTip = default;
                }
                else
                {
                    // Наружу идут выданные заморозкой начало луча (точка глаз) и направление;
                    // кончик восстанавливается по выданному направлению и сглаженной длине луча.
                    // Признак остановки и точка остановки на выданный луч не влияют (T110h3).
                    _lastOrigin = frozen.Origin;
                    _lastTip = frozen.Origin
                        + (DirectionVector(frozen.AzimuthDeg, frozen.ElevationDeg) * sample.LengthM);
                    _lastStill = still.Still;
                    if (still.Still)
                    {
                        _lastStillOrigin = still.AnchorOrigin;
                        _lastStillTip = still.AnchorOrigin
                            + (DirectionVector(still.AnchorAzimuthDeg, still.AnchorElevationDeg) * still.AnchorLengthM);
                    }
                    else
                    {
                        _lastStillOrigin = default;
                        _lastStillTip = default;
                    }
                }

                (_lastYaw, _lastPitch) = Direction(_lastOrigin, _lastTip, shoulderLeft!, shoulderRight!);
            }

            // 1b. Подтверждение второй рукой (S152, T110ah1): Hand не None — вторая рука
            // противоположна указывающей; Hand None (включая кадры памяти HoldOffSec) —
            // SideArmOut ложь, окно распознавания сброшено. Начало наведения и смена
            // указывающей руки: вторая рука считается «бывшей опущенной», окно начинается
            // с этого кадра.
            var sideArmOut = false;
            if (hand != PointingHand.None)
            {
                if (handPrev == PointingHand.None || handPrev != hand)
                {
                    _sideArmWasRest = true;
                    _sideArmOutSince = null;
                }

                var sideShoulder = hand == PointingHand.Left ? shoulderRight! : shoulderLeft!;
                var sideWrist = hand == PointingHand.Left ? wristRight! : wristLeft!;
                sideArmOut = SideArmOut(new Vec3(sideShoulder.X, sideShoulder.Y, sideShoulder.Z),
                    new Vec3(sideWrist.X, sideWrist.Y, sideWrist.Z),
                    new Vec3(shoulderLeft!.X, shoulderLeft.Y, shoulderLeft.Z),
                    new Vec3(shoulderRight!.X, shoulderRight.Y, shoulderRight.Z));
                if (sideArmOut)
                {
                    _sideArmOutSince ??= tSec;
                    if (_sideArmWasRest && tSec - _sideArmOutSince.Value >= SideArmSettleSec - Epsilon)
                    {
                        _sideArmConfirmCount++;
                        _sideArmWasRest = false;
                    }
                }
                else
                {
                    // Окно начинается заново при следующем входе в сторону; рука опущена —
                    // взвод подтверждения возвращается.
                    _sideArmOutSince = null;
                    if (ArmAngleDeg(new Vec3(sideShoulder.X, sideShoulder.Y, sideShoulder.Z),
                            new Vec3(sideWrist.X, sideWrist.Y, sideWrist.Z)) < SideArmRestDeg)
                    {
                        _sideArmWasRest = true;
                    }
                }
            }
            else
            {
                _sideArmOutSince = null;
            }

            var pointing = new PointingState(
                hand,
                hand != PointingHand.None ? _lastYaw : 0.0,
                hand != PointingHand.None ? _lastPitch : 0.0,
                true,
                hand != PointingHand.None ? _lastOrigin : default,
                hand != PointingHand.None ? _lastTip : default,
                hand != PointingHand.None && _lastStill,
                hand != PointingHand.None && _lastStill ? _lastStillOrigin : default,
                hand != PointingHand.None && _lastStill ? _lastStillTip : default,
                rawOrigin,
                rawTip,
                hand != PointingHand.None && armDirected,
                sideArmOut,
                _sideArmConfirmCount);

            // 2. Кивок и покачивание (T110m): когда у позы есть оба угла головы — только по углам;
            // хотя бы одного угла нет — прежний путь по сдвигу точки относительно середины плеч.
            var hasAngles = pose != null
                && !double.IsNaN(pose.HeadYawDeg) && !double.IsNaN(pose.HeadPitchDeg);
            var cooled = _lastGestureSec == null || tSec - _lastGestureSec.Value >= CooldownSec - Epsilon;
            var nod = false;
            var shake = false;
            if (hasAngles)
            {
                // Путь по сдвигу точки не работает: его база и взводы сбрасываются, чтобы после
                // пропадания углов не сработал старый взвод. Таймер CooldownSec общий (T110m).
                ResetPointState();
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
                var sampleCutoff = tSec - HeadQuietWindowSec - Epsilon;
                _angleSamples.RemoveAll(s => s.TSec < sampleCutoff);

                // База каждого угла — экспоненциальное среднее с постоянной времени BaselineSec
                // и обновляется только в покое: размах угла за последние HeadQuietWindowSec не
                // больше HeadQuietRangeDeg (T110m2). Заморозки по расстоянию больше нет: она
                // позволяла базе волочиться за медленным движением и прилипать у крайнего
                // положения (по записи базы уходили на −9,5 градуса по наклону и на +27 и −28
                // по повороту, из-за чего пропадали кивки и не собиралось ни одно покачивание).
                var k = 1.0 - Math.Exp(-dt / BaselineSec);
                if (PeakToPeak(HeadQuietWindowSec, isYaw: true) <= HeadQuietRangeDeg + Epsilon)
                {
                    baseYaw += (yaw - baseYaw) * k;
                    _baseYaw = baseYaw;
                }

                if (PeakToPeak(HeadQuietWindowSec, isYaw: false) <= HeadQuietRangeDeg + Epsilon)
                {
                    basePitch += (pitch - basePitch) * k;
                    _basePitch = basePitch;
                }

                // Кивок: наклон опустился относительно базы не меньше чем на NodPitchDeg;
                // повторно после возврата ближе половины порога и не раньше CooldownSec.
                // Вне наведения (рука не показана) кивок требует ещё неподвижной головы:
                // размах yaw за NodYawGateSec не больше NodYawMovingDeg и yaw отстоит от базы
                // не дальше NodYawOffsetDeg (T110m2: при повороте связка углов лица даёт провал
                // наклона до −11…−13 градусов, который без условия считался кивком; при
                // наведении голова повёрнута к кнопке, условие не действует). Если на кадре
                // фронта условие не выполнено, фронт не засчитан и взвод не тратится: кивок
                // сработает, когда голова успокоится в наклоне.
                var nodDrop = basePitch - pitch;
                if (_angleNodArmed && nodDrop >= NodPitchDeg)
                {
                    var nodGateOk = true;
                    if (hand == PointingHand.None)
                    {
                        nodGateOk = PeakToPeak(NodYawGateSec, isYaw: true) <= NodYawMovingDeg + Epsilon
                            && Math.Abs(yaw - baseYaw) <= NodYawOffsetDeg + Epsilon;
                    }

                    if (nodGateOk)
                    {
                        if (cooled)
                        {
                            nod = true;
                            _lastGestureSec = tSec;
                        }

                        _angleNodArmed = false;
                    }
                }
                else if (!_angleNodArmed && nodDrop <= NodPitchDeg / 2.0)
                {
                    _angleNodArmed = true;
                }

                // Покачивание: поворот ушёл от базы не меньше чем на ShakeYawDeg в одну сторону,
                // затем в другую в пределах ShakeWindowSec; повторно после возврата ближе
                // половины порога и не раньше CooldownSec.
                var dYaw = yaw - baseYaw;
                var side = dYaw >= ShakeYawDeg ? 1 : dYaw <= -ShakeYawDeg ? -1 : 0;
                if (side != 0)
                {
                    if (_angleShakeArmed && _angleShakeSide != 0 && side != _angleShakeSide && _angleShakeSideSec != null
                        && tSec - _angleShakeSideSec.Value <= ShakeWindowSec)
                    {
                        if (cooled)
                        {
                            shake = true;
                            _lastGestureSec = tSec;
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

                if (!_angleShakeArmed && Math.Abs(dYaw) <= ShakeYawDeg / 2.0)
                {
                    _angleShakeArmed = true;
                    _angleShakeSide = 0;
                    _angleShakeSideSec = null;
                }
            }
            else
            {
                // Углов нет (T110m2): в пределах AngleGraceSec подряд база и взводы углов
                // сохраняются, дольше — сбрасываются (NoteAnglesAbsent); работает путь по
                // сдвигу точки, первый кадр с углами поставит базу углов заново.
                NoteAnglesAbsent(tSec);

                var midX = (shoulderLeft!.X + shoulderRight!.X) / 2.0;
                var midY = (shoulderLeft.Y + shoulderRight.Y) / 2.0;
                var headX = head!.X - midX;
                var headY = head.Y - midY;
                double baseX;
                double baseY;
                if (_baseX == null || _baseY == null)
                {
                    baseX = headX;
                    baseY = headY;
                    _baseX = baseX;
                    _baseY = baseY;
                }
                else
                {
                    baseX = _baseX.Value;
                    baseY = _baseY.Value;
                }

                var baseDx = headX - baseX;
                var baseDy = headY - baseY;
                if (Math.Sqrt((baseDx * baseDx) + (baseDy * baseDy)) <= BaselineFreezeM)
                {
                    var k = 1.0 - Math.Exp(-dt / BaselineSec);
                    baseX += baseDx * k;
                    baseY += baseDy * k;
                    _baseX = baseX;
                    _baseY = baseY;
                }

                var dx = headX - baseX;
                var dy = headY - baseY;
                if (_nodArmed && dy <= -NodMinM)
                {
                    if (cooled)
                    {
                        nod = true;
                        _lastGestureSec = tSec;
                    }

                    _nodArmed = false;
                }
                else if (!_nodArmed && dy >= -NodMinM / 2.0)
                {
                    _nodArmed = true;
                }

                var side = dx >= ShakeMinM ? 1 : dx <= -ShakeMinM ? -1 : 0;
                if (side != 0)
                {
                    if (_shakeArmed && _shakeSide != 0 && side != _shakeSide && _shakeSideSec != null
                        && tSec - _shakeSideSec.Value <= ShakeWindowSec)
                    {
                        if (cooled)
                        {
                            shake = true;
                            _lastGestureSec = tSec;
                        }

                        _shakeArmed = false;
                        _shakeSide = 0;
                        _shakeSideSec = null;
                    }
                    else if (_shakeSide != side)
                    {
                        _shakeSide = side;
                        _shakeSideSec = tSec;
                    }
                }

                if (!_shakeArmed && Math.Abs(dx) <= ShakeMinM / 2.0)
                {
                    _shakeArmed = true;
                    _shakeSide = 0;
                    _shakeSideSec = null;
                }
            }

            return new GestureFrame(pointing, nod, shake);
        }

        /// <summary>Рука направлена к экрану: угол над горизонтом в пределах, вытянута, кисть ближе к сенсору.</summary>
        private static bool Directed(ReconstructedJoint s, ReconstructedJoint w)
        {
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;
            var elev = Math.Atan2(vY, Math.Sqrt((vX * vX) + (vZ * vZ)));
            var len = Math.Sqrt((vX * vX) + (vY * vY) + (vZ * vZ));
            return elev >= PointElevMinRad && elev <= PointElevMaxRad
                && len >= ReachMinM && (s.Z - w.Z) >= ForwardMinM;
        }

        /// <summary>Угол «плечо → запястье» от вертикали вниз, градусы (T110ah1).</summary>
        private static double ArmAngleDeg(Vec3 s, Vec3 w)
        {
            var v = w - s;
            var len = v.Length;
            return len < Epsilon ? 0.0 : Math.Acos(Clamp(-v.Y / len, -1.0, 1.0)) * 180.0 / Math.PI;
        }

        /// <summary>
        /// Вторая рука отведена от тела вбок и вытянута (T110ah1): угол «плечо → запястье»
        /// от вертикали вниз в пределах SideArmMinDeg..SideArmMaxDeg, длина не меньше
        /// SideArmReachMinM и проекция горизонтальной проекции «плечо → запястье» на
        /// единичный горизонтальный вектор «наружу от тела» не меньше SideArmOutMin,
        /// умноженного на длину этой горизонтальной проекции.
        /// </summary>
        private static bool SideArmOut(Vec3 s, Vec3 w, Vec3 shoulderLeft, Vec3 shoulderRight)
        {
            var v = w - s;
            var len = v.Length;
            if (len < SideArmReachMinM)
            {
                return false;
            }

            var deg = ArmAngleDeg(s, w);
            if (deg < SideArmMinDeg || deg > SideArmMaxDeg)
            {
                return false;
            }

            var midX = (shoulderLeft.X + shoulderRight.X) / 2.0;
            var midZ = (shoulderLeft.Z + shoulderRight.Z) / 2.0;
            var outX = s.X - midX;
            var outZ = s.Z - midZ;
            var outLen = Math.Sqrt((outX * outX) + (outZ * outZ));
            var hLen = Math.Sqrt((v.X * v.X) + (v.Z * v.Z));
            if (outLen < 1e-6 || hLen < 1e-6)
            {
                return false;
            }

            var dot = ((v.X * outX) + (v.Z * outZ)) / outLen;
            return dot >= SideArmOutMin * hLen;
        }

        /// <summary>
        /// Направление плечо → запястье против направления на центр экрана: yaw положителен, когда
        /// кисть ушла в сторону правой руки человека (знак через положение плеч), pitch — угол v
        /// над горизонтом минус угол d над горизонтом.
        /// </summary>
        private static (double YawRad, double PitchRad) Direction(
            ReconstructedJoint s, ReconstructedJoint w, ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            return Direction(new Vec3(s.X, s.Y, s.Z), new Vec3(w.X, w.Y, w.Z), shoulderLeft, shoulderRight);
        }

        private static (double YawRad, double PitchRad) Direction(
            Vec3 s, Vec3 w, ReconstructedJoint shoulderLeft, ReconstructedJoint shoulderRight)
        {
            var dX = 0.0 - s.X;
            var dY = CenterHeightM - s.Y;
            var dZ = 0.0 - s.Z;
            var vX = w.X - s.X;
            var vY = w.Y - s.Y;
            var vZ = w.Z - s.Z;

            var dhX = dX;
            var dhZ = dZ;
            var vhX = vX;
            var vhZ = vZ;
            var dhLen = Math.Sqrt((dhX * dhX) + (dhZ * dhZ));
            var vhLen = Math.Sqrt((vhX * vhX) + (vhZ * vhZ));
            var sideX = shoulderRight.X - shoulderLeft.X;
            var sideZ = shoulderRight.Z - shoulderLeft.Z;

            var yaw = 0.0;
            if (dhLen > 1e-6 && vhLen > 1e-6)
            {
                var cosA = Clamp(((dhX * vhX) + (dhZ * vhZ)) / (dhLen * vhLen), -1.0, 1.0);
                var signV = Math.Sign((dhZ * vhX) - (dhX * vhZ));
                var signL = Math.Sign((dhZ * sideX) - (dhX * sideZ));
                yaw = Math.Acos(cosA) * signV * signL;
            }

            var pitch = Math.Atan2(vY, vhLen) - Math.Atan2(dY, dhLen);
            return (yaw, pitch);
        }

        private static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        /// <summary>
        /// Единичный вектор направления по азимуту и углу над горизонтом (градусы): азимут 0 —
        /// к экрану (от сенсора, вдоль −Z), положительный — к +X; соответствуют Atan2(vX, −vZ)
        /// и Atan2(vY, горизонтальная длина).
        /// </summary>
        private static Vec3 DirectionVector(double azimuthDeg, double elevationDeg)
        {
            var az = azimuthDeg * Math.PI / 180.0;
            var el = elevationDeg * Math.PI / 180.0;
            var cosEl = Math.Cos(el);
            return new Vec3(cosEl * Math.Sin(az), Math.Sin(el), -cosEl * Math.Cos(az));
        }
    }
}
