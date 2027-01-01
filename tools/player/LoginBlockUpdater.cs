// LoginBlockUpdater.cs — показ блока состояния одиночного входа: заголовок, пояснение,
// цифра счёта, полоса прогресса и ряд кнопок; вынесено из части PreGameChrome.Login.cs
// (T111f8lg2, specs/player/architecture.md, строка T111f8sa): каждая часть становится
// своим классом, держатель оставляет тонкие переходники. Тела перенесены слово в слово,
// обращения к членам класса идут через chrome. (образец T111f8lg1: DuoLoginStateView);
// состояние и элементы класса остаются в PreGameChrome, состояние ритуала тип читает
// через chrome.loginRitualState.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Показ блока состояния одиночного входа (S63, T72a): заголовок, пояснение, цифра
    /// счёта, полоса прогресса, ряд кнопок по состоянию ритуала, совпадению, вопросу
    /// «Играем вдвоём?» и режиму перезаписи мерок. Держатель PreGameChrome зовёт через
    /// переходники; вопрос входа тип читает через свойство класса LoginDuoConfirmOffer.
    /// </summary>
    internal sealed class LoginBlockUpdater
    {
        private readonly PreGameChrome chrome;

        public LoginBlockUpdater(PreGameChrome chrome)
        {
            this.chrome = chrome;
        }

        /// <summary>Ключ состояния ряда кнопок входа (T110z4): ряд перестраивается только при смене
        /// состояния, иначе кнопка под мышью заменяется новой между нажатием и отпусканием и клик
        /// не завершается. Show сбрасывает ключ при показе экрана входа.</summary>
        public string? ButtonsKey { get; set; }
        /// <summary>Пояснение ветки «профиль известен» (ux-login 3, бриф T112z-e3-a): вход
        /// выполнится сам, кивок по кнопке «Это я» входит сразу (S60, S121). Формулировки нет
        /// в словаре specs/player/labels.md: текст добавлен в код, строку словаря ведёт
        /// ведущий после слияния.</summary>
        internal const string KnownNote = "Вход выполнится сам. Кивок по «Это я»: да";
        /// <summary>Пояснение перезаписи мерок при работающем сенсоре (ux-login 2, бриф
        /// T112z-e3-a): та же инструкция ритуала, что у остальных веток (S59).</summary>
        internal const string RemeasureNote = "Повторите движение за призраком";
        /// <summary>Обновляет блок состояния входа (S63, T72a): заголовок, пояснение, цифру счёта,
        /// полосу прогресса и кнопки по состоянию ритуала, совпадению и режиму перезаписи.</summary>
        internal void UpdateLoginState()
        {
            // вопрос «Играем вдвоём?» (duel, T110z1, S1): показан вместо блока
            // состояния — цифра счёта, полоса прогресса и подсказка окна не рисуются; в режиме
            // перезаписи мерок вопроса нет
            if (chrome.LoginDuoConfirmOffer)
            {
                chrome.loginDuoPanelView.Panel.Visibility = Visibility.Collapsed;
                chrome.loginProgress.Visibility = Visibility.Collapsed;
                chrome.loginButtons.Visibility = Visibility.Visible;
                chrome.loginHeading.Text = "В кадре двое. Играем вдвоём?";
                chrome.loginNote.Text = "Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра";
                chrome.loginStateBlockView.Digit.Text = string.Empty;
                chrome.loginStateBlockView.DigitCaption.Text = string.Empty;
                if (chrome.loginProgress.Child is Border confirmFill)
                {
                    confirmFill.Width = 0;
                }

                RebuildLoginButtons(false, false);
                return;
            }

            // блок входа вдвоём виден только в режиме duo (его ведёт UpdateLoginDuo)
            chrome.loginDuoPanelView.Panel.Visibility = Visibility.Collapsed;
            chrome.loginProgress.Visibility = Visibility.Visible;
            chrome.loginButtons.Visibility = Visibility.Visible;
            var phase = chrome.loginRitualState.RitualState.Phase;
            var profile = chrome.loginRitualState.RitualMatch.Profile;
            // итог ритуала: Done (мерки «в стороны») или TimedOut с мерками стойки (S63); в перезаписи узнавания нет
            // вычисление совпадения одно на фичу и вид (T111f4): те же пороги читает MatchKind фичи
            var (final, known, suggest) = LoginFeature.LoginMatch(chrome.loginRitualState.RitualState, chrome.loginRitualState.RitualMatch, chrome.remeasureMode);

            // заголовок (S63, T72a; specs/player/labels.md, раздел 5): в перезаписи имя режима;
            // после ритуала приветствие, вопрос или «Похоже, вы здесь впервые»; при таймауте
            // успокаивающая строка; иначе подсказка окна, а при пустой — приглашение к ритуалу
            if (chrome.remeasureMode)
            {
                chrome.loginHeading.Text = chrome.remeasureName.Length > 0 ? "Перезапись мерок: " + chrome.remeasureName : "Перезапись мерок";
            }
            else if (known)
            {
                chrome.loginHeading.Text = "Привет, " + profile!.Name;
            }
            else if (suggest)
            {
                chrome.loginHeading.Text = "Это вы, " + profile!.Name + "?";
            }
            else if (phase == RitualPhase.Done)
            {
                chrome.loginHeading.Text = "Похоже, вы здесь впервые";
            }
            else if (phase == RitualPhase.TimedOut)
            {
                chrome.loginHeading.Text = "Не получилось, повторим";
            }
            else
            {
                // без сенсора причина названа заголовком
                chrome.loginHeading.Text = chrome.loginRitualState.RitualHint.Length > 0
                    ? chrome.loginRitualState.RitualHint
                    : chrome.sensorRunning ? "Встаньте перед сенсором и повторяйте за призраком" : "Сенсор не подключён";
            }

            // пояснение (S63; specs/player/labels.md, раздел 5): числа сходства на экране нет
            // (оно в журнале окна); до финала ритуала и в перезаписи — по сенсору (без сенсора —
            // как смотреть треки и как получить оценку); после финала узнавание и «Это вы, Имя?» —
            // пусто, полный ритуал без совпадения зовёт создать или выбрать профиль, иначе ветка
            // таймаута (final гарантирует Done или TimedOut)
            if (!final)
            {
                // перезапись мерок: инструкция ритуала та же, что у остальных веток
                // (ux-login 2, T112z-e3-a)
                chrome.loginNote.Text = chrome.sensorRunning
                    ? (chrome.remeasureMode ? RemeasureNote : string.Empty)
                    : "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else if (phase == RitualPhase.TimedOut)
            {
                // таймаут (specs/player/scene.md, S111, T109s): ритуал перезапустится сам через
                // 1,5 секунды, подсказка зовёт встать в кадр и повторить — и при узнавании по стойке тоже;
                // кнопки «Повторить» больше нет
                chrome.loginNote.Text = chrome.loginRitualState.RitualHint.Length > 0 ? chrome.loginRitualState.RitualHint : "Встаньте в кадр и повторите";
            }
            else if (known)
            {
                // вход выполнится сам через две секунды (S60); кивок входит сразу (S121) —
                // пояснение по образцу соседних веток (ux-login 3, T112z-e3-a)
                chrome.loginNote.Text = KnownNote;
            }
            else if (suggest)
            {
                // ответ головой (S121, T110b; specs/player/labels.md, «Ответ головой…»):
                // слот один — подсказка одной строкой, перенос ведёт ширина
                chrome.loginNote.Text = "Кивните: это я. Покачайте головой: другой профиль";
            }
            else if (phase == RitualPhase.Done)
            {
                // вторая строка — ответ головой этого состояния (T110z4): кивок «Новый профиль»,
                // покачивание «Выбрать профиль», те же действия, что у кнопок ряда
                chrome.loginNote.Text = "Создайте профиль или выберите из списка"
                    + "\nКивните — новый профиль, покачайте головой — выбрать из списка";
            }
            else
            {
                chrome.loginNote.Text = "Повторите движение за призраком или выберите профиль из списка";
            }

            // цифра счёта (S63, T72a): счёт руководителя виден, пока ритуал не завершён и не сорван
            var showDigit = chrome.loginRitualState.LeaderCount > 0 && phase != RitualPhase.Done && phase != RitualPhase.TimedOut;
            chrome.loginStateBlockView.Digit.Text = showDigit
                ? chrome.loginRitualState.LeaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            chrome.loginStateBlockView.DigitCaption.Text = showDigit ? chrome.loginRitualState.LeaderCaption : string.Empty;

            // полоса прогресса человека (S63, T72a): заполнение слева шириной Progress01 * 320
            if (chrome.loginProgress.Child is Border fill)
            {
                fill.Width = Math.Max(0.0, Math.Min(1.0, chrome.loginRitualState.RitualState.Progress01)) * 320;
            }

            RebuildLoginButtons(known, suggest);
        }
        /// <summary>Ряд кнопок входа с промежутком 12 по состоянию (S63, T72a);
        /// в режиме перезаписи мерок добавляется «Отмена».</summary>
        private void RebuildLoginButtons(bool known, bool suggest)
        {
            // ключ состояния ряда (T110z4): тот же — выходим, не трогая ряд, иначе
            // SetRitual каждым тиком заменял бы кнопку под мышью новой и клик не завершался
            var key = $"{chrome.loginRitualState.RitualState.Phase}|{known}|{suggest}|{chrome.sensorRunning}|{chrome.duoLoginView.JoinOffer}|{chrome.LoginDuoConfirmOffer}|{chrome.remeasureMode}";
            if (key == ButtonsKey)
            {
                return;
            }

            ButtonsKey = key;
            chrome.loginButtons.Children.Clear();
            // вопрос «Играем вдвоём?» (duel, T110z1, S1): в ряду две кнопки, других
            // кнопок входа нет; кивок и покачивание ведут строки шагов (T111f4k2): Confirm
            // «Да, вдвоём», Cancel «Нет, один» с условием DuoConfirmOffer
            if (chrome.LoginDuoConfirmOffer)
            {
                chrome.loginDuoPanelView.DuoConfirmButton.Visibility = Visibility.Visible;
                chrome.loginDuoPanelView.DuoDeclineButton.Visibility = Visibility.Visible;
                chrome.loginButtons.Children.Add(chrome.loginDuoPanelView.DuoConfirmButton);
                chrome.loginButtons.Children.Add(chrome.loginDuoPanelView.DuoDeclineButton);
                return;
            }

            var phase = chrome.loginRitualState.RitualState.Phase;
            if (phase == RitualPhase.Done)
            {
                if (known)
                {
                    chrome.loginButtons.Children.Add(MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe));
                }
                else if (suggest)
                {
                    // три кнопки в один ряд (ux-login, замечание 4, T112z-e3-b): ширины по
                    // самому тексту, чтобы ряд из трёх кнопок с промежутками 12 входил в
                    // колонку блока состояния (не уже 440 + поля, S122, T110g)
                    chrome.loginButtons.Children.Add(MakeCommandButton("Это я", 95, primary: true, Targets.LoginThisIsMe));
                    AddCommandLoginButton(GameButtons.MakeSecondaryButton("Выбрать профиль", 165), Targets.LoginPickProfile);
                    chrome.loginButtons.Children.Add(MakeCommandButton("Новый профиль", 145, primary: false, Targets.LoginNewProfile));
                }
                else
                {
                    // без совпадения кивок и покачивание ведут строки шага Done.None
                    // (T111f4k2): Confirm «Новый профиль», Cancel «Выбрать профиль»
                    chrome.loginButtons.Children.Add(MakeCommandButton("Новый профиль", 200, primary: true, Targets.LoginNewProfile));
                    AddCommandLoginButton(GameButtons.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
                }
            }
            else if (phase == RitualPhase.TimedOut)
            {
                // «Повторить» больше нет (specs/player/scene.md, S111, T109s): через 1,5 секунды
                // ритуал начинается сам; «Это я» и «Выбрать профиль» остаются — выбор, кем входить,
                // после выбора нужен пройденный ритуал (узнавание по меркам, как раньше);
                // таймаут без совпадения: и кивок, и покачивание ведут строки шага
                // TimedOut.None в «Выбрать профиль» (T111f4k2)
                if (known || suggest)
                {
                    chrome.loginButtons.Children.Add(MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe));
                }

                AddCommandLoginButton(GameButtons.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
            }
            else if (!chrome.sensorRunning)
            {
                AddCommandLoginButton(GameButtons.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
            }

            // «Войти вдвоём» (duel, раздел 4, T107c2): счёт одного окончен, в кадре два
            // человека и больше — режим входа не меняется, кнопка ведёт на вход вдвоём с начала;
            // команда Duo.Join ведёт таблица (T111f5d2e)
            if (chrome.duoLoginView.JoinOffer && !chrome.remeasureMode)
            {
                chrome.loginButtons.Children.Add(MakeCommandButton("Войти вдвоём", 200, primary: false, Targets.DuoJoin));
            }

            if (chrome.remeasureMode)
            {
                // команда таблицы (T111f5d2z1): клетка Press Profile.Close шага Remeasure
                // (PlayerFlow.PreGame.Login.cs), действие то же CloseProfiles
                AddCommandLoginButton(GameButtons.MakeSecondaryButton(CommandLabels.Cancel, 180), Targets.ProfileClose);
            }
        }
        /// <summary>Кнопка с командой таблицы и промежутком 12, как в ряду кнопок входа
        /// (T107c2; T111f5d2e): ряд мест вдвоём и ряд входа; мышь и жест ведёт таблица,
        /// своего обработчика нет.</summary>
        internal Button MakeCommandButton(string text, double width, bool primary, string target)
        {
            var button = primary ? GameButtons.MakePrimaryButton(text, width) : GameButtons.MakeSecondaryButton(text, width);
            button.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            return button;
        }
        /// <summary>Готовая кнопка ряда входа с командой таблицы (T111f5d2ze): промежуток 12
        /// (S63, T72a) и объявление команды средствами FlowDecl, как MakeCommandButton;
        /// своего обработчика Click и действия жеста у кнопки нет — мышь и жест ведёт таблица.</summary>
        private void AddCommandLoginButton(Button button, string target)
        {
            button.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            chrome.loginButtons.Children.Add(button);
        }
    }
}
