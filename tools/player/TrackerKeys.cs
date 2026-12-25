// TrackerKeys — выбор сенсора по параметру --tracker (T111f8sl5). Изолированная часть логики
// MainWindow.Capture.cs (IndexOfTracker), тело перенесено слово в слово; MainWindow.IndexOfTracker
// остаётся форвардером (его зовёт MainWindow.cs, настройка trackerBox).
namespace DanceLab.Player
{
    /// <summary>Значения параметра --tracker: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
    internal static class TrackerKeys
    {
        public static int IndexOf(string name) => name == "nuitrack-native" ? 1 : name == "nuitrack" || name == "nuitrack-ai" ? 2 : 0;
    }
}
