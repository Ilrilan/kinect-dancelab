// Кнопка полосы экранов до трека (T110y1, «Считалка»): надпись, действие, признак
// выбранной, признак «цель жеста». Вынесена из PreGameChrome.cs, задача T111f8a,
// правило о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

using System;
using System.Windows;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Кнопка полосы (T110y1, «Считалка»): надпись, действие, признак выбранной,
    /// признак «цель жеста» (не цели — подложки и подписи, Tag «no-gesture»); кнопка может нести
    /// команду вместо действия (T111f5d2b). Пустая надпись кнопку не создаёт. Запись-структура:
    /// рекорды на таргете проекта недоступны.</summary>
    internal readonly struct BandItem
    {
        public BandItem(string text, Action? click, bool selected = false, bool isTarget = true)
        {
            Text = text;
            Click = click;
            Selected = selected;
            IsTarget = isTarget;
            View = null;
            Kind = null;
            Target = null;
        }

        /// <summary>Кнопка со своим содержимым (две строки положений «Ракурса», S146):
        /// не null — содержимое кнопки, вместо надписи из Text.</summary>
        public BandItem(string text, Action? click, FrameworkElement? view, bool selected = false)
        {
            Text = text;
            Click = click;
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
            Click = null;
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
            Click = null;
            Selected = selected;
            IsTarget = true;
            View = view;
            Kind = kind;
            Target = target;
        }

        /// <summary>Надпись кнопки; пустая надпись кнопку не создаёт.</summary>
        public string Text { get; }

        /// <summary>Действие кнопки: клик мышью и жест зовут одно.</summary>
        public Action? Click { get; }

        /// <summary>Выбранная кнопка подсвечена, как выбранная цель.</summary>
        public bool Selected { get; }

        /// <summary>Цель жеста: иначе кнопка помечена Tag «no-gesture».</summary>
        public bool IsTarget { get; }

        /// <summary>Содержимое кнопки вместо текстовой надписи (положения «Ракурса»); null — надпись.</summary>
        public FrameworkElement? View { get; }

        /// <summary>Вид команды кнопки (T111f5d2b); null — кнопка несёт действие, а не команду.</summary>
        public CommandKind? Kind { get; }

        /// <summary>Идентификатор цели команды для Press (из Targets) (T111f5d2b);
        /// null — у кнопки действия цели нет.</summary>
        public string? Target { get; }
    }
}
