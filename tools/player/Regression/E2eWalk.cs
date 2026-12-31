// Regression/E2eWalk.cs — шагомер набора e2e (T112z-b1, specs/player/arch-critic-t109-change.md,
// секция T112z): журнальная строка шага «e2e: шаг N <экран> <жест|голос|загрузка> OK|FAIL»,
// счёт шагов и отказов, пресс жестом (наведение и кивок), покачивание, голос фикстурой через
// FeedFixture (образец CatalogVoiceTabsRegression.cs:51) и поиск цели по FlowDecl. Клавиши,
// внутренние Press, PressTarget и RaiseEvent шагомер не содержит: единственный ввод — жесты
// демо-позой (Regression/Drivers.cs) и голос фикстурой. Предел ожидания шага — 5 секунд,
// циклы ожидания ограничены (бриф T112z-b1, пункт 5).
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Шагомер набора e2e: строка шага в журнал, счёт шагов и отказов,
    /// пресс и голос путями реального ввода, ожидание экрана с пределом 5 с.</summary>
    internal sealed class E2eWalk
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        /// <summary>Число шагов части до игры и число отказавших шагов (итог набора).</summary>
        internal int Steps { get; private set; }

        internal int Fails { get; private set; }

        public E2eWalk(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        internal void Say(string line) => checks.Say(line);

        /// <summary>Строка шага: «e2e: шаг N <экран> <вид> OK|FAIL»; отказ — имя ожидаемого
        /// и фактического экрана (бриф T112z-b1, пункт 4). Строка ASSERT — для сводки прогона.</summary>
        internal void StepFact(PreGameScreen expected, string kind, bool ok, string detail)
        {
            Steps++;
            if (!ok)
            {
                Fails++;
            }

            var actual = window.preGame.CurrentScreen.ToString();
            Say("e2e: шаг " + Steps.ToString(inv) + " " + expected.ToString() + " " + kind + (ok ? " OK" : " FAIL")
                + (ok ? string.Empty : " (ожидалось " + expected.ToString() + ", фактически " + actual + ")"));
            checks.Assert(ok, "шаг " + Steps.ToString(inv) + " " + expected.ToString() + " " + kind,
                (ok ? "экран " + actual : "ожидалось " + expected.ToString() + ", фактически " + actual)
                + (detail.Length == 0 ? string.Empty : ", " + detail));
        }

        /// <summary>Ожидание факта с пределом (не больше 5 с на шаг, бриф пункт 5):
        /// экран потока совпал и дополнительный факт (если задан) истинны.</summary>
        internal async Task<bool> Await(PreGameScreen expected, Func<bool>? fact, double limitSec)
        {
            var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(limitSec);
            while (DateTime.UtcNow < deadline)
            {
                window.shell.UpdateLayout();
                if (At(expected, fact))
                {
                    return true;
                }

                await Task.Delay(50);
            }

            window.shell.UpdateLayout();
            return At(expected, fact);
        }

        private bool At(PreGameScreen expected, Func<bool>? fact)
        {
            return window.preGame.CurrentScreen == expected && (fact == null || fact());
        }

        /// <summary>Нажатие цели жестом: наведение 30 тиками ставит курсор и цель и остужает
        /// кулдаун покачивания, кивок сдвигом головы тремя кадрами нажимает (S75, T110b;
        /// образец UiRegression.cs:184-187). Экран и факт ждутся с пределом 5 с.</summary>
        internal async Task<bool> GesturePress(FrameworkElement element, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            window.shell.UpdateLayout();
            var aim = window.GestureAimAt(element);
            var pose = window.GesturePointAt(aim.X, aim.Y);
            window.DriveGestures(pose, 30); // курсор на цели: кулдаун покачивания остыл (24 тика)
            window.DriveGestures(MainWindow.WithHeadShift(pose, 0.0, -0.10), 3); // кивок тремя кадрами
            window.shell.UpdateLayout();
            var ok = await Await(expected, fact, 5.0);
            StepFact(expected, "жест", ok, label);
            return ok;
        }

        /// <summary>Покачивание («нет», «‹ Назад»): стойка остужает кулдаун, покачивание
        /// в стороны (образец PreGameMenuRegression.cs:96-98).</summary>
        internal async Task<bool> GestureShake(PreGameScreen expected, string label)
        {
            DriveShake();
            var ok = await Await(expected, null, 5.0);
            StepFact(expected, "жест", ok, label);
            return ok;
        }

        /// <summary>Покачивание без строки шага: возвраты к меню после отказа шага (бриф пункт 5).</summary>
        internal void DriveShake()
        {
            window.DriveGestures(GestureDemo.Stance(), 30);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            window.shell.UpdateLayout();
        }

        /// <summary>Голос фикстурой (T82, T93): FeedFixture подаёт WAV в слушатель
        /// (VoiceController.cs:116-133), команда идёт путём VoiceInput в единый вход;
        /// нет модели или записи манифеста — отказ шага с причиной (пробел ввода).</summary>
        internal async Task<bool> Voice(string phrase, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, label + ": нет модели голоса");
                return false;
            }

            if (path == null || !File.Exists(path))
            {
                StepFact(expected, "голос", false, label + ": нет фикстуры в data/voice-fixtures/manifest.json");
                return false;
            }

            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, label + ": фикстура не прочитана (" + ex.GetType().Name + ")");
                return false;
            }

            var ok = await Await(expected, fact, 5.0);
            StepFact(expected, "голос", ok, label + " «" + phrase + "»");
            return ok;
        }

        /// <summary>Кнопка по подписи в корне жестов (Regression/Drivers.cs:34).</summary>
        internal FrameworkElement? Button(string text)
        {
            window.shell.UpdateLayout();
            return MainWindow.FindButtonByText(window.preGame.GestureRoot!, text);
        }

        /// <summary>Нажатие кнопки по подписи: кнопки нет — строка отказа с причиной,
        /// тихого пропуска шага нет (бриф T112z-b1, пункт 4).</summary>
        internal async Task<bool> GesturePressButton(string text, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            var button = Button(text);
            if (button == null)
            {
                StepFact(expected, "жест", false, label + ": кнопки «" + text + "» нет на экране "
                    + window.preGame.CurrentScreen);
                return false;
            }

            return await GesturePress(button, expected, label, fact);
        }

        /// <summary>Нажатие цели из Targets: цели нет — строка отказа с причиной.</summary>
        internal async Task<bool> GesturePressTarget(string target, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            var element = TargetByFlow(target);
            if (element == null)
            {
                StepFact(expected, "жест", false, label + ": цели " + target + " нет на экране "
                    + window.preGame.CurrentScreen);
                return false;
            }

            return await GesturePress(element, expected, label, fact);
        }

        /// <summary>Элемент с командой Press заявленной цели (цель из Targets): карточки,
        /// пятна палитры и прочие цели без подписи; раскладка обновляется перед поиском.</summary>
        internal FrameworkElement? TargetByFlow(string target)
        {
            window.shell.UpdateLayout();
            foreach (var t in window.CollectGestureTargets(window.preGame.GestureRoot!))
            {
                if (FlowDecl.GetKind(t.Element) == CommandKind.Press && FlowDecl.GetTarget(t.Element) == target)
                {
                    return t.Element;
                }
            }

            return null;
        }

        /// <summary>Возврат в главное меню покачиваниями (продолжение пути после отказа
        /// шага, бриф пункт 5): до пяти попыток, ни одна ничего не меняет — false.</summary>
        internal bool EnsureMenu()
        {
            window.shell.UpdateLayout();
            for (var i = 0; i < 5 && window.preGame.CurrentScreen != PreGameScreen.Menu && window.stage == Stage.PreGame; i++)
            {
                var before = window.preGame.CurrentScreen;
                DriveShake();
                if (window.preGame.CurrentScreen == before)
                {
                    break; // покачивание на экране не ведёт дальше: продолжение невозможно
                }
            }

            return window.preGame.CurrentScreen == PreGameScreen.Menu;
        }
    }
}
