// PreGameChrome.SceneCheck.cs — сцена: быстрая проверка (макет 16:9, точки, кольцо удержания, «Позже»).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «SceneCheck» в partial-класс, без изменения кода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: сцена: быстрая проверка (макет 16:9, точки, кольцо удержания, «Позже») (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ISceneCheckView
    {
        /// <summary>Корень экрана быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s) —
        /// для проверок регрессии.</summary>
        public Grid SceneCheckRoot => sceneCheckScreen;
        /// <summary>Счётчик точек быстрой проверки («1 из 3») — для проверок регрессии (T109s).</summary>
        public string SceneCheckCounterText => sceneCheckCounter.Text;
        /// <summary>Строка результата быстрой проверки — для проверок регрессии (T109s).</summary>
        public string SceneCheckResultText => sceneCheckResult.Text;
        /// <summary>Кнопка «Позже» быстрой проверки (S114, T109t4): колонка 5 ряда 2, размером
        /// в ячейку — для проверок регрессии.</summary>
        public Button? SceneCheckLaterButton => sceneCheckLaterButton;
        /// <summary>Экран проверки в состоянии «экрана сцены нет» (S114, T110b) — для проверок регрессии.</summary>
        public bool SceneCheckNoScreen => sceneCheckNoScreen;
        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (S114, T110s3) — для проверок регрессии.</summary>
        public bool SceneCheckOverTolerance => sceneCheckOverTolerance;
        /// <summary>Кнопка «Настроить сцену» предложения без экрана (S114, T110b): колонка 4 ряда 2;
        /// вне состояния null — для проверок регрессии.</summary>
        public Button? SceneCheckSetupButton => sceneCheckSetupButton;
        /// <summary>Прямоугольник макета проверки в координатах корня (T109t4): доли точек
        /// проверки и цели окна меряются от него; макет ещё не размечен — Rect.Empty.</summary>
        public Rect SceneCheckViewRect()
        {
            try
            {
                return sceneCheckView.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneCheckView.ActualWidth, sceneCheckView.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // макет ещё не в дереве или не размечен
            }
        }
        /// <summary>Ход быстрой проверки (specs/player/trial-scene.md, S114, T109s): показанная точка
        /// с единицы (итог — 0, счётчик пуст), всего точек и строка результата.</summary>
        public void SetSceneCheck(int shown, int total, string result)
        {
            sceneCheckCounter.Text = shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            sceneCheckResult.Text = result;
        }
        /// <summary>Экран проверки в состоянии «экрана сцены нет» (specs/player/trial-scene.md,
        /// S114, T110b): истина — предложение «Настроить сцену»/«Позже» с ответом головой (S121);
        /// ложь — обычная проверка точками. Показанный экран перестраивается сразу, строка
        /// состояния зовёт ответить головой. Предложение без экрана заменяет состояние
        /// «ошибка выше допуска» (T110s3).</summary>
        public void SetSceneCheckNoScreen(bool noScreen = true)
        {
            sceneCheckNoScreen = noScreen;
            if (noScreen)
            {
                sceneCheckOverTolerance = false;
            }

            if (CurrentScreen == PreGameScreen.SceneCheck)
            {
                RebuildSceneCheck();
                SetStatusLine(noScreen || sceneCheckOverTolerance ? SceneCheckNoScreenHint : string.Empty);
            }
        }
        /// <summary>Ход удержания точки проверки (S114, T110s3): доля заполнения кольца 0..1,
        /// как SetSceneSetupHold на шаге показов полной настройки (T110s2).</summary>
        public void SetSceneCheckHold(double progress)
        {
            sceneCheckRingProgress = Math.Max(0.0, Math.Min(1.0, progress));
            ApplySceneCheckRing();
        }
        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (specs/player/trial-scene.md,
        /// S114, T110s3): те же кнопки «Настроить сцену»/«Позже» и ответ головой (S121), что на
        /// варианте без экрана; подсказка, счётчик и результат проверки остаются. Показанный
        /// экран перестраивается сразу, строка состояния зовёт ответить головой.</summary>
        public void SetSceneCheckOverTolerance(bool overTolerance = true)
        {
            sceneCheckOverTolerance = overTolerance;
            if (CurrentScreen == PreGameScreen.SceneCheck)
            {
                RebuildSceneCheck();
                SetStatusLine(overTolerance ? SceneCheckNoScreenHint : string.Empty);
            }
        }
        /// <summary>Подсвеченная точка на макете экрана (S114, T109s): доли u (0 левый край,
        /// 1 правый) и v (0 низ, 1 верх), как на настоящем экране; позиция пересчитывается
        /// при смене размера макета (T109t4).</summary>
        public void SetSceneCheckPoint(double u, double v)
        {
            sceneCheckPointU = u;
            sceneCheckPointV = v;
            ApplySceneCheckPoint();
        }
        /// <summary>Точка проверки на макете по сохранённым долям (T109t4): с отступом от
        /// краёв на радиус круга; макет ещё не sized — позиция от нуля, пересчитает размер.
        /// Кольцо заполнения стоит вокруг точки (S114, T110s3), как на шаге показов (T110s2).</summary>
        private void ApplySceneCheckPoint()
        {
            var width = sceneCheckView.ActualWidth > 0 ? sceneCheckView.ActualWidth : sceneCheckView.Width;
            var height = sceneCheckView.ActualHeight > 0 ? sceneCheckView.ActualHeight : sceneCheckView.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var x = Math.Max(12.0, Math.Min(width - 12.0, sceneCheckPointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - sceneCheckPointV) * height));
            Canvas.SetLeft(sceneCheckPoint, x - 12.0);
            Canvas.SetTop(sceneCheckPoint, y - 12.0);
            Canvas.SetLeft(sceneCheckRingTrack, x - (sceneCheckRingTrack.Width / 2.0));
            Canvas.SetTop(sceneCheckRingTrack, y - (sceneCheckRingTrack.Height / 2.0));
            ApplySceneCheckRing();
        }
        /// <summary>Заполнение кольца удержания проверки (S114, T110s3): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность; геометрия та же,
        /// что у кольца шага показов полной настройки (T110s2).</summary>
        private void ApplySceneCheckRing()
        {
            var width = sceneCheckView.ActualWidth > 0 ? sceneCheckView.ActualWidth : sceneCheckView.Width;
            var height = sceneCheckView.ActualHeight > 0 ? sceneCheckView.ActualHeight : sceneCheckView.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var radius = sceneCheckRingTrack.Width / 2.0;
            var x = Math.Max(12.0, Math.Min(width - 12.0, sceneCheckPointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - sceneCheckPointV) * height));
            if (sceneCheckRingProgress <= 0.0)
            {
                sceneCheckRing.Visibility = Visibility.Hidden;
                return;
            }

            sceneCheckRing.Visibility = Visibility.Visible;
            var progress = Math.Min(sceneCheckRingProgress, 1.0);
            var sweep = 2.0 * Math.PI * progress;
            var endX = x + (radius * Math.Sin(sweep));
            var endY = y - (radius * Math.Cos(sweep));
            var figure = new PathFigure
            {
                StartPoint = new Point(x, y - radius),
                IsClosed = progress >= 1.0,
            };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(radius, radius),
                IsLargeArc = progress > 0.5,
                SweepDirection = SweepDirection.Clockwise,
            });
            sceneCheckRing.StrokeStartLineCap = PenLineCap.Round;
            sceneCheckRing.StrokeEndLineCap = PenLineCap.Round;
            sceneCheckRing.Data = new PathGeometry(new[] { figure });
        }
        /// <summary>Размер макета проверки (T109t4): наибольший прямоугольник 16:9 области
        /// колонок 1-4 от ряда 1 до ряда 2; рамка акцентная 2 пикселя, точка пересчитывается.</summary>
        private void UpdateSceneCheckMockSize()
        {
            var regionWidth = sceneCheckViewHost.ActualWidth;
            var regionHeight = sceneCheckViewHost.ActualHeight;
            if (regionWidth <= 0 || regionHeight <= 0)
            {
                return; // область ещё не размечена
            }

            var mockHeight = Math.Min(regionHeight, regionWidth * 9.0 / 16.0);
            var mockWidth = mockHeight * 16.0 / 9.0;
            sceneCheckFrame.Width = mockWidth;
            sceneCheckFrame.Height = mockHeight;
            ApplySceneCheckPoint();
        }
        /// <summary>Экран быстрой проверки в сетке жестов (S114, T109t4): колонка 5 ряда 1 —
        /// «Покажите рукой на точки и держите, пока не заполнится кольцо» (0,03 высоты площади,
        /// полужирный; T110s3), счётчик (0,023) и результат; колонка 5 ряда 2 — «Позже» размером
        /// в ячейку, цель жеста. Без экрана сцены (S114, T110b): «Экран телевизора ещё не
        /// настроен» и вторая строка, счётчик и результат пусты. При ошибке выше допуска
        /// (S114, T110s3) — те же кнопки «Настроить сцену» и «Позже» с ответом головой (S121).</summary>
        private void RebuildSceneCheck()
        {
            HeadAnswer = (null, null); // обычная проверка точками вопроса не задаёт (S121, T110b)
            void Skip()
            {
                SceneCheckSkipped?.Invoke(); // покачивание «Позже»: пропуск проверки без записи (S114)
            }

            void OpenSetup()
            {
                SceneSetupRequested?.Invoke(); // кивок «Настроить сцену»: та же полная настройка (S116)
            }

            // поле содержания рамки (T110y3b): макет телевизора в левых трёх слотах, тексты
            // задания в правых двух; полоса — «Позже», при вопросе «Настроить сцену» и «Позже»
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneCheckScreen.Parent, contentPanel))
            {
                (sceneCheckScreen.Parent as Panel)?.Children.Remove(sceneCheckScreen);
            }

            contentPanel.Children.Add(sceneCheckScreen);
            ApplySceneFieldColumns(sceneCheckScreen, 3);
            for (var i = sceneCheckScreen.Children.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(sceneCheckScreen.Children[i], sceneCheckViewHost))
                {
                    sceneCheckScreen.Children.RemoveAt(i); // прежний текстовый столбец: макет остаётся
                }
            }

            var info = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false, // тексты целей жеста не создают
            };
            sceneCheckHint = GameStyle.MakeText(
                sceneCheckNoScreen ? "Экран телевизора ещё не настроен" : SceneCheckHoldHint,
                sceneCheckHintPx, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            sceneCheckHint.TextWrapping = TextWrapping.Wrap;
            info.Children.Add(sceneCheckHint);
            if (sceneCheckNoScreen)
            {
                var second = GameStyle.MakeText(
                    "Настройте его один раз рукой, это займёт пару минут",
                    sceneCheckInfoPx, GameStyle.Solid(GameStyle.DimColor));
                second.TextWrapping = TextWrapping.Wrap;
                second.Margin = new Thickness(0, 8, 0, 0);
                info.Children.Add(second);
            }

            sceneCheckCounter = GameStyle.MakeText(string.Empty, sceneCheckInfoPx, GameStyle.Solid(GameStyle.DimColor));
            sceneCheckCounter.Margin = new Thickness(0, 8, 0, 0);
            info.Children.Add(sceneCheckCounter);
            sceneCheckResult = GameStyle.MakeText(string.Empty, sceneCheckInfoPx, GameStyle.Solid(GameStyle.TextColor));
            sceneCheckResult.TextWrapping = TextWrapping.Wrap;
            sceneCheckResult.Margin = new Thickness(0, 16, 0, 0);
            info.Children.Add(sceneCheckResult);
            Grid.SetColumn(info, 2); // правый блок поля: два слота (T110y3b)
            sceneCheckScreen.Children.Add(info);
            if (ReferenceEquals(sceneCheckViewHost.Parent, sceneCheckScreen))
            {
                Grid.SetColumn(sceneCheckViewHost, 0); // левые три слота под макет (T110y3b)
            }

            sceneCheckSetupButton = null;
            sceneCheckLaterButton = null;
            if (sceneCheckNoScreen || sceneCheckOverTolerance)
            {
                SetBand(false,
                    new BandItem("Настроить сцену", CommandKind.Press, Targets.SceneSetupRequested),
                    new BandItem("Позже", CommandKind.Press, Targets.SceneCheckSkipped));
                sceneCheckSetupButton = FindBandButton("Настроить сцену");
                sceneCheckLaterButton = FindBandButton("Позже");
                // вопрос «настроить сцену?»: кивок — настроить, покачивание — позже
                // (S114, S121, T110b; при ошибке выше допуска — T110s3)
                HeadAnswer = (OpenSetup, Skip);
            }
            else
            {
                SetBand(false, new BandItem("Позже", CommandKind.Press, Targets.SceneCheckSkipped));
                sceneCheckLaterButton = FindBandButton("Позже");
            }
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s;
        /// сетка жестов T109t4): макет телевизора 16:9 на колонках 1-4 от ряда 1 до ряда 2,
        /// тексты и «Позже» в колонке 5; шапка общая.</summary>
        private readonly Grid sceneCheckScreen = new Grid { Visibility = Visibility.Collapsed };
        /// <summary>Счётчик точек быстрой проверки: «1 из 3»; вне проверки пусто.</summary>
        private TextBlock sceneCheckCounter = new TextBlock();
        /// <summary>Строка результата быстрой проверки: средняя ошибка и вердикт.</summary>
        private TextBlock sceneCheckResult = new TextBlock();
        /// <summary>Подсказка «Покажите рукой на точки и держите, пока не заполнится кольцо»
        /// в колонке 5 ряда 1 (T109t4; полный текст — T110s3).</summary>
        private TextBlock sceneCheckHint = new TextBlock();
        /// <summary>Область макета проверки: колонки 1-4 от ряда 1 до ряда 2; размер макета
        /// ведёт UpdateSceneCheckMockSize.</summary>
        private Grid sceneCheckViewHost = new Grid();
        /// <summary>Подсвеченная точка в долях макета (S114): запоминается, чтобы пересчитать
        /// позицию при смене размера макета (T109t4).</summary>
        private double sceneCheckPointU = 0.5;
        private double sceneCheckPointV = 0.5;
        /// <summary>Кнопка «Позже» колонки 5 ряда 2 (S114): размером в ячейку, цель жеста.</summary>
        private Button? sceneCheckLaterButton;
        /// <summary>Кнопка «Настроить сцену» колонки 4 ряда 2 в состоянии «экрана сцены нет»
        /// (S114, T110b): размером в ячейку, цель жеста; вне этого состояния null.</summary>
        private Button? sceneCheckSetupButton;
        /// <summary>Экран проверки в состоянии «экрана сцены нет» (S114, T110b): истина —
        /// предложение «Настроить сцену»/«Позже» с ответом головой; ложь — проверка точками.</summary>
        private bool sceneCheckNoScreen;
        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (S114, T110s3): истина —
        /// те же кнопки «Настроить сцену»/«Позже» и ответ головой, что без экрана; тексты
        /// подсказки, счётчика и результата проверки остаются.</summary>
        private bool sceneCheckOverTolerance;
        /// <summary>Заполнение кольца удержания проверки (S114, T110s3): дуга растёт с
        /// накоплением, наружный диаметр 48 пикселей; геометрию строит ApplySceneCheckRing.</summary>
        private readonly Path sceneCheckRing = new Path
        {
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };
        /// <summary>Доля заполнения кольца удержания из последнего SetSceneCheckHold, 0..1 (S114, T110s3).</summary>
        private double sceneCheckRingProgress;
        /// <summary>Подсказка предложения без экрана в строке состояния (specs/player/trial-labels.md,
        /// «Ответ головой…», S121, T110b).</summary>
        internal const string SceneCheckNoScreenHint = "Кивните: настроить. Покачайте головой: позже";
    }
}
