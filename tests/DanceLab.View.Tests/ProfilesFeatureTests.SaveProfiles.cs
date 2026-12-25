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
        /// <summary>Хранилище не записалось: строка статуса с путём файла, исключение не выходит наружу (S68).</summary>
        [Fact]
        public void SaveProfiles_Failure_ReportsStatus()
        {
            feature.profiles = new ProfileStoreState(new[] { NewProfile("Аня") }, null);
            // Save создаёт каталог сам, поэтому ломается на недопустимом символе пути (S68);
            // путь собирается конкатенацией, чтобы сам тест не валидировал его
            feature.profilesPath = root + Path.DirectorySeparatorChar + "bad|name" + Path.DirectorySeparatorChar + "profiles.json";

            feature.SaveProfiles();

            Assert.Single(card.StatusCalls);
            Assert.Contains("bad|name", card.StatusCalls[0]);
            Assert.False(File.Exists(feature.profilesPath));
        }
    }
}
