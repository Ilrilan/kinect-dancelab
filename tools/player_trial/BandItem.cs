// Кнопка полосы экранов до трека (T110y1, «Считалка»): надпись, действие, признак
// выбранной, признак «цель жеста». Вынесена из PreGameChrome.cs, задача T111f8a,
// правило о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

using System;
using System.Windows;

namespace PlayerTrial
{
    /// <summary>Кнопка полосы (T110y1, «Считалка»): надпись, действие, признак выбранной,
    /// признак «цель жеста» (не цели — подложки и подписи, Tag «no-gesture»). Пустая надпись
    /// кнопку не создаёт. Запись-структура: рекорды на таргете проекта недоступны.</summary>
    internal readonly struct BandItem
    {
        public BandItem(string text, Action? click, bool selected = false, bool isTarget = true)
        {
            Text = text;
            Click = click;
            Selected = selected;
            IsTarget = isTarget;
            View = null;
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
    }
}
