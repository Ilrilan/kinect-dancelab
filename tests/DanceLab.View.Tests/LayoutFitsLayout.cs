using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    internal sealed class LayoutFitsTargetInfo
    {
        public FrameworkElement Element = null!;

        /// <summary>Имя цели для сообщений: текст кнопки или тип элемента; снимается
        /// внутри STA-потока, без окна элементы с другого потока читать нельзя.</summary>
        public string Name = string.Empty;

        /// <summary>Колонка ряда, в которой стоит цель (Grid.GetColumn); снимается
        /// внутри STA-потока, как и Name.</summary>
        public int Column;
        public int Row;
        public Zone Bound;
        public Zone Zone;
    }

    internal sealed class LayoutFitsLayout
    {
        public PreGameChrome Chrome = null!;
        public Grid ChromeRoot = null!;

        /// <summary>Ширина игровой площади, в которой строился экран (T109lf: при узком
        /// окне 990 площадь тоже 990; ширина площади всегда равна ширине окна).</summary>
        public double Width;

        /// <summary>Высота игровой площади (T109lf): у окна 1320 на 780 равна 780,
        /// у узкого окна 990 на 780 равна 600.</summary>
        public double Height;
        public List<LayoutFitsTargetInfo> Targets = new List<LayoutFitsTargetInfo>();
        public List<Zone> FieldZones = new List<Zone>();

        /// <summary>Число целей полосы (Tag «band-target», T110y1); у экранов прежней
        /// рамки — 0.</summary>
        public int StripCount;

        /// <summary>Зоны полосы по BuildStrip (T110y1).</summary>
        public List<Zone> StripZones = new List<Zone>();

        /// <summary>Число кнопок положений на «Ракурсе» (chrome.CameraButtonCount,
        /// снимается внутри STA-потока).</summary>
        public int CameraButtonCount;

        /// <summary>Заголовок экрана в шапке (chrome.HeaderText, снимается внутри
        /// STA-потока: TextBlock чужого потока читать нельзя).</summary>
        public string HeaderText = string.Empty;

        /// <summary>Счёт времени шага «Остановка танца» (T109ze): текст и видимость,
        /// сняты внутри STA-потока (свойства TextBlock чужого потока).</summary>
        public string TutorialHoldText = string.Empty;
        public Visibility TutorialHoldVisibility;

        /// <summary>Видимость учебной кнопки «Нажмите жестом» на показанном шаге
        /// (T109ze), снята внутри STA-потока.</summary>
        public Visibility TutorialPracticeVisibility;

        /// <summary>Есть ли видимое поле имени (TextBox) в строке состояния («Изменить»,
        /// S147; снимается внутри STA-потока).</summary>
        public bool NameFieldFound { get; set; }

        // --- Экраны сцены в сетке (S112-S118, T109t4): значения снимаются внутри STA-потока. ---

        /// <summary>Прямоугольник макета быстрой проверки в координатах площади.</summary>
        public Rect SceneCheckMock;

        /// <summary>Прямоугольник кнопки «Позже» быстрой проверки.</summary>
        public Rect SceneCheckLater;

        /// <summary>Шрифт подсказки проверки «Покажите рукой на точки и держите, пока не
        /// заполнится кольцо» (0,03 H); текста нет — −1.</summary>
        public double SceneCheckHintFontSize;

        /// <summary>Шрифт счётчика быстрой проверки (0,023 H); текста нет — −1.</summary>
        public double SceneCheckCounterFontSize;

        /// <summary>Шрифт результата быстрой проверки; текста нет — −1 (T110s3).</summary>
        public double SceneCheckResultFontSize;

        /// <summary>Шрифт «Сцена не настроена» на параметрах сцены (0,028 H); текста нет — −1.</summary>
        public double SceneParamsEmptyFontSize;

        /// <summary>Прямоугольник «Сцена не настроена» (центр ряда 1).</summary>
        public Rect SceneParamsEmptyRect;

        /// <summary>Прямоугольник имени первой строки левого блока («Диагональ»).</summary>
        public Rect SceneParamsFirstName;

        /// <summary>Прямоугольник имени первой строки правого блока («Наклон сенсора»).</summary>
        public Rect SceneParamsRightFirstName;

        /// <summary>Прямоугольник значения-образца («65″») — правый край колонки значений.</summary>
        public Rect SceneParamsValueSample;

        /// <summary>Шрифт значения-образца таблицы параметров (0,023-0,028 H); текста нет — −1.</summary>
        public double SceneParamsValueFontSize;

        /// <summary>Базовый шрифт таблицы параметров из константы окна (0,028 H,
        /// ux-scene 2, T112z-e3-b-b) до подбора по ширине.</summary>
        public double SceneParamsBaseFontSize;

        /// <summary>Цвет значения-образца таблицы параметров (ux-scene 2, T112z-e3-b-b):
        /// яркое значение — GameStyle.TextColor, не тусклое DimColor.</summary>
        public Color SceneParamsValueColor;

        /// <summary>Прямоугольник пометки-образца («внесено») — правее значения.</summary>
        public Rect SceneParamsMarkSample;

        /// <summary>Тексты блоков таблицы параметров (S140, T109t5b): текст, желаемая
        /// ширина без ограничения по ширине (поля WPF исключены), фактическая ширина
        /// текста и шрифт; снимаются внутри STA.</summary>
        public List<(string Text, double DesiredWidth, double ActualWidth, double FontSize)> SceneParamsTexts = new();

        /// <summary>Подписи 3D сцены вне линий рисунка и не пересекаются между собой
        /// на виде по умолчанию (S118, T109t5b, T109t5c): AxonLabelsClearOfDrawing.</summary>
        public bool Scene3dLabelsClear;

        /// <summary>Прямоугольник макета полной настройки.</summary>
        public Rect SceneSetupMock;

        /// <summary>Прямоугольник колонки текста полной настройки.</summary>
        public Rect SceneSetupText;

        /// <summary>Шрифты подсказки/счётчика/результата полной настройки (0,03/0,023/0,026 H);
        /// текста нет — −1.</summary>
        public double SceneSetupHintFontSize;

        public double SceneSetupCounterFontSize;

        public double SceneSetupResultFontSize;

        /// <summary>Размер холста 3D сцены.</summary>
        public Size Scene3dCanvasSize;

        /// <summary>Габарит фигур аксонометрии (AxonDrawBounds); фигур нет — Rect.Empty.</summary>
        public Rect Scene3dBounds;

        /// <summary>Размер шрифта подсказки вращения холста 3D сцены (0,02 H).</summary>
        public double Scene3dHintFontSize;

        /// <summary>Размер шрифта подписей рисунка 3D сцены «Телевизор N″» и «Сенсор» (0,02 H).</summary>
        public double Scene3dLabelFontSize;

        /// <summary>Шрифт направления положения экрана «Ракурс» (0,025 H, T109t5); текста
        /// нет (экран не ракурс) — −1.</summary>
        public double CameraDirectionFontSize;

        /// <summary>Шрифт заголовка блока входа (0,04 H, T109t5); текста нет — −1.</summary>
        public double LoginHeadingFontSize;

        /// <summary>Шрифт подсказки блока входа (0,028 H, T109t5); текста нет — −1.</summary>
        public double LoginNoteFontSize;

        /// <summary>Подписи целей основного поля и полосы (для проверки меток «Ракурса»
        /// и полосы новой рамки, S146, T110y2).</summary>
        public List<string> FieldNames
        {
            get { return Targets.Where(t => t.Row == 2 || t.Row == 3 || t.Row == 4).Select(t => t.Name).ToList(); }
        }

        public int TotalCount
        {
            get { return Targets.Count; }
        }

        public int FieldCount
        {
            get { return FieldZones.Count; }
        }

        public int RowCount(int row)
        {
            return Targets.Count(t => t.Row == row);
        }

        public bool FieldFits { get; set; }
        public bool AllFits { get; set; }
        public string Tightest { get; set; } = string.Empty;
        public string TightestField { get; set; } = string.Empty;
        public double[] RowHeights { get; set; } = Array.Empty<double>();
    }
}
