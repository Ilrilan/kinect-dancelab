// MainWindow.ModeView.cs — операции переключения оформления (S50, S51): тела операций переехали
// из Features/UiModeSwitcher.cs слово в слово (T111f7h, specs/player/architecture.md, принцип 11)
// и читают поля окна напрямую; решения (какое оформление и в каком порядке) остаются в фиче
// UiModeSwitcher, операции окну адресует переходник InputWindowHost (IUiModeSwitchHost).
using System;
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>Операции переключения оформления окна (T111f7h): тела слово в слово из прежнего
    /// тела UiModeSwitcher.SetUiMode; порядок операций остался в фиче.</summary>
    internal sealed partial class MainWindow
    {
        /// <summary>Режим оформления — включатель источников: меняет только окно (К3, T111f2b2).</summary>
        internal void ApplyInputMode()
        {
            inputOptions.Mode = settingsState.UiMode;
        }

        /// <summary>Корни экранов по оформлению (S69, T68): в игре применяется ступень,
        /// в отладке экраны до трека скрыты, корень игры показан.</summary>
        internal void ShowModeShell(bool isGame)
        {
            if (!isGame)
            {
                // экраны до трека существуют только в игровом оформлении (S69, T68); ступень не меняется —
                // возврат в игру открывает ту же ступень (specs/player/pre-game.md, S69, T70)
                preGame.Root.Visibility = Visibility.Collapsed;
                hudShell.PlayRoot.Visibility = Visibility.Visible;
            }
            else
            {
                ApplyStage();
            }
        }

        /// <summary>Сброс списка режимов: игровое оформление только в «Игре» (S16).</summary>
        internal void ResetModeBox()
        {
            debugPanel.ModeBox.SelectedIndex = 0;
        }

        /// <summary>Видимость полос, панелей и подписей сцены по оформлению (S50, S51).</summary>
        internal void ApplyModeLayout(bool isGame)
        {
            var on = isGame ? Visibility.Visible : Visibility.Collapsed;
            var off = isGame ? Visibility.Collapsed : Visibility.Visible;
            debugPanel.Bars.Visibility = off;
            game.Top.Visibility = on;
            game.UpdateBottomVisibility(isGame); // нижняя полоса по одному правилу: видна в игре без меню паузы (T110y1b)
            game.Overlay.Visibility = on;
            hudPlate.Visibility = off;
            ghost.ShowLabels = !isGame;
            views.Margin = new Thickness(isGame ? 16 : 0, isGame ? 8 : 0, isGame ? 16 : 0, isGame ? 8 : 0);
            duoScreen.DuoViews.Margin = views.Margin; // сетка вдвоём живёт в той же области, что views (T107e)
            videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
            ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
        }

        /// <summary>Экраны ракурсов и видов паузы открыты (T109le).</summary>
        internal bool ModePauseScreensOpen => game.PauseCameraOpen || game.PauseViewsOpen;

        /// <summary>Закрытие всех надложений игрового экрана (в отладочном оформлении).</summary>
        internal void HideGameOverlays()
        {
            game.HideAllOverlays();
        }

        /// <summary>Заголовок трека в форме текущего оформления (specs/player/labels.md, раздел 3).</summary>
        internal void SetModeTrackTitle(bool isGame)
        {
            game.SetTrack(RecordCardFeature.GameTrackTitle(opts.Seq, isGame, TitleEntry(opts.Seq)));
        }

        /// <summary>Ракурс в форме текущего оформления (specs/player/labels.md, раздел 3).</summary>
        internal void SetModeCamera(bool isGame)
        {
            game.SetCamera(viewsFeature.CurrentCamera ?? "c01", isGame);
        }

        /// <summary>Подписи кольца ракурсов по оформлению.</summary>
        internal void RelabelModeRing()
        {
            foreach (var b in ringButtons)
            {
                b.Content = AngleButtonLabel((string)b.Tag); // подписи кольца ракурсов по оформлению
            }
        }

        /// <summary>Формы по оформлению: скорость, ракурс карточки, масштаб, кнопка хода,
        /// следящий кадр, кадр сцены и строка состояния.</summary>
        internal void RefreshModeForms(bool isGame)
        {
            game.SetSpeed(speedFactor);
            UpdateCardViewCamera(); // подпись ракурса карточки в двух формах (specs/player/labels.md, раздел 1, T108c)
            game.SetZoom(viewsFeature.ZoomValue); // значение уже округлено фичей (T111f12d)
            UpdatePlayButton();
            follower?.Reset(viewsFeature.ZoomValue);
            ghost.ResetFrame();
            SetStatus(isGame ? "Игровое оформление: F4 или шестерёнка возвращают отладку." : "Режим игры: " + opts.Seq + ".");
        }
    }
}
