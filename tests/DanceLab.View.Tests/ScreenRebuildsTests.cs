// T111f8sl27: безоконные проверки ScreenRebuilds — таблица перестроек по экрану:
// экран выбирает свою перестройку, прочие не званы, экран без перестройки не запускает
// ничего, повторный показ экрана зван повторно. Окно и STA не нужны.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Таблица перестроек по экрану (T111f8sl27): по факту на правило запуска.</summary>
    public class ScreenRebuildsTests
    {
        /// <summary>Таблица с счётчиками вызовов перестроек.</summary>
        private static (ScreenRebuilds, Dictionary<PreGameScreen, int> Calls) Build()
        {
            var calls = new Dictionary<PreGameScreen, int>();
            var rebuilds = new ScreenRebuilds(new Dictionary<PreGameScreen, Action>
            {
                [PreGameScreen.Menu] = () => calls[PreGameScreen.Menu] = Value(calls, PreGameScreen.Menu) + 1,
                [PreGameScreen.Styles] = () => calls[PreGameScreen.Styles] = Value(calls, PreGameScreen.Styles) + 1,
                [PreGameScreen.Records] = () => calls[PreGameScreen.Records] = Value(calls, PreGameScreen.Records) + 1,
            });
            return (rebuilds, calls);
        }

        private static int Value(Dictionary<PreGameScreen, int> calls, PreGameScreen screen)
        {
            return calls.TryGetValue(screen, out var count) ? count : 0;
        }

        /// <summary>(а) Показ экрана запускает его перестройку.</summary>
        [Fact]
        public void Run_CallsRebuildOfThatScreen()
        {
            var (rebuilds, calls) = Build();

            rebuilds.Run(PreGameScreen.Menu);

            Assert.Equal(1, Value(calls, PreGameScreen.Menu));
            Assert.Equal(0, Value(calls, PreGameScreen.Styles));
        }

        /// <summary>(б) Экран без перестройки (вход) не запускает ничего.</summary>
        [Fact]
        public void Run_UnknownScreen_CallsNothing()
        {
            var (rebuilds, calls) = Build();

            rebuilds.Run(PreGameScreen.Login);

            Assert.Equal(0, Value(calls, PreGameScreen.Menu));
            Assert.Equal(0, Value(calls, PreGameScreen.Styles));
            Assert.Equal(0, Value(calls, PreGameScreen.Records));
        }

        /// <summary>(в) Запуск зван только у выбранного экрана, прочие перестройки стоят.</summary>
        [Fact]
        public void Run_CallsOnlyMatchingRebuild()
        {
            var (rebuilds, calls) = Build();

            rebuilds.Run(PreGameScreen.Styles);

            Assert.Equal(0, Value(calls, PreGameScreen.Menu));
            Assert.Equal(1, Value(calls, PreGameScreen.Styles));
            Assert.Equal(0, Value(calls, PreGameScreen.Records));
        }

        /// <summary>(г) Повторный показ экрана зван повторно.</summary>
        [Fact]
        public void Run_RepeatsOnEveryCall()
        {
            var (rebuilds, calls) = Build();

            rebuilds.Run(PreGameScreen.Menu);
            rebuilds.Run(PreGameScreen.Menu);

            Assert.Equal(2, Value(calls, PreGameScreen.Menu));
        }
    }
}
