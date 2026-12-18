using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Состояние хранилища сцены (specs/player/trial-scene.md, Contract, S110): текущие настройки и
    /// прежние версии. Неизменяемый: WithCurrent возвращает копию.
    /// </summary>
    public sealed class SceneStoreState
    {
        public SceneStoreState(SceneSettings current, IReadOnlyList<SceneSettings> versions)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            if (versions == null)
            {
                throw new ArgumentNullException(nameof(versions));
            }

            Current = current;
            Versions = new List<SceneSettings>(versions);
        }

        public SceneSettings Current { get; }

        /// <summary>Прежние версии настроек, старые в начале (S110: каждая калибровка дописывает версию).</summary>
        public IReadOnlyList<SceneSettings> Versions { get; }

        /// <summary>
        /// Новые настройки становятся Current, прежний Current дописывается в Versions. Пустые настройки
        /// (без экрана, пола, направления и проверок) в версии не попадают.
        /// </summary>
        public SceneStoreState WithCurrent(SceneSettings current)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            var versions = new List<SceneSettings>(Versions);
            if (!IsEmpty(Current))
            {
                versions.Add(Current);
            }

            return new SceneStoreState(current, versions);
        }

        /// <summary>Текущие настройки пусты, версий нет.</summary>
        public static SceneStoreState Empty { get; } =
            new SceneStoreState(SceneSettings.Empty, new SceneSettings[0]);

        /// <summary>Настройки не несут ни одного факта калибровки (диагональ не считается: она может быть значением по умолчанию).</summary>
        private static bool IsEmpty(SceneSettings settings)
        {
            return settings.Screen == null
                && settings.Floor == null
                && double.IsNaN(settings.FacingDeg)
                && settings.PlayerStart == null
                && double.IsNaN(settings.CheckErrorM)
                && settings.CalibratedUtc == null
                && settings.CheckedUtc == null;
        }
    }
}
