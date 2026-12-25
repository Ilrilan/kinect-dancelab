// GameChrome.PauseMenu.cs — часть GameChrome: группа меню паузы (T111f8sl38, перенос из
// GameChrome.cs слово в слово): состояние паузы и таблетки, планшет меню паузы, его
// открытие, подсказка и корень целей жестов на паузе.
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    internal sealed partial class GameChrome
    {
        /// <summary>Меню паузы (S103, S148) — подвид PauseMenuBand (T111f8sl16): построение
        /// и раскладка у подвида; открытие ведёт вид.</summary>
        private readonly PauseMenuBand pauseMenu = null!;

        // Состояние паузы: читают правило таблетки (подвид через функцию) и частица
        // GameChrome.NoButton.cs.
        private bool _pausePaused;

        /// <summary>Меню паузы открыто (SetPauseMenu): экран положений прячет его планшет,
        /// закрытие экрана возвращает.</summary>
        private bool _pauseMenuRequested;

        /// <summary>Панель меню паузы (S103, S148): корень целей жестов на паузе — кнопки меню;
        /// полосы HUD целей жеста не имеют (их Tag «no-gesture» целиком).</summary>
        public Panel PauseMenuRoot { get; private set; } = null!;

        /// <summary>Таблетка «Пауза» (S54): видна только при паузе без отсчёта и без карточки результатов.</summary>
        public void SetPaused(bool paused)
        {
            _pausePaused = paused;
            UpdatePausePill();
        }

        /// <summary>Таблетка «Пауза» (S54): правило видимости ведёт подвид PausePillView
        /// (T111f8sl24); после него обновляется кнопка «Нет» (S155, T155b).</summary>
        private void UpdatePausePill()
        {
            pausePill.Update();
            UpdateNoButton(); // «Нет» на паузе и итогах (S155, T155b) — видимость ведёт частица GameChrome.NoButton.cs
        }

        /// <summary>Меню паузы (S103, S148): открыть или закрыть; открывается на любой паузе
        /// трека — позой остановки, клавишей или кнопкой. Запрошенное состояние помнится:
        /// экран положений прячет планшет меню, закрытие экрана возвращает (T109le). При
        /// открытии нижняя полоса HUD скрыта, при закрытии возвращается; верхняя видна
        /// (S148, редакция 3, T110y1). Повторный вызов с тем же состоянием нижнюю полосу HUD
        /// не трогает (правка первого контура T110y1b): окно зовёт SetPauseMenu(false) вне
        /// паузы при каждом обновлении игры и не должен возвращать полосу, скрытую отладкой.</summary>
        public void SetPauseMenu(bool open)
        {
            var changed = _pauseMenuRequested != open;
            _pauseMenuRequested = open;
            pauseMenu.Root.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (changed)
            {
                // нижняя полоса HUD меняется только при смене состояния меню (правка первого
                // контура T110y1b): окно зовёт SetPauseMenu(false) вне паузы при каждом
                // обновлении игры и не должен возвращать полосу, скрытую отладкой
                UpdateBottomVisibility(bottomBand.GameUiShown);
            }

            UpdatePausePill();
        }

        /// <summary>Текст строки подсказки меню паузы (S148, редакция 3, T110y1): окно ставит
        /// его при открытии меню — тот же, что в строке подсказки главного меню.</summary>
        public void SetPauseMenuHint(string text)
        {
            pauseMenu.Hint.Text = text ?? string.Empty;
        }
    }
}
