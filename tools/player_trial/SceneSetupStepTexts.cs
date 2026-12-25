// SceneSetupStepTexts.cs — тексты шагов полной настройки сцены: подсказка, счётчик точек,
// строка прохода, результат, подпись шага показов и панель места.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8pgs2, specs/player/trial-architecture.md):
// тела перенесены слово в слово; текстовые поля группы и запись в TextBlock'и живёт в типе,
// элементы класса приходят параметрами конструктора, экран и шаг подаются делегатами Func,
// строка состояния окна идёт делегатом Action.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Тексты шагов полной настройки (S112, S113, T109t2; T110s2; место S128, T110af3a):
    /// подсказка, счётчик точек, строка прохода, результат, подпись «Точка N из 5» и тексты
    /// панели места. Вынесено из PreGameChrome.SceneSetup.cs (T111f8pgs2): поведение прежнее,
    /// TextBlock'и остаются в классе и подаются при создании.
    /// </summary>
    internal sealed class SceneSetupStepTexts
    {
        private readonly TextBlock sceneSetupHint;
        private readonly TextBlock sceneSetupCounter;
        private readonly TextBlock sceneSetupPassLine;
        private readonly TextBlock sceneSetupPointLine;
        private readonly TextBlock sceneSetupResult;
        private readonly TextBlock sceneSetupPlaceTitle;
        private readonly TextBlock sceneSetupPlaceRemaining;
        /// <summary>Текущий экран окна — PreGameChrome.CurrentScreen, читается при вызове.</summary>
        private readonly Func<PreGameScreen> currentScreen;
        /// <summary>Шаг полной настройки — поле класса, читается при вызове.</summary>
        private readonly Func<PreGameChrome.SceneSetupStep> step;
        /// <summary>Строка состояния окна (PreGameChrome.SetStatusLine).</summary>
        private readonly Action<string> setStatusLine;
        /// <summary>Текст подсказки шага полной настройки (S112, T109t2).</summary>
        private string sceneSetupHintText = string.Empty;
        /// <summary>Текст счётчика точек («Точка 2 из 5», S112, T110s2).</summary>
        private string sceneSetupCounterText = string.Empty;
        /// <summary>Текст строки прохода («Круг N из 2 · место», S113, T110s2).</summary>
        private string sceneSetupPassLineText = string.Empty;
        /// <summary>Текст строки результата («Принято», «Сцена настроена», …).</summary>
        private string sceneSetupResultText = string.Empty;
        /// <summary>Строка «Точка N из 5» или «Вернитесь…» шага показов (T110af3c).</summary>
        private string sceneSetupPointLineText = string.Empty;
        /// <summary>Заголовок шага места (S128, T110af3a).</summary>
        private string sceneSetupPlaceTitleText = string.Empty;
        /// <summary>Вторая строка шага места (S128, T110af3a).</summary>
        private string sceneSetupPlaceRemainingText = string.Empty;

        public SceneSetupStepTexts(TextBlock sceneSetupHint, TextBlock sceneSetupCounter,
            TextBlock sceneSetupPassLine, TextBlock sceneSetupPointLine, TextBlock sceneSetupResult,
            TextBlock sceneSetupPlaceTitle, TextBlock sceneSetupPlaceRemaining,
            Func<PreGameScreen> currentScreen, Func<PreGameChrome.SceneSetupStep> step,
            Action<string> setStatusLine)
        {
            this.sceneSetupHint = sceneSetupHint;
            this.sceneSetupCounter = sceneSetupCounter;
            this.sceneSetupPassLine = sceneSetupPassLine;
            this.sceneSetupPointLine = sceneSetupPointLine;
            this.sceneSetupResult = sceneSetupResult;
            this.sceneSetupPlaceTitle = sceneSetupPlaceTitle;
            this.sceneSetupPlaceRemaining = sceneSetupPlaceRemaining;
            this.currentScreen = currentScreen;
            this.step = step;
            this.setStatusLine = setStatusLine;
        }

        /// <summary>Текст подсказки из последнего SetSceneSetupHint — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupHintText => sceneSetupHintText;
        /// <summary>Текст счётчика точек — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupCounterText => sceneSetupCounterText;
        /// <summary>Текст строки прохода — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupPassLineText => sceneSetupPassLineText;
        /// <summary>Текст строки результата — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupResultText => sceneSetupResultText;
        /// <summary>Строка шага показов — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupPointLineText => sceneSetupPointLineText;
        /// <summary>Заголовок шага места — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupPlaceTitleText => sceneSetupPlaceTitleText;
        /// <summary>Вторая строка шага места — переходнику класса (T111f8pgs2).</summary>
        public string SceneSetupPlaceRemainingText => sceneSetupPlaceRemainingText;

        /// <summary>Подсказка шага полной настройки в ряду 1 (S112, T109t2).</summary>
        public void SetSceneSetupHint(string text)
        {
            sceneSetupHintText = text ?? string.Empty;
            sceneSetupHint.Text = sceneSetupHintText;
        }

        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2); shown 0 — пусто.</summary>
        public void SetSceneSetupCounter(int shown, int total)
        {
            sceneSetupCounterText = SceneSetupCounterFormat.Of(shown, total);
            sceneSetupCounter.Text = sceneSetupCounterText;
        }

        /// <summary>Строка прохода полной настройки («Круг N из 2 · место», S113, T110s2); пустая строка прячет.</summary>
        public void SetSceneSetupPassLine(string text)
        {
            sceneSetupPassLineText = text ?? string.Empty;
            sceneSetupPassLine.Text = sceneSetupPassLineText;
            sceneSetupPassLine.Visibility = sceneSetupPassLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Строка результата полной настройки акцентом (S112, S113, T109t2); пустая строка прячет.</summary>
        public void SetSceneSetupResult(string text)
        {
            sceneSetupResultText = text ?? string.Empty;
            sceneSetupResult.Text = sceneSetupResultText;
            sceneSetupResult.Visibility = sceneSetupResultText.Length > 0 ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Тексты шага места (S128, T110af3a): заголовок («Сместитесь на шаг влево»,
        /// «Сместитесь на шаг вправо», «Вернитесь в центр») и вторая строка («Осталось N см» /
        /// «Стойте на месте») в поле содержания; показывает их шаг Place вместо пары
        /// «макет + колонка», заголовок экрана, шапка и «‹ Главное» — как на других шагах.</summary>
        public void SetSceneSetupPlaceHint(string title, string remaining)
        {
            sceneSetupPlaceTitleText = title ?? string.Empty;
            sceneSetupPlaceTitle.Text = sceneSetupPlaceTitleText;
            sceneSetupPlaceRemainingText = remaining ?? string.Empty;
            sceneSetupPlaceRemaining.Text = sceneSetupPlaceRemainingText;
        }

        /// <summary>Строка состояния шагов полной настройки (S112, S113, T109t2): подсказки,
        /// счётчик углов и точек, итог проверки; ведёт окно. На шаге показов «Точка N из 5»
        /// становится подписью колонки текста верхней полосы — строку подсказки она не занимает
        /// (S112, T110s2; правка первого контура T110s2, T110y3b).</summary>
        public void SetSceneSetupStatus(string text)
        {
            if (SceneSetupStatusRoute.ToPointLine(currentScreen() == PreGameScreen.SceneSetup, step()))
            {
                sceneSetupPointLineText = text ?? string.Empty;
                sceneSetupPointLine.Text = sceneSetupPointLineText;
                sceneSetupPointLine.Visibility = sceneSetupPointLineText.Length > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                return;
            }

            setStatusLine(text);
        }
    }
}
