// SecondViewCarrierEndTests.cs — ветка конца второго носителя без окна (дополнение ревью
// T112s-c6d): UpdateSecondView играет второй носитель, пока тот не у конца своего файла
// (S131), и не пускает у конца. HasDuration/Position/Duration задаёт тест на StubCarrierView;
// оба утверждения умеют падать. Отдельный файл — правило размеров (200 строк кода):
// в SecondViewControllerTests.cs места нет. С T112s-c6b панель и видимость — заглушка
// StubSecondSceneView, элементов WPF нет и StaRunner не нужен: факт зелёный на этой машине.

using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Ведение второго вида у конца файла (S131): не у конца — Play, у конца —
    /// без Play (заглушка пишет журнал, HasDuration задаёт тест).</summary>
    public class SecondViewCarrierEndTests
    {
        [Fact]
        public void UpdateSecondView_NotAtEnd_Plays_AtEnd_StaysQuiet()
        {
            var host = new ViewsPaneHost();
            var view = new StubSecondSceneView();
            var media = new FakeMedia();
            var controller = new SecondViewController(host, view, () => media);
            controller.ViewCount = 2;
            host.VideoOk = true;
            host.MediaOk = true;
            host.Media2Ok = true;
            host.Paused = false;
            host.MusicEnded = false;
            host.CurrentVideoFile = "v.mp4";
            host.CurrentVideoFile2 = "v2.mp4";
            view.SecondViewVisible = true; // панель второго вида показана (заглушка, T112s-c6b)
            view.ViewsVisible = true;
            view.DuoViewsVisible = false;
            var carrier = (StubCarrierView)host.Media;
            var second = (StubCarrierView)host.Media2;
            second.HasDurationValue = true;
            carrier.PositionValue = TimeSpan.FromSeconds(1);
            second.PositionValue = TimeSpan.FromSeconds(1);
            second.DurationValue = TimeSpan.FromSeconds(100); // не у конца
            controller.UpdateSecondView();
            Assert.Contains("Play", second.Calls); // носитель идёт — второй играет (S131)
            second.Calls.Clear();
            second.DurationValue = TimeSpan.FromSeconds(1); // у конца: позиция в последних 200 мс
            controller.UpdateSecondView();
            Assert.DoesNotContain("Play", second.Calls); // у конца своего файла стоит (S131)
        }
    }
}
