// StubSecondSceneView.cs — записывающая заглушка вида второго вида (ISecondSceneView,
// T112s-c6b) для безоконных тестов SecondViewController: операции показа пишут число записей
// и последние значения, чтение раскладки задаёт тест; элементов WPF нет — StaRunner не нужен.
// Отдельный файл — правило размеров (ревью T112s-c7).

using System.Collections.Generic;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    internal sealed class StubSecondSceneView : ISecondSceneView
    {
        // --- записи операций показа ---
        public int GhostVisibleWrites;      // записи SecondGhostVisible (ShowSecondScene)
        public bool? LastGhostVisible;      // последний показ призрака эталона (true — виден)
        public int GhostHeightWrites;
        public double LastGhostHeight = double.NaN;
        public int LabelWrites;
        public string? LastLabelText;       // последняя надпись («Ракурс N»), null — не писалась
        public int SizeWrites;
        public double LastWidth = double.NaN;
        public double LastHeight = double.NaN;

        // --- чтение раскладки: значения задаёт тест ---
        public bool SecondViewVisible { get; set; }
        public bool ViewsVisible { get; set; }
        public bool DuoViewsVisible { get; set; }
        public bool SecondViewInDuoCenter { get; set; }
        public double DuoCenterHeight { get; set; }
        public double GhostAreaWidth { get; set; }
        public double GhostAreaHeight { get; set; }

        /// <summary>Слои второй сцены: заглушки холстов добавляет тест.</summary>
        public readonly List<IGhostCanvasView> LayerList = new List<IGhostCanvasView>();
        public IReadOnlyList<IGhostCanvasView> SecondSceneLayers => LayerList;

        public bool SecondGhostVisible { set { GhostVisibleWrites++; LastGhostVisible = value; } }
        public string SecondViewLabelText { set { LabelWrites++; LastLabelText = value; } }
        public double SecondGhostHeight { set { GhostHeightWrites++; LastGhostHeight = value; } }

        public void SetSecondViewSize(double width, double height)
        {
            SizeWrites++;
            LastWidth = width;
            LastHeight = height;
        }
    }
}
