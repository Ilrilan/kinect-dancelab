// Regression/Drivers.cs — помощники проверок и снимков: поиск контролов, клавиши, водители жестов, ожидания.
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

        /// <summary>Общий помощник регрессий (S106, T109o2, T109lk): у профиля запуска истории записи
        /// нет — первый «Старт» карточки открывает предложение показа вместо попытки. Помощник
        /// закрывает его кнопкой «Сразу танцевать»: попытка идёт тем же путём, что «Старт».
        /// true — экран предложения был открыт и закрыт.</summary>
        private bool DismissPreviewOffer()
        {
            shell.UpdateLayout();
            if (preGame.CurrentScreen != PreGameScreen.PreviewOffer)
            {
                return false;
            }

            var danceNow = FindButtonByText(preGame.GestureRoot!, "Сразу танцевать");
            if (danceNow == null)
            {
                return false;
            }

            danceNow.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return true;
        }


        /// <summary>Звук фикстуры голоса (T82): данные chunk «data» файла WAV 16 кГц, моно, 16 бит.</summary>
        private static byte[] ReadWavPcm16(string path)
        {
            var file = File.ReadAllBytes(path);
            var offset = 12;
            while (offset + 8 <= file.Length)
            {
                var id = System.Text.Encoding.ASCII.GetString(file, offset, 4);
                var size = BitConverter.ToInt32(file, offset + 4);
                if (id == "data")
                {
                    var length = Math.Min(size, file.Length - offset - 8);
                    var pcm = new byte[length];
                    Array.Copy(file, offset + 8, pcm, 0, length);
                    return pcm;
                }

                offset += 8 + size + (size & 1);
            }

            throw new InvalidDataException("В файле нет звуковых данных: " + path);
        }


        /// <summary>Путь файла фикстуры голоса по основной фразе из manifest.json (T93);
        /// манифеста или записи нет — null.</summary>
        private static string? VoiceFixturePath(string phrase)
        {
            var manifestPath = RepoPath("data/voice-fixtures/manifest.json");
            if (!File.Exists(manifestPath))
            {
                return null;
            }

            using var manifest = JsonDocument.Parse(File.ReadAllBytes(manifestPath));
            foreach (var item in manifest.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("phrase", out var p) && p.GetString() == phrase
                    && item.TryGetProperty("file", out var file) && file.ValueKind == JsonValueKind.String)
                {
                    return RepoPath(Path.Combine("data", "voice-fixtures", file.GetString()!));
                }
            }

            return null;
        }


        /// <summary>Первая кнопка под корнем с таким текстом (строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел — кнопки положений «Ракурса» двумя строками, S146,
        /// T109lm): регрессия и снимки жестов (T76).</summary>
        internal static Button? FindButtonByText(DependencyObject root, string text) // internal: Regression/PreGameUiChecks (К16-b)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && ButtonContentText(button) == text)
                {
                    return button;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindButtonByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }


        /// <summary>Текст содержимого кнопки для поиска: строка, TextBlock или подпись из
        /// нескольких TextBlock через пробел (двухстрочные подписи положений «Ракурса», S146,
        /// T109lm); прочее содержимое (панели без текста, составные карточки) — пустая строка.</summary>
        private static string ButtonContentText(Button button)
        {
            return button.Content switch
            {
                string text => text,
                TextBlock block => block.Text,
                Panel panel => string.Join(" ", panel.Children.OfType<TextBlock>().Select(b => b.Text)),
                _ => string.Empty,
            };
        }


        /// <summary>Первое текстовое поле под корнем (поле имени редактора профиля, T109a).</summary>
        private static TextBox? FindTextBox(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBox box)
                {
                    return box;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBox(child);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }


        /// <summary>Точка центра элемента в координатах окна (T76); позу наведения по ней строит GesturePointAt.</summary>
        private (double X, double Y) GestureAimAt(FrameworkElement element)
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
        internal static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM) // internal: Regression/PreGameSceneCheckRegression (К16-e)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }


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
        private int HoldTicks(double marginSec)
        {
            return (int)Math.Ceiling((tuning.HoldSec + marginSec) * 30);
        }


        /// <summary>Рендер содержимого окна в PNG (используется --shot и --regress media).</summary>
        private void SavePng(string full)
        {
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var content = (FrameworkElement)Content;
            var bmp = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(content);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(full))
            {
                enc.Save(fs);
            }
        }


        /// <summary>
        /// Регрессионный сценарий каталога (specs/player/trial-catalog.md, разделы 8-11, T96,
        /// --regress catalog), один запуск окна: окно стартует сразу на библиотеке, вкладка «Базовые»
        /// (сетка из шести карточек, колонка стилей, шапка), вкладка «Продвинутые», карточка «Связка 1»
        /// с рядом из трёх исполнений, смена исполнения на запись без видео (раскладка сцены без
        /// видео, кнопка и подпись ракурса видны, кольцо из девяти положений, выбор положения 1
        /// поворачивает сцену — T108b), запуск, запись с видео (раскладка в две колонки, ракурсы
        /// видны), карточка связки по строке таблицы показателей, голос («связка N» и вкладки класса).
        /// Каждый шаг пишет в лог data/preview/trial-regress-catalog.log; клики идут по реальным
        /// событиям кнопок и карточек, звук — FeedFixture по manifest.json. Выход: окно закрывается,
        /// вердикт — в логе и статусе.
        /// </summary>
        /// <summary>Путь регрессии к записям стиля по новому дереву (S140, T109lb): из главного меню
        /// «Танцевать» открывает стиль, кнопка стиля (с листанием «›», если стиль не на первой
        /// странице) открывает его записи.</summary>
        private void OpenStyleFromMenu(string genreName)
        {
            if (preGame.CurrentScreen != PreGameScreen.Menu)
            {
                preGame.Show(PreGameScreen.Menu);
            }

            shell.UpdateLayout();
            FindButtonByText(preGame.Root, "Танцевать")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            shell.UpdateLayout();
            var styleButton = FindButtonByText(preGame.Root, genreName);
            // листание страницами по пять (редакция 3): стиль ищем по страницам, пока не найдём
            while (styleButton == null && preGame.StylesPage + 1 < preGame.StylesPageCount)
            {
                preGame.TurnStylesPage(1);
                shell.UpdateLayout();
                styleButton = FindButtonByText(preGame.Root, genreName);
            }

            styleButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            shell.UpdateLayout();
        }


        /// <summary>Связка (номер типа) записи по Seq из каталога; записи нет — прочерк (T96).</summary>
        private string EntryTypeNo(string seq)
        {
            return catalog.FirstOrDefault(e => e.Seq == seq)?.TypeNo ?? "—";
        }


        /// <summary>Заголовки карточек библиотеки «Связка N» под корнем: по числу карточек в сетке (T96).</summary>
        internal static int CountCardTitles(DependencyObject root) // internal: Regression/CatalogBrowseRegression (К16-cat1)
        {
            var count = 0;
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text.StartsWith("Связка ", StringComparison.Ordinal))
                {
                    count++;
                }

                if (child is Visual || child is Visual3D)
                {
                    count += CountCardTitles(child);
                }
            }

            return count;
        }


        /// <summary>Первый TextBlock с таким текстом под корнем — регрессия каталога (T96).</summary>
        private static TextBlock? FindTextBlockByText(DependencyObject root, string text)
        {
            var children = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock block && block.Text == text)
                {
                    return block;
                }

                if (child is Visual || child is Visual3D)
                {
                    var nested = FindTextBlockByText(child, text);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }


        /// <summary>Карточка связки библиотеки по заголовку: рамка карточки — первый Border над заголовком (T96).</summary>
        internal static Border? FindCardByTitle(DependencyObject root, string title) // internal: Regression/CatalogBrowseRegression (К16-cat1)
        {
            var titleBlock = FindTextBlockByText(root, title);
            var node = titleBlock == null ? null : VisualTreeHelper.GetParent(titleBlock);
            while (node != null && node is not Border)
            {
                node = VisualTreeHelper.GetParent(node);
            }

            return node as Border;
        }


        /// <summary>Ожидание условия с таймаутом (опрос раз в 100 мс); возвращает итоговую проверку.</summary>
        internal static async Task<bool> WaitFor(Func<bool> condition, TimeSpan timeout) // internal: Regression/CatalogBrowseRegression (К16-cat1)
        {
            var until = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < until)
            {
                if (condition())
                {
                    return true;
                }

                await Task.Delay(100);
            }

            return condition();
        }


        /// <summary>
        /// Клавиша по реальному пути ввода (T109a): PreviewKeyDown окну (обработчик Space/R и гард
        /// текстового поля), если не обработана — KeyDown и TextInput на фокусе, буква доходит
        /// до текстового поля. Обработанная окном клавиша дальше не идёт, как в настоящем вводе.
        /// </summary>
        private void SendKey(Key key)
        {
            var preview = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this), 0, key)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            };
            RaiseEvent(preview);
            if (preview.Handled)
            {
                return;
            }

            var target = Keyboard.FocusedElement as IInputElement;
            if (target == null || (key != Key.Space && key != Key.V && key != Key.R))
            {
                return;
            }

            var source = PresentationSource.FromVisual(this);
            var down = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key)
            {
                RoutedEvent = Keyboard.KeyDownEvent,
            };
            target.RaiseEvent(down);
            if (down.Handled)
            {
                return;
            }

            var text = key == Key.Space ? " " : key == Key.V ? "v" : "r";
            target.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice,
                new TextComposition(InputManager.Current, target, text))
            {
                RoutedEvent = TextCompositionManager.TextInputEvent,
            });
        }


        /// <summary>Путь внутри репозитория с созданием каталога (лог и скриншот регресса).</summary>
        private static string RepoPath(string rel)
        {
            var full = Path.IsPathRooted(rel) ? rel : Path.Combine(RepoRoot(), rel);
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            return full;
        }
    }
}
