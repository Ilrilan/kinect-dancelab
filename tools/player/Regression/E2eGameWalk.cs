// Regression/E2eGameWalk.cs: игровые шаги шагомера e2e (T112z-b2, часть «игра»),
// строка шага «e2e: шаг N <состояние> <жест|голос|отсчёт|запись> OK|FAIL: причина|SKIP:
// причина» с именем состояния строкой (start-gate, countdown, play, stop-pose, pause-menu,
// camera, two-views, preview, final, Prepare), ожидание факта с пределом, пресс и голос
// фикстурой теми же путями, что E2eWalk.cs: жест (наведение 30 тиками и кивок тремя,
// Regression/Drivers.cs) и голос (FeedFixture, образец E2eWalkVoice.cs). Клавиши, внутренние
// Press, PressTarget, RaiseEvent и --game-state не используются.
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Игровая часть шагомера e2e: шаги по игровым состояниям (ступень Play),
    /// фактическое состояние для строк отказов описывает DescribePlay.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Строка игрового шага: состояние строкой вместо экрана PreGameScreen,
        /// фактическое состояние в причине отказа и в сводке прогона.</summary>
        internal void StepGame(string state, string kind, bool ok, string label,
            string? reason = null, string? note = null)
        {
            Steps++;
            if (!ok)
            {
                Fails++;
            }

            var actual = DescribePlay();
            var cause = reason == null
                ? "ожидалось " + state + ", фактически " + actual
                : reason + ", фактически " + actual;
            Say("e2e: шаг " + Steps.ToString(inv) + " " + state + " " + kind
                + (ok ? " OK" : " FAIL: " + cause) + NoteSuffix(note));
            checks.Assert(ok, "шаг " + Steps.ToString(inv) + " " + state + " " + kind,
                (ok ? "состояние " + actual : cause)
                + (label.Length == 0 ? string.Empty : ", " + label)
                + NoteSuffix(note));
        }

        /// <summary>Строка игрового шага SKIP: тот же формат, пропуск в отказы не считается.</summary>
        internal void SkipGame(string state, string kind, string reason, string? note = null)
        {
            Steps++;
            Skips++;
            Say("e2e: шаг " + Steps.ToString(inv) + " " + state + " " + kind
                + " SKIP: " + reason + NoteSuffix(note));
        }

        /// <summary>Ожидание факта игры с пределом (как Await, экран не читается):
        /// раскладка обновляется, факт опрашивается раз в 50 мс, последний раз после предела.</summary>
        internal async Task<bool> AwaitGame(Func<bool> fact, double limitSec)
        {
            var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(limitSec);
            while (DateTime.UtcNow < deadline)
            {
                window.shell.UpdateLayout();
                if (fact())
                {
                    return true;
                }

                await Task.Delay(50);
            }

            window.shell.UpdateLayout();
            return fact();
        }

        /// <summary>Нажатие цели жестом для игрового состояния: тот же пресс, что GesturePress
        /// (наведение 30 тиками ставит курсор и остужает кулдаун покачивания, кивок тремя кадрами
        /// нажимает), факт ждётся с заданным пределом (по умолчанию 5 с).</summary>
        internal async Task<bool> GesturePressGame(FrameworkElement element, string state, string label,
            Func<bool>? fact, double limitSec = 5.0, string? note = null)
        {
            window.shell.UpdateLayout();
            var aim = window.GestureAimAt(element);
            var pose = window.GesturePointAt(aim.X, aim.Y);
            window.DriveGestures(pose, 30); // курсор на цели: кулдаун покачивания остыл (24 тика)
            window.DriveGestures(MainWindow.WithHeadShift(pose, 0.0, -0.10), 3); // кивок тремя кадрами
            window.shell.UpdateLayout();
            var ok = await AwaitGame(() => fact == null || fact(), limitSec);
            StepGame(state, "жест", ok, label, null, note);
            return ok;
        }

        /// <summary>Кнопка по подписи в корне игры (меню паузы и прочие корни ступени Play):
        /// preGame.GestureRoot на ступени Play целей паузы не содержит.</summary>
        internal FrameworkElement? GameButton(string text, FrameworkElement root)
        {
            window.shell.UpdateLayout();
            return MainWindow.FindButtonByText(root, text);
        }

        /// <summary>Голос фикстурой для игрового состояния: тот же путь FeedFixture, что Voice
        /// (нет модели: отказ с причиной; нет записи манифеста: SKIP «нет фикстуры»),
        /// состояние строкой и заданный предел.</summary>
        internal async Task<bool> VoiceGame(string phrase, string state, string label,
            Func<bool>? fact, double limitSec = 5.0, string? note = null)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepGame(state, "голос", false, label + " «" + phrase + "»", "нет модели голоса", note);
                return false;
            }

            if (path == null || !File.Exists(path))
            {
                SkipGame(state, "голос", "нет фикстуры", note);
                return false;
            }

            var mark = JournalMark();
            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
            }
            catch (Exception ex)
            {
                StepGame(state, "голос", false, label + " «" + phrase + "»",
                    "фикстура не прочитана (" + ex.GetType().Name + ")", note);
                return false;
            }

            // T112z-r3: следующая фикстура подаётся после применения команды (строка
            // поданной команды в журнале) и одной уступки диспетчера, не в тот же тик
            // (прогон 255: «сначала» и «медленнее» поданы в одну миллисекунду, применение
            // «медленнее» потеряно); команда не дошла: отказ с причиной ожидания.
            if (!await AwaitAppliedAndYield(mark, phrase))
            {
                StepGame(state, "голос", false, label + " «" + phrase + "»", AwaitAppliedReason(), note);
                return false;
            }

            var ok = await AwaitGame(() => fact == null || fact(), limitSec);
            StepGame(state, "голос", ok, label + " «" + phrase + "»", null, note);
            return ok;
        }

        /// <summary>Описание фактического состояния игры для строк шагов (только чтение
        /// признаков окна): вне ступени Play это экран до игры, в игре шаг по признакам
        /// AttemptFlags (флаги читаются водителями напрямую, GameChecks.cs).</summary>
        private string DescribePlay()
        {
            if (window.stage != Stage.Play)
            {
                return window.preGame.CurrentScreen.ToString();
            }

            if (window.previewMode)
            {
                return "показ";
            }

            if (window.startGate)
            {
                return "start-gate";
            }

            if (window.resumeCountdown)
            {
                return "prepare " + window.countdownRemaining.ToString(inv) + " с";
            }

            if (window.countdownRemaining > 0)
            {
                return "countdown " + window.countdownRemaining.ToString(inv) + " с";
            }

            if (window.finalShown)
            {
                return "final";
            }

            if (window.game.PauseViewsOpen)
            {
                return "pause-views";
            }

            if (window.game.PauseCameraOpen)
            {
                return "pause-camera";
            }

            if (window.pauseMenuOpen)
            {
                return window.stopPoseRollback ? "pause-menu.Stop" : "pause-menu";
            }

            if (!window.paused)
            {
                return "play, позиция " + window.media.Position.TotalSeconds.ToString("0.0", inv) + " с";
            }

            return "paused";
        }
    }
}
