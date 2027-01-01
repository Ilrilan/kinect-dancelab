using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>Столбцы таблицы по брифу T111f2b1: разрешённые команды на каждом экране (буквально);
        /// T111f2c1 столбцы не менял — поменялся только ключ строки; T111f11a: листание
        /// (PageNext, PagePrev) разрешено на Styles, Records, Camera, Profiles, History, NextUp
        /// (specs/player/commands-change.md).</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, CommandKind[]> AllowedColumns =
            new Dictionary<PreGameScreen, CommandKind[]>
        {
            [PreGameScreen.Login] = new[] { CommandKind.Confirm, CommandKind.Cancel },
            [PreGameScreen.Menu] = new CommandKind[0],
            [PreGameScreen.Styles] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.Records] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.Record] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Start }, // T111f11a: голосовой «Старт» карточки записи строкой таблицы
            [PreGameScreen.Camera] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.Views] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Profiles] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.Profile] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileEdit] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileColours] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileDelete] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.History] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.NextUp] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.PageNext, CommandKind.PagePrev },
            [PreGameScreen.Measures] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewOffer] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewDone] = new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.ToTracks }, // T112z-r1: голос «к трекам» строкой таблицы ведёт в Menu (PreviewDoneLibrary)
            [PreGameScreen.Tutorial] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneCheck] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneParams] = new[] { CommandKind.Cancel, CommandKind.Back }, // T111f4c: Confirm ушёл в строку шага NoScene
            [PreGameScreen.SceneSetup] = new[] { CommandKind.Back }, // T111f4d: Confirm и Cancel ушли в строки шагов настройки
            [PreGameScreen.Scene3d] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Settings] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Stub] = new[] { CommandKind.Cancel, CommandKind.Back },
        };

        /// <summary>(8) Правила вместо итоговых чисел (T111f4b4): состояния — ключи
        /// таблицы (States.Count равен Table.Count, лишних состояний нет; итоговые числа
        /// групп несёт файл-снимок PlayerFlowTableSnapshot); у PreGame-экранов строки
        /// только из своего столбца таблицы; на каждом шаге экрана без объявленных строк
        /// шагов семейством (PreGameSteps.HasDeclaredStepRows, T111f4b4) таблица отвечает
        /// только теми видами, что разрешены экрану; столбцы шагов экранов с объявленными
        /// строками названы самими строками шагов, их сверяют тесты семейств.</summary>
        [Fact]
        public void Counts_And_ColumnsMatchSpec()
        {
            Assert.Equal(PlayerFlow.Table.Count, PlayerFlow.States.Count);

            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(screen));
                var allowed = AllowedColumns[screen];
                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (Array.IndexOf(allowed, kind) >= 0)
                    {
                        continue;
                    }

                    Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Gesture)));
                }
            }

            foreach (var pair in PreGameSteps.All)
            {
                if (PreGameSteps.HasDeclaredStepRows(pair.Key))
                {
                    continue; // столбцы шагов названы строками шагов семейства, их сверяют тесты семейств
                }

                foreach (var step in pair.Value)
                {
                    var allowed = AllowedColumns[pair.Key];
                    var machine = new FlowMachine(PlayerFlow.Table, PreGameSteps.State(pair.Key, step));
                    foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                    {
                        if (Array.IndexOf(allowed, kind) >= 0)
                        {
                            continue;
                        }

                        Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Gesture)));
                    }
                }
            }
        }
    }
}
