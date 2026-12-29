using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ViewsFeatureTests
    {
        [Fact]
        public void SetViewsCount_SameCount_KeepsLayout_SavesAppearance()
        {
            var (feature, host, _, preGame, card, _, media) = Make();
            host.UiMode = UiMode.Debug;
            feature.SetViewCount(1); // установщик свойства ViewCount снят (T112a8-b): число пишется методом
            feature.SecondViewCamera = "c02"; // состояние ракурсов теперь во фиче: было умолчанием заглушки окна
            host.AppearancePath = Path.Combine(root, "appearance.json");

            feature.SetViewsCount(1); // число ракурсов не меняется: носитель второго вида не трогается

            Assert.Contains("ApplyVideoLayout", media.Calls); // видимость панели согласована (поверхность носителей T111f5b3-2)
            Assert.Empty(card.Calls); // сохранение удалось без сообщений (строка состояния — поверхность карточки)
            Assert.True(File.Exists(host.AppearancePath)); // выбор сохранён в хранилище сразу (S130)
            Assert.Contains("SetViewsState 1 c02", preGame.Calls);
            Assert.Equal(1, feature.ViewCount);
        }

        /// <summary>Условие строки «ракурс доступен» (B5): зеркалит охранные возвраты SwitchAngle
        /// по тем же данным: пустой код — нет; запись без видео — всегда; нет текущего файла — нет;
        /// текущий ракурс — да (выбор закрывает экраны, S55); файла другого ракурса нет — нет,
        /// есть — да. Ничего не меняет.</summary>
        [Fact]
        public void AngleAvailable_MirrorsSwitchAngleGuards()
        {
            var (feature, host, game, _, _, attempt, _) = Make();

            Assert.False(feature.AngleAvailable(string.Empty)); // пустой код: нет

            host.VideoOk = false;
            Assert.True(feature.AngleAvailable("c05")); // запись без видео: всегда

            host.VideoOk = true;
            Assert.False(feature.AngleAvailable("c05")); // нет текущего файла: нет

            var dir = Path.Combine(root, "rec");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "mXX1_c05_video.mp4");
            File.WriteAllText(file, "x"); // файл текущего ракурса
            host.CurrentVideoFile = file;

            Assert.True(feature.AngleAvailable("c05")); // текущий ракурс: да
            Assert.False(feature.AngleAvailable("c09")); // файла другого ракурса нет: нет

            File.WriteAllText(Path.Combine(dir, "mXX1_c09_video.mp4"), "x");
            Assert.True(feature.AngleAvailable("c09")); // файл другого ракурса есть: да

            Assert.Empty(game.Calls); // условие только читает: вид не трогается
            Assert.Empty(attempt.Calls); // экраны ракурсов не закрываются
        }
    }
}