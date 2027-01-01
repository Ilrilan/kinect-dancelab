// Кнопка полосы экранов до трека (T110y1, «Считалка»): надпись, команда или пустой
// слот, признак выбранной, признак «цель жеста». Вынесена из PreGameChrome.cs,
// задача T111f8a, правило о размерах файлов (specs/player/architecture.md,
// «Размеры и размещение»).

using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Кнопка полосы (T110y1, «Считалка»): надпись, команда, признак выбранной,
    /// признак «цель жеста» (не цели — подложки и подписи, Tag «no-gesture»). Кнопка несёт
    /// команду (мышь и жест ведёт таблица переходов) либо не несёт ничего: пустой слот ряда,
    /// подпись, выключенная стрелка соседнего исполнения; своего обработчика у кнопок полосы
    /// нет с T111f11c. Пустая надпись кнопку не создаёт. Запись-структура: рекорды на таргете
    /// проекта недоступны.</summary>
    internal readonly struct BandItem
    {
        /// <summary>Tag цели жеста (S95): зоны полосы и рядов по нему строит HaloLayout.</summary>
        public const string BandTargetTag = "band-target";

        /// <summary>Tag вне жестов (S148): подложки, подписи и полосы HUD целей не дают.</summary>
        public const string NoGestureTag = "no-gesture";

        /// <summary>Кнопка без команды (T111f11c): пустой слот ряда, подпись или выключенная
        /// стрелка соседнего исполнения; ни команды, ни своего обработчика у неё нет.</summary>
        public BandItem(string text, bool selected = false, bool isTarget = true)
        {
            Text = text;
            Selected = selected;
            IsTarget = isTarget;
            View = null;
            Kind = null;
            Target = null;
        }

        /// <summary>Кнопка без команды со своим содержимым (две строки положений «Ракурса»,
        /// S146): не null — содержимое кнопки, вместо надписи из Text; ни команды, ни своего
        /// обработчика нет (T111f11c).</summary>
        public BandItem(string text, FrameworkElement? view, bool selected = false)
        {
            Text = text;
            Selected = selected;
            IsTarget = true;
            View = view;
            Kind = null;
            Target = null;
        }

        /// <summary>Кнопка с командой вместо действия (T111f5d2b): вид команды и цель объявляет
        /// Band.SetBand через FlowDecl — мышь и жест ведёт таблица переходов, своего обработчика
        /// нет (иначе действие выполнилось бы дважды).</summary>
        public BandItem(string text, CommandKind kind, string target, bool selected = false, bool isTarget = true)
        {
            Text = text;
            Selected = selected;
            IsTarget = isTarget;
            View = null;
            Kind = kind;
            Target = target;
        }

        /// <summary>Кнопка с командой и своим содержимым (T111f5d2b, как конструктор с view выше):
        /// не null — содержимое кнопки, вместо надписи из Text.</summary>
        public BandItem(string text, CommandKind kind, string target, FrameworkElement? view, bool selected = false)
        {
            Text = text;
            Selected = selected;
            IsTarget = true;
            View = view;
            Kind = kind;
            Target = target;
        }

        /// <summary>Надпись кнопки; пустая надпись кнопку не создаёт.</summary>
        public string Text { get; }

        /// <summary>Выбранная кнопка подсвечена, как выбранная цель.</summary>
        public bool Selected { get; }

        /// <summary>Цель жеста: иначе кнопка помечена Tag «no-gesture».</summary>
        public bool IsTarget { get; }

        /// <summary>Содержимое кнопки вместо текстовой надписи (положения «Ракурса»); null — надпись.</summary>
        public FrameworkElement? View { get; }

        /// <summary>Вид команды кнопки (T111f5d2b); null — у кнопки команды нет.</summary>
        public CommandKind? Kind { get; }

        /// <summary>Идентификатор цели команды для Press (из Targets) (T111f5d2b);
        /// null — у кнопки цели нет.</summary>
        public string? Target { get; }
    }
}
