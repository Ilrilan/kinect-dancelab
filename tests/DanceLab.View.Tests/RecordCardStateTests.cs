// T111f8pgc1; T112s-c6h: безоконные проверки состояния карточки записи (RecordCardState):
// запоминание входов окна SetRecord…SetViewsState и строка состояния. Заглушка IPreGameCardHost
// записывает вызовы операций окна без создания элементов WPF; настоящие элементы WPF проверяет
// PreGameChromeContentTests.

using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Состояние карточки записи (T111f8pgc1; T112s-c6h): входы окна и строка состояния.</summary>
    public class RecordCardStateTests
    {
        /// <summary>Подставная поверхность окна: показанный экран, журнал вызовов операций.</summary>
        private sealed class StubHost : IPreGameCardHost
        {
            public PreGameScreen Screen = PreGameScreen.Login;
            public List<string> Calls { get; } = new List<string>();
            public int ShownViewCount { get; set; } = 1;
            public bool SecondRowOpen { get; set; } = true;
            public string CameraPageText { get; set; } = "1 из 2";
            public string CameraHintText { get; set; } = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад";
            public PreGameScreen CurrentScreen => Screen;
            public void HighlightRecordSpeed(double shownSpeed)
                => Calls.Add("HighlightRecordSpeed " + shownSpeed.ToString(CultureInfo.InvariantCulture));
            public void MarkCameraButtonSelected(int number) => Calls.Add("MarkCameraButtonSelected " + number);
            public void SetStatusHintText(string text) => Calls.Add("SetStatusHintText " + text);
            public void ClearStatusHintInlines() => Calls.Add("ClearStatusHintInlines");
            public void RebuildRecord() => Calls.Add("RebuildRecord");
            public void RebuildCamera() => Calls.Add("RebuildCamera");
            public void RebuildViews() => Calls.Add("RebuildViews");
            public void BuildCameraPositionRows() => Calls.Add("BuildCameraPositionRows");
            public void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
                => Calls.Add("BuildRecordCard " + title + " | " + difficulty + " | " + cameraText + " | " + takeText);
            public void SetBreadcrumbs() => Calls.Add("SetBreadcrumbs");
            public void SetStatusLine(string text) => Calls.Add("SetStatusLine " + text);
        }

        /// <summary>Запись каталога: связка стиля LO с номером типа и (для исполнения) танцором.</summary>
        private static RecordEntry Entry(string seq, string typeNo, string dancer = "")
            => new RecordEntry(seq, "LO", advanced: false, typeNo: typeNo, source: "smpl", dancer: dancer);

        /// <summary>(1) SetRecord запоминает запись и на карточке зовёт перестройку и хлебные крошки.</summary>
        [Fact]
        public void SetRecord_RemembersEntry_RebuildsAndBreadcrumbs()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Record };
                var state = new RecordCardState(host);
                var entry = Entry("gLO_sBM_cAll_d14", "14");
                state.SetRecord(entry);
                Assert.Same(entry, state.CurrentRecord);
                Assert.Equal(new[] { "RebuildRecord", "SetBreadcrumbs" }, host.Calls);
            });
        }

        /// <summary>(2) SetTakes запоминает список исполнений и текущее; на чужом экране перестроек нет.</summary>
        [Fact]
        public void SetTakes_RemembersTakesAndCurrent_WithoutRebuildOnOtherScreen()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Login };
                var state = new RecordCardState(host);
                var take1 = Entry("gLO_sFM_c01_d04", "14", dancer: "04");
                var take2 = Entry("gLO_sFM_c01_d05", "14", dancer: "05");
                state.SetTakes(new List<RecordEntry> { take1, take2 }, take2);
                Assert.Equal(2, state.Takes.Count);
                Assert.Same(take2, state.TakeCurrent);
                Assert.Empty(host.Calls);
            });
        }

        /// <summary>(3) SetSpeed запоминает скорость и на карточке зовёт HighlightRecordSpeed.</summary>
        [Fact]
        public void SetSpeed_RemembersSpeed_AndHighlightsMatchingStep()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Record };
                var state = new RecordCardState(host);
                state.SetSpeed(1.5);
                Assert.Equal(1.5, state.ShownSpeed);
                state.SetSpeed(2.0);
                Assert.Equal(2.0, state.ShownSpeed);
                Assert.Equal(new[] { "HighlightRecordSpeed 1.5", "HighlightRecordSpeed 2" }, host.Calls);
            });
        }

        /// <summary>(4) SetCameraPositions запоминает положения, пустой список даёт все девять, «Ракурс» перестраивается.</summary>
        [Fact]
        public void SetCameraPositions_RemembersPositions_AndRebuildsCameraScreen()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Camera };
                var state = new RecordCardState(host);
                state.SetCameraPositions(new List<int> { 2, 5 });
                Assert.Equal(new[] { 2, 5 }, state.CameraPositions);
                state.SetCameraPositions(new List<int>());
                Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, state.CameraPositions);
                Assert.Equal(new[] { "RebuildCamera", "RebuildCamera" }, host.Calls);
            });
        }

        /// <summary>(5) SetViewCamera запоминает ракурс и число доступных положений.</summary>
        [Fact]
        public void SetViewCamera_RemembersCameraAndAvailableCount()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Login };
                var state = new RecordCardState(host);
                state.SetViewCamera("c07", 5, gameForm: true);
                Assert.Equal("c07", state.ShownViewCamera);
                Assert.Equal(5, state.ShownViewAvailable);
                Assert.Empty(host.Calls); // чужой экран: только запоминание, как у SetSpeed
            });
        }

        /// <summary>(6) SetViewsState сжимает число ракурсов к 1-2, один закрывает ряд второго вида,
        /// на «Ракурсе» строка подсказки передаётся в SetStatusHintText.</summary>
        [Fact]
        public void SetViewsState_NormalizesCount_BuildsCameraStatusLine()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Camera };
                var state = new RecordCardState(host);
                state.SetViewsState(2, "c07");
                Assert.Equal(2, host.ShownViewCount);
                Assert.True(host.SecondRowOpen);
                const string expectedLine = "1 из 2 · Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";
                Assert.Equal(expectedLine, state.RecordStatusText);
                Assert.Equal("SetStatusHintText " + expectedLine, host.Calls[host.Calls.Count - 1]);
                state.SetViewsState(3, "c09"); // чужое число сжимается к одному
                Assert.Equal(1, host.ShownViewCount);
                Assert.False(host.SecondRowOpen);
                Assert.Equal(new[]
                {
                    "BuildCameraPositionRows",
                    "SetStatusHintText " + expectedLine,
                    "BuildCameraPositionRows",
                    "SetStatusHintText " + expectedLine,
                }, host.Calls);
            });
        }

        /// <summary>(6c) Основной ракурс назван в строке состояния карточки.</summary>
        [Fact]
        public void StatusLine_NamesMainCamera()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Record };
                var state = new RecordCardState(host);
                state.SetViewsState(1, "c09"); // один ракурс: ряда второго вида нет
                state.SetRecord(Entry("gLO_sBM_cAll_d14", "14"));
                state.SetViewCamera("c01", 9, gameForm: false); // подпись актёра: «Ракурс c01»
                Assert.Equal("Локинг · Связка 14 · Сложность — · Ракурс c01", state.RecordStatusText);
            });
        }

        /// <summary>(6b) Экран «Ракурс»: выбор ракурса зовёт MarkCameraButtonSelected и
        /// SetStatusHintText с индикатором страницы или без него.</summary>
        [Fact]
        public void CameraStatusLine_PageIndicatorPrefixFollowsHost()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Camera, CameraPageText = string.Empty };
                var state = new RecordCardState(host);
                state.SetViewCamera("c03", 9, gameForm: true);
                const string withoutPage = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";
                Assert.Equal(withoutPage, state.RecordStatusText);
                Assert.Equal(new[]
                {
                    "MarkCameraButtonSelected 3",
                    "SetStatusHintText " + withoutPage,
                }, host.Calls);
                host.Calls.Clear();
                host.CameraPageText = "2 из 2";
                state.SetViewCamera("c03", 9, gameForm: true);
                Assert.Equal("2 из 2 · " + withoutPage, state.RecordStatusText);
                Assert.Equal(new[]
                {
                    "MarkCameraButtonSelected 3",
                    "SetStatusHintText 2 из 2 · " + withoutPage,
                }, host.Calls);
            });
        }

        /// <summary>(7) Строка состояния карточки складывается из записи, исполнения и ракурса;
        /// на экране записи ClearStatusHintInlines идёт перед SetStatusLine и BuildRecordCard.</summary>
        [Fact]
        public void StatusLine_CombinesRecordTakeAndCamera_AsClassDid()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { Screen = PreGameScreen.Record };
                var state = new RecordCardState(host);
                state.SetRecord(Entry("gLO_sBM_cAll_d14", "14"));
                var take1 = Entry("gLO_sFM_c01_d04", "14", dancer: "04");
                var take2 = Entry("gLO_sFM_c01_d05", "14", dancer: "05");
                state.SetTakes(new List<RecordEntry> { take1, take2 }, take1);
                state.SetViewCamera("c03", 7, gameForm: false);
                Assert.Equal("Локинг · Связка 14 · Сложность — · исполнение Танцор 4 · без видео (1 из 2) · Ракурс c03",
                    state.RecordStatusText);
                Assert.Equal("ClearStatusHintInlines", host.Calls[host.Calls.Count - 3]);
                Assert.Equal("SetStatusLine ", host.Calls[host.Calls.Count - 2]);
                Assert.Equal("BuildRecordCard Связка 14 | Сложность — | Ракурс c03 | Танцор 4 · без видео (1 из 2)",
                    host.Calls[host.Calls.Count - 1]);
            });
        }
    }
}
