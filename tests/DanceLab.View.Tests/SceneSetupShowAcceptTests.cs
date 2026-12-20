using System;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Приём показа на точку полной настройки сцены без окна (specs/player/trial-scene.md,
    /// S112, T110s2; правило удержаний — trial-gesture-menu.md, «Удержания в игре»):
    /// удержание копится только при остановленном луче (Still), сброс при сдвиге направления
    /// точки остановки больше 3 градусов, приём ровно через 4 секунды часов настройки,
    /// следующий показ ждёт сдвига руки после приёма.
    /// </summary>
    public class SceneSetupShowAcceptTests
    {
        private static readonly Vec3 Forward = new Vec3(0.0, 0.0, -1.0);

        /// <summary>Направление, повёрнутое от Forward на angleDeg вокруг оси Y (азимут).</summary>
        private static Vec3 Turned(double angleDeg)
        {
            var rad = angleDeg * Math.PI / 180.0;
            return new Vec3(Math.Sin(rad), 0.0, -Math.Cos(rad));
        }

        /// <summary>Удержание копится только при Still: кадры с Still=false счёт не двигают,
        /// доля заполнения кольца равна накопленному удержанию к 4 секундам.</summary>
        [Fact]
        public void Feed_HoldAccumulatesOnlyWhileStill()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            for (var t = 0.0; t < 2.0; t += 1.0 / 30.0)
            {
                Assert.False(accept.Feed(t, still: false, Forward));
            }

            Assert.Equal(0.0, accept.HoldSec, 6);
            Assert.Equal(0.0, accept.Progress, 6);

            for (var frame = 0; frame < 45; frame++)
            {
                Assert.False(accept.Feed(2.0 + (frame / 30.0), still: true, Forward));
            }

            Assert.Equal(44.0 / 30.0, accept.HoldSec, 6);
            Assert.Equal(44.0 / 120.0, accept.Progress, 6);
            Assert.True(accept.Holding);
        }

        /// <summary>Сдвиг направления точки остановки больше 3 градусов: удержание с начала;
        /// сдвиг в 3 градуса и меньше удержание не рвёт.</summary>
        [Fact]
        public void Feed_DriftOverThreeDegrees_RestartsHold()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            for (var t = 0.0; t < 2.0; t += 1.0 / 30.0)
            {
                accept.Feed(t, still: true, Forward);
            }

            Assert.True(accept.HoldSec > 1.9 && accept.HoldSec < 2.0,
                "удержание копится: " + accept.HoldSec.ToString(System.Globalization.CultureInfo.InvariantCulture));

            // 2 градуса: дрейф в допуске, удержание продолжается
            Assert.False(accept.Feed(2.5, still: true, Turned(2.0)));
            Assert.Equal(2.5, accept.HoldSec, 3);

            // 4 градуса от запомненного направления: удержание началось заново
            Assert.False(accept.Feed(3.0, still: true, Turned(4.0)));
            Assert.Equal(0.0, accept.HoldSec, 6);
            Assert.False(accept.Holding);

            // новая остановка копит с нуля и от нового направления: 1 градус не рвёт
            for (var t = 4.0; t < 7.0; t += 1.0 / 30.0)
            {
                Assert.False(accept.Feed(t, still: true, Turned(5.0)));
            }

            Assert.True(accept.Holding);
            Assert.False(accept.Feed(7.5, still: true, Turned(6.0)));

            // ровно 4 секунды с начала нового удержания (t = 4.0): приём
            Assert.True(accept.Feed(8.0, still: true, Turned(6.0)));
        }

        /// <summary>Приём ровно через 4 секунды часов настройки: раньше — нет, на 4-й — да.</summary>
        [Fact]
        public void Feed_AcceptsExactlyAfterFourSeconds()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            // первый кадр — начало удержания
            Assert.False(accept.Feed(10.0, still: true, Forward));

            // 3,98 секунды удержания: приёма нет
            Assert.False(accept.Feed(13.98, still: true, Forward));
            Assert.Equal(3.98, accept.HoldSec, 3);

            // 4,0 секунды: показ принят, кольцо сброшено
            Assert.True(accept.Feed(14.0, still: true, Forward));
            Assert.Equal(0.0, accept.HoldSec, 6);
            Assert.False(accept.Holding);
        }

        /// <summary>После приёма следующий показ принимается только после сдвига руки
        /// (Still падал); RequireMove даёт то же правило между точками.</summary>
        [Fact]
        public void Feed_NextShowWaitsForHandMove()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            Assert.False(accept.Feed(0.0, still: true, Forward));
            Assert.True(accept.Feed(4.0, still: true, Forward));

            // рука всё ещё остановлена на том же месте: удержание не начинается
            Assert.False(accept.Feed(5.0, still: true, Forward));
            Assert.Equal(0.0, accept.HoldSec, 6);

            // рука сдвинулась (Still упал), снова остановилась: удержание копится и приём приходит
            Assert.False(accept.Feed(6.0, still: false, Forward));
            Assert.False(accept.Feed(7.0, still: true, Turned(10.0)));
            Assert.False(accept.Feed(10.99, still: true, Turned(10.0)));
            Assert.True(accept.Feed(11.0, still: true, Turned(10.0)));
        }

        /// <summary>Reset сбрасывает приём: первую точку нового прохода можно показывать сразу,
        /// без предшествующего сдвига руки.</summary>
        [Fact]
        public void Reset_AllowsImmediateHold()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            Assert.False(accept.Feed(0.0, still: true, Forward));
            Assert.True(accept.Feed(4.0, still: true, Forward));

            accept.Reset();

            Assert.False(accept.Feed(10.0, still: true, Turned(5.0)));
            Assert.True(accept.Feed(14.0, still: true, Turned(5.0)));
        }

        /// <summary>Порог NeedHoldSec меняется на лету (specs/player/trial-settings.md, «Окно»,
        /// T110ae2): накопленные секунды сохраняются, приём считается уже от нового порога.</summary>
        [Fact]
        public void NeedHoldSec_ChangedOnTheFly_KeepsAccumulatedSeconds()
        {
            var accept = new SceneSetupShowAccept(4.0, 3.0);

            // Две секунды накопления при пороге 4.
            Assert.False(accept.Feed(0.0, still: true, Forward));
            Assert.False(accept.Feed(2.0, still: true, Forward));
            Assert.Equal(2.0, accept.HoldSec, 6);

            // Порог снизили до 2,5: накопленные 2 секунды сохранились, приём на 2,5 от начала.
            accept.NeedHoldSec = 2.5;
            Assert.Equal(2.0, accept.HoldSec, 6);
            Assert.False(accept.Feed(2.4, still: true, Forward));
            Assert.True(accept.Feed(2.5, still: true, Forward));
        }

        /// <summary>Угол между направлениями: 0 для совпадающих, 90 для перпендикулярных,
        /// не зависит от длины векторов.</summary>
        [Fact]
        public void AngleDeg_BetweenDirections()
        {
            Assert.Equal(0.0, SceneSetupShowAccept.AngleDeg(Forward, new Vec3(0.0, 0.0, -2.0)), 6);
            Assert.Equal(90.0, SceneSetupShowAccept.AngleDeg(Forward, new Vec3(1.0, 0.0, 0.0)), 6);
            Assert.Equal(45.0, SceneSetupShowAccept.AngleDeg(Forward, Turned(45.0)), 6);
        }
    }
}
