// BackRoutes.cs — таблица переходов «‹ Назад» шапки (S142): по текущему экрану решает, какой
// экран показать или какое действие вызвать. Вынесено из PreGameChrome.Navigation.cs, метод
// GoBack (T111f8sl4, specs/player/trial-architecture.md): switch перенесён слово в слово,
// обращения к Show, событиям и методам класса заменены делегатами, поведение прежнее.

using System;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Переход «‹ Назад» (S142): текст уровня решает, куда вести, и там же «нет» головой
    /// (specs/player/trial-pre-game.md). Вынесено из PreGameChrome.GoBack (T111f8sl4).
    /// </summary>
    internal static class BackRoutes
    {
        /// <summary>Ведёт «‹ Назад» по экрану: show — смена экрана; libraryRequested — путь
        /// «‹ Записи» карточки; cameraRowBack — откат ряда ракурса (S146); closeSecondRow —
        /// закрытие ряда второго ракурса («Ракурсы эталона», S146, T109zc2); profileClosed —
        /// закрытие поддерева профилей (S142); cancelEditor — отмена редактора профиля (S147).</summary>
        public static void Run(PreGameScreen screen, Action<PreGameScreen> show, Action libraryRequested,
            Action cameraRowBack, Action closeSecondRow, Action profileClosed, Action cancelEditor)
        {
            switch (screen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.SceneCheck: // общий выход шапки: как «Позже», без записи (T109t4)
                case PreGameScreen.SceneParams: // «‹ Главное»: параметры открыты из меню (S117, T109t1)
                case PreGameScreen.Settings: // «‹ Главное»: настройки открыты из меню (S2, T110ae3)
                case PreGameScreen.SceneSetup: // выход без сохранения (S112, T109t2)
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    show(PreGameScreen.Menu);
                    break;
                case PreGameScreen.Records:
                    show(PreGameScreen.Styles);
                    break;
                case PreGameScreen.Record:
                    libraryRequested(); // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
                    break;
                case PreGameScreen.Camera:
                    cameraRowBack(); // из ряда второго ракурса — в основной, из основного на карточку (S146, T109zc2)
                    break;
                case PreGameScreen.Views:
                    closeSecondRow(); // «‹ Назад» с «Ракурсов эталона» ведёт в основной ряд (S146, T109zc2)
                    show(PreGameScreen.Camera);
                    break;
                case PreGameScreen.Tutorial:
                    show(PreGameScreen.Menu); // уход из обучения иначе, чем по шагам: не отмечается (S80)
                    break;
                case PreGameScreen.Profiles:
                    profileClosed(); // «‹ Главное» и «нет» головой: туда, откуда открыты (S142)
                    break;
                case PreGameScreen.Profile:
                    show(PreGameScreen.Profiles); // «‹ Кто играет» (S147, T109ld)
                    break;
                case PreGameScreen.ProfileEdit:
                    cancelEditor(); // «‹ Профиль», у создания со входа закрытие экранов (S147, T109ld)
                    break;
                case PreGameScreen.ProfileColours:
                    show(PreGameScreen.ProfileEdit); // выбор цвета возвращает на «Изменить» (S147)
                    break;
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    show(PreGameScreen.Profile); // «‹ Профиль» (S147, T109ld)
                    break;
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    show(PreGameScreen.Record); // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
                    break;
            }
        }
    }
}
