// PreGameChrome.SceneCheck.cs — сцена: быстрая проверка (макет 16:9, точки, кольцо удержания, «Позже»).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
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

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: сцена: быстрая проверка (макет 16:9, точки, кольцо удержания, «Позже») (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ISceneCheckView
    {
        /// <summary>Корень экрана быстрой проверки сцены (specs/player/scene.md, S114, T109s) —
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
        public Rect SceneCheckViewRect() => SceneCheckViewRects.Of(sceneCheckView, root);
        /// <summary>Видимость точки показа макета (ux-scene, замечание 4, T112z-e3-b):
        /// на вопросе без сцены скрыта — проверяет тест (T112z-e3-b-b).</summary>
        internal Visibility SceneCheckPointVisibility => sceneCheckMockView.Point.Visibility;
        /// <summary>Видимость контура кольца макета (ux-scene, замечание 4, T112z-e3-b):
        /// на вопросе без сцены скрыт — проверяет тест (T112z-e3-b-b).</summary>
        internal Visibility SceneCheckRingTrackVisibility => sceneCheckMockView.RingTrack.Visibility;
        /// <summary>Ход быстрой проверки (specs/player/scene.md, S114, T109s): показанная точка
        /// с единицы (итог — 0, счётчик пуст), всего точек и строка результата.</summary>
        public void SetSceneCheck(int shown, int total, string result)
        {
            sceneCheckCounter.Text = shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            sceneCheckResult.Text = result;
        }
        /// <summary>Экран проверки в состоянии «экрана сцены нет» (specs/player/scene.md,
        /// S114, T110b): истина — предложение «Настроить сцену»/«Позже» (S121); ложь — обычная
        /// проверка точками. Показанный экран перестраивается сразу, строка состояния зовёт
        /// ответить кивком и покачиванием, их ведут строки шагов. Предложение без экрана
        /// заменяет состояние «ошибка выше допуска» (T110s3).</summary>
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
            MockLayout.ApplyRing(sceneCheckPointU, sceneCheckPointV, sceneCheckRingProgress);
        }
        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (specs/player/scene.md,
        /// S114, T110s3): те же кнопки «Настроить сцену»/«Позже» (S121), что на варианте без
        /// экрана; подсказка, счётчик и результат проверки остаются. Показанный экран
        /// перестраивается сразу, строка состояния зовёт ответить кивком и покачиванием,
        /// их ведут строки шагов.</summary>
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
            MockLayout.ApplyPoint(u, v, sceneCheckRingProgress);
        }
        /// <summary>Размер макета проверки (T109t4): наибольший прямоугольник 16:9 области
        /// колонок 1-4 от ряда 1 до ряда 2; рамка акцентная 2 пикселя, точка пересчитывается.
        /// Разметка вынесена в SceneCheckMockLayout (T111f8sl31); зовут ChromeGridMetrics.cs
        /// (размеры по окну, T111f8pg6) и конструктор класса.</summary>
        internal void UpdateSceneCheckMockSize() => MockLayout.ApplyMockSize( // internal: ChromeGridMetrics (T111f8pg6)
            sceneCheckPointU, sceneCheckPointV, sceneCheckRingProgress);
        /// <summary>Экран быстрой проверки в сетке жестов (S114, T109t4): колонка 5 ряда 1 —
        /// «Покажите рукой на точки и держите, пока не заполнится кольцо» (0,03 высоты площади,
        /// полужирный; T110s3), счётчик (0,023) и результат; колонка 5 ряда 2 — «Позже» размером
        /// в ячейку, цель жеста. Без экрана сцены (S114, T110b): «Экран телевизора ещё не
        /// настроен» и вторая строка, счётчик и результат пусты. При ошибке выше допуска
        /// (S114, T110s3) — те же кнопки «Настроить сцену» и «Позже» (S121), их ведут
        /// строки шагов.</summary>
        private void RebuildSceneCheck()
        {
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
            // подсвеченная точка показа на вопросе без сцены не рисуется (ux-scene,
            // замечание 4, T112z-e3-b): шаг NoScreen показ не принимает, клетки
            // SceneCheckPoint в строке шага нет (specs/player/scene.md, S114)
            var showPoint = !sceneCheckNoScreen;
            sceneCheckMockView.Point.Visibility = showPoint ? Visibility.Visible : Visibility.Hidden;
            sceneCheckMockView.RingTrack.Visibility = showPoint ? Visibility.Visible : Visibility.Hidden;
            if (sceneCheckNoScreen || sceneCheckOverTolerance)
            {
                band.SetBand(false,
                    new BandItem("Настроить сцену", CommandKind.Press, Targets.SceneSetupRequested),
                    new BandItem("Позже", CommandKind.Press, Targets.SceneCheckSkipped));
                sceneCheckSetupButton = band.FindBandButton("Настроить сцену");
                sceneCheckLaterButton = band.FindBandButton("Позже");
                // вопрос «настроить сцену?»: кивок — Confirm «Настроить сцену», покачивание —
                // Cancel «Позже», их ведут строки шагов (S114, S121, T110b; при ошибке
                // выше допуска — T110s3)
            }
            else
            {
                band.SetBand(false, new BandItem("Позже", CommandKind.Press, Targets.SceneCheckSkipped));
                sceneCheckLaterButton = band.FindBandButton("Позже");
            }
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран быстрой проверки сцены (specs/player/scene.md, S114, T109s;
        /// сетка жестов T109t4): макет телевизора 16:9 на колонках 1-4 от ряда 1 до ряда 2,
        /// тексты и «Позже» в колонке 5; шапка общая.</summary>
        internal readonly Grid sceneCheckScreen = new Grid { Visibility = Visibility.Collapsed }; // internal: ChromeGridMetrics (T111f8pg6)
        /// <summary>Счётчик точек быстрой проверки: «1 из 3»; вне проверки пусто.</summary>
        internal TextBlock sceneCheckCounter = new TextBlock(); // internal: ChromeGridMetrics (T111f8pg6)
        /// <summary>Строка результата быстрой проверки: средняя ошибка и вердикт.</summary>
        internal TextBlock sceneCheckResult = new TextBlock(); // internal: ChromeGridMetrics (T111f8pg6)
        /// <summary>Подсказка «Покажите рукой на точки и держите, пока не заполнится кольцо»
        /// в колонке 5 ряда 1 (T109t4; полный текст — T110s3).</summary>
        internal TextBlock sceneCheckHint = new TextBlock(); // internal: ChromeGridMetrics (T111f8pg6)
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
        /// предложение «Настроить сцену»/«Позже»; ложь — проверка точками.</summary>
        private bool sceneCheckNoScreen;
        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (S114, T110s3): истина —
        /// те же кнопки «Настроить сцену»/«Позже», что без экрана; тексты подсказки,
        /// счётчика и результата проверки остаются.</summary>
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
        /// <summary>Подсказка предложения без экрана в строке состояния (specs/player/labels.md,
        /// «Ответ головой…», S121, T110b).</summary>
        internal const string SceneCheckNoScreenHint = "Кивните: настроить. Покачайте головой: позже";

        // --- T111f8sl31: разметка макета вынесена в SceneCheckMockLayout, элементы и состояние передаются параметрами ---
        /// <summary>Разметка макета проверки: рамка 16:9, точка, кольцо удержания; создаётся
        /// при первом обращении — инициализатор поля не может ссылаться на поля экземпляра.</summary>
        private SceneCheckMockLayout MockLayout => mockLayout ??= new SceneCheckMockLayout(
            sceneCheckView, sceneCheckViewHost, sceneCheckMockView.Frame, sceneCheckMockView.Point, sceneCheckMockView.RingTrack, sceneCheckRing);
        /// <summary>Отложенный экземпляр разметки макета проверки (T111f8sl31).</summary>
        private SceneCheckMockLayout? mockLayout;
    }
}
