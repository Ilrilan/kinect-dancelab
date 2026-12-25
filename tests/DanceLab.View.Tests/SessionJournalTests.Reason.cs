using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SessionJournalTests
    {
        [Fact]
        public void Input_SetsReasonForNextStateLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "menu";
            journal.Watch("screen", () => value);
            journal.Input("nod", "кивок"); // первое наблюдение запоминается без строки
            value = "login";
            journal.EndTick(); // смена получает причину ввода
            var lines = ParseAll(journal.Path);
            Assert.Equal(3, lines.Length);
            Assert.Equal("input", lines[1].Kind);
            Assert.Equal("state", lines[2].Kind);
            Assert.Equal("screen", lines[2].What);
            Assert.Equal("menu", lines[2].From);
            Assert.Equal("login", lines[2].To);
            Assert.Equal("nod", lines[2].Reason);
            journal.Dispose();
        }

        [Fact]
        public void StateAfterBeginTickWithoutMark_IsAuto()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "menu";
            journal.Watch("screen", () => value);
            journal.BeginTick();
            value = "login";
            journal.EndTick(); // после BeginTick без пометки причина — auto
            Assert.Equal("auto", ParseAll(journal.Path)[1].Reason);
            Assert.Equal(1, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void Reason_SetsReasonForNextStateLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "setup";
            journal.Watch("screen", () => value);
            value = "check";
            journal.Reason("часы: быстрая проверка"); // первое наблюдение значения — без строки
            value = "done";
            journal.EndTick();
            var state = ParseAll(journal.Path)[1];
            Assert.Equal("check", state.From);
            Assert.Equal("done", state.To);
            Assert.Equal("часы: быстрая проверка", state.Reason);
            Assert.Equal(0, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void WatcherWithoutInput_UsesItsReasonWithoutInput()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "start";
            journal.Watch("ritual", () => value, "счёт ритуала телом игрока");
            journal.BeginTick();
            value = "hold";
            journal.EndTick();
            Assert.Equal("счёт ритуала телом игрока", ParseAll(journal.Path)[1].Reason);
            Assert.Equal(0, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void Watcher_WritesOnlyOnChange()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "same";
            journal.Watch("screen", () => value);
            journal.BeginTick();
            journal.EndTick();
            journal.BeginTick();
            journal.EndTick();
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "state");
            journal.Dispose();
        }

        [Fact]
        public void InputAndReason_ObserveBeforeSettingNewReason()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "a";
            journal.Watch("screen", () => value);
            journal.Input("nod", "первый ввод");
            value = "b";
            journal.Input("shake", "второй ввод"); // смена a→b ещё с причиной nod
            var lines = ParseAll(journal.Path);
            Assert.Equal(4, lines.Length);
            Assert.Equal("nod", lines[2].Reason);
            Assert.Equal("shake", lines[3].What);

            value = "c";
            journal.Reason("часы: отсчёт"); // смена b→c с причиной shake, строки Reason не пишет
            value = "d";
            journal.EndTick(); // смена c→d уже с новой причиной
            lines = ParseAll(journal.Path);
            Assert.Equal(6, lines.Length);
            Assert.Equal("shake", lines[4].Reason);
            Assert.Equal("часы: отсчёт", lines[5].Reason);
            journal.Dispose();
        }
    }
}
