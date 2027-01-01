// T112s-a2: полнота таблицы дескрипторов ScreenTable: по записи на каждый член PreGameScreen,
// записей ровно столько, сколько членов, повторов нет; Describe находит каждый член,
// неизвестному экрану отдает пустую запись; ключи карты страничных операций ScreenPaging
// совпадают с листаемыми экранами таблицы (ревью T112s-a2). Без окна и без STA.

using System;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Таблица дескрипторов экранов (T112s-a2): полнота покрытия PreGameScreen
    /// и согласованность с картой страничных операций ScreenPaging.</summary>
    public class ScreenTableTests
    {
        [Fact]
        public void All_CoversEveryEnumMemberExactlyOnce()
        {
            PreGameScreen[] members = Enum.GetValues(typeof(PreGameScreen)).Cast<PreGameScreen>().ToArray();
            Assert.Equal(members.Length, ScreenTable.All.Count);
            foreach (PreGameScreen screen in members)
            {
                Assert.Equal(1, ScreenTable.All.Count(d => d.Screen == screen));
                Assert.Equal(screen, ScreenTable.Describe(screen).Screen);
            }
        }

        [Fact]
        public void Describe_UnknownScreenFallsBackToEmpty()
        {
            ScreenDescriptor unknown = ScreenTable.Describe((PreGameScreen)999);
            Assert.Equal(string.Empty, unknown.Title);
            Assert.False(unknown.Pageable);
        }

        [Fact]
        public void PageOpsByScreen_KeysMatchTablePageable()
        {
            // второй перечень листаемых экранов не должен разойтись с таблицей дескрипторов (ревью T112s-a2)
            PreGameScreen[] pageable = ScreenTable.All.Where(d => d.Pageable)
                .Select(d => d.Screen).OrderBy(s => s).ToArray();
            PreGameScreen[] mapKeys = ScreenPaging.PageOpsByScreen.Keys.OrderBy(s => s).ToArray();
            Assert.Equal(pageable, mapKeys);
        }
    }
}
