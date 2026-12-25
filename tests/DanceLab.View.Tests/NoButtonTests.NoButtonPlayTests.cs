
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Кнопка «Нет» шапки игрового экрана (S155, T155b): видимость на паузе и итогах,
    /// команда Cancel, цели паузы с «Нет» проходят Fits. Окно не создаётся (StaRunner).</summary>
    public partial class NoButtonPlayTests
    {
        /// <summary>(а) На паузе кнопка видима и объявляет Cancel; в игре без паузы её нет;
        /// на итоговой карточке покачивание ничего не делает — кнопки нет; таблица —
        /// единственный источник (PlayNoButtonShown).</summary>
        [Fact]
        public void Play_NoButton_PauseVisible_FinalHidden_GameHidden_CancelDeclared()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();

                Assert.True(GameChrome.PlayNoButtonShown(), "у состояния Play в таблице есть строка Cancel");
                Assert.Equal(CommandKind.Cancel, FlowDecl.GetKind(game.NoButton)); // команда Cancel, своей подписки нет
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility); // в игре без паузы кнопки нет

                game.SetPaused(true); // пауза без отсчёта: UpdatePausePill ведёт видимость «Нет»

                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);

                game.ShowCountdown(3); // отсчёт «Приготовиться»: кнопка снова скрыта (S155)
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                game.ShowCountdown(null); // отсчёт кончился, пауза стоит: кнопка видима
                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);

                game.SetPaused(false); // танец идёт: кнопки нет
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                game.ShowFinal("Трек пройден", "82%", "статистика"); // итоги: покачивание ничего
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility); // не делает — кнопки нет

                // (в) итоги при активной паузе (пауза позой/клавишей до конца трека не снята):
                // кнопка скрыта и среди целей итогов её нет — ровно две кнопки полосы (S151)
                game.SetPaused(true);
                game.SetPauseMenu(true);
                game.ShowFinal("Трек пройден", "82%", "статистика");
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                var finalTargets = new List<Zone>();
                CollectVisibleButtons(game.FinalBandRoot, finalTargets);
                if (game.NoButton.Visibility == Visibility.Visible)
                {
                    finalTargets.Add(new Zone(0, 0, game.NoButton.ActualWidth, game.NoButton.ActualHeight));
                }

                Assert.Equal(2, finalTargets.Count); // «Старт» и «К трекам» — «Нет» среди целей нет (S155)

                // итоги скрыты, пауза снята: танец идёт — кнопки нет (при активной паузе
                // после закрытия итогов кнопка законно возвращается: там покачивание работает)
                game.SetPaused(false);
                game.ShowFinal(null, null, null);
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);
            });
        }

        /// <summary>(б) Число целей паузы с «Нет» и без (логика CollectPauseGestureTargets:
        /// «Нет» первой целью, когда видима): на паузе с меню — меню 4 + «Нет» = 5, Fits по
        /// числу проходит (предел 13, S98 с S155); без паузы «Нет» скрыта — только меню 4.
        /// Зоны сжатости к кнопкам HUD-полос неприменимы: полосы HUD вне сетки жестов (S148),
        /// зоны для них не строятся.</summary>
        [Fact]
        public void PauseTargets_WithNoButton_FitByCount()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                game.SetPaused(true);
                game.SetPauseMenu(true);
                game.SetTrack("Проверка");
                var top = (Grid)game.Top;
                top.Measure(new Size(1320.0, 780.0));
                top.Arrange(new Rect(0, 0, 1320.0, 780.0));
                game.PauseMenuRoot.Measure(new Size(1320.0, 780.0));
                game.PauseMenuRoot.Arrange(new Rect(0, 0, 1320.0, 780.0));

                var withNoButton = new List<Zone>();
                CollectVisibleButtons(game.PauseMenuRoot, withNoButton);
                CollectVisibleButtons(game.NoButton, withNoButton);
                if (game.NoButton.Visibility == Visibility.Visible)
                {
                    // сама кнопка «Нет»: скан ниже неё её не находит
                    withNoButton.Add(new Zone(0, 0, game.NoButton.ActualWidth, game.NoButton.ActualHeight));
                }

                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);
                Assert.Equal(5, withNoButton.Count); // меню 4 + «Нет» (S155)
                Assert.True(withNoButton.Count <= GestureTargetsMath.MaxTargets,
                    "целей паузы с «Нет» не больше MaxTargets: " + withNoButton.Count
                    + ", предел " + GestureTargetsMath.MaxTargets);

                game.SetPaused(false); // танец: «Нет» скрыта — только четыре кнопки меню
                var withoutNoButton = new List<Zone>();
                CollectVisibleButtons(game.PauseMenuRoot, withoutNoButton);
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);
                Assert.Equal(4, withoutNoButton.Count);
            });
        }

        /// <summary>Видимые кнопки под корнем в зоны (скан как в CollectGestureTargets:
        /// видимые кнопки, координаты в системе непосредственного родителя).</summary>
        private static void CollectVisibleButtons(DependencyObject node, List<Zone> zones)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(node, i);
                if (child is Button button && button.Visibility == Visibility.Visible)
                {
                    // IsVisible не проверяется: без окна подключённости к PresentationSource нет
                    zones.Add(new Zone(0, 0, button.ActualWidth, button.ActualHeight));
                }

                if (child is System.Windows.Media.Visual || child is System.Windows.Media.Media3D.Visual3D)
                {
                    CollectVisibleButtons(child, zones);
                }
            }
        }
    }
}
