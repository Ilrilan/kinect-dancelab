// Regression/PreGameNewcomerJournalRegression.cs — заключительные проверки прогона pregame
// (T111f8sr, нарезка водителей регрессий, specs/player/architecture.md): возврат в начало
// по новичку в центре (T131b2) и последний шаг — отладочная запись сеанса, журнал (T110ad2).
// Код перенесён слово в слово (T111f8sr12); обращение к членам окна — через window,
// к журналу проверок — через checks.

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Заключительные проверки прогона pregame: человек с мерками профиля становится
    /// игроком за 1,2 с, новичок в центре (X = 0) 5,5 с возвращает на экран входа, тот же
    /// человек в стороне (X = 1,2) возврата не вызывает (T131b2); с --journal файл журнала
    /// сеанса написан и каждая строка читается, без него журнал выключен и папки проверочных
    /// сеансов не появились (T110ad2).</summary>
    internal sealed class PreGameNewcomerJournalRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public PreGameNewcomerJournalRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public void Run(int previewSessionsBefore)
        {
            // T131b2: возврат в начало по новичку в центре (specs/player/trial-scene-players.md,
            // «Возврат в начало»). На экране стилей с выбранным профилем (сложение пикеру задано)
            // прогон подаёт синтетических людей вместо кадра (playerPickerFeed) и двигает время
            // пикера сам: сессии нет, до шага пикер кадров не получал — время идёт от нуля.
            // (а) человек с мерками профиля — игрок за 1,2 с; (б) он пропал, в центре (X = 0) 5,5 с
            // стоит другой (рост на 15 см больше, со сложением не совпадает) — возврат: экран входа,
            // текущего профиля нет, строка flow «… → PreGame.Login; Program; …»; (в) контроль: тот же
            // другой в стороне (X = 1,2) 5,5 с — экран не меняется. Окно потери игрока (PlayerLostSec
            // 1,5 с) прогон перескакивает: человек стоит непрерывно 5,5 с — больше NewcomerSec (5,0 с).
            window.preGame.Show(PreGameScreen.Styles);
            var known = window.profiles.Profiles.First(p => p.Name == "Аня");
            window.SelectProfile(known.Id); // сложение пикеру задано: ApplyProfiles → ApplyKnownBuilds (S131, T131b1)
            checks.Assert(window.profiles.Current != null, "возврат: сложение пикеру задано выбранным профилем",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null"));
            window.preGame.Show(PreGameScreen.Styles); // шаг начинается на экране стилей
            var build = known.Reference;
            var taller = new BodyMeasures(build.HeightM + 0.15, build.ShoulderM, build.HipM,
                build.ArmM, build.LegM, build.TorsoM, build.ShoulderElevDeg);
            var pickerT = 0.0;
            window.playerPickerFeed = new List<PersonAt> { new PersonAt(401, 2.5, 0.0, 1.0, build) };
            for (; pickerT < 1.2; pickerT += 1.0 / 30.0)
            {
                window.UpdatePlayerPicker(pickerT); // (а): время двигает прогон
            }

            checks.Assert(window.playerPicker.PlayerId == 401, "человек с мерками профиля стал игроком за 1,2 с",
                "playerId=" + (window.playerPicker.PlayerId?.ToString(inv) ?? "null"));

            window.playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 0.0, 1.0, taller) };
            pickerT += 1.6; // окно потери игрока (1,5 с) перескочено: игрок пропал
            var newcomerStart = pickerT;
            for (; pickerT < newcomerStart + 5.5; pickerT += 1.0 / 30.0)
            {
                window.UpdatePlayerPicker(pickerT); // (б): человек в центре 5,5 с — возврат срабатывает среди тиков
            }

            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login, "новичок в центре возвращает на экран входа",
                "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.profiles.Current == null, "после возврата текущего профиля нет",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null"));
            if (window.opts.Journal)
            {
                var programFlow = MainWindow.ReadJournalLines(window.journal == null ? string.Empty : window.journal.Path)
                    .Select(JournalLine.Parse)
                    .Any(l => l.Kind == "flow" && l.Details.Contains("→ PreGame.Login") && l.Details.Contains("; Program;"));
                checks.Assert(programFlow, "возврат записан строкой flow с источником Program",
                    "есть=" + programFlow.ToString(inv));
            }

            window.playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 1.2, 1.0, taller) };
            var sideStart = pickerT;
            for (; pickerT < sideStart + 5.5; pickerT += 1.0 / 30.0)
            {
                window.UpdatePlayerPicker(pickerT); // (в): контроль — тот же человек стоит в стороне
            }

            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Login, "человек в стороне (X = 1,2) возврата не вызывает",
                "screen=" + window.preGame.CurrentScreen);
            window.playerPickerFeed = null; // в конце шага прогон снимает подмену кадров (T131b2)

            // последний шаг: отладочная запись сеанса (T110ad2, контракт «Регрессия»):
            // с --journal файл журнала написан и каждая строка читается; без --journal журнал
            // выключен и число папок проверочных сеансов за прогон не изменилось
            if (window.opts.Journal)
            {
                // писатель журнала ещё жив (журнал закрывается в StopNow при Close): общий
                // метод читает с FileShare.ReadWrite — File.ReadAllLines на net48 даёт IOException
                var journalLines = MainWindow.ReadJournalLines(window.journal == null ? string.Empty : window.journal.Path);

                var truncated = 0;
                var kinds = new HashSet<string>();
                var hasProgramFlow = false; // строка перехода по программе вне возврата в начало (T111f6b)
                var hoverLines = 0; // строк state hover (T110ai1)
                var activateStart = false; // строка activate с курсором и «цель Старт» (T110ai1)
                foreach (var raw in journalLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Truncated)
                    {
                        truncated++;
                    }

                    kinds.Add(parsed.Kind);
                    hasProgramFlow |= parsed.Kind == "flow" && parsed.Details.Contains("; Program;")
                        && !parsed.Details.Contains("возврат в начало");
                    if (parsed.Kind == "state" && parsed.What == "hover")
                    {
                        hoverLines++; // наведение — строка state с именем hover (правка первого контура)
                    }

                    activateStart |= parsed.Kind == "input" && parsed.What == "activate"
                        && parsed.Details.Contains("курсор") && parsed.Details.Contains("цель Старт");
                }

                checks.Assert(window.journal != null && journalLines.Count > 0, "журнал сеанса существует и непуст",
                    "path=" + (window.journal?.Path ?? "нет") + ", строк=" + journalLines.Count.ToString(inv));
                checks.Assert(truncated == 0, "каждая строка журнала читается без обрыва",
                    "строк=" + journalLines.Count.ToString(inv) + ", оборванных=" + truncated.ToString(inv));
                checks.Assert(kinds.Contains("start") && kinds.Contains("input") && kinds.Contains("state")
                        && kinds.Contains("event"), "есть строки start, input, state, event",
                    "start=" + kinds.Contains("start") + ", input=" + kinds.Contains("input")
                        + ", state=" + kinds.Contains("state") + ", event=" + kinds.Contains("event"));
                checks.Assert(hasProgramFlow, "среди строк журнала есть переход по программе вне возврата в начало",
                    "есть=" + hasProgramFlow.ToString(inv));
                checks.Assert(activateStart, "в журнале есть строка activate с курсором и «цель Старт»",
                    "activate=" + activateStart.ToString(inv));
                checks.Assert((window.journal?.Unexplained ?? 0) == 0, "в журнале сеанса нет необъяснённых смен",
                    "необъяснённых=" + (window.journal?.Unexplained ?? 0).ToString(inv)); // строгий шаг (T110ad4)
                checks.Say("журнал: строк " + journalLines.Count.ToString(inv)
                    + ", необъяснённых смен " + (window.journal?.Unexplained ?? 0).ToString(inv)
                    + ", наведений " + hoverLines.ToString(inv));
            }
            else
            {
                var previewSessionsAfter = MainWindow.PreviewSessionDirCount();
                checks.Assert(window.journal == null && previewSessionsAfter == previewSessionsBefore,
                    "без --journal журнал выключен и папки сеансов не появились",
                    "journal=" + (window.journal != null ? "есть" : "null") + ", папок было="
                        + previewSessionsBefore.ToString(inv) + ", стало=" + previewSessionsAfter.ToString(inv));
            }
        }
    }
}
