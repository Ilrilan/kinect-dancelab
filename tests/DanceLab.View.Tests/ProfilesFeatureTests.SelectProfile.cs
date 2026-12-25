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
        /// <summary>«Выбрать»: профиль становится текущим, дата использования обновляется, библиотека
        /// открывается заново (S67); мерки входа нет — версии не добавляются (S61).</summary>
        [Fact]
        public void SelectProfile_MakesCurrentAppliesAndOpensMenu()
        {
            var anya = NewProfile("Аня");
            var guest = NewProfile("Гость");
            feature.profiles = new ProfileStoreState(new[] { anya, guest }, anya.Id);
            host.TutorialActions.TutorialDueResult = false;

            feature.SelectProfile(guest.Id);

            Assert.Equal(guest.Id, feature.profiles.CurrentId);
            Assert.True(feature.profiles.Profiles.Single(p => p.Id == guest.Id).LastUsedUtc >= guest.LastUsedUtc);
            Assert.Equal(guest.Id, feature.appliedProfileId);
            Assert.Equal(1, attempt.ResetBodyCalibrationCalls); // смена текущего сбрасывает калибровку (S67)
            Assert.Equal(1, host.LoginActions.LoginMeasuresCalls);
            Assert.Equal(1, host.TutorialActions.TutorialDueCalls);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.Equal(2, feature.profiles.Profiles.Count); // состав не менялся
        }
    }
}
