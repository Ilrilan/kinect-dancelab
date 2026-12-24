// T111f4b: безоконная проверка реестра читателей шага экрана до игры (specs/player/
// trial-pregame-states.md, «Механизм» п.1): экран без шагов и повторная регистрация —
// ошибки; читателя нет — пустой шаг; читатель вернул шаг не из экрана — ошибка чтения
// (видна при первой команде, а не тихим переходом на строку экрана); известный шаг
// читается, Screens перечисляет экраны с читателями.

using System;
using System.Linq;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>PreGameStepReaders: регистрация читателей шага и чтение шага для линзы.</summary>
    public class PreGameStepReadersTests
    {
        [Fact]
        public void Register_ScreenWithoutSteps_Throws()
        {
            var readers = new PreGameStepReaders();

            Assert.Throws<ArgumentException>(() => readers.Register(PreGameScreen.Menu, () => string.Empty));
        }

        [Fact]
        public void Register_Twice_ThrowsWithScreenName()
        {
            var readers = new PreGameStepReaders();
            readers.Register(PreGameScreen.Login, () => PreGameSteps.Of(PreGameScreen.Login)[0]);

            var ex = Assert.Throws<InvalidOperationException>(() =>
                readers.Register(PreGameScreen.Login, () => PreGameSteps.Of(PreGameScreen.Login)[0]));
            Assert.Contains(PreGameScreen.Login.ToString(), ex.Message); // имя экрана в ошибке
        }

        [Fact]
        public void Read_NoReader_EmptyStep()
        {
            var readers = new PreGameStepReaders();

            Assert.Equal(string.Empty, readers.Read(PreGameScreen.Menu)); // читателя нет — пустой шаг
        }

        [Fact]
        public void Read_ForeignStep_ThrowsWithScreenAndStepNames()
        {
            var readers = new PreGameStepReaders();
            var foreign = PreGameSteps.Of(PreGameScreen.Profiles)[0]; // шаг чужого экрана
            readers.Register(PreGameScreen.Login, () => foreign);

            var ex = Assert.Throws<InvalidOperationException>(() => readers.Read(PreGameScreen.Login));
            Assert.Contains(PreGameScreen.Login.ToString(), ex.Message);
            Assert.Contains(foreign, ex.Message);
        }

        [Fact]
        public void Read_KnownStep_Returned_And_Screens_ListsRegistered()
        {
            var readers = new PreGameStepReaders();
            var step = PreGameSteps.Of(PreGameScreen.Login)[0];
            readers.Register(PreGameScreen.Login, () => step);
            readers.Register(PreGameScreen.Settings, () => PreGameSteps.Of(PreGameScreen.Settings)[0]);

            Assert.Equal(step, readers.Read(PreGameScreen.Login));
            Assert.Equal(2, readers.Screens.Count);
            Assert.Contains(PreGameScreen.Login, readers.Screens);
            Assert.Contains(PreGameScreen.Settings, readers.Screens);
        }
    }
}
