// T111f8i: безоконная проверка чистого типа BodyCalibration (калибровка тела, S61): Reset —
// сбор заново, окно CalibrationSeconds — результат пуст, но длины копятся, кадр с тем же
// временем не копится второй раз, по истечении окна — медианы и фиксация (длина ноги = бедро
// + голень, словарь с ногами и руками), руки не выучились — в словаре только ноги и нули
// в результате, вырожденное окно — результата нет и сбор перезапущен, после готовности
// Collect ничего не меняет, медиана объединения двух списков. Без WPF и без STA: тип никого
// не показывает и ходом танца не распоряжается — применение результата остаётся во фиче
// (AttemptFeatureTests).

using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Калибровка тела без окна (T111f8i): буферы и готовность проверяются через
    /// возвращённый результат Collect и открытые члены типа.</summary>
    public class BodyCalibrationTests
    {
        /// <summary>Начало окон сбора (nowUtc — параметр Collect).</summary>
        private static readonly DateTime T0 = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);

        /// <summary>Длины конечностей кадра: руки и ноги задаются отдельно.</summary>
        private static Dictionary<string, LimbLengths> Lengths(double armUpper, double armLower, double thigh, double shin)
        {
            var lengths = new Dictionary<string, LimbLengths>();
            if (armUpper > 0)
            {
                lengths["ArmLeft"] = new LimbLengths(armUpper, armLower);
                lengths["ArmRight"] = new LimbLengths(armUpper, armLower);
            }

            if (thigh > 0)
            {
                lengths["LegLeft"] = new LimbLengths(thigh, shin);
                lengths["LegRight"] = new LimbLengths(thigh, shin);
            }

            return lengths;
        }

        /// <summary>Кадр сбора: время кадра = номер секунды от T0 (уникален — дедуп не режет).</summary>
        private static CalibrationResult? Collect(BodyCalibration cal, int second, double armUpper, double armLower, double thigh, double shin)
        {
            return cal.Collect(Lengths(armUpper, armLower, thigh, shin), second, T0.AddSeconds(second));
        }

        /// <summary>Полное окно с руками и ногами: три кадра, третий закрывает окно.</summary>
        private static CalibrationResult CalibrateFull(BodyCalibration cal)
        {
            Assert.Null(Collect(cal, 0, 0.30, 0.25, 0.50, 0.45));
            Assert.Null(Collect(cal, 2, 0.30, 0.25, 0.50, 0.45));
            var done = Collect(cal, 5, 0.30, 0.25, 0.50, 0.45);
            Assert.NotNull(done);
            return done!.Value;
        }

        [Fact]
        public void Reset_ClearsState_NextCollectStartsFresh()
        {
            // до сбора: не готово, словаря нет, длина ноги 0
            var cal = new BodyCalibration();
            Assert.False(cal.Calibrated);
            Assert.Null(cal.Bones);
            Assert.Equal(0, cal.LegM);

            // зафиксировали, сбросили — снова не готово
            CalibrateFull(cal);
            Assert.True(cal.Calibrated);
            cal.Reset();
            Assert.False(cal.Calibrated);
            Assert.Null(cal.Bones);
            Assert.Equal(0, cal.LegM);

            // следующий сбор заново: медианы только по новым кадрам (0.40/0.30 — LegM 0.70;
            // остаток старых буферов 0.50/0.45 дал бы медиану 0.45 и LegM 0.75)
            Assert.Null(Collect(cal, 10, 0, 0, 0.40, 0.30));
            Assert.Null(Collect(cal, 11, 0, 0, 0.40, 0.30));
            var done = Collect(cal, 15, 0, 0, 0.40, 0.30);
            Assert.NotNull(done);
            Assert.Equal(0.70, cal.LegM, 10);
        }

        [Fact]
        public void BeforeWindow_ResultEmpty_LengthsAccumulate()
        {
            var cal = new BodyCalibration();
            // первые два кадра — окно не прошло: результата нет
            Assert.Null(Collect(cal, 0, 0, 0, 0.40, 0.30));
            Assert.Null(Collect(cal, 2, 0, 0, 0.40, 0.30));
            Assert.False(cal.Calibrated);

            // окно закрылось: бедро — медиана накопленных трёх кадров 0.40/0.40/0.50 = 0.40
            // (без накопления было бы 0.50 и LegM 0.80)
            var done = Collect(cal, 5, 0, 0, 0.50, 0.30);
            Assert.NotNull(done);
            Assert.Equal(0.70, done!.Value.LegM, 10);
            Assert.True(cal.Calibrated);
        }

        [Fact]
        public void SameDeviceTimeUs_NotCollectedTwice()
        {
            var cal = new BodyCalibration();
            Assert.Null(Collect(cal, 0, 0, 0, 0.50, 0.45));

            // тот же deviceTimeUs — кадр не копится (второй раз вернулся пуст)
            Assert.Null(Collect(cal, 0, 0, 0, 0.90, 0.45));

            // закрывающий кадр: бедро — медиана 0.50/0.70 = 0.60 (если бы 0.90 скопился — 0.70)
            var done = Collect(cal, 5, 0, 0, 0.70, 0.45);
            Assert.NotNull(done);
            Assert.Equal(1.05, done!.Value.LegM, 10); // 0.60 + 0.45
        }

        [Fact]
        public void AfterWindow_LegsAndArms_InDictionary()
        {
            var cal = new BodyCalibration();
            var done = CalibrateFull(cal);

            Assert.True(cal.Calibrated);
            Assert.Equal(0.95, done.LegM, 10);  // бедро 0.50 + голень 0.45
            Assert.Equal(0.95, cal.LegM, 10);
            Assert.Equal(0.30, done.UpperArm, 10);
            Assert.Equal(0.25, done.LowerArm, 10);

            var bones = cal.Bones!;
            Assert.Equal(4, bones.Count);
            Assert.Equal(0.50, bones["LegLeft"].Upper, 10);
            Assert.Equal(0.45, bones["LegLeft"].Lower, 10);
            Assert.Equal(0.50, bones["LegRight"].Upper, 10);
            Assert.Equal(0.45, bones["LegRight"].Lower, 10);
            Assert.Equal(0.30, bones["ArmLeft"].Upper, 10);
            Assert.Equal(0.25, bones["ArmLeft"].Lower, 10);
            Assert.Equal(0.30, bones["ArmRight"].Upper, 10);
            Assert.Equal(0.25, bones["ArmRight"].Lower, 10);
        }

        [Fact]
        public void ArmsNotLearned_DictionaryOnlyLegs_ResultArmsZero()
        {
            var cal = new BodyCalibration();
            Assert.Null(Collect(cal, 0, 0, 0, 0.50, 0.45));
            Assert.Null(Collect(cal, 2, 0, 0, 0.50, 0.45));
            var done = Collect(cal, 5, 0, 0, 0.50, 0.45);

            Assert.NotNull(done);
            Assert.Equal(0, done!.Value.UpperArm);  // руки не выучились — нули в результате
            Assert.Equal(0, done.Value.LowerArm);
            Assert.Equal(0.95, done.Value.LegM, 10);
            Assert.Equal(2, cal.Bones!.Count); // в словаре только ноги
            Assert.False(cal.Bones.ContainsKey("ArmLeft"));
            Assert.False(cal.Bones.ContainsKey("ArmRight"));
        }

        [Fact]
        public void DegenerateWindow_LegsNotLearned_RestartsCollection()
        {
            var cal = new BodyCalibration();
            // руки копились, ног нет: окно закрылось вырожденно — результата нет
            Assert.Null(Collect(cal, 0, 0.30, 0.25, 0, 0));
            Assert.Null(Collect(cal, 2, 0.30, 0.25, 0, 0));
            Assert.Null(Collect(cal, 5, 0.30, 0.25, 0, 0));
            Assert.False(cal.Calibrated);

            // сбор перезапущен: нога через секунду после перезапуска ещё не закрывает окно
            // (без перезапуска этот кадр дал бы результат)
            Assert.Null(Collect(cal, 6, 0, 0, 0.50, 0.45));

            // следующее окно тоже нужно целиком: закрылось только на кадре T0+10
            Assert.Null(Collect(cal, 7, 0, 0, 0.50, 0.45));
            var done = Collect(cal, 10, 0, 0, 0.50, 0.45);
            Assert.NotNull(done);
            Assert.Equal(0.95, done!.Value.LegM, 10);
        }

        [Fact]
        public void AfterCalibrated_CollectReturnsNothing_AndChangesNothing()
        {
            var cal = new BodyCalibration();
            var done = CalibrateFull(cal);
            var bones = cal.Bones;

            // после готовности Collect пуст и ничего не меняет
            Assert.Null(Collect(cal, 6, 0.30, 0.25, 0.50, 0.45));
            Assert.True(cal.Calibrated);
            Assert.Equal(0.95, cal.LegM, 10);
            Assert.Same(bones, cal.Bones);
            Assert.Equal(0.95, done.LegM, 10);
        }

        [Fact]
        public void Median_OddEvenAndEmptyLists()
        {
            // нечётное число: медиана объединения {1, 3} и {2} = 2
            Assert.Equal(2.0, BodyCalibration.Median(new List<double> { 1, 3 }, new List<double> { 2 }), 10);

            // чётное число: медиана объединения {1, 4} и {2, 5} = 3
            Assert.Equal(3.0, BodyCalibration.Median(new List<double> { 1, 4 }, new List<double> { 2, 5 }), 10);

            // пустые списки — 0
            Assert.Equal(0, BodyCalibration.Median(new List<double>(), new List<double>()), 10);
        }
    }
}
