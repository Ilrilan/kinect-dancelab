// T112s-a2: единая таблица дескрипторов экранов до трека (specs/player/architecture.md,
// принцип 7: список экранов живёт один раз). По одной записи на каждый член PreGameScreen
// (Screens.cs): статическая подпись «хлебных крошек» (S142) и признак листаемости (S149).
// Порядок записей повторяет порядок объявления членов enum; таблица заполнена
// перечислением всех членов один раз. Подписи букв в букву из ScreenTitles (T111f8sl4),
// листаемость из ScreenPaging.HasPages (T110y2). Динамические подписи (жанр вкладки
// записей, название записи, счёт попыток истории, заглушка) собирает ScreenTitles
// поверх статической основы из таблицы. Расширение дескриптора (маршрут назад, подпись
// кнопки назад, видимость панелей): T112s-b3.

using System.Collections.Generic;

namespace DanceLab.Core.Flow
{
    /// <summary>Дескриптор экрана до трека (T112s-a2): подпись крошек и признак листаемости.</summary>
    public sealed class ScreenDescriptor
    {
        public ScreenDescriptor(PreGameScreen screen, string title, bool pageable)
        {
            Screen = screen;
            Title = title;
            Pageable = pageable;
        }

        /// <summary>Экран, которому принадлежит запись.</summary>
        public PreGameScreen Screen { get; }

        /// <summary>Статическая основа подписи экрана (S142); переменную часть (жанр записей,
        /// название записи, счёт истории, заглушка) добавляет ScreenTitles; у заглушки пустая
        /// строка, как прежний default.</summary>
        public string Title { get; }

        /// <summary>Есть ли листаемый список (S149): «Стиль», «Ракурс», «Кто играет»,
        /// «Записи», «История», «Что потренировать».</summary>
        public bool Pageable { get; }
    }

    /// <summary>Таблица дескрипторов экранов до трека (T112s-a2, принцип 7): все члены
    /// PreGameScreen перечислены здесь один раз; новые дескрипторы экрана (маршрут назад,
    /// подпись кнопки назад, видимость панелей) добавляются в ScreenDescriptor (T112s-b3).</summary>
    public static class ScreenTable
    {
        /// <summary>Все экраны в порядке объявления enum (src/DanceLab.Core/Flow/Screens.cs).</summary>
        public static IReadOnlyList<ScreenDescriptor> All { get; } = new ScreenDescriptor[]
        {
            new ScreenDescriptor(PreGameScreen.Login, "Вход", pageable: false),
            new ScreenDescriptor(PreGameScreen.Menu, "Главное меню", pageable: false),
            new ScreenDescriptor(PreGameScreen.Styles, "Стиль", pageable: true),
            new ScreenDescriptor(PreGameScreen.Records, "Записи", pageable: true), // «Записи: » + жанр собирает ScreenTitles (S144)
            new ScreenDescriptor(PreGameScreen.Record, "Записи", pageable: false), // карточка: название записи или «Записи» (S145)
            new ScreenDescriptor(PreGameScreen.Camera, "Ракурс", pageable: true),
            new ScreenDescriptor(PreGameScreen.Views, "Ракурсы эталона", pageable: false),
            new ScreenDescriptor(PreGameScreen.Profiles, "Кто играет", pageable: true),
            new ScreenDescriptor(PreGameScreen.Profile, "Профиль", pageable: false),
            new ScreenDescriptor(PreGameScreen.ProfileEdit, "Изменить", pageable: false),
            new ScreenDescriptor(PreGameScreen.ProfileColours, "Цвет", pageable: false),
            new ScreenDescriptor(PreGameScreen.ProfileDelete, "Удалить", pageable: false),
            new ScreenDescriptor(PreGameScreen.History, "История", pageable: true), // «История: попыток N» собирает ScreenTitles (T112z-e3-c)
            new ScreenDescriptor(PreGameScreen.NextUp, "Что потренировать", pageable: true),
            new ScreenDescriptor(PreGameScreen.Measures, "Мерки", pageable: false),
            new ScreenDescriptor(PreGameScreen.PreviewOffer, "Показ", pageable: false),
            new ScreenDescriptor(PreGameScreen.PreviewDone, "Показ закончен", pageable: false),
            new ScreenDescriptor(PreGameScreen.Tutorial, "Обучение", pageable: false),
            new ScreenDescriptor(PreGameScreen.SceneCheck, "Проверка сцены", pageable: false),
            new ScreenDescriptor(PreGameScreen.SceneParams, "Параметры сцены", pageable: false),
            new ScreenDescriptor(PreGameScreen.SceneSetup, "Настройка сцены", pageable: false),
            new ScreenDescriptor(PreGameScreen.Scene3d, "3D сцена", pageable: false),
            new ScreenDescriptor(PreGameScreen.Settings, "Настройки", pageable: false),
            new ScreenDescriptor(PreGameScreen.Stub, string.Empty, pageable: false), // подпись даёт окно (stubTitle)
        };

        /// <summary>Дескриптор по экрану; неизвестному значению пустая подпись и без листания
        /// (как прежний default в ScreenTitles и ScreenPaging).</summary>
        public static ScreenDescriptor Describe(PreGameScreen screen)
        {
            foreach (ScreenDescriptor descriptor in All)
            {
                if (descriptor.Screen == screen)
                {
                    return descriptor;
                }
            }

            return Unknown;
        }

        /// <summary>Запись для значения вне enum (титул пустой, листания нет).</summary>
        private static readonly ScreenDescriptor Unknown =
            new ScreenDescriptor((PreGameScreen)(-1), string.Empty, pageable: false);
    }
}
