// Features/GesturePlaneResolver.cs — плоскость жеста: экран из загруженной сцены, экран по
// предположению (живой запуск после ритуала), демо-сцена в отладке без сенсора и в регрессиях;
// выключатели подавления слоя жеста (gestureSceneSuppressed) и «плоскость только из сцены»
// (gesturePlaneFromScene). Сущность вынесена из MainWindow.Input.cs слово в слово (T111f8in1,
// specs/player/trial-architecture.md, принцип 11); состояние окна сущность читает через узкую
// поверхность IGesturePlaneHost.
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность окна для плоскости жеста (T111f8in1): только члены,
    /// которые читают перенесённые тела (разведка facts-input-members, G1).</summary>
    internal interface IGesturePlaneHost
    {
        /// <summary>Выключатель «плоскости нет вовсе» для отладки и регрессии (S120, T109u):
        /// прячет и демо-подмену.</summary>
        bool GestureSceneSuppressed { get; }
        /// <summary>Выключатель регрессии (S120, T110d): плоскость только из сцены,
        /// демо-подмены нет даже без сенсора.</summary>
        bool GesturePlaneFromScene { get; }
        /// <summary>Запуск без сенсора (opts.NoSensor).</summary>
        bool NoSensor { get; }
        /// <summary>Регрессия (opts.Regress); null — не регрессия.</summary>
        string? Regress { get; }
        /// <summary>Снимок состояния (opts.GameState); null — не снимок.</summary>
        string? GameState { get; }
        /// <summary>Экран из загруженной сцены; null — у сцены экрана нет.</summary>
        ScreenPlane? SceneScreen { get; }
        /// <summary>Экран по предположению (scene.AssumedScreen); null — предположения нет.</summary>
        ScreenPlane? AssumedScreen();
    }

    /// <summary>Плоскость жеста (S115, S120, T110d, T109u): экран для курсора жеста по
    /// сцене, предположению или демо-сцене. Чистая по данным: тестируется без окна.</summary>
    internal sealed class GesturePlaneResolver
    {
        private readonly IGesturePlaneHost host;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public GesturePlaneResolver(IGesturePlaneHost host)
        {
            this.host = host;
        }

        /// <summary>
        /// Экран сцены для курсора жеста (S115, S120): экран из загруженной сцены; живой запуск
        /// без настроенного экрана — экран по предположению (S120, T110d); в отладке без сенсора
        /// и в регрессиях, если у сцены нет экрана, — демо-сцена; null — плоскости нет, курсор
        /// жеста не показывается. gestureSceneSuppressed — выключатель «плоскости нет вовсе»
        /// для отладки и регрессии (T109u): прячет и демо-подмену. gesturePlaneFromScene —
        /// выключатель регрессии (S120, T110d): плоскость только из сцены (сохранённый экран,
        /// иначе экран по предположению), демо-подмены нет даже без сенсора.
        /// </summary>
        internal ScreenPlane? GestureScreenPlane()
        {
            if (host.GestureSceneSuppressed)
            {
                return null;
            }

            if (!host.GesturePlaneFromScene && host.NoSensor && (host.Regress != null || host.GameState != null))
            {
                // детерминированность (решение по T109li): в регрессиях и снимках состояний без
                // сенсора курсор жеста всегда по демо-сцене, не по файлу сцены — файл
                // data/preview/scene-demo.json пишут шаги T109s и T109t1, и его экран не должен
                // менять наведение демо-лучей в остальных шагах
                return GestureDemo.Scene;
            }

            if (host.SceneScreen != null)
            {
                return host.SceneScreen;
            }

            // Экран по предположению (S120, T110d): живой запуск после ритуала; включённый
            // gesturePlaneFromScene берёт плоскость из сцены и в регрессии без сенсора
            var assumed = host.AssumedScreen();
            if (assumed != null && (host.GesturePlaneFromScene || (!host.NoSensor && host.Regress == null)))
            {
                return assumed;
            }

            // Плоскость только из сцены (S120, T110d): демо-подмены нет, курсора нет
            if (host.GesturePlaneFromScene)
            {
                return null;
            }

            return host.NoSensor || host.Regress != null ? GestureDemo.Scene : null;
        }
    }
}
