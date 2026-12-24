// T111f8si1: тесты буфера печати PendingPrintBuffer (вынесен из voice_probe/Program.cs):
// фраза без команды печатается только по FlushPending с пометкой «конец -», команда,
// пришедшая после Heard, печатает фразу сразу с секундами конца и действием, пустой буфер
// и повторная печать ничего не дают, следующая фраза сбрасывает предыдущую.

using System.Collections.Generic;
using DanceLab.Voice;
using VoiceProbe;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Буфер печати PendingPrintBuffer (T111f8si1): Heard ждёт Command, печать через делегат.</summary>
    public class PendingPrintBufferTests
    {
        [Fact]
        public void HeardWithoutCommand_PrintsOnlyOnFlush_WithDashEnd()
        {
            var lines = new List<string>();
            var buffer = new PendingPrintBuffer(lines.Add);
            buffer.OnHeard("привет", 0.87);
            Assert.Empty(lines);
            buffer.FlushPending();
            Assert.Single(lines);
            Assert.Contains("конец -", lines[0]);
            Assert.Contains("уверенность 0.87", lines[0]);
            Assert.Contains("привет", lines[0]);
        }

        [Fact]
        public void CommandAfterHeard_PrintsAtOnce_WithEndSecondsAndDetails()
        {
            var lines = new List<string>();
            var buffer = new PendingPrintBuffer(lines.Add);
            buffer.OnHeard("раз-два", 0.5);
            buffer.OnCommand(new VoiceCommand("раз-два", 0.5, 3.25, VoiceAction.Style, "waltz", 1));
            Assert.Single(lines);
            Assert.Contains("конец 3.25", lines[0]);
            Assert.Contains("уверенность 0.50", lines[0]);
            Assert.Contains("waltz", lines[0]);
            Assert.Contains("тип 1", lines[0]);
            Assert.Contains("Style", lines[0]);
        }

        [Fact]
        public void FreshBuffer_Flush_PrintsNothing()
        {
            var lines = new List<string>();
            var buffer = new PendingPrintBuffer(lines.Add);
            buffer.FlushPending();
            Assert.Empty(lines);
        }

        [Fact]
        public void Flush_ClearsState_SecondFlush_PrintsNothing()
        {
            var lines = new List<string>();
            var buffer = new PendingPrintBuffer(lines.Add);
            buffer.OnHeard("фраза", 0.1);
            buffer.FlushPending();
            buffer.FlushPending();
            Assert.Single(lines);
        }

        [Fact]
        public void NextHeard_FlushesPreviousPhrase_WithoutCommand()
        {
            var lines = new List<string>();
            var buffer = new PendingPrintBuffer(lines.Add);
            buffer.OnHeard("первая", 0.1);
            buffer.OnHeard("вторая", 0.2);
            Assert.Single(lines);
            Assert.Contains("первая", lines[0]);
            Assert.DoesNotContain("вторая", lines[0]);
            buffer.FlushPending();
            Assert.Equal(2, lines.Count);
            Assert.Contains("вторая", lines[1]);
        }
    }
}
