// GameChrome.Overlays.cs — часть GameChrome: пересылки к подвидам наложений (T111f8sl38,
// перенос из GameChrome.cs слово в слово): отсчёт и «Приготовиться», таблетки («Показ»,
// голосовая фраза), индикатор позы остановки и карточка результатов.
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    internal sealed partial class GameChrome
    {
        /// <summary>Карточка результатов — элемент оверлея (подвид FinalResultsView, T111f8sl34):
        /// видимость ведёт подвид показа; читают правило таблетки и частица GameChrome.NoButton.cs
        /// (правило кнопки «Нет»).</summary>
        private Border _finalCard => finalOverlay.Card;

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта — для проверок регрессии (T109m).</summary>
        public FrameworkElement PrepareTextElement => countdown.PrepareText;

        /// <summary>Надпись «Приготовиться» под кольцом отсчёта (S102): пусто или null — скрыта.
        /// Пересылка подвиду CountdownView (T111f8sl24).</summary>
        public void ShowPrepare(string? text)
            => countdown.ShowPrepare(text);

        /// <summary>Индикатор позы остановки показан (S107, T110p) — для тестов и регрессии.</summary>
        public bool StopPoseHoldVisible { get; private set; }

        /// <summary>Число секунд на индикаторе позы остановки (S107, T110p) — для тестов и регрессии.</summary>
        public int StopPoseHoldSeconds { get; private set; }

        /// <summary>Корень плашки индикатора позы остановки (S107, T110p) — для тестов.</summary>
        public FrameworkElement StopPoseHoldRoot { get; private set; } = null!;

        /// <summary>Надпись «Показ» — для проверок регрессии и снимков (T109o2).</summary>
        public FrameworkElement PreviewRoot => previewPill.Root;

        /// <summary>Последняя голосовая фраза на паузе (S88, T82): пусто или null: пластина скрыта.
        /// Пересылка подвиду VoicePhrasePill (T111f8sl34).</summary>
        public void ShowVoicePhrase(string? phrase)
            => voicePill.ShowPhrase(phrase);

        /// <summary>Секунды до паузы на индикаторе позы остановки (S107, trial-dance-flow.md,
        /// T110p): holdSec − heldSec с округлением вверх, минимум 1. Нечисловой аргумент или
        /// не положительный holdSec дают 1. Пересылка подвиду StopPoseHoldView (T111f8sl24).</summary>
        public static int StopPoseSecondsLeft(double heldSec, double holdSec)
            => StopPoseHoldView.SecondsLeft(heldSec, holdSec);

        /// <summary>Индикатор позы остановки (S107, T110p): visible — плашка с силуэтом и числом
        /// секунд по центру игрового экрана, иначе скрыта; без анимации. Зовёт окно каждый тик
        /// распознавания позы; пауза, отсчёт попытки, «Приготовиться», итоговая карточка,
        /// ожидание начальной позы и показ зовут с visible=false. Флаги остаются свойствами
        /// вида, текст и видимость ведёт подвид (T111f8sl24).</summary>
        public void SetStopPoseHold(bool visible, int secondsLeft)
        {
            StopPoseHoldVisible = visible;
            StopPoseHoldSeconds = secondsLeft;
            stopPose.SetVisible(visible, secondsLeft);
        }

        /// <summary>
        /// Отсчёт (S54): null или меньше 1 — скрыт; иначе цифра видна, при смене числа —
        /// анимация масштаба 0.7 → 1.0 за 200 мс. Пересылка подвиду CountdownView
        /// (T111f8sl24).
        /// </summary>
        public void ShowCountdown(int? seconds)
            => countdown.ShowCountdown(seconds);

        /// <summary>Карточка результатов (S55): title null — скрыта; иначе заголовок, число и статистика;
        /// bigFontSize — размер крупного текста (по умолчанию 88, длинное пояснение — меньше).
        /// С итогами показывается и прячется полоса внизу (S151, T110y4); видимость нижней
        /// полосы HUD ведёт UpdateBottomVisibility. Пересылка подвиду FinalResultsView
        /// (T111f8sl34).</summary>
        public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)
            => finalOverlay.Show(title, bigText, stats, bigFontSize);

        /// <summary>Итоговая карточка показана (S151, T110y4) — для проверок регрессии
        /// (подвид FinalResultsView, T111f8sl34).</summary>
        public bool FinalShown => finalOverlay.Shown;
    }
}
