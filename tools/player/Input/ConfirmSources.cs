// T111f8o (T111f8, specs/player/architecture.md): суффикс источника нажатия для
// строки activate (S154, T110ah2b) — перенос из окна (MainWindow.Input.ConfirmSourceSuffix)
// слово в слово: текст строки журнала, не правило ядра.

namespace DanceLab.Player
{
    /// <summary>Суффикс источника нажатия для строки activate (S154, T110ah2b):
    /// «side-arm» → « [вторая рука в сторону]», «foot» → « [нога]», «hold» →
    /// « [удержание]»; «nod», пусто и прочее — без суффикса. Отдельный класс —
    /// безоконная проверка текста (NoButtonTests).</summary>
    internal static class ConfirmSources
    {
        public static string Suffix(string source)
        {
            return source switch
            {
                "side-arm" => " [вторая рука в сторону]",
                "foot" => " [нога]",
                "hold" => " [удержание]",
                _ => string.Empty,
            };
        }
    }
}
