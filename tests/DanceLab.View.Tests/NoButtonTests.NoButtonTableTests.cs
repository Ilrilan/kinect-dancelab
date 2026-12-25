// T155 + T110ah2b (specs/player/trial-gesture-menu-confirmation.md, разделы Contract
// «Кнопка «Нет»» и «суффикс источника в строке activate»): без окна — для каждого экрана
// до игры видимость кнопки «Нет» совпадает с PlayerFlow.ScreenHasCancel (клетка Cancel
// в строке экрана или в строках его шагов, принцип «видимость — из таблицы, без второго
// списка»), суффикс источника в строке
// activate — по LastConfirmSource; с окном — на «Стилях» кнопка «Нет» видна и её нажатие
// ведёт в меню (команда Cancel через PointerInput и таблицу), в главном меню кнопки нет.
// Окно в тестовом хосте без Show — как в MainWindowFlowWiringTests, та же безпараллельная
// коллекция (WPF-стили и thread affinity).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Видимость кнопки «Нет» и суффикс источника нажатия — без окна.</summary>
    public partial class NoButtonTableTests
    {
        /// <summary>(а) Для каждого экрана до игры видимость «Нет» совпадает с новым правилом
        /// T111f4b3: клетка (Cancel, null) в строке экрана или в строках его шагов
        /// (PlayerFlow.ScreenHasCancel) — единственный источник списка экранов с «нет»
        /// (S155, T155). Для экранов, у которых ни одна строка шага не несёт клетку Cancel,
        /// дополнительно старое правило: видимость равна наличию строки (Cancel, null)
        /// в строке экрана.</summary>
        [Fact]
        public void NoButtonShown_MatchesCancelRow_ForEveryState()
        {
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                Assert.Equal(PlayerFlow.ScreenHasCancel(screen), PreGameChrome.NoButtonShown(screen));

                if (StepRowsHaveCancel(screen))
                {
                    continue; // клетка «нет» на шаге: правило строки экрана там не действует
                }

                var hasCancelRow = PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen), out var row)
                    && row.ContainsKey(new FlowKey(CommandKind.Cancel, null));
                Assert.Equal(hasCancelRow, PreGameChrome.NoButtonShown(screen));
            }
        }

        /// <summary>Есть ли клетка (Cancel, null) в строке хотя бы одного шага экрана.</summary>
        private static bool StepRowsHaveCancel(PreGameScreen screen)
        {
            foreach (var step in PreGameSteps.Of(screen))
            {
                if (PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen, step), out var stepRow)
                    && stepRow.ContainsKey(new FlowKey(CommandKind.Cancel, null)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>(б) У главного меню строк таблицы нет — кнопки «Нет» там нет.</summary>
        [Fact]
        public void NoButtonShown_Menu_False()
        {
            Assert.False(PreGameChrome.NoButtonShown(PreGameScreen.Menu));
        }

        /// <summary>(в) Суффикс источника нажатия в строке activate (S154, T110ah2b):
        /// «side-arm» — вторая рука, «foot» — нога, «hold» — удержание; «nod» и пусто — без суффикса.</summary>
        [Fact]
        public void ConfirmSourceSuffix_BySource()
        {
            Assert.Equal(" [вторая рука в сторону]", ConfirmSources.Suffix("side-arm"));
            Assert.Equal(" [нога]", ConfirmSources.Suffix("foot"));
            Assert.Equal(" [удержание]", ConfirmSources.Suffix("hold"));
            Assert.Equal(string.Empty, ConfirmSources.Suffix("nod"));
            Assert.Equal(string.Empty, ConfirmSources.Suffix(string.Empty));
        }
    }
}
