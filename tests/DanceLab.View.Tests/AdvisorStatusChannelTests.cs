// T111f8sd1: тесты статусной машины AdvisorStatusChannel (вынесена из AdvisorClient.cs):
// исходный статус NotInstalled, смена поднимает событие с новым значением и пишет в лог,
// повторная установка того же значения события и лога не даёт, после Dispose проходит
// только сброс в NotInstalled. Без окна: Dispatcher текущего потока теста создаётся сам,
// событие вызывается синхронно.

using System;
using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Статусная машина AdvisorStatusChannel (T111f8sd1): значение, событие,
    /// дедупликация, guard после Dispose, запись в лог.</summary>
    public class AdvisorStatusChannelTests
    {
        [Fact]
        public void FreshChannel_NotInstalled_NoEvents()
        {
            var log = new List<string>();
            var seen = new List<AdvisorStatus>();
            var channel = new AdvisorStatusChannel(new object(), () => false, log.Add);
            channel.StatusChanged += () => seen.Add(channel.Status);
            Assert.Equal(AdvisorStatus.NotInstalled, channel.Status);
            Assert.Empty(seen);
        }

        [Fact]
        public void Set_NewValue_RaisesEventWithNewStatusAndLogs()
        {
            var log = new List<string>();
            var seen = new List<AdvisorStatus>();
            var channel = new AdvisorStatusChannel(new object(), () => false, log.Add);
            channel.StatusChanged += () => seen.Add(channel.Status);
            channel.Set(AdvisorStatus.Loading);
            Assert.Equal(AdvisorStatus.Loading, channel.Status);
            Assert.Equal(new[] { AdvisorStatus.Loading }, seen);
            Assert.Contains(log, message => message.Contains("статус -> Loading"));
        }

        [Fact]
        public void Set_SameValue_DoesNotRaiseEventNorLog()
        {
            var log = new List<string>();
            var seen = new List<AdvisorStatus>();
            var channel = new AdvisorStatusChannel(new object(), () => false, log.Add);
            channel.StatusChanged += () => seen.Add(channel.Status);
            channel.Set(AdvisorStatus.Loading);
            channel.Set(AdvisorStatus.Loading);
            Assert.Single(seen);
            Assert.Single(log);
        }

        [Fact]
        public void Set_AfterDispose_OnlyNotInstalledPasses()
        {
            var log = new List<string>();
            var seen = new List<AdvisorStatus>();
            var disposed = false;
            var channel = new AdvisorStatusChannel(new object(), () => disposed, log.Add);
            channel.StatusChanged += () => seen.Add(channel.Status);
            channel.Set(AdvisorStatus.Loading);
            disposed = true;
            channel.Set(AdvisorStatus.Ready);
            Assert.Equal(AdvisorStatus.Loading, channel.Status);
            Assert.Single(seen);
            channel.Set(AdvisorStatus.NotInstalled);
            Assert.Equal(AdvisorStatus.NotInstalled, channel.Status);
            Assert.Equal(new[] { AdvisorStatus.Loading, AdvisorStatus.NotInstalled }, seen);
        }

        [Fact]
        public void Set_WritesStatusToDebugLog()
        {
            var log = new List<string>();
            var channel = new AdvisorStatusChannel(new object(), () => false, log.Add);
            channel.Set(AdvisorStatus.Failed);
            Assert.Contains(log, message => message.Contains("статус -> Failed"));
        }
    }
}
