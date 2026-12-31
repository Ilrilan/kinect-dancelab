// T111f8l: проверка чистого текста строки состояния StatusTexts.Resolve (вынесен из
// PreGameChrome.cs, словарь specs/player/labels.md): непустое сообщение экрана
// проходит как есть, пустое на экране рамки показывает подсказку жестов, вне рамки
// пусто значит пусто, шаг показов полной настройки пустое не заменяет, шаг места —
// слова про руку. Без окна и без STA — чистая функция.

using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Текст строки состояния (T111f8l): таблица Resolve по состоянию вида
    /// (текущий экран, шаг полной настройки, признак рамки, способы подтверждения).</summary>
    public class StatusTextsTests
    {
        /// <summary>Непустое сообщение проходит как есть; пустое на экране рамки — подсказка
        /// жестов; вне рамки пусто значит пусто; шаг показов — пустое остаётся пустым
        /// (T110y3f); шаг места — слова про руку со словом про голос (S128, S84, T112z-e3-a-b).</summary>
        [Fact]
        public void Resolve_BandHintAndPassThrough()
        {
            var hint = GestureHints.HintTextFor(PreGameScreen.Menu, ConfirmMethods.All);
            Assert.Equal("сообщение экрана",
                StatusTexts.Resolve("сообщение экрана", PreGameScreen.Menu, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal(hint,
                StatusTexts.Resolve(string.Empty, PreGameScreen.Menu, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal(string.Empty,
                StatusTexts.Resolve(string.Empty, PreGameScreen.Menu, SceneSetupStep.Diagonal, false, ConfirmMethods.All));
            Assert.Equal(string.Empty,
                StatusTexts.Resolve(string.Empty, PreGameScreen.SceneSetup, SceneSetupStep.Points, true, ConfirmMethods.All));
            Assert.Equal("Рука: наведите на кнопку · Голос: назовите команду",
                StatusTexts.Resolve(string.Empty, PreGameScreen.SceneSetup, SceneSetupStep.Place, true, ConfirmMethods.All));
        }
    }
}
