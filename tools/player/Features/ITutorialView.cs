// Features/ITutorialView.cs — поверхность показа обучения: члены вида, которые зовёт перенесённый код фичи.
// Вынесена из TutorialFeature.cs, T111f8tf1, правило размеров файлов.
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа обучения (принцип 5): ровно те члены вида, которые перенесённый код зовёт сегодня.</summary>
    internal interface ITutorialView
    {
        /// <summary>Показ экрана до игры: фича открывает обучение и главное меню после завершения.
        /// Сигнатура повторяет метод вида Show; второй параметр фичей не подаётся.</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Экран, показанный видом сейчас: уход из обучения, если вид покинул экран обучения.</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Показ шага обучения: шаг, наставник, силуэт человека, сдвиг головы наставника и часы шага.</summary>
        void ShowTutorial(TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec);

        /// <summary>Кнопка звука обучения: голос включён или выключен.</summary>
        void SetTutorialSpeaker(bool on);

        /// <summary>Хранилище профилей обновилось после зачёта обучения.</summary>
        void SetProfiles(ProfileStoreState state);

        /// <summary>Признак учебной кнопки «Нажмите жестом» (S82): фича сверяет с ней нажатия
        /// шагов «да» новых способов (S157); вид сам сравнивает элемент со своей кнопкой,
        /// кнопка остаётся у вида (T112s-c6i).</summary>
        bool IsPracticeButton(FrameworkElement element);

        /// <summary>План шагов обучения (S157, T157): фича передаёт построенный по включателям
        /// план ядра; вид по нему строит точки и подпись оставшихся шагов и сам план не считает.</summary>
        void ShowTutorialPlan(IReadOnlyList<TutorialStep> plan);

        /// <summary>Маска способов для подсказок экранов (правка первого контура T157b): фича
        /// передаёт маску шага тем же путём, каким окно передаёт включатели (SetConfirmMethods,
        /// S156, T156); реализация у вида общая с окном, тел файл окна не добавляет.</summary>
        void SetConfirmMethods(ConfirmMethods methods);
    }
}
