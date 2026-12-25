// T111f5b: безоконная проверка фичи профилей (specs/player/trial-architecture.md, раздел «Фичи»,
// «Шаблон выноса фичи», п. 6): фича с подставными поверхностями — записывающие заглушки вида и
// окна; после метода фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми
// аргументами и состояние фичи изменилось как в сегодняшнем коде. Методы, работающие с
// медиа, устройствами и таймерами, без окна не проверяются: члены окна подставлены заглушками,
// журнал null (строка журнала «профили сохранены» не пишется и не проверяется), файл хранилища —
// во временном каталоге. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ProfilesFeatureTests : IDisposable
    {
        /// <summary>«Удалить»: история удаляется вместе с профилем, профиль исчезает, состав и шапка
        /// обновляются без перехода (S67, trial-history S4).</summary>
        [Fact]
        public void DeleteProfile_RemovesProfileAndDeletesHistory()
        {
            var anya = NewProfile("Аня");
            var guest = NewProfile("Гость");
            feature.profiles = new ProfileStoreState(new[] { anya, guest }, anya.Id);

            feature.DeleteProfile(guest.Id);

            Assert.Equal(new[] { guest.Id }, host.HistoryActions.DeleteHistoryFileCalls);
            Assert.Equal(new[] { anya }, feature.profiles.Profiles);
            Assert.Equal(anya.Id, feature.profiles.CurrentId); // текущий не менялся
            Assert.Single(view.SetProfilesCalls);
            Assert.Empty(view.ShowCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }
    }
}
