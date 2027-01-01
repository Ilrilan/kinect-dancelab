// WindowJournal (T111f8mw1, вынесен из MainWindow.cs): включение отладочной записи сеанса
// и общий обработчик кликов — два куска конструктора MainWindow. Тела перенесены слово
// в слово, обращения к членам окна — через window.
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace DanceLab.Player
{
    /// <summary>Отладочная запись сеанса (specs/player/debug-journal.md, T110ad2) и общий
    /// обработчик кликов (S4): куски конструктора MainWindow, включаются одной строкой каждая.</summary>
    internal static class WindowJournal
    {
        internal static void Start(MainWindow window)
        {
            // отладочная запись сеанса (T110ad2, контракт «Окно»): обычный запуск пишет всегда,
            // проверочный (регрессия, снимок --shot, --game-state) — только по --journal (S9);
            // --no-journal выключает. Корень data/sessions, в проверочном запуске data/preview/sessions,
            // чтобы проверка не вытесняла сеансы владельца. Start вернул null — записи нет (S8).
            // Правило тестового хоста (правка приёмки, буква контракта): безоконные тесты создают
            // окно и не должны оставлять сеансы — журнал не включается, когда имя процесса
            // начинается с testhost или когда Application.Current нет
            var previewRun = window.opts.Regress != null || window.opts.ShotPath != null || window.opts.GameState != null;
            var testHost = Application.Current == null
                || System.Diagnostics.Process.GetCurrentProcess().ProcessName
                    .StartsWith("testhost", StringComparison.OrdinalIgnoreCase);
            if (!window.opts.NoJournal && (window.opts.Journal || !previewRun) && !testHost)
            {
                var sessionsRoot = previewRun
                    ? Path.Combine(MainWindow.RepoRoot(), "data", "preview", "sessions")
                    : Path.Combine(MainWindow.RepoRoot(), "data", "sessions");
                window.journal = SessionJournal.Start(sessionsRoot, Environment.CommandLine, null, window.Clock); // имя каталога сеанса от часов окна (T112s-a9)
                if (window.journal != null)
                {
                    Console.WriteLine("отладочная запись: " + window.journal.SessionDir);
                    // непойманные ошибки в журнал (S6); Handled не меняется — поведение при ошибке
                    // прежнее. Application.Current нет в безоконных тестах STA — подписка только там,
                    // где приложение существует
                    var app = Application.Current;
                    if (app != null)
                    {
                        app.DispatcherUnhandledException += (s, e) => window.journal?.Error("dispatcher", e.Exception);
                    }

                    AppDomain.CurrentDomain.UnhandledException += (s, e) => window.journal?.Error("appdomain",
                        e.ExceptionObject as Exception
                            ?? new Exception(Convert.ToString(e.ExceptionObject) ?? "неизвестная ошибка"));
                    TaskScheduler.UnobservedTaskException += (s, e) => window.journal?.Error("task", e.Exception);
                    window.gestures.AttachJournal(window.journal); // строки курсора, головы и наведения — владельцу курсора (T111f2a)
                    window.RegisterJournalWatchers();
                }
            }
        }

        internal static void RegisterClickHandler()
        {
            // общий обработчик кликов (S4, контракт «Ввод»): смена состояний кнопкой — ввод;
            // имя кнопки — Name, иначе текст Content (строка или TextBlock), иначе тип.
            // RegisterClassHandler один раз на процесс (правка приёмки): окно журнала берётся
            // из кнопки через Window.GetWindow — иначе клики всех окон писали бы в журнал первого
            if (!clickHandlerRegistered)
            {
                clickHandlerRegistered = true;
                EventManager.RegisterClassHandler(typeof(System.Windows.Controls.Primitives.ButtonBase),
                    System.Windows.Controls.Primitives.ButtonBase.ClickEvent, new RoutedEventHandler((s, e) =>
                    {
                        if (s is System.Windows.Controls.Primitives.ButtonBase button
                            && Window.GetWindow(button) is MainWindow owner)
                        {
                            owner.journal?.Input("click", ElementLabels.Label(button));
                        }
                    }));
            }
        }

        // класс-обработчик кликов RegisterClassHandler копится на классе ButtonBase: в тестах окон
        // много и обработчики накапливались бы вместе с замыканием старого окна — регистрация
        // один раз на процесс (T110ad2, правка приёмки), текущее окно берётся из кнопки
        private static bool clickHandlerRegistered;
    }
}
