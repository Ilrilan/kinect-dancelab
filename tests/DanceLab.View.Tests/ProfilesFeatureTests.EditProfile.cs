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
        /// <summary>«Изменить»: имя и цвет правятся, список в вид, переходов и сброса калибровки нет (S67).</summary>
        [Fact]
        public void EditProfile_ChangesNameAndColorWithoutNavigation()
        {
            var anya = NewProfile("Аня");
            feature.profiles = new ProfileStoreState(new[] { anya }, anya.Id);
            feature.appliedProfileId = anya.Id;

            feature.EditProfile(anya.Id, "Аня Б", "#00FFAA");

            var profile = feature.profiles.Profiles.Single();
            Assert.Equal("Аня Б", profile.Name);
            Assert.Equal("#00FFAA", profile.ColorHex);
            Assert.Equal(anya.Id, feature.profiles.CurrentId); // текущий не менялся
            Assert.Single(view.SetProfilesCalls);
            Assert.Empty(view.ShowCalls); // openLibrary: false — переходов нет
            Assert.Equal(0, attempt.ResetBodyCalibrationCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }
    }
}
