// T111f8sl4: проверка таблицы переходов «‹ Назад» BackRoutes.Run (вынесена из PreGameChrome.Navigation.cs,
// GoBack): экраны первого уровня ведут в меню, библиотека по уровням, карточка зовёт «Записи»,
// ракурс откатывает ряд, «Ракурсы эталона» закрывают второй ряд, поддерево профилей и редактор,
// прочие ветки и неизвестный экран. Без окна и без STA — чистая маршрутизация по делегатам.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Переходы «‹ Назад» (T111f8sl4): таблица BackRoutes.Run по текущему экрану.</summary>
    public class BackRoutesTests
    {
        /// <summary>Запись действий маршрута: экраны показа и счётчики вызовов.</summary>
        private sealed class Recorder
        {
            public List<PreGameScreen> Shown { get; } = new List<PreGameScreen>();
            public int Library, CameraBack, SecondRowClosed, ProfilesClosed, EditorCancelled;

            public void Run(PreGameScreen screen)
            {
                BackRoutes.Run(screen, Shown.Add, () => Library++, () => CameraBack++,
                    () => SecondRowClosed++, () => ProfilesClosed++, () => EditorCancelled++);
            }
        }

        [Fact]
        public void Run_FirstLevelScreensShowMenu()
        {
            foreach (var screen in new[]
                { PreGameScreen.Styles, PreGameScreen.SceneCheck, PreGameScreen.SceneParams, PreGameScreen.Settings,
                  PreGameScreen.SceneSetup, PreGameScreen.Scene3d, PreGameScreen.Stub, PreGameScreen.Tutorial })
            {
                var r = new Recorder();
                r.Run(screen);
                Assert.Equal(new List<PreGameScreen> { PreGameScreen.Menu }, r.Shown);
                Assert.Equal(0, r.Library + r.CameraBack + r.SecondRowClosed + r.ProfilesClosed + r.EditorCancelled);
            }
        }

        [Fact]
        public void Run_RecordsShowsStyles()
        {
            var r = new Recorder();
            r.Run(PreGameScreen.Records);
            Assert.Equal(new List<PreGameScreen> { PreGameScreen.Styles }, r.Shown);
        }

        [Fact]
        public void Run_RecordInvokesLibrary()
        {
            // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки — смена экрана не зовётся
            var r = new Recorder();
            r.Run(PreGameScreen.Record);
            Assert.Empty(r.Shown);
            Assert.Equal(1, r.Library);
        }

        [Fact]
        public void Run_CameraTurnsRowBack()
        {
            var r = new Recorder();
            r.Run(PreGameScreen.Camera);
            Assert.Empty(r.Shown);
            Assert.Equal(1, r.CameraBack);
        }

        [Fact]
        public void Run_ViewsClosesSecondRowAndShowsCamera()
        {
            var r = new Recorder();
            r.Run(PreGameScreen.Views);
            Assert.Equal(new List<PreGameScreen> { PreGameScreen.Camera }, r.Shown);
            Assert.Equal(1, r.SecondRowClosed);
        }

        [Fact]
        public void Run_ProfilesSubtree()
        {
            var closed = new Recorder();
            closed.Run(PreGameScreen.Profiles);
            Assert.Empty(closed.Shown);
            Assert.Equal(1, closed.ProfilesClosed);

            var profile = new Recorder();
            profile.Run(PreGameScreen.Profile);
            Assert.Equal(new List<PreGameScreen> { PreGameScreen.Profiles }, profile.Shown);

            var edit = new Recorder();
            edit.Run(PreGameScreen.ProfileEdit);
            Assert.Empty(edit.Shown);
            Assert.Equal(1, edit.EditorCancelled);
        }

        [Fact]
        public void Run_ProfileSubtreeShowsProfile()
        {
            foreach (var screen in new[]
                { PreGameScreen.ProfileDelete, PreGameScreen.History, PreGameScreen.NextUp, PreGameScreen.Measures })
            {
                var r = new Recorder();
                r.Run(screen);
                Assert.Equal(new List<PreGameScreen> { PreGameScreen.Profile }, r.Shown);
            }

            var colours = new Recorder();
            colours.Run(PreGameScreen.ProfileColours);
            Assert.Equal(new List<PreGameScreen> { PreGameScreen.ProfileEdit }, colours.Shown);
        }

        [Fact]
        public void Run_PreviewShowsRecordAndUnknownDoesNothing()
        {
            foreach (var screen in new[] { PreGameScreen.PreviewOffer, PreGameScreen.PreviewDone })
            {
                var r = new Recorder();
                r.Run(screen);
                Assert.Equal(new List<PreGameScreen> { PreGameScreen.Record }, r.Shown);
            }

            var nothing = new Recorder();
            nothing.Run(PreGameScreen.Login);
            Assert.Empty(nothing.Shown);
            Assert.Equal(0, nothing.Library + nothing.CameraBack + nothing.SecondRowClosed
                + nothing.ProfilesClosed + nothing.EditorCancelled);
        }
    }
}
