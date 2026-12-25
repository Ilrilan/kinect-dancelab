// T111f8pgs2: проверка типа SceneSetupStepTexts (вынесен из PreGameChrome.SceneSetup.cs):
// подсказка, счётчик, строка прохода, результат и панель места пишут свои тексты и хранят
// последние значения, пустая строка прячет, строка состояния идёт делегатом или в подпись
// шага показов по маршруту. Без окна, WPF-элементы в STA-потоке.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тексты шагов полной настройки (T111f8pgs2): запись в свои TextBlock'и,
    /// хранение последних текстов и маршрут строки состояния.</summary>
    public class SceneSetupStepTextsTests
    {
        /// <summary>Элементы класса-держателя и журнал строки состояния-делегата.</summary>
        private sealed class Host
        {
            public readonly TextBlock Hint = new TextBlock();
            public readonly TextBlock Counter = new TextBlock();
            public readonly TextBlock PassLine = new TextBlock();
            public readonly TextBlock PointLine = new TextBlock();
            public readonly TextBlock Result = new TextBlock();
            public readonly TextBlock PlaceTitle = new TextBlock();
            public readonly TextBlock PlaceRemaining = new TextBlock();
            public readonly List<string> StatusLines = new List<string>();
            public PreGameScreen Screen = PreGameScreen.SceneSetup;
            public PreGameChrome.SceneSetupStep Step = PreGameChrome.SceneSetupStep.Points;

            public SceneSetupStepTexts Build() => new SceneSetupStepTexts(
                Hint, Counter, PassLine, PointLine, Result, PlaceTitle, PlaceRemaining,
                () => Screen, () => Step, text => StatusLines.Add(text));
        }

        /// <summary>Подсказка пишется в свой TextBlock и хранится (S112, T109t2).</summary>
        [Fact]
        public void SetSceneSetupHint_WritesElementAndStoresText()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupHint("Выберите диагональ телевизора");
                Assert.Equal("Выберите диагональ телевизора", host.Hint.Text);
                Assert.Equal("Выберите диагональ телевизора", texts.SceneSetupHintText);
                texts.SetSceneSetupHint(null!); // null превращается в пустую строку
                Assert.Equal(string.Empty, texts.SceneSetupHintText);
            });
        }

        /// <summary>Счётчик форматируется как «N из M», shown 0 — пусто (S112, T110s2).</summary>
        [Fact]
        public void SetSceneSetupCounter_FormatsCounter()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupCounter(2, 5);
                Assert.Equal("2 из 5", host.Counter.Text);
                Assert.Equal("2 из 5", texts.SceneSetupCounterText);
                texts.SetSceneSetupCounter(0, 5);
                Assert.Equal(string.Empty, texts.SceneSetupCounterText);
            });
        }

        /// <summary>Строка прохода: пустая строка прячет, непустая показывает (S113, T110s2).</summary>
        [Fact]
        public void SetSceneSetupPassLine_TogglesVisibility()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupPassLine(string.Empty);
                Assert.Equal(Visibility.Collapsed, host.PassLine.Visibility);
                texts.SetSceneSetupPassLine("Круг 1 из 2 · место");
                Assert.Equal("Круг 1 из 2 · место", host.PassLine.Text);
                Assert.Equal(Visibility.Visible, host.PassLine.Visibility);
                Assert.Equal("Круг 1 из 2 · место", texts.SceneSetupPassLineText);
            });
        }

        /// <summary>Результат: пустая строка прячет, непустая показывает (S112, T109t2).</summary>
        [Fact]
        public void SetSceneSetupResult_TogglesVisibility()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupResult(string.Empty);
                Assert.Equal(Visibility.Hidden, host.Result.Visibility);
                texts.SetSceneSetupResult("Принято");
                Assert.Equal("Принято", host.Result.Text);
                Assert.Equal(Visibility.Visible, host.Result.Visibility);
                Assert.Equal("Принято", texts.SceneSetupResultText);
            });
        }

        /// <summary>Панель места пишет заголовок и вторую строку (S128, T110af3a).</summary>
        [Fact]
        public void SetSceneSetupPlaceHint_WritesPlacePanelTexts()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 12 см");
                Assert.Equal("Сместитесь на шаг влево", host.PlaceTitle.Text);
                Assert.Equal("Осталось 12 см", host.PlaceRemaining.Text);
                Assert.Equal("Сместитесь на шаг влево", texts.SceneSetupPlaceTitleText);
                Assert.Equal("Осталось 12 см", texts.SceneSetupPlaceRemainingText);
                texts.SetSceneSetupPlaceHint(null!, null!); // null превращается в пустые строки
                Assert.Equal(string.Empty, texts.SceneSetupPlaceTitleText);
                Assert.Equal(string.Empty, texts.SceneSetupPlaceRemainingText);
            });
        }

        /// <summary>Строка состояния: на шаге показов идёт в подпись колонки, иначе делегату
        /// строки состояния окна (S112, T110s2; T110y3b).</summary>
        [Fact]
        public void SetSceneSetupStatus_RoutesToPointLineOrStatusLine()
        {
            StaRunner.Run(() =>
            {
                var host = new Host();
                var texts = host.Build();
                texts.SetSceneSetupStatus("Точка 1 из 5");
                Assert.Equal("Точка 1 из 5", host.PointLine.Text);
                Assert.Equal(Visibility.Visible, host.PointLine.Visibility);
                Assert.Equal("Точка 1 из 5", texts.SceneSetupPointLineText);
                Assert.Empty(host.StatusLines);

                host.Step = PreGameChrome.SceneSetupStep.Diagonal;
                texts.SetSceneSetupStatus("Кивните или нажмите «Дальше»");
                Assert.Equal("Точка 1 из 5", host.PointLine.Text); // подпись шага показов не тронута
                Assert.Equal(new[] { "Кивните или нажмите «Дальше»" }, host.StatusLines.ToArray());
            });
        }
    }
}
