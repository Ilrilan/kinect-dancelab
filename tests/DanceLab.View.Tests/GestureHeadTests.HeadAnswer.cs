using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class GestureHeadTests
    {
        [Fact]
        public void HeadAnswer_ByScreens_QuestionsGetButtonActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var area = new Grid { Width = RootWidth, Height = RootHeight };
                area.Children.Add(chrome.Root);
                area.Measure(new Size(RootWidth, RootHeight));
                area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                area.UpdateLayout();
                var demo = DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                    .First(p => p.Name == "Демо");
                var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;

                // вход, ритуал не окончен: вопроса нет (S121)
                chrome.Show(PreGameScreen.Login);
                chrome.SetRitual(new RitualState(RitualPhase.ArmsOut, 1, 0.5, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
                Assert.False(chrome.HasHeadAnswer);
                Assert.Equal((null, null), chrome.HeadAnswer);

                // вход, предложение «Это вы, Имя?»: кивок «Это я», покачивание «Выбрать профиль» (S121)
                var accepted = false;
                var profileOpened = false;
                chrome.LoginAccepted += () => accepted = true;
                chrome.ProfileOpened += () => profileOpened = true;
                chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(demo, suggestSimilarity), string.Empty);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(accepted, "Yes — то же, что кнопка «Это я»");
                Assert.True(profileOpened, "No — то же, что «Выбрать профиль»");

                // вход, известный профиль: кивок входит сразу, запасного нет (S121)
                chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(demo, 0.99), string.Empty);
                Assert.True(chrome.HasHeadAnswer);
                Assert.NotNull(chrome.HeadAnswer.Yes);
                Assert.Null(chrome.HeadAnswer.No);

                // главное меню и стили: вопроса нет
                chrome.Show(PreGameScreen.Menu);
                Assert.False(chrome.HasHeadAnswer);
                chrome.Show(PreGameScreen.Styles);
                Assert.False(chrome.HasHeadAnswer);

                // «Параметры сцены» без сцены: кивок «Настроить сцену», запасного нет (S121)
                var setupRequested = false;
                chrome.SceneSetupRequested += () => setupRequested = true;
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.Yes!.Invoke();
                Assert.True(setupRequested, "Yes — то же, что кнопка «Настроить сцену»");
                Assert.Null(chrome.HeadAnswer.No);

                // «Параметры сцены» со сценой: вопроса нет
                chrome.SetScene(SceneSettings.Empty.WithScreen(GestureDemo.Scene, DateTime.UtcNow));
                chrome.Show(PreGameScreen.SceneParams);
                Assert.False(chrome.HasHeadAnswer);

                // «Настройки» (T111f4c): ответа головой нет; покачивание и «нет» голосом
                // идут командой Cancel, которую ведёт строка экрана (ShowMenu, меню)
                chrome.Show(PreGameScreen.Settings);
                Assert.False(chrome.HasHeadAnswer);

                // полная настройка по шагам (S121): пары ответов сняты (T111f4d, часть a) —
                // кивок и покачивание идут командами Confirm и Cancel, вопроса на шагах нет
                chrome.Show(PreGameScreen.SceneSetup);
                foreach (var step in new[]
                {
                    PreGameChrome.SceneSetupStep.Diagonal,
                    PreGameChrome.SceneSetupStep.Ready,
                    PreGameChrome.SceneSetupStep.Place,
                    PreGameChrome.SceneSetupStep.Points,
                    PreGameChrome.SceneSetupStep.Retry,
                    PreGameChrome.SceneSetupStep.AccuracyLow,
                    PreGameChrome.SceneSetupStep.Done,
                })
                {
                    chrome.SetSceneSetupStep(step);
                    Assert.False(chrome.HasHeadAnswer, step + ": вопроса нет (T111f4d)");
                    Assert.Equal((null, null), chrome.HeadAnswer);
                }

                // быстрая проверка: обычная без вопроса, без экрана сцены — «да» и «нет» (S114, S121)
                var checkSkipped = false;
                chrome.SceneCheckSkipped += () => checkSkipped = true;
                chrome.Show(PreGameScreen.SceneCheck);
                Assert.False(chrome.HasHeadAnswer);
                chrome.SetSceneCheckNoScreen(true);
                Assert.True(chrome.SceneCheckNoScreen);
                Assert.True(chrome.HasHeadAnswer);
                chrome.HeadAnswer.No!.Invoke();
                Assert.True(checkSkipped, "без экрана: покачивание «Позже»");
                Assert.True(chrome.HeadAnswer.Yes != null, "без экрана: кивок «Настроить сцену»");
                chrome.SetSceneCheckNoScreen(false);
                Assert.False(chrome.HasHeadAnswer);
            });
        }

    }
}
