// Features/ISceneCheckView.cs — поверхность показа быстрой проверки сцены (T111f8sl20):
// интерфейс переехал из SceneCheckFeature.cs слово в слово, без изменений имён и сигнатур.
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа быстрой проверки сцены и параметров сцены (принцип 5): ровно те члены вида, которые перенесённый код зовёт сегодня.</summary>
    internal interface ISceneCheckView
    {
        /// <summary>Показ экрана до игры: проверка открывает экран проверки и главное меню.
        /// Сигнатура повторяет метод вида Show; второй параметр фичей не подаётся.</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Экран, показанный видом сейчас: уход из проверки и автоуход итога.</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Вариант проверки «экрана сцены нет»: предложение «Настроить сцену»/«Позже» (S114, T110b).</summary>
        void SetSceneCheckNoScreen(bool noScreen = true);

        /// <summary>Вариант проверки «ошибка выше допуска»: те же кнопки с ответом головой (S114, T110s3).</summary>
        void SetSceneCheckOverTolerance(bool overTolerance = true);

        /// <summary>Кольцо заполнения удержания точки проверки (S114, T110s3).</summary>
        void SetSceneCheckHold(double progress);

        /// <summary>Прямоугольник макета проверки в координатах корня; не размечен — Rect.Empty (T109t4).</summary>
        Rect SceneCheckViewRect();

        /// <summary>Ход проверки: показанная точка с единицы (итог — 0), всего точек и строка результата.</summary>
        void SetSceneCheck(int shown, int total, string result);

        /// <summary>Подсвеченная точка проверки на макете: доли u и v (S114, T109s).</summary>
        void SetSceneCheckPoint(double u, double v);

        /// <summary>Измеренная высота сенсора для показа «рядом» на параметрах сцены (S133).</summary>
        void SetMeasuredSensorHeight(double measuredM);

        /// <summary>Свежая сцена на экране «Параметры сцены» (S117, T109t1).</summary>
        void SetScene(SceneSettings scene);

        /// <summary>Выбранная ступень диагонали на параметрах сцены (S117); null — не выбрана.</summary>
        double? SelectedDiagonalStep { get; }

        /// <summary>Выбранная ступень внесённой высоты сенсора (S133); null — не выбрана.</summary>
        double? SelectedSensorHeightStep { get; }

        /// <summary>Включён вариант «по сенсору» на параметрах сцены (S133).</summary>
        bool SelectedSensorHeightBySensor { get; }
    }
}
