// PreGameChrome.Tutorial.cs — обучение.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Tutorial» в partial-класс, без изменения кода.
// T111f8sl14: изолированная логика вынесена в TutorialPlanSteps, TutorialDotsTrack,
// TutorialCursorAnimator и TutorialColumnPlacer; публичная и внутренняя поверхность прежние.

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

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: обучение (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// Вид реализует ITutorialView (T111f5b): члены поверхности — ShowTutorial, SetTutorialSpeaker,
    /// Show, CurrentScreen, SetProfiles; все уже открыты (internal и выше), тел не меняли.
    /// </summary>
    internal sealed partial class PreGameChrome : ITutorialView
    {
        /// <summary>Панель наставника обучения (T110y3g): безоконная проверка снимает левый
        /// край панели против первого слота ряда содержания.</summary>
        internal FrameworkElement TutorialMentorPanelVisual => tutorialView.MentorPanel;
        /// <summary>Колонка текста шага обучения в поле содержания (T110y3e): на прочих
        /// экранах панель отсоединена (Visibility не переключается).</summary>
        internal bool TutorialInfoPanelAttached => ReferenceEquals(tutorialInfoPanel.Parent, contentPanel);
        /// <summary>Колонка текста шага обучения и её элементы (T110y3e): безоконная проверка
        /// снимает заголовок, пояснение и точки шагов против панели наставника.</summary>
        internal FrameworkElement TutorialInfoPanelVisual => tutorialInfoPanel;
        /// <summary>Заголовок шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialTitleVisual => tutorialTitle;
        /// <summary>Пояснение шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialCaptionVisual => tutorialView.Caption;
        /// <summary>Точки шагов обучения (T110y3e).</summary>
        internal IReadOnlyList<FrameworkElement> TutorialDotVisuals => tutorialDots;
        /// <summary>Учебная кнопка «Нажмите жестом» (S82): окно сверяет с ней нажатия жестом.</summary>
        public Button TutorialPracticeButton => tutorialPracticeButton!;
        /// <summary>Признак учебной кнопки (ITutorialView, T112s-c6i): элемент — кнопка
        /// «Нажмите жестом»; сравнение ведёт вид, правило признак не пересчитывает.</summary>
        public bool IsPracticeButton(FrameworkElement element) => ReferenceEquals(element, tutorialPracticeButton);
        /// <summary>Текущий шаг обучения из последнего ShowTutorial (S80).</summary>
        public TutorialStep CurrentTutorialStep => tutorialStep ?? TutorialStep.Point;
        /// <summary>Видимость слоя учебного курсора обучения (S81): показан на шагах Point и Nod,
        /// скрыт на Shake и Stop — для проверок регрессии (редакция 2).</summary>
        public Visibility TutorialCursorVisibility => tutorialView.CursorLayer.Visibility;
        /// <summary>Заголовок шага обучения — для проверок регрессии (S80, редакция 2).</summary>
        public string TutorialTitleText => tutorialTitle.Text;
        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze) — для проверок регрессии.</summary>
        public string TutorialHoldText => tutorialView.HoldText.Text;
        /// <summary>Видимость счёта времени шага остановки — для проверок регрессии (T109ze).</summary>
        public Visibility TutorialHoldVisibility => tutorialView.HoldText.Visibility;
        /// <summary>Сцена обучения жестам (S80-S82, T78) — для проверки переключателя S123 (T110g).</summary>
        public GhostCanvas TutorialScene => tutorialScene;
        /// <summary>Подпись оставшихся шагов обучения (S157, T157) — для проверок раскладки и регрессии.</summary>
        internal FrameworkElement TutorialStepsLeftVisual => tutorialView.StepsLeft;
        /// <summary>Текст подписи оставшихся шагов (S157, T157) — для проверок: сходится с планом.</summary>
        internal string TutorialStepsLeftText => tutorialView.StepsLeft.Text;
        /// <summary>Точки шагов обучения: построение и состояния ведёт TutorialDotsTrack (T111f8sl14).</summary>
        private TutorialDotsTrack Dots => dotsTrack ??= new TutorialDotsTrack(tutorialDotsPanel, tutorialDots);
        /// <summary>Учебный курсор: видимость и положение ведёт TutorialCursorAnimator (T111f8sl14).</summary>
        private TutorialCursorAnimator CursorMotion => cursorMotion ??= new TutorialCursorAnimator(tutorialView.CursorLayer, tutorialView.CursorRing, tutorialView.CursorLine);
        /// <summary>Колонка текста шага и геометрия панели наставника: ведёт TutorialColumnPlacer (T111f8sl14).</summary>
        private TutorialColumnPlacer Column => columnPlacer ??= new TutorialColumnPlacer(root, tutorialInfoPanel, PreGameTargetTables.TutorialColumnGapFrac);
        private TutorialDotsTrack? dotsTrack;
        private TutorialCursorAnimator? cursorMotion;
        private TutorialColumnPlacer? columnPlacer;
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

            if (TutorialPlanSteps.SamePlan(tutorialPlan, next))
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
        /// Экран обучения (specs/player/gesture-menu.md, S80-S82, T78): шаг, наставник, силуэт человека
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
            tutorialView.HoldText.Visibility = step == TutorialStep.Stop ? Visibility.Visible : Visibility.Collapsed;

            CursorMotion.Update(step, tSec); // учебный курсор (S81; S157, T157): кольцо на высоте кисти наставника
        }
        /// <summary>Кнопка звука обучения (S81): голос включён или выключен.</summary>
        public void SetTutorialSpeaker(bool on)
        {
            headerView.TutorialSoundButton.Content = on ? "🔊" : "🔇";
        }
        /// <summary>Экран обучения (раскладка layout-gesture.md, «Обучение», T109ze; рамка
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
            band.CardsRowElements.Clear();
            // наставник и колонка текста в поле содержания (правило перевоза: отвязать от
            // прежнего хозяина — корня прежней рамки и ряда 1 — перед добавлением)
            TargetButtons.DetachFromParent(tutorialView.MentorPanel);
            contentPanel.Children.Add(tutorialView.MentorPanel);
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
            if (TutorialPlanSteps.IsYesStep(step))
            {
                band.SetBandButtons(tutorialView.SkipButton!, tutorialPracticeButton!);
            }
            else
            {
                band.SetBandButtons(tutorialView.SkipButton!);
            }
        }
        /// <summary>Панель шага обучения (S80, S82; S157, T157 — точки и подпись по плану,
        /// учебная кнопка на всех шагах «да»): заголовок, пояснение, точки и кнопки;
        /// вызывается при смене шага и при подаче нового плана.</summary>
        private void RebuildTutorialPanel()
        {
            var step = tutorialStep ?? TutorialStep.Point;
            var stepIndex = TutorialPlanSteps.IndexInPlan(tutorialPlan, step);
            tutorialTitle.Text = GestureLeader.Title(step);
            tutorialView.Caption.Text = GestureLeader.Caption(step);
            BuildTutorialDots(); // число точек — по плану (S157)
            Dots.Mark(stepIndex); // 0 пройдено, 1 текущая, 2 будущее — состояния точек (S157)

            // подпись оставшихся шагов (S157, T157): число шагов после текущего по плану
            tutorialView.StepsLeft.Text = "Осталось шагов: " + Math.Max(0, tutorialPlan.Count - 1 - stepIndex)
                .ToString(System.Globalization.CultureInfo.InvariantCulture);

            // учебная кнопка на шагах «да» (S82, редакция 2; S157, T157): состав полосы (T110y3a)
            tutorialPracticeButton!.Visibility = TutorialPlanSteps.IsYesStep(step)
                ? Visibility.Visible
                : Visibility.Collapsed;
            PlaceTutorialBand();
        }
        /// <summary>Точки шагов по плану (S157, T157): построение ведёт TutorialDotsTrack;
        /// метод читают PreGameChrome.cs и RebuildTutorialPanel.</summary>
        private void BuildTutorialDots()
        {
            Dots.Rebuild(tutorialPlan);
        }
        /// <summary>Колонка текста шага обучения (T110y3e): размещение ведёт TutorialColumnPlacer;
        /// метод читают ChromeGridMetrics.cs (размеры по окну, T111f8pg6) и RebuildTutorial.</summary>
        internal void PlaceTutorialColumn() // internal: ChromeGridMetrics (T111f8pg6)
        {
            Column.Place();
        }
        /// <summary>Геометрия панели наставника обучения (T110y3g): формула ведёт
        /// TutorialColumnPlacer; метод читает ChromeGridMetrics.cs (размеры по окну, T111f8pg6).</summary>
        internal (double Left, double Width) MentorPanelGeometry(double width, double height) // internal: ChromeGridMetrics (T111f8pg6)
        {
            return Column.MentorPanelGeometry(width, height);
        }
        /// <summary>Окно подаёт счёт шага «Остановка танца» обучения (specs/player/settings.md,
        /// S1, T110ae4): подпись показывает время удержания из настроек.</summary>
        public void SetTutorialHoldText(string text)
        {
            tutorialView.HoldText.Text = text;
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Сцена обучения (S81): призрак-наставник и силуэт человека, как на входе.
        /// Переходник к подвиду TutorialView (T111f8pg1).</summary>
        private GhostCanvas tutorialScene => tutorialView.Scene;
        /// <summary>Текущий шаг обучения: панель шага перестраивается только при смене шага; null: панель ещё не построена.</summary>
        private TutorialStep? tutorialStep;
        /// <summary>План шагов обучения (S157, T157): подаёт фича методом ShowTutorialPlan —
        /// вид план не считает, состояние фичи виду не принадлежит (принципы спеки). По
        /// умолчанию — полный план (все способы включены, как до чтения настройки): снимки
        /// обучения (ApplyTutorialShot) показывают шаг без фичи. Позиция шага и число точек —
        /// из этого списка (RebuildTutorialPanel); прежний фиксированный TutorialOrder
        /// удалён (S157).</summary>
        private IReadOnlyList<TutorialStep> tutorialPlan = GestureLeader.TutorialPlan(ConfirmMethods.All);
        private readonly TextBlock tutorialTitle = GameStyle.MakeText(string.Empty, 28, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
        /// <summary>Колонка текста шага обучения (раскладка «Обучение», T109ze): заголовок,
        /// подсказка и точки шагов в колонках 3-5 ряда 1; в ряды сетки ставит RebuildTutorial.</summary>
        private readonly StackPanel tutorialInfoPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        /// <summary>Точки шагов (S80; S157, T157 — по плану): пройденные, текущая, будущие;
        /// число точек — числу шагов плана (BuildTutorialDots).</summary>
        private readonly List<Ellipse> tutorialDots = new List<Ellipse>();
        /// <summary>Переходник к подвиду TutorialView (T111f8pg1).</summary>
        private Button? tutorialPracticeButton => tutorialView.PracticeButton;
    }
}
