// ViewCameraLabels.cs — код положения ракурса: разбор «c0N» в номер и подпись «Ракурс N».
// Вынесено из PreGameChrome.Card.cs (T111f8sl6, specs/player/trial-pre-game.md): код перенесён
// слово в слово; класс PreGameChrome зовёт его через обёртки с прежними сигнатурами.

namespace PlayerTrial
{
    /// <summary>
    /// Положение ракурса карточки записи: номер из кода «c0N» и подпись «Ракурс 5»/«Ракурс c05»
    /// (specs/player/trial-labels.md, раздел 1). Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl6).
    /// </summary>
    internal static class ViewCameraLabels
    {
        /// <summary>Номер положения из кода «c0N»; чужой код — 1 «актёр лицом в камеру» (S146, T109lc).</summary>
        internal static int ViewCameraNumber(string? camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                && number >= 1 && number <= 9 ? number : 1;
        }
        /// <summary>Подпись положения (specs/player/trial-labels.md, раздел 1): «Ракурс 5» в игре
        /// (число без ведущего нуля, как GameChrome.SetCamera), «Ракурс c05» в отладке.</summary>
        internal static string ViewLabelText(string camera, bool gameForm)
        {
            return "Ракурс " + (gameForm && int.TryParse(camera.TrimStart('c'), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                ? number.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : camera);
        }
    }
}
