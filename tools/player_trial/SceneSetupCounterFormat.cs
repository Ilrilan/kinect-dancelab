// SceneSetupCounterFormat.cs — формат счётчика точек полной настройки сцены.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8sl30, правило о размерах файлов,
// specs/player/trial-architecture.md): изолированное форматирование текста «N из M»,
// состояние остаётся в PreGameChrome. Имя типа — не SceneSetupCounterText: в
// PreGameChrome есть свойство регрессии с таким именем, имя члена затеняет имя типа.

namespace PlayerTrial
{
    /// <summary>
    /// Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2): текст «N из M»;
    /// shown 0 — пусто. Чистая функция без состояния.
    /// </summary>
    internal static class SceneSetupCounterFormat
    {
        /// <summary>Текст счётчика точек: «N из M» инвариантно; shown 0 — пустая строка (S112, T110s2).</summary>
        public static string Of(int shown, int total)
        {
            return shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
        }
    }
}
