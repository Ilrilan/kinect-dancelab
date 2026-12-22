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

        /// <summary>Звук фикстуры голоса (T82): данные chunk «data» файла WAV 16 кГц, моно, 16 бит.</summary>
        internal static byte[] ReadWavPcm16(string path) // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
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
        internal static string? VoiceFixturePath(string phrase) // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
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
        internal static TextBox? FindTextBox(DependencyObject root) // internal: Regression/PreGameProfileEditorRegression (К16-i)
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
        internal int HoldTicks(double marginSec) // internal: Regression/PreGameStylesRecordsRegression (К16-j)
        {
            return (int)Math.Ceiling((tuning.HoldSec + marginSec) * 30);
        }


        /// <summary>Рендер содержимого окна в PNG (используется --shot и --regress media).</summary>
        internal void SavePng(string full) // internal: Regression/PreGameRecordCardGesturesRegression (К16-j)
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
        internal static TextBlock? FindTextBlockByText(DependencyObject root, string text) // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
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
        internal void SendKey(Key key) // internal: Regression/PreGameProfileEditorRegression (К16-i)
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
        internal static string RepoPath(string rel) // internal: Regression/CatalogRunsRegression (К16-cat2)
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
