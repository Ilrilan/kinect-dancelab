// ProfileEditorEntry.cs — открытие экранов редактора профилей («Новый профиль» входа и
// списка, «Изменить», «Цвет», «Удалить», шаг редактора) (T111f8pr4, правило размеров
// файлов): вынесено из PreGameChrome.Profiles.cs слово в слово; состояние группы
// (editingProfileId) живёт в типе, чужие поля и операции окна тип получает поверхностью
// IProfileEditorEntryHost, которую PreGameChrome реализует явно (образец
// IProfileContentHost, T111f8pr3).

using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Поверхность окна для открытия экранов редактора профилей (T111f8pr4): имя
    /// редактора, режим создания места входа вдвоём, выбранный игрок, поиск профиля, показ
    /// экрана, палитра и поля ленивых видов редактора и удаления. PreGameChrome реализует её
    /// явно; сужается с шагами дробления.</summary>
    internal interface IProfileEditorEntryHost
    {
        /// <summary>Имя редактора (S67, T71): его пишет открытие редактора, читает ленивый вид.</summary>
        string EditorName { set; }
        /// <summary>Правка открыта со входа или карточки места входа вдвоём (T107c3).</summary>
        bool LoginDuoCreateMode { get; }
        /// <summary>Выбранный игрок экранов профилей (S147, T109ld); null — не выбран.</summary>
        string? SelectedProfileId { get; }
        /// <summary>Профиль по идентификатору из текущего состояния или null (S67, T71).</summary>
        UserProfile? ProfileById(string id);
        /// <summary>Показ экрана (S147, T109ld).</summary>
        void Show(PreGameScreen screen);
        /// <summary>Палитра цветов профиля (S67, T71).</summary>
        string[] ProfilePalette { get; }
        /// <summary>Куда ведёт «‹ Назад» с экрана «Изменить» (S147, T109ld): хранит ленивый вид редактора.</summary>
        PreGameScreen EditBack { set; }
        /// <summary>Правка открыта со входа — экраны профилей закрываются (T107c3): хранит ленивый вид редактора.</summary>
        bool EditBackCloses { get; set; }
        /// <summary>Цвет в правке: индекс пятна палитры (S67, T71): хранит ленивый вид редактора.</summary>
        int EditorColorIndex { set; }
        /// <summary>Игрок подтверждения удаления (S147, T109ld): хранит ленивый вид удаления.</summary>
        string? DeleteProfileId { set; }
    }

    /// <summary>
    /// Открытие экранов редактора профилей (T111f8pr4): «Новый профиль» входа и списка,
    /// «Изменить», «Цвет», «Удалить», шаг редактора (specs/player/trial-pre-game.md).
    /// Код перенесён из PreGameChrome.Profiles.cs без изменений.
    /// </summary>
    internal sealed class ProfileEditorEntry
    {
        private readonly IProfileEditorEntryHost host;

        public ProfileEditorEntry(IProfileEditorEntryHost host)
        {
            this.host = host;
        }

        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71).</summary>
        internal string? EditingProfileId;

        /// <summary>«Новый профиль» на входе и под строкой места входа вдвоём (S63, T72a;
        /// trial-duel, раздел 4, T107c2): экран «Изменить» в режиме создания; «Отмена» и
        /// «‹ Назад» закрывают экраны профилей (окно ведёт на вход), событие наружу не уходит (S67, T71).</summary>
        public void OpenNewProfileScreen()
        {
            OpenProfileEditor(null, PreGameScreen.Profile, closes: true);
            host.Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>Открывает экран «Изменить» для профиля id; null — режим создания нового профиля
        /// (S67, T71). back — куда ведёт «‹ Назад» и «Отмена» (S147, T109ld): «Профиль» у правки,
        /// «Кто играет» у создания со списка; closes — закрытие экранов профилей (создание со входа).</summary>
        private void OpenProfileEditor(string? id, PreGameScreen back, bool closes)
        {
            EditingProfileId = id;
            host.EditBack = back;
            host.EditBackCloses = closes;
            var profile = id == null ? null : host.ProfileById(id);
            host.EditorName = profile == null ? string.Empty : profile.Name;
            // цвет профиля, если он есть в палитре, иначе первый (S67, T71)
            host.EditorColorIndex = profile != null && Array.IndexOf(host.ProfilePalette, profile.ColorHex) >= 0
                ? Array.IndexOf(host.ProfilePalette, profile.ColorHex)
                : 0;
        }
        /// <summary>Шаг редактора для читателя шага таблицы (T111f4, specs/player/
        /// trial-pregame-states.md, «Профили и редактор»): карточка места входа вдвоём —
        /// DuoNew, правка существующего — Edit, создание со входа — New (editBackCloses),
        /// иначе создание из списка — NewFromList.</summary>
        internal string EditorStep()
        {
            if (host.LoginDuoCreateMode)
            {
                return "DuoNew";
            }

            if (EditingProfileId != null)
            {
                return "Edit";
            }

            return host.EditBackCloses ? "New" : "NewFromList";
        }
        /// <summary>«Изменить» на «Профиле» (S147, T109ld): правка выбранного игрока, «‹ Назад» на «Профиль».
        /// Для состояний снимков (S57, T109ld).</summary>
        public void OpenProfileEdit()
        {
            OpenProfileEditor(host.SelectedProfileId, PreGameScreen.Profile, closes: false);
            host.Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>«Новый профиль» списка «Кто играет» как действие таблицы (T111f5d2z1):
        /// прежнее тело кнопки — редактор в режиме создания с возвратом на список.</summary>
        internal void OpenNewProfileFromList()
        {
            OpenProfileEditor(null, PreGameScreen.Profiles, closes: false);
            host.Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>«Цвет ›» на «Изменить» (S147, T109ld): экран шести пятен палитры. Для состояний снимков.</summary>
        public void OpenProfileColours()
        {
            host.Show(PreGameScreen.ProfileColours);
        }
        /// <summary>«Удалить» на «Профиле» (S147, T109ld): подтверждение удаления выбранного. Для состояний снимков.</summary>
        public void OpenProfileDelete()
        {
            if (host.SelectedProfileId != null)
            {
                host.DeleteProfileId = host.SelectedProfileId;
            }

            host.Show(PreGameScreen.ProfileDelete);
        }
    }
}
