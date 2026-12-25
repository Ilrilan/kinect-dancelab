// T111f5b: фича входа без окна (specs/player/architecture.md, шаблон выноса, пункт 6):
// записывающие заглушки ILoginView и ILoginHost; после вызова метода фичи заглушки показали
// ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние фичи и заглушек — как в
// сегодняшнем коде. Тела — в StaRunner: заглушки держат WPF-элементы (Root, PlayRoot), а WPF
// требует STA. Методы с сессией сенсора, часами реального времени и медиа (UpdateRitual,
// StepRitual, StepRitualDuo) без окна не проверяются — перечислены в отчёте задачи.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;
using DuoSlotButtons = DanceLab.Player.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    /// <summary>Фича входа (LoginFeature) с подставными поверхностями: режимы входа, вопрос
    /// «Играем вдвоём?», кнопки и строки мест, ответы мест, вход одним, сброс входа.</summary>
    public partial class LoginFeatureTests
    {
        /// <summary>Факт: поверхность входа (T111f5b3-2) — ShowPreGame и ProfileLegM ведут к
        /// методам фичи: ступень меняется тем же путём, длина ноги — из эталона трека.</summary>
        [Fact]
        public void LoginActions_SurfaceMembers_ForwardToFeature()
        {
            StaRunner.Run(() =>
            {
                var (feature, _, host) = Make();
                host.Track = new DanceLab.Core.Canonical.CanonicalTrack(30, 0.9,
                    new[] { new DanceLab.Core.Canonical.CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0) });

                ILoginActions actions = feature;
                actions.ShowPreGame(true);
                Assert.Equal(Stage.PreGame, host.Stage); // ступень — как у метода фичи (S66, T70)
                Assert.Equal(0.9, actions.ProfileLegM()); // длина ноги из эталона трека (S61)
            });
        }

        [Fact]
        public void DuoLoginEngaged_FollowsViewMode()
        {
            StaRunner.Run(() =>
            {
                var view = new StubView { LoginDuoMode = false };
                var host = new StubHost();
                var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions, new FlowRecorder());
                Assert.False(feature.DuoLoginEngaged());
                view.LoginDuoMode = true;
                Assert.True(feature.DuoLoginEngaged());
            });
        }

        [Fact]
        public void DuoLoginEngaged_DemoFollowsDuoLoginDemo()
        {
            StaRunner.Run(() =>
            {
                var view = new StubView();
                var host = new StubHost { RitualDemo = true };
                var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions, new FlowRecorder());
                host.DuoLoginDemo = true;
                Assert.True(feature.DuoLoginEngaged());
                host.DuoLoginDemo = false;
                Assert.False(feature.DuoLoginEngaged());
            });
        }
    }
}
