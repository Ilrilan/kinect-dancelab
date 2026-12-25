// T111f5d2a2: семейство Profiles — имена целей нажатия до игры: профили и история
// (specs/player/trial-architecture.md, пункт T111f5d2a2). Правило имени: цель вида
// <Область>.<Кнопка>, первый сегмент с приставкой семейства (Profile); простая цель —
// константа, цель с аргументом — функция-строитель, ключ строки для неё оканчивается
// двоеточием, аргумент без двоеточия — по образцу PauseCameraPrefix и PauseCamera
// в Targets.cs. Имя действия строки равно ключу цели (PlayerFlow.PreGame.Profiles.cs).

namespace DanceLab.Core.Flow
{
    using System;
    using System.Globalization;

    /// <summary>Части класса Targets: семейство Profiles (профили и история).</summary>
    public static partial class Targets
    {
        /// <summary>Плашка профиля шапки (имя или «Выбрать профиль») и кнопки ряда входа
        /// «Выбрать профиль»: открывается «Кто играет» (действие строки таблицы переходов).</summary>
        public const string ProfileOpen = "Profile.Open";

        /// <summary>«‹ Назад» и покачивание на «Кто играет», «Отмена» ряда входа:
        /// закрытие туда, откуда открыты (событие ProfileClosed). «Отмена» редактора
        /// больше не относится к этой цели: у неё своя цель Profile.EditCancel
        /// (T111f5d2z1).</summary>
        public const string ProfileClose = "Profile.Close";

        /// <summary>«Сохранить» редактора профиля: одна кнопка поднимает ProfileCreated
        /// для нового профиля или ProfileEdited для правки, путь решает редактор.</summary>
        public const string ProfileSave = "Profile.Save";

        /// <summary>Ключ строки таблицы для выбора профиля: Profile.Select:&lt;id&gt;
        /// (событие ProfileSelected).</summary>
        public const string ProfileSelectPrefix = "Profile.Select:";

        /// <summary>«Удалить» экрана подтверждения: удаляет профиль (событие
        /// ProfileDeleted).</summary>
        public const string ProfileDelete = "Profile.Delete";

        /// <summary>«Удалить» экрана профиля: открывает подтверждение удаления.</summary>
        public const string ProfileDeleteScreen = "Profile.DeleteScreen";

        /// <summary>«Отмена» экрана подтверждения удаления: возврат на профиль; имя своё,
        /// ключ Cancel экрана занят строкой Screens.</summary>
        public const string ProfileDeleteCancel = "Profile.DeleteCancel";

        /// <summary>«Изменить» экрана профиля: открывает редактор.</summary>
        public const string ProfileEdit = "Profile.Edit";

        /// <summary>«История» экрана профиля: открывает историю попыток.</summary>
        public const string ProfileHistory = "Profile.History";

        /// <summary>«Что потренировать» экрана профиля: открывает рекомендации.</summary>
        public const string ProfileNextUp = "Profile.NextUp";

        /// <summary>«Мерки» экрана профиля: открывает таблицу мерок.</summary>
        public const string ProfileMeasures = "Profile.Measures";

        /// <summary>«Цвет ›» редактора: открывает выбор цвета.</summary>
        public const string ProfileColours = "Profile.Colours";

        /// <summary>«Новый профиль» списка «Кто играет»: редактор в режиме создания с
        /// возвратом на список (T111f5d2z1).</summary>
        public const string ProfileNew = "Profile.New";

        /// <summary>«Отмена» редактора: закрывает профиль или ведёт назад, путь решает
        /// вид (T111f5d2z1).</summary>
        public const string ProfileEditCancel = "Profile.EditCancel";

        /// <summary>Ключ строки карточки игрока списка «Кто играет»:
        /// Profile.Card:&lt;id&gt; (T111f5d2z1).</summary>
        public const string ProfileCardPrefix = "Profile.Card:";

        /// <summary>Ключ строки пятна палитры экрана цветов:
        /// Profile.Colour:&lt;номер&gt; (T111f5d2z1).</summary>
        public const string ProfileColourPrefix = "Profile.Colour:";

        /// <summary>Полная цель выбора профиля: Profile.Select:id; идентификатор пустой
        /// или с двоеточием — ArgumentException.</summary>
        public static string ProfileSelect(string id)
        {
            if (string.IsNullOrEmpty(id) || id.IndexOf(':') >= 0)
            {
                throw new ArgumentException("Идентификатор профиля пустой или содержит двоеточие.", nameof(id));
            }

            return ProfileSelectPrefix + id;
        }

        /// <summary>Полная цель карточки игрока: Profile.Card:&lt;id&gt;; идентификатор
        /// пустой или с двоеточием — ArgumentException (T111f5d2z1).</summary>
        public static string ProfileCard(string id)
        {
            if (string.IsNullOrEmpty(id) || id.IndexOf(':') >= 0)
            {
                throw new ArgumentException("Идентификатор профиля пустой или содержит двоеточие.", nameof(id));
            }

            return ProfileCardPrefix + id;
        }

        /// <summary>Полная цель пятна палитры: Profile.Colour:&lt;n&gt;, число инвариантной
        /// культурой (T111f5d2z1).</summary>
        public static string ProfileColour(int index)
        {
            return ProfileColourPrefix + index.ToString(CultureInfo.InvariantCulture);
        }
    }
}
