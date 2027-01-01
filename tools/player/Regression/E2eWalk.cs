// Regression/E2eWalk.cs — шагомер набора e2e (T112z-b1, довески b1-b и b1-e, specs/player/
// arch-critic-t109-change.md, секция T112z): журнальная строка шага с причиной —
// «e2e: шаг N <экран> <жест|голос|загрузка> OK», «... FAIL: причина» или
// «... SKIP: причина», счёт шагов, отказов и пропусков, пресс жестом (наведение и кивок),
// покачивание и поиск цели по FlowDecl; голос фикстурой — в E2eWalkVoice.cs. Клавиши,
// внутренние Press, PressTarget и RaiseEvent шагомер не содержит: единственный ввод —
// жесты демо-позой (Regression/Drivers.cs) и голос фикстурой. Предел ожидания шага —
// 5 секунд, циклы ожидания ограничены (бриф T112z-b1, пункт 5). Тишина жестового слоя
// перед и после кивка (T112z-b1-e, пункт А): кивок сразу после предыдущего не доходит
// (прогон 236, отказы шагов 67, 69, 71, 74 соло и 9, 10 вдвоём).
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Шагомер набора e2e: строка шага в журнал с причиной, счёт шагов, отказов
    /// и пропусков, пресс и голос путями реального ввода, ожидание экрана с пределом 5 с;
    /// голосовые шаги — в части E2eWalkVoice.</summary>
    internal sealed partial class E2eWalk
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        /// <summary>Число шагов части до игры, отказавших и пропущенных шагов (итог набора).</summary>
        internal int Steps { get; private set; }

        internal int Fails { get; private set; }

        /// <summary>Число пропусков (SKIP, бриф T112z-b1-b, пункт 6).</summary>
        internal int Skips { get; private set; }

        public E2eWalk(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        internal void Say(string line) => checks.Say(line);

        /// <summary>Строка шага с причиной (бриф T112z-b1-b, пункт 6): «e2e: шаг N <экран> <вид> OK»,
        /// «... FAIL: причина» — причина заданная или расхождение экранов; пометка
        /// (демо-сенсор...) идёт в конце строки. Строка ASSERT — для сводки прогона.</summary>
        internal void StepFact(PreGameScreen expected, string kind, bool ok, string detail,
            string? reason = null, string? note = null)
        {
            Steps++;
            if (!ok)
            {
                Fails++;
            }

            var actual = window.preGame.CurrentScreen.ToString();
            // заметка 2 review-t112zb1b: заданная причина не съедает фактический экран
            var cause = reason == null
                ? "ожидалось " + expected.ToString() + ", фактически " + actual
                : reason + ", фактически " + actual;
            Say("e2e: шаг " + Steps.ToString(inv) + " " + expected.ToString() + " " + kind
                + (ok ? " OK" : " FAIL: " + cause) + NoteSuffix(note));
            checks.Assert(ok, "шаг " + Steps.ToString(inv) + " " + expected.ToString() + " " + kind,
                (ok ? "экран " + actual : cause)
                + (detail.Length == 0 ? string.Empty : ", " + detail)
                + NoteSuffix(note));
        }

        /// <summary>Строка шага SKIP (бриф T112z-b1-b, пункт 6): «e2e: шаг N <экран> <вид>
        /// SKIP: причина»; пропуск в отказы не считается.</summary>
        internal void SkipFact(PreGameScreen expected, string kind, string reason, string? note = null)
        {
            Steps++;
            Skips++;
            Say("e2e: шаг " + Steps.ToString(inv) + " " + expected.ToString() + " " + kind
                + " SKIP: " + reason + NoteSuffix(note));
        }

        private string NoteSuffix(string? note)
        {
            return note == null ? string.Empty : " (" + note + ")";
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

        /// <summary>Нажатие цели жестом: тишина перед кивком (взвод с чистого состояния,
        /// T112z-b1-e пункт А), наведение 30 тиками ставит курсор и цель, кивок сдвигом
        /// головы тремя кадрами нажимает (S75, T110b; образец UiRegression.cs:184-187),
        /// после ожидания — та же тишина: следующее нажатие начинается с чистого состояния.
        /// Экран и факт ждутся с пределом 5 с.</summary>
        internal async Task<bool> GesturePress(FrameworkElement element, PreGameScreen expected, string label,
            Func<bool>? fact = null, string? note = null)
        {
            DriveSilence();
            window.shell.UpdateLayout();
            var aim = window.GestureAimAt(element);
            var pose = window.GesturePointAt(aim.X, aim.Y);
            window.DriveGestures(pose, 30); // курсор на цели
            window.DriveGestures(MainWindow.WithHeadShift(pose, 0.0, -0.10), 3); // кивок тремя кадрами
            window.shell.UpdateLayout();
            var ok = await Await(expected, fact, 5.0);
            DriveSilence();
            StepFact(expected, "жест", ok, label, null, note);
            return ok;
        }

        /// <summary>Покачивание («нет», «‹ Назад»): тишина перед жестом — то же взведение,
        /// что у пресса: покачивание сразу после покачивания не распознаётся — кулдаун 0,8 с
        /// и база ровной головы 1,5 с от предыдущего жеста (GestureTracker.cs:180, :174;
        /// прогон 240, шаг 85), стойка остужает кулдаун, покачивание в стороны (образец
        /// PreGameMenuRegression.cs:96-98).</summary>
        internal async Task<bool> GestureShake(PreGameScreen expected, string label)
        {
            DriveSilence(); // тишина перед жестом: взвод с чистого состояния (T112z-b1-e-c, пункт 1)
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

        /// <summary>Число тиков тишины (T112z-b1-e, пункт А; пункт 5 брифа b1-e-c): тики без
        /// демо-позы по 1/30 с (общая ветка тика, WindowGestureTick.cs:96); сброс слоя
        /// наступает, когда отсутствие строго больше GraceSec (GestureTracker.cs:365, отсчёт
        /// от последнего кадра с человеком, :362), значит ровно GraceSec тиков не достаёт —
        /// раньше набор работал за счёт двух тишин подряд; SilenceTicks = ceil(GraceSec × 30) + 1,
        /// одной тишины достаточно. Reset чистит и кулдаун (GestureTracker.cs:254), отдельного
        /// ожидания CooldownSec не нужно; значение считано, не задано числом.</summary>
        internal int SilenceTicks => (int)Math.Ceiling(GestureTracker.GraceSec * 30.0) + 1;

        /// <summary>Тишина жестового слоя (T112z-b1-e, пункт А): тики без демо-позы — кадры
        /// «человека нет» (WindowGestureTick.cs:96, GesturePosePicker.cs:85), не возврат
        /// головы в нейтраль; отсутствие дольше GraceSec даёт Reset слоя (GestureTracker.cs:365),
        /// Reset чистит взвод и кулдаун; ввод остаётся реальным — те же тики, что идут окном
        /// между кадрами демо-позы.</summary>
        internal void DriveSilence()
        {
            window.DriveGestures(null, SilenceTicks);
            window.shell.UpdateLayout();
        }

        /// <summary>Кнопка по подписи в корне жестов (Regression/Drivers.cs:34).</summary>
        internal FrameworkElement? Button(string text)
        {
            window.shell.UpdateLayout();
            return MainWindow.FindButtonByText(window.preGame.GestureRoot!, text);
        }

        /// <summary>Нажатие кнопки по подписи: кнопки нет — строка отказа с именем кнопки
        /// и экраном (общая проверка RequireButton, T112z-b1-e-c пункт 4), тихого пропуска нет.</summary>
        internal async Task<bool> GesturePressButton(string text, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            var button = RequireButton(text, expected, label);
            return button != null && await GesturePress(button, expected, label, fact);
        }

        /// <summary>Нажатие цели из Targets: цели нет — строка отказа с причиной.</summary>
        internal async Task<bool> GesturePressTarget(string target, PreGameScreen expected, string label, Func<bool>? fact = null)
        {
            var element = TargetByFlow(target);
            if (element == null)
            {
                StepFact(expected, "жест", false, label, "цели " + target + " нет");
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

        /// <summary>Возврат в главное меню реальным вводом (T112z-b1-e, пункт Б; замечания
        /// 1-2 review-t112zb1e): по шапке уровень за уровнем, не больше шести нажатий
        /// (прогон 236: одно нажатие ведёт на уровень вверх), между нажатиями тишина из
        /// пункта А; нажатие, сменившее экран, — строкой шага «возврат в меню: экран → экран».
        /// Успех — достижением меню. Нажатие, не сменившее экран, кончает цикл сразу: на
        /// причину один FAIL («нажатие по «X» не меняет экран» или «покачивание не меняет
        /// экран») и SKIP сегмента, а не шесть FAIL; с экрана без жестового корня (вход,
        /// PreGameChrome.cs:249) покачивание делается один раз — первое же не меняет экран.
        /// Шесть нажатий без меню и без повтора (шапка ведёт мимо меню) — FAIL «возврат
        /// в меню: не достигнуто, экран X» и SKIP сегмента. Шапки нет на входе — поддерево
        /// профилей вдвоём: возврат покачиванием (Cancel), как на шагах входа вдвоём
        /// (E2ePreGameDuoLogin.cs:58), без паузы — экран читается синхронно. Уже в меню:
        /// true без ввода и строк.</summary>
        internal bool EnsureMenu()
        {
            window.shell.UpdateLayout();
            if (window.preGame.CurrentScreen == PreGameScreen.Menu)
            {
                return true;
            }

            for (var press = 0; press < 6 && window.stage == Stage.PreGame; press++)
            {
                window.shell.UpdateLayout();
                var from = window.preGame.CurrentScreen;
                var root = window.preGame.GestureRoot;
                var ui = new CatalogUi(window);
                var back = root == null
                    ? null
                    : ui.FindBackButton(root) // кнопка возврата шапки, команда Back (T112z-r2)
                        ?? ui.FindButtonStartingWith(root, "‹ "); // шапки нет: прежний поиск по префиксу
                DriveSilence(); // тишина перед кивком: взвод с чистого состояния (пункт А)
                if (back != null)
                {
                    var aim = window.GestureAimAt(back);
                    var pose = window.GesturePointAt(aim.X, aim.Y);
                    window.DriveGestures(pose, 30); // курсор на кнопке шапки
                    window.DriveGestures(MainWindow.WithHeadShift(pose, 0.0, -0.10), 3); // кивок
                }
                else
                {
                    DriveShake(); // шапки нет: покачивание (Cancel), как на входе вдвоём
                }

                window.shell.UpdateLayout();
                DriveSilence(); // после нажатия: следующее начинается с чистого состояния
                var to = window.preGame.CurrentScreen;
                if (to == from)
                {
                    var cause = back == null ? "покачивание не меняет экран"
                        : "нажатие по «" + MainWindow.ButtonContentText(back) + "» не меняет экран";
                    StepFact(from, "жест", false, string.Empty, cause, "возврат в меню");
                    SkipNoMenu(); // SKIP сегмента: молчаливого обрыва нет (пункт Б)
                    return false;
                }

                StepFact(from, "жест", true, string.Empty, null, "возврат в меню: " + from + " → " + to);
                if (to == PreGameScreen.Menu)
                {
                    return true; // успех — достижением меню (замечание 2 review-t112zb1e)
                }
            }

            // шесть нажатий не привели в меню и повтора экрана не было (замечание 1-2 review-t112zb1e)
            StepFact(PreGameScreen.Menu, "жест", false, string.Empty, null,
                "возврат в меню: не достигнуто, экран " + window.preGame.CurrentScreen);
            SkipNoMenu(); // SKIP сегмента: «нет пути в меню: экран X» (пункт Б)
            return false;
        }

        /// <summary>Строка шага SKIP «нет пути в меню: экран X» (T112z-b1-d, прогон 235):
        /// возврат не удался, сегмент не начинается.</summary>
        private void SkipNoMenu()
        {
            SkipFact(PreGameScreen.Menu, "жест", "нет пути в меню: экран " + window.preGame.CurrentScreen);
        }
    }
}
