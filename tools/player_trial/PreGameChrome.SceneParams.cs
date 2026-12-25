// PreGameChrome.SceneParams.cs — сцена: параметры сцены (таблица величин), быстрая проверка знания диагонали.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneParams» в partial-класс, без изменения кода.
// Чистые расчёты вынесены в SceneParamStepMath, SceneParamRowTexts, SceneParamsFontFit и
// SceneParamsBandItems (T111f8sl22), колонки поля сцены — в SceneFieldColumns, тексты строки
// высоты сенсора и признак «по сенсору» — в SensorHeightRowTexts, признак данных сцены — в
// SceneParamsKnown, постройка текста и блоков таблицы — в SceneParamsTableContent
// (T111f8sl28, правило о размерах файлов); обвязка состояния окна осталась здесь.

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
    /// Часть класса PreGameChrome: сцена: параметры сцены (таблица величин), быстрая проверка знания диагонали (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ISceneSetupView
    {
        /// <summary>Текст таблицы «Параметров сцены» — для проверок регрессии (S117, T109t1);
        /// сцены нет — «Сцена не настроена».</summary>
        public string SceneParamsText => sceneParamsText;
        /// <summary>Подписи ступеней диагонали показанного экрана в порядке колонок — для
        /// проверок регрессии (S117, T109t1).</summary>
        public IReadOnlyList<string> DiagonalButtonTitles => diagonalButtonTitles;
        /// <summary>Подпись подсвеченной ступени диагонали — для проверок регрессии; нет — null.</summary>
        public string? SelectedDiagonalButtonTitle => selectedDiagonalButtonTitle;
        /// <summary>Выбранная ступень диагонали в дюймах (S117, T109t1); не выбрана — null:
        /// «Сохранить» тогда ничего не пишет.</summary>
        public double? SelectedDiagonalStep => selectedDiagonal;
        /// <summary>Выбранная ступень высоты сенсора, м (S133); не выбрана — null.</summary>
        public double? SelectedSensorHeightStep => selectedSensorHeight;
        /// <summary>Выбрана ступень «по сенсору» (S133): внесённая высота снимается.</summary>
        public bool SelectedSensorHeightBySensor => selectedHeightBySensor;
        /// <summary>Подписи кнопок режима высоты сенсора в полосе (S133); в режиме диагонали —
        /// пусто. Для проверок регрессии.</summary>
        public IReadOnlyList<string> HeightButtonTitles => heightButtonTitles;
        /// <summary>Кнопка «Сохранить» ряда 2 параметров сцены (S117, T109t1); экрана нет — null.</summary>
        public Button? SceneParamsSaveButton => sceneParamsSaveButton;
        /// <summary>Таблица «Параметров сцены» (S140, T109t5b): тексты блоков снимает тест
        /// раскладки (каждый текст помещается целиком, имена по словарю).</summary>
        internal Grid SceneParamsTableVisual => sceneParamsTable;
        /// <summary>Колонки поля экрана сцены в рамке (T110y3b): левый блок — firstLeft слотов
        /// ряда содержания StripMath.Row(5, W, H, false) с их зазорами, зазор до правого блока,
        /// правый блок — слоты 4-5; поля от левого края первого слота до правого края пятого.
        /// Проверка сцены: слоты 1-3 под макет, 4-5 под тексты; параметры сцены: блоки по два
        /// слота. Зовут RebuildSceneCheck, RebuildSceneParams и UpdateGridMetrics; расчёт
        /// даёт SceneFieldColumns (T111f8sl28).</summary>
        private void ApplySceneFieldColumns(Grid grid, int firstLeft)
        {
            SceneFieldColumns.Apply(grid, root.ActualWidth, LayoutHeight, firstLeft);
        }
        /// <summary>Экран «Параметры сцены» (S117, T109t1; рамка редакции 3, T110y3b): таблица
        /// величин сцены двумя блоками по семь строк в поле содержания — левый блок от левого
        /// края первого слота, правый от левого края четвёртого, ширина каждого два слота и
        /// зазор; текст без целей жеста. Полоса из шести «43», «50», «55», «65», «Высота
        /// сенсора ›», «Сохранить»; «Высота сенсора ›» открывает ступени высоты (S133).
        /// Сцены нет: «Сцена не настроена» по центру поля, полоса из одной «Настроить сцену».</summary>
        private void RebuildSceneParams()
        {
            HeadAnswer = (null, null); // таблица с известной сценой вопроса не задаёт (S121, T110b)
            diagonalButtons.Clear();
            diagonalButtonTitles.Clear();
            selectedDiagonalButtonTitle = null;
            sceneParamsSaveButton = null;
            sceneParamsEmptyText = null;
            sceneParamsHeightBand = false;
            selectedSensorHeight = null;
            selectedHeightBySensor = false;
            sensorHeightValueText = null;
            sensorHeightMarkText = null;
            heightButtonTitles.Clear();
            sceneParamsTable.Children.Clear();

            // таблица в поле содержания рамки (T110y3b): колонки блоков от слотов ряда содержания
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneParamsTable.Parent, contentPanel))
            {
                (sceneParamsTable.Parent as Panel)?.Children.Remove(sceneParamsTable);
            }

            contentPanel.Children.Add(sceneParamsTable);
            ApplySceneFieldColumns(sceneParamsTable, 2);

            if (!SceneKnown)
            {
                // сцены нет (S117, T109t4): «Сцена не настроена» по центру поля содержания
                // (0,028 высоты площади), полоса из одной кнопки «Настроить сцену» — открывает
                // полную настройку командой той же цели, что пункт главного меню; ступеней и
                // «Сохранить» нет (целей всего три)
                var empty = GameStyle.MakeText("Сцена не настроена", sceneParamsEmptyPx, GameStyle.Solid(GameStyle.DimColor));
                empty.HorizontalAlignment = HorizontalAlignment.Center;
                empty.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(empty, 0);
                Grid.SetColumnSpan(empty, 3); // по центру всего поля, а не первой колонки
                sceneParamsTable.Children.Add(empty);
                sceneParamsEmptyText = empty;
                sceneParamsText = "Сцена не настроена";
                selectedDiagonal = null;
                void OpenSetup()
                {
                    SceneSetupRequested?.Invoke(); // кивок: та же полная настройка, что пункт меню (S116)
                }

                SetBand(false, new BandItem("Настроить сцену", CommandKind.Press, Targets.SceneSetupRequested));
                sceneParamsSaveButton = null;
                // вопроса с запасным действием нет: кивок «Настроить сцену», покачивание, как
                // прежде, выходит в меню (S121, T110b); строка состояния зовёт ответить кивком
                HeadAnswer = (OpenSetup, null);
                SetStatusLine(SceneParamsEmptyHint);
                return;
            }

            var rows = SceneParamRows();
            var content = SceneParamsTableContent.Build(rows, sceneParamsFontPx, SensorHeightRowName);
            sceneParamsText = content.Text;
            sceneParamsTable.Children.Add(content.Left);
            sceneParamsTable.Children.Add(content.Right);
            sensorHeightValueText = content.SensorValue;
            sensorHeightMarkText = content.SensorMark;
            FitSceneParamsFonts(); // колонки по самому длинному тексту блока, шрифт по ширине (T109t5b)

            BuildSceneParamsBand();
        }
        /// <summary>Имя строки высоты сенсора в таблице (S133); границы ступеней — в
        /// SceneParamStepMath (T111f8sl22).</summary>
        private const string SensorHeightRowName = "Высота сенсора от пола";

        /// <summary>Выбранная ступень высоты сенсора, м (S133); null — не выбрана или «по сенсору».</summary>
        private double? selectedSensorHeight;

        /// <summary>Выбрана ступень «по сенсору» (S133): внесённая высота снимается.</summary>
        private bool selectedHeightBySensor;

        /// <summary>Полоса показывает ступени высоты сенсора, а не диагонали (S133).</summary>
        private bool sceneParamsHeightBand;

        /// <summary>Есть ли сцена (T111f4c): данные читателя шага «Параметров сцены»
        /// (NoScene против Diagonal/Height) и условия PreGameGuards.SceneParamsNoScene
        /// (строки входа на экран и шага NoScene).</summary>
        internal bool HasScene => SceneKnown;

        /// <summary>Полоса показывает ступени высоты сенсора (T111f4c): данные читателя
        /// шага «Параметров сцены» (Height против Diagonal).</summary>
        internal bool HeightBandOpen => sceneParamsHeightBand;

        /// <summary>Измеренная сенсором высота пола под камерой, м (S133); NaN — неизвестна.
        /// Пишет окно при калибровке ритуалом и при сохранении параметров.</summary>
        private double measuredSensorHeightM = double.NaN;

        /// <summary>Подписи кнопок режима высоты сенсора (S133) — для проверок регрессии.</summary>
        private readonly List<string> heightButtonTitles = new List<string>();

        /// <summary>Ячейка значения и пометки строки высоты сенсора (S133): выбор ступеней
        /// переписывает их текст до сохранения.</summary>
        private TextBlock? sensorHeightValueText;

        private TextBlock? sensorHeightMarkText;

        /// <summary>Полоса «Параметров сцены» (S117, T109t1; S133): режим диагонали — ступени
        /// «43», «50», «55», «65», «Высота сенсора ›» и «Сохранить»; режим высоты — «− 1 см»,
        /// «+ 1 см», «по сенсору», «‹ Диагональ» и «Сохранить». Полоса вмещает максимум шесть
        /// кнопок (StripMath.Slots), поэтому ступени высоты по сантиметру идут в отдельном
        /// режиме той же полосы; выбор пишется только кнопкой «Сохранить».</summary>
        private void BuildSceneParamsBand()
        {
            diagonalButtons.Clear();
            diagonalButtonTitles.Clear();
            heightButtonTitles.Clear();
            sceneParamsSaveButton = null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var (items, heightTitles) = SceneParamsBandItems.Build(sceneParamsHeightBand, DiagonalSteps);
            heightButtonTitles.AddRange(heightTitles);
            SetBand(false, items.ToArray());
            if (!sceneParamsHeightBand)
            {
                // подписи ступеней диагонали в порядке колонок — после постройки полосы (S117, T109t1)
                foreach (var step in DiagonalSteps)
                {
                    var button = FindBandButton(step.ToString("0", inv));
                    if (button != null)
                    {
                        diagonalButtons.Add(button);
                        diagonalButtonTitles.Add(step.ToString("0", inv));
                    }
                }
            }

            sceneParamsSaveButton = FindBandButton("Сохранить");
            if (sceneParamsHeightBand)
            {
                ApplyHeightHighlight();
            }
            else
            {
                // подсветка: выбранная ступень, иначе ступень текущей диагонали; не совпала ни одна —
                // подсвеченных нет (S117, T109t1)
                var highlightStep = selectedDiagonal ?? StepOfDiagonal(sceneData.DiagonalIn);
                ApplyDiagonalHighlight(highlightStep == null
                    ? null
                    : highlightStep.Value.ToString("0", inv));
            }
        }
        /// <summary>Ступень высоты сенсора по сантиметру (S133): от выбранного, иначе от внесённой,
        /// иначе от измеренной по ближайшему сантиметру, иначе 1,00 м; границы 0,80-2,00 м. Выбор
        /// пишется только кнопкой «Сохранить».</summary>
        private void StepSensorHeight(int centimetres)
        {
            selectedHeightBySensor = false;
            selectedSensorHeight = SceneParamStepMath.NextSensorHeight(
                selectedSensorHeight, sceneData.SensorHeightManualM, sceneData.Floor?.SensorHeightM,
                centimetres);
            RenderSensorHeightRow();
        }
        /// <summary>Измеренная сенсором высота пола под камерой, м (S133): пишет окно
        /// (MainWindow.SceneCheck.cs) при калибровке ритуалом и при сохранении параметров;
        /// неизвестна — NaN.</summary>
        public void SetMeasuredSensorHeight(double measuredM)
        {
            measuredSensorHeightM = measuredM;
        }
        /// <summary>Подсветка ступени «по сенсору» (S133): горит, когда выбрана она или когда
        /// внесённой высоты нет и ничего не выбрано; кнопки «± 1 см» состояния не показывают.
        /// Условие даёт SensorHeightRowTexts (T111f8sl28).</summary>
        private void ApplyHeightHighlight()
        {
            var bySensor = FindBandButton("по сенсору");
            if (bySensor != null)
            {
                TargetButtons.MarkTargetSelected(bySensor, SensorHeightRowTexts.BySensorHighlighted(
                    selectedHeightBySensor, selectedSensorHeight, sceneData.SensorHeightManualM));
            }
        }
        /// <summary>Строка высоты сенсора переписывается выбором ступеней до сохранения (S133):
        /// выбранное значение с измеренным «рядом» и пометкой «внесено руками»; «по сенсору» —
        /// измеренная величина и пометка «измерено». Тексты даёт SensorHeightRowTexts
        /// (T111f8sl28).</summary>
        private void RenderSensorHeightRow()
        {
            if (sensorHeightValueText == null || sensorHeightMarkText == null)
            {
                return;
            }

            var (value, mark) = SensorHeightRowTexts.RowTexts(selectedSensorHeight, selectedHeightBySensor,
                measuredSensorHeightM, sceneData.Floor?.SensorHeightM);
            if (value != null)
            {
                sensorHeightValueText.Text = value;
            }

            if (mark != null)
            {
                sensorHeightMarkText.Text = mark;
            }
        }
        /// <summary>Есть ли у сцены хоть одно измеренное или внесённое значение (S117, T109t1):
        /// пустое состояние хранилища таблицы не имеет; признак даёт SceneParamsKnown
        /// (T111f8sl28).</summary>
        private bool SceneKnown => SceneParamsKnown.HasData(sceneData);
        /// <summary>Ступень диагонали, совпадающая с внесённой (S117, T109t1); не совпала — null.</summary>
        private static double? StepOfDiagonal(double diagonalIn)
        {
            return SceneParamStepMath.DiagonalStepOf(diagonalIn, DiagonalSteps);
        }
        /// <summary>Подсветка ступени диагонали по подписи; чужие гасятся.</summary>
        private void ApplyDiagonalHighlight(string? title)
        {
            selectedDiagonalButtonTitle = title;
            for (var i = 0; i < diagonalButtons.Count; i++)
            {
                TargetButtons.MarkTargetSelected(diagonalButtons[i], diagonalButtonTitles[i] == title);
            }
        }
        /// <summary>Выбор ступени диагонали «Параметров сцены» (S117, T109t1): прежнее действие
        /// кнопки ступени, теперь его зовёт действие таблицы по цели
        /// SceneParams.DiagonalStep:&lt;ступень&gt; (T111f5d2g); кнопка ступени сама его больше
        /// не выполняет. Выбор пишется только кнопкой «Сохранить».</summary>
        internal void SelectDiagonalStep(double step)
        {
            selectedDiagonal = step;
            ApplyDiagonalHighlight(step.ToString("0", System.Globalization.CultureInfo.InvariantCulture));
        }
        /// <summary>Открытие полосы высоты сенсора (S133): тело бывшей локальной функции
        /// кнопки «Высота сенсора ›»; зовётся действием таблицы по цели SceneParams.Height
        /// (T111f5d2g).</summary>
        internal void OpenHeightBand()
        {
            sceneParamsHeightBand = true;
            BuildSceneParamsBand();
        }
        /// <summary>Кнопка «− 1 см» полосы высоты (S133): тело бывшей локальной функции
        /// Decrease; зовётся действием таблицы по цели SceneParams.HeightDown (T111f5d2ze).</summary>
        internal void StepSensorHeightDown()
        {
            StepSensorHeight(-1);
        }
        /// <summary>Кнопка «+ 1 см» полосы высоты (S133): тело бывшей локальной функции
        /// Increase; зовётся действием таблицы по цели SceneParams.HeightUp (T111f5d2ze).</summary>
        internal void StepSensorHeightUp()
        {
            StepSensorHeight(1);
        }
        /// <summary>Кнопка «по сенсору» полосы высоты (S133): тело бывшей локальной функции
        /// BySensor; зовётся действием таблицы по цели SceneParams.HeightBySensor (T111f5d2ze).</summary>
        internal void SelectHeightBySensor()
        {
            selectedSensorHeight = null;
            selectedHeightBySensor = true;
            RenderSensorHeightRow();
            ApplyHeightHighlight();
        }
        /// <summary>Кнопка «‹ Диагональ» полосы высоты (S133): тело бывшей локальной функции
        /// BackToDiagonal; зовётся действием таблицы по цели SceneParams.DiagonalMode (T111f5d2ze).</summary>
        internal void ShowDiagonalBand()
        {
            sceneParamsHeightBand = false;
            BuildSceneParamsBand();
        }
        /// <summary>Выбрана ли ступень (диагональ или высота, S117, S133): прежнее условие
        /// кнопки «Сохранить», теперь его читает узел окна перед действием таблицы:
        /// без выбора сохранять нечего (T111f5d2g).</summary>
        internal bool HasSceneParamsChoice => selectedDiagonal != null
            || selectedSensorHeight != null || selectedHeightBySensor;
        /// <summary>Строки таблицы параметров (S117): диагональ внесена, остальные величины
        /// измерены игрой; чего нет — прочерк.</summary>
        private List<(string Name, string Value, string Mark)> SceneParamRows()
        {
            return SceneParamRowTexts.Build(sceneData, measuredSensorHeightM, SensorHeightRowName);
        }
        /// <summary>Точка в метрах для таблицы параметров: «(0.00; 0.95; 0.00) м».</summary>
        private static string PointM(DanceLab.Core.Scene.Vec3 point)
        {
            return SceneParamRowTexts.PointM(point);
        }
        /// <summary>Ширина блока таблицы параметров (T109t5b; рамка T110y3b): два слота ряда
        /// содержания StripMath.Row(5, W, H, false) и зазор между ними; площадь не разметлена —
        /// NaN.</summary>
        private double SceneParamsBlockWidth()
        {
            return SceneParamsFontFit.BlockWidth(root.ActualWidth, root.ActualHeight);
        }
        /// <summary>Шрифт блоков таблицы по ширине (S140, T109t5b): базовый 0,023 высоты
        /// площади; если сумма ширин колонок блока не входит в две колонки ряда, шрифт блока
        /// уменьшается, но не ниже 0,02 высоты площади, а тексты не обрезаются. Ширину блока
        /// даёт Measure без ограничения по ширине; вызывается при постройке таблицы и при
        /// смене размера площади.</summary>
        private void FitSceneParamsFonts()
        {
            var available = SceneParamsBlockWidth();
            if (double.IsNaN(available))
            {
                return; // площадь ещё не разметлена
            }

            SceneParamsFontFit.Fit(sceneParamsTable, sceneParamsFontPx, available,
                0.02 * root.ActualHeight, ApplyTableFonts);
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Таблица «Параметров сцены» (specs/player/trial-scene.md, S117, T109t1):
        /// в ряду 1 двумя блоками по семь строк (T109t4), целей жеста в таблице нет.</summary>
        private readonly Grid sceneParamsTable = new Grid { Visibility = Visibility.Collapsed };
        /// <summary>Сцена из последнего SetScene (S110, T109t1): значения таблицы; её ведёт окно.</summary>
        private SceneSettings sceneData = SceneSettings.Empty;
        /// <summary>Кнопки ступеней диагонали показанного экрана; перестраивает RebuildSceneParams.</summary>
        private readonly List<Button> diagonalButtons = new List<Button>();
        /// <summary>Подписи ступеней диагонали показанного экрана («43», «50», …) — для проверок регрессии.</summary>
        private readonly List<string> diagonalButtonTitles = new List<string>();
        /// <summary>Подпись подсвеченной ступени из последнего RebuildSceneParams; нет — null.</summary>
        private string? selectedDiagonalButtonTitle;
        /// <summary>Выбранная ступень диагонали в дюймах; до выбора — null: «Сохранить» ничего не пишет.</summary>
        private double? selectedDiagonal;
        /// <summary>Кнопка «Сохранить» ряда 2 (S117, T109t1); экрана нет — null.</summary>
        private Button? sceneParamsSaveButton;
        /// <summary>Текст таблицы «Параметров сцены» из последнего RebuildSceneParams — для
        /// проверок регрессии; сцены нет — «Сцена не настроена».</summary>
        private string sceneParamsText = string.Empty;
        /// <summary>Шрифт таблицы «Параметров сцены» (T109t4): 0,023 высоты площади.</summary>
        private double sceneParamsFontPx = 14.0;
    }
}
