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
    /// сохранение хранилища, открытие/применение профилей и операции записи хранилища
    /// ReplaceProfile/SetCurrent/ClearCurrent (T112s-c5). Реализует ProfilesFeature; зовут
    /// обучение TutorialFeature, вход LoginFeature, вход вдвоём DuoEntryOps и возврат
    /// в начало LoginReturn.</summary>
    internal interface IProfilesActions
    {
        /// <summary>Запись хранилища профилей в файл (S67): зовёт обучение после зачёта (S80).</summary>
        void SaveProfiles();

        /// <summary>Открывает экран профилей с текущего экрана (S67).</summary>
        void OpenProfiles();

        /// <summary>Применяет профили и места входа; openLibrary — открыть библиотеку (S67).</summary>
        void ApplyProfiles(bool openLibrary);

        /// <summary>Заменяет в списке профиль с тем же идентификатором, текущий не меняется;
        /// запись хранилища — только владелец профилей (T112s-c5).</summary>
        void ReplaceProfile(UserProfile profile);

        /// <summary>Ставит текущим профиль с данным идентификатором (T112s-c5).</summary>
        void SetCurrent(string id);

        /// <summary>Текущего больше нет, список остаётся (T112s-c5).</summary>
        void ClearCurrent();
    }
}
