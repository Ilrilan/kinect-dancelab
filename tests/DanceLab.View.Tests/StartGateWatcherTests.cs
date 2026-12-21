// T111f8h: безоконная проверка чистого типа StartGateWatcher (ожидание начальной позы, S104,
// S105): кадра нет — подсказка «Войдите в кадр целиком» (с именем игрока — с приставкой),
// покрытие ниже минимума — та же подсказка, конечности вне зоны — имена в подсказке, но игрок
// при среднем в мёртвой зоне считается вставшим, среднее вне зоны — не встал и удержание
// обнуляется (после перерыва время считается заново), не все встали — HeldSec = 0, вдвоём —
// от самого позднего начала удержания, Reset — удержание заново. Без WPF и без STA: наблюдатель
// не показывает и не решает ход танца — результат тика возвращается значением (StartGateTick);
// показ надписи, подсказки и полосы, закрытие ожидания и пуск отсчёта остаются во фиче
// (AttemptFeatureTests). Правило имён конечностей — StartGateRuleTests ядра.

using System;
using DanceLab.Core.Canonical;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Ожидание начальной позы без окна (T111f8h): наблюдатель с подставным правилом
    /// покрытия; результат тика проверяется значением, состояние удержания — по HeldSec.</summary>
    public class StartGateWatcherTests
    {
        /// <summary>Начало отсчёта тиков.</summary>
        private static readonly DateTime T0 = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);

        /// <summary>Мёртвая зона по умолчанию TrialParams (0,35 рад).</summary>
        private const double DeadZone = 0.35;

        /// <summary>Ровный кадр: все кости направлены (0,-1,0).</summary>
        private static CanonicalFrame Frame() => TurnedFrame();

        /// <summary>Кадр: все кости направлены (0,-1,0); кости из списка turned повёрнуты на 0,5 рад
        /// вокруг X (покостное отклонение против ровного кадра 0,5 рад).</summary>
        private static CanonicalFrame TurnedFrame(params int[] turned)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                var angle = Array.IndexOf(turned, i) >= 0 ? 0.5 : 0.0;
                bones[i * 3] = 0.0;
                bones[(i * 3) + 1] = -Math.Cos(angle);
                bones[(i * 3) + 2] = Math.Sin(angle);
                valid[i] = true;
            }

            return new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Тик наблюдателя в соло: кадр и имя игрока — в массивах на двух игроков.</summary>
        private static StartGateTick Tick(StartGateWatcher watcher, DateTime now, CanonicalFrame? frame, string? name)
        {
            return watcher.Update(now, Frame(), DeadZone, 1, new CanonicalFrame?[] { frame, null }, new string?[] { name, null });
        }

        /// <summary>Кадра нет (S105): игрок не встал, подсказка «Войдите в кадр целиком» (словарь
        /// trial-labels.md), с именем игрока — с приставкой имени; место сброшено — следующий
        /// «встал» начинает удержание с нуля (в остальном — факт MeanAboveZone_NotReady_HoldRestarts).</summary>
        [Fact]
        public void NoFrame_ResetsAndHints_WithNamePrefix()
        {
            var watcher = new StartGateWatcher(_ => true);
            var tick = Tick(watcher, T0, null, null);
            Assert.False(tick.AllReady);
            Assert.Equal(0.0, tick.HeldSec);
            Assert.Equal(new[] { "Войдите в кадр целиком" }, tick.Hints);

            var named = Tick(watcher, T0, null, "Аня");
            Assert.Equal(new[] { "Аня: Войдите в кадр целиком" }, named.Hints);
        }

        /// <summary>Покрытие ниже минимума (правило покрытия вернуло false, S105): та же подсказка
        /// «Войдите в кадр целиком», игрок не встал.</summary>
        [Fact]
        public void CoverageBelowMinimum_NotReady_PersonHint()
        {
            var watcher = new StartGateWatcher(_ => false);
            var tick = Tick(watcher, T0, Frame(), null);
            Assert.False(tick.AllReady);
            Assert.Equal(0.0, tick.HeldSec);
            Assert.Equal(new[] { "Войдите в кадр целиком" }, tick.Hints);
        }

        /// <summary>Конечность вне мёртвой зоны (S105): имя конечности в подсказке, но при среднем
        /// отклонении в мёртвой зоне игрок считается вставшим (условие «встал» — только среднее
        /// и покрытие); удержание началось этим тиком — HeldSec 0.</summary>
        [Fact]
        public void LimbOutOfZone_Hinted_PlayerStillReady()
        {
            var watcher = new StartGateWatcher(_ => true);
            // одна кость правой руки (uArmR, индекс 1): среднее 0,5 рад / 8 костей = 0,0625 — в зоне
            var tick = Tick(watcher, T0, TurnedFrame(1), null);
            Assert.True(tick.AllReady);
            Assert.Equal(new[] { "Правая рука" }, tick.Hints);
            Assert.Equal(0.0, tick.HeldSec, 5);
        }

        /// <summary>Среднее отклонение выше мёртвой зоны (S104): игрок не встал, удержание
        /// обнуляется; после перерыва время считается заново.</summary>
        [Fact]
        public void MeanAboveZone_NotReady_HoldRestarts()
        {
            var watcher = new StartGateWatcher(_ => true);
            Assert.True(Tick(watcher, T0, Frame(), null).AllReady);
            Assert.Equal(1.0, Tick(watcher, T0.AddSeconds(1), Frame(), null).HeldSec, 5);
            Assert.Equal(2.0, Tick(watcher, T0.AddSeconds(2), Frame(), null).HeldSec, 5);

            // все кости повёрнуты: среднее 0,5 рад > 0,35 — не встал
            Assert.False(Tick(watcher, T0.AddSeconds(3), TurnedFrame(0, 1, 2, 3, 4, 5, 6, 7), null).AllReady);
            Assert.False(Tick(watcher, T0.AddSeconds(4), TurnedFrame(0, 1, 2, 3, 4, 5, 6, 7), null).AllReady);

            // встал снова: удержание с нуля
            Assert.True(Tick(watcher, T0.AddSeconds(5), Frame(), null).AllReady);
            Assert.Equal(0.0, Tick(watcher, T0.AddSeconds(5), Frame(), null).HeldSec, 5);
            Assert.Equal(2.0, Tick(watcher, T0.AddSeconds(7), Frame(), null).HeldSec, 5);
        }

        /// <summary>Не все игроки встали (вдвоём, S104): удержание всех — 0; подсказка — только
        /// по второму игроку.</summary>
        [Fact]
        public void NotAllReady_HeldSecZero()
        {
            var watcher = new StartGateWatcher(_ => true);
            var names = new string?[] { "Аня", "Боря" };
            Assert.True(watcher.Update(T0, Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), Frame() }, names).AllReady);
            Assert.Equal(1.0, watcher.Update(T0.AddSeconds(1), Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), Frame() }, names).HeldSec, 5);

            var tick = watcher.Update(T0.AddSeconds(2), Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), null }, names);
            Assert.False(tick.AllReady);
            Assert.Equal(0.0, tick.HeldSec);
            Assert.Equal(new[] { "Боря: Войдите в кадр целиком" }, tick.Hints);
        }

        /// <summary>Вдвоём все встали (S104): HeldSec от самого позднего начала удержания.</summary>
        [Fact]
        public void DuoAllReady_HeldSecFromLatestStart()
        {
            var watcher = new StartGateWatcher(_ => true);
            var names = new string?[] { "Аня", "Боря" };
            Assert.True(watcher.Update(T0, Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), Frame() }, names).AllReady);

            // Боря нарушает (кадра нет) и возвращается: его удержание началось позднее удержания Ани
            Assert.False(watcher.Update(T0.AddSeconds(1), Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), null }, names).AllReady);
            Assert.True(watcher.Update(T0.AddSeconds(2), Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), Frame() }, names).AllReady);
            var tick = watcher.Update(T0.AddSeconds(4), Frame(), DeadZone, 2, new CanonicalFrame?[] { Frame(), Frame() }, names);
            Assert.True(tick.AllReady);
            Assert.Equal(2.0, tick.HeldSec, 5); // от T0+2 (позднее начало), не от T0
        }

        /// <summary>Reset(): удержание «встал» начинается заново у каждого игрока.</summary>
        [Fact]
        public void Reset_HoldStartsAnew()
        {
            var watcher = new StartGateWatcher(_ => true);
            Assert.True(Tick(watcher, T0, Frame(), null).AllReady);
            Assert.Equal(2.0, Tick(watcher, T0.AddSeconds(2), Frame(), null).HeldSec, 5);

            watcher.Reset();
            Assert.Equal(0.0, Tick(watcher, T0.AddSeconds(3), Frame(), null).HeldSec, 5);
            Assert.Equal(1.0, Tick(watcher, T0.AddSeconds(4), Frame(), null).HeldSec, 5);
        }
    }
}
