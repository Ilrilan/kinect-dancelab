// PreGameChrome.SceneSetup.cs — сцена: полная настройка сцены (шаги, диагональ, точки, кольца, макет).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneSetup» в partial-класс, без изменения кода.
// T111f8sl7: тела ApplySceneSetupDots/ApplySceneSetupPoint/ApplySceneSetupRing,
// UpdateSceneSetupMetrics, ApplySceneSetupStepVisuals и общее тело SceneSetupMockRect/
// SceneSetupTextRect вынесены в SceneSetupPointMarkers, SceneSetupMetrics, SceneSetupStepPanels
// и SceneSetupRects; поведение прежнее, состояние остаётся в PreGameChrome.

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
        /// S130, T110af3a).</summary>
        private void ApplySceneSetupStepVisuals()
        {
            SceneSetupStepPanels.Apply(sceneSetupPair, sceneSetupPlacePanel, sceneSetupLowInstructions,
                sceneSetupFrame, sceneSetupStep);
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
            return SceneSetupRects.Of(sceneSetupView, root);
        }
        /// <summary>Прямоугольник колонки текста полной настройки в координатах корня
        /// (T109t4) — для проверок «ширина не меньше 0,34 ширины площади» и центра пары.</summary>
        public Rect SceneSetupTextRect()
        {
            return SceneSetupRects.Of(sceneSetupTexts, root);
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
            HeadAnswer = (null, null); // пары ответов шагов сняты (T111f4d, часть a): кивок и покачивание идут командами Confirm и Cancel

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

                // кивок и покачивание идут командами Confirm и Cancel (T111f4d, часть a):
                // пары HeadAnswer сняты вместе с событиями шагов
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Ready)
            {
                SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupReady));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Retry)
            {
                SetBand(false, new BandItem("Повторить показ", CommandKind.Press, Targets.SceneSetupRetry));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.AccuracyLow)
            {
                SetBand(false,
                    new BandItem("Повторить настройку", CommandKind.Press, Targets.SceneSetupRestart),
                    new BandItem("Сохранить как есть", CommandKind.Press, Targets.SceneSetupKeep));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Done)
            {
                SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupFinish));
                sceneSetupDoneButton = FindBandButton("Готов"); // для проверок регрессии (S126, T110ac)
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
            SceneSetupMetrics.Apply(width, height, sceneSetupView, sceneSetupFrame, sceneSetupTexts, sceneSetupHint,
                sceneSetupCounter, sceneSetupPassLine, sceneSetupPointLine, sceneSetupResult, sceneSetupPlaceTitle,
                sceneSetupPlaceRemaining, sceneSetupLowInstructionLines, sceneSetupTopStrip);
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
            ApplySceneSetupRing();
        }
        /// <summary>Кружки пяти точек калибровки (S112, T110s2): пиксель точки —
        /// (U · W; (1 − V) · H) игровой площади; текущая подсвечена акцентом.</summary>
        private void ApplySceneSetupDots()
        {
            SceneSetupPointMarkers.ApplyDots(sceneSetupDots, SceneSetupTargetFractions,
                sceneSetupAreaWidth, sceneSetupAreaHeight, sceneSetupPointIndex);
        }
        /// <summary>Подсвеченная точка и кольцо по сохранённым долям (S112, T110s2):
        /// наружный диаметр кольца вдвое больше кружка — 48 пикселей.</summary>
        private void ApplySceneSetupPoint()
        {
            SceneSetupPointMarkers.ApplyPoint(sceneSetupRingTrack, sceneSetupPointU, sceneSetupPointV,
                sceneSetupAreaWidth, sceneSetupAreaHeight);
            ApplySceneSetupRing();
        }
        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность.</summary>
        private void ApplySceneSetupRing()
        {
            SceneSetupPointMarkers.ApplyRing(sceneSetupRing, sceneSetupRingTrack,
                sceneSetupPointsLayer.Visibility == Visibility.Visible,
                sceneSetupPointU, sceneSetupPointV, sceneSetupAreaWidth, sceneSetupAreaHeight,
                sceneSetupRingProgress);
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Кнопка «Готов» шага итога (S126, T110ac); другой шаг или экран — null.</summary>
        private Button? sceneSetupDoneButton;
        /// <summary>Пара «макет + колонка текста» полной настройки (S112, T109t4): в рамке с
        /// полосой стоит по центру поля содержания — пересаживает RebuildSceneSetup (T110y3b);
        /// на шаге показов скрыта (макет не рисуется, тексты в верхней полосе, S112).</summary>
        private StackPanel sceneSetupPair = new StackPanel();
        /// <summary>Номер подсвеченной точки шага показов из последнего SetSceneSetupPoint, 0..4 (S112, T110s2).</summary>
        private int sceneSetupPointIndex;
        /// <summary>Подсвеченная точка шага показов в долях игровой площади (S112, T110s2):
        /// запоминается для пересчёта при смене размера.</summary>
        private double sceneSetupPointU = 0.5;
        private double sceneSetupPointV = 0.5;
        /// <summary>Подсказка шага полной настройки (S112, T109t2); размер 0,03 высоты площади
        /// полужирным ведёт UpdateSceneSetupMetrics (T109t4); текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.TextColor));
        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2); размер 0,023
        /// высоты площади ведёт UpdateSceneSetupMetrics (T109t4); текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupCounter = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
        /// <summary>Строка прохода («Круг N из 2 · место», S113, T110s2); размер 0,023 высоты площади;
        /// текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupPassLine = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
        /// <summary>Строка результата полной настройки акцентом («Принято», «Сцена настроена»,
        /// «Точность низка (N см)», S112, S113, T109t2); размер 0,026 высоты площади (T109t4);
        /// текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupResult = GameStyle.MakeText(string.Empty, 16, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
        /// <summary>Подпись «Точка N из 5» шага показов (S112, T110s2): раздельная строка
        /// верхней полосы под подсказкой, шрифт 0,023 высоты площади; текст ведёт окно через
        /// SetSceneSetupStatus — на шаге показов она не занимает строку подсказки (T110y3b).</summary>
        private readonly TextBlock sceneSetupPointLine = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
        private string sceneSetupPointLineText = string.Empty;
        /// <summary>Верхняя полоса шага показов (S112, T110s2; правка первого контура T110s2,
        /// T110y3b): подсказка, подписи «Точка N из 5» и «Круг N из 2 · место» и результат стоят
        /// колонкой в верхних 0,12 высоты площади — ниже шапки, на плашки, заголовок и кружки
        /// не наезжают; тексты переносит SetSceneSetupStep.</summary>
        private readonly StackPanel sceneSetupTopStrip = new StackPanel
        {
            IsHitTestVisible = false,
            Visibility = Visibility.Hidden,
        };
        /// <summary>Доля заполнения кольца удержания из последнего SetSceneSetupHold, 0..1 (S112, T110s2).</summary>
        private double sceneSetupRingProgress;
        /// <summary>Доля ширины и высоты игровой площади: кружки точек и полоса текстов
        /// стоят от неё, как курсор жеста (S112, T110s2); ведёт UpdateSceneSetupMetrics.</summary>
        private double sceneSetupAreaWidth;
        private double sceneSetupAreaHeight;
        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep; ряд 2 строит RebuildSceneSetup.</summary>
        private SceneSetupStep sceneSetupStep = SceneSetupStep.Diagonal;
        /// <summary>Выбранная ступень диагонали полной настройки в дюймах; до выбора — ступень
        /// текущей диагонали сцены или 65 (S112, T109t2).</summary>
        private double? selectedSetupDiagonal;
        /// <summary>Ступени диагонали кнопок полосы шага Diagonal в порядке кнопок (T111f2c3):
        /// запоминаются при создании в RebuildSceneSetup, подсветка сравнивает значения;
        /// «Дальше ›» стоит после ступеней и своей ступени не имеет.</summary>
        private readonly List<double> setupDiagonalSteps = new List<double>();
        /// <summary>Текст подсказки, счётчика, строки прохода и результата полной настройки — для проверок регрессии.</summary>
        private string sceneSetupHintText = string.Empty;
        private string sceneSetupCounterText = string.Empty;
        private string sceneSetupPassLineText = string.Empty;
        private string sceneSetupResultText = string.Empty;
        /// <summary>Тексты заголовка и второй строки шага места — для проверок регрессии (S128, T110af3a).</summary>
        private string sceneSetupPlaceTitleText = string.Empty;
        private string sceneSetupPlaceRemainingText = string.Empty;
    }
}
