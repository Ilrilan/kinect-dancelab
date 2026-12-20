// MainWindow.Journal.cs — журнал сеанса и история попыток, отладочный лог SayDebug.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Наблюдаемые состояния журнала (T110ad2, таблица контракта): регистрируются
        /// один раз после создания журнала; причины без ввода — по таблице контракта.</summary>
        private void RegisterJournalWatchers()
        {
            var inv = CultureInfo.InvariantCulture;
            journal?.Watch("stage", () => stage.ToString());
            journal?.Watch("screen", () => stage == Stage.PreGame ? preGame.CurrentScreen.ToString() : string.Empty);
            journal?.Watch("ui", () => uiMode.ToString());
            journal?.Watch("gestures", () => gestures.Enabled ? "вкл" : "выкл");
            journal?.Watch("duo", () => DuoLoginEngaged() ? "вдвоём" : "один");
            journal?.Watch("ritual", () => DuoLoginEngaged()
                ? "слева " + duoRitualState[0].Phase + ", справа " + duoRitualState[1].Phase
                : lastRitualState.Phase.ToString(), "счёт ритуала телом игрока");
            journal?.Watch("scene-setup", () => sceneSetupActive
                ? sceneSetupStage + ", круг " + sceneSetupRound.ToString(inv)
                    + (sceneSetupStage == SceneSetupStage.Diagonal || sceneSetupStage == SceneSetupStage.Ready
                        ? string.Empty // круг и место ещё не начались (T110af3b)
                        : ", место " + SceneSetupPlaceName(sceneSetupPlace))
                    + ", точка " + (sceneSetupPoint + 1).ToString(inv)
                : "нет", "часы: настройка сцены");
            journal?.Watch("scene-check", () => sceneCheckActive
                ? "точка " + (sceneCheckIndex + 1).ToString(inv)
                : "нет", "часы: быстрая проверка");
            journal?.Watch("paused", () => paused ? "да" : "нет", "поза остановки танца");
            journal?.Watch("final", () => finalShown ? "да" : "нет", "конец трека");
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
                var nowUtc = DateTime.UtcNow;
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
        private static int PreviewSessionDirCount()
        {
            var dir = Path.Combine(RepoRoot(), "data", "preview", "sessions");
            return Directory.Exists(dir) ? Directory.GetDirectories(dir).Length : 0;
        }


        /// <summary>Чтение строк журнала сеанса, пока писатель держит файл открытым (T110ai1,
        /// общий метод шагов регрессии): FileShare.ReadWrite — File.ReadAllLines на net48 даёт
        /// IOException; файла нет — пустой список.</summary>
        private static List<string> ReadJournalLines(string path)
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
            saySink?.Invoke(line);
            SetStatus(line);
            journal?.Note("debug", line); // отладочная строка окна в журнал (T110ad2, контракт «SayDebug»)
        }


        /// <summary>Файл истории профиля (specs/player/trial-history.md, раздел 1, T103c):
        /// history/&lt;id профиля&gt;.jsonl в каталоге файла профилей.</summary>
        private string HistoryPath(string profileId) =>
            Path.Combine(Path.GetDirectoryName(profilesPath) ?? string.Empty, "history", profileId + ".jsonl");


        /// <summary>История для показа (trial-history, раздел 6, T103d2a): читается при первом
        /// показе экрана профиля или карточки записи (не при старте окна), из файла текущего
        /// профиля; в состояниях снимков с демонстрационной историей — DemoHistory.Build(),
        /// файл не читается. Смена профиля сбрасывает список: у нового владельца он читается
        /// заново. Повторный вызов с тем же владельцем список не перечитывает.</summary>
        private void EnsureHistory()
        {
            var profileId = profiles.CurrentId ?? string.Empty;
            var owner = (demoHistory ? "demo|" : string.Empty) + profileId;
            if (historyOwner == owner)
            {
                return;
            }

            historyOwner = owner;
            history = demoHistory
                ? DemoHistory.Build()
                : profileId.Length == 0 ? Array.Empty<TrialAttempt>() : TrialHistory.Load(HistoryPath(profileId));
            preGame.SetHistory(history);
            RefreshRecommendations(); // варианты «Что потренировать дальше» по новой истории (T103d2b)
        }


        /// <summary>Длительность танца по тому, что окно знает о записи: время последнего кадра
        /// эталона (как на тике при конце записи); эталона нет — 0.</summary>
        private double TrackDurationSec() =>
            track != null && track.Frames.Count > 0 ? track.Frames[track.Frames.Count - 1].TSec : 0.0;


        /// <summary>Удаление профиля удаляет его историю (S4); файла нет — делать нечего. Ошибка
        /// удаление профиля не ломает — отладочная печать.</summary>
        private void DeleteHistoryFile(string profileId)
        {
            try
            {
                var path = HistoryPath(profileId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                SayDebug(uiMode == UiMode.Game
                    ? "История профиля не удалена."
                    : "История профиля не удалена. " + ex.Message);
            }
        }


        /// <summary>Запись попытки одиночной игры (specs/player/trial-history.md, раздел 2, T103c):
        /// те же поля окна, что были — оценка, профиль и накопители soloBody (T107d).</summary>
        private void AppendAttempt(bool done, double sec)
        {
            var open = attemptOpen;
            attemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, profiles.CurrentId, lastScore, coverageSum, coverageCount, open);
        }


        /// <summary>Запись попытки игрока пары (trial-duel, раздел 4 «История», T107d): его профиль,
        /// его оценка (Total01, Errors) и среднее покрытие по его накопителям, его признак
        /// «попытка в ходу» и то же правило трети танца; игрок без оценки не пишется. Файл —
        /// тот же HistoryPath по идентификатору профиля игрока, названия и стиль записи те же.</summary>
        private void AppendAttempt(bool done, double sec, PlayerRun run)
        {
            var open = run.AttemptOpen;
            run.AttemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, run.ProfileId, run.LastScore, run.CoverageSum, run.CoverageCount, open);
        }


        /// <summary>Запись попыток в историю при конце попытки (trial-duel, T107d): вдвоём — по
        /// записи на каждого игрока, одиночная игра — одна запись, как раньше.</summary>
        private void AppendAttemptsForAll(bool done, double sec)
        {
            if (DuoAttemptOn())
            {
                AppendAttempt(done, sec, duoPlayers[0]);
                AppendAttempt(done, sec, duoPlayers[1]);
                return;
            }

            AppendAttempt(done, sec);
        }


        /// <summary>Стиль, класс, номер и название записи для строки истории (trial-history,
        /// раздел 2, T103c): из каталога, название — как показывает карточка записи; записи нет
        /// ни в одном каталоге — разбор имени seq, как в GameTrackTitle. Общий путь попыток
        /// (AppendAttemptCore) и показов (WritePreviewRow, S106, T109o2).</summary>
        private void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        {
            var entry = TitleEntry(opts.Seq);
            if (entry != null)
            {
                style = entry.GenreCode;
                level = entry.Full ? "full" : entry.Advanced ? "advanced" : "basic";
                typeNo = entry.Full ? string.Empty : entry.TypeNo;
                // название — вторая строка правой колонки карточки записи, без заголовка уровня
                title = entry.Full
                    ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                    : entry.GenreName;
            }
            else
            {
                // записи нет ни в одном каталоге: стиль, класс и номер из имени, как в GameTrackTitle
                var parts = opts.Seq.Split('_');
                style = parts.Length > 0 ? parts[0].TrimStart('g') : string.Empty;
                level = parts.Length > 1 && parts[1] == "sFM" ? "advanced" : "basic";
                typeNo = string.Empty;
                title = string.Empty;
                if (parts.Length > 4)
                {
                    var number = Regex.Match(parts[4], @"\d+");
                    if (number.Success)
                    {
                        typeNo = number.Value;
                    }
                }
            }
        }


        /// <summary>
        /// Ядро записи попытки в историю профиля (specs/player/trial-history.md, раздел 2, T103c).
        /// Оконченная — из FinishPlayback (sec — длительность на конец), прерванная — из
        /// BackToLibrary, RestartFromZero (до сброса оценки) и StopNow (до остановки сенсора)
        /// с часами трека в момент ухода. Пишется только попытка в ходу с оценкой при выбранном
        /// профиле; прерванная — только если протанцована треть танца и больше, более ранняя
        /// остановка не пишется. Попытка без сенсора не пишется сама: без сенсора нет оценки и
        /// признак «попытка в ходу» не поднимается (отдельной проверки флага нет, чтобы шаги
        /// регрессии могли задать оценку руками). Ошибка записи (диск, права) игру не прерывает —
        /// отладочная печать. Вдвоём (T107d) вызывается по разу на каждого игрока с его данными.
        /// </summary>
        private void AppendAttemptCore(bool done, double sec, string? profileId, TrialScore? score,
            double covSum, int covCount, bool open)
        {
            if (!open)
            {
                return; // попытки в ходу нет — писать нечего
            }

            if (demoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (!done && sec < TrackDurationSec() / 3.0)
            {
                return; // прервана раньше трети танца — в историю не попадает (раздел 2, S2)
            }

            if (score == null || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var historyFile = HistoryPath(profileId!); // не пусто: проверено выше
            try
            {
                CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var coverage = covCount > 0 ? covSum / covCount : 0.0;
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, opts.Seq, style, level, typeNo, title,
                    score.Total01, score.Errors, coverage, sec, speedFactor, done);
                TrialHistory.Append(historyFile, attempt);
                // попытка дописывается и в список в памяти окна (trial-history, раздел 6):
                // карточка записи и раздел «История» видят её без перечитывания файла; список
                // чужого профиля не трогается — он будет перечитан при следующем показе
                if (historyOwner == profileId)
                {
                    var updated = new List<TrialAttempt>(history) { attempt };
                    history = updated;
                    preGame.SetHistory(history);
                    RefreshRecommendations(); // новая попытка меняет варианты (T103d2b)
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                SayDebug(uiMode == UiMode.Game
                    ? "История попытки не сохранилась."
                    : "История попытки не сохранилась. " + ex.Message);
            }
        }
    }
}
