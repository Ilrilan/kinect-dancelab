// T111f5d2a2: семейство Scene — имена целей нажатия до игры: сцена
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты
// knowledge/status/reports/facts-t111f5d2-raise.md, разделы 1 и 3).
// Правило имени: <Область>.<Кнопка>, первый сегмент начинается приставкой
// семейства Scene. Простая цель — константа; цель с аргументом — функция-строитель
// по образцу PauseCameraPrefix и PauseCamera в Targets.cs: ключ строки для неё
// заканчивается двоеточием, аргумент двоеточия не содержит.

namespace DanceLab.Core.Flow
{
    using System;

    /// <summary>Части класса Targets: семейство Scene (сцена): быстрая проверка,
    /// параметры сцены, полная настройка и «3D сцена» (T111f5d2a2).</summary>
    public static partial class Targets
    {
        /// <summary>«Позже» на быстрой проверке сцены.</summary>
        public const string SceneCheckSkipped = "SceneCheck.Skipped";

        /// <summary>Действие события точки проверки (T111f4, часть e): точка принята,
        /// счётчик растёт, экран обновляется.</summary>
        public const string SceneCheckPointTaken = "SceneCheck.PointTaken";

        /// <summary>Действие события точки на шаге Point3 (T111f4, часть e): итог
        /// «сцена верна», результат пишется в файл сцены.</summary>
        public const string SceneCheckPassed = "SceneCheck.Passed";

        /// <summary>Действие события точки на шаге Point3 (T111f4, часть e): итог
        /// «точность ниже допуска».</summary>
        public const string SceneCheckFailed = "SceneCheck.Failed";

        /// <summary>«Параметры сцены» главного меню.</summary>
        public const string SceneParamsOpen = "SceneParams.Open";

        /// <summary>«Сохранить» на «Параметрах сцены».</summary>
        public const string SceneParamsSave = "SceneParams.Save";

        /// <summary>«Высота сенсора ›» на «Параметрах сцены»: локальная полоса высоты.</summary>
        public const string SceneParamsHeight = "SceneParams.Height";

        /// <summary>«Меньше» полосы высоты: ступень вниз.</summary>
        public const string SceneParamsHeightDown = "SceneParams.HeightDown";

        /// <summary>«Больше» полосы высоты: ступень вверх.</summary>
        public const string SceneParamsHeightUp = "SceneParams.HeightUp";

        /// <summary>«По сенсору» полосы высоты: взять высоту сенсора.</summary>
        public const string SceneParamsHeightBySensor = "SceneParams.HeightBySensor";

        /// <summary>Переключатель диагонали на «Параметрах сцены».</summary>
        public const string SceneParamsDiagonalMode = "SceneParams.DiagonalMode";

        /// <summary>Ключ строки таблицы для ступени диагонали «Параметров сцены»:
        /// SceneParams.DiagonalStep:&lt;ступень&gt;.</summary>
        public const string SceneParamsDiagonalStepPrefix = "SceneParams.DiagonalStep:";

        /// <summary>«Настройка сцена» меню и «Настроить сцену» проверки и «Параметров».</summary>
        public const string SceneSetupRequested = "SceneSetup.Requested";

        /// <summary>«3D сцена» главного меню.</summary>
        public const string Scene3dOpen = "Scene3d.Open";

        /// <summary>«Дальше ›» шага диагонали настройки.</summary>
        public const string SceneSetupNext = "SceneSetup.Next";

        /// <summary>«Готов» шага готовности настройки.</summary>
        public const string SceneSetupReady = "SceneSetup.Ready";

        /// <summary>«Повторить показ» шага повтора настройки.</summary>
        public const string SceneSetupRetry = "SceneSetup.Retry";

        /// <summary>Действие строк шагов Ready и Retry: показы точек начинаются заново
        /// (T111f4d, строки шагов настройки сцены).</summary>
        public const string SceneSetupPoints = "SceneSetup.Points";

        /// <summary>Действие строки SceneSolved шага Points: шаг места следующего места
        /// круга (T111f4d, часть b2).</summary>
        public const string SceneSetupPlace = "SceneSetup.Place";

        /// <summary>Действие строки SceneSolved шага Points: конец круга в допуске,
        /// шаг итога настройки (T111f4d, часть b2).</summary>
        public const string SceneSetupDone = "SceneSetup.Done";

        /// <summary>Действие строки SceneSolved шага Points: конец круга вне допуска,
        /// круг не последний — пауза круга на том же шаге (T111f4d, часть b2).</summary>
        public const string SceneSetupRoundPause = "SceneSetup.RoundPause";

        /// <summary>Действие строки SceneSolved шага Points: конец круга вне допуска,
        /// круг последний — шаг низкой точности (T111f4d, часть b2).</summary>
        public const string SceneSetupAccuracyLow = "SceneSetup.AccuracyLow";

        /// <summary>«Повторить настройку» при низкой точности.</summary>
        public const string SceneSetupRestart = "SceneSetup.Restart";

        /// <summary>«Сохранить как есть» при низкой точности.</summary>
        public const string SceneSetupKeep = "SceneSetup.Keep";

        /// <summary>«Готов» шага итога настройки.</summary>
        public const string SceneSetupFinish = "SceneSetup.Finish";

        /// <summary>Действие строки Elapsed шага Points: конец паузы круга, место второго
        /// круга (T111f4d).</summary>
        public const string SceneSetupSecondRound = "SceneSetup.SecondRound";

        /// <summary>Ключ строки таблицы для ступени диагонали настройки:
        /// SceneSetup.DiagonalStep:&lt;ступень&gt;.</summary>
        public const string SceneSetupDiagonalStepPrefix = "SceneSetup.DiagonalStep:";

        /// <summary>Полная цель ступени диагонали «Параметров сцены»:
        /// SceneParams.DiagonalStep:&lt;ступень&gt;; аргумент непустой и без двоеточий.</summary>
        public static string SceneParamsDiagonalStep(string step)
        {
            return SceneParamsDiagonalStepPrefix + DiagonalStepArgument(step);
        }

        /// <summary>Полная цель ступени диагонали настройки:
        /// SceneSetup.DiagonalStep:&lt;ступень&gt;; аргумент непустой и без двоеточий.</summary>
        public static string SceneSetupDiagonalStep(string step)
        {
            return SceneSetupDiagonalStepPrefix + DiagonalStepArgument(step);
        }

        /// <summary>Аргумент строителя ступени диагонали: непустой и без двоеточий.</summary>
        private static string DiagonalStepArgument(string step)
        {
            if (string.IsNullOrEmpty(step) || step.IndexOf(':') >= 0)
            {
                throw new ArgumentException(
                    "Аргумент цели непустой и без двоеточий: " + nameof(step),
                    nameof(step));
            }

            return step;
        }
    }
}
