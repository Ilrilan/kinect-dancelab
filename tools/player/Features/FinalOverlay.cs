// Features/FinalOverlay.cs — итоговая вуаль (T111f8sl15, задача T111f8 «Размеры файлов»,
// specs/player/architecture.md, правило о размерах файлов): группа ShowFinalOverlay …
// HideFinalOverlayCore (показ итога соло и вдвоём, прятанье, «К трекам») вынесена из
// Features/AttemptFeature.cs слово в слово; фича — владелец связей, входы с прежними именами
// зовут пересылки. Тексты карточек строит FinalCardTexts (T111f8r), показ — через IAttemptFinalView,
// оценка и накопители человека — IAttemptBody, длительность — PlayState, оформление и признак
// игры вдвоём — делегаты, «К трекам» — действие карточки записи (правило 9).
using System;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Итоговая вуаль (T111f8sl15): показ итогового экрана по режиму игры — карточка
    /// соло или две колонки вдвоём, прятанье оверлея и «К трекам»; тела прежних методов фичи
    /// попытки слово в слово.</summary>
    internal sealed class FinalOverlay
    {
        private readonly IAttemptFinalView game;
        private readonly IAttemptBody soloBody;
        private readonly IAttemptDuoRun[] duoPlayers;
        private readonly PlayState state;
        private readonly Func<UiMode> uiModeProvider;
        private readonly Func<bool> duoAttemptOnProvider; // игра вдвоём: host.DuoAttemptOn фичи
        private readonly Action backToLibrary; // «К трекам»: Card.BackToLibrary карточки записи

        /// <summary>Конструктор запоминает переданное (шаблон выноса, п. 2).</summary>
        internal FinalOverlay(IAttemptFinalView game, IAttemptBody soloBody, IAttemptDuoRun[] duoPlayers,
            PlayState state, Func<UiMode> uiModeProvider, Func<bool> duoAttemptOnProvider, Action backToLibrary)
        {
            this.game = game;
            this.soloBody = soloBody;
            this.duoPlayers = duoPlayers;
            this.state = state;
            this.uiModeProvider = uiModeProvider;
            this.duoAttemptOnProvider = duoAttemptOnProvider;
            this.backToLibrary = backToLibrary;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности ---
        private UiMode uiMode => uiModeProvider();
        private AttemptScore? lastScore => soloBody.LastScore;
        private double coverageSum => soloBody.CoverageSum;
        private int coverageCount => soloBody.CoverageCount;
        private double finalDurationSec => state.FinalDurationSec;
        private bool DuoAttemptOn() => duoAttemptOnProvider();
        private void BackToLibrary() => backToLibrary();

        /// <summary>Ядро показа итога по режиму игры (T111f3c1a): вдвоём — две колонки
        /// (duel, T107d), иначе — одиночная карточка; перехода не пишет — зовут вход
        /// и чужая группа (конец носителя).</summary>
        internal void ShowFinalOverlayByMode()
        {
            if (DuoAttemptOn()) { ShowFinalOverlayDuoCore(); } else { ShowFinalOverlayCore(); }
        }

        /// <summary>Ядро итога одиночной игры (T111f3c1a): прежнее тело без перехода; тексты
        /// карточки строит FinalCardTexts.Solo (T111f8r); зовут вход и чужая группа
        /// (конец носителя).</summary>
        private void ShowFinalOverlayCore()
        {
            game.SetFinalLayout(false); // вариант вдвоём не показывать (T107d)
            var score = lastScore;
            var isGame = uiMode == UiMode.Game;
            var (title, total, stats, totalFontSize) = FinalCardTexts.Solo(isGame, score, coverageSum, coverageCount, finalDurationSec);

            game.SetFinalCard(title, total, stats, totalFontSize);
            game.SetFinalCardVisible(!isGame); // в игре карточку рисует игровой слой
            if (isGame && score == null)
            {
                game.ShowFinal(title, total, stats, totalFontSize);
            }
            else
            {
                game.ShowFinal(title, total, stats);
            }

        }

        /// <summary>Ядро итога игры вдвоём (duel, раздел 4 «Итог», T107d): две колонки — в каждой имя
        /// игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые ошибки и
        /// покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока не видели»;
        /// длительность общая. Отладочная карточка показывает те же две колонки. Шрифты и
        /// отступы — те же, что у карточки итога одиночной игры. Перехода нет (T111f3c1a).
        /// Тексты колонок строит FinalCardTexts.Duo (T111f8r).</summary>
        private void ShowFinalOverlayDuoCore()
        {
            var isGame = uiMode == UiMode.Game;
            var (columns, duration) = FinalCardTexts.Duo(duoPlayers, finalDurationSec);
            game.SetFinalDuoCard(columns, duration); // отладочная карточка — те же две колонки
            game.SetFinalLayout(true);
            game.SetFinalCardVisible(!isGame); // в игре карточку рисует игровой слой
            game.ShowFinalDuo(columns, duration);
        }

        /// <summary>«К трекам» итоговой карточки (S151, T110y4): тот же путь в библиотеку, что
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же. Своего перехода
        /// не пишет (T111f3c1a): ядро прятанья — чужая группа, шаг решит следующий вход.</summary>
        internal void FinalToTracks()
        {
            HideFinalOverlayCore(); // своя группа записей — ядро без перехода (T111f3c1a)
            BackToLibrary();
        }

        /// <summary>Ядро прятанья финального экрана (T111f3c1a): прежнее тело без перехода;
        /// зовут вход и чужие группы (рестарт, старт попытки, «К трекам», показ).</summary>
        internal void HideFinalOverlayCore()
        {
            game.SetFinalCardVisible(false); // итог спрятан: отладочная карточка скрыта
            game.ShowFinal(null, null, null);
        }
    }
}
