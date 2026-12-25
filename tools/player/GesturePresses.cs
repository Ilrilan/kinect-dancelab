using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Приёмник нажатий слоя жестов (T111f8sk3): что обработчикам нажатий нужно от
    /// контроллера окна — выбранная цель, журнал, источник нажатия, разряд удержания, нажатие
    /// цели и события без цели. Реализует GestureController.</summary>
    internal interface GesturePressSink
    {
        /// <summary>Выбранный элемент или null.</summary>
        FrameworkElement? ActiveElement { get; }

        /// <summary>Журнал сеанса или null: строку ввода пишет владелец — контроллер.</summary>
        SessionJournal? Journal { get; }

        /// <summary>Отметить источник последнего нажатия (T110ah2): «nod», «side-arm», «foot».</summary>
        void SetConfirmSource(string source);

        /// <summary>Разряд удержания (S154, T154a): нажатие другим способом сбрасывает накопление и разряжает.</summary>
        void DisarmHold();

        /// <summary>Нажатие цели (S76): событие Activated и мост Click/Action.</summary>
        void ActivateTarget(FrameworkElement element);

        /// <summary>Строка курсора журнала (T110ai1).</summary>
        string JournalCursor();

        /// <summary>Строка головы журнала (T110ai1).</summary>
        string JournalHead();

        /// <summary>Кивок без выбранного элемента (S121, T110b): «да» экрана-вопроса решает окно.</summary>
        void RaiseFreeNod();

        /// <summary>Подтверждение второй рукой без выбранного элемента (S152, T110ah2):
        /// команду Confirm(Gesture) из него подаёт источник жестов.</summary>
        void RaiseSideArm();

        /// <summary>Подтверждение ногой без наведённой цели (S153, T153b): Right — «да», Left — «нет».</summary>
        void RaiseFoot(FootSide side);
    }

    /// <summary>
    /// Нажатия тика (T110ah2, S153/T153b): кивок по фронту сигнала, вторая рука и нога по фронту
    /// счётчиков — все по одному нажатию на выдвижение. С выбранным элементом любой способ
    /// нажимает его тем же путём, что кивок (источник «nod», «side-arm», «foot»); без элемента
    /// кивок зовёт FreeNod (окно решает по экрану-вопросу, S121), вторая рука пишет строку
    /// ввода side-arm и зовёт SideArm, нога — строку ввода foot и событие Foot со стороной.
    /// Вынесено из GestureController при дроблении файла (T111f8, задача T111f8sk3).
    /// </summary>
    internal sealed class GesturePresses
    {
        private readonly FootConfirmTracker footTracker; // сторона подтверждения ноги (S153, T153b)
        private bool nodWasOn;                   // сигнал Nod на прошлом кадре: нажатие по переднему фронту (строка 228)
        private int lastSideArmConfirmCount;     // счётчик второй руки прошлого кадра: фронт роста (T110ah2)
        private int lastFootConfirmCount;        // счётчик ноги прошлого кадра: фронт роста (S153, T153b)

        /// <summary>Подтверждения второй рукой, прошедшие через тик (T110ah2): растут на фронте счётчика трекера; Reset обнуляет.</summary>
        public int SideArmConfirmCount { get; private set; }

        /// <summary>Нажатия слоя жестов: стороне ноги нужен трекер ноги контроллера (S153, T153b).</summary>
        public GesturePresses(FootConfirmTracker footTracker)
        {
            this.footTracker = footTracker;
        }

        /// <summary>Фронты нажатий — с чистого листа (смена экрана, Reset).</summary>
        public void ResetFronts()
        {
            nodWasOn = false;
            lastSideArmConfirmCount = 0;         // фронты второй руки и ноги — с чистого листа (T110ah2)
            lastFootConfirmCount = 0;
            SideArmConfirmCount = 0;
        }

        /// <summary>Фронты нажатий этого тика (T110ah2, строка 228, S153/T153b): кивок по
        /// переднему фронту сигнала, вторая рука и нога по фронту счётчиков — все по одному
        /// нажатию на выдвижение; выключенная вторая рука не даёт ни счётчика, ни нажатия (S156).</summary>
        public (bool Nod, bool SideArm, bool Foot) ComputePresses(bool nodSignal, int sideArmConfirmCount, ConfirmMethods methods)
        {
            var nodPressed = methods.Nod && nodSignal && !nodWasOn; // передний фронт: сигнал Nod стал истиной (строка 228); выключенный кивок не нажимает и не зовёт FreeNod (S156)
            nodWasOn = nodSignal; // сигнал ведётся и при выключенном кивке: включение не даёт фантомного нажатия (S156)
            var sideArmPressed = sideArmConfirmCount > lastSideArmConfirmCount; // фронт счётчика второй руки (T110ah2)
            lastSideArmConfirmCount = sideArmConfirmCount;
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
            return (nodPressed, sideArmPressed, footPressed);
        }

        /// <summary>Нажатия этого тика (T110ah2, S153/T153b): кивок по фронту сигнала, вторая
        /// рука и нога по фронту счётчиков — все по одному нажатию на выдвижение.</summary>
        public void Handle(GesturePressSink sink, bool nodPressed, bool sideArmPressed, bool footPressed)
        {
            HandleNodPress(sink, nodPressed);
            HandleSideArmPress(sink, sideArmPressed);
            HandleFootPress(sink, footPressed);
        }

        /// <summary>Кивок по переднему фронту (строка 228): с выбранным элементом — нажатие (S76),
        /// без него — FreeNod, окно решает по экрану-вопросу (S121, T110b).</summary>
        private void HandleNodPress(GesturePressSink sink, bool nodPressed)
        {
            if (!nodPressed)
            {
                return;
            }

            if (sink.ActiveElement != null)
            {
                sink.SetConfirmSource("nod"); // источник последнего нажатия (T110ah2)
                sink.DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                sink.ActivateTarget(sink.ActiveElement);
            }
            else
            {
                sink.RaiseFreeNod();
            }
        }

        /// <summary>Вторая рука по фронту счётчика (S152, T110ah2): с выбранным элементом —
        /// нажатие тем же путём, что кивок (LastConfirmSource «side-arm»), без него — строка
        /// ввода side-arm (пишет контроллер, владелец) и событие SideArm: команду Confirm
        /// из него подаёт источник жестов. Строка — до всех проверок окна.</summary>
        private void HandleSideArmPress(GesturePressSink sink, bool sideArmPressed)
        {
            if (!sideArmPressed)
            {
                return;
            }

            if (sink.ActiveElement != null)
            {
                sink.SetConfirmSource("side-arm");
                sink.DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                sink.ActivateTarget(sink.ActiveElement);
                return;
            }

            sink.Journal?.Input("side-arm", "вторая рука в сторону; " + sink.JournalCursor() + "; " + sink.JournalHead());
            sink.RaiseSideArm();
        }

        /// <summary>Нога по фронту счётчика (S153, T153b): правая с наведённой целью — нажатие
        /// (LastConfirmSource «foot»), иначе событие Foot со стороной: Right — «да», Left —
        /// всегда «нет» (цель не нажимает). Строку ввода foot пишет контроллер (владелец).</summary>
        private void HandleFootPress(GesturePressSink sink, bool footPressed)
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

            if (side == FootSide.Right && sink.ActiveElement != null)
            {
                sink.SetConfirmSource("foot");
                sink.DisarmHold(); // нажатие другим способом сбрасывает накопление и разряжает (S154, T154a)
                sink.ActivateTarget(sink.ActiveElement);
                return;
            }

            sink.Journal?.Input("foot", (side == FootSide.Right ? "нога правая" : "нога левая")
                + "; " + sink.JournalCursor() + "; " + sink.JournalHead());
            sink.RaiseFoot(side);
        }
    }
}
