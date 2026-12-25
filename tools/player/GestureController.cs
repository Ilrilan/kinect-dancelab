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

namespace DanceLab.Player
{
    /// <summary>
    /// Слой жестов окна (specs/player/gesture-menu.md, редакция 2, S73-S77): часы трекера, курсор
    /// строго за рукой со сглаживанием, ореолы всех целей (GestureTargetsMath.Build), выбранный элемент
    /// по ореолу под курсором с отпуском по HystFrac, нажатие кивком по переднему фронту сигнала,
    /// событие покачивания. Курсор идёт по лучу руки на плоскость экрана сцены
    /// (specs/player/scene.md, S115); пересечения нет — последняя точка, где оно было,
    /// или центр окна. Прилипания к кнопкам и нажатия задержкой нет, кольца задержки нет.
    /// Владелец жестового курсора (specs/player/architecture.md, принципы 2 и 3, T111f2a):
    /// строки журнала о курсоре, голове и наведении пишет он сам — JournalCursor, JournalHead,
    /// WriteSensorLine, наблюдатель hover. Альтернативные подтверждения — тоже его события
    /// (specs/player/gesture-menu-change.md T110ah2; specs/player/trial-gesture-menu-confirmation.md
    /// S153, T153b): вторая рука в сторону (фронт SideArmConfirmCount трекера) и нога
    /// (свой FootConfirmTracker, Update позой того же вызова); с наведённой целью правая нога
    /// и вторая рука нажимают её тем же путём, что кивок, иначе — события SideArm и Foot
/// со стороной, команды из них подаёт GestureInput. Строки ввода side-arm и foot пишет
/// контроллер. Удержание курсора в ореоле цели (specs/player/trial-gesture-menu-confirmation.md
/// S154, T154a): состояние HoldTarget, HoldElapsedSec, HoldProgress, HoldArmed — время
/// HoldSec ставит окно из настроек; строку ввода hold пишет контроллер.
/// Включатели способов (specs/player/trial-gesture-menu-confirmation.md, S156, T156):
/// Methods — маска ConfirmMethods, окно собирает её из настроек; временно сужают её
/// фичи обучения (через ITutorialGestures) и настроек (напрямую);
/// выключенный способ не даёт ни нажатия, ни события, ни строки ввода.
/// Дробление файла (T111f8, задача T111f8sk3): курсор по лучу — RayCursor, удержание —
/// GestureHoldState, строки журнала — GestureJournalState, выбор и ореолы — GestureSelection
/// и HaloLayout, нажатия — GesturePresses.
    /// </summary>
    internal sealed class GestureController : GesturePressSink, ITutorialGestures
    {
        public const double CursorSmooth = 0.3;

        private readonly GestureTracker tracker = new GestureTracker();
        private readonly FootConfirmTracker footTracker = new FootConfirmTracker(); // нога (S153, T153b): своему курсору не нужен
        private readonly GestureHoldState hold = new GestureHoldState();            // удержание курсора на цели (S154, T154a)
        private readonly GestureJournalState journalState = new GestureJournalState(); // строки сенсора и головы для журнала (T111f2a, T110ai1)
        private readonly RayCursor rayCursor = new RayCursor();                     // курсор по лучу руки на плоскость экрана (S115)
        private readonly GestureSelection selection = new GestureSelection();       // выбранный элемент и ореолы (S74, S95)
        private readonly GesturePresses presses;                                    // нажатия тика и их фронты (T110ah2, S153/T153b)
        private double clockSec;
        private bool cursorVisible;
        private double cursorX;
        private double cursorY;
        private PointingState? lastPointing;                   // покой и рука последнего кадра (S149, T110y2)

        /// <summary>Слой жестов окна: обработчикам нажатий (GesturePresses) нужен трекер ноги
        /// контроллера (S153, T153b).</summary>
        public GestureController()
        {
            presses = new GesturePresses(footTracker);
        }

        /// <summary>Клавиша G: жесты включены.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Сколько раз вызван Step (для регрессии: где жесты не должны вызываться).</summary>
        public int StepCount { get; private set; }

        /// <summary>Подтверждения второй рукой, прошедшие через Step (T110ah2): растут на
        /// фронте счётчика трекера; Reset обнуляет.</summary>
        public int SideArmConfirmCount => presses.SideArmConfirmCount;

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
        public FrameworkElement? HoldTarget => hold.Target;

        /// <summary>Накопленные секунды удержания на HoldTarget (S154): растёт тактами, пока
        /// курсор на той же цели; уход с цели или нажатие другим способом обнуляют.</summary>
        public double HoldElapsedSec => hold.ElapsedSec;

        /// <summary>Прогресс удержания 0…1 (S154): доля накопления от HoldSec; нажатие другим
        /// способом и нажатие удержанием сбрасывают в 0.</summary>
        public double HoldProgress => hold.Progress;

        /// <summary>Может ли удержание нажать текущую цель (S154): ложь от нажатия (удержанием,
        /// кивком, второй рукой, ногой) до ухода курсора из ореола цели.</summary>
        public bool HoldArmed => hold.Armed;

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

        public bool HasTarget => selection.Element != null;
        public FrameworkElement? ActiveElement => selection.Element;

        /// <summary>Ореол выбранного элемента (S74).</summary>
        public Rect ActiveBounds => selection.Bounds;

        /// <summary>Ореолы всех целей, в порядке targets (S95).</summary>
        public IReadOnlyList<Rect> HaloBounds => selection.HaloBounds;

        /// <summary>Цель нажата кивком.</summary>
        public event Action<FrameworkElement>? Activated;

        /// <summary>Кивок без выбранного элемента (S121, T110b): команду Confirm(Gesture) из
        /// него подаёт источник жестов (GestureInput), её ведёт строка шага таблицы
        /// (T111f4k3a); когда элемент выбран, кивок нажимает его, и события нет.</summary>
        public event Action? FreeNod;

        /// <summary>Подтверждение второй рукой без выбранного элемента (S152, T110ah2):
        /// команду Confirm(Gesture) из него подаёт источник жестов (architecture,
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
            rayCursor.Reset();                   // пересечение луча забыто: без него курсор в центре окна (S115)
            hold.Reset();                        // удержание курсора: смена экрана начинает накопление заново (S154, T154a)
            footTracker.Reset();                 // нога: попытки и счётчик с начала наведения (S153, T153b)
            presses.ResetFronts();               // фронты нажатий и счётчик второй руки — с чистого листа (строка 228, T110ah2)
            selection.SelectNone();              // выбор с чистого листа (строка 223)
            selection.ClearHalos();
        }

        /// <summary>Один тик: поза человека (null: человека нет), цели видимого экрана, размер окна,
        /// экран сцены (null: плоскости нет, S115, T110b — кивок и покачивание считаются,
        /// курсор и выбор не считаются, S121).</summary>
        public void Step(double dtSec, ReconstructedPose? pose, IReadOnlyList<GestureTarget> targets, double width, double height, ScreenPlane? screen)
        {
            StepCount++;
            journalState.RememberStepSize(width, height);
            journalState.RememberPose(pose); // углы головы — до обработчиков жестов: они зовутся из Step и читают их (T111f2a)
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

            journalState.SampleHeadTick(lastPointing?.PersonVisible == true); // проба тика: кадр этого Step, человек виден по LastPointing (T111f2a)
            var (nodPressed, sideArmPressed, footPressed) = presses.ComputePresses(frame.Nod, frame.Pointing.SideArmConfirmCount, methods);
            if (frame.Shake && methods.Shake)
            {
                Shake?.Invoke();
            }

            if (screen == null)
            {
                // Плоскость пропала (S115, T110d): нарисованный курсор не остаётся — курсор скрыт,
                // выбор и ореолы пусты, об исчезновении курсора узнаёт слой окна
                if (cursorVisible || selection.Element != null)
                {
                    cursorVisible = false;
                    selection.SelectNone();          // пропажа курсора сбрасывает выбор (строка 223)
                    selection.ClearHalos();          // ореолы скрыты вместе с курсором (S95)
                    PointingChanged?.Invoke();
                }

                // Плоскости экрана нет (S115, T110b): кивок и покачивание считаются, курсора,
                // ореолов и выбора нет — CursorVisible остаётся ложью, ореолы пусты.
                // Курсора нет — удержание сброшено и взведено (S154, T154a)
                hold.Reset();
                HandlePresses(nodPressed, sideArmPressed, footPressed);
                return;
            }

            if (frame.Pointing.Hand == PointingHand.None)
            {
                if (cursorVisible)
                {
                    cursorVisible = false;
                    selection.SelectNone(); // пропажа курсора сбрасывает выбор (строка 223)
                    selection.ClearHalos(); // ореолы скрыты вместе с курсором (S95)
                    PointingChanged?.Invoke();
                }

                // Плоскость есть, указывающей руки нет (T110i3, S76, S121): игрок на экранах-вопросах
                // стоит с опущенными руками, кивок и покачивание считаются, как без плоскости, —
                // тот же HandlePresses; покачивание учтено выше, до веток. Курсора, ореолов и
                // выбора нет — CursorVisible остаётся ложью. Ноге указывающая рука не нужна (S153).
                // Курсора нет — удержание сброшено и взведено (S154, T154a)
                hold.Reset();
                HandlePresses(nodPressed, sideArmPressed, footPressed);
                return;
            }

            var (x, y) = rayCursor.Next(frame.Pointing, screen, width, height);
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
            var built = HaloLayout.Build(targets, width, height);
            selection.SetHalos(built);

            // выбранный элемент: ореол, в котором стоит курсор; выбранный держится, пока курсор не
            // вышел из его ореола снаружи больше чем на HystFrac, или внутри ореола не оказался
            // центр другой цели (строка 223)
            var keep = HaloLayout.PickKeep(built, cursorX, cursorY, height, selection.Index);
            selection.Select(keep, targets);

            // удержание курсора (S154, T154a): курсор вне ореолов — цель потеряна, накопление
            // сброшено и удержание взведено; курсор пришёл на другую цель — накопление заново;
            // выключенное удержание цели не читает (S156)
            if (methods.CursorHold)
            {
                hold.OnArrival(selection.Element);
            }

            // нажатие только кивком при выбранном элементе, по переднему фронту сигнала (строка 228):
            // сигнал Nod держится ложью и становится истиной, тогда цель нажимается; если сигнал
            // держится истиной несколько кадров, нажатие одно. Отдельный кивок после паузы трекера
            // (0,8 секунды) нажимает ту же цель снова, отводить руку не нужно: так листают страницы.
            // Кивок без выбранного элемента зовёт FreeNod: «да» экрана-вопроса решает окно (S121, T110b)
            HandlePresses(nodPressed, sideArmPressed, footPressed);

            // накопление удержания — после нажатий: нажавшая этот тик цель другим способом
            // (кивок, вторая рука, нога) обнулила накопление и разрядила удержание (S154)
            var (firedTarget, firedElapsedSec) = hold.Tick(dtSec, Methods, HoldSec);
            if (firedTarget != null)
            {
                Journal?.Input("hold", "удержание курсора: " + ElementLabels.Label(firedTarget)
                    + "; " + firedElapsedSec.ToString("0.0", CultureInfo.InvariantCulture));
                LastConfirmSource = "hold"; // источник последнего нажатия (S154, T154a)
                Activate(firedTarget);
            }
        }

        /// <summary>Присоединить журнал (T111f2a): наблюдатель hover — вход и выход курсора из
        /// цели (T110ai1, S13), значение — подпись выбранной цели или «нет», причина без ввода
        /// «курсор жеста». Журнала нет — строки о курсоре не пишутся.</summary>
        public void AttachJournal(SessionJournal? journal)
        {
            Journal = journal;
            journal?.Watch("hover", HoverWatch, "курсор жеста");
        }

        /// <summary>Строка такта sensor (T111f2a, T110ad2, T110ai1): вступление от окна
        /// (baseDetails — «кадров/с …, людей N»), часть курсора и часть головы добавляет
        /// владелец; журналу отдаётся Heartbeat — sensor не чаще раза в секунду. Накопитель
        /// размаха сбрасывается, только если строка написана (Heartbeat вернул true);
        /// журнала нет — ничего не делает.</summary>
        public void WriteSensorLine(string baseDetails) => journalState.WriteSensorLine(Journal, baseDetails, CursorSnapshot());

        /// <summary>Строка состояния курсора для строк журнала (T110ai1, контракт «Окно», T111f2a):
        /// показан — пиксели и доли окна, цель под курсором или «цели нет», число целей;
        /// скрыт — «курсор скрыт, целей 0».</summary>
        public string JournalCursor() => journalState.CursorLine(CursorSnapshot());

        /// <summary>Голова для строк журнала (T110ai1, T111f2a): углы позы, поданной в Step
        /// на этом тике; один знак, инвариантная культура; углов в позе нет — «голова: углов нет».</summary>
        public string JournalHead() => journalState.HeadPart();

        /// <summary>Нажатия этого тика (T110ah2, S153/T153b): кивок по фронту сигнала, вторая
        /// рука и нога по фронту счётчиков — все по одному нажатию на выдвижение.</summary>
        private void HandlePresses(bool nodPressed, bool sideArmPressed, bool footPressed) => presses.Handle(this, nodPressed, sideArmPressed, footPressed);

        /// <summary>Значение наблюдателя hover (T110ai1, T111f2a): подпись выбранной цели,
        /// иначе «нет»; причина строк наведения — «курсор жеста», поэтому Unexplained их не считает.</summary>
        private string HoverWatch() => journalState.HoverValue(selection.Element != null, selection.Element);

        /// <summary>Снимок курсора для строк журнала (T111f2a): показ, координаты, выбранная
        /// цель, число ореолов; размер окна — в состоянии журнала.</summary>
        private CursorJournalSnapshot CursorSnapshot()
        {
            return new CursorJournalSnapshot(cursorVisible, cursorX, cursorY,
                selection.Element != null, selection.Element, selection.HaloCount);
        }

        /// <summary>Нажатие цели (S76): событие Activated поднимается всегда (журнал и обучение
        /// в окне); дальше — правило «Нажатие цели — один путь» (specs/player/
        /// architecture.md, T111f2c2): на элементе с объявленной командой (FlowDecl.Kind)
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

        // Реализация приёмника нажатий (T111f8sk3): обработчики GesturePresses читают выбранную
        // цель и журнал, ставят источник нажатия, разряжают удержание, нажимают цели и поднимают
        // события без цели. Свойства ActiveElement и Journal и методы JournalCursor/JournalHead
        // реализуются публичными членами контроллера.

        /// <summary>Источник последнего нажатия (T110ah2): пишет GesturePresses.</summary>
        void GesturePressSink.SetConfirmSource(string source) => LastConfirmSource = source;

        /// <summary>Разряд удержания (S154, T154a): нажатие другим способом сбрасывает накопление.</summary>
        void GesturePressSink.DisarmHold() => hold.Disarm();

        /// <summary>Нажатие цели (S76): событие Activated и мост Click/Action.</summary>
        void GesturePressSink.ActivateTarget(FrameworkElement element) => Activate(element);

        string GesturePressSink.JournalCursor() => JournalCursor();

        string GesturePressSink.JournalHead() => JournalHead();

        /// <summary>Кивок без выбранного элемента (S121, T110b).</summary>
        void GesturePressSink.RaiseFreeNod() => FreeNod?.Invoke();

        /// <summary>Подтверждение второй рукой (S152, T110ah2).</summary>
        void GesturePressSink.RaiseSideArm() => SideArm?.Invoke();

        /// <summary>Подтверждение ногой (S153, T153b).</summary>
        void GesturePressSink.RaiseFoot(FootSide side) => Foot?.Invoke(side);
    }
}
