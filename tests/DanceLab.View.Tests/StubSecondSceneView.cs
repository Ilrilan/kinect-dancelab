// StubSecondSceneView.cs — записывающая заглушка вида второго вида (ISecondSceneView,
// T112s-c6b) для безоконных тестов SecondViewController, CarrierEvents и MediaFeature:
// операции показа пишут число записей и последние значения, чтение раскладки задаёт тест;
// элементов WPF нет — StaRunner не нужен. Отдельный файл — правило размеров (ревью T112s-c7).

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
        public int GhostPanelColumnWrites;  // колонка и протяжение панели сцены (T112s-c6e)
        public int LastGhostPanelColumn = -1;
        public int LastGhostPanelColumnSpan = -1;
        public int ShowGhostPanelWrites;    // видимость панели сцены (T112s-c6e)
        public bool? LastShowGhostPanel;
        public int VideoPanelColumnWrites;  // колонка и протяжение панели видео (T112s-c6f)
        public int LastVideoPanelColumn = -1;
        public int LastVideoPanelColumnSpan = -1;
        public int ShowVideoPanelWrites;    // видимость панели видео (T112s-c6f)
        public bool? LastShowVideoPanel;
        public int ShowSecondViewPanelWrites; // видимость панели второго вида (T112s-c6e)
        public bool? LastShowSecondViewPanel;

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

        public void SetGhostPanelColumn(int column, int columnSpan)
        {
            GhostPanelColumnWrites++;
            LastGhostPanelColumn = column;
            LastGhostPanelColumnSpan = columnSpan;
        }

        public void ShowGhostPanel(bool visible) { ShowGhostPanelWrites++; LastShowGhostPanel = visible; } // T112s-c6e

        public void SetVideoPanelColumn(int column, int columnSpan)
        {
            VideoPanelColumnWrites++;
            LastVideoPanelColumn = column;
            LastVideoPanelColumnSpan = columnSpan;
        } // T112s-c6f

        public void ShowVideoPanel(bool visible) { ShowVideoPanelWrites++; LastShowVideoPanel = visible; } // T112s-c6f

        public void ShowSecondViewPanel(bool visible) { ShowSecondViewPanelWrites++; LastShowSecondViewPanel = visible; } // T112s-c6e
    }
}
