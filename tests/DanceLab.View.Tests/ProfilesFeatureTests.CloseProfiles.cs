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
        /// <summary>«Назад» на экране профиля без перезаписи мерок: возврат на экран, откуда открыты
        /// профили, режимы мест входа вдвоём сняты (S67, T107c2, T107c3).</summary>
        [Fact]
        public void CloseProfiles_ReturnsToReturnScreenAndClearsDuoState()
        {
            view.ProfileReturnScreen = PreGameScreen.Records;
            feature.duoSlotChoosing = 0;
            feature.duoSlotCreating = 1;

            feature.CloseProfiles();

            Assert.Null(feature.remeasureProfileId);
            Assert.Null(feature.duoSlotChoosing);
            Assert.Null(feature.duoSlotCreating);
            Assert.Equal(new[] { false }, view.DuoCreateModeCalls);
            Assert.Equal(new[] { PreGameScreen.Records }, view.ShowCalls); // preGame.ProfileReturnScreen
            Assert.Equal(0, host.LoginActions.UpdateDuoLoginPanelCalls);
        }

        /// <summary>«Отмена» перезаписи мерок: возврат на экран профиля без записи (S67).</summary>
        [Fact]
        public void CloseProfiles_WithRemeasure_ReturnsToProfileScreen()
        {
            view.ProfileReturnScreen = PreGameScreen.Menu;
            feature.remeasureProfileId = "abc";

            feature.CloseProfiles();

            Assert.Null(feature.remeasureProfileId);
            Assert.Equal(new[] { PreGameScreen.Profile }, view.ShowCalls);
        }
    }
}
