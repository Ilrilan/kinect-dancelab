// BackRoutes.cs — переход «‹ Назад» шапки (S142): действие и цель читает из таблицы
// дескрипторов ScreenTable (T112s-b3, specs/player/architecture.md, принцип 7: знание
// уровня живёт один раз). Раньше переключался по экрану (T111f8sl4): ветки перенесены
// в дескрипторы слово в слово, делегаты прежние, поведение прежнее.

using System;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Переход «‹ Назад» (S142): текст уровня решает, куда вести, и там же «нет» головой
    /// (specs/player/pre-game.md). Действие выбирает дескриптор экрана (T112s-b3).
    /// </summary>
    internal static class BackRoutes
    {
        /// <summary>Ведёт «‹ Назад» по экрану: show — смена экрана; libraryRequested — путь
        /// «‹ Записи» карточки; cameraRowBack — откат ряда ракурса (S146); closeSecondRow —
        /// закрытие ряда второго ракурса («Ракурсы эталона», S146, T109zc2); profileClosed —
        /// закрытие поддерева профилей (S142); cancelEditor — отмена редактора профиля (S147).
        /// None (вход, меню, экран вне таблицы) ничего не делает.</summary>
        public static void Run(PreGameScreen screen, Action<PreGameScreen> show, Action libraryRequested,
            Action cameraRowBack, Action closeSecondRow, Action profileClosed, Action cancelEditor)
        {
            ScreenDescriptor descriptor = ScreenTable.Describe(screen);
            switch (descriptor.BackAction)
            {
                case BackAction.ShowScreen:
                    show(descriptor.BackTarget);
                    break;
                case BackAction.LibraryRequested: // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
                    libraryRequested();
                    break;
                case BackAction.CameraRowBack: // из ряда второго ракурса — в основной, из основного на карточку (S146, T109zc2)
                    cameraRowBack();
                    break;
                case BackAction.CloseSecondRowThenShow: // «‹ Назад» с «Ракурсов эталона»: сначала закрыть ряд, затем экран (S146, T109zc2)
                    closeSecondRow();
                    show(descriptor.BackTarget);
                    break;
                case BackAction.ProfileClosed: // «‹ Главное» и «нет» головой: туда, откуда открыты (S142)
                    profileClosed();
                    break;
                case BackAction.CancelEditor: // «‹ Профиль», у создания со входа закрытие экранов (S147, T109ld)
                    cancelEditor();
                    break;
            }
        }
    }
}
