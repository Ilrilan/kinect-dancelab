// T111f8aj (T111f8, шаг С-1, specs/player/trial-architecture.md): контракт ISceneSetupView —
// перенесено слово в слово из Features/SceneSetupFeature.cs (разбор arch-facts-login-scene-setup-split.md, С-1).

using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи «сцена»: ровно те члены вида, которые перенесённый код
    /// зовёт сегодня (шаблон выноса, шаг 3; принцип 5). Реализуют части PreGameChrome:
    /// SceneSetup (полная настройка), SceneCheck (быстрая проверка), SceneParams (параметры),
    /// Scene (3D-сцена), Navigation и PreGameChrome.cs (показ и текущий экран).</summary>
    internal interface ISceneSetupView
    {
        /// <summary>Сброс выбора ступени диагонали полной настройки (S112, T109t2).</summary>
        void ResetSetupDiagonal();

        /// <summary>Шаг полной настройки (S112, S113, T110s2): тексты, полоса кнопок, макет.</summary>
        void SetSceneSetupStep(PreGameChrome.SceneSetupStep step);

        /// <summary>Подсказка шага полной настройки (S112, T109t2).</summary>
        void SetSceneSetupHint(string text);

        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2).</summary>
        void SetSceneSetupCounter(int shown, int total);

        /// <summary>Строка круга полной настройки («Круг N из 2 · место», S113, T110s2).</summary>
        void SetSceneSetupPassLine(string text);

        /// <summary>Кольцо заполнения удержания вокруг точки (S112, T110s2), 0..1.</summary>
        void SetSceneSetupHold(double progress);

        /// <summary>Подсвеченная точка шага показов, 0..4 (S112, T110s2).</summary>
        void SetSceneSetupPoint(int index);

        /// <summary>Строка результата полной настройки акцентом (S112, S113, T109t2).</summary>
        void SetSceneSetupResult(string text);

        /// <summary>Тексты шага места: заголовок и вторая строка (S128, T110af3a).</summary>
        void SetSceneSetupPlaceHint(string title, string remaining);

        /// <summary>Строка состояния шагов полной настройки (S112, S113, T109t2).</summary>
        void SetSceneSetupStatus(string text);

        /// <summary>Выбранная ступень диагонали полной настройки в дюймах (S112, T109t2).</summary>
        double? SelectedSetupDiagonalStep { get; }

        /// <summary>Строка результата из последнего SetSceneSetupResult («Принято», S112).</summary>
        string SceneSetupResultText { get; }

        /// <summary>Свежая сцена на экранах «3D сцена» и «Параметры сцены» (S116, S117).</summary>
        void SetScene(SceneSettings scene);

        /// <summary>Экран до игры (S66); сцена открывается после записи сцены (S117).</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Текущий экран до игры (S66).</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Холст живой 3D-сцены (S118, T109t2).</summary>
        SceneCanvas Scene3dCanvas { get; }
    }
}
