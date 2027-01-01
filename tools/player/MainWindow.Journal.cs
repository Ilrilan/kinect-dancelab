// MainWindow.Journal.cs — журнал сеанса, отладочный лог SayDebug; история попыток переехала
// в Features/HistoryFeature.cs (T111f5c, specs/player/architecture.md, шаблон выноса
// фичи). Механический перенос из MainWindow.cs (T111f5a1): класс стал partial, члены — слово в слово.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Устройство часов окна (T112s-a6, D2, проводка T112s-a9): единый источник
        /// всемирного времени; окно передаёт эти часы фичам и службам при создании, строка gap
        /// ниже читает их же; по умолчанию рабочие часы, тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Наблюдаемые состояния журнала (T110ad2, таблица контракта): регистрируются
        /// один раз после создания журнала; причины без ввода — по таблице контракта. Наблюдатели
        /// stage и screen сняты 26.12.2026 (T111f6b, specs/player/debug-journal.md, редакция 6):
        /// смены экрана и ступени пишет строкой flow в момент смены координатор.</summary>
        internal void RegisterJournalWatchers() // internal: WindowJournal (T111f8mw1)
        {
            var inv = CultureInfo.InvariantCulture;
            journal?.Watch("ui", () => settingsState.UiMode.ToString());
            journal?.Watch("gestures", () => gestures.Enabled ? "вкл" : "выкл");
            journal?.Watch("duo", () => DuoLoginEngaged() ? "вдвоём" : "один");
            journal?.Watch("ritual", () => DuoLoginEngaged()
                ? "слева " + windowLoginState.DuoRitualState[0].Phase + ", справа " + windowLoginState.DuoRitualState[1].Phase
                : ritualState.LastRitualState.Phase.ToString(), "счёт ритуала телом игрока");
            journal?.Watch("scene-setup", () => sceneSetupState.SceneSetupActive
                ? sceneSetupState.Stage + ", круг " + sceneSetupState.SceneSetupRound.ToString(inv)
                    + (sceneSetupState.Stage == SceneSetupStage.Diagonal || sceneSetupState.Stage == SceneSetupStage.Ready
                        ? string.Empty // круг и место ещё не начались (T110af3b)
                        : ", место " + SceneSetupPlaceName(sceneSetupState.Place))
                    + ", точка " + (sceneSetupState.SceneSetupPoint + 1).ToString(inv)
                : "нет", "часы: настройка сцены");
            journal?.Watch("scene-check", () => sceneCheckFeature.sceneCheckActive
                ? "точка " + (sceneCheckFeature.sceneCheckIndex + 1).ToString(inv)
                : "нет", "часы: быстрая проверка");
            journal?.Watch("people", PeopleWatch, "сенсор");
        }


        /// <summary>Значение наблюдателя people (T110ad2, S131, T131b1): номера людей в кадре,
        /// ближайший, человек жестов и выходы пикера — игрок, второй, потерян, новичок;
        /// кадров нет — «нет кадров».</summary>
        private string PeopleWatch()
        {
            var s = session;
            var frame = s?.Latest;
            if (s == null || frame == null || frame.Users.Count == 0)
            {
                return "нет кадров";
            }

            var inv = CultureInfo.InvariantCulture;
            var ids = new List<int>(frame.Users.Count);
            foreach (var user in frame.Users)
            {
                ids.Add(user.Id);
            }

            ids.Sort();
            var nearest = NearestUserId(frame, s.TrackerId);
            return "люди " + string.Join(",", ids) + ", ближайший "
                + (nearest >= 0 ? nearest.ToString(inv) : "нет") + ", жесты "
                + (gesturePersonId.HasValue ? gesturePersonId.Value.ToString(inv) : "нет")
                + ", игрок " + (playerPicker.PlayerId.HasValue ? playerPicker.PlayerId.Value.ToString(inv) : "нет")
                + "; второй " + (playerPicker.DuoId.HasValue ? playerPicker.DuoId.Value.ToString(inv) : "нет")
                + "; потерян " + (playerPicker.PlayerLost ? "да" : "нет")
                + "; новичок " + (playerPicker.NewcomerId.HasValue ? playerPicker.NewcomerId.Value.ToString(inv) : "нет");
        }


        /// <summary>Сенсорная строка тика (T110ad2, S5): sensor не чаще раза в секунду; окно
        /// собирает только вступление строки — «кадров/с …, людей N», части курсора и головы
        /// добавляет владелец курсора (GestureController.WriteSensorLine, T111f2a); тишина живого
        /// сенсора дольше полсекунды — одна строка gap на пропуск с числом секунд без кадров.</summary>
        private void JournalSensor()
        {
            var s = session;
            var live = s != null && opts.Replay == null && !opts.NoSensor;
            if (live && lastSensorFrameUtc.HasValue)
            {
                var nowUtc = Clock.UtcNow;
                var quiet = (nowUtc - lastSensorFrameUtc.Value).TotalSeconds;
                if (quiet > 0.5 && (nowUtc - lastGapNoteUtc).TotalSeconds > 0.5)
                {
                    journal?.Note("gap", "нет кадров " + quiet.ToString("0.0", CultureInfo.InvariantCulture) + " с");
                    lastGapNoteUtc = nowUtc;
                }
                else if (quiet <= 0.5)
                {
                    lastGapNoteUtc = DateTime.MinValue; // кадры пошли: следующий пропуск пишется заново
                }
            }

            var inv = CultureInfo.InvariantCulture;
            var people = s?.Latest?.Users.Count ?? 0;
            gestures.WriteSensorLine("кадров/с " + (s?.SkeletonFps ?? 0.0).ToString("0.0", inv)
                + ", людей " + people.ToString(inv)); // вступление такта: курсор и голову добавляет владелец (T111f2a)
        }


        /// <summary>Число папок проверочных сеансов (T110ad2, шаг регрессии «отладочная запись сеанса»).</summary>
        internal static int PreviewSessionDirCount() // internal: Regression/PreGameNewcomerJournalRegression (T111f8sr)
        {
            var dir = Path.Combine(RepoRoot(), "data", "preview", "sessions");
            return Directory.Exists(dir) ? Directory.GetDirectories(dir).Length : 0;
        }


        /// <summary>Чтение строк журнала сеанса, пока писатель держит файл открытым (T110ai1,
        /// общий метод шагов регрессии): FileShare.ReadWrite — File.ReadAllLines на net48 даёт
        /// IOException; файла нет — пустой список.</summary>
        internal static List<string> ReadJournalLines(string path) // internal: Regression/PreGameSceneSetupAccuracyRegression (К16-g)
        {
            var lines = new List<string>();
            if (!File.Exists(path))
            {
                return lines;
            }

            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            string? raw;
            while ((raw = reader.ReadLine()) != null)
            {
                lines.Add(raw);
            }

            return lines;
        }


        /// <summary>Имена игроков для строки попытки (T110ad2): профиль входа или имена мест.</summary>
        private string AttemptPlayersText()
        {
            if (DuoAttemptOn())
            {
                return (duoSlotProfiles[0]?.Name ?? "нет") + ", " + (duoSlotProfiles[1]?.Name ?? "нет");
            }

            return profiles.Current?.Name ?? "нет";
        }


        /// <summary>Остановка записи скелета сеанса (S2, T110ad2): кадры суммируются для строки закрытия.</summary>
        private void StopSessionRecorder()
        {
            var r = sessionRecorder;
            sessionRecorder = null;
            if (r == null)
            {
                return;
            }

            try
            {
                sessionSkeletonFrames += r.Stop();
            }
            catch (Exception)
            {
                // закрытие сеанса: ошибка записи скелета не роняет окно (S8)
            }
        }


        /// <summary>Отладочная печать окна: в статусную строку (образец — «Профили не сохранены»)
        /// и в журнал регрессии (образец — «сходство N» через saySink).</summary>
        private void SayDebug(string line)
        {
            windowLoginState.SaySink?.Invoke(line);
            SetStatus(line);
            journal?.Note("debug", line); // отладочная строка окна в журнал (T110ad2, контракт «SayDebug»)
        }


        // Пересылки области истории попыток (T111f5c): тела — в Features/HistoryFeature.cs;
        // пересылки остаются, пока методы зовут другие области окна и проверки (Regression/,
        // Shots/) — шаблон выноса фичи, п. 5.
        internal void EnsureHistory() => historyFeature.EnsureHistory(); // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)

        internal double TrackDurationSec() => historyFeature.TrackDurationSec(); // internal: Regression/PreGameHistoryAttemptsRegression (T111f8sr)


        private void AppendAttemptsForAll(bool done, double sec) => historyFeature.AppendAttemptsForAll(done, sec);

        internal void AppendAttempt(bool done, double sec) => historyFeature.AppendAttempt(done, sec); // internal: Regression/PreGameDemoHistoryRegression (T111f8sr)

        private void AppendAttempt(bool done, double sec, PlayerRun run) => historyFeature.AppendAttempt(done, sec, new DuoRunForward(run)); // адаптер над вложенным типом окна (T111f5b2)

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        private LiveRecorder? sessionRecorder;
        private DateTime? lastSensorFrameUtc;
        private DateTime lastGapNoteUtc = DateTime.MinValue;
    }
}
