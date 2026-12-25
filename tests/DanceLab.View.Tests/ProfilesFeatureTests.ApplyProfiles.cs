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
        /// <summary>Обучение пора (S80): после входа под профилем открывается обучение, а не меню.</summary>
        [Fact]
        public void ApplyProfiles_TutorialDue_OpensTutorial()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, anya.Id);
            host.TutorialActions.TutorialDueResult = true;

            feature.ApplyProfiles(openLibrary: true);

            Assert.Equal(anya.Id, feature.appliedProfileId);
            Assert.Equal(1, host.TutorialActions.OpenTutorialCalls);
            Assert.Empty(view.ShowCalls); // переход в меню не делается: открыт обучение (S80)
        }
    }
}
