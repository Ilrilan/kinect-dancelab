// T111f8sl34: показ итоговой карточки и полосы итогов игрового экрана — подвид вида
// GameChrome (specs/player/player.md, задача T111f8 «Размеры файлов», шаг третий).
// Карточка результатов построена подвидом FinalCard (T111f8sl16), полоса итогов —
// подвидом FinalBand (T111f8sl16); здесь — построение обоих в оверлее, показ и скрытие
// и флаг итогов для правила видимости нижней полосы HUD (T110y1b).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Итоговые элементы игрового экрана (S55, S151, T110y4): карточка результатов
    /// и полоса «Старт»/«К трекам». Показ одиночной игры и вдвоём, правило флага итогов:
    /// с итогами полоса видна, нижняя полоса HUD скрыта правилом вида (UpdateBottomVisibility);
    /// итоговая карточка всегда поверх индикатора позы остановки (S107, T110p).</summary>
    internal sealed class FinalResultsView
    {
        private readonly FinalCard _finalCard = new FinalCard();

        private readonly FinalBand _finalBand = new FinalBand();

        private readonly Action _hideStopPose;

        private readonly Action _updatePausePill;

        private readonly Action _updateBottomVisibility;

        /// <summary>Итоговая карточка показана (S151, T110y4): нижняя полоса HUD скрыта
        /// правилом UpdateBottomVisibility, полоса итогов видна.</summary>
        private bool _finalShown;

        /// <summary>Планшет карточки результатов (S55) — элемент слоя оверлея; видимость
        /// ведут Show (title null — скрыта) и ShowDuo.</summary>
        internal Border Card { get; }

        /// <summary>Корень полосы итогов (S151) — панель целей жестов на итогах; видимость
        /// ведут Show и ShowDuo.</summary>
        internal Grid BandRoot { get; }

        /// <summary>Итоговая карточка показана (S151, T110y4) — для проверок регрессии.</summary>
        internal bool Shown => _finalShown;

        /// <summary>Связь с видом: скрытие индикатора позы остановки (итоговая карточка
        /// поверх индикатора, S107, T110p), обновление таблетки «Пауза» и правило
        /// видимости нижней полосы HUD (T110y1b).</summary>
        internal FinalResultsView(Action hideStopPose, Action updatePausePill, Action updateBottomVisibility)
        {
            _hideStopPose = hideStopPose;
            _updatePausePill = updatePausePill;
            _updateBottomVisibility = updateBottomVisibility;
            Card = _finalCard.Build();
            BandRoot = _finalBand.Build();
        }

        /// <summary>Карточка результатов одиночной игры (S55, бывшее тело GameChrome.ShowFinal):
        /// title null — скрыта; иначе заголовок, число и статистика; bigFontSize — размер
        /// крупного текста (по умолчанию 88, длинное пояснение — меньше). С итогами
        /// показывается и прячется полоса внизу (S151, T110y4).</summary>
        internal void Show(string? title, string? bigText, string? stats, double bigFontSize = 88)
        {
            _hideStopPose(); // итоговая карточка поверх индикатора позы (S107, T110p)
            if (title is null)
            {
                Card.Visibility = Visibility.Collapsed;
                SetBandVisible(false);
                _updatePausePill();
                return;
            }

            _finalCard.SetSingle(title, bigText, stats, bigFontSize);
            Card.Visibility = Visibility.Visible;
            SetBandVisible(true);
            _updatePausePill();
        }

        /// <summary>Карточка результатов игры вдвоём (trial-duel, раздел 4 «Итог», T107d,
        /// бывшее тело GameChrome.ShowFinalDuo): две колонки — имя игрока, «Трек пройден»/
        /// «Трек закончен», итог и статистика каждого, длительность общая; шрифты и отступы —
        /// те же, что у карточки одиночной игры. С итогами показывается полоса внизу (S151).</summary>
        internal void ShowDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
        {
            _hideStopPose(); // итоговая карточка поверх индикатора позы (S107, T110p)
            _finalCard.SetDuo(columns, duration);
            Card.Visibility = Visibility.Visible;
            SetBandVisible(true);
            _updatePausePill();
        }

        /// <summary>Полоса итогов показана или скрыта (S151, T110y4, бывший
        /// GameChrome.SetFinalBandVisible): флаг помнит состояние для правила видимости
        /// нижней полосы HUD (UpdateBottomVisibility, T110y1b).</summary>
        private void SetBandVisible(bool visible)
        {
            _finalShown = visible;
            BandRoot.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            _updateBottomVisibility();
        }

        /// <summary>Раскладка полосы итогов от игровой площади — пересылка подвиду
        /// FinalBand (T111f8sl16).</summary>
        internal void Layout(double width, double height)
            => _finalBand.Layout(width, height);

        /// <summary>Имя игрока в колонке итога вдвоём — для проверок регрессии (T107d).</summary>
        internal string ColumnName(int index) => _finalCard.ColumnName(index);

        /// <summary>Итог игрока в колонке («NN%») — для проверок регрессии (T107d).</summary>
        internal string ColumnBig(int index) => _finalCard.ColumnBig(index);
    }
}
