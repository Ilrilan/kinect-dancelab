// Regression/DuoLoginConfirmRegression.cs — сегмент «вопрос «Играем вдвоём?» на одиночном
// входе» прогона duo (T110z1, trial-duel-change, S13-S16, нарезка DuoRegression.cs,
// T111f8sr10, specs/player/trial-architecture.md): окно на одиночном демо-входе с двумя
// людьми в кадре, вопрос показан, вход остаётся одиночным; голос «да» включает вход вдвоём,
// «нет» закрывает вопрос; второй вышел из кадра — вопрос закрылся сам, снова двое — показан
// снова; кивок включает вход вдвоём; возврат к прежним шагам: демо-вход вдвоём включается
// как прежде. Код перенесён слово в слово (T111f8sr10); обращение к членам окна — через
// window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Gestures;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Сегмент «вопрос «Играем вдвоём?» на одиночном входе» прогона duo: двое в кадре
    /// без ответа, голос «да» и «нет», выход и возврат второго, кивок, восстановление
    /// демо-входа вдвоём (S13-S16, T110z1).</summary>
    internal sealed class DuoLoginConfirmRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoLoginConfirmRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // Новые шаги T110z1 (trial-duel-change, S13-S16): вопрос «Играем вдвоём?» на
            // одиночном входе с двумя людьми в кадре; вход вдвоём только после явного «да».
            // Демо-вход с зацепкой LoginDemoPeople: число людей на входе подменено двойкой,
            // тики входа идут как в живом окне (UpdateLoginMode + StepRitual, шаг 0,04 с).
            window.duoLoginDemo = false;
            window.SwitchLoginMode(toDuo: false); // старт новых шагов из одиночного входа: отказ и вопрос сброшены
            window.LoginDemoPeople = 2;

            // 1 (T110z1): двое в кадре без ответа — вход остаётся одиночным, вопрос показан,
            // строк места нет (S14: без ответа ничего не переключается)
            DuoTick(60);
            window.shell.UpdateLayout();
            checks.Say("шаг=двое-без-ответа duoMode=" + window.preGame.LoginDuoMode
                + " offer=" + window.preGame.LoginDuoConfirmOffer
                + " left=" + window.preGame.LoginDuoLeftLine + " right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(!window.preGame.LoginDuoMode && window.preGame.LoginDuoConfirmOffer
                    && window.preGame.LoginDuoLeftLine.Length == 0 && window.preGame.LoginDuoRightLine.Length == 0,
                "двое в кадре без ответа: вход остаётся одиночным",
                "duoMode=" + window.preGame.LoginDuoMode + ", offer=" + window.preGame.LoginDuoConfirmOffer
                + ", left=" + window.preGame.LoginDuoLeftLine + ", right=" + window.preGame.LoginDuoRightLine);

            // 2 (T110z1): на входе показан вопрос «Играем вдвоём?» — заголовок и подсказка
            // точные, кнопки «Да, вдвоём» и «Нет, один» видны, ответ «да» и «нет» задан,
            // экран входа помещается в площадь (S16)
            window.shell.UpdateLayout();
            checks.Say("шаг=вопрос heading=«" + window.preGame.LoginDuoConfirmHeading + "» note=«"
                + window.preGame.LoginDuoConfirmNote + "» yes=" + (window.preGame.LoginDuoConfirmButton != null)
                + " no=" + (window.preGame.LoginDuoDeclineButton != null));
            checks.Assert(window.preGame.LoginDuoConfirmHeading == "В кадре двое. Играем вдвоём?"
                    && window.preGame.LoginDuoConfirmNote == "Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра",
                "на входе показан вопрос «Играем вдвоём?» с заголовком и подсказкой",
                "heading=«" + window.preGame.LoginDuoConfirmHeading + "», note=«"
                + window.preGame.LoginDuoConfirmNote + "»");
            checks.Assert(window.preGame.LoginDuoConfirmButton != null && window.preGame.LoginDuoDeclineButton != null
                    && window.preGame.HeadAnswer.Yes != null && window.preGame.HeadAnswer.No != null,
                "у вопроса видны «Да, вдвоём» и «Нет, один», ответ «да» и «нет» задан",
                "yes=" + (window.preGame.LoginDuoConfirmButton != null) + ", no=" + (window.preGame.LoginDuoDeclineButton != null)
                + ", head=" + (window.preGame.HeadAnswer.Yes != null) + "/" + (window.preGame.HeadAnswer.No != null));
            var (confirmAreaW, confirmAreaH, _) = PlayArea.Layout(window.playAreaHost.ActualWidth, window.playAreaHost.ActualHeight);
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.Root.ActualWidth <= confirmAreaW + 0.5 && window.preGame.Root.ActualHeight <= confirmAreaH + 0.5,
                "вход с вопросом помещается в площадь",
                "root=" + window.preGame.Root.ActualWidth.ToString("0", inv) + "x"
                + window.preGame.Root.ActualHeight.ToString("0", inv) + ", площадь="
                + confirmAreaW.ToString("0", inv) + "x" + confirmAreaH.ToString("0", inv));

            // 3 (T110z1): голос «да» на вопросе включает вход вдвоём (S84, S87): тот же
            // прямой путь OnVoiceCommand, что в регрессии pregame на экранах-вопросах;
            // AnswerHead сам различает экраны-вопросы
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            var duoStarted = await MainWindow.WaitFor(() => window.preGame.LoginDuoMode, TimeSpan.FromSeconds(3));
            checks.Assert(duoStarted && !window.preGame.LoginDuoConfirmOffer,
                "голос «да» на вопросе включает вход вдвоём",
                "duoMode=" + window.preGame.LoginDuoMode + ", offer=" + window.preGame.LoginDuoConfirmOffer);

            // 4 (T110z1): голос «нет» закрывает вопрос, вход остаётся одиночным (S13): шаг
            // начинается с возврата в одиночный вход, отказ запоминается, ещё тридцать тиков
            // вопрос не возвращается, экрану передана подсказка про двоих
            window.SwitchLoginMode(toDuo: false);
            DuoTick(1); // вопрос снова показан: двое в кадре, отказа нет
            window.shell.UpdateLayout();
            window.OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
            await MainWindow.WaitFor(() => !window.preGame.LoginDuoConfirmOffer, TimeSpan.FromSeconds(3));

            DuoTick(30); // ещё тридцать тиков: вопрос не возвращается, пока в кадре двое (S13)
            window.shell.UpdateLayout();
            checks.Assert(!window.preGame.LoginDuoConfirmOffer && !window.preGame.LoginDuoMode
                    && HasText(window.preGame.Root, "В кадре двое, пусть останется один"),
                "голос «нет» закрывает вопрос, вход остаётся одиночным",
                "offer=" + window.preGame.LoginDuoConfirmOffer + ", duoMode=" + window.preGame.LoginDuoMode
                + ", подсказка=" + HasText(window.preGame.Root, "В кадре двое, пусть останется один"));

            // 5 (T110z1): второй вышел из кадра — вопрос закрылся сам (S14)
            window.LoginDemoPeople = 1;
            DuoTick(2);
            checks.Say("шаг=второй-вышел offer=" + window.preGame.LoginDuoConfirmOffer);
            checks.Assert(!window.preGame.LoginDuoConfirmOffer && !window.preGame.LoginDuoMode,
                "второй вышел из кадра — вопрос закрылся сам",
                "offer=" + window.preGame.LoginDuoConfirmOffer + ", duoMode=" + window.preGame.LoginDuoMode);

            // 6 (T110z1): снова двое — вопрос показан снова (S14)
            window.LoginDemoPeople = 2;
            DuoTick(2);
            checks.Say("шаг=снова-двое offer=" + window.preGame.LoginDuoConfirmOffer);
            checks.Assert(window.preGame.LoginDuoConfirmOffer && !window.preGame.LoginDuoMode,
                "снова двое — вопрос показан снова",
                "offer=" + window.preGame.LoginDuoConfirmOffer + ", duoMode=" + window.preGame.LoginDuoMode);

            // 7 (T110z1): кивок на вопросе включает вход вдвоём (S15) — тем же способом, каким
            // pregame подаёт кивок на входе без курсора: демо-поза со сдвигом головы (S121)
            window.gestures.Reset();
            window.DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
            window.DriveGestures(MainWindow.WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
            checks.Say("шаг=кивок duoMode=" + window.preGame.LoginDuoMode + " offer=" + window.preGame.LoginDuoConfirmOffer);
            checks.Assert(window.preGame.LoginDuoMode && !window.preGame.LoginDuoConfirmOffer,
                "кивок на вопросе включает вход вдвоём",
                "duoMode=" + window.preGame.LoginDuoMode + ", offer=" + window.preGame.LoginDuoConfirmOffer);

            // возврат прежних шагов: демо-вход вдвоём включается как прежде (T107c2)
            window.LoginDemoPeople = -1;
            window.duoLoginDemo = true;
            window.SwitchLoginMode(toDuo: false);
        }

        private void DuoTick(int ticks) // тик окна: UpdateRitual с фиксированным шагом 0,04 с (T110v)
        {
            for (var i = 0; i < ticks; i++)
            {
                window.ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                window.UpdateRitual();
            }
        }

        private bool HasText(DependencyObject rootObject, string needle) // по образцу регрессии pregame
        {
            var children = VisualTreeHelper.GetChildrenCount(rootObject);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(rootObject, i);
                if (child is TextBlock text && text.Text.Contains(needle))
                {
                    return true;
                }

                if ((child is Visual || child is Visual3D) && HasText(child, needle))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
