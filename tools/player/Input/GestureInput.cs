// T111f2b2: источник жестов (specs/player/architecture.md, Contract «Переходники: один
// вход команд»): события GestureController переводит в команды Confirm/Cancel и подаёт в
// единый вход UserInput; навигацию не решает. Строки ввода «shake» и «nod» пишет источник
// (принцип 3): текст тот же, что писало окно до переноса. Новые способы добавляются здесь
// и только здесь (architecture): вторая рука (T110ah2) → Confirm(Gesture), нога
// (S153, T153b): правая → Confirm(Gesture), левая → Cancel(Gesture). Строки ввода
// «side-arm» и «foot» пишет контроллер (владелец), здесь их не дублируем. Задержку кивка
// на шаге «Точность низка» здесь нет — она живёт в мосте LegacyHeadYes окна до T111f4:
// голосовое «да» задержки не имеет, различие источников — в действии моста.

namespace DanceLab.Player
{
    using System;
    using System.Windows;
    using DanceLab.Core.Flow;
    using DanceLab.Core.Gestures;

    /// <summary>Перевод сырых жестов в команды: кивок без цели → Confirm(Gesture),
    /// покачивание → Cancel(Gesture), вторая рука → Confirm(Gesture), нога правая →
    /// Confirm(Gesture), нога левая → Cancel(Gesture); кивок на элементе с объявленной
    /// командой (FlowDecl.Kind) → команда этого вида с источником Gesture
    /// (T111f2c2).</summary>
    internal sealed class GestureInput : IDisposable
    {
        private readonly GestureController gestures;
        private readonly UserInput input;
        private readonly SessionJournal? journal;
        private bool disposed;

        public GestureInput(GestureController gestures, UserInput input, SessionJournal? journal)
        {
            this.gestures = gestures ?? throw new ArgumentNullException(nameof(gestures));
            this.input = input ?? throw new ArgumentNullException(nameof(input));
            this.journal = journal;
            gestures.Shake += Shake;
            gestures.FreeNod += Nod;
            gestures.Activated += Activated;
            gestures.SideArm += SideArm;
            gestures.Foot += Foot;
        }

        /// <summary>Покачивание головой: строка ввода (T110ad2; курсор и голова — T110ai1),
        /// в отладочном оформлении команд нет (К3), иначе Cancel(Gesture) в единый вход.</summary>
        public void Shake()
        {
            journal?.Input("shake", "покачивание головой; " + gestures.JournalCursor() + "; " + gestures.JournalHead());
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            input.Cancel(FlowSource.Gesture);
        }

        /// <summary>Кивок без выбранного элемента: строка ввода, та же проверка режима,
        /// иначе Confirm(Gesture) в единый вход.</summary>
        public void Nod()
        {
            journal?.Input("nod", "кивок без выбранного элемента; " + gestures.JournalCursor() + "; " + gestures.JournalHead());
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            input.Confirm(FlowSource.Gesture);
        }

        /// <summary>Кивок на наведённом элементе (T111f2c2, «Нажатие цели — один путь»):
        /// на элементе с объявленной командой — команда в единый вход (вид Press → Press с
        /// целью, другой вид — команда вида) с источником Gesture; строки ввода «activate»
        /// здесь нет: её пишет окно (OnGestureActivated, T110ad2). Без объявленной команды
        /// источник ничего не подаёт: такая цель одна, учебная кнопка „Нажмите жестом“,
        /// её нажатия засчитываются по событию Activated (T111f12a).</summary>
        public void Activated(FrameworkElement element)
        {
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            var kind = FlowDecl.GetKind(element);
            if (!kind.HasValue)
            {
                return;
            }

            if (kind.Value == CommandKind.Press)
            {
                input.Press(FlowDecl.GetTarget(element), FlowSource.Gesture);
            }
            else
            {
                input.Submit(new FlowCommand(kind.Value, null, FlowSource.Gesture));
            }
        }

        /// <summary>Вторая рука без выбранного элемента (T110ah2): строку ввода side-arm
        /// пишет контроллер; в отладочном оформлении команд нет (К3), иначе Confirm(Gesture).</summary>
        public void SideArm()
        {
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            input.Confirm(FlowSource.Gesture);
        }

        /// <summary>Нога (S153, T153b): правая — «да», левая — «нет»; строку ввода foot
        /// пишет контроллер; в отладочном оформлении команд нет (К3), иначе Confirm/Cancel
        /// с источником Gesture в единый вход.</summary>
        public void Foot(FootSide side)
        {
            if (side == FootSide.None)
            {
                return;
            }

            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            if (side == FootSide.Right)
            {
                input.Confirm(FlowSource.Gesture);
            }
            else
            {
                input.Cancel(FlowSource.Gesture);
            }
        }

        /// <summary>Листание у края на экране положений паузы (S148, T111f3b3): идёт командой
        /// через общий вход — PageNext при delta &gt; 0, иначе PagePrev, источник Gesture;
        /// строку ввода не пишет: листание — не разовое нажатие, как и сегодня.</summary>
        public void TurnPage(int delta)
        {
            if (input.Options.Mode != UiMode.Game)
            {
                return;
            }

            input.Submit(new FlowCommand(delta > 0 ? CommandKind.PageNext : CommandKind.PagePrev, null, FlowSource.Gesture));
        }

        /// <summary>Снятие подписок на события контроллера.</summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            gestures.Shake -= Shake;
            gestures.FreeNod -= Nod;
            gestures.Activated -= Activated;
            gestures.SideArm -= SideArm;
            gestures.Foot -= Foot;
        }
    }
}
