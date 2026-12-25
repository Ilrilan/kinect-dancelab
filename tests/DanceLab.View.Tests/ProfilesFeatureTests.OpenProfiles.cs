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
    /// <summary>Фича профилей, без окна: создание, выбор, правка, удаление, закрытие,
    /// сохранение, места входа вдвоём (S67, S61, T107c2, T110aa).</summary>
    public partial class ProfilesFeatureTests : IDisposable
    {
        /// <summary>Профили открываются: список в вид, история читается окном, экран профилей (S67, T103d2a).</summary>
        [Fact]
        public void OpenProfiles_ShowsProfilesAndEnsuresHistory()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, null);

            feature.OpenProfiles();

            Assert.Equal(1, host.HistoryActions.EnsureHistoryCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.Equal(feature.profiles, view.SetProfilesCalls[0]);
            Assert.Equal(new[] { PreGameScreen.Profiles }, view.ShowCalls);
            Assert.Equal(0, host.TutorialActions.OpenTutorialCalls);
        }
    }
}
