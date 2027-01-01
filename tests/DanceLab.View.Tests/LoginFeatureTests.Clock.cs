// T112s-a9 (вторая правка по ревью): тест проводки часов фичи входа. Окно передаёт часы
// окна в конструктор LoginFeature (MainWindow.Login.cs:41), фича хранит их в собственном
// свойстве Clock и читает оттуда при EnterAs (WithLastUsed). Тест умеет падать: если
// конструктор перестанет присваивать Clock, свойство останется на SystemClock.Instance.
// StubView собирает WPF-элементы, поэтому в среде без WPF тест красный средово.
using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Проводка часов фичи входа (T112s-a9): переданные часы доходят до свойства
    /// Clock самой фичи, а не только до шага входа.</summary>
    public partial class LoginFeatureTests
    {
        [Fact]
        public void LoginFeature_FakeClock_KeepsWiredClock()
        {
            var clock = new FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));
            var host = new StubHost { LastRitualState = Waiting() };
            var view = new StubView();
            var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions, host.Flow, clock);

            Assert.Same(clock, feature.Clock); // фича хранит переданные часы, а не умолчание
        }
    }
}
