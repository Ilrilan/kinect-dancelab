// ScreenPaging.cs — листание страниц экранов до игры (T111f8pgn1): есть ли листаемый
// список на текущем экране, границы листания, переворот и сброс страниц при показе.
// Листаемость берётся из таблицы ScreenTable (T112s-a2, specs/player/architecture.md,
// принцип 7: список экранов живёт один раз); страничные операции (чтение и сброс страницы,
// переворот, число страниц) сведены в одну карту PageOpsByScreen вместо четырёх
// переключателей по экрану. Вынесено из PreGameChrome.Navigation.cs
// (specs/player/architecture.md): перенос свойств и методов группы «листание»; экран,
// счётчики страниц, числа страниц и перевороты окно отдаёт поверхностью IScreenPagingHost,
// реализуя её явно (образец ILoginRitualCount, T111f8lf1).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для листания (T111f8pgn1): текущий экран, счётчики
    /// страниц, числа страниц и перевороты; PreGameChrome реализует явно.</summary>
    internal interface IScreenPagingHost
    {
        /// <summary>Экран, показанный сейчас.</summary>
        PreGameScreen CurrentScreen { get; }
        int StylesPage { get; set; }
        int RecordsPage { get; set; }
        int ProfilesPage { get; set; }
        int CameraPage { get; set; }
        int HistoryPage { get; set; }
        int NextUpPage { get; set; }
        int CountStylesPages();
        int CountCameraPages();
        int CountProfilesPages();
        int PageCount();
        /// <summary>Число записей истории.</summary>
        int HistoryCount { get; }
        /// <summary>Число рекомендаций «Что потренировать».</summary>
        int RecommendationsCount { get; }
        int ListRowsPerPage { get; }
        void TurnStylesPage(int delta);
        void TurnRecordsPage(int delta);
        void TurnProfilesPage(int delta);
        void TurnCameraPage(int delta);
        void TurnHistoryPage(int delta);
        void TurnNextUpPage(int delta);
    }

    /// <summary>Листание страниц экранов до игры (T110y2, S149; T110y3a): «Стиль»,
    /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; состояние
    /// и операции окна приходят поверхностью IScreenPagingHost.</summary>
    internal sealed class ScreenPaging
    {
        /// <summary>Окно: экран, счётчики страниц, числа страниц и перевороты.</summary>
        private readonly IScreenPagingHost host;

        /// <summary>Страничные операции листаемого экрана (T112s-a2): чтение и сброс страницы,
        /// переворот и число страниц; набор экранов в карте совпадает с листаемыми
        /// в ScreenTable (Pageable), сверяет тест PageOpsByScreen_KeysMatchTablePageable.</summary>
        internal sealed class PageOps
        {
            public PageOps(Func<IScreenPagingHost, int> page, Action<IScreenPagingHost, int> setPage,
                Action<IScreenPagingHost, int> turn, Func<IScreenPagingHost, int> pageCount)
            {
                Page = page;
                SetPage = setPage;
                Turn = turn;
                PageCount = pageCount;
            }

            public Func<IScreenPagingHost, int> Page { get; }
            public Action<IScreenPagingHost, int> SetPage { get; }
            public Action<IScreenPagingHost, int> Turn { get; }
            public Func<IScreenPagingHost, int> PageCount { get; }
        }

        /// <summary>Карта страничных операций по листаемым экранам (T110y2, S149; T110y3a):
        /// у «Записей» и «Что потренировать» число страниц считает окно (PageCount,
        /// RecommendationsCount), у «Истории» — формуле по HistoryCount, у остальных —
        /// методы окна.</summary>
        internal static readonly Dictionary<PreGameScreen, PageOps> PageOpsByScreen =
            new Dictionary<PreGameScreen, PageOps>
            {
                [PreGameScreen.Styles] = new PageOps(h => h.StylesPage, (h, p) => h.StylesPage = p,
                    (h, d) => h.TurnStylesPage(d), h => h.CountStylesPages()),
                [PreGameScreen.Camera] = new PageOps(h => h.CameraPage, (h, p) => h.CameraPage = p,
                    (h, d) => h.TurnCameraPage(d), h => h.CountCameraPages()),
                [PreGameScreen.Profiles] = new PageOps(h => h.ProfilesPage, (h, p) => h.ProfilesPage = p,
                    (h, d) => h.TurnProfilesPage(d), h => h.CountProfilesPages()),
                [PreGameScreen.Records] = new PageOps(h => h.RecordsPage, (h, p) => h.RecordsPage = p,
                    (h, d) => h.TurnRecordsPage(d), h => h.PageCount()),
                [PreGameScreen.History] = new PageOps(h => h.HistoryPage, (h, p) => h.HistoryPage = p,
                    (h, d) => h.TurnHistoryPage(d),
                    h => (h.HistoryCount + h.ListRowsPerPage - 1) / h.ListRowsPerPage),
                [PreGameScreen.NextUp] = new PageOps(h => h.NextUpPage, (h, p) => h.NextUpPage = p,
                    (h, d) => h.TurnNextUpPage(d),
                    h => (h.RecommendationsCount + h.ListRowsPerPage - 1) / h.ListRowsPerPage),
            };

        public ScreenPaging(IScreenPagingHost host)
        {
            this.host = host;
        }

        /// <summary>Есть ли листаемый список на текущем экране (T110y2, S149; T110y3a):
        /// признак листаемости из таблицы ScreenTable (T112s-a2); листаемому нужны
        /// поля 0,113 H и индикатор (у «Записей», «Истории» и «Что потренировать» — на высоте
        /// ряда карточек).</summary>
        public bool HasPages
        {
            get { return ScreenTable.Describe(host.CurrentScreen).Pageable; }
        }

        /// <summary>Есть ли следующая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnForward
        {
            get
            {
                PageOps ops;
                if (!PageOpsByScreen.TryGetValue(host.CurrentScreen, out ops))
                {
                    return false;
                }

                return ops.Page(host) < ops.PageCount(host) - 1;
            }
        }

        /// <summary>Есть ли предыдущая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnBackward
        {
            get
            {
                PageOps ops;
                if (!PageOpsByScreen.TryGetValue(host.CurrentScreen, out ops))
                {
                    return false;
                }

                return ops.Page(host) > 0;
            }
        }

        /// <summary>Листание листаемого списка текущего экрана (T110y2, S149; T110y3a): шаг −1 или +1.
        /// Событие переворота от листания у края и листание голосом (T110x2).</summary>
        public void TurnPage(int delta)
        {
            PageOps ops;
            if (PageOpsByScreen.TryGetValue(host.CurrentScreen, out ops))
            {
                ops.Turn(host, delta);
            }
        }

        /// <summary>Сброс страниц при показе экрана (S142, S146, S147): вход на листаемый
        /// экран открывает первую страницу (контракт «Листание»), один SetPage(host, 0)
        /// по карте PageOpsByScreen (T112s-a2; перенос из Show, T111f8pgn1).</summary>
        public void ResetOnShow(PreGameScreen screen)
        {
            PageOps ops;
            if (PageOpsByScreen.TryGetValue(screen, out ops))
            {
                ops.SetPage(host, 0);
            }
        }
    }
}
