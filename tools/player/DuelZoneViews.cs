// T111f8sl34: строки зон и подсказки «игрока не видно» игрового экрана — подвид вида
// GameChrome (specs/player/player.md, задача T111f8 «Размеры файлов», шаг третий):
// строка «имя NN%» над зоной в игре вдвоём (trial-duel, S5-S6, T107e) и подсказка
// «игрока не видно» (trial-duel, S8, T107f). Построение, заполнение и показ — здесь;
// размещение элементов в панелях зон ведёт окно.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace DanceLab.Player
{
    /// <summary>Индикаторы зон игрового экрана вдвоём (trial-duel, S5-S8, T107e, T107f):
    /// строки «имя NN%» над зонами — имя цветом текста, процент цветом и начертанием
    /// процента шапки; той же строкой, деталей («итог», «ошибки») нет; без оценки —
    /// прочерк. Подсказки «игрока не видно» — таблетки того же стиля, что «Пауза»
    /// в оверлее.</summary>
    internal sealed class DuelZoneViews
    {
        private readonly TextBlock[] _zoneScores = new TextBlock[2];

        private readonly Border[] _zoneHints = new Border[2];

        /// <summary>Построение: строки зон пустые (без оценки — прочерк), подсказки скрыты.</summary>
        public DuelZoneViews()
        {
            for (var i = 0; i < _zoneScores.Length; i++)
            {
                _zoneScores[i] = new TextBlock
                {
                    FontSize = 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                SetZoneScore(i, string.Empty, false, 0);
                _zoneHints[i] = MakeZoneHint();
            }
        }

        /// <summary>Подсказка «игрока не видно» в зоне (trial-duel, S8, T107f): таблетка того же
        /// стиля, что «Пауза» в оверлее; размещается в панели зоны окном, по умолчанию скрыта.</summary>
        private static Border MakeZoneHint()
        {
            var hint = GameStyle.MakePlate();
            hint.Padding = new Thickness(14, 6, 14, 6);
            hint.HorizontalAlignment = HorizontalAlignment.Center;
            hint.VerticalAlignment = VerticalAlignment.Bottom;
            hint.Margin = new Thickness(0, 0, 0, 12);
            hint.IsHitTestVisible = false;
            hint.Child = GameStyle.MakeText("игрока не видно", 15, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            hint.Visibility = Visibility.Collapsed;
            return hint;
        }

        /// <summary>Строка «имя NN%» над зоной игрового экрана вдвоём (trial-duel, S5-S6, T107e):
        /// имя цветом текста, бегущий процент цветом и начертанием процента шапки, одной строкой;
        /// без оценки — прочерк. Деталей («итог», «ошибки») у строки зоны нет.</summary>
        public void SetZoneScore(int index, string name, bool hasScore, double running01)
        {
            var percent = hasScore
                ? Math.Round(running01 * 100).ToString(CultureInfo.InvariantCulture) + "%"
                : "—";
            var block = _zoneScores[index];
            block.Inlines.Clear();
            block.Inlines.Add(new Run(name)
            {
                Foreground = GameStyle.Solid(GameStyle.TextColor),
                FontWeight = FontWeights.SemiBold,
            });
            block.Inlines.Add(new Run(" " + percent)
            {
                Foreground = GameStyle.Solid(GameStyle.ScoreColor),
                FontWeight = FontWeights.Bold,
            });
        }

        /// <summary>Текст строки зоны «имя NN%» — для проверок регрессии (T107e).</summary>
        public string ZoneScoreLine(int index) => _zoneScores[index].Text;

        /// <summary>Элемент строки зоны для размещения над холстом зоны (T107e).</summary>
        public FrameworkElement ZoneScoreElement(int index) => _zoneScores[index];

        /// <summary>Подсказка зоны «игрока не видно» (trial-duel, S8, T107f): показывается,
        /// когда тела места нет дольше секунды, убирается при возврате тела.</summary>
        public void SetZoneLost(int index, bool lost)
        {
            _zoneHints[index].Visibility = lost ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Элемент подсказки зоны для размещения в панели зоны (T107f).</summary>
        public FrameworkElement ZoneHintElement(int index) => _zoneHints[index];
    }
}
