// Features/IProfilesActions.cs — узкая поверхность фичи профилей для чужих фич (правило 9
// шаблона выноса): сохранение хранилища и открытие/применение профилей. Вынесена из
// Features/ProfilesFeature.cs слово в слово (T111f8sl33, по образцу T111f8sl23), сигнатуры
// и доступность прежние.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи профилей для чужих фич (правило 9 шаблона выноса):
    /// сохранение хранилища и открытие/применение профилей. Реализует ProfilesFeature;
    /// обучение зовёт TutorialFeature, вход — LoginFeature (T111f5b3).</summary>
    internal interface IProfilesActions
    {
        /// <summary>Запись хранилища профилей в файл (S67): зовёт обучение после зачёта (S80).</summary>
        void SaveProfiles();

        /// <summary>Открывает экран профилей с текущего экрана (S67).</summary>
        void OpenProfiles();

        /// <summary>Применяет профили и места входа; openLibrary — открыть библиотеку (S67).</summary>
        void ApplyProfiles(bool openLibrary);
    }
}
