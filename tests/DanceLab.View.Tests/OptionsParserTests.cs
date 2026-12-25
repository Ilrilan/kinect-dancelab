// Поверхность OptionsParser.Parse (T111f8sg6, вынесен из Options.cs): 8 фактов перенесены
// из OptionsTests без изменений (через точку входа Options.Parse с прежней сигнатурой),
// плюс 4 новых факта прямого вызова OptionsParser.Parse: умолчания, валидация --game-state,
// ошибки --replay и пары --journal, диапазоны --players/--camera/--zoom/--speed,
// производные ключи --tour-set/--scene-check/--scan-window, --mode/--ui/--views/--regress,
// списки --tour-times/--tour-zooms. Чистая логика, без окна.
using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class OptionsParserTests
    {
        [Fact]
        public void Parse_EmptyArgs_ReturnsDefaults()
        {
            var o = Options.Parse(Array.Empty<string>());
            Assert.Equal(Options.DefaultSeq, o.Seq);
            Assert.Equal("kinect", o.Tracker);
            Assert.Equal("probe", o.Mode);
            Assert.Equal("debug", o.Ui);
            Assert.Equal(1, o.Players);
            Assert.Equal(1.0, o.ReplaySpeed);
            Assert.Null(o.ParseError);
            Assert.Null(o.Replay);
            Assert.False(o.NoSensor);
        }

        [Fact]
        public void Parse_Tracker_ValidValues_InvalidIgnored()
        {
            Assert.Equal("nuitrack-native", Options.Parse(new[] { "--tracker", "nuitrack-native" }).Tracker);
            Assert.Equal("nuitrack", Options.Parse(new[] { "--tracker", "nuitrack" }).Tracker);
            Assert.Equal("nuitrack-ai", Options.Parse(new[] { "--tracker", "nuitrack-ai" }).Tracker);
            Assert.Equal("kinect", Options.Parse(new[] { "--tracker", "bogus" }).Tracker);
            Assert.Null(Options.Parse(new[] { "--tracker" }).ParseError);
        }

        [Fact]
        public void Parse_GameState_UnknownValue_GivesParseError()
        {
            var o = Options.Parse(new[] { "--game-state", "no-such-state" });
            Assert.Contains("неизвестное состояние снимка", o.ParseError!);
            Assert.Null(o.GameState);
            var ok = Options.Parse(new[] { "--game-state", "login" });
            Assert.Null(ok.ParseError);
            Assert.Equal("login", ok.GameState);
            var play = Options.Parse(new[] { "--game-state", "play" });
            Assert.Null(play.ParseError);
            Assert.Equal("play", play.GameState);
        }

        [Fact]
        public void Parse_Replay_ErrorsAndValidPath()
        {
            Assert.Contains("--replay", Options.Parse(new[] { "--replay" }).ParseError!);
            Assert.Contains("--replay-speed", Options.Parse(new[] { "--replay", "s.jsonl", "--replay-speed", "0" }).ParseError!);
            Assert.Contains("--no-sensor", Options.Parse(new[] { "--replay", "s.jsonl", "--no-sensor" }).ParseError!);
            var ok = Options.Parse(new[] { "--replay", "s.jsonl", "--replay-speed", "2.5", "--replay-loop" });
            Assert.Null(ok.ParseError);
            Assert.Equal("s.jsonl", ok.Replay);
            Assert.Equal(2.5, ok.ReplaySpeed);
            Assert.True(ok.ReplayLoop);
        }

        [Fact]
        public void Parse_Players_OutOfRangeIgnored()
        {
            Assert.Equal(2, Options.Parse(new[] { "--players", "2" }).Players);
            Assert.Equal(1, Options.Parse(new[] { "--players", "5" }).Players);
            Assert.Equal(1, Options.Parse(new[] { "--players", "x" }).Players);
        }

        [Fact]
        public void Parse_Camera_NumberAndRange()
        {
            Assert.Equal("c03", Options.Parse(new[] { "--camera", "c3" }).Camera);
            Assert.Equal("c07", Options.Parse(new[] { "--camera", "7" }).Camera);
            Assert.Null(Options.Parse(new[] { "--camera", "c99" }).Camera);
            Assert.Equal("c02", Options.Parse(new[] { "--camera2", "2" }).Camera2);
        }

        [Fact]
        public void Parse_ZoomAndSpeed_RangeChecks()
        {
            Assert.Equal(2.5, Options.Parse(new[] { "--zoom", "2.5" }).Zoom);
            Assert.Null(Options.Parse(new[] { "--zoom", "5" }).Zoom);
            Assert.Equal(1.2, Options.Parse(new[] { "--speed", "1.2" }).Speed);
            Assert.Null(Options.Parse(new[] { "--speed", "-1" }).Speed);
            Assert.Equal(12.0, Options.Parse(new[] { "--shot-after", "12" }).ShotAfterSec);
            Assert.Equal(8.0, Options.Parse(new[] { "--shot-after", "0" }).ShotAfterSec);
        }

        [Fact]
        public void Parse_JournalPair_SceneCheck_TourSet_ScanWindow()
        {
            Assert.Contains("--journal", Options.Parse(new[] { "--journal", "--no-journal" }).ParseError!);
            var sc = Options.Parse(new[] { "--scene-check", "sub/scene.json" });
            Assert.True(sc.SceneCheck);
            Assert.Equal("sub/scene.json", sc.SceneCheckPath);
            var ts = Options.Parse(new[] { "--tour-set", "set.txt" });
            Assert.Equal("data/preview/tour", ts.Tour);
            Assert.True(ts.NoSensor);
            var sw = Options.Parse(new[] { "--scan-window", "800x600" });
            Assert.Equal(800.0, sw.ScanWindowW);
            Assert.Equal(600.0, sw.ScanWindowH);
        }

        [Fact]
        public void Parse_ModeAndUi_ValidValues_InvalidIgnored()
        {
            Assert.Equal("scene", OptionsParser.Parse(new[] { "--mode", "scene" }).Mode);
            Assert.Equal("probe", OptionsParser.Parse(new[] { "--mode", "bogus" }).Mode);
            Assert.Equal("game", OptionsParser.Parse(new[] { "--ui", "game" }).Ui);
            Assert.Equal("debug", OptionsParser.Parse(new[] { "--ui", "bogus" }).Ui);
            Assert.Null(OptionsParser.Parse(new[] { "--mode", "scene", "--ui", "game" }).ParseError);
        }

        [Fact]
        public void Parse_Views_RangeChecks()
        {
            Assert.Equal(2, OptionsParser.Parse(new[] { "--views", "2" }).Views);
            Assert.Null(OptionsParser.Parse(new[] { "--views", "5" }).Views);
            Assert.Null(OptionsParser.Parse(new[] { "--views", "x" }).Views);
        }

        [Fact]
        public void Parse_Regress_ValidValues_CaptureNeedsReplay()
        {
            Assert.Equal("duo", OptionsParser.Parse(new[] { "--regress", "duo" }).Regress);
            Assert.Contains("--regress capture", OptionsParser.Parse(new[] { "--regress", "capture" }).ParseError!);
            var ok = OptionsParser.Parse(new[] { "--regress", "capture", "--replay", "s.jsonl" });
            Assert.Null(ok.ParseError);
            Assert.Equal("capture", ok.Regress);
            Assert.Equal("s.jsonl", ok.Replay);
        }

        [Fact]
        public void Parse_TourTimesAndZooms_ListsAndClamp()
        {
            var t = OptionsParser.Parse(new[] { "--tour-times", "5,3.5,0,-2,abc" });
            Assert.Equal(new[] { 5.0, 3.5 }, t.TourTimes);
            Assert.Null(t.TourZooms);
            var z = OptionsParser.Parse(new[] { "--tour-zooms", "0.5,4,2,2" });
            Assert.Equal(new[] { 1.0, 3.0, 2.0, 2.0 }, z.TourZooms);
            Assert.Null(z.TourTimes);
        }
    }
}
