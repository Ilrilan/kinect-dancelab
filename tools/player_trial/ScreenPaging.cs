// ScreenPaging.cs — листание страниц экранов до игры (T111f8pgn1): есть ли листаемый
// список на текущем экране, границы листания, переворот и сброс страниц при показе.
// Вынесено из PreGameChrome.Navigation.cs (specs/player/trial-architecture.md): перенос
// свойств и методов группы «листание» слово в слово; экран, счётчики страниц, числа
// страниц и перевороты окно отдаёт поверхностью IScreenPagingHost, реализуя её явно
// (образец ILoginRitualCount, T111f8lf1).

using DanceLab.Core.Flow;

namespace PlayerTrial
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

        public ScreenPaging(IScreenPagingHost host)
        {
            this.host = host;
        }
        /// <summary>Есть ли листаемый список на текущем экране (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; листаемому нужны
        /// поля 0,113 H и индикатор (у «Записей», «Истории» и «Что потренировать» — на высоте
        /// ряда карточек).</summary>
        public bool HasPages
        {
            get
            {
                switch (host.CurrentScreen)
                {
                    case PreGameScreen.Styles:
                    case PreGameScreen.Camera:
                    case PreGameScreen.Profiles:
                    case PreGameScreen.Records:
                    case PreGameScreen.History:
                    case PreGameScreen.NextUp:
                        return true;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Есть ли следующая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnForward
        {
            get
            {
                switch (host.CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return host.StylesPage < host.CountStylesPages() - 1;
                    case PreGameScreen.Camera:
                        return host.CameraPage < host.CountCameraPages() - 1;
                    case PreGameScreen.Profiles:
                        return host.ProfilesPage < host.CountProfilesPages() - 1;
                    case PreGameScreen.Records:
                        return host.RecordsPage < host.PageCount() - 1;
                    case PreGameScreen.History:
                        return host.HistoryPage < (host.HistoryCount + host.ListRowsPerPage - 1) / host.ListRowsPerPage - 1;
                    case PreGameScreen.NextUp:
                        return host.NextUpPage < (host.RecommendationsCount + host.ListRowsPerPage - 1) / host.ListRowsPerPage - 1;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Есть ли предыдущая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnBackward
        {
            get
            {
                switch (host.CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return host.StylesPage > 0;
                    case PreGameScreen.Camera:
                        return host.CameraPage > 0;
                    case PreGameScreen.Profiles:
                        return host.ProfilesPage > 0;
                    case PreGameScreen.Records:
                        return host.RecordsPage > 0;
                    case PreGameScreen.History:
                        return host.HistoryPage > 0;
                    case PreGameScreen.NextUp:
                        return host.NextUpPage > 0;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Листание листаемого списка текущего экрана (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; шаг −1 или +1.
        /// Событие переворота от листания у края и листание голосом (T110x2).</summary>
        public void TurnPage(int delta)
        {
            switch (host.CurrentScreen)
            {
                case PreGameScreen.Styles:
                    host.TurnStylesPage(delta);
                    break;
                case PreGameScreen.Camera:
                    host.TurnCameraPage(delta);
                    break;
                case PreGameScreen.Profiles:
                    host.TurnProfilesPage(delta);
                    break;
                case PreGameScreen.Records:
                    host.TurnRecordsPage(delta);
                    break;
                case PreGameScreen.History:
                    host.TurnHistoryPage(delta);
                    break;
                case PreGameScreen.NextUp:
                    host.TurnNextUpPage(delta);
                    break;
            }
        }
        /// <summary>Сброс страниц при показе экрана (S142, S146, S147): вход на листаемый
        /// экран открывает первую страницу (контракт «Листание»); порядок блоков прежний
        /// (перенос из Show, T111f8pgn1).</summary>
        public void ResetOnShow(PreGameScreen screen)
        {
            if (screen == PreGameScreen.Styles)
            {
                host.StylesPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            if (screen == PreGameScreen.Records)
            {
                host.RecordsPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            if (screen == PreGameScreen.Profiles)
            {
                host.ProfilesPage = 0; // вход на экран — первая страница (S147, контракт «Листание»)
            }

            if (screen == PreGameScreen.Camera)
            {
                host.CameraPage = 0; // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            }

            if (screen == PreGameScreen.History)
            {
                host.HistoryPage = 0;
            }

            if (screen == PreGameScreen.NextUp)
            {
                host.NextUpPage = 0;
            }
        }
    }
}
