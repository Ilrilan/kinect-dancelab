// SceneSetupMarks.cs — метки точек шага показов полной настройки: подсвеченная точка,
// кольцо удержания, кружки калибровки и метрики игровой площади.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8pgs2, specs/player/trial-architecture.md):
// тела перенесены слово в слово; состояние группы живёт в типе, элементы класса и
// игровая площадь приходят параметрами конструктора.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Метки точек шага показов полной настройки (S112, T110s2; T110ae2): номер подсвеченной
    /// точки с долями игровой площади, доля заполнения кольца, пересчёт кружков, кольца и
    /// метрик от размера площади. Вынесено из PreGameChrome.SceneSetup.cs (T111f8pgs2):
    /// поведение прежнее, состояние группы живёт в типе, элементы класса подаёт PreGameChrome.
    /// </summary>
    internal sealed class SceneSetupMarks
    {
        private readonly Ellipse[] sceneSetupDots;
        private readonly Ellipse sceneSetupRingTrack;
        private readonly Path sceneSetupRing;
        private readonly Canvas sceneSetupPointsLayer;
        /// <summary>Доли точек калибровки игровой площади (S112, T110s2) —
        /// PreGameChrome.SceneSetupTargetFractions, подаётся при создании.</summary>
        private readonly (double U, double V)[] targetFractions;
        private readonly RootGrid root;
        private readonly Canvas sceneSetupView;
        private readonly Border sceneSetupFrame;
        private readonly StackPanel sceneSetupTexts;
        private readonly TextBlock sceneSetupHint;
        private readonly TextBlock sceneSetupCounter;
        private readonly TextBlock sceneSetupPassLine;
        private readonly TextBlock sceneSetupPointLine;
        private readonly TextBlock sceneSetupResult;
        private readonly TextBlock sceneSetupPlaceTitle;
        private readonly TextBlock sceneSetupPlaceRemaining;
        private readonly TextBlock[] sceneSetupLowInstructionLines;
        private readonly StackPanel sceneSetupTopStrip;
        /// <summary>Номер подсвеченной точки шага показов из последнего SetSceneSetupPoint, 0..4 (S112, T110s2).</summary>
        private int sceneSetupPointIndex;
        /// <summary>Подсвеченная точка шага показов в долях игровой площади (S112, T110s2):
        /// запоминается для пересчёта при смене размера.</summary>
        private double sceneSetupPointU = 0.5;
        private double sceneSetupPointV = 0.5;
        /// <summary>Доля заполнения кольца удержания из последнего SetSceneSetupHold, 0..1 (S112, T110s2).</summary>
        private double sceneSetupRingProgress;
        /// <summary>Доля ширины и высоты игровой площади: кружки точек и полоса текстов
        /// стоят от неё, как курсор жеста (S112, T110s2); ведёт UpdateSceneSetupMetrics.</summary>
        private double sceneSetupAreaWidth;
        private double sceneSetupAreaHeight;

        public SceneSetupMarks(Ellipse[] sceneSetupDots, Ellipse sceneSetupRingTrack, Path sceneSetupRing,
            Canvas sceneSetupPointsLayer, (double U, double V)[] targetFractions, RootGrid root,
            Canvas sceneSetupView, Border sceneSetupFrame, StackPanel sceneSetupTexts,
            TextBlock sceneSetupHint, TextBlock sceneSetupCounter, TextBlock sceneSetupPassLine,
            TextBlock sceneSetupPointLine, TextBlock sceneSetupResult, TextBlock sceneSetupPlaceTitle,
            TextBlock sceneSetupPlaceRemaining, TextBlock[] sceneSetupLowInstructionLines,
            StackPanel sceneSetupTopStrip)
        {
            this.sceneSetupDots = sceneSetupDots;
            this.sceneSetupRingTrack = sceneSetupRingTrack;
            this.sceneSetupRing = sceneSetupRing;
            this.sceneSetupPointsLayer = sceneSetupPointsLayer;
            this.targetFractions = targetFractions;
            this.root = root;
            this.sceneSetupView = sceneSetupView;
            this.sceneSetupFrame = sceneSetupFrame;
            this.sceneSetupTexts = sceneSetupTexts;
            this.sceneSetupHint = sceneSetupHint;
            this.sceneSetupCounter = sceneSetupCounter;
            this.sceneSetupPassLine = sceneSetupPassLine;
            this.sceneSetupPointLine = sceneSetupPointLine;
            this.sceneSetupResult = sceneSetupResult;
            this.sceneSetupPlaceTitle = sceneSetupPlaceTitle;
            this.sceneSetupPlaceRemaining = sceneSetupPlaceRemaining;
            this.sceneSetupLowInstructionLines = sceneSetupLowInstructionLines;
            this.sceneSetupTopStrip = sceneSetupTopStrip;
        }

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки (S112, T110s2):
        /// progress — накопленное удержание к времени удержания из настроек (T110ae2), 0..1.</summary>
        public void SetSceneSetupHold(double progress)
        {
            sceneSetupRingProgress = SceneSetupPointSelection.ClampProgress(progress);
            ApplySceneSetupRing();
        }

        /// <summary>Подсвеченная точка шага показов (S112, T110s2): index 0..4 по порядку
        /// SceneSetupTargetFractions; подсветка кружков и позиция кольца пересчитываются.</summary>
        public void SetSceneSetupPoint(int index)
        {
            var point = SceneSetupPointSelection.Select(targetFractions, index);
            sceneSetupPointIndex = point.Index;
            sceneSetupPointU = point.U;
            sceneSetupPointV = point.V;
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
        }

        /// <summary>Размеры полной настройки от игровой площади (S112, T109t4, T110s2): макет
        /// телевизора высотой 0,20 площади (16:9), колонка текста шириной не меньше 0,34
        /// ширины, зазор между макетом и колонкой не меньше 0,02 ширины; подсказка шага 0,03
        /// высоты полужирным, счётчик и строка прохода 0,023, строка результата 0,026; верхняя
        /// полоса шага показов занимает верхние 0,12 высоты; кружки точек, кольцо и позиция
        /// подсвеченной точки пересчитываются. Пара «макет + колонка» стоит по центру площади
        /// (экран занимает строки 0-5, панель по центру).</summary>
        public void UpdateSceneSetupMetrics()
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
        public void ApplySceneSetupDots()
        {
            SceneSetupPointMarkers.ApplyDots(sceneSetupDots, targetFractions,
                sceneSetupAreaWidth, sceneSetupAreaHeight, sceneSetupPointIndex);
        }

        /// <summary>Подсвеченная точка и кольцо по сохранённым долям (S112, T110s2):
        /// наружный диаметр кольца вдвое больше кружка — 48 пикселей.</summary>
        public void ApplySceneSetupPoint()
        {
            SceneSetupPointMarkers.ApplyPoint(sceneSetupRingTrack, sceneSetupPointU, sceneSetupPointV,
                sceneSetupAreaWidth, sceneSetupAreaHeight);
            ApplySceneSetupRing();
        }

        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность.</summary>
        public void ApplySceneSetupRing()
        {
            SceneSetupPointMarkers.ApplyRing(sceneSetupRing, sceneSetupRingTrack,
                sceneSetupPointsLayer.Visibility == Visibility.Visible,
                sceneSetupPointU, sceneSetupPointV, sceneSetupAreaWidth, sceneSetupAreaHeight,
                sceneSetupRingProgress);
        }
    }
}
