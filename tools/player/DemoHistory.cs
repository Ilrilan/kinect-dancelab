// T103d2a: демонстрационная история попыток для снимков состояний --game-state
// profile-history (и profile-recommend, T103d2b). Живёт в памяти, рабочий файл
// истории не читается и не меняется (history, раздел 7, S12).
// Спека: specs/player/history.md.

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Демонстрационная история попыток (history, раздел 7): 22 попытки за последние
    /// 30 дней по шести танцам двух стилей (Локинг и Брейк), чтобы сработали все пять правил
    /// рекомендаций раздела 4, а третий стиль каталога (Балетный джаз) остался без попыток
    /// для правила «стиль ещё не пробовали». Все идентификаторы — записи каталога игры
    /// с импортированными эталонами (data/derived/trial/&lt;seq&gt;.canonical.json). Ни одна
    /// попытка не приходится на сегодняшнюю дату: правила не предлагают танец, танцеванный
    /// сегодня, а времена считаются от текущей даты при каждом Build.
    /// </summary>
    internal static class DemoHistory
    {
        /// <summary>Покрытие демо-попыток — одинаковое правдоподобное среднее.</summary>
        private const double Coverage = 0.8;

        /// <summary>Длительность демо-попыток по часам трека, секунды.</summary>
        private const double Sec = 90.0;

        /// <summary>Скорость демо-попыток.</summary>
        private const double Speed = 1.0;

        /// <summary>
        /// Демонстрационная история в памяти (на диск не пишется). Раскладка по правилам:
        /// «Базовая связка 5» Локинг — рост, последняя 0.71 ниже 0.85 и выше предыдущей
        /// (правило «есть прогресс»); «Базовая связка 2» Локинг — лучшая 0.52 ниже 0.85,
        /// последняя попытка 10 дней назад (правило «давно не танцевали»); «Базовая связка 1»
        /// и «Продвинутая связка 5» — три последние попытки не ниже 0.85 (правило «связка
        /// получилась», следующая ступень есть в каталоге); «Продвинутая связка 3» Брейк —
        /// 7 грубых ошибок в последней попытке (правило «много грубых ошибок»); Балетный джаз
        /// без попыток (правило «стиль ещё не пробовали»).
        /// </summary>
        public static IReadOnlyList<AttemptRecord> Build(IClock? clock = null)
        {
            var utcNow = (clock ?? SystemClock.Instance).UtcNow; // одно показание часов на весь набор
            var attempts = new List<AttemptRecord>();

            // Базовая связка 5 · Локинг: пять оконченных попыток с ростом; последний танец — вчера,
            // поэтому танец первый в выборе и его выбирает снимок profile-history
            Add(attempts, utcNow, "gLO_sBM_cAll_d14_mLO5_ch01", "LO", "basic", "5", 21, 20, 0.52, 3, true);
            Add(attempts, utcNow, "gLO_sBM_cAll_d14_mLO5_ch01", "LO", "basic", "5", 14, 20, 0.55, 2, true);
            Add(attempts, utcNow, "gLO_sBM_cAll_d14_mLO5_ch01", "LO", "basic", "5", 7, 20, 0.60, 2, true);
            Add(attempts, utcNow, "gLO_sBM_cAll_d14_mLO5_ch01", "LO", "basic", "5", 2, 19, 0.66, 1, true);
            Add(attempts, utcNow, "gLO_sBM_cAll_d14_mLO5_ch01", "LO", "basic", "5", 1, 20, 0.71, 1, true);

            // Базовая связка 2 · Локинг: лучшая 0.52 ниже цели, последняя оконченная 10 дней назад;
            // средняя попытка не окончена — серый столбик рисунка итогов
            Add(attempts, utcNow, "gLO_sBM_cAll_d13_mLO2_ch01", "LO", "basic", "2", 24, 20, 0.52, 3, true);
            Add(attempts, utcNow, "gLO_sBM_cAll_d13_mLO2_ch01", "LO", "basic", "2", 17, 20, 0.46, 4, false);
            Add(attempts, utcNow, "gLO_sBM_cAll_d13_mLO2_ch01", "LO", "basic", "2", 10, 20, 0.44, 4, true);

            // Базовая связка 1 · Брейк: три последние не ниже 0.85 — следующая ступень,
            // продвинутая связка 1 Брейка, есть в каталоге
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR1_ch01", "BR", "basic", "1", 15, 19, 0.70, 3, true);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR1_ch01", "BR", "basic", "1", 9, 19, 0.86, 2, true);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR1_ch01", "BR", "basic", "1", 5, 19, 0.88, 1, true);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR1_ch01", "BR", "basic", "1", 3, 19, 0.90, 1, true);

            // Продвинутая связка 3 · Брейк: 7 грубых ошибок в последней оконченной попытке —
            // следующая ступень, базовая связка 3 Брейка, есть в каталоге
            Add(attempts, utcNow, "gBR_sFM_cAll_d04_mBR3_ch04", "BR", "advanced", "3", 16, 21, 0.62, 4, true);
            Add(attempts, utcNow, "gBR_sFM_cAll_d04_mBR3_ch04", "BR", "advanced", "3", 11, 21, 0.58, 5, false);
            Add(attempts, utcNow, "gBR_sFM_cAll_d04_mBR3_ch04", "BR", "advanced", "3", 6, 21, 0.60, 7, true);

            // Продвинутая связка 5 · Локинг: три последние не ниже 0.85 — следующая ступень,
            // полный танец Локинга, есть в каталоге (motorica)
            Add(attempts, utcNow, "gLO_sFM_cAll_d13_mLO5_ch06", "LO", "advanced", "5", 12, 18, 0.86, 2, true);
            Add(attempts, utcNow, "gLO_sFM_cAll_d13_mLO5_ch06", "LO", "advanced", "5", 8, 18, 0.88, 1, true);
            Add(attempts, utcNow, "gLO_sFM_cAll_d13_mLO5_ch06", "LO", "advanced", "5", 4, 18, 0.90, 1, true);

            // Базовая связка 2 · Брейк: ещё один танец с прогрессом; одна неоконченная попытка
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR2_ch01", "BR", "basic", "2", 20, 21, 0.60, 3, true);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR2_ch01", "BR", "basic", "2", 13, 21, 0.58, 3, false);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR2_ch01", "BR", "basic", "2", 6, 20, 0.62, 2, true);
            Add(attempts, utcNow, "gBR_sBM_cAll_d04_mBR2_ch01", "BR", "basic", "2", 2, 21, 0.64, 2, true);

            return attempts;
        }

        /// <summary>Дописывает попытку: время — daysAgo дней назад в hour:00 местного времени,
        /// переводится в UTC, как в файле истории; title — название стиля, каким его показывает
        /// карточка записи связки.</summary>
        private static void Add(List<AttemptRecord> attempts, DateTime utcNow, string seq, string style, string level,
            string typeNo, int daysAgo, int hour, double total, int errors, bool done)
        {
            var local = LocalStamp.FromUtc(utcNow).Date.AddDays(-daysAgo).AddHours(hour);
            attempts.Add(new AttemptRecord(
                local.ToUniversalTime(), seq, style, level, typeNo,
                style == "LO" ? "Локинг" : "Брейк",
                total, errors, Coverage, Sec, Speed, done));
        }
    }
}
