// T112s-a2: полнота таблицы дескрипторов ScreenTable: по записи на каждый член PreGameScreen,
// записей ровно столько, сколько членов, повторов нет; Describe находит каждый член,
// неизвестному экрану отдает пустую запись; ключи карты страничных операций ScreenPaging
// совпадают с листаемыми экранами таблицы (ревью T112s-a2). T112s-b3: у каждого экрана
// маршрут назад (вход и меню без действия), непустая подпись кнопки кроме экранов без
// кнопки, наборы панелей соответствуют прежним равенствам ScreenPanelsVisibility и не
// пересекаются. Без окна и без STA.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Таблица дескрипторов экранов (T112s-a2, T112s-b3): полнота покрытия
    /// PreGameScreen, согласованность с картой страничных операций ScreenPaging и знание
    /// маршрута назад, подписи кнопки и панелей.</summary>
    public class ScreenTableTests
    {
        [Fact]
        public void All_CoversEveryEnumMemberExactlyOnce()
        {
            PreGameScreen[] members = Enum.GetValues(typeof(PreGameScreen)).Cast<PreGameScreen>().ToArray();
            Assert.Equal(members.Length, ScreenTable.All.Count);
            foreach (PreGameScreen screen in members)
            {
                Assert.Equal(1, ScreenTable.All.Count(d => d.Screen == screen));
                Assert.Equal(screen, ScreenTable.Describe(screen).Screen);
            }
        }

        [Fact]
        public void Describe_UnknownScreenFallsBackToEmpty()
        {
            ScreenDescriptor unknown = ScreenTable.Describe((PreGameScreen)999);
            Assert.Equal(string.Empty, unknown.Title);
            Assert.False(unknown.Pageable);
        }

        [Fact]
        public void PageOpsByScreen_KeysMatchTablePageable()
        {
            // второй перечень листаемых экранов не должен разойтись с таблицей дескрипторов (ревью T112s-a2)
            PreGameScreen[] pageable = ScreenTable.All.Where(d => d.Pageable)
                .Select(d => d.Screen).OrderBy(s => s).ToArray();
            PreGameScreen[] mapKeys = ScreenPaging.PageOpsByScreen.Keys.OrderBy(s => s).ToArray();
            Assert.Equal(pageable, mapKeys);
        }

        [Fact]
        public void BackRoute_LoginAndMenuAreNone_OthersHaveAction()
        {
            // T112s-b3: маршрут назад есть у каждого экрана; у входа и меню кнопка ничего не делает
            Assert.Equal(BackAction.None, ScreenTable.Describe(PreGameScreen.Login).BackAction);
            Assert.Equal(BackAction.None, ScreenTable.Describe(PreGameScreen.Menu).BackAction);
            foreach (ScreenDescriptor descriptor in ScreenTable.All)
            {
                if (descriptor.Screen == PreGameScreen.Login || descriptor.Screen == PreGameScreen.Menu)
                {
                    continue;
                }

                Assert.NotEqual(BackAction.None, descriptor.BackAction);
            }
        }

        [Fact]
        public void BackLabel_EmptyOnlyWhereButtonHidden()
        {
            // T112s-b3: подпись непустая у всех экранов, кроме входа и меню, где кнопки нет (Navigation скрывает)
            Assert.Equal(string.Empty, ScreenTable.Describe(PreGameScreen.Login).BackLabel);
            Assert.Equal(string.Empty, ScreenTable.Describe(PreGameScreen.Menu).BackLabel);
            foreach (ScreenDescriptor descriptor in ScreenTable.All)
            {
                if (descriptor.Screen == PreGameScreen.Login || descriptor.Screen == PreGameScreen.Menu)
                {
                    continue;
                }

                Assert.False(string.IsNullOrEmpty(descriptor.BackLabel), descriptor.Screen.ToString());
            }
        }

        [Fact]
        public void VisiblePanels_MatchFormerScreenPanelsMapping()
        {
            // T112s-b3: наборы панелей букв в букву прежних равенств ScreenPanelsVisibility
            Assert.Equal(new[] { PanelId.Login }, ScreenTable.Describe(PreGameScreen.Login).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.Measures }, ScreenTable.Describe(PreGameScreen.Measures).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.Mentor }, ScreenTable.Describe(PreGameScreen.Tutorial).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.SceneCheck }, ScreenTable.Describe(PreGameScreen.SceneCheck).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.SceneParamsTable }, ScreenTable.Describe(PreGameScreen.SceneParams).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.Scene3d }, ScreenTable.Describe(PreGameScreen.Scene3d).VisiblePanels.ToArray());
            Assert.Equal(new[] { PanelId.SceneSetup, PanelId.PointsLayer, PanelId.TopStrip },
                ScreenTable.Describe(PreGameScreen.SceneSetup).VisiblePanels.ToArray());
            Assert.Empty(ScreenTable.Describe(PreGameScreen.Menu).VisiblePanels);
            Assert.Empty(ScreenTable.Describe(PreGameScreen.Stub).VisiblePanels);
            PreGameScreen[] withPanels = ScreenTable.All.Where(d => d.VisiblePanels.Count > 0)
                .Select(d => d.Screen).OrderBy(s => s).ToArray();
            PreGameScreen[] expected = new[] { PreGameScreen.Login, PreGameScreen.Tutorial, PreGameScreen.SceneCheck,
                PreGameScreen.SceneParams, PreGameScreen.SceneSetup, PreGameScreen.Scene3d, PreGameScreen.Measures }
                .OrderBy(s => s).ToArray();
            Assert.Equal(expected, withPanels);
        }

        [Fact]
        public void VisiblePanels_NoPanelOnTwoScreens()
        {
            // T112s-b3: панели разных экранов не пересекаются; statusHint постоянная и в наборы не входит
            Dictionary<PanelId, PreGameScreen> owner = new Dictionary<PanelId, PreGameScreen>();
            foreach (ScreenDescriptor descriptor in ScreenTable.All)
            {
                foreach (PanelId panel in descriptor.VisiblePanels)
                {
                    if (owner.TryGetValue(panel, out PreGameScreen first))
                    {
                        Assert.Fail(panel + " already on " + first);
                    }

                    owner[panel] = descriptor.Screen;
                }
            }
        }

        [Fact]
        public void BackLabel_StaticScreens_KeepLiteralTexts()
        {
            // T112s-b3 (ревью): буквальные подписи держат таблицу на прежнем словаре меток независимо от старых тестов
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.Camera, PreGameScreen.Menu, PreGameScreen.Menu, false));
            Assert.Equal("‹ Главное", BackButtonLabels.For(PreGameScreen.Styles, PreGameScreen.Menu, PreGameScreen.Menu, false));
            Assert.Equal("‹ Кто играет", BackButtonLabels.For(PreGameScreen.Profile, PreGameScreen.Menu, PreGameScreen.Menu, false));
            Assert.Equal("‹ Профиль", BackButtonLabels.For(PreGameScreen.ProfileColours, PreGameScreen.Menu, PreGameScreen.Menu, false));
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.PreviewOffer, PreGameScreen.Menu, PreGameScreen.Menu, false));
        }

        [Fact]
        public void BackRoute_Screens_KeepLiteralActions()
        {
            // T112s-b3 (ревью): буквальные маршруты держат таблицу на прежних ветках перехода независимо от старых тестов
            Assert.Equal(BackAction.ShowScreen, ScreenTable.Describe(PreGameScreen.Records).BackAction);
            Assert.Equal(PreGameScreen.Styles, ScreenTable.Describe(PreGameScreen.Records).BackTarget);
            Assert.Equal(BackAction.LibraryRequested, ScreenTable.Describe(PreGameScreen.Record).BackAction);
            Assert.Equal(BackAction.CameraRowBack, ScreenTable.Describe(PreGameScreen.Camera).BackAction);
            Assert.Equal(BackAction.CloseSecondRowThenShow, ScreenTable.Describe(PreGameScreen.Views).BackAction);
            Assert.Equal(PreGameScreen.Camera, ScreenTable.Describe(PreGameScreen.Views).BackTarget);
            Assert.Equal(BackAction.CancelEditor, ScreenTable.Describe(PreGameScreen.ProfileEdit).BackAction);
            Assert.Equal(BackAction.ShowScreen, ScreenTable.Describe(PreGameScreen.ProfileDelete).BackAction);
            Assert.Equal(PreGameScreen.Profile, ScreenTable.Describe(PreGameScreen.ProfileDelete).BackTarget);
        }
    }
}
