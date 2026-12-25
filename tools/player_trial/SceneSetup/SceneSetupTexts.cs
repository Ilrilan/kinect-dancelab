// SceneSetup/SceneSetupTexts.cs — тексты настройки сцены (T111f8aj, шаг С-2,
// specs/player/trial-architecture.md): тексты перенесены слово в слово из
// Features/SceneSetupFeature.cs и MainWindow.cs. Без окна — чистые функции от места и числа.

using System;
using System.Globalization;

namespace PlayerTrial
{
    /// <summary>Тексты настройки сцены: подсказка шага показов, «Стойте на месте», заголовки
    /// шага места, строки возврата в зону, строка круга и остаток дистанции (S112, S113, S128).</summary>
    internal static class SceneSetupTexts
    {
        // Подсказка шага показов (specs/player/trial-labels.md, «Экраны сцены»; S112, T110s2).
        public const string SceneSetupHintPoints = "Покажите рукой на точку и держите, пока не заполнится кольцо";

        // Строка «Стойте на месте» в зоне шага места (S128, T110af3b).
        public const string SceneSetupPlaceStay = "Стойте на месте";

        // Строки состояния возврата в зону на шаге показов (S128, T110af3b).
        public const string SceneSetupZoneReturnRight = "Вернитесь на шаг вправо";

        public const string SceneSetupZoneReturnCenter = "Вернитесь в центр";

        /// <summary>Тексты шага места (S128, T110af3b): заголовки подсказки, строка «Стойте
        /// на месте» в зоне и строка состояния возврата в зону на шаге показов.</summary>
        public const string SceneSetupPlaceTitleLeft = "Сместитесь на шаг влево";

        public const string SceneSetupPlaceTitleRight = "Сместитесь на шаг вправо";

        public const string SceneSetupPlaceTitleCenter = "Вернитесь в центр";

        public const string SceneSetupZoneReturnLeft = "Вернитесь на шаг влево";

        /// <summary>Подсказки шагов полной настройки (specs/player/trial-labels.md, «Экраны сцены»; S112, T110s2).</summary>
        public const string SceneSetupHintDiagonal = "Выберите диагональ телевизора";

        public const string SceneSetupHintReady =
            "Встаньте на своё место, лицом к телевизору. Показы делаются три раза: отсюда, затем на шаг влево и на шаг вправо.";

        public const string SceneSetupHintRetry = "Не получилось, покажите на точки ещё раз";

        /// <summary>Имя места круга для строк и журнала (T110af3b): центр, лево, право.</summary>
        public static string PlaceName(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => "лево",
                SceneSetupPlace.Right => "право",
                _ => "центр",
            };
        }

        /// <summary>Строка круга над точками (S113, T110af3b): «Круг 1 из 2 · центр».</summary>
        public static string PassLine(int round, int maxRounds, SceneSetupPlace place)
        {
            return "Круг " + round.ToString(CultureInfo.InvariantCulture)
                + " из " + maxRounds.ToString(CultureInfo.InvariantCulture)
                + " · " + PlaceName(place);
        }

        /// <summary>Заголовок шага места (S128, T110af3b).</summary>
        public static string PlaceTitle(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => SceneSetupPlaceTitleLeft,
                SceneSetupPlace.Right => SceneSetupPlaceTitleRight,
                _ => SceneSetupPlaceTitleCenter,
            };
        }

        /// <summary>Строка состояния возврата в зону на шаге показов (S128, T110af3b).</summary>
        public static string ZoneReturnText(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => SceneSetupZoneReturnLeft,
                SceneSetupPlace.Right => SceneSetupZoneReturnRight,
                _ => SceneSetupZoneReturnCenter,
            };
        }

        /// <summary>Вторая строка шага места (S128, T110af3b): «Осталось N см», N округлён
        /// вверх до пяти сантиметров.</summary>
        public static string PlaceRemainingText(double remainingM)
        {
            var cm = Math.Ceiling((remainingM * 100.0) / 5.0) * 5.0;
            return "Осталось " + cm.ToString("0", CultureInfo.InvariantCulture) + " см";
        }
    }
}
