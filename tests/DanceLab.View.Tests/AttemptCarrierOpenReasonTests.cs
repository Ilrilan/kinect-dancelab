// B7e (изменение автомата, specs/player/trial-architecture-change.md; долг доказательства A3):
// безоконная проверка причин пауз при открытии носителя. Фича попытки, владелец флага паузы,
// пишет в журнал явную причину, когда значение меняется: «смена ракурса» (носитель открылся после
// смены ракурса, ResumeOrHold) и «носитель открыт» (носитель открылся в ожидании начальной позы
// или за экраном показа, HoldAtZero); без изменения значения причины нет. Журнал настоящий, во
// временном каталоге; наблюдатель paused зарегистрирован как в окне
// (MainWindow.RegisterJournalWatchers), поэтому строка без причины получает его умолчание.

using System;
using System.IO;
using System.Linq;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Причины пауз при открытии носителя: фича с подставными поверхностями в одном
    /// STA-потоке (владение WPF у носителей), журнал читается назад с диска.</summary>
    public class AttemptCarrierOpenReasonTests : IDisposable
    {
        private readonly string root;

        private StubAttemptHost host = null!; // данные носителя «стоит или идёт» читает тест (C1c-2)

        public AttemptCarrierOpenReasonTests()
        {
            root = Path.Combine(Path.GetTempPath(), "carrier-open-reasons-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Фича с журналом (часы теста стоят на нуле: строк slow не будет); звать в STA-потоке.</summary>
        private AttemptFeature CreateFeature(SessionJournal journal)
        {
            host = new StubAttemptHost();
            host.SetupWpf();
            var card = new StubAttemptCard();
            var media = new StubAttemptMedia();
            var history = new StubAttemptHistory();
            var login = new StubAttemptLogin();
            var views = new StubAttemptViews();
            var scene = new StubAttemptScene();
            return new AttemptFeature(host, new StubAttemptView(), journal, new RestartState(), host.CarrierStateValue,
                host.MediaValue, host.Media2Value, host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                () => views, () => scene, new StubAttemptFlow());
        }

        /// <summary>Строки state журнала: их пишет только наблюдатель paused; файл читает читатель
        /// окна (писатель держит файл открытым, FileShare.ReadWrite).</summary>
        private static JournalLine[] PauseStates(SessionJournal journal)
        {
            return MainWindow.ReadJournalLines(journal.Path)
                .Select(JournalLine.Parse)
                .Where(line => line.Kind == "state")
                .ToArray();
        }

        /// <summary>Факт 1: носитель открылся после смены ракурса. Пауза снята — причина
        /// «смена ракурса»; вызов без изменения значения причины не ставит (следующая смена
        /// без причины получает умолчание наблюдателя).</summary>
        [Fact]
        public void ResumeOrHold_ReasonOnlyWhenPauseChanges()
        {
            StaRunner.Run(() =>
            {
                var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
                var feature = CreateFeature(journal);
                IAttemptActions actions = feature;
                journal.Watch("paused", () => feature.Paused ? "да" : "нет", "поза остановки танца");
                journal.BeginTick(); // первое наблюдение запоминается без строки: паузы нет
                actions.ResumeOrHold(resume: true); // паузы не было: значение не изменилось
                journal.EndTick();
                Assert.Empty(PauseStates(journal));

                host.CarrierStateValue.Halted = true; // пауза поставлена другим путём: вне этого факта
                journal.BeginTick(); // записана с умолчанием наблюдателя, причина прошлого тика сброшена
                actions.ResumeOrHold(resume: true); // носитель открылся после смены ракурса: пауза снята
                journal.EndTick();
                var states = PauseStates(journal);
                Assert.Equal(2, states.Length);
                Assert.Equal("да", states[1].From);
                Assert.Equal("нет", states[1].To);
                Assert.Equal("смена ракурса", states[1].Reason);

                journal.BeginTick(); // причина прошлого изменения сброшена
                actions.ResumeOrHold(resume: true); // паузы нет и не было: причина не ставится
                host.CarrierStateValue.Halted = true; // смена без причины после вызова без изменения
                journal.EndTick();
                Assert.Equal(3, PauseStates(journal).Length);
                Assert.Equal("поза остановки танца", PauseStates(journal)[2].Reason); // умолчание наблюдателя
                journal.Dispose();
            });
        }

        /// <summary>Факт 2: носитель открылся за экраном показа — пауза поставлена с причиной
        /// «носитель открыт»; открылся вне ожидания — пауза снята с той же причиной; вызов без
        /// изменения значения строки не пишет.</summary>
        [Fact]
        public void HoldAtZero_ReasonOnlyWhenPauseChanges()
        {
            StaRunner.Run(() =>
            {
                var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
                var feature = CreateFeature(journal);
                IAttemptActions actions = feature;
                journal.Watch("paused", () => feature.Paused ? "да" : "нет", "поза остановки танца");
                journal.BeginTick(); // первое наблюдение запоминается без строки: паузы нет
                Assert.True(actions.HoldAtZero(previewScreenOpen: true)); // носитель держится на нуле
                journal.EndTick();
                Assert.True(feature.Paused);
                Assert.Equal("носитель открыт", PauseStates(journal)[0].Reason);

                journal.BeginTick();
                Assert.False(actions.HoldAtZero(previewScreenOpen: false)); // открылся в игре: держать нечего
                journal.EndTick();
                Assert.False(feature.Paused);
                Assert.Equal("носитель открыт", PauseStates(journal)[1].Reason);

                journal.BeginTick();
                Assert.False(actions.HoldAtZero(previewScreenOpen: false)); // паузы нет и не было
                journal.EndTick();
                Assert.Equal(2, PauseStates(journal).Length);
                journal.Dispose();
            });
        }
    }
}
