using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ряда кнопок входа после ритуала (T110z4): экран PreGameChrome строится
    /// в корне Grid 1320 на 780 в потоке STA без создания окна, как в LoginDuoConfirmTests. Факты:
    /// - две подачи SetRitual с одним состоянием («Не узнал»: Done без совпадения) не перестраивают
    ///   ряд: кнопка «Новый профиль» остаётся той же ссылкой — иначе кнопка под мышью заменяется
    ///   новой между нажатием и отпусканием и клик не завершается;
    /// - смена состояния (Done без совпадения → Done с предложением) перестраивает ряд: прежней
    ///   кнопки «Новый профиль» больше нет, «Это я» появилась;
    /// - «Не узнал»: пары ответов нет (T111f4k2), строки шага Done.None ведут те же действия
    ///   (Confirm «Новый профиль», Cancel «Выбрать профиль»), вторая строка подсказки зовёт кивнуть;
    /// - таймаут без совпадения: пары нет (T111f4k2), строки шага TimedOut.None ведут
    ///   «Выбрать профиль» в обе стороны;
    /// - вопрос «Играем вдвоём?» включением и выключением перестраивает ряд: после выключения
    ///   на месте кнопки прежнего состояния («Новый профиль»).
    /// </summary>
    public class LoginRowStabilityTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Состояние «Не узнал»: ритуал завершён без совпадения с профилями (T110z4).</summary>
        private static RitualState DoneNoMatch()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, null, null, true);
        }

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой площади
        /// (PlayArea.Layout, как окно и LoginDuoConfirmTests), в площади chrome.Root; экран показан
        /// до подачи, два прохода разметки — второй после смен подачи. Замер выполняется в том же
        /// STA-потоке: свойства WPF чужого потока читать нельзя.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины панелей от SizeChanged
                measure(chrome);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Две подачи SetRitual с одним состоянием не перестраивают ряд (T110z4): кнопка
        /// «Новый профиль» остаётся той же ссылкой.</summary>
        [Fact]
        public void SameRitualState_KeepsRowButtonReference()
        {
            Button? first = null;
            bool firstSeen = false, sameReference = false;
            BuildLogin(chrome =>
            {
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(null, 0.0), string.Empty);
                first = chrome.LoginButtonByText("Новый профиль");
                firstSeen = first != null;
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(null, 0.0), string.Empty);
            }, chrome =>
            {
                sameReference = ReferenceEquals(first, chrome.LoginButtonByText("Новый профиль"));
            });

            Assert.True(firstSeen, "в «Не узнал» нет кнопки «Новый профиль»");
            Assert.True(sameReference, "кнопка «Новый профиль» заменена новой при повторной подаче того же состояния");
        }

        /// <summary>Смена состояния перестраивает ряд (T110z4): Done без совпадения → Done с
        /// предложением — прежней кнопки «Новый профиль» нет, «Это я» появилась.</summary>
        [Fact]
        public void StateChange_RebuildsRow()
        {
            Button? before = null;
            bool referenceChanged = false, itIsMe = false;
            BuildLogin(chrome =>
            {
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(null, 0.0), string.Empty);
                before = chrome.LoginButtonByText("Новый профиль");
                var demo = DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                    .First(p => p.Name == "Демо");
                var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(demo, suggestSimilarity), string.Empty);
            }, chrome =>
            {
                referenceChanged = !ReferenceEquals(before, chrome.LoginButtonByText("Новый профиль"));
                itIsMe = chrome.LoginButtonByText("Это я") != null;
            });

            Assert.NotNull(before);
            Assert.True(referenceChanged, "ряд не перестроен при смене состояния");
            Assert.True(itIsMe, "кнопка «Это я» не появилась");
        }

        /// <summary>«Не узнал»: пары ответов нет (T111f4k2), кивок и покачивание ведут
        /// строки шага Done.None — те же действия, что у кнопок ряда; вторая строка
        /// подсказки зовёт кивнуть.</summary>
        [Fact]
        public void DoneNoMatch_RowCellsLeadSameActions_HintCallsNod()
        {
            bool pairGone = false, hintCallsNod = false;
            BuildLogin(chrome =>
            {
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(null, 0.0), string.Empty);
            }, chrome =>
            {
                pairGone = !chrome.HasHeadAnswer;
                hintCallsNod = chrome.LoginNoteText.IndexOf("Кивните", StringComparison.Ordinal) >= 0;
            });

            Assert.True(pairGone, "в «Не узнал» пары ответов быть не должно (T111f4k2)");
            var doneNone = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login, "Done.None")];
            var confirm = Assert.Single(doneNone[new FlowKey(CommandKind.Confirm, null)]);
            Assert.Equal(FlowState.PreGame(PreGameScreen.ProfileEdit, "New"), confirm.To);
            Assert.Equal(Targets.LoginNewProfile, confirm.Action);
            var cancel = Assert.Single(doneNone[new FlowKey(CommandKind.Cancel, null)]);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), cancel.To);
            Assert.Equal(Targets.LoginPickProfile, cancel.Action);
            Assert.True(hintCallsNod, "в подсказке «Не узнал» нет второй строки про кивок");
        }

        /// <summary>Таймаут без совпадения: пары ответов нет (T111f4k2), кивок и покачивание
        /// ведут строки шага TimedOut.None в «Выбрать профиль».</summary>
        [Fact]
        public void TimedOutNoMatch_RowCellsLeadSameActions()
        {
            bool pairGone = false;
            BuildLogin(chrome =>
            {
                chrome.SetRitual(new RitualState(RitualPhase.TimedOut, 0, 0.0, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
            }, chrome =>
            {
                pairGone = !chrome.HasHeadAnswer;
            });

            Assert.True(pairGone, "в таймауте без совпадения пары ответов быть не должно (T111f4k2)");
            var timedOut = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login, "TimedOut.None")];
            var confirm = Assert.Single(timedOut[new FlowKey(CommandKind.Confirm, null)]);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), confirm.To);
            Assert.Equal(Targets.LoginPickProfile, confirm.Action);
            var cancel = Assert.Single(timedOut[new FlowKey(CommandKind.Cancel, null)]);
            Assert.Equal(Targets.LoginPickProfile, cancel.Action);
        }

        /// <summary>Включение и выключение вопроса «Играем вдвоём?» перестраивает ряд (T110z4):
        /// после выключения на месте кнопки прежнего состояния («Новый профиль»).</summary>
        [Fact]
        public void DuoConfirmOfferToggle_RebuildsRow()
        {
            bool questionShown = false, offerOff = false, soloBack = false;
            BuildLogin(chrome =>
            {
                chrome.SetRitual(DoneNoMatch(), new ProfileMatch(null, 0.0), string.Empty);
                chrome.SetDuoConfirmOffer(true);
                questionShown = chrome.LoginButtonByText("Да, вдвоём") != null
                    && chrome.LoginButtonByText("Нет, один") != null
                    && chrome.LoginButtonByText("Новый профиль") == null;
                chrome.SetDuoConfirmOffer(false);
            }, chrome =>
            {
                offerOff = !chrome.LoginDuoConfirmOffer && chrome.LoginDuoConfirmButton == null;
                soloBack = chrome.LoginButtonByText("Новый профиль") != null
                    && chrome.LoginButtonByText("Да, вдвоём") == null;
            });

            Assert.True(questionShown, "вопрос не перестроил ряд: кнопки вопроса не появились");
            Assert.True(offerOff, "вопрос не закрылся при выключении");
            Assert.True(soloBack, "после выключения вопроса нет кнопки прежнего состояния");
        }
    }
}
