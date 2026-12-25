// ReplayDebugText — строка отладки игры по записи (T111f8sl5): «запись: <файл> · <с> с из <дл> ·
// людей в кадре: N». Изолированная часть логики MainWindow.Capture.cs (формат статусной строки
// в UpdateReplayDebug, T111b), перенесена слово в слово; окно считает секунду записи и людей
// и зовёт Format, троттлинг 4 раза в секунду остаётся в окне.
using System.Globalization;

namespace DanceLab.Player
{
    /// <summary>Строка отладки игры по записи (T111b): единый формат статусной строки (T111f8sl5).</summary>
    internal static class ReplayDebugText
    {
        /// <summary>«запись: &lt;имя файла&gt; · &lt;секунда&gt; с из &lt;длительность&gt; · людей в кадре: N»;
        /// числа в инвариантной культуре с одним знаком после точки.</summary>
        public static string Format(string replayFile, double sec, double duration, int people)
        {
            var inv = CultureInfo.InvariantCulture;
            return "запись: " + replayFile
                + " · " + sec.ToString("0.0", inv) + " с из " + duration.ToString("0.0", inv)
                + " · людей в кадре: " + people.ToString(inv);
        }
    }
}
