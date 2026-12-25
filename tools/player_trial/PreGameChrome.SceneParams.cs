// PreGameChrome.SceneParams.cs — сцена: параметры сцены (таблица величин), быстрая проверка знания диагонали.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneParams» в partial-класс, без изменения кода.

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
        /// слота. Зовут RebuildSceneCheck, RebuildSceneParams и UpdateGridMetrics.</summary>
        private void ApplySceneFieldColumns(Grid grid, int firstLeft)
        {
            var width = root.ActualWidth;
            var height = LayoutHeight;
            if (width <= 0 || height <= 0)
            {
                return; // площадь ещё не размечена
            }

            var slots = StripMath.Row(5, width, height, false);
            grid.RowDefinitions.Clear(); // прежние ряды сетки не должны дробить поле
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Clear();
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[firstLeft - 1].Right - slots[0].X), // левые слоты с зазорами
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[3].X - slots[firstLeft - 1].Right), // зазор между блоками
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[4].Right - slots[3].X), // правый блок: два слота и зазор
            });
            grid.Margin = new Thickness(slots[0].X, 0, width - slots[4].Right, 0);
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
            var textParts = new List<string>();
            foreach (var row in rows)
            {
                textParts.Add(row.Name + " " + row.Value + " " + row.Mark);
            }

            sceneParamsText = string.Join(" | ", textParts);
            var left = new (string Name, string Value, string Mark)[7];
            rows.CopyTo(0, left, 0, left.Length);
            var leftBlock = BuildSceneParamsBlock(left);
            Grid.SetColumn(leftBlock, 0); // левый край первого слота (T110y3b)
            sceneParamsTable.Children.Add(leftBlock);
            var right = new (string Name, string Value, string Mark)[rows.Count - 7];
            rows.CopyTo(7, right, 0, right.Length);
            var rightBlock = BuildSceneParamsBlock(right);
            Grid.SetColumn(rightBlock, 2); // левый край четвёртого слота (T110y3b)
            sceneParamsTable.Children.Add(rightBlock);
            FitSceneParamsFonts(); // колонки по самому длинному тексту блока, шрифт по ширине (T109t5b)

            BuildSceneParamsBand();
        }
        /// <summary>Границы ступеней высоты сенсора (S133): 0,80-2,00 м, шаг 1 см.</summary>
        private const double SensorHeightMinM = 0.80;

        private const double SensorHeightMaxM = 2.00;

        /// <summary>Имя строки высоты сенсора в таблице (S133).</summary>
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
            var items = new List<BandItem>();
            if (sceneParamsHeightBand)
            {
                // кнопки полосы высоты подают команды таблицы (T111f5d2ze); их тела — методы
                // вида ниже: StepSensorHeightDown, StepSensorHeightUp, SelectHeightBySensor,
                // ShowDiagonalBand
                items.Add(new BandItem("− 1 см", CommandKind.Press, Targets.SceneParamsHeightDown));
                items.Add(new BandItem("+ 1 см", CommandKind.Press, Targets.SceneParamsHeightUp));
                items.Add(new BandItem("по сенсору", CommandKind.Press, Targets.SceneParamsHeightBySensor));
                items.Add(new BandItem("‹ Диагональ", CommandKind.Press, Targets.SceneParamsDiagonalMode));
                heightButtonTitles.AddRange(new[] { "− 1 см", "+ 1 см", "по сенсору", "‹ Диагональ" });
            }
            else
            {
                for (var i = 0; i < DiagonalSteps.Length; i++)
                {
                    var title = DiagonalSteps[i].ToString("0", inv);
                    items.Add(new BandItem(title, CommandKind.Press, Targets.SceneParamsDiagonalStep(title)));
                }

                // «Высота сенсора ›» подаёт команду таблицы; то же тело зовёт действие
                // таблицы (OpenHeightBand, T111f5d2g)
                items.Add(new BandItem("Высота сенсора ›", CommandKind.Press, Targets.SceneParamsHeight));
                heightButtonTitles.Add("Высота сенсора ›");
            }

            items.Add(new BandItem("Сохранить", CommandKind.Press, Targets.SceneParamsSave));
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
            double startM;
            if (selectedSensorHeight is { } chosen)
            {
                startM = chosen;
            }
            else if (sceneData.SensorHeightManualM is { } manual)
            {
                startM = manual;
            }
            else if (sceneData.Floor is { } floor)
            {
                startM = Math.Round(floor.SensorHeightM * 100.0) / 100.0;
            }
            else
            {
                startM = 1.0;
            }

            selectedHeightBySensor = false;
            selectedSensorHeight = Math.Min(SensorHeightMaxM, Math.Max(SensorHeightMinM,
                (Math.Round(startM * 100.0) + centimetres) / 100.0));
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
        /// внесённой высоты нет и ничего не выбрано; кнопки «± 1 см» состояния не показывают.</summary>
        private void ApplyHeightHighlight()
        {
            var bySensor = FindBandButton("по сенсору");
            if (bySensor != null)
            {
                TargetButtons.MarkTargetSelected(bySensor, selectedHeightBySensor
                    || (selectedSensorHeight == null && sceneData.SensorHeightManualM == null));
            }
        }
        /// <summary>Строка высоты сенсора переписывается выбором ступеней до сохранения (S133):
        /// выбранное значение с измеренным «рядом» и пометкой «внесено руками»; «по сенсору» —
        /// измеренная величина и пометка «измерено».</summary>
        private void RenderSensorHeightRow()
        {
            if (sensorHeightValueText == null || sensorHeightMarkText == null)
            {
                return;
            }

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var measuredNote = double.IsNaN(measuredSensorHeightM)
                ? string.Empty
                : " (сенсор " + measuredSensorHeightM.ToString("0.00", inv) + " м)";
            if (selectedSensorHeight is { } selected)
            {
                sensorHeightValueText.Text = selected.ToString("0.00", inv) + " м" + measuredNote;
                sensorHeightMarkText.Text = "внесено руками";
                return;
            }

            if (selectedHeightBySensor)
            {
                sensorHeightValueText.Text = !double.IsNaN(measuredSensorHeightM)
                    ? measuredSensorHeightM.ToString("0.00", inv) + " м"
                    : sceneData.Floor is { } floor
                        ? floor.SensorHeightM.ToString("0.00", inv) + " м"
                        : "—";
                sensorHeightMarkText.Text = "измерено";
            }
        }
        /// <summary>Есть ли у сцены хоть одно измеренное или внесённое значение (S117, T109t1):
        /// пустое состояние хранилища таблицы не имеет.</summary>
        private bool SceneKnown =>
            sceneData.Screen != null
            || sceneData.Floor != null
            || sceneData.SensorHeightManualM != null
            || sceneData.PlayerStart != null
            || !double.IsNaN(sceneData.FacingDeg)
            || !double.IsNaN(sceneData.CheckErrorM)
            || sceneData.CalibratedUtc != null
            || sceneData.CheckedUtc != null;
        /// <summary>Ступень диагонали, совпадающая с внесённой (S117, T109t1); не совпала — null.</summary>
        private static double? StepOfDiagonal(double diagonalIn)
        {
            foreach (var step in DiagonalSteps)
            {
                if (Math.Abs(diagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return null;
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
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var rows = new List<(string Name, string Value, string Mark)>();
            void Add(string name, string value, string mark)
            {
                rows.Add((name, value, mark));
            }

            Add("Диагональ", sceneData.DiagonalIn.ToString("0.#", inv) + "″", "внесено");
            if (sceneData.Screen is { } screen)
            {
                Add("Центр экрана", PointM(screen.Center), "измерено");
                Add("Азимут экрана", screen.YawDeg.ToString("0", inv) + "°", "измерено");
                Add("Наклон экрана", screen.PitchDeg.ToString("0", inv) + "°", "измерено");
                Add("Ширина экрана", screen.WidthM.ToString("0.00", inv) + " м", "измерено");
                Add("Высота экрана", screen.HeightM.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Центр экрана", "—", "—");
                Add("Азимут экрана", "—", "—");
                Add("Наклон экрана", "—", "—");
                Add("Ширина экрана", "—", "—");
                Add("Высота экрана", "—", "—");
            }

            if (sceneData.Floor is { } floor)
            {
                // «Высота сенсора от пола» (S133): внесённая рулеткой величина с измеренной
                // сенсором «рядом» и пометкой «внесено руками»; без внесённой — измеренная
                if (sceneData.SensorHeightManualM is { } manual)
                {
                    Add(SensorHeightRowName, manual.ToString("0.00", inv) + " м"
                        + (double.IsNaN(measuredSensorHeightM)
                            ? string.Empty
                            : " (сенсор " + measuredSensorHeightM.ToString("0.00", inv) + " м)"),
                        "внесено руками");
                }
                else
                {
                    Add(SensorHeightRowName, floor.SensorHeightM.ToString("0.00", inv) + " м", "измерено");
                }

                Add("Наклон сенсора", "тангаж " + floor.PitchDeg.ToString("0", inv) + "°, крен "
                    + floor.RollDeg.ToString("0", inv) + "°", "измерено");
            }
            else if (sceneData.SensorHeightManualM is { } manualWithoutFloor)
            {
                // высота внесена, а пола сенсор не давал: внесённая величина без «рядом» (S133)
                Add(SensorHeightRowName, manualWithoutFloor.ToString("0.00", inv) + " м", "внесено руками");
                Add("Наклон сенсора", "—", "—");
            }
            else
            {
                Add(SensorHeightRowName, "—", "—");
                Add("Наклон сенсора", "—", "—");
            }

            if (sceneData.Screen is { } setupScreen && sceneData.PlayerStart is { } ritualPoint)
            {
                // расстояние от игрока до экрана из точки ритуала (S117, T109t2): перпендикуляр
                // из точки игрока на плоскость экрана; нормаль считается как в ScreenPlane
                var yaw = setupScreen.YawDeg * Math.PI / 180.0;
                var pitch = setupScreen.PitchDeg * Math.PI / 180.0;
                var axisU = new DanceLab.Core.Scene.Vec3(Math.Cos(yaw), 0.0, -Math.Sin(yaw));
                var axisV = new DanceLab.Core.Scene.Vec3(Math.Sin(yaw) * Math.Sin(pitch), Math.Cos(pitch), Math.Cos(yaw) * Math.Sin(pitch));
                var normal = DanceLab.Core.Scene.Vec3.Cross(axisU, axisV);
                var distance = Math.Abs(DanceLab.Core.Scene.Vec3.Dot(setupScreen.Center - ritualPoint, normal));
                // «Дистанция до экрана»: от игрока до экрана перпендикуляром (S117; сокращено 19.12.2026, T109t5b)
                Add("Дистанция до экрана", distance.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Дистанция до экрана", "—", "—");
            }

            Add("Средняя ошибка проверки", double.IsNaN(sceneData.CheckErrorM)
                ? "—" : (sceneData.CheckErrorM * 100.0).ToString("0.0", inv) + " см",
                double.IsNaN(sceneData.CheckErrorM) ? "—" : "измерено");
            Add("Направление игрока", double.IsNaN(sceneData.FacingDeg)
                ? "—" : sceneData.FacingDeg.ToString("0", inv) + "°",
                double.IsNaN(sceneData.FacingDeg) ? "—" : "измерено");
            Add("Точка игрока", sceneData.PlayerStart is { } start ? PointM(start) : "—",
                sceneData.PlayerStart == null ? "—" : "измерено");
            Add("Дата калибровки", sceneData.CalibratedUtc is { } calibrated
                ? calibrated.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CalibratedUtc == null ? "—" : "измерено");
            Add("Дата проверки", sceneData.CheckedUtc is { } checkedUtc
                ? checkedUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CheckedUtc == null ? "—" : "измерено");
            return rows;
        }
        /// <summary>Точка в метрах для таблицы параметров: «(0.00; 0.95; 0.00) м».</summary>
        private static string PointM(DanceLab.Core.Scene.Vec3 point)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            return "(" + point.X.ToString("0.00", inv) + "; "
                + point.Y.ToString("0.00", inv) + "; "
                + point.Z.ToString("0.00", inv) + ") м";
        }
        /// <summary>Блок таблицы величин (S117, T109t4; колонки S140, T109t5b): по строке на
        /// величину; имя по левому краю, значение по правому краю колонки значений блока,
        /// пометка «измерено»/«внесено» тусклым правее значения; целей жеста в таблице нет.
        /// Колонки имён и значений по самому длинному тексту блока (Auto), пометка занимает
        /// остаток; шрифт подбирает FitSceneParamsFonts.</summary>
        private Grid BuildSceneParamsBlock((string Name, string Value, string Mark)[] rows)
        {
            var table = new Grid
            {
                Margin = new Thickness(0, 8, 0, 4),
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false, // таблица текстовая: целей жеста и нажатий в ней нет
            };
            // имя и значение по самому длинному тексту блока, пометка занимает остаток
            // (S140, T109t5b: доли 1,5 : 0,75 : 0,55 резали значения слева)
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < rows.Length; i++)
            {
                table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var name = GameStyle.MakeText(rows[i].Name, sceneParamsFontPx, GameStyle.Solid(GameStyle.DimColor));
                name.Margin = new Thickness(0, 1, 8, 1);
                name.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(name, i);
                Grid.SetColumn(name, 0);
                table.Children.Add(name);
                var value = GameStyle.MakeText(rows[i].Value, sceneParamsFontPx, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                value.Margin = new Thickness(0, 1, 8, 1);
                value.HorizontalAlignment = HorizontalAlignment.Right; // правый край колонки значений блока
                value.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(value, i);
                Grid.SetColumn(value, 1);
                table.Children.Add(value);
                var mark = GameStyle.MakeText(rows[i].Mark, sceneParamsFontPx, GameStyle.Solid(GameStyle.DimColor));
                mark.Margin = new Thickness(0, 1, 0, 1);
                mark.HorizontalAlignment = HorizontalAlignment.Left; // правее значения
                mark.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(mark, i);
                Grid.SetColumn(mark, 2);
                table.Children.Add(mark);
                if (rows[i].Name == SensorHeightRowName)
                {
                    // выбор ступеней высоты (S133) переписывает тексты этой строки до сохранения
                    sensorHeightValueText = value;
                    sensorHeightMarkText = mark;
                }
            }

            return table;
        }
        /// <summary>Ширина блока таблицы параметров (T109t5b; рамка T110y3b): два слота ряда
        /// содержания StripMath.Row(5, W, H, false) и зазор между ними; площадь не разметлена —
        /// NaN.</summary>
        private double SceneParamsBlockWidth()
        {
            var height = root.ActualHeight;
            var width = root.ActualWidth;
            if (height <= 0 || width <= 0)
            {
                return double.NaN;
            }

            var slots = StripMath.Row(5, width, height, false);
            return slots[1].Right - slots[0].X;
        }
        /// <summary>Шрифт блоков таблицы по ширине (S140, T109t5b): базовый 0,023 высоты
        /// площади; если сумма ширин колонок блока не входит в две колонки ряда, шрифт блока
        /// уменьшается, но не ниже 0,02 высоты площади, а тексты не обрезаются. Ширину блока
        /// даёт Measure без ограничения по ширине; вызывается при постройке таблицы и при
        /// смене размера площади.</summary>
        private void FitSceneParamsFonts()
        {
            var height = root.ActualHeight;
            var available = SceneParamsBlockWidth();
            if (double.IsNaN(available))
            {
                return; // площадь ещё не разметлена
            }

            var minFont = 0.02 * height;
            foreach (var child in sceneParamsTable.Children)
            {
                if (child is not Grid block)
                {
                    continue;
                }

                var font = sceneParamsFontPx;
                ApplyTableFonts(block, font); // базовый 0,023 высоты площади
                block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                for (var guard = 0; guard < 8 && font > minFont
                        && block.DesiredSize.Width > available + 0.5; guard++)
                {
                    // ширина текста линейна по шрифту; шаг не меньше 0,25, чтобы цикл не застрял
                    var next = Math.Max(minFont, font * available / Math.Max(block.DesiredSize.Width, 1.0));
                    font = Math.Max(next, font - 0.25);
                    ApplyTableFonts(block, font);
                    block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                }
            }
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
