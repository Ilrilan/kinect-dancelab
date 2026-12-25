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
        /// <summary>«Сохранить» карточки без мерок входа: новый профиль становится текущим,
        /// калибровка сбрасывается, обучение не пора — открывается главное меню (S67, S80, S140).</summary>
        [Fact]
        public void CreateProfile_Solo_MakesCurrentAppliesAndOpensMenu()
        {
            host.TutorialActions.TutorialDueResult = false;

            feature.CreateProfile("Тест", "#7FD3FF");

            var store = feature.profiles;
            Assert.Single(store.Profiles);
            Assert.Equal("Тест", store.Profiles[0].Name);
            Assert.Equal("#7FD3FF", store.Profiles[0].ColorHex);
            Assert.Empty(store.Profiles[0].Versions); // мерок входа не было (S61)
            Assert.Equal(store.Profiles[0].Id, store.CurrentId);
            Assert.Equal(store.CurrentId, feature.appliedProfileId); // смена текущего применена (S67, T71)
            Assert.Equal(1, attempt.ResetBodyCalibrationCalls); // сброс калибровки — поверхность хода танца (T111f5b3-2)
            Assert.Equal(1, host.TutorialActions.TutorialDueCalls);
            Assert.Equal(0, host.TutorialActions.OpenTutorialCalls);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.ShowCalls);
            Assert.Single(view.SetProfilesCalls);
            Assert.True(File.Exists(feature.profilesPath)); // хранилище записано (S68)
            Assert.Empty(card.StatusCalls); // строка состояния — поверхность карточки (T111f5b3-2)
        }

        /// <summary>После ритуала на входе мерки входа дописываются версией нового профиля (S61).</summary>
        [Fact]
        public void CreateProfile_WithLoginMeasures_AppendsVersion()
        {
            host.LoginActions.LoginMeasuresResult = new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 0);

            feature.CreateProfile("Тест", "#7FD3FF");

            var profile = feature.profiles.Profiles.Single();
            Assert.Single(profile.Versions);
            Assert.Equal(1.70, profile.Versions[0].HeightM, 9);
            Assert.Equal(1, host.LoginActions.LoginMeasuresCalls);
        }

        /// <summary>Профиль для места входа вдвоём: попадает в хранилище и закрепляется за местом,
        /// окно возвращается на вход вдвоём, текущий и appliedProfileId не меняются (T107c2, T107c3).</summary>
        [Fact]
        public void CreateProfile_DuoSlot_BindsToSlotAndReturnsLogin()
        {
            feature.duoSlotCreating = 1;
            var before = feature.profiles.CurrentId;

            feature.CreateProfile("Гость", "#FFD37F");

            Assert.Null(feature.duoSlotCreating); // режим создания снят
            Assert.Equal(new[] { false }, view.DuoCreateModeCalls);
            var duo = feature.profiles.Profiles.Single();
            Assert.Equal("Гость", duo.Name);
            Assert.NotNull(feature.duoSlotProfiles[1]);
            Assert.Equal(duo.Id, feature.duoSlotProfiles[1]!.Id);
            Assert.Null(feature.duoSlotProfiles[0]);
            Assert.False(feature.duoSoloAsked[1]); // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
            Assert.Equal(1, host.LoginActions.UpdateDuoLoginPanelCalls);
            Assert.Equal(new[] { PreGameScreen.Login }, view.ShowCalls);
            Assert.Equal(before, feature.profiles.CurrentId); // правое место: текущим не становится (T107c2)
            Assert.Null(feature.appliedProfileId);
            Assert.Equal(0, attempt.ResetBodyCalibrationCalls);
            Assert.True(File.Exists(feature.profilesPath));
        }
    }
}
