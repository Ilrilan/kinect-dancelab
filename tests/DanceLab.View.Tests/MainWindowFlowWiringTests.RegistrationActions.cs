// T111f2b2: проверка подключения окна (specs/player/trial-architecture.md, «Проверки»):
// окно собирает общий вход команд — после создания окна все действия таблицы для видов
// Confirm и Cancel зарегистрированы в реестре; условие AccuracyLowNodAllowed строки
// Confirm шага «Точность низка» настройки сцены различает голос и ранний кивок (S130,
// T111f4d); настоящая строка Cancel на «Стилях» ведёт в меню; после перехода в журнале
// появляется строка flow. Окно в тестовом хосте без Show —
// как в LoginLayoutTests; в игровое оформление переводится тем же путём, каким это
// делают регрессии (SetUiMode + ShowPreGame). Поверхность проверок окна ещё не собрана
// (T111f5a), поэтому частные методы, поле preGame и журнал координатора тест достаёт
// отражением; в тестовом процессе окно журнал не создаёт (имя процесса testhost).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подключение окна: регистрация действий, мост «зовёт прежний код»,
    /// настоящая строка Cancel, строка flow в журнале.</summary>
    [Collection("MainWindowSerial")]
    public partial class MainWindowFlowWiringTests : IDisposable
    {
        /// <summary>(а) После создания окна все действия таблицы для видов Confirm и Cancel
        /// зарегистрированы: у каждой строки этих видов действие найдено в реестре.</summary>
        [Fact]
        public void Window_Created_AllConfirmAndCancelActionsRegistered()
        {
            StaRunner.Run(() =>
            {
                CreateWindowInGame(out _, out _, out var actions);

                foreach (var stateRow in PlayerFlow.Table)
                {
                    foreach (var kind in new[] { CommandKind.Confirm, CommandKind.Cancel })
                    {
                        if (stateRow.Value.TryGetValue(new FlowKey(kind, null), out var edges))
                        {
                            foreach (var edge in edges)
                            {
                                Assert.True(actions.IsRegistered(edge.Action),
                                    "не зарегистрировано: " + stateRow.Key.Name + ", " + kind + ", " + edge.Action);
                            }
                        }
                    }
                }
            });
        }

        /// <summary>(а2, B2+B1+B5) После создания окна в игре для каждой строки таблицы с непустым
        /// Guard условие зарегистрировано в реестре условий окна — все двенадцать имён этапа B
        /// (поле guards — тем же отражением, каким CreateWindowInGame достаёт coordinator), и для
        /// видов Restart, Start, Retry, CountdownTick, StartPoseHeld, Press, Resume, Cancel,
        /// StopPoseFired, PageNext, PagePrev, PauseScreensClosed каждое действие строки зарегистрировано в actions;
        /// действия по эффекту B5 PauseAndOpenPauseCamera и PauseCameraClose зарегистрированы.</summary>
        [Fact]
        public void Window_Created_AllGuardsAndRestartFamilyActionsRegistered()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out _, out _, out var actions);
                var guards = (FlowGuards)typeof(MainWindow)
                    .GetField("guards", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
                var kinds = new[]
                {
                    CommandKind.Restart,
                    CommandKind.Start,
                    CommandKind.Retry,
                    CommandKind.CountdownTick,
                    CommandKind.StartPoseHeld,
                    CommandKind.Press,
                    CommandKind.Resume,
                    CommandKind.Cancel,
                    CommandKind.StopPoseFired,
                    CommandKind.PageNext, // листание экрана положений (B5: строки таблицы)
                    CommandKind.PagePrev,
                    CommandKind.PauseScreensClosed, // окно закрыло экраны паузы само (B7c)
                };
                Assert.True(actions.IsRegistered("PauseAndOpenPauseCamera"), "не зарегистрировано: PauseAndOpenPauseCamera (B5)");
                Assert.True(actions.IsRegistered("PauseCameraClose"), "не зарегистрировано: PauseCameraClose (B5)");
                foreach (var name in new[]
                {
                    PlayGuards.GateWanted,
                    PlayGuards.CountdownRunning,
                    PlayGuards.CountdownNotLastTick,
                    PlayGuards.CarrierOpen,
                    PlayGuards.CarrierClosed,
                    PlayGuards.CarrierAtEnd,
                    PlayGuards.MusicEnded,
                    PlayGuards.CarrierMoving,
                    PlayGuards.Rollback,
                    PlayGuards.GameUi,
                    PlayGuards.CameraScreensOnPlay,
                    PlayGuards.AngleAvailable,
                })
                {
                    Assert.True(guards.IsRegistered(name), "условие не зарегистрировано: " + name);
                }

                foreach (var stateRow in PlayerFlow.Table)
                {
                    foreach (var pair in stateRow.Value)
                    {
                        foreach (var edge in pair.Value)
                        {
                            if (edge.Guard != null)
                            {
                                Assert.True(guards.IsRegistered(edge.Guard),
                                    "условие не зарегистрировано: " + stateRow.Key.Name + ", " + edge.Guard);
                            }

                            if (kinds.Contains(pair.Key.Kind))
                            {
                                Assert.True(actions.IsRegistered(edge.Action),
                                    "действие не зарегистрировано: " + stateRow.Key.Name + ", " + pair.Key.Kind + ", " + edge.Action);
                            }
                        }
                    }
                }
            });
        }
    }
}
