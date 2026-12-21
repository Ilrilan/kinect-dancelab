using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Цель жеста: кнопка или элемент с прикреплённым действием; границы в координатах корня окна (S74).</summary>
    internal readonly struct GestureTarget
    {
        public GestureTarget(FrameworkElement element, Rect bounds)
        {
            Element = element;
            Bounds = bounds;
        }

        public FrameworkElement Element { get; }

        public Rect Bounds { get; }
    }

    /// <summary>
    /// Слой жестов окна (specs/player/trial-gesture-menu.md, редакция 2, S73-S77): часы трекера, курсор
    /// строго за рукой со сглаживанием, ореолы всех целей (GestureTargetsMath.Build), выбранный элемент
    /// по ореолу под курсором с отпуском по HystFrac, нажатие кивком по переднему фронту сигнала,
    /// событие покачивания. Курсор идёт по лучу руки на плоскость экрана сцены
    /// (specs/player/trial-scene.md, S115); пересечения нет — последняя точка, где оно было,
    /// или центр окна. Прилипания к кнопкам и нажатия задержкой нет, кольца задержки нет.
    /// Владелец жестового курсора (specs/player/trial-architecture.md, принципы 2 и 3, T111f2a):
    /// строки журнала о курсоре, голове и наведении пишет он сам — JournalCursor, JournalHead,
    /// WriteSensorLine, наблюдатель hover. Альтернативные подтверждения — тоже его события
    /// (specs/player/trial-gesture-menu-change.md T110ah2; specs/player/trial-gesture-menu-confirmation.md
    /// S153, T153b): вторая рука в сторону (фронт SideArmConfirmCount трекера) и нога
    /// (свой FootConfirmTracker, Update позой того же вызова); с наведённой целью правая нога
    /// и вторая рука нажимают её тем же путём, что кивок, иначе — события SideArm и Foot
/// со стороной, команды из них подаёт GestureInput. Строки ввода side-arm и foot пишет
/// контроллер. Удержание курсора в ореоле цели (specs/player/trial-gesture-menu-confirmation.md
/// S154, T154a): состояние HoldTarget, HoldElapsedSec, HoldProgress, HoldArmed — время
/// HoldSec ставит окно из настроек; строку ввода hold пишет контроллер.
/// Включатели способов (specs/player/trial-gesture-menu-confirmation.md, S156, T156):
/// Methods — маска ConfirmMethods, окно — единственный писатель — собирает её из настроек;
/// выключенный способ не даёт ни нажатия, ни события, ни строки ввода.
/// </summary>
    internal sealed class GestureController
    {
        public const double CursorSmooth = 0.3;

        private readonly GestureTracker tracker = new GestureTracker();
        private readonly FootConfirmTracker footTracker = new FootConfirmTracker(); // нога (S153, T153b): своему курсору не нужен
        private readonly List<Rect> haloBounds = new List<Rect>();
        private double clockSec;
        private bool cursorVisible;
        private double cursorX;
        private double cursorY;
        private bool rayHitSeen;                                // пересечение луча с экраном уже было (S115)
        private double rayHitX;                                 // последняя точка пересечения, пиксели окна
        private double rayHitY;
        private int selectedIndex;
        private FrameworkElement? activeElement;
        private bool nodWasOn;                                 // сигнал Nod на прошлом кадре: нажатие по переднему фронту (строка 228)
        private int lastSideArmConfirmCount;                   // счётчик второй руки прошлого кадра: фронт роста (T110ah2)
        private int lastFootConfirmCount;                      // счётчик ноги прошлого кадра: фронт роста (S153, T153b)
        private FrameworkElement? holdTarget;                  // цель, на которой копится удержание (S154, T154a)
        private double holdElapsedSec;                         // накопленные секунды удержания на HoldTarget
        private bool holdArmed;                                // может ли удержание нажать: ложь после нажатия до ухода курсора
        private Rect activeBounds;
        private PointingState? lastPointing;                   // покой и рука последнего кадра (S149, T110y2)

        // размер окна последних вызовов Step (T111f2a): доли окна в строках журнала
        private double lastStepWidth;
        private double lastStepHeight;

        // углы головы позы, поданной в Step на этом тике (T111f2a из окна, T110ai1): запоминаются
        // в начале Step — обработчики жестов зовутся из Step и читают их в журнале; NaN — углов нет
        private double journalHeadYawDeg = double.NaN;
        private double journalHeadPitchDeg = double.NaN;

        // размах углов головы между написанными тактами sensor (T110ai1): копится по пробам тиков,
        // когда человек виден (LastPointing с PersonVisible); сбрасывается, когда Heartbeat
        // вернул true (строка написана)
        private double hbHeadPitchMin = double.PositiveInfinity;
        private double hbHeadPitchMax = double.NegativeInfinity;
        private double hbHeadYawMin = double.PositiveInfinity;
        private double hbHeadYawMax = double.NegativeInfinity;
        private int hbHeadAngleFrames;   // кадры с человеком и углами лица
        private int hbHeadNoAngleFrames; // кадры с человеком без углов лица

        // проба головы тика (правка первого контура T110ai1, T111f2a): ставится только реальным
        // Step — на тиках без Step (жесты выключены, заморожены, Reset) размах не копится
        private bool journalHeadTickSet;
        private bool journalHeadTickPersonVisible;
        private double journalHeadTickYawDeg = double.NaN;
        private double journalHeadTickPitchDeg = double.NaN;

        /// <summary>Клавиша G: жесты включены.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Сколько раз вызван Step (для регрессии: где жесты не должны вызываться).</summary>
        public int StepCount { get; private set; }

        /// <summary>Подтверждения второй рукой, прошедшие через Step (T110ah2): растут на
        /// фронте счётчика трекера; Reset обнуляет.</summary>
        public int SideArmConfirmCount { get; private set; }

        /// <summary>Время удержания из настроек игры (S154, T154a): окно — единственный
        /// писатель — ставит его из TuningSettings.HoldSec при старте и в ApplyTuning.
        /// До первой установки — умолчание настройки.</summary>
        public double HoldSec { get; set; } = TuningSettings.DefaultHoldSec;

        /// <summary>Маска включённых способов подтверждения (S156, T156): окно — единственный
        /// писатель — собирает её из TuningSettings при старте и в ApplyTuning. Выключенный
        /// способ не даёт ни нажатия, ни события, ни строки ввода. До первой установки —
        /// все способы включены.</summary>
        public ConfirmMethods Methods { get; set; } = ConfirmMethods.All;

        /// <summary>Цель, на которой копится удержание (S154, T154a); курсор вне ореолов — null.</summary>
        public FrameworkElement? HoldTarget => holdTarget;

        /// <summary>Накопленные секунды удержания на HoldTarget (S154): растёт тактами, пока
        /// курсор на той же цели; уход с цели или нажатие другим способом обнуляют.</summary>
        public double HoldElapsedSec => holdElapsedSec;

        /// <summary>Прогресс удержания 0…1 (S154): доля накопления от HoldSec; нажатие другим
        /// способом и нажатие удержанием сбрасывают в 0.</summary>
        public double HoldProgress { get; private set; }

        /// <summary>Может ли удержание нажать текущую цель (S154): ложь от нажатия (удержанием,
        /// кивком, второй рукой, ногой) до ухода курсора из ореола цели.</summary>
        public bool HoldArmed => holdArmed;

        /// <summary>Источник последнего нажатия цели (T110ah2, раздел «Окно: слой жестов»):
        /// «nod», «side-arm», «foot»; «hold» появится вместе с подтверждением удержанием
        /// (S154). До первого нажатия — пустая строка.</summary>
        public string LastConfirmSource { get; private set; } = string.Empty;

        public bool CursorVisible => cursorVisible;
        public double CursorX => cursorX;
        public double CursorY => cursorY;

        /// <summary>Указывающая рука и признак покоя последнего кадра трекера (S149, T110y2):
        /// листанию у края Pointing.Still нужен от того же кадра, что и курсор, — без второго
        /// GestureTracker в окне.</summary>
        public PointingState? LastPointing => lastPointing;

        /// <summary>Журнал сеанса, если он присоединён (T111f2a): владелец строк о курсоре.</summary>
        public SessionJournal? Journal { get; private set; }

        /// <summary>Присоединить журнал (T111f2a): наблюдатель hover — вход и выход курсора из
        /// цели (T110ai1, S13), значение — подпись выбранной цели или «нет», причина без ввода
        /// «курсор жеста». Журнала нет — строки о курсоре не пишутся.</summary>
        public void AttachJournal(SessionJournal? journal)
        {
            Journal = journal;
            journal?.Watch("hover", HoverWatch, "курсор жеста");
        }

        public bool HasTarget => activeElement != null;
        public FrameworkElement? ActiveElement => activeElement;

        /// <summary>Ореол выбранного элемента (S74).</summary>
        public Rect ActiveBounds => activeBounds;

        /// <summary>Ореолы всех целей, в порядке targets (S95).</summary>
        public IReadOnlyList<Rect> HaloBounds => haloBounds;

        /// <summary>Цель нажата кивком.</summary>
        public event Action<FrameworkElement>? Activated;

        /// <summary>Кивок без выбранного элемента (S121, T110b): «да» экрана-вопроса решает окно
        /// по preGame.HeadAnswer; когда элемент выбран, кивок нажимает его, и события нет.</summary>
        public event Action? FreeNod;

        /// <summary>Подтверждение второй рукой без выбранного элемента (S152, T110ah2):
        /// команду Confirm(Gesture) из него подаёт источник жестов (trial-architecture,
        /// GestureInput); строку ввода side-arm пишет контроллер — владелец журнала курсора.</summary>
        public event Action? SideArm;

        /// <summary>Подтверждение ногой без наведённой цели (S153, T153b): Right — «да»
        /// (Confirm(Gesture)), Left — «нет» (Cancel(Gesture)); команда — у источника жестов,
        /// строку ввода foot пишет контроллер. С наведённой целью правая нога нажимает её,
        /// события нет.</summary>
        public event Action<FootSide>? Foot;

        /// <summary>Покачивание головой: «нет, назад».</summary>
        public event Action? Shake;

        /// <summary>Курсор появился или пропал.</summary>
        public event Action? PointingChanged;

        /// <summary>При смене экрана или выключении: курсор, выбор и сглаживание начинаются заново.</summary>
        public void Reset()
        {
            tracker.Reset();
            clockSec = 0.0;
            cursorVisible = false;
            cursorX = 0.0;
            cursorY = 0.0;
            rayHitSeen = false;
            rayHitX = 0.0;
            rayHitY = 0.0;
            nodWasOn = false;
            ResetHold();                         // удержание курсора: смена экрана начинает накопление заново (S154, T154a)
            footTracker.Reset();                 // нога: попытки и счётчик с начала наведения (S153, T153b)
            lastSideArmConfirmCount = 0;         // фронты второй руки и ноги — с чистого листа (T110ah2)
            lastFootConfirmCount = 0;
            SideArmConfirmCount = 0;
            Select(-1, Array.Empty<GestureTarget>());
            haloBounds.Clear();
        }

        /// <summary>Один тик: поза человека (null: человека нет), цели видимого экрана, размер окна,
        /// экран сцены (null: плоскости нет, S115, T110b — кивок и покачивание считаются,
        /// курсор и выбор не считаются, S121).</summary>
        public void Step(double dtSec, ReconstructedPose? pose, IReadOnlyList<GestureTarget> targets, double width, double height, ScreenPlane? screen)
        {
            StepCount++;
            lastStepWidth = width;
            lastStepHeight = height;
            JournalRememberPose(pose); // углы головы — до обработчиков жестов: они зовутся из Step и читают их (T111f2a)
            if (!Enabled)
            {
                return; // выключенные жесты: окно само очищает слой (S79)
            }

            clockSec += dtSec;
            var methods = Methods; // маска этого тика (S156): выключенный способ молчит весь тик
            var frame = tracker.Update(clockSec, pose);
            lastPointing = frame.Pointing; // покой руки последнего кадра — листанию у края (S149, T110y2)
            if (methods.Foot)
            {
                footTracker.Update(dtSec, pose); // нога: поза того же вызова (S153, T153b), курсору и руке не нужна; выключенная нога счётчик не ведёт (S156)
            }

            JournalSampleHeadTick(); // проба тика: кадр этого Step, человек виден по LastPointing (T111f2a)
            var nodPressed = methods.Nod && frame.Nod && !nodWasOn; // передний фронт: сигнал Nod стал истиной (строка 228); выключенный кивок не нажимает и не зовёт FreeNod (S156)
            nodWasOn = frame.Nod; // сигнал ведётся и при выключенном кивке: включение не даёт фантомного нажатия (S156)
            var sideArmPressed = frame.Pointing.SideArmConfirmCount > lastSideArmConfirmCount; // фронт счётчика второй руки (T110ah2)
            lastSideArmConfirmCount = frame.Pointing.SideArmConfirmCount;
            if (sideArmPressed)
            {
                if (methods.SideArm)
                {
                    SideArmConfirmCount++;
                }
                else
                {
                    sideArmPressed = false; // выключенная вторая рука: ни счётчика, ни нажатия, ни строки (S156)
                }
            }

            var footConfirmCount = footTracker.ConfirmCount;
            var footPressed = footConfirmCount > lastFootConfirmCount; // фронт счётчика ноги (S153, T153b)
            lastFootConfirmCount = footConfirmCount;
            if (frame.Shake && methods.Shake)
            {
                Shake?.Invoke();
            }

            if (screen == null)
            {
                // Плоскость пропала (S115, T110d): нарисованный курсор не остаётся — курсор скрыт,
                // выбор и ореолы пусты, об исчезновении курсора узнаёт слой окна
                if (cursorVisible || activeElement != null)
                {
                    cursorVisible = false;
                    Select(-1, Array.Empty<GestureTarget>());
                    haloBounds.Clear();
                    PointingChanged?.Invoke();
                }

                // Плоскости экрана нет (S115, T110b): кивок и покачивание считаются, курсора,
                // ореолов и выбора нет — CursorVisible остаётся ложью, ореолы пусты.
                // Курсора нет — удержание сброшено и взведено (S154, T154a)
                ResetHold();
                HandlePresses(nodPressed, sideArmPressed, footPressed);
                return;
            }

            if (frame.Pointing.Hand == PointingHand.None)
            {
                if (cursorVisible)
                {
                    cursorVisible = false;
                    Select(-1, Array.Empty<GestureTarget>()); // пропажа курсора сбрасывает выбор (строка 223)
                    haloBounds.Clear(); // ореолы скрыты вместе с курсором (S95)
                    PointingChanged?.Invoke();
                }

                // Плоскость есть, указывающей руки нет (T110i3, S76, S121): игрок на экранах-вопросах
                // стоит с опущенными руками, кивок и покачивание считаются, как без плоскости, —
                // тот же HandlePresses; покачивание учтено выше, до веток. Курсора, ореолов и
                // выбора нет — CursorVisible остаётся ложью. Ноге указывающая рука не нужна (S153).
                // Курсора нет — удержание сброшено и взведено (S154, T154a)
                ResetHold();
                HandlePresses(nodPressed, sideArmPressed, footPressed);
                return;
            }

            var (x, y) = CursorFromRay(frame.Pointing, screen, width, height);
            if (!cursorVisible)
            {
                cursorVisible = true;
                cursorX = x;
                cursorY = y;
                PointingChanged?.Invoke();
            }
            else
            {
                cursorX += (x - cursorX) * CursorSmooth;
                cursorY += (y - cursorY) * CursorSmooth;
            }

            // ореолы всех целей считаются по границам целей и высоте окна (S95); кнопки полосы
            // (Tag «band-target», «Считалка» редакции 3, T110y1) — по BuildStrip: зона по границам
            // кнопки, соседи не расталкиваются (зазор полосы 0,011-0,031 H задан раскладкой),
            // прочие цели — по Build с раздвижкой пар до 0,10 H; группы между собой не мешают
            haloBounds.Clear();
            var zones = new Zone[targets.Count];
            var stripIndexes = new List<int>();
            var otherIndexes = new List<int>();
            for (var i = 0; i < targets.Count; i++)
            {
                var bounds = targets[i].Bounds;
                zones[i] = new Zone(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
                if ((targets[i].Element.Tag as string) == "band-target")
                {
                    stripIndexes.Add(i);
                }
                else
                {
                    otherIndexes.Add(i);
                }
            }

            var stripBounds = new Zone[stripIndexes.Count];
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                stripBounds[i] = zones[stripIndexes[i]];
            }

            var otherBounds = new Zone[otherIndexes.Count];
            for (var i = 0; i < otherIndexes.Count; i++)
            {
                otherBounds[i] = zones[otherIndexes[i]];
            }

            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                zones[stripIndexes[i]] = builtStrip[i];
            }

            for (var i = 0; i < otherIndexes.Count; i++)
            {
                zones[otherIndexes[i]] = builtOther[i];
            }

            var built = zones;
            for (var i = 0; i < built.Length; i++)
            {
                haloBounds.Add(new Rect(built[i].X, built[i].Y, built[i].Width, built[i].Height));
            }

            // выбранный элемент: ореол, в котором стоит курсор; выбранный держится, пока курсор не
            // вышел из его ореола снаружи больше чем на HystFrac, или внутри ореола не оказался
            // центр другой цели (строка 223)
            var keep = selectedIndex < built.Length ? selectedIndex : -1;
            if (keep >= 0)
            {
                var zone = built[keep];
                var hyst = GestureTargetsMath.HystFrac * height;
                if (cursorX < zone.X - hyst || cursorX > zone.Right + hyst
                    || cursorY < zone.Y - hyst || cursorY > zone.Bottom + hyst)
                {
                    keep = -1;
                }
                else
                {
                    var picked = GestureTargetsMath.Pick(built, cursorX, cursorY);
                    if (picked >= 0 && picked != keep)
                    {
                        keep = picked;
                    }
                }
            }

            if (keep < 0)
            {
                keep = GestureTargetsMath.Pick(built, cursorX, cursorY);
            }

            Select(keep, targets);

            // удержание курсора (S154, T154a): курсор вне ореолов — цель потеряна, накопление
            // сброшено и удержание взведено; курсор пришёл на другую цель — накопление заново;
            // выключенное удержание цели не читает (S156)
            if (methods.CursorHold)
            {
                UpdateHoldArrival();
            }

            // нажатие только кивком при выбранном элементе, по переднему фронту сигнала (строка 228):
            // сигнал Nod держится ложью и становится истиной, тогда цель нажимается; если сигнал
            // держится истиной несколько кадров, нажатие одно. Отдельный кивок после паузы трекера
            // (0,8 секунды) нажимает ту же цель снова, отводить руку не нужно: так листают страницы.
            // Кивок без выбранного элемента зовёт FreeNod: «да» экрана-вопроса решает окно (S121, T110b)
            HandlePresses(nodPressed, sideArmPressed, footPressed);

            // накопление удержания — после нажатий: нажавшая этот тик цель другим способом
            // (кивок, вторая рука, нога) обнулила накопление и разрядила удержание (S154)
            UpdateHoldTick(dtSec);
        }

        /// <summary>Нажатия этого тика (T110ah2, S153/T153b): кивок по фронту сигнала, вторая
        /// рука и нога по фронту счётчиков — все по одному нажатию на выдвижение.</summary>
        private void HandlePresses(bool nodPressed, bool sideArmPressed, bool footPressed)
        {
            HandleNodPress(nodPressed);
            HandleSideArmPress(sideArmPressed);
            HandleFootPress(footPressed);
        }

        /// <summary>Кивок по переднему фронту (строка 228): с выбранным элементом — нажатие (S76),
        /// без него — FreeNod, окно решает по экрану-вопросу (S121, T110b).</summary>
        private void HandleNodPress(bool nodPressed)
        {
            if (!nodPressed)
            {
                return;
            }

            if (activeElement != null)
            {
                LastConfirmSource = "nod"; // источник последнего нажатия (T110ah2)
                DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                Activate(activeElement);
            }
            else
            {
                FreeNod?.Invoke();
            }
        }

        /// <summary>Вторая рука по фронту счётчика (S152, T110ah2): с выбранным элементом —
        /// нажатие тем же путём, что кивок (LastConfirmSource «side-arm»), без него — строка
        /// ввода side-arm (пишет контроллер, владелец) и событие SideArm: команду Confirm
        /// из него подаёт источник жестов. Строка — до всех проверок окна.</summary>
        private void HandleSideArmPress(bool sideArmPressed)
        {
            if (!sideArmPressed)
            {
                return;
            }

            if (activeElement != null)
            {
                LastConfirmSource = "side-arm";
                DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                Activate(activeElement);
                return;
            }

            Journal?.Input("side-arm", "вторая рука в сторону; " + JournalCursor() + "; " + JournalHead());
            SideArm?.Invoke();
        }

        /// <summary>Нога по фронту счётчика (S153, T153b): правая с наведённой целью — нажатие
        /// (LastConfirmSource «foot»), иначе событие Foot со стороной: Right — «да», Left —
        /// всегда «нет» (цель не нажимает). Строку ввода foot пишет контроллер (владелец).</summary>
        private void HandleFootPress(bool footPressed)
        {
            if (!footPressed)
            {
                return;
            }

            var side = footTracker.LastConfirm;
            if (side == FootSide.None)
            {
                return; // страховка: фронт счётчика всегда несёт сторону подтверждения
            }

            if (side == FootSide.Right && activeElement != null)
            {
                LastConfirmSource = "foot";
                DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                Activate(activeElement);
                return;
            }

            Journal?.Input("foot", (side == FootSide.Right ? "нога правая" : "нога левая")
                + "; " + JournalCursor() + "; " + JournalHead());
            Foot?.Invoke(side);
        }

        /// <summary>Удержание курсора (S154, задача T154a): пока курсор в ореоле одной цели
        /// HoldSec из настроек игры, цель нажимается тем же путём, что кивок (Activate) с
        /// источником «hold»; чтобы нажать ту же цель ещё раз, курсор уводят и наводят снова.
        /// Без наведённой цели удержание ничего не делает; листанию у края не мешает (у края
        /// курсор не на цели).</summary>

        /// <summary>Сброс удержания с взводом (курсор ушёл с цели, пропал или Reset): цель
        /// потеряна, накопление обнулено, удержание может нажать следующую пришедшую цель.</summary>
        private void ResetHold()
        {
            holdTarget = null;
            holdElapsedSec = 0.0;
            HoldProgress = 0.0;
            holdArmed = true;
        }

        /// <summary>Разряд удержания с сохранением цели (нажатие наведённой цели другим
        /// способом — кивком, второй рукой, ногой или самим удержанием): накопление обнулено,
        /// удержание не нажимает, пока курсор не уйдёт из ореола и не вернётся (S154).</summary>
        private void DisarmHold()
        {
            holdElapsedSec = 0.0;
            HoldProgress = 0.0;
            holdArmed = false;
        }

        /// <summary>Приход курсора на цель этого тика (S154): та же цель — накопление продолжается;
        /// другая цель или потеря цели — накопление заново, удержание взведено.</summary>
        private void UpdateHoldArrival()
        {
            if (activeElement == null)
            {
                if (holdTarget != null)
                {
                    ResetHold(); // курсор ушёл с цели: взвод до возврата (S154)
                }

                return;
            }

            if (!ReferenceEquals(holdTarget, activeElement))
            {
                holdTarget = activeElement; // курсор пришёл на новую цель: накопление с нуля (S154)
                holdElapsedSec = 0.0;
                HoldProgress = 0.0;
                holdArmed = true;
            }
        }

        /// <summary>Накопление такта (S154): с наведённой и взведённой целью HoldElapsedSec
        /// растёт на такт, HoldProgress идёт от 0 к 1 за HoldSec; когда накопление достигло
        /// HoldSec — строка ввода hold, нажатие тем же путём, что кивок (Activate), разряд
        /// до ухода курсора из ореола. Нажатая этим тиком другим способом цель уже разряжена
        /// (DisarmHold в обработчиках нажатий) и не накапливает.</summary>
        private void UpdateHoldTick(double dtSec)
        {
            if (!Methods.CursorHold)
            {
                return; // выключенное удержание не накапливает и не нажимает (S156, T156)
            }

            var target = holdTarget;
            if (target == null || !holdArmed)
            {
                return;
            }

            holdElapsedSec += dtSec;
            HoldProgress = HoldSec > 0.0 ? Math.Min(1.0, holdElapsedSec / HoldSec) : 1.0;
            if (holdElapsedSec < HoldSec)
            {
                return;
            }

            Journal?.Input("hold", "удержание курсора: " + ElementLabels.Label(target)
                + "; " + holdElapsedSec.ToString("0.0", CultureInfo.InvariantCulture));
            LastConfirmSource = "hold"; // источник последнего нажатия (S154, T154a)
            DisarmHold(); // повторное нажатие той же цели — только после ухода и возврата курсора (S154)
            Activate(target);
        }

        /// <summary>Строка такта sensor (T111f2a, T110ad2, T110ai1): вступление от окна
        /// (baseDetails — «кадров/с …, людей N»), часть курсора и часть головы добавляет
        /// владелец; журналу отдаётся Heartbeat — sensor не чаще раза в секунду. Накопитель
        /// размаха сбрасывается, только если строка написана (Heartbeat вернул true);
        /// журнала нет — ничего не делает.</summary>
        public void WriteSensorLine(string baseDetails)
        {
            var journal = Journal;
            if (journal == null)
            {
                return;
            }

            // размах головы между написанными тактами (T110ai1): только из пробы тика — тика,
            // где Step реально вызван, по человеку этого Step
            if (journalHeadTickSet && journalHeadTickPersonVisible)
            {
                if (!double.IsNaN(journalHeadTickPitchDeg) && !double.IsNaN(journalHeadTickYawDeg))
                {
                    hbHeadPitchMin = Math.Min(hbHeadPitchMin, journalHeadTickPitchDeg);
                    hbHeadPitchMax = Math.Max(hbHeadPitchMax, journalHeadTickPitchDeg);
                    hbHeadYawMin = Math.Min(hbHeadYawMin, journalHeadTickYawDeg);
                    hbHeadYawMax = Math.Max(hbHeadYawMax, journalHeadTickYawDeg);
                    hbHeadAngleFrames++;
                }
                else
                {
                    hbHeadNoAngleFrames++;
                }
            }

            journalHeadTickSet = false; // проба потреблена: до следующего Step размах не копится (T111f2a)
            var written = journal.Heartbeat(baseDetails + SensorCursorPart() + JournalHeadRange());
            if (written)
            {
                hbHeadPitchMin = double.PositiveInfinity;
                hbHeadPitchMax = double.NegativeInfinity;
                hbHeadYawMin = double.PositiveInfinity;
                hbHeadYawMax = double.NegativeInfinity;
                hbHeadAngleFrames = 0;
                hbHeadNoAngleFrames = 0;
            }
        }

        /// <summary>Часть курсора такта sensor (T110ai1): видимый курсор — доли окна и пиксели,
        /// цель под курсором или «цели нет»; скрытый — часть опущена. Размер окна — параметры
        /// width и height последнего вызова Step (T111f2a).</summary>
        private string SensorCursorPart()
        {
            var inv = CultureInfo.InvariantCulture;
            return CursorVisible
                ? " курсор " + (CursorX / Math.Max(1.0, lastStepWidth)).ToString("0.000", inv)
                    + "," + (CursorY / Math.Max(1.0, lastStepHeight)).ToString("0.000", inv)
                    + ", пикс " + Math.Round(CursorX).ToString("0", inv)
                    + "," + Math.Round(CursorY).ToString("0", inv)
                    + (HasTarget ? ", цель " + ElementLabels.Label(ActiveElement!) : ", цели нет")
                : string.Empty;
        }

        /// <summary>Часть головы такта sensor (T110ai1): размах наклона и поворота за секунду
        /// по кадрам с человеком; были и кадры без углов — «, без углов K кадров»; только кадры
        /// без углов — «положение головы»; кадров с человеком не было — часть опущена.</summary>
        private string JournalHeadRange()
        {
            var inv = CultureInfo.InvariantCulture;
            if (hbHeadAngleFrames > 0)
            {
                return ", голова: углы лица, наклон " + hbHeadPitchMin.ToString("0.0", inv)
                    + "…" + hbHeadPitchMax.ToString("0.0", inv)
                    + ", поворот " + hbHeadYawMin.ToString("0.0", inv)
                    + "…" + hbHeadYawMax.ToString("0.0", inv)
                    + (hbHeadNoAngleFrames > 0
                        ? ", без углов " + hbHeadNoAngleFrames.ToString(inv) + " кадров"
                        : string.Empty);
            }

            return hbHeadNoAngleFrames > 0 ? ", голова: положение головы, углов лица нет" : string.Empty;
        }

        /// <summary>Состояние курсора для строк журнала (T110ai1, контракт «Окно», T111f2a):
        /// показан — пиксели и доли окна, цель под курсором или «цели нет», число целей;
        /// скрыт — «курсор скрыт, целей 0».</summary>
        public string JournalCursor()
        {
            var inv = CultureInfo.InvariantCulture;
            if (!CursorVisible)
            {
                return "курсор скрыт, целей 0";
            }

            return "курсор " + Math.Round(CursorX).ToString("0", inv)
                + " пикс, " + Math.Round(CursorY).ToString("0", inv) + " пикс ("
                + (CursorX / Math.Max(1.0, lastStepWidth)).ToString("0.000", inv) + "; "
                + (CursorY / Math.Max(1.0, lastStepHeight)).ToString("0.000", inv) + "), "
                + (HasTarget ? "цель " + ElementLabels.Label(ActiveElement!) : "цели нет")
                + ", целей " + HaloBounds.Count.ToString(inv);
        }

        /// <summary>Голова для строк журнала (T110ai1, T111f2a): углы позы, поданной в Step
        /// на этом тике; один знак, инвариантная культура; углов в позе нет — «голова: углов нет».</summary>
        public string JournalHead()
        {
            if (double.IsNaN(journalHeadYawDeg) || double.IsNaN(journalHeadPitchDeg))
            {
                return "голова: углов нет";
            }

            var inv = CultureInfo.InvariantCulture;
            return "голова наклон " + journalHeadPitchDeg.ToString("0.0", inv)
                + "°, поворот " + journalHeadYawDeg.ToString("0.0", inv) + "°";
        }

        /// <summary>Запомнить углы головы позы перед кадром трекера (T110ai1, T111f2a):
        /// обработчики жестов зовутся из Step и читают их через JournalHead.</summary>
        private void JournalRememberPose(ReconstructedPose? pose)
        {
            journalHeadYawDeg = pose?.HeadYawDeg ?? double.NaN;
            journalHeadPitchDeg = pose?.HeadPitchDeg ?? double.NaN;
        }

        /// <summary>Проба головы тика для такта sensor (правка первого контура T110ai1, T111f2a):
        /// ставится в Step после кадра трекера — человек виден по LastPointing этого Step, углы —
        /// запомненные JournalRememberPose позы, поданной в Step. Потребляется WriteSensorLine:
        /// на тиках без Step размах не копится.</summary>
        private void JournalSampleHeadTick()
        {
            journalHeadTickSet = true;
            journalHeadTickPersonVisible = lastPointing?.PersonVisible == true;
            journalHeadTickYawDeg = journalHeadYawDeg;
            journalHeadTickPitchDeg = journalHeadPitchDeg;
        }

        /// <summary>Значение наблюдателя hover (T110ai1, T111f2a): подпись выбранной цели,
        /// иначе «нет»; причина строк наведения — «курсор жеста», поэтому Unexplained их не считает.</summary>
        private string HoverWatch()
        {
            return HasTarget ? ElementLabels.Label(ActiveElement!) : "нет";
        }

        /// <summary>Выбор цели по индексу ореола.</summary>
        private void Select(int index, IReadOnlyList<GestureTarget> targets)
        {
            selectedIndex = index;
            activeElement = index >= 0 && index < targets.Count ? targets[index].Element : null;
            activeBounds = index >= 0 && index < haloBounds.Count ? haloBounds[index] : default;
        }

        /// <summary>
        /// Курсор по лучу руки (specs/player/trial-scene.md, S115): пересечение луча плечо → запястье
        /// с плоскостью экрана сцены; пересечения нет — последняя точка, где оно было, или центр окна.
        /// </summary>
        private (double X, double Y) CursorFromRay(PointingState pointing, ScreenPlane screen, double width, double height)
        {
            var ray = new AimRay(pointing.Origin, (pointing.Tip - pointing.Origin).Normalized());
            var hit = GestureMath.ToScreen(ray, screen, width, height);
            if (hit.HasValue)
            {
                rayHitSeen = true;
                rayHitX = hit.Value.X;
                rayHitY = hit.Value.Y;
            }

            return rayHitSeen ? (rayHitX, rayHitY) : (width / 2.0, height / 2.0);
        }

        /// <summary>Нажатие цели (S76): событие Activated поднимается всегда (журнал и обучение
        /// в окне); дальше — правило «Нажатие цели — один путь» (specs/player/
        /// trial-architecture.md, T111f2c2): на элементе с объявленной командой (FlowDecl.Kind)
        /// контроллер больше ничего не делает — команду контроллеру подаёт источник
        /// GestureInput; элемент без команды — временный мост: Click кнопки или Gesture.Action,
        /// как теперь.</summary>
        private void Activate(FrameworkElement element)
        {
            Activated?.Invoke(element);
            if (FlowDecl.GetKind(element) != null)
            {
                return;
            }

            if (element is Button button)
            {
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else
            {
                Gesture.GetAction(element)?.Invoke();
            }
        }
    }
}
