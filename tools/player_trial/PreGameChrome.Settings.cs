// PreGameChrome.Settings.cs — настройки: время удержания и включатели способов.
// Удержание перенесено из PreGameChrome.cs (T111f5d1, T110ae3); включатели способов (S156,
// T156, specs/player/trial-gesture-menu-confirmation.md): вторая страница экрана «Настройки»,
// шесть строк «подпись + кнопка-переключатель „вкл“/„выкл“», кнопки страниц «‹» и «›»
// (состояние страницы — в chrome, экран открывается на первой), кнопки подают команды
// таблицы (T111f5d2h: шаги удержания, страницы, включатели), ошибка «нельзя выключить всё» вместо
// сообщения о сохранении (ShowSettingsError), сбрасывается при следующем нажатии.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: настройки (specs/player/trial-settings.md,
    /// specs/player/trial-gesture-menu-confirmation.md). Удержание — specs/player/
    /// trial-settings.md; включатели способов — S156, T156. Реализует поверхность показа
    /// фичи настроек ISettingsView (T111f5b): члены уже открыты, доступность не менялась.
    /// </summary>
    internal sealed partial class PreGameChrome : ISettingsView
    {
        /// <summary>Метод подтверждения включателя экрана настроек (S156, T156): событие окна
        /// SettingsMethodToggled несёт метод и новое значение; границы («нельзя выключить всё»)
        /// решает окно.</summary>
        public enum SettingsMethod
        {
            Nod,
            Shake,
            SideArm,
            Foot,
            CursorHold,
            Voice,
        }

        /// <summary>Строки блока «Способы подтверждения» в порядке контракта (S156): метод,
        /// подпись. Один источник — его строят экран и проверки.</summary>
        internal static readonly (SettingsMethod Method, string Label)[] MethodRows =
        {
            (SettingsMethod.Nod, "Кивок"),
            (SettingsMethod.Shake, "Покачивание головой"),
            (SettingsMethod.SideArm, "Вторая рука в сторону"),
            (SettingsMethod.Foot, "Нога"),
            (SettingsMethod.CursorHold, "Удержание курсора"),
            (SettingsMethod.Voice, "Голос"),
        };

        /// <summary>Ошибка нажатия, выключающего последний способ сказать «да» (S156):
        /// показывается на экране настроек вместо сообщения о сохранении; текст — из словаря
        /// контракта, зовёт окно.</summary>
        internal const string SettingsConfirmMethodsError = "Должен остаться включённым хотя бы один способ сказать „да“";

        /// <summary>Страница экрана «Настройки» (S156): 0 — удержание, 1 — способы.
        /// Экран открывается на первой (RebuildSettings); открытое место сохраняется
        /// при перестройке включателями (SetTuning).</summary>
        private int settingsPage;

        /// <summary>Последняя подача окна (SetTuning): значения включателей экрана и шапки.</summary>
        private TuningSettings settingsTuning = TuningSettings.Default;

        /// <summary>Маска включённых способов (SetConfirmMethods, S156): подсказки экранов.</summary>
        private ConfirmMethods confirmMethods = ConfirmMethods.All;

        /// <summary>Текст ошибки последнего нажатия (S156): пусто — ошибки нет; сбрасывается
        /// перестройкой экрана при следующем нажатии.</summary>
        private string settingsErrorText = string.Empty;

        /// <summary>Кнопки-переключатели страницы способов (S156): метод → кнопка; вне страницы
        /// словарь пуст.</summary>
        private readonly Dictionary<SettingsMethod, Button> settingsMethodButtons = new Dictionary<SettingsMethod, Button>();

        /// <summary>Строка ошибки экрана настроек (S156): ShowSettingsError пишет текст в неё.</summary>
        private TextBlock settingsErrorBlock = new TextBlock();

        /// <summary>Текст значения удержания экрана «Настройки» (specs/player/trial-settings.md,
        /// S2, T110ae3) — для проверок; экрана нет — текст последнего показа.</summary>
        public string SettingsHoldValueText => settingsHoldValueText;
        /// <summary>Кнопка «−» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsMinusButton => settingsMinusButton;
        /// <summary>Кнопка «+» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsPlusButton => settingsPlusButton;
        /// <summary>Кнопка страницы способов «›» (S156, T156) — для проверок; другой страницы — null.</summary>
        public Button? SettingsMethodsForwardButton => FindBandButton("›");
        /// <summary>Кнопка страницы удержания «‹» (S156, T156) — для проверок; другой страницы — null.</summary>
        public Button? SettingsHoldBackButton => FindBandButton("‹");
        /// <summary>Номер открытой страницы экрана настроек, 1 или 2 (S156, T156) — для проверок.</summary>
        public int SettingsPage => settingsPage + 1;
        /// <summary>Кнопка-переключатель метода на странице способов (S156, T156) — для проверок;
        /// другой страницы — null.</summary>
        public Button? SettingsMethodButton(SettingsMethod method)
        {
            return settingsMethodButtons.TryGetValue(method, out var button) ? button : null;
        }
        /// <summary>Текст ошибки последнего нажатия включателя (S156, T156): пусто — ошибки нет;
        /// для проверок и регрессии.</summary>
        public string SettingsErrorText => settingsErrorText;
        /// <summary>Нажатие включателя способа на странице способов (S156, T156): метод и новое
        /// значение; сохранение и правило «нельзя выключить всё» — у окна. Подъёмы сняты
        /// (T111f5d2h: кнопка подаёт команду Settings.MethodToggle:); объявление остаётся
        /// до задачи z: есть читатель в проверках без окна.</summary>
        public event Action<SettingsMethod, bool>? SettingsMethodToggled;

        /// <summary>Экран «Настройки» (specs/player/trial-settings.md, S2, T110ae3; S156, T156):
        /// открывается на первой странице — удержание; на второй — «Способы подтверждения»
        /// (шесть строк с кнопками-переключателями). Кнопка на границе остаётся видимой и ничего
        /// не делает: границы решает окно (T111f5d2h: кнопки подают команды таблицы,
        /// границы шага и способы ведёт окно).</summary>
        private void RebuildSettings()
        {
            settingsPage = 0; // экран открывается на первой странице (S156, T156)
            // T111f5d2h: подъёмы SettingsHoldStepRequested и SettingsMethodToggled ушли в
            // команды таблицы, но объявления живы до задачи z (SettingsHoldStepRequested
            // объявлена в PreGameChrome.cs, SettingsMethodToggled подписана старой проверкой
            // без окна). Чтение ниже держит компилятор (CS0067), действий не делает.
            _ = SettingsHoldStepRequested;
            _ = SettingsMethodToggled;
            RebuildSettingsPage();
        }

        /// <summary>Страница способов экрана «Настройки», тело кнопки «›» (T111f5d2h):
        /// зовёт зарегистрированное действие окна; вид страницу сам больше не переключает,
        /// без Show — страница меняется внутри экрана.</summary>
        internal void ShowMethodsPage()
        {
            settingsPage = 1;
            RebuildSettingsPage();
        }

        /// <summary>Страница удержания экрана «Настройки», тело кнопки «‹» (T111f5d2h):
        /// как ShowMethodsPage, без Show.</summary>
        internal void ShowHoldPage()
        {
            settingsPage = 0;
            RebuildSettingsPage();
        }

        /// <summary>Страница экрана настроек: 0 — удержание с «−»/«+» и «›», 1 — способы с «‹».
        /// Перестройка при нажатиях сбрасывает ошибку предыдущего нажатия (S156: ошибка — до
        /// следующего нажатия).</summary>
        private void RebuildSettingsPage()
        {
            // кивка без выбранного элемента на этом экране нет; «нет» головой (покачивание)
            // ведёт в главное меню (specs/player/trial-settings.md, S2, T110ae3)
            void GoToMenu()
            {
                Show(PreGameScreen.Menu);
            }

            HeadAnswer = (null, (Action)GoToMenu);
            contentPanel.Children.Clear();
            settingsMethodButtons.Clear();
            settingsErrorText = string.Empty; // ошибка живёт до следующего нажатия (S156)

            var box = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (settingsPage == 0)
            {
                box.Children.Add(GameStyle.MakeText("Удержание позы и жеста", 18, GameStyle.Solid(GameStyle.DimColor)));
                var value = GameStyle.MakeText(FormatHoldSec(holdSec), 44, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                value.HorizontalAlignment = HorizontalAlignment.Center;
                value.Margin = new Thickness(0, 12, 0, 0);
                box.Children.Add(value);
                settingsHoldValueText = FormatHoldSec(holdSec);
                contentPanel.Children.Add(box);
                SetBand(false,
                    new BandItem("−", CommandKind.Press, Targets.SettingsHoldStep(-1)),
                    new BandItem("+", CommandKind.Press, Targets.SettingsHoldStep(+1)),
                    new BandItem("›", CommandKind.Press, Targets.SettingsMethodsPage)); // страницы ведёт таблица (T111f5d2h)
                settingsMinusButton = FindBandButton("−");
                settingsPlusButton = FindBandButton("+");
            }
            else
            {
                box.Children.Add(GameStyle.MakeText("Способы подтверждения", 18, GameStyle.Solid(GameStyle.DimColor)));
                box.Children.Add(BuildMethodTable()); // таблица из двух столбцов (правка первого контура T157b)
                contentPanel.Children.Add(box);
                SetBand(false, new BandItem("‹", CommandKind.Press, Targets.SettingsHoldPage));
                settingsMinusButton = null;
                settingsPlusButton = null;
            }

            // строка ошибки (S156): вместо сообщения о сохранении; пуста — места не занимает
            settingsErrorBlock = GameStyle.MakeText(string.Empty, 16, GameStyle.Solid(GameStyle.ScoreColor));
            settingsErrorBlock.HorizontalAlignment = HorizontalAlignment.Center;
            settingsErrorBlock.Margin = new Thickness(0, 14, 0, 0);
            box.Children.Add(settingsErrorBlock);
        }

        /// <summary>Таблица включателей (правка первого контура T157b): два столбца — подписи
        /// выровнены правым краем по границе первого столбца, кнопки-переключатели «вкл»/«выкл»
        /// в одном втором столбце, одной ширины, левые края равны. Отступы и высоты строк
        /// прежние: строка 10 сверху, кнопка высоты 40. Кнопка — цель жеста, как кнопки
        /// полосы; несёт команду Press (T111f5d2h): метод и новое значение — в цели
        /// Settings.MethodToggle:, своего обработчика нет, границы решает окно.</summary>
        private Grid BuildMethodTable()
        {
            var table = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // подписи
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // кнопки
            for (var row = 0; row < MethodRows.Length; row++)
            {
                table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var (method, label) = MethodRows[row];
                var labelBlock = GameStyle.MakeText(label, 18, GameStyle.Solid(GameStyle.TextColor));
                labelBlock.HorizontalAlignment = HorizontalAlignment.Right; // правым краем к границе столбца (T157b)
                labelBlock.Margin = new Thickness(0, 10, 0, 0); // прежний отступ строки
                Grid.SetRow(labelBlock, row);
                Grid.SetColumn(labelBlock, 0);
                table.Children.Add(labelBlock);

                var button = TargetButtons.MakeTemplatedButton(10.0, new Thickness(12, 4, 12, 4), true);
                button.Width = 88; // одна ширина: прежняя MinWidth (T157b)
                button.Height = 40;
                button.Margin = new Thickness(18, 10, 0, 0); // прежний зазор 18 до подписи, строка 10 сверху
                button.Content = GameStyle.MakeText(MethodOn(method) ? "вкл" : "выкл", 18, GameStyle.Solid(GameStyle.TextColor));
                FlowDecl.SetKind(button, CommandKind.Press); // команда вместо события: мышь и жест ведёт таблица (T111f5d2h)
                FlowDecl.SetTarget(button, Targets.SettingsMethodToggle(method + (MethodOn(method) ? "Off" : "On"))); // новое значение (S156, T156)
                Grid.SetRow(button, row);
                Grid.SetColumn(button, 1);
                table.Children.Add(button);
                settingsMethodButtons[method] = button;
            }

            return table;
        }

        /// <summary>Включён ли метод в последней подаче окна (S156): текст кнопки «вкл»/«выкл».</summary>
        private bool MethodOn(SettingsMethod method)
        {
            return method switch
            {
                SettingsMethod.Nod => settingsTuning.Nod,
                SettingsMethod.Shake => settingsTuning.Shake,
                SettingsMethod.SideArm => settingsTuning.SideArm,
                SettingsMethod.Foot => settingsTuning.Foot,
                SettingsMethod.CursorHold => settingsTuning.CursorHold,
                SettingsMethod.Voice => settingsTuning.Voice,
                _ => true
            };
        }

        /// <summary>Значение удержания для экрана: «2,5 с» — запятая, один знак после запятой (S2).</summary>
        private static string FormatHoldSec(double value)
        {
            return value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " с";
        }
        /// <summary>Окно подаёт значение удержания (specs/player/trial-settings.md, S3, T110ae2)
        /// и включатели (S156, T156): текст значения и тексты кнопок обновляются; экран настроек
        /// открыт — перестраивается сразу, открытая страница сохраняется (переключатели на
        /// второй странице обновляются на месте).</summary>
        public void SetTuning(TuningSettings tuning)
        {
            holdSec = tuning.HoldSec;
            settingsTuning = tuning;
            voiceAllowed = tuning.Voice; // кнопка микрофона в шапке видна, только когда голос разрешён (S156, T156)
            settingsHoldValueText = FormatHoldSec(holdSec);
            if (CurrentScreen == PreGameScreen.Settings)
            {
                RebuildSettingsPage();
            }
        }

        /// <summary>Окно подаёт маску включённых способов (S156, T156): подсказки на экранах
        /// собираются по включателям; если игроку сейчас видна подсказка жестов, она
        /// пересобирается сразу (выключенный способ пропадает из подсказки без смены экрана).
        /// Особое сообщение экрана не трогается.</summary>
        public void SetConfirmMethods(ConfirmMethods methods)
        {
            var shown = GestureHints.HintTextFor(CurrentScreen, confirmMethods); // что видно игроку при пустом сообщении
            confirmMethods = methods;
            if (bandFrame && statusHint.Text == shown)
            {
                SetStatusLine(string.Empty); // пересобрать подсказку по новой маске (S156, T156)
            }
        }

        /// <summary>Ошибка последнего нажатия включателя на экране настроек (S156, T156):
        /// вместо сообщения о сохранении; сбрасывается следующим нажатием (перестройкой).</summary>
        public void ShowSettingsError(string message)
        {
            settingsErrorText = message;
            if (settingsErrorBlock != null)
            {
                settingsErrorBlock.Text = message;
            }
        }
    }
}
