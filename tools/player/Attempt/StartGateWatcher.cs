// Attempt/StartGateWatcher.cs — сущность «ожидание начальной позы» (S104, S105, T111f8h,
// specs/player/architecture.md, раздел «Размеры и размещение», правило о выделенных
// сущностях). Чистый тип: без WPF, без видов и окна — получает кадры на тике и возвращает
// результат значением (StartGateTick). Показ надписи, подсказки и полосы, закрытие ожидания
// и пуск отсчёта — решения о ходе танца, они остаются во фиче (Features/AttemptFeature.cs):
// та же последовательность вызовов, что до выноса. Имена конечностей вне мёртвой зоны —
// чистое правило в ядре (DanceLab.Core.Play.StartGateRule).
using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;

namespace DanceLab.Player
{
    /// <summary>Результат одного тика наблюдателя.</summary>
    internal readonly struct StartGateTick
    {
        /// <summary>Тик возвращает значение с полями; конструктор вместо инициализатора —
        /// поля readonly-структуры только для записи в конструкторе (как StopPoseTick).</summary>
        public StartGateTick(bool allReady, double heldSec, IReadOnlyList<string> hints)
        {
            AllReady = allReady;
            HeldSec = heldSec;
            Hints = hints;
        }

        public readonly bool AllReady;               // все игроки стоят в начальной позе непрерывно с какого-то момента
        public readonly double HeldSec;              // удержание всех игроков, секунды: от самого позднего начала удержания; 0, если не все встали
        public readonly IReadOnlyList<string> Hints; // строки подсказки: по одной на игрока с замечанием
    }

    /// <summary>Сущность «ожидание начальной позы» (S104-S105): непрерывное удержание каждого
    /// игрока, строки подсказки, время удержания всех игроков. Чистый тип: не показывает и
    /// не решает ход танца — результат тика возвращает значением.</summary>
    internal sealed class StartGateWatcher
    {
        /// <summary>Надпись, когда человека нет в кадре или его костей меньше минимума (S104, словарь).</summary>
        private const string StartGateNoPersonHint = "Войдите в кадр целиком";

        private readonly Func<AttemptComparison, bool> coverageOk; // правило покрытия — от фичи (CoverageOk)
        private readonly DateTime?[] readySince = { null, null }; // с какого мгновения игрок непрерывно в позе

        /// <summary>Буферы тика в собственности наблюдателя (T111f8ad): по игроку, тот же
        /// экземпляр от тика к тику — без выделения памяти на тик. Свойства только для чтения
        /// массивов: тик фичи заполняет их как прежде, наблюдатель читает.</summary>
        internal CanonicalFrame?[] TickFrames { get; }
        internal string?[] TickNames { get; }

        internal StartGateWatcher(Func<AttemptComparison, bool> coverageOk)
        {
            this.coverageOk = coverageOk;
            TickFrames = new CanonicalFrame?[2]; // переиспользуемые массивы тика ожидания: два игрока
            TickNames = new string?[2];
        }

        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        internal void Reset()
        {
            for (var i = 0; i < readySince.Length; i++)
            {
                readySince[i] = null;
            }
        }

        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): сравнивает кадр каждого игрока (IAttemptBody.LastFrame
        /// из UpdateLive; без сенсора — синтетический кадр startGateDemoFrame) с позой start = track.Sample(0).
        /// «Встал»: MeanDeviationRad не больше мёртвой зоны ScoringParams.DeadZone и покрытие не меньше
        /// минимума (правило покрытия от фичи), непрерывно у каждого игрока. Человека нет в кадре или
        /// покрытие ниже минимума — подсказка «Войдите в кадр целиком»; иначе — имена конечностей
        /// с отклонением больше мёртвой зоны, не больше трёх, с приставкой имени игрока. Все игроки
        /// обходятся без прерывания по первому «не встал»: подсказки собираются со всех.
        /// </summary>
        internal StartGateTick Update(DateTime nowUtc, CanonicalFrame start, double deadZone, int players,
            IReadOnlyList<CanonicalFrame?> frames, IReadOnlyList<string?> names)
        {
            var hints = new List<string>();
            var allReady = true;
            for (var i = 0; i < players; i++)
            {
                allReady &= PlayerReady(frames[i], start, nowUtc, deadZone, i, names[i], hints);
            }

            if (!allReady)
            {
                return new StartGateTick(allReady: false, heldSec: 0.0, hints: hints);
            }

            // условие держится у всех: отсчитываем от самого позднего начала удержания
            var heldSec = (nowUtc - readySince.Where(s => s.HasValue).Max()!.Value).TotalSeconds;
            return new StartGateTick(allReady: true, heldSec: heldSec, hints: hints);
        }

        /// <summary>Состояние одного игрока в ожидании (S104-S105): сравнение с Sample(0), счёт
        /// непрерывного удержания с нуля; строка подсказки игрока идёт в hints. false — ещё не встал.
        /// Условие «встал» — только среднее и покрытие (S104); несовпадение отдельной конечности
        /// подсказкой не мешает удержанию, если среднее в мёртвой зоне.</summary>
        private bool PlayerReady(CanonicalFrame? frame, CanonicalFrame start, DateTime now,
            double deadZone, int index, string? name, List<string> hints)
        {
            string Prefix() => name == null ? string.Empty : name + ": ";
            if (frame == null)
            {
                readySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var comparison = AttemptComparer.Compare(start, frame);
            if (!coverageOk(comparison))
            {
                // валидных костей меньше минимума: игрока видно не целиком (S105)
                readySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var limbs = StartGateRule.MismatchedLimbs(comparison, deadZone);
            if (limbs.Count > 0)
            {
                hints.Add(Prefix() + string.Join(", ", limbs)); // подсказка костью за костью (S105)
            }

            if (comparison.MeanDeviationRad > deadZone)
            {
                readySince[index] = null; // условие нарушено: удержание с нуля (S104)
                return false;
            }

            readySince[index] ??= now; // непрерывное удержание: нарушение выше сбрасывает
            return true;
        }
    }
}
