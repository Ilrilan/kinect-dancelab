// PreGameChrome.SceneSetup.cs — сцена: полная настройка сцены (шаги, диагональ, точки, кольца, макет).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneSetup» в partial-класс, без изменения кода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: сцена: полная настройка сцены (шаги, диагональ, точки, кольца, макет) (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ISceneSetupView
    {
        /// <summary>Кнопка «Готов» шага итога полной настройки (S126, T110ac) — для проверок
        /// регрессии; другой шаг или экран — null.</summary>
        public Button? SceneSetupDoneButton => sceneSetupDoneButton;
        /// <summary>Корень экрана полной настройки сцены (S112, T109t2) — для проверок регрессии.</summary>
        public Grid SceneSetupRoot => sceneSetupScreen;
        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep (S112, T109t2).</summary>
        public SceneSetupStep SetupStep => sceneSetupStep;
        /// <summary>Выбранная ступень диагонали полной настройки в дюймах (S112, T109t2);
        /// «Дальше ›» без выбора ведёт ступень по умолчанию — её решает окно.</summary>
        public double? SelectedSetupDiagonalStep => selectedSetupDiagonal;
        /// <summary>Текст подсказки шага полной настройки — для проверок регрессии (T109t2).</summary>
        public string SceneSetupHintText => sceneSetupHintText;
        /// <summary>Текст счётчика точек («Точка 2 из 5») — для проверок регрессии (T109t2).</summary>
        public string SceneSetupCounterText => sceneSetupCounterText;
        /// <summary>Текст строки прохода («Круг N из 2 · место») — для проверок регрессии (T110s2).</summary>
        public string SceneSetupPassLineText => sceneSetupPassLineText;
        /// <summary>Текст строки результата («Принято», «Сцена настроена», …) — для проверок регрессии.</summary>
        public string SceneSetupResultText => sceneSetupResultText;
        /// <summary>Шаг полной настройки (S112, S113, T110s2): запоминает, переносит тексты и
        /// перестраивает полосу показанного экрана; на шаге показов пара «макет + колонка» не
        /// рисуется, тексты стоят колонкой в верхней полосе ниже шапки, слой точек виден, а
        /// плашки шапки целями жеста не остаются; на прочих шагах — наоборот.</summary>
        public void SetSceneSetupStep(SceneSetupStep step)
        {
            sceneSetupStep = step;
            var points = step == SceneSetupStep.Points;
            sceneSetupPointsLayer.Visibility = points ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = points ? Visibility.Visible : Visibility.Hidden;
            if (points)
            {
                // тексты шага показов — колонкой в верхней полосе ниже шапки (S112, T110s2;
                // правка первого контура T110s2, T110y3b); «Точка N из 5» и «Круг N из 2 · место» —
                // раздельные подписи; WPF требует отсоединить элемент от прежнего родителя,
                // прежде чем добавить в новый
                MoveTo(sceneSetupHint, sceneSetupTopStrip);
                MoveTo(sceneSetupPointLine, sceneSetupTopStrip);
                MoveTo(sceneSetupPassLine, sceneSetupTopStrip);
                MoveTo(sceneSetupResult, sceneSetupTopStrip);
                // на шаге показов целей жеста нет и курсор спрятан: сообщение прежнего шага
                // («Кивните или нажмите „Готов“…») в строке подсказки не остаётся — вход на
                // шаг сбрасывает строку, пустая строка подсказкой жестов не заменяется
                // (правка первого контура T110y3f)
                SetStatusLine(string.Empty);
                sceneSetupPassLine.Visibility = sceneSetupPassLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
                sceneSetupPointLine.Visibility = sceneSetupPointLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
                ApplySceneSetupDots();
                ApplySceneSetupPoint();
                ApplySceneSetupRing();
            }
            else
            {
                MoveTo(sceneSetupHint, sceneSetupTexts); // прежний порядок: подсказка, счётчик, результат
                MoveTo(sceneSetupCounter, sceneSetupTexts);
                MoveTo(sceneSetupResult, sceneSetupTexts);
                sceneSetupPassLine.Visibility = Visibility.Collapsed;
                sceneSetupPointLine.Visibility = Visibility.Collapsed;
                // шаг «Точность низка» (S130, T110af3c, снимок): следов шага показов нет —
                // счётчик точек не показывается; на прочих шагах виден, как прежде
                sceneSetupCounter.Visibility = step == SceneSetupStep.AccuracyLow
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }

            ApplySceneSetupStepVisuals();
            UpdateHeaderTargetTags();
            if (CurrentScreen == PreGameScreen.SceneSetup)
            {
                RebuildSceneSetup();
            }
        }
        /// <summary>Видимость пары «макет + колонка», панели шага места и инструкции «Точность
        /// низка» по шагу (правки первого контура T110s2, T110y3b; место S128 и инструкция
        /// S130, T110af3a): на шагах показов и места пара скрыта — макет телевизора не
        /// рисуется, на показах тексты стоят в верхней полосе, на месте — панель шага места;
        /// на диагонали — макет с колонкой текста; на готовности, повторе, «Точность низка»
        /// и итоге — колонка текста без макета, пустого серого прямоугольника слева нет;
        /// инструкция «Точность низка» видна только на этом шаге.</summary>
        private void ApplySceneSetupStepVisuals()
        {
            var pairHidden = sceneSetupStep == SceneSetupStep.Points
                || sceneSetupStep == SceneSetupStep.Place;
            sceneSetupPair.Visibility = pairHidden
                ? Visibility.Collapsed
                : Visibility.Visible;
            sceneSetupPlacePanel.Visibility = sceneSetupStep == SceneSetupStep.Place
                ? Visibility.Visible
                : Visibility.Collapsed;
            sceneSetupLowInstructions.Visibility = sceneSetupStep == SceneSetupStep.AccuracyLow
                ? Visibility.Visible
                : Visibility.Collapsed;
            sceneSetupFrame.Visibility = sceneSetupStep == SceneSetupStep.Diagonal
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
        /// <summary>Подсказка шага полной настройки в ряду 1 (S112, T109t2).</summary>
        public void SetSceneSetupHint(string text)
        {
            sceneSetupHintText = text ?? string.Empty;
            sceneSetupHint.Text = sceneSetupHintText;
        }
        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2); shown 0 — пусто.</summary>
        public void SetSceneSetupCounter(int shown, int total)
        {
            sceneSetupCounterText = shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            sceneSetupCounter.Text = sceneSetupCounterText;
        }
        /// <summary>Строка прохода полной настройки («Круг N из 2 · место», S113, T110s2); пустая строка прячет.</summary>
        public void SetSceneSetupPassLine(string text)
        {
            sceneSetupPassLineText = text ?? string.Empty;
            sceneSetupPassLine.Text = sceneSetupPassLineText;
            sceneSetupPassLine.Visibility = sceneSetupPassLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки (S112, T110s2):
        /// progress — накопленное удержание к времени удержания из настроек (T110ae2), 0..1.</summary>
        public void SetSceneSetupHold(double progress)
        {
            sceneSetupRingProgress = Math.Max(0.0, Math.Min(1.0, progress));
            ApplySceneSetupRing();
        }
        /// <summary>Подсвеченная точка шага показов (S112, T110s2): index 0..4 по порядку
        /// SceneSetupTargetFractions; подсветка кружков и позиция кольца пересчитываются.</summary>
        public void SetSceneSetupPoint(int index)
        {
            sceneSetupPointIndex = Math.Max(0, Math.Min(SceneSetupTargetFractions.Length - 1, index));
            sceneSetupPointU = SceneSetupTargetFractions[sceneSetupPointIndex].U;
            sceneSetupPointV = SceneSetupTargetFractions[sceneSetupPointIndex].V;
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
        }
        /// <summary>Прямоугольник макета полной настройки в координатах корня (T109t4) — для
        /// проверок раскладки и снимков; макет ещё не размечен — Rect.Empty.</summary>
        public Rect SceneSetupMockRect()
        {
            try
            {
                return sceneSetupView.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneSetupView.ActualWidth, sceneSetupView.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty;
            }
        }
        /// <summary>Прямоугольник колонки текста полной настройки в координатах корня
        /// (T109t4) — для проверок «ширина не меньше 0,34 ширины площади» и центра пары.</summary>
        public Rect SceneSetupTextRect()
        {
            try
            {
                return sceneSetupTexts.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneSetupTexts.ActualWidth, sceneSetupTexts.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty;
            }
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
        /// <summary>Заголовок шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceTitleText => sceneSetupPlaceTitleText;
        /// <summary>Вторая строка шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceRemainingText => sceneSetupPlaceRemainingText;
        /// <summary>Строка «Точка N из 5» или «Вернитесь…» шага показов — для регрессии (T110af3c).</summary>
        public string SceneSetupPointLineText => sceneSetupPointLineText;
        /// <summary>Строка состояния шагов полной настройки (S112, S113, T109t2): подсказки,
        /// счётчик углов и точек, итог проверки; ведёт окно. На шаге показов «Точка N из 5»
        /// становится подписью колонки текста верхней полосы — строку подсказки она не занимает
        /// (S112, T110s2; правка первого контура T110s2, T110y3b).</summary>
        public void SetSceneSetupStatus(string text)
        {
            if (CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points)
            {
                sceneSetupPointLineText = text ?? string.Empty;
                sceneSetupPointLine.Text = sceneSetupPointLineText;
                sceneSetupPointLine.Visibility = sceneSetupPointLineText.Length > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                return;
            }

            SetStatusLine(text);
        }
        /// <summary>Сброс выбора ступени диагонали полной настройки (S112, T109t2): новый вход
        /// предлагает ступень текущей сцены, а не выбор прошлых входов; зовёт окно при открытии.</summary>
        public void ResetSetupDiagonal()
        {
            selectedSetupDiagonal = null;
            if (CurrentScreen == PreGameScreen.SceneSetup)
            {
                RebuildSceneSetup();
            }
        }
        /// <summary>Экран полной настройки сцены (S112, S113, T110s2; рамка редакции 3,
        /// T110y3b; место S128 и инструкция S130, T110af3a): кнопки шага стоят в полосе;
        /// пара «макет + колонка текста» — в поле содержания по центру. Шаг диагонали:
        /// макет с колонкой и полоса из пяти ступеней и «Дальше ›»; готовность: текст в поле
        /// и «Готов»; место: заголовок и вторая строка в поле, полосы нет; показы: полосы
        /// нет, пара скрыта; повтор: «Повторить показ»; «Точность низка»: результат и три
        /// строки инструкции, кнопки «Повторить настройку» и «Сохранить как есть»; итог:
        /// «Готов» (S126, T110ac). По умолчанию подсвечена ступень текущей диагонали сцены,
        /// не совпала — «65».</summary>
        private void RebuildSceneSetup()
        {
            sceneSetupDoneButton = null; // кнопка шага итога ставится заново на шаге Done (S126, T110ac)
            HeadAnswer = (null, null); // шаги Points, Done и AccuracyLow без «нет» задают свой ответ (S121, T110b)

            // пара «макет + колонка» или панель шага места в поле содержания рамки
            // (T110y3b; место S128, T110af3a); видимость по шагу
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneSetupPair.Parent, contentPanel))
            {
                (sceneSetupPair.Parent as Panel)?.Children.Remove(sceneSetupPair);
            }

            if (!ReferenceEquals(sceneSetupPlacePanel.Parent, contentPanel))
            {
                (sceneSetupPlacePanel.Parent as Panel)?.Children.Remove(sceneSetupPlacePanel);
            }

            contentPanel.Children.Add(sceneSetupStep == SceneSetupStep.Place
                ? sceneSetupPlacePanel
                : sceneSetupPair);
            ApplySceneSetupStepVisuals();

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (sceneSetupStep == SceneSetupStep.Diagonal)
            {
                if (selectedSetupDiagonal == null)
                {
                    selectedSetupDiagonal = StepOfDiagonal(sceneData.DiagonalIn) ?? SceneSettings.DefaultDiagonalIn;
                }

                var items = new List<BandItem>();
                setupDiagonalSteps.Clear(); // ступени запоминаются при создании кнопок (T111f2c3)
                foreach (var step in DiagonalSteps)
                {
                    var title = step.ToString("0", inv);
                    setupDiagonalSteps.Add(step);
                    items.Add(new BandItem(title, CommandKind.Press, Targets.SceneSetupDiagonalStep(title)));
                }

                void GoNext()
                {
                    SceneSetupNext?.Invoke(); // диагональ читает окно (SelectedSetupDiagonalStep, S112)
                }

                items.Add(new BandItem("Дальше ›", CommandKind.Press, Targets.SceneSetupNext));
                SetBand(false, items.ToArray());
                // подсветка ступеней полосы: выбранная — по ступени, хранимой за кнопкой,
                // чужие гасятся (S112); «Дальше ›» после ступеней, ступени не имеет
                // (T111f2c3: подпись кнопки значением не служит)
                for (var i = 0; i < bandButtons.Count; i++)
                {
                    TargetButtons.MarkTargetSelected(bandButtons[i], i < setupDiagonalSteps.Count
                        && setupDiagonalSteps[i] == selectedSetupDiagonal.Value);
                }

                HeadAnswer = (GoNext, null); // кивок «Дальше ›», покачивание, как прежде, в меню (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Ready)
            {
                void GoReady()
                {
                    SceneSetupReady?.Invoke(); // начинается первый проход показов (S112, T110s2)
                }

                SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupReady));
                HeadAnswer = (GoReady, null); // кивок «Готов»; покачивание на готовности ничего не делает (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Retry)
            {
                void GoRetry()
                {
                    SceneSetupRetry?.Invoke(); // проход показами заново (S113, T110s2)
                }

                SetBand(false, new BandItem("Повторить показ", CommandKind.Press, Targets.SceneSetupRetry));
                HeadAnswer = (GoRetry, null); // кивок «Повторить показ» (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.AccuracyLow)
            {
                void GoRestart()
                {
                    SceneSetupRestart?.Invoke(); // показы сбрасываются, настройка сначала (S113, T110s2)
                }

                void GoKeep()
                {
                    SceneSetupKeep?.Invoke(); // окно пишет последний экран и последнее среднее (S113, T110s2)
                }

                SetBand(false,
                    new BandItem("Повторить настройку", CommandKind.Press, Targets.SceneSetupRestart),
                    new BandItem("Сохранить как есть", CommandKind.Press, Targets.SceneSetupKeep));
                HeadAnswer = (GoRestart, GoKeep); // кивок «Повторить настройку», покачивание «Сохранить как есть» (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Done)
            {
                void GoDone()
                {
                    SceneSetupFinishRequested?.Invoke(); // меню открывает окно, пока шаг Done (S126, T110ac)
                }

                SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupFinish));
                sceneSetupDoneButton = FindBandButton("Готов"); // для проверок регрессии (S126, T110ac)
                HeadAnswer = (GoDone, null); // кивок «Готов», покачивание ничего не делает (S124, T110ac)
                return;
            }

            // шаги Points и Place полосы не имеют (S112, T110s2; место S128, T110af3a):
            // на показах точка подсвечена на площади, на шаге места подсказка стоит в поле
            // содержания; HeadAnswer остаётся (null, null) — кивок и покачивание ничего
            // не делают; поле содержания растягивается до строки подсказки
            SetBand(false);
        }
        /// <summary>Подсветка выбранной ступени диагонали полной настройки в полосе; чужие
        /// ступени гасятся, «Дальше ›» ступени не имеет (T110y3b). Сравниваются ступени,
        /// запомненные при создании кнопок, не подписи (T111f2c3).</summary>
        private void ApplySetupDiagonalHighlight(double step)
        {
            for (var i = 0; i < bandButtons.Count; i++)
            {
                TargetButtons.MarkTargetSelected(bandButtons[i], i < setupDiagonalSteps.Count
                    && setupDiagonalSteps[i] == step);
            }
        }
        /// <summary>Выбор ступени диагонали полной настройки (S112, T109t2): прежнее действие
        /// кнопки ступени, теперь его зовёт действие таблицы по цели
        /// SceneSetup.DiagonalStep:&lt;ступень&gt; (T111f5d2g); кнопка ступени сама его больше
        /// не выполняет. Подсветка по ступеням, запомненным при создании кнопок (T111f2c3).</summary>
        internal void SelectSetupDiagonalStep(double step)
        {
            selectedSetupDiagonal = step;
            ApplySetupDiagonalHighlight(step);
        }
        /// <summary>Размеры полной настройки от игровой площади (S112, T109t4, T110s2): макет
        /// телевизора высотой 0,20 площади (16:9), колонка текста шириной не меньше 0,34
        /// ширины, зазор между макетом и колонкой не меньше 0,02 ширины; подсказка шага 0,03
        /// высоты полужирным, счётчик и строка прохода 0,023, строка результата 0,026; верхняя
        /// полоса шага показов занимает верхние 0,12 высоты; кружки точек, кольцо и позиция
        /// подсвеченной точки пересчитываются. Пара «макет + колонка» стоит по центру площади
        /// (экран занимает строки 0-5, панель по центру).</summary>
        private void UpdateSceneSetupMetrics()
        {
            var height = root.ActualHeight;
            var width = root.ActualWidth;
            if (height <= 0 || width <= 0)
            {
                return;
            }

            sceneSetupAreaWidth = width; // те же width и height, что окно подаёт курсору жеста (S112, T110s2)
            sceneSetupAreaHeight = height;
            var mockHeight = 0.20 * height;
            sceneSetupView.Width = mockHeight * 16.0 / 9.0;
            sceneSetupView.Height = mockHeight;
            sceneSetupFrame.Margin = new Thickness(0, 0, 0.02 * width, 0); // зазор до колонки текста
            sceneSetupTexts.MinWidth = 0.34 * width;
            sceneSetupHint.FontSize = 0.03 * height;
            sceneSetupHint.FontWeight = FontWeights.SemiBold;
            sceneSetupCounter.FontSize = 0.023 * height;
            sceneSetupPassLine.FontSize = 0.023 * height;
            sceneSetupPointLine.FontSize = 0.023 * height;
            sceneSetupResult.FontSize = 0.026 * height;
            // шаг места (S128, T110af3a): заголовок как подсказка шага 0,03 H полужирным,
            // вторая строка 0,026 H с промежутком 0,012 H
            sceneSetupPlaceTitle.FontSize = 0.03 * height;
            sceneSetupPlaceTitle.FontWeight = FontWeights.SemiBold;
            sceneSetupPlaceRemaining.FontSize = 0.026 * height;
            sceneSetupPlaceRemaining.Margin = new Thickness(0, 0.012 * height, 0, 0);
            // инструкция «Точность низка» (S130, T110af3a): три строки 0,026 H, первая с
            // промежутком 0,012 H от результата, дальше 0,006 H между строками
            foreach (var line in sceneSetupLowInstructionLines)
            {
                line.FontSize = 0.026 * height;
                line.Margin = new Thickness(0, line == sceneSetupLowInstructionLines[0] ? 0.012 * height : 0.006 * height, 0, 0);
            }
            sceneSetupTopStrip.Height = 0.12 * height; // верхние 0,12 высоты площади (S112, T110s2)
            sceneSetupTopStrip.VerticalAlignment = VerticalAlignment.Top;
            // верхняя полоса текстов начинается под шапкой 0,154 H: на плашки и заголовок она
            // не наезжает (правка первого контура T110s2, T110y3b)
            sceneSetupTopStrip.Margin = new Thickness(0.02 * width, 0.154 * height, 0.02 * width, 0);
            // «Точка N из 5» и «Круг N из 2 · место» — раздельные подписи с промежутком (T110y3b);
            // результат акцентом — следующая строка колонки
            sceneSetupPassLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            sceneSetupPointLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            sceneSetupResult.Margin = new Thickness(0, 0.012 * height, 0, 0);
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
            ApplySceneSetupRing();
        }
        /// <summary>Кружки пяти точек калибровки (S112, T110s2): пиксель точки —
        /// (U · W; (1 − V) · H) игровой площади; текущая подсвечена акцентом.</summary>
        private void ApplySceneSetupDots()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            for (var i = 0; i < sceneSetupDots.Length; i++)
            {
                var (u, v) = SceneSetupTargetFractions[i];
                var x = u * sceneSetupAreaWidth;
                var y = (1.0 - v) * sceneSetupAreaHeight;
                Canvas.SetLeft(sceneSetupDots[i], x - (sceneSetupDots[i].Width / 2.0));
                Canvas.SetTop(sceneSetupDots[i], y - (sceneSetupDots[i].Height / 2.0));
                var current = i == sceneSetupPointIndex;
                sceneSetupDots[i].Fill = current ? GameStyle.Solid(GameStyle.AccentColor) : GameStyle.Solid(GameStyle.DimColor);
                sceneSetupDots[i].Opacity = current ? 1.0 : 0.55;
            }
        }
        /// <summary>Подсвеченная точка и кольцо по сохранённым долям (S112, T110s2):
        /// наружный диаметр кольца вдвое больше кружка — 48 пикселей.</summary>
        private void ApplySceneSetupPoint()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            var x = sceneSetupPointU * sceneSetupAreaWidth;
            var y = (1.0 - sceneSetupPointV) * sceneSetupAreaHeight;
            Canvas.SetLeft(sceneSetupRingTrack, x - (sceneSetupRingTrack.Width / 2.0));
            Canvas.SetTop(sceneSetupRingTrack, y - (sceneSetupRingTrack.Height / 2.0));
            ApplySceneSetupRing();
        }
        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность.</summary>
        private void ApplySceneSetupRing()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return;
            }

            var radius = sceneSetupRingTrack.Width / 2.0;
            var x = sceneSetupPointU * sceneSetupAreaWidth;
            var y = (1.0 - sceneSetupPointV) * sceneSetupAreaHeight;
            if (sceneSetupRingProgress <= 0.0)
            {
                sceneSetupRing.Visibility = Visibility.Hidden;
                sceneSetupRingTrack.Visibility = sceneSetupPointsLayer.Visibility == Visibility.Visible
                    ? Visibility.Visible : Visibility.Hidden;
                return;
            }

            sceneSetupRing.Visibility = Visibility.Visible;
            sceneSetupRingTrack.Visibility = Visibility.Visible;
            var progress = Math.Min(sceneSetupRingProgress, 1.0);
            var sweep = 2.0 * Math.PI * progress;
            var endX = x + (radius * Math.Sin(sweep));
            var endY = y - (radius * Math.Cos(sweep));
            var figure = new PathFigure
            {
                StartPoint = new Point(x, y - radius),
                IsClosed = progress >= 1.0,
            };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(radius, radius),
                IsLargeArc = progress > 0.5,
                SweepDirection = SweepDirection.Clockwise,
            });
            sceneSetupRing.StrokeStartLineCap = PenLineCap.Round;
            sceneSetupRing.StrokeEndLineCap = PenLineCap.Round;
            sceneSetupRing.Data = new PathGeometry(new[] { figure });
        }
    }
}
