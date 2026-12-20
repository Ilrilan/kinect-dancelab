// T111f2b2: источник жестов (specs/player/trial-architecture.md, Contract «Переходники: один
// вход команд»): события GestureController переводит в команды Confirm/Cancel и подаёт в
// единый вход UserInput; навигацию не решает. Строки ввода «shake» и «nod» пишет источник
// (принцип 3): текст тот же, что писало окно до переноса. Задержку кивка на шаге «Точность
// низка» здесь нет — она живёт в мосте LegacyHeadYes окна до T111f4: голосовое «да» задержки
// не имеет, различие источников — в действии моста.

namespace PlayerTrial
{
    using System;
    using System.Windows;
    using DanceLab.Core.Flow;

    /// <summary>Перевод сырых жестов в команды: кивок без цели → Confirm(Gesture),
    /// покачивание → Cancel(Gesture); кивок на элементе с объявленной командой (FlowDecl.Kind)
    /// → команда этого вида с источником Gesture (T111f2c2).</summary>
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
        /// здесь нет: её пишет окно (OnGestureActivated, T110ad2). Без объявленной команды —
        /// ничего: контроллер поднимает Click или зовёт Gesture.Action, как теперь (мост).</summary>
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
        }
    }
}
