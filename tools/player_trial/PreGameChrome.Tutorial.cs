// PreGameChrome.Tutorial.cs — обучение.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Tutorial» в partial-класс, без изменения кода.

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
    /// Часть класса PreGameChrome: обучение (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// Вид реализует ITutorialView (T111f5b): члены поверхности — ShowTutorial, SetTutorialSpeaker,
    /// Show, CurrentScreen, SetProfiles; все уже открыты (internal и выше), тел не меняли.
    /// </summary>
    internal sealed partial class PreGameChrome : ITutorialView
    {
        /// <summary>Панель наставника обучения (T110y3g): безоконная проверка снимает левый
        /// край панели против первого слота ряда содержания.</summary>
        internal FrameworkElement TutorialMentorPanelVisual => tutorialMentorPanel;
        /// <summary>Колонка текста шага обучения в поле содержания (T110y3e): на прочих
        /// экранах панель отсоединена (Visibility не переключается).</summary>
        internal bool TutorialInfoPanelAttached => ReferenceEquals(tutorialInfoPanel.Parent, contentPanel);
        /// <summary>Колонка текста шага обучения и её элементы (T110y3e): безоконная проверка
        /// снимает заголовок, пояснение и точки шагов против панели наставника.</summary>
        internal FrameworkElement TutorialInfoPanelVisual => tutorialInfoPanel;
        /// <summary>Заголовок шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialTitleVisual => tutorialTitle;
        /// <summary>Пояснение шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialCaptionVisual => tutorialCaption;
        /// <summary>Точки шагов обучения (T110y3e).</summary>
        internal IReadOnlyList<FrameworkElement> TutorialDotVisuals => tutorialDots;
        /// <summary>Учебная кнопка «Нажмите жестом» (S82): окно сверяет с ней нажатия жестом.</summary>
        public Button TutorialPracticeButton => tutorialPracticeButton!;
        /// <summary>Текущий шаг обучения из последнего ShowTutorial (S80).</summary>
        public TutorialStep CurrentTutorialStep => tutorialStep ?? TutorialStep.Point;
        /// <summary>Видимость слоя учебного курсора обучения (S81): показан на шагах Point и Nod,
        /// скрыт на Shake и Stop — для проверок регрессии (редакция 2).</summary>
        public Visibility TutorialCursorVisibility => tutorialCursorLayer.Visibility;
        /// <summary>Заголовок шага обучения — для проверок регрессии (S80, редакция 2).</summary>
        public string TutorialTitleText => tutorialTitle.Text;
        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze) — для проверок регрессии.</summary>
        public string TutorialHoldText => tutorialHoldText.Text;
        /// <summary>Видимость счёта времени шага остановки — для проверок регрессии (T109ze).</summary>
        public Visibility TutorialHoldVisibility => tutorialHoldText.Visibility;
        /// <summary>Сцена обучения жестам (S80-S82, T78) — для проверки переключателя S123 (T110g).</summary>
        public GhostCanvas TutorialScene => tutorialScene;
        /// <summary>Подпись оставшихся шагов обучения (S157, T157) — для проверок раскладки и регрессии.</summary>
        internal FrameworkElement TutorialStepsLeftVisual => tutorialStepsLeft;
        /// <summary>Текст подписи оставшихся шагов (S157, T157) — для проверок: сходится с планом.</summary>
        internal string TutorialStepsLeftText => tutorialStepsLeft.Text;
        /// <summary>
        /// План шагов обучения (S157, T157): подаёт фича; вид план не считает — по переданному
        /// списку строит точки и подпись оставшихся шагов (RebuildTutorialPanel). Тот же план —
        /// перестройки нет. При уже построенной панели шага она перестраивается по новому плану.
        /// </summary>
        public void ShowTutorialPlan(IReadOnlyList<TutorialStep> plan)
        {
            var next = new TutorialStep[plan.Count];
            for (var i = 0; i < next.Length; i++)
            {
                next[i] = plan[i]; // своя копия: состояние фичи виду не принадлежит
            }

            if (SamePlan(tutorialPlan, next))
            {
                return;
            }

            tutorialPlan = next;
            if (tutorialStep != null)
            {
                RebuildTutorialPanel(); // панель шага построена: точки и подпись — по новому плану (S157)
            }
        }
        /// <summary>
        /// Экран обучения (specs/player/trial-gesture-menu.md, S80-S82, T78): шаг, наставник, силуэт человека
        /// (null: человека нет), сдвиг головы наставника в метрах и часы наставника. Панель шага перестраивается
        /// только при смене шага; сцена и учебный курсор обновляются каждым вызовом (не реже 15 раз в секунду).
        /// </summary>
        public void ShowTutorial(
            TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec)
        {
            if (step != tutorialStep)
            {
                tutorialStep = step;
                RebuildTutorialPanel();
            }

            tutorialScene.HeadShiftXM = headShiftXM;
            tutorialScene.HeadShiftYM = headShiftYM;
            tutorialScene.SetReference(leader);
            tutorialScene.SetUser(user, null);
            tutorialScene.SetStaticView((520 * 0.84) / 1.9, 520 * 0.92, 210);

            // счёт времени шага «Остановка танца» (S137, T109ze): виден только на этом шаге
            tutorialHoldText.Visibility = step == TutorialStep.Stop ? Visibility.Visible : Visibility.Collapsed;

            // учебный курсор (S81; S157, T157 — на всех шагах «да»): кольцо на высоте кисти
            // наставника, 151 пиксель от верха сцены, с отступом от центра; на шагах покачивания
            // и остановки курсора нет
            var cursorStep = step == TutorialStep.Point || IsYesStep(step);
            tutorialCursorLayer.Visibility = cursorStep ? Visibility.Visible : Visibility.Collapsed;
            if (cursorStep)
            {
                var offset = step == TutorialStep.Point
                    ? 90.0 * Math.Sin((2.0 * Math.PI * tSec) / GestureLeader.PointPeriodSec)
                    : 15.0;
                var x = 210.0 + offset;
                Canvas.SetLeft(tutorialCursorRing, x - 12.0);
                Canvas.SetTop(tutorialCursorRing, 151.0 - 12.0);
                tutorialCursorLine.X1 = 210.0;
                tutorialCursorLine.Y1 = 151.0;
                tutorialCursorLine.X2 = x;
                tutorialCursorLine.Y2 = 151.0;
            }
        }
        /// <summary>Кнопка звука обучения (S81): голос включён или выключен.</summary>
        public void SetTutorialSpeaker(bool on)
        {
            tutorialSoundButton.Content = on ? "🔊" : "🔇";
        }
        /// <summary>Экран обучения (раскладка trial-layout-gesture.md, «Обучение», T109ze; рамка
        /// редакции 3, T110y3a): в поле содержания — наставник с призраком и колонка текста
        /// шага (заголовок, подсказка, точки шагов — прежние элементы и та же логика показа),
        /// целей они не дают; полоса — «Пропустить» и учебная кнопка «Нажмите жестом» (вторая
        /// только в шаге кивка, S82 — состав полосы ведёт RebuildTutorialPanel).</summary>
        private void RebuildTutorial()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            // наставник и колонка текста в поле содержания (правило перевоза: отвязать от
            // прежнего хозяина — корня прежней рамки и ряда 1 — перед добавлением)
            TargetButtons.DetachFromParent(tutorialMentorPanel);
            contentPanel.Children.Add(tutorialMentorPanel);
            TargetButtons.DetachFromParent(tutorialInfoPanel);
            tutorialInfoPanel.VerticalAlignment = VerticalAlignment.Center;
            PlaceTutorialColumn(); // колонка справа от панели уже при первом показе (T110y3e)
            contentPanel.Children.Add(tutorialInfoPanel);
            RebuildTutorialPanel(); // тексты шага, точки и состав полосы
        }
        /// <summary>Полоса обучения (T110y3a; S157, T157): «Пропустить» всегда, «Нажмите
        /// жестом» на шагах «да» — кивок, вторая рука, нога, удержание, иначе одна кнопка.
        /// Кнопки построены в конструкторе и держатся ссылками окна и проверками жестов,
        /// поэтому собирает их SetBandButtons.</summary>
        private void PlaceTutorialBand()
        {
            var step = tutorialStep ?? TutorialStep.Point;
            if (IsYesStep(step))
            {
                SetBandButtons(tutorialSkipButton!, tutorialPracticeButton!);
            }
            else
            {
                SetBandButtons(tutorialSkipButton!);
            }
        }
        /// <summary>Панель шага обучения (S80, S82; S157, T157 — точки и подпись по плану,
        /// учебная кнопка на всех шагах «да»): заголовок, пояснение, точки и кнопки;
        /// вызывается при смене шага и при подаче нового плана.</summary>
        private void RebuildTutorialPanel()
        {
            var step = tutorialStep ?? TutorialStep.Point;
            var stepIndex = IndexInPlan(step);
            tutorialTitle.Text = GestureLeader.Title(step);
            tutorialCaption.Text = GestureLeader.Caption(step);
            BuildTutorialDots(); // число точек — по плану (S157)
            for (var i = 0; i < tutorialDots.Count; i++)
            {
                // 0 пройдено, 1 текущая, 2 будущее
                var state = i < stepIndex ? 0 : i == stepIndex ? 1 : 2;
                var dot = tutorialDots[i];
                dot.Fill = state == 0 ? GameStyle.Solid(GameStyle.AccentColor) : null;
                dot.StrokeThickness = state == 0 ? 0.0 : 2.0;
                dot.Stroke = state == 1
                    ? GameStyle.Solid(GameStyle.AccentColor)
                    : state == 2 ? GameStyle.Solid(GameStyle.PanelBorder) : null;
            }

            // подпись оставшихся шагов (S157, T157): число шагов после текущего по плану
            tutorialStepsLeft.Text = "Осталось шагов: " + Math.Max(0, tutorialPlan.Count - 1 - stepIndex)
                .ToString(System.Globalization.CultureInfo.InvariantCulture);

            // учебная кнопка на шагах «да» (S82, редакция 2; S157, T157): состав полосы (T110y3a)
            tutorialPracticeButton!.Visibility = IsYesStep(step)
                ? Visibility.Visible
                : Visibility.Collapsed;
            PlaceTutorialBand();
        }
        /// <summary>Точки шагов по плану (S157, T157): число точек равно числу шагов плана;
        /// при другом числе план прежние точки перестраиваются.</summary>
        private void BuildTutorialDots()
        {
            if (tutorialDots.Count == tutorialPlan.Count)
            {
                return;
            }

            tutorialDotsPanel.Children.Clear();
            tutorialDots.Clear();
            for (var i = 0; i < tutorialPlan.Count; i++)
            {
                var dot = new Ellipse { Width = 10, Height = 10, Margin = new Thickness(4) };
                tutorialDots.Add(dot);
                tutorialDotsPanel.Children.Add(dot);
            }
        }
        /// <summary>Позиция шага в текущем плане (S157): шаг вне плана — −1 (все точки будущие).</summary>
        private int IndexInPlan(TutorialStep step)
        {
            for (var i = 0; i < tutorialPlan.Count; i++)
            {
                if (tutorialPlan[i] == step)
                {
                    return i;
                }
            }

            return -1;
        }
        /// <summary>Шаг «да» (S157, T157): кивок, вторая рука, нога, удержание — на них
        /// работают учебная кнопка и учебный курсор.</summary>
        private static bool IsYesStep(TutorialStep step)
        {
            return step == TutorialStep.Nod || step == TutorialStep.SideArm
                || step == TutorialStep.Foot || step == TutorialStep.Hold;
        }
        /// <summary>Планы совпадают поэлементно (S157): тот же план — перестройки нет.</summary>
        private static bool SamePlan(IReadOnlyList<TutorialStep> first, IReadOnlyList<TutorialStep> second)
        {
            if (first.Count != second.Count)
            {
                return false;
            }

            for (var i = 0; i < first.Count; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }

            return true;
        }
        /// <summary>Колонка текста шага обучения (T110y3e): левый край — правый край панели
        /// наставника плюс промежуток шага кивка TutorialColumnGapFrac · H, правое поле —
        /// правое поле ряда содержания (пояснение переносится по ширине колонки). Геометрия —
        /// от той же формулы, что панель (MentorPanelGeometry), а не от фактической ширины
        /// панели до разметки; при смене размера окна пересчитывает UpdateGridMetrics.</summary>
        private void PlaceTutorialColumn()
        {
            var width = root.ActualWidth;
            var height = root.ActualHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не разметлено: геометрию поставит UpdateGridMetrics
            }

            var (panelLeft, panelWidth) = MentorPanelGeometry(width, height);
            var row = StripMath.Row(5, width, height, false);
            tutorialInfoPanel.HorizontalAlignment = HorizontalAlignment.Left;
            tutorialInfoPanel.Margin = new Thickness(
                panelLeft + panelWidth + (TutorialColumnGapFrac * height), 0, width - row[4].Right, 0);
        }
        /// <summary>Геометрия панели наставника обучения (T110y3g; T110y3e — общий источник
        /// панели и колонки текста; T110y3i — панель ровно два слота ряда содержания): левый
        /// край — первый слот ряда без листания StripMath.Row(5, W, H, false)[0].X, правый —
        /// правый край второго слота, ширина — разность. Промежуток до колонки текста —
        /// TutorialColumnGapFrac · H (PlaceTutorialColumn).</summary>
        private (double Left, double Width) MentorPanelGeometry(double width, double height)
        {
            var row = StripMath.Row(5, width, height, false);
            return (row[0].X, row[1].Right - row[0].X);
        }
        /// <summary>Окно подаёт счёт шага «Остановка танца» обучения (specs/player/trial-settings.md,
        /// S1, T110ae4): подпись показывает время удержания из настроек.</summary>
        public void SetTutorialHoldText(string text)
        {
            tutorialHoldText.Text = text;
        }
    }
}
