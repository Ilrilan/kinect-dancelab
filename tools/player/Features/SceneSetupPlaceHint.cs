// Features/SceneSetupPlaceHint.cs — подсказка шага места настройки сцены (T111f8sl2):
// заголовок куда сместиться и вторая строка по смещению игрока. Тело переехало из
// SceneSetupFeature (UpdateSceneSetupPlaceHint) слово в слово, обращения к приватным
// членам фичи (place, правило зоны) заменены параметрами и правилом зоны напрямую.
namespace DanceLab.Player
{
    /// <summary>Подсказка шага места (S128, T110af3b): заголовок — куда сместиться;
    /// вторая строка — «Стойте на месте» в зоне, иначе «Осталось N см»; человека нет —
    /// остаётся вся дистанция места.</summary>
    internal static class SceneSetupPlaceHint
    {
        /// <summary>Заголовок и вторая строка шага места по смещению игрока (S128, T110af3b).</summary>
        internal static (string Title, string Line) Lines(SceneSetupPlace place, double? offsetM)
        {
            return (SceneSetupTexts.PlaceTitle(place),
                offsetM is { } o && SceneSetupZoneRule.Enter(place, o)
                    ? SceneSetupTexts.SceneSetupPlaceStay
                    : SceneSetupTexts.PlaceRemainingText(SceneSetupZoneRule.RemainingM(place, offsetM)));
        }
    }
}
