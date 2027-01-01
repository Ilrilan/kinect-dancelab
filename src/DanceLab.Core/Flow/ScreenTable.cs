// T112s-a2: единая таблица дескрипторов экранов до трека (specs/player/architecture.md,
// принцип 7: список экранов живёт один раз). По одной записи на каждый член PreGameScreen
// (Screens.cs): статическая подпись «хлебных крошек» (S142) и признак листаемости (S149).
// Порядок записей повторяет порядок объявления членов enum; таблица заполнена
// перечислением всех членов один раз. Подписи букв в букву из ScreenTitles (T111f8sl4),
// листаемость из ScreenPaging.HasPages (T110y2). Динамические подписи (жанр вкладки
// записей, название записи, счёт попыток истории, заглушка) собирает ScreenTitles
// поверх статической основы из таблицы.
// T112s-b3: дескриптор получил три знания уровня экрана. Маршрут назад: BackAction и
// BackTarget, соответствие прежним веткам BackRoutes (T111f8sl4); у входа и меню None.
// Подпись кнопки «‹ Назад»: статичная BackLabel и правило BackLabelRule для двух
// динамических экранов (Profiles, ProfileEdit, прежний BackButtonLabels). Видимость
// панелей: VisiblePanels, соответствие прежним равенствам ScreenPanelsVisibility;
// statusHint видна всегда и в набор не входит, PointsLayer и TopStrip показываются
// правилом шага Points в Show (T112s-b3).

using System;
using System.Collections.Generic;

namespace DanceLab.Core.Flow
{
    /// <summary>Действие «‹ Назад» на экране (S142, T112s-b3): ShowScreen показать BackTarget;
    /// LibraryRequested путь «‹ Записи» карточки; CameraRowBack откат ряда ракурса (S146);
    /// CloseSecondRowThenShow закрыть ряд второго ракурса и показать BackTarget (S146, T109zc2);
    /// ProfileClosed закрытие поддерева профилей; CancelEditor отмена редактора профиля (S147);
    /// None кнопка ничего не делает (вход и меню).</summary>
    public enum BackAction
    {
        None,
        ShowScreen,
        LibraryRequested,
        CameraRowBack,
        CloseSecondRowThenShow,
        ProfileClosed,
        CancelEditor,
    }

    /// <summary>Правило подписи кнопки «‹ Назад» (S142, T112s-b3): Static взять BackLabel;
    /// ByProfileReturnScreen по экрану возврата поддерева профилей (S67); ByEditorState по
    /// состоянию редактора профиля (S147, T107c3). Вычисление по состоянию остаётся в
    /// BackButtonLabels.</summary>
    public enum BackLabelRule
    {
        Static,
        ByProfileReturnScreen,
        ByEditorState,
    }

    /// <summary>Фиксированная панель экранов до трека (S140, T112s-b3): соответствие прежним
    /// элементам ScreenPanelsVisibility; statusHint постоянная и идентификатора не имеет.</summary>
    public enum PanelId
    {
        Login,
        Measures,
        Mentor,
        SceneCheck,
        SceneSetup,
        Scene3d,
        SceneParamsTable,
        PointsLayer,
        TopStrip,
    }

    /// <summary>Дескриптор экрана до трека (T112s-a2): подпись крошек и признак листаемости;
    /// с T112s-b3 ещё маршрут назад, подпись кнопки назад и набор панелей.</summary>
    public sealed class ScreenDescriptor
    {
        public ScreenDescriptor(PreGameScreen screen, string title, bool pageable,
            BackAction back, PreGameScreen backTarget, string backLabel, BackLabelRule backLabelRule,
            IReadOnlyList<PanelId> panels)
        {
            Screen = screen;
            Title = title;
            Pageable = pageable;
            BackAction = back;
            BackTarget = backTarget;
            BackLabel = backLabel;
            BackLabelRule = backLabelRule;
            VisiblePanels = panels ?? Array.Empty<PanelId>();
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

        /// <summary>Что делает «‹ Назад» на экране (S142); None у входа и меню.</summary>
        public BackAction BackAction { get; }

        /// <summary>Цель ShowScreen и CloseSecondRowThenShow; у прочих действий значения не
        /// имеет, запись держит сам экран.</summary>
        public PreGameScreen BackTarget { get; }

        /// <summary>Статичная подпись кнопки «‹ Назад» (S142); у входа и меню пустая, кнопки
        /// нет; у Profiles и ProfileEdit база-запас, которую правило не читает.</summary>
        public string BackLabel { get; }

        /// <summary>Как собирать подпись: Static для статичных экранов; у Profiles и
        /// ProfileEdit динамическое правило.</summary>
        public BackLabelRule BackLabelRule { get; }

        /// <summary>Фиксированные панели экрана (S140); statusHint видна всегда и в набор не
        /// входит; PointsLayer и TopStrip показываются на шаге Points правилом Show.</summary>
        public IReadOnlyList<PanelId> VisiblePanels { get; }
    }

    /// <summary>Таблица дескрипторов экранов до трека (T112s-a2, принцип 7): все члены
    /// PreGameScreen перечислены здесь один раз; знания уровня экрана (маршрут назад,
    /// подпись кнопки назад, видимость панелей) читают эту таблицу (T112s-b3).</summary>
    public static class ScreenTable
    {
        /// <summary>Общий пустой набор панелей для экранов без фиксированных панелей.</summary>
        private static readonly PanelId[] NoPanels = new PanelId[0];

        /// <summary>Все экраны в порядке объявления enum (src/DanceLab.Core/Flow/Screens.cs).</summary>
        public static IReadOnlyList<ScreenDescriptor> All { get; } = new ScreenDescriptor[]
        {
            new ScreenDescriptor(PreGameScreen.Login, "Вход", pageable: false,
                back: BackAction.None, backTarget: PreGameScreen.Login, backLabel: string.Empty,
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.Login }),
            new ScreenDescriptor(PreGameScreen.Menu, "Главное меню", pageable: false,
                back: BackAction.None, backTarget: PreGameScreen.Menu, backLabel: string.Empty,
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Styles, "Стиль", pageable: true,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Records, "Записи", pageable: true, // «Записи: » + жанр собирает ScreenTitles (S144)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Styles, backLabel: "‹ Стили",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Record, "Записи", pageable: false, // карточка: название записи или «Записи» (S145)
                back: BackAction.LibraryRequested, backTarget: PreGameScreen.Record, backLabel: "‹ Записи",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Camera, "Ракурс", pageable: true,
                back: BackAction.CameraRowBack, backTarget: PreGameScreen.Camera, backLabel: "‹ Назад",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Views, "Ракурсы эталона", pageable: false,
                back: BackAction.CloseSecondRowThenShow, backTarget: PreGameScreen.Camera, backLabel: "‹ Ракурс", // «‹ Назад» с «Ракурсов эталона» ведёт на «Ракурс» (S146, T109zc2)
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Profiles, "Кто играет", pageable: true,
                back: BackAction.ProfileClosed, backTarget: PreGameScreen.Profiles, backLabel: "‹ Записи",
                backLabelRule: BackLabelRule.ByProfileReturnScreen, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Profile, "Профиль", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Profiles, backLabel: "‹ Кто играет",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.ProfileEdit, "Изменить", pageable: false,
                back: BackAction.CancelEditor, backTarget: PreGameScreen.ProfileEdit, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.ByEditorState, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.ProfileColours, "Цвет", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.ProfileEdit, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.ProfileDelete, "Удалить", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Profile, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.History, "История", pageable: true, // «История: попыток N» собирает ScreenTitles (T112z-e3-c)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Profile, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.NextUp, "Что потренировать", pageable: true,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Profile, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Measures, "Мерки", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Profile, backLabel: "‹ Профиль",
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.Measures }),
            new ScreenDescriptor(PreGameScreen.PreviewOffer, "Показ", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Record, backLabel: "‹ Назад", // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.PreviewDone, "Показ закончен", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Record, backLabel: "‹ Назад", // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Tutorial, "Обучение", pageable: false, // уход из обучения иначе, чем по шагам: не отмечается (S80)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.Mentor }),
            new ScreenDescriptor(PreGameScreen.SceneCheck, "Проверка сцены", pageable: false, // общий выход шапки: как «Позже», без записи (T109t4)
                // шапка общая на быстрой проверке (S114, T109t4)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.SceneCheck }),
            new ScreenDescriptor(PreGameScreen.SceneParams, "Параметры сцены", pageable: false, // «‹ Главное»: параметры открыты из меню (S117, T109t1)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.SceneParamsTable }),
            new ScreenDescriptor(PreGameScreen.SceneSetup, "Настройка сцены", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static,
                panels: new PanelId[] { PanelId.SceneSetup, PanelId.PointsLayer, PanelId.TopStrip }),
            new ScreenDescriptor(PreGameScreen.Scene3d, "3D сцена", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: new PanelId[] { PanelId.Scene3d }),
            new ScreenDescriptor(PreGameScreen.Settings, "Настройки", pageable: false,
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
            new ScreenDescriptor(PreGameScreen.Stub, string.Empty, pageable: false, // подпись даёт окно (stubTitle)
                back: BackAction.ShowScreen, backTarget: PreGameScreen.Menu, backLabel: "‹ Главное",
                backLabelRule: BackLabelRule.Static, panels: NoPanels),
        };

        /// <summary>Дескриптор по экрану; неизвестному значению пустая подпись, без листания,
        /// «‹ Назад» прежнего default без действия и без панелей (как прежние default).</summary>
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

        /// <summary>Запись для значения вне enum (титул пустой, листания нет, подпись кнопки
        /// прежнего default «‹ Назад» без действия, панелей нет).</summary>
        private static readonly ScreenDescriptor Unknown =
            new ScreenDescriptor((PreGameScreen)(-1), string.Empty, pageable: false,
                back: BackAction.None, backTarget: (PreGameScreen)(-1), backLabel: "‹ Назад",
                backLabelRule: BackLabelRule.Static, panels: NoPanels);
    }
}
