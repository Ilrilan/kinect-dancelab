// Features/ISceneCheckHost.cs — поверхность окна для фичи быстрой проверки сцены (T111f8sl20):
// интерфейс переехал из SceneCheckFeature.cs слово в слово, без изменений имён и сигнатур.
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface ISceneCheckHost
    {
        /// <summary>Сцена комнаты (S110): проверка читает экран и пол и пишет итог проверки.</summary>
        SceneSettings Scene { get; set; }

        /// <summary>Файл сцены этого запуска (S110, T109s): пуст — сохранение не пишется.</summary>
        string ScenePath { get; }

        /// <summary>Азимут корпуса игрока в стойке из ритуала (S111); NaN — стойки не было.</summary>
        double RitualFacingRad { get; }

        /// <summary>Корень игрока в стойке из ритуала (S111); null — стойки не было.</summary>
        DanceLab.Core.Scene.Vec3? RitualRootPos { get; }

        /// <summary>Измеренная высота сенсора, м (S133); NaN — измерения нет.</summary>
        double MeasuredFloorHeightM { get; }

        /// <summary>Сенсорная сессия: проверка и предложение открываются только при запущенной (S114).</summary>
        PlayerSession? Session { get; }

        /// <summary>Часы жестов стоят (снимки состояний): кадры проверки не идут.</summary>
        bool GesturesFrozen { get; }

        /// <summary>Синтетический человек вместо сенсора (снимки, регрессия): кадр руки проверки.</summary>
        ReconstructedPose? GestureDemoPose { get; }

        /// <summary>Ближайший человек по жестовым целям: кадр руки проверки.</summary>
        ReconstructedPose? NearestPoseForGestures();

        /// <summary>Экран, которым играл бы курсор жеста: ошибка точки по ResidualM (S122, T110ab).</summary>
        ScreenPlane? GestureScreenPlane();

        /// <summary>Отладочная строка окна: неудача сохранения сцены.</summary>
        void SayDebug(string line);

        /// <summary>Ширина игровой площадки окна в пикселях (S114, T109s): доли точки проверки
        /// переводятся в координаты курсора.</summary>
        double ShellWidth { get; }

        /// <summary>Высота игровой площадки окна в пикселях (S114, T109s).</summary>
        double ShellHeight { get; }
    }
}
