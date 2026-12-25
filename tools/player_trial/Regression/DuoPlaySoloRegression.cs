// Regression/DuoPlaySoloRegression.cs — сегмент «история временного хранилища и одиночная
// попытка» прогона duo (trial-duel, T107d, S11, нарезка DuoRegression.cs, T111f8sr15,
// specs/player/trial-architecture.md): после попытки вдвоём в истории два файла <id>.jsonl
// с одной записью каждый, названы идентификаторами профилей; переключатель «Один» ставит
// playersCount 1, одиночная попытка не заводит два счётчика, боковых зон нет, плашка
// «Совпадение» видна, история не растёт — запись одна, у каждого профиля своя.
// Код перенесён слово в слово (T111f8sr15); обращение к членам окна — через window,
// к журналу проверок — через checks.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>Сегмент «история временного хранилища и одиночная попытка» прогона duo
    /// (T107d, S11).</summary>
    internal sealed class DuoPlaySoloRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoPlaySoloRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // история временного хранилища: два файла <id>.jsonl, по одной записи, профили разные
            // (запись mLO5 длится 7 секунд — оконченная попытка пишется без правила трети)
            var duoHistoryDir = Path.Combine(Path.GetDirectoryName(window.Profiles.profilesPath)!, "history");
            var leftId = window.duoPlayers[0].ProfileId;
            var rightId = window.duoPlayers[1].ProfileId;
            var leftFile = Path.Combine(duoHistoryDir, leftId + ".jsonl");
            var rightFile = Path.Combine(duoHistoryDir, rightId + ".jsonl");
            var leftLines = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
            var rightLines = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
            checks.Say("шаг=история left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                + " right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет")
                + " id-л=" + leftId + " id-п=" + rightId);
            checks.Assert(leftId != rightId && File.Exists(leftFile) && File.Exists(rightFile)
                        && leftLines.Length == 1 && rightLines.Length == 1,
                "в истории два файла профилей с одной записью каждый",
                "id разные=" + (leftId != rightId).ToString(inv)
                + ", left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                + ", right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет"));
            checks.Assert(leftId == window.profiles.Profiles.First(p => p.Name == "Аня").Id
                        && rightId == window.profiles.Profiles.First(p => p.Name == "Гость").Id,
                "файлы истории названы идентификаторами профилей игроков",
                "left=Аня? " + (leftId == window.profiles.Profiles.First(p => p.Name == "Аня").Id).ToString(inv)
                + ", right=Гость? " + (rightId == window.profiles.Profiles.First(p => p.Name == "Гость").Id).ToString(inv));

            // 12: одиночная попытка при playersCount 1 (S11, T107d): два счётчика не заводятся,
            // история не растёт — запись одна, у каждого профиля своя
            window.OpenRecord(window.opts.Seq);
            await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=игроки-1 playersCount=" + window.playersCount.ToString(inv));
            checks.Assert(window.playersCount == 1, "переключатель «Один» ставит playersCount 1",
                "playersCount=" + window.playersCount.ToString(inv));
            var leftScorerBefore = window.duoPlayers[0].Scorer;
            var rightScorerBefore = window.duoPlayers[1].Scorer;
            var leftLastBefore = window.duoPlayers[0].LastScore;
            var rightLastBefore = window.duoPlayers[1].LastScore;
            window.LoadRecord(window.opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
            window.ShowPreGame(false);
            var inGameSolo = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.track != null, TimeSpan.FromSeconds(12));
            window.Checks.StagePlay(window.paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
            window.SendKey(Key.R);
            await Task.Delay(2000);
            window.shell.UpdateLayout();
            checks.Say("шаг=соло-попытка stage=" + window.stage + " clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " leftScorer=" + ReferenceEquals(window.duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                + " rightScorer=" + ReferenceEquals(window.duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                + " duoViews=" + window.duoScreen.DuoViews.Visibility);
            checks.Assert(inGameSolo && ReferenceEquals(window.duoPlayers[0].Scorer, leftScorerBefore)
                        && ReferenceEquals(window.duoPlayers[1].Scorer, rightScorerBefore)
                        && ReferenceEquals(window.duoPlayers[0].LastScore, leftLastBefore)
                        && ReferenceEquals(window.duoPlayers[1].LastScore, rightLastBefore),
                "в одиночной попытке два счётчика не заводятся",
                "stage=" + window.stage
                + ", счётчики=" + ReferenceEquals(window.duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                + "/" + ReferenceEquals(window.duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                + ", оценки=" + ReferenceEquals(window.duoPlayers[0].LastScore, leftLastBefore).ToString(inv)
                + "/" + ReferenceEquals(window.duoPlayers[1].LastScore, rightLastBefore).ToString(inv));
            checks.Assert(window.duoScreen.DuoViews.Visibility == Visibility.Collapsed && window.views.Visibility == Visibility.Visible,
                "в одиночной игре боковых зон нет: views вместо сетки трёх колонок",
                "duoViews=" + window.duoScreen.DuoViews.Visibility + ", views=" + window.views.Visibility);
            checks.Assert(window.game.ScorePlateElement.Visibility == Visibility.Visible,
                "в одиночной попытке плашка «Совпадение» шапки видна",
                "plate=" + window.game.ScorePlateElement.Visibility);
            window.userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // тот же путь, что «К трекам»: команда автомата (C0)
            var leftLinesSolo = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
            var rightLinesSolo = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
            checks.Say("шаг=соло-история open=" + window.attemptOpen + " left=" + leftLinesSolo.Length
                + " right=" + rightLinesSolo.Length + " screen=" + window.preGame.CurrentScreen);
            checks.Assert(!window.attemptOpen && leftLinesSolo.Length == 1 && rightLinesSolo.Length == 1,
                "история при одиночной попытке не растёт: запись одна — у каждого профиля",
                "attemptOpen=" + window.attemptOpen + ", left=" + leftLinesSolo.Length.ToString(inv)
                + ", right=" + rightLinesSolo.Length.ToString(inv));
        }
    }
}
