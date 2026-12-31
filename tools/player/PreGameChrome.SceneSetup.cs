// PreGameChrome.SceneSetup.cs — сцена: полная настройка сцены (шаги, диагональ, точки, кольца, макет).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneSetup» в partial-класс, без изменения кода.
// T111f8sl7: тела ApplySceneSetupDots/ApplySceneSetupPoint/ApplySceneSetupRing,
// UpdateSceneSetupMetrics, ApplySceneSetupStepVisuals и общее тело SceneSetupMockRect/
// SceneSetupTextRect вынесены в SceneSetupPointMarkers, SceneSetupMetrics, SceneSetupStepPanels
// и SceneSetupRects; поведение прежнее, состояние остаётся в PreGameChrome.
// T111f8pgs2: состояние меток точек и текстов шагов вынесено в SceneSetupMarks и
// SceneSetupStepTexts; класс оставил переходники с прежними именами и сигнатурами.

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
    /// Часть класса PreGameChrome: сцена: полная настройка сцены (шаги, диагональ, точки, кольца, макет) (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ISceneSetupView
    {
        /// <summary>Кнопка «Готов» шага итога полной настройки (S126, T110ac) — для проверок
        /// регрессии; другой шаг или экран — null.</summary>
        public Button? SceneSetupDoneButton => sceneSetupDoneButton;
        /// <summary>Корень экрана полной настройки сцены (S112, T109t2) — для проверок регрессии.</summary>
        public Grid SceneSetupRoot => sceneSetupScreenView.Screen;
        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep (S112, T109t2).</summary>
        public SceneSetupStep SetupStep => sceneSetupStep;
        /// <summary>Выбранная ступень диагонали полной настройки в дюймах (S112, T109t2);
        /// «Дальше ›» без выбора ведёт ступень по умолчанию — её решает окно.</summary>
        public double? SelectedSetupDiagonalStep => selectedSetupDiagonal;
        /// <summary>Текст подсказки шага полной настройки — для проверок регрессии (T109t2).</summary>
        public string SceneSetupHintText => sceneSetupStepTexts.SceneSetupHintText;
        /// <summary>Текст счётчика точек («Точка 2 из 5») — для проверок регрессии (T109t2).</summary>
        public string SceneSetupCounterText => sceneSetupStepTexts.SceneSetupCounterText;
        /// <summary>Текст строки прохода («Круг N из 2 · место») — для проверок регрессии (T110s2).</summary>
        public string SceneSetupPassLineText => sceneSetupStepTexts.SceneSetupPassLineText;
        /// <summary>Текст строки результата («Принято», «Сцена настроена», …) — для проверок регрессии.</summary>
        public string SceneSetupResultText => sceneSetupStepTexts.SceneSetupResultText;
        /// <summary>Шаг полной настройки (S112, S113, T110s2): запоминает, переносит тексты и
        /// перестраивает полосу показанного экрана; на шаге показов пара «макет + колонка» не
        /// рисуется, тексты стоят колонкой в верхней полосе ниже шапки, слой точек виден, а
        /// плашки шапки целями жеста не остаются; на прочих шагах — наоборот.</summary>
        public void SetSceneSetupStep(SceneSetupStep step)
        {
            sceneSetupStep = step;
            var points = step == SceneSetupStep.Points;
            sceneSetupScreenView.PointsLayer.Visibility = points ? Visibility.Visible : Visibility.Hidden;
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
                MoveTo(sceneSetupHint, sceneSetupScreenView.Texts); // прежний порядок: подсказка, счётчик, результат
                MoveTo(sceneSetupCounter, sceneSetupScreenView.Texts);
                MoveTo(sceneSetupResult, sceneSetupScreenView.Texts);
                // инструкция «Точность низка» ставится в конец колонки (ux-scene,
                // замечание 1, T112z-e3-b): после возврата из шага показов перенос добавлял
                // тексты после неё, и результат оказывался ниже трёх строк инструкции.
                // MoveTo «своего» элемента не двигает (ElementMover: уже в панели — выход),
                // а инструкция изначально живёт в Texts — порядок не менялся и результат
                // оставался ниже (снимок scene-setup-low p1-v1-video, T112z-e3-b-b);
                // переукладку в конец ведёт MoveToEnd
                ElementMover.MoveToEnd(sceneSetupScreenView.LowInstructions, sceneSetupScreenView.Texts);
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
            SceneSetupStepPanels.Apply(sceneSetupPair, sceneSetupScreenView.PlacePanel, sceneSetupScreenView.LowInstructions,
                sceneSetupScreenView.Frame, sceneSetupStep);
        }
        public void SetSceneSetupHint(string text) => sceneSetupStepTexts.SetSceneSetupHint(text);
        public void SetSceneSetupCounter(int shown, int total) => sceneSetupStepTexts.SetSceneSetupCounter(shown, total);
        public void SetSceneSetupPassLine(string text) => sceneSetupStepTexts.SetSceneSetupPassLine(text);
        public void SetSceneSetupHold(double progress) => sceneSetupMarks.SetSceneSetupHold(progress);
        public void SetSceneSetupPoint(int index) => sceneSetupMarks.SetSceneSetupPoint(index);
        /// <summary>Прямоугольник макета полной настройки в координатах корня (T109t4) — для
        /// проверок раскладки и снимков; макет ещё не размечен — Rect.Empty.</summary>
        public Rect SceneSetupMockRect()
        {
            return SceneSetupRects.Of(sceneSetupScreenView.Layout, root);
        }
        /// <summary>Прямоугольник колонки текста полной настройки в координатах корня
        /// (T109t4) — для проверок «ширина не меньше 0,34 ширины площади» и центра пары.</summary>
        public Rect SceneSetupTextRect()
        {
            return SceneSetupRects.Of(sceneSetupScreenView.Texts, root);
        }
        public void SetSceneSetupResult(string text) => sceneSetupStepTexts.SetSceneSetupResult(text);
        public void SetSceneSetupPlaceHint(string title, string remaining) => sceneSetupStepTexts.SetSceneSetupPlaceHint(title, remaining);
        /// <summary>Заголовок шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceTitleText => sceneSetupStepTexts.SceneSetupPlaceTitleText;
        /// <summary>Вторая строка шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceRemainingText => sceneSetupStepTexts.SceneSetupPlaceRemainingText;
        /// <summary>Строка «Точка N из 5» или «Вернитесь…» шага показов — для регрессии (T110af3c).</summary>
        public string SceneSetupPointLineText => sceneSetupStepTexts.SceneSetupPointLineText;
        public void SetSceneSetupStatus(string text) => sceneSetupStepTexts.SetSceneSetupStatus(text);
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

            // пара «макет + колонка» или панель шага места в поле содержания рамки
            // (T110y3b; место S128, T110af3a); видимость по шагу
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneSetupPair.Parent, contentPanel))
            {
                (sceneSetupPair.Parent as Panel)?.Children.Remove(sceneSetupPair);
            }

            if (!ReferenceEquals(sceneSetupScreenView.PlacePanel.Parent, contentPanel))
            {
                (sceneSetupScreenView.PlacePanel.Parent as Panel)?.Children.Remove(sceneSetupScreenView.PlacePanel);
            }

            contentPanel.Children.Add(sceneSetupStep == SceneSetupStep.Place
                ? sceneSetupScreenView.PlacePanel
                : sceneSetupPair);
            ApplySceneSetupStepVisuals();

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (sceneSetupStep == SceneSetupStep.Diagonal)
            {
                if (selectedSetupDiagonal == null)
                {
                    selectedSetupDiagonal = StepOfDiagonal(sceneData.DiagonalIn) ?? SceneSettings.DefaultDiagonalIn;
                }

                band.SetBand(false, SceneSetupDiagonalBand.Items(PreGameTargetTables.DiagonalSteps, setupDiagonalSteps, inv));
                // подсветка ступеней полосы: выбранная — по ступени, хранимой за кнопкой,
                // чужие гасятся (S112); «Дальше ›» после ступеней, ступени не имеет
                // (T111f2c3: подпись кнопки значением не служит)
                for (var i = 0; i < bandButtons.Count; i++)
                {
                    TargetButtons.MarkTargetSelected(bandButtons[i], SceneSetupDiagonalBand.IsSelected(
                        setupDiagonalSteps, i, selectedSetupDiagonal.Value));
                }

                // кивок и покачивание идут командами Confirm и Cancel (T111f4d, часть a),
                // их ведут строки шагов
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Ready)
            {
                band.SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupReady));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Retry)
            {
                band.SetBand(false, new BandItem("Повторить показ", CommandKind.Press, Targets.SceneSetupRetry));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.AccuracyLow)
            {
                band.SetBand(false,
                    new BandItem("Повторить настройку", CommandKind.Press, Targets.SceneSetupRestart),
                    new BandItem("Сохранить как есть", CommandKind.Press, Targets.SceneSetupKeep));
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Done)
            {
                band.SetBand(false, new BandItem("Готов", CommandKind.Press, Targets.SceneSetupFinish));
                sceneSetupDoneButton = band.FindBandButton("Готов"); // для проверок регрессии (S126, T110ac)
                return;
            }

            // шаги Points и Place полосы не имеют (S112, T110s2; место S128, T110af3a):
            // на показах точка подсвечена на площади, на шаге места подсказка стоит в поле
            // содержания; Confirm и Cancel на этих шагах строк не имеют, кивок и покачивание
            // ничего не делают; поле содержания растягивается до строки подсказки
            band.SetBand(false);
        }
        /// <summary>Подсветка выбранной ступени диагонали полной настройки в полосе; чужие
        /// ступени гасятся, «Дальше ›» ступени не имеет (T110y3b). Сравниваются ступени,
        /// запомненные при создании кнопок, не подписи (T111f2c3).</summary>
        private void ApplySetupDiagonalHighlight(double step)
        {
            for (var i = 0; i < bandButtons.Count; i++)
            {
                TargetButtons.MarkTargetSelected(bandButtons[i],
                    SceneSetupDiagonalBand.IsSelected(setupDiagonalSteps, i, step));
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
        internal void UpdateSceneSetupMetrics() => sceneSetupMarks.UpdateSceneSetupMetrics(); // internal: ChromeGridMetrics (T111f8pg6)
        private void ApplySceneSetupDots() => sceneSetupMarks.ApplySceneSetupDots();
        private void ApplySceneSetupPoint() => sceneSetupMarks.ApplySceneSetupPoint();
        private void ApplySceneSetupRing() => sceneSetupMarks.ApplySceneSetupRing();

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Кнопка «Готов» шага итога (S126, T110ac); другой шаг или экран — null.</summary>
        private Button? sceneSetupDoneButton;
        /// <summary>Пара «макет + колонка текста» полной настройки (S112, T109t4): в рамке с
        /// полосой стоит по центру поля содержания — пересаживает RebuildSceneSetup (T110y3b);
        /// на шаге показов скрыта (макет не рисуется, тексты в верхней полосе, S112).</summary>
        private StackPanel sceneSetupPair = new StackPanel();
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
        /// <summary>Верхняя полоса шага показов (S112, T110s2; правка первого контура T110s2,
        /// T110y3b): подсказка, подписи «Точка N из 5» и «Круг N из 2 · место» и результат стоят
        /// колонкой в верхних 0,12 высоты площади — ниже шапки, на плашки, заголовок и кружки
        /// не наезжают; тексты переносит SetSceneSetupStep.</summary>
        private readonly StackPanel sceneSetupTopStrip = new StackPanel
        {
            IsHitTestVisible = false,
            Visibility = Visibility.Hidden,
        };
        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep; ряд 2 строит RebuildSceneSetup.</summary>
        private SceneSetupStep sceneSetupStep = SceneSetupStep.Diagonal;
        /// <summary>Выбранная ступень диагонали полной настройки в дюймах; до выбора — ступень
        /// текущей диагонали сцены или 65 (S112, T109t2).</summary>
        private double? selectedSetupDiagonal;
        /// <summary>Ступени диагонали кнопок полосы шага Diagonal в порядке кнопок (T111f2c3):
        /// запоминаются при создании в RebuildSceneSetup, подсветка сравнивает значения;
        /// «Дальше ›» стоит после ступеней и своей ступени не имеет.</summary>
        private readonly List<double> setupDiagonalSteps = new List<double>();
        private SceneSetupMarks? sceneSetupMarksField;
        /// <summary>Метки точек шага показов (T111f8pgs2): состояние группы живёт в типе,
        /// элементы класса и игровая площадь подаются при создании.</summary>
        private SceneSetupMarks sceneSetupMarks => sceneSetupMarksField ??= new SceneSetupMarks(
            sceneSetupScreenView.Dots, sceneSetupScreenView.RingTrack, sceneSetupScreenView.Ring, sceneSetupScreenView.PointsLayer, PreGameTargetTables.SceneSetupTargetFractions,
            root, sceneSetupScreenView.Layout, sceneSetupScreenView.Frame, sceneSetupScreenView.Texts, sceneSetupHint, sceneSetupCounter,
            sceneSetupPassLine, sceneSetupPointLine, sceneSetupResult, sceneSetupPlaceTitle, sceneSetupPlaceRemaining,
            sceneSetupScreenView.LowInstructionLines, sceneSetupTopStrip);
        private SceneSetupStepTexts? sceneSetupStepTextsField;
        /// <summary>Тексты шагов полной настройки (T111f8pgs2): текстовые поля группы и запись
        /// в TextBlock'и живёт в типе; элементы класса, экран и шаг подаются при создании,
        /// строка состояния окна идёт делегатом.</summary>
        private SceneSetupStepTexts sceneSetupStepTexts => sceneSetupStepTextsField ??= new SceneSetupStepTexts(
            sceneSetupHint, sceneSetupCounter, sceneSetupPassLine, sceneSetupPointLine, sceneSetupResult,
            sceneSetupPlaceTitle, sceneSetupPlaceRemaining, () => CurrentScreen, () => sceneSetupStep, SetStatusLine);
        /// <summary>Строка прохода шага показов — текст живёт в SceneSetupStepTexts (T111f8pgs2).</summary>
        private string sceneSetupPassLineText => sceneSetupStepTexts.SceneSetupPassLineText;
        /// <summary>Подпись шага показов — текст живёт в SceneSetupStepTexts (T111f8pgs2).</summary>
        private string sceneSetupPointLineText => sceneSetupStepTexts.SceneSetupPointLineText;
    }
}
