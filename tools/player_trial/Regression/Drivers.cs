// Regression/Drivers.cs — водители окна: наведение и прогон жестов демо-позой, зацепка
// смотрителя головы Duo, число тиков удержания. Безоконные помощники выделены в отдельные
// типы Regression (T111f8sd9): VoiceFixtures (фикстуры голоса), RepoPaths (пути репо),
// ControlSearch (поиск контролов в дереве), PollWait (ожидание условия), DemoPose (сдвиг
// головы демо-позы), PngSnapshot (рендер в PNG), KeyInput (подача клавиши); прежние имена
// и сигнатуры MainWindow сохранены однострочными обёртками, их зовут Regression и Shots.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Звук фикстуры голоса (T82): данные chunk «data» файла WAV 16 кГц, моно, 16 бит.</summary>
        internal static byte[] ReadWavPcm16(string path) => VoiceFixtures.ReadPcm16(path); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)


        /// <summary>Путь файла фикстуры голоса по основной фразе из manifest.json (T93);
        /// манифеста или записи нет — null.</summary>
        internal static string? VoiceFixturePath(string phrase) => VoiceFixtures.FindPath(RepoRoot(), phrase); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)


        /// <summary>Первая кнопка под корнем с таким текстом (строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел — кнопки положений «Ракурса» двумя строками, S146,
        /// T109lm): регрессия и снимки жестов (T76).</summary>
        internal static Button? FindButtonByText(DependencyObject root, string text) => ControlSearch.FindButtonByText(root, text); // internal: Regression/PreGameUiChecks (К16-b)


        /// <summary>Текст содержимого кнопки для поиска (строка, TextBlock, подпись из TextBlock):
        /// тело в ControlSearch.ButtonContentText, зовут из частичного класса (PreGameRegression).</summary>
        private static string ButtonContentText(Button button) => ControlSearch.ButtonContentText(button);


        /// <summary>Первое текстовое поле под корнем (поле имени редактора профиля, T109a).</summary>
        internal static TextBox? FindTextBox(DependencyObject root) => ControlSearch.FindTextBox(root); // internal: Regression/PreGameProfileEditorRegression (К16-i)


        /// <summary>Точка центра элемента в координатах окна (T76); позу наведения по ней строит GesturePointAt.</summary>
        internal (double X, double Y) GestureAimAt(FrameworkElement element) // internal: Regression/PreGameSceneSetupExitRegression (К16-h)
        {
            var bounds = element.TransformToAncestor(shell).TransformBounds(new Rect(element.RenderSize));
            return (bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0));
        }


        /// <summary>Демо-поза наведения на точку окна (S115): луч из плеча в точку экрана демо-сцены.</summary>
        internal ReconstructedPose GesturePointAt(double x, double y) // internal: Regression/PreGameSceneCheckRegression (К16-e)
        {
            return GestureDemo.PointAt(x, y, shell.ActualWidth, shell.ActualHeight);
        }


        /// <summary>
        /// Регрессия и снимки (S83): прогнать жесты демо-позой заданное число тиков по 1/30 секунды;
        /// после прогона демо-поза снимается, чтобы тики окна не вели жесты дальше.
        /// </summary>
        internal void DriveGestures(ReconstructedPose? pose, int ticks) // internal: Regression/PreGameSceneDemos (К16-c)
        {
            gestureDemoPose = pose;
            for (var i = 0; i < ticks; i++)
            {
                UpdateGestures();
            }

            gestureDemoPose = null;
        }


        /// <summary>Демо-поза с головой, сдвинутой на dxM и dyM: кивок или покачивание, не отпуская наведения (T76).</summary>
        internal static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM) => DemoPose.WithHeadShift(pose, dxM, dyM); // internal: Regression/PreGameSceneCheckRegression (К16-e)


        /// <summary>
        /// Зацепка проверок (T110aa): подать позу в смотритель головы места заданное число тиков
        /// по образцу DriveGestures; сработавшие кивок и покачивание исполняются, как от поз кадра.
        /// </summary>
        private void DriveDuoHead(int side, ReconstructedPose pose, int ticks)
        {
            for (var i = 0; i < ticks; i++)
            {
                StepDuoHead(side, 1.0 / 30.0, pose);
            }
        }


        /// <summary>Число тиков 1/30 с для удержания демо-рукой с запасом marginSec секунд
        /// (specs/player/trial-settings.md, «Регрессии», T110ae4): одна формула для всех мест
        /// листания у края в регрессиях — без точного совпадения с удержанием.</summary>
        internal int HoldTicks(double marginSec) // internal: Regression/PreGameStylesRecordsRegression (К16-j)
        {
            return (int)Math.Ceiling((tuning.HoldSec + marginSec) * 30);
        }


        /// <summary>Рендер содержимого окна в PNG (используется --shot и --regress media).</summary>
        internal void SavePng(string full) => PngSnapshot.Save((FrameworkElement)Content, full); // internal: Regression/PreGameRecordCardGesturesRegression (К16-j)


        /// <summary>Заголовки карточек библиотеки «Связка N» под корнем: по числу карточек в сетке (T96).</summary>
        internal static int CountCardTitles(DependencyObject root) => ControlSearch.CountCardTitles(root); // internal: Regression/CatalogBrowseRegression (К16-cat1)


        /// <summary>Первый TextBlock с таким текстом под корнем — регрессия каталога (T96).</summary>
        internal static TextBlock? FindTextBlockByText(DependencyObject root, string text) => ControlSearch.FindTextBlockByText(root, text); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)


        /// <summary>Карточка связки библиотеки по заголовку: рамка карточки — первый Border над заголовком (T96).</summary>
        internal static Border? FindCardByTitle(DependencyObject root, string title) => ControlSearch.FindCardByTitle(root, title); // internal: Regression/CatalogBrowseRegression (К16-cat1)


        /// <summary>Ожидание условия с таймаутом (опрос раз в 100 мс); возвращает итоговую проверку.</summary>
        internal static Task<bool> WaitFor(Func<bool> condition, TimeSpan timeout) => PollWait.Until(condition, timeout); // internal: Regression/CatalogBrowseRegression (К16-cat1)


        /// <summary>Клавиша по реальному пути ввода (T109a): тело в KeyInput.Send, окно передаётся.</summary>
        internal void SendKey(Key key) => KeyInput.Send(this, key); // internal: Regression/PreGameProfileEditorRegression (К16-i)


        /// <summary>Путь внутри репозитория с созданием каталога (лог и скриншот регресса).</summary>
        internal static string RepoPath(string rel) => RepoPaths.Resolve(RepoRoot(), rel); // internal: Regression/CatalogRunsRegression (К16-cat2)
    }
}
