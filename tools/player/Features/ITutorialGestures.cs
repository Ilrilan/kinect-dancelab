// Features/ITutorialGestures.cs — то, что нужно фичам обучения от контроллера жестов: узкая поверхность.
// Вынесена из TutorialFeature.cs, T111f8tf1, правило размеров файлов.
using System;
using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Что нужно фичам обучения от контроллера жестов (T111f7g, узкая поверхность
    /// по образцу GesturePressSink): сброс на шаге, маска способов на шаг и её возврат,
    /// источник последнего нажатия, видимость курсора, событие нажатия цели.</summary>
    internal interface ITutorialGestures
    {
        /// <summary>Нажата цель жестом: шаг «да» нового способа засчитывает фича обучения (S157).</summary>
        event Action<FrameworkElement>? Activated;

        /// <summary>Сброс контроллера: курсор и выбор начинаются заново на шаге обучения.</summary>
        void Reset();

        /// <summary>Маска включённых способов подтверждения (S156): фича сужает её на шаг
        /// обучения и возвращает прежнюю после шага.</summary>
        ConfirmMethods Methods { get; set; }

        /// <summary>Источник последнего нажатия цели: «nod», «side-arm», «foot» (T110ah2).</summary>
        string LastConfirmSource { get; }

        /// <summary>Виден ли жестовый курсор: шаг наведения требует его непрерывного показа.</summary>
        bool CursorVisible { get; }
    }
}
