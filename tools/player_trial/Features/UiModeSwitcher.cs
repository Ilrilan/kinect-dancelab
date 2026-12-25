// Features/UiModeSwitcher.cs — переключение оформления «Игра»/«Отладка» (S50, S51): видимость
// полос HUD, табло, корней экранов, поля панелей, подписи кольца ракурсов и заголовка трека,
// закрытие экранов ракурсов, сбросы следящего кадра и призрака. Сущность вынесена из
// MainWindow.Input.cs слово в слово (T111f8in2, specs/player/trial-architecture.md, принцип 11);
// состояние окна сущность читает через узкую поверхность IUiModeSwitchHost; запись фона самого
// окна остаётся в окне одной строкой после вызова типа.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность окна для переключения оформления (T111f8in2): только члены,
    /// которые читают и пишут перенесённые тела (разведка facts-input-members, G5).</summary>
    internal interface IUiModeSwitchHost
    {
        /// <summary>Режим оформления окна: единственный писатель — переключение (К3, T111f2b2).</summary>
        UiMode UiMode { get; set; }
        /// <summary>Общий вход: режим оформления — включатель источников (T111f2b2).</summary>
        InputOptions InputOptions { get; }
        /// <summary>Настройки запуска: строка записи в строке состояния.</summary>
        Options Opts { get; }
        /// <summary>Выбранный ракурс.</summary>
        string? CurrentCamera { get; }
        /// <summary>Множитель скорости.</summary>
        double SpeedFactor { get; }
        /// <summary>Масштаб: значение ползунка.</summary>
        double ZoomValue { get; }
        /// <summary>Режим «Сцена» (игровое оформление только в «Пробе», S16).</summary>
        bool ModeScene { get; }
        /// <summary>Список режимов (debugPanel).</summary>
        ComboBox ModeBox { get; }
        /// <summary>Полосы отладки (debugPanel).</summary>
        StackPanel Bars { get; }
        /// <summary>Табло подложки HUD.</summary>
        Border HudPlate { get; }
        /// <summary>Корень экранов до игры (PreGameChrome).</summary>
        FrameworkElement PreGameRoot { get; }
        /// <summary>Корень игровой площади (hudShell).</summary>
        DockPanel PlayRoot { get; }
        /// <summary>Игровой экран: полосы HUD, слой над сценой, экраны паузы.</summary>
        GameChrome Chrome { get; }
        /// <summary>Сетка видов игры.</summary>
        Grid Views { get; }
        /// <summary>Сетка видов вдвоём.</summary>
        Grid DuoViews { get; }
        /// <summary>Панель видео.</summary>
        Grid VideoPanel { get; }
        /// <summary>Панель сцены.</summary>
        Grid GhostPanel { get; }
        /// <summary>Призрак: подписи сцены и сброс кадра.</summary>
        GhostCanvas Ghost { get; }
        /// <summary>Кольцо камер отладки.</summary>
        IReadOnlyList<Button> RingButtons { get; }
        /// <summary>Применение ступени: корни по ступени на входе в игру.</summary>
        void ApplyStage();
        /// <summary>Закрытие экранов ракурсов паузы (T109le, B7c).</summary>
        void ClosePauseCameraScreens();
        /// <summary>Шаг после закрытия экранов окном (B7c).</summary>
        void PauseScreensClosedByWindow();
        /// <summary>Кнопка хода в двух формах.</summary>
        void UpdatePlayButton();
        /// <summary>Подпись ракурса карточки (specs/player/trial-labels.md, раздел 1).</summary>
        void UpdateCardViewCamera();
        /// <summary>Заголовок трека в двух формах (specs/player/trial-labels.md, раздел 3).</summary>
        string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry);
        /// <summary>Запись по строке записи.</summary>
        RecordEntry? TitleEntry(string seq);
        /// <summary>Подпись кнопки кольца ракурсов.</summary>
        string AngleButtonLabel(string cam);
        /// <summary>Сброс следящего кадра под новые размеры.</summary>
        void FollowerReset(double zoom);
        /// <summary>Строка состояния.</summary>
        void SetStatus(string text);
    }

    /// <summary>Переключение оформления (S50, S51): «Игре» — полосы HUD и табло скрыты, панели
    /// в полях игрового экрана, кольцо камер в меню ракурса, «Проба»; «Отладке» — всё обратно.
    /// Видео, сенсор и состояние воспроизведения не трогаются; следящий кадр и кадр сцены
    /// сбрасываются под новые размеры панелей. Фон самого окна пишет окно (T111f8in2).</summary>
    internal sealed class UiModeSwitcher
    {
        private readonly IUiModeSwitchHost host;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public UiModeSwitcher(IUiModeSwitchHost host)
        {
            this.host = host;
        }

        /// <summary>
        /// Переключение оформления (S50, S51). В «Игре» скрыты панели отладки и подложка HUD, показаны полосы HUD,
        /// у панелей видео и сцены поля игрового экрана, кольцо камер перенесено в меню ракурса,
        /// подписи сцены отключены, открыта только «Проба». Заголовок трека, ракурс и подписи кольца
        /// ставятся в форму текущего оформления (specs/player/trial-labels.md, раздел 3).
        /// В «Отладке» всё возвращается. Видео, сенсор и состояние
        /// воспроизведения не трогаются; следящий кадр и кадр сцены сбрасываются под новые размеры панелей.
        /// Скругление маской не применяется: видео MediaElement аппаратное и маску не уважает.
        /// </summary>
        internal void SetUiMode(UiMode ui)
        {
            if (ui == host.UiMode)
            {
                return;
            }

            host.UiMode = ui;
            host.InputOptions.Mode = host.UiMode; // режим оформления — включатель источников: меняет только окно (К3, T111f2b2)
            var isGame = ui == UiMode.Game;
            if (!isGame)
            {
                // экраны до трека существуют только в игровом оформлении (S69, T68); ступень не меняется —
                // возврат в игру открывает ту же ступень (specs/player/trial-pre-game.md, S69, T70)
                host.PreGameRoot.Visibility = Visibility.Collapsed;
                host.PlayRoot.Visibility = Visibility.Visible;
            }
            else
            {
                host.ApplyStage();
            }

            if (isGame && host.ModeScene)
            {
                host.ModeBox.SelectedIndex = 0; // игровое оформление только в «Пробе» (S16)
            }

            var on = isGame ? Visibility.Visible : Visibility.Collapsed;
            var off = isGame ? Visibility.Collapsed : Visibility.Visible;
            host.Bars.Visibility = off;
            host.Chrome.Top.Visibility = on;
            host.Chrome.UpdateBottomVisibility(isGame); // нижняя полоса по одному правилу: видна в игре без меню паузы (T110y1b)
            host.Chrome.Overlay.Visibility = on;
            host.HudPlate.Visibility = off;
            host.Ghost.ShowLabels = !isGame;
            host.Views.Margin = new Thickness(isGame ? 16 : 0, isGame ? 8 : 0, isGame ? 16 : 0, isGame ? 8 : 0);
            host.DuoViews.Margin = host.Views.Margin; // сетка вдвоём живёт в той же области, что views (T107e)
            host.VideoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
            host.GhostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
            // кольцо камер осталось в отладочном оформлении (T109le): в игре ракурс меняют
            // экраны крупных кнопок меню паузы и кнопки «◉» (S148); смена оформления закрывает
            // экраны ракурсов: на ступени Play шаг после закрытия пишет автомат (B7c)
            var pauseScreensWereOpen = host.Chrome.PauseCameraOpen || host.Chrome.PauseViewsOpen;
            host.ClosePauseCameraScreens();
            if (pauseScreensWereOpen)
            {
                host.PauseScreensClosedByWindow();
            }
            if (!isGame)
            {
                host.Chrome.HideAllOverlays();
            }

            host.Chrome.SetTrack(host.GameTrackTitle(host.Opts.Seq, isGame, host.TitleEntry(host.Opts.Seq))); // заголовок и ракурс в двух формах (specs/player/trial-labels.md, раздел 3)
            host.Chrome.SetCamera(host.CurrentCamera ?? "c01", isGame);
            foreach (var b in host.RingButtons)
            {
                b.Content = host.AngleButtonLabel((string)b.Tag); // подписи кольца ракурсов по оформлению
            }

            host.Chrome.SetSpeed(host.SpeedFactor);
            host.UpdateCardViewCamera(); // подпись ракурса карточки в двух формах (specs/player/trial-labels.md, раздел 1, T108c)
            host.Chrome.SetZoom(Math.Round(host.ZoomValue, 1));
            host.UpdatePlayButton();
            host.FollowerReset(Math.Round(host.ZoomValue, 1));
            host.Ghost.ResetFrame();
            host.SetStatus(isGame ? "Игровое оформление: F4 или шестерёнка возвращают отладку." : "Режим пробы: " + host.Opts.Seq + ".");
        }
    }
}
