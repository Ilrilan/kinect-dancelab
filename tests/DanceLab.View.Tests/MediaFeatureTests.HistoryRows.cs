// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IMediaView и IMediaHost; после вызова метода фичи заглушки записали ожидаемые вызовы
// вида и окна с ожидаемыми аргументами, состояние окна (поля области живут в окне) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами
// (EnsureMusicOpenedAsync, ApplySpeedSound, TrackSpeedSound, Pos, Dur), без окна не проверяются.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MediaFeatureTests : IDisposable
    {
        /// <summary>Факт 12: строка показа пишется по игроку вдвоём (trial-duel, T107d): HistoryPath
        /// окна получает оба профиля, строка в памяти окна дополняется — preGame.SetHistory через окно.</summary>
        [Fact]
        public void WritePreviewRows_Duo_WritesRowPerProfile()
        {
            Run((feature, _, host, _) =>
            {
                host.DuoAttemptOnValue = true;
                host.DuoProfileIdsValue = new string?[] { "p1", "p2" };
                host.OptsValue = Options.Parse(Array.Empty<string>());
                host.DemoHistoryValue = false;
                host.HistoryOwnerValue = "p1";
                feature.WritePreviewRows(12.25, done: true);
                Assert.True(File.Exists(History.HistoryPath("p1"))); // путь строки — поверхность истории (T111f5b3-2)
                Assert.True(File.Exists(History.HistoryPath("p2")));
                Assert.Contains("PreviewHistoryUpdated 1", host.Calls); // владелец p1: одна строка в памяти окна
                Assert.Single(host.History); // та же строка в списке в памяти окна
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug")); // ошибок записи нет
            });
        }

        /// <summary>Факт 13: вдвоём выключен — строка по текущему профилю; профиль пуст — строки нет
        /// и ошибок записи нет.</summary>
        [Fact]
        public void WritePreviewRows_Single_EmptyProfileSkipped()
        {
            Run((feature, _, host, _) =>
            {
                host.DuoAttemptOnValue = false;
                host.DemoHistoryValue = false;
                host.ProfilesValue = ProfileStoreState.Empty; // CurrentId пуст: строки нет, ошибок нет
                feature.WritePreviewRows(1, done: false);
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug"));
                Assert.Empty(Directory.GetFiles(root, "history-*.txt"));
            });
        }
    }
}
