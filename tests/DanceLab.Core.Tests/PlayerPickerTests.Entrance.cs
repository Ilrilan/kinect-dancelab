using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты выбора игрока (specs/player/trial-scene-players.md, «Ядро»): на входе (сложения
    /// не заданы) ближайший в зоне становится игроком через 2 с и держится, вне зоны не
    /// становится; кандидат на второго — стоящий не дальше 0,8 м по глубине. Когда игра
    /// задала сложения (SetKnownBuilds), игрок — совпавший по меркам (медиана за 1 с,
    /// Similarity не меньше 0,5), не совпавшие игрой не замечаются; потеря — PlayerLost/
    /// DuoLost, игра ждёт вернувшегося совпавшего; пока игрока нет, не совпавший в центре
    /// (корень стоя) дольше 5 с — новичок NewcomerId, в стороне или сидя — нет. Reset и
    /// перемотка времени обнуляют наблюдения и оставляют известные сложения: совпавший
    /// опознаётся снова без нового SetKnownBuilds, посторонний игроком не становится.
    /// Время подаётся кадрами по 1/30 с. Ожидания буквальные.
    /// </summary>
    public partial class PlayerPickerTests
    {
        [Fact]
        public void Entrance_NearestInZone_BecomesPlayerAfterTwoSeconds_AndHolds()
        {
            var picker = new PlayerPicker(); // сложения не заданы — вход
            var frame = new[] { P(1, 2.0, 0.0), P(2, 3.5, 0.1) };

            Run(picker, 0.0, 1.9, frame);
            Assert.Null(picker.PlayerId); // до 2 с игрока ещё нет

            Run(picker, 1.933, 2.2, frame);
            Assert.Equal(1, picker.PlayerId); // ближайший в зоне стал игроком через 2 с
            Assert.False(picker.PlayerLost);
            Assert.False(picker.DuoLost);

            Run(picker, 2.233, 6.0, frame);
            Assert.Equal(1, picker.PlayerId); // и держится дальше
            Assert.Null(picker.DuoId); // второй на 1,5 м глубже — не кандидат
        }

        [Fact]
        public void Entrance_OutsideZone_NeverBecomesPlayer()
        {
            var picker = new PlayerPicker();

            // Человек вне зоны (|X| больше 0,8) один в кадре: игроком не становится
            Run(picker, 0.0, 3.0, P(3, 1.5, 1.2));
            Assert.Null(picker.PlayerId);

            // В зоне появился другой, хоть и дальше: игрок — ближайший в зоне
            Run(picker, 3.033, 5.5, P(3, 1.5, 1.2), P(4, 3.0, 0.0));
            Assert.Equal(4, picker.PlayerId);
            Assert.NotEqual(3, picker.PlayerId);
        }
    }
}
