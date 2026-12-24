// Состояние листания экрана положений паузы (S146, T110y2) — сущность, вынесенная
// из PauseCameraScreens задачей T111f8sd6 («Размеры файлов», specs/player/
// trial-architecture.md): номер страницы, флаг «полоса листаемая», счёт страниц
// по построителю CameraRowsBuilder и границы листания. Без визуального дерева.

namespace PlayerTrial
{
    /// <summary>Состояние листания экрана положений паузы (S146, T110y2; T111f8sd6):
    /// положения страницами по пять (CameraRowsBuilder.PerPage), первая страница при
    /// входе (ResetToFirst), за границей листания страница не меняется (TryTurn).
    /// Полоса «листаемая», когда страниц больше одной (поля 0,113 H). Показ и прогресс
    /// колец индикатора ведёт окно через подвид.</summary>
    internal sealed class PauseCameraPager
    {
        /// <summary>Страница экрана положений паузы с нуля (T110y2).</summary>
        public int Page { get; private set; }

        /// <summary>Листаемая ли полоса экрана положений (страниц больше одной): поля 0,113 H.</summary>
        public bool Paged { get; private set; }

        /// <summary>Число страниц экрана положений паузы (S146, T110y2): положения и
        /// «Ракурсы ›» страницами по пять.</summary>
        public int PagesCount(int positionsCount)
        {
            return (positionsCount + 1 + CameraRowsBuilder.PerPage - 1) / CameraRowsBuilder.PerPage;
        }

        /// <summary>Листание экрана положений паузы (S146, T110y2): шаг −1 или +1,
        /// за границей — ничего (false, страница прежняя).</summary>
        public bool TryTurn(int delta, int pagesCount)
        {
            var page = Page + delta;
            if (page < 0 || page >= pagesCount)
            {
                return false;
            }

            Page = page;
            return true;
        }

        /// <summary>Вход на экран — первая страница (S146, контракт «Листание», T110y2).</summary>
        public void ResetToFirst()
        {
            Page = 0;
        }

        /// <summary>Флаг «листаемая» по числу страниц: страниц больше одной (S146, T110y2).</summary>
        public void UpdatePaged(int pagesCount)
        {
            Paged = pagesCount > 1;
        }
    }
}
