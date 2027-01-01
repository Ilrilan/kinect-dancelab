// T111f5b (+ правка после влива): безоконная проверка фичи «настройки игры»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки ISettingsView и ISettingsHost; после
// вызова метода фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами,
// состояние окна (настройка, ритуалы, включатели) изменилось как в сегодняшнем коде.
// Устройства (журнал, курсор жестов, голос, вход, приёмники удержания, счётчик позы остановки,
// листалка) — настоящие объекты, окно (заглушка) отдаёт их фиче в момент вызова через
// ISettingsHost, как живое окно; журнал null (строка журнала «настройка: удержание …»
// не пишется и не проверяется), файл настройки — во временном каталоге. Окно не создаётся.
//
// Без окна не проверяются: ApplyPlayArea (зависит от реальной разметки окна — ActualWidth и
// ActualHeight обёртки игровой площади), строка журнала при смене удержания (журнал null),
// пересылки и подписки окна (MainWindow.Settings.cs, MainWindow.cs:1897-1898, 1794, 2000 —
// часть окна).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича настроек, без окна: включатели способов экрана «Настройки», применение
    /// настройки (S3, T110ae2; S156, T156), полный экран (specs/player/fullscreen.md),
    /// тёмные стили окна.</summary>
    public partial class SettingsFeatureTests : IDisposable
    {
        private readonly string root;
        private readonly StubSettingsView view;
        private readonly StubSettingsHost host;
        private readonly StubSettingsCard card;
        private readonly GestureController gestures;
        private readonly VoiceController voice;
        private readonly InputOptions inputOptions;
        private readonly SceneSetupShowAccept sceneSetupAccept;
        private readonly SceneSetupShowAccept sceneCheckAccept;
        private readonly StopPoseParams stopPoseParams;
        private readonly EdgePager edgePager;
        private readonly SettingsFeature feature;

        public SettingsFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "settings-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            view = new StubSettingsView();
            host = new StubSettingsHost();
            gestures = new GestureController();
            voice = new VoiceController(root);
            inputOptions = new InputOptions { Mode = UiMode.Game, Gestures = true, Microphone = true };
            sceneSetupAccept = new SceneSetupShowAccept(1.0, 1.0);
            sceneCheckAccept = new SceneSetupShowAccept(1.0, 1.0);
            stopPoseParams = new StopPoseParams();
            edgePager = new EdgePager(1.0, 1.0);
            card = new StubSettingsCard();
            feature = new SettingsFeature(host, view, () => card); // строка состояния — поверхность карточки (T111f5b3-2); площадка приходит методом UsePlayAreaView (T112s-c8a, ревью)
            host.TuningPathValue = Path.Combine(root, "tuning.json");
            host.GesturesValue = gestures;
            host.VoiceValue = voice;
            host.InputOptionsValue = inputOptions;
            host.SceneSetupAcceptValue = sceneSetupAccept;
            host.SceneCheckAcceptValue = sceneCheckAccept;
            host.StopPoseParamsValue = stopPoseParams;
            host.EdgePagerValue = edgePager;
        }

        public void Dispose()
        {
            try
            {
                voice.Dispose();
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Включатель «Кивок» (S156, T156): настройка меняется сразу, раздача включателей
        /// и маска идут в вид и контроллер, настройка сохраняется в файл.</summary>
        [Fact]
        public void ApplyMethodToggle_Nod_UpdatesTuningAppliesAndSaves()
        {
            feature.ApplyMethodToggle(SettingsMethod.Nod, value: false);

            Assert.False(host.TuningValue.Nod);
            Assert.Equal(TuningSettings.Default.HoldSec, host.TuningValue.HoldSec);
            Assert.True(host.TuningValue.Shake); // остальные включатели не тронуты
            Assert.Equal(host.TuningValue.HoldSec, gestures.HoldSec);
            Assert.False(gestures.Methods.Nod);
            Assert.True(gestures.Methods.Shake);
            Assert.True(voice.VoiceAllowed);
            Assert.True(inputOptions.Microphone); // голос включён и разрешён
            Assert.Equal(host.TuningValue.HoldSec, sceneSetupAccept.NeedHoldSec);
            Assert.Equal(host.TuningValue.HoldSec, sceneCheckAccept.NeedHoldSec);
            Assert.Equal(host.TuningValue.HoldSec, stopPoseParams.HoldSec);
            Assert.Equal(host.TuningValue.HoldSec, edgePager.HoldSec);
            Assert.Same(host.TuningValue, Assert.Single(view.SetTuningCalls));
            Assert.False(Assert.Single(view.SetConfirmMethodsCalls).Nod);
            Assert.Empty(view.ShowSettingsErrorCalls);
            var saved = TuningStore.Load(host.TuningPathValue);
            Assert.False(saved.Nod);
        }

        /// <summary>Нажатие, выключающее последний способ сказать «да» (S156, T156): настройки
        /// не меняются и не сохраняются, на экране настроек — ошибка контракта.</summary>
        [Fact]
        public void ApplyMethodToggle_LastConfirmMethodOff_ShowsErrorAndKeepsTuning()
        {
            host.TuningValue = new TuningSettings(2.5, nod: true, shake: false, sideArm: false, foot: false, cursorHold: false, voice: false);

            feature.ApplyMethodToggle(SettingsMethod.Nod, value: false);

            Assert.Equal(new[] { PreGameChrome.SettingsConfirmMethodsError }, view.ShowSettingsErrorCalls);
            Assert.True(host.TuningValue.Nod); // настройки не менялись
            Assert.Empty(view.SetTuningCalls);
            Assert.Empty(view.SetConfirmMethodsCalls);
            Assert.False(File.Exists(host.TuningPathValue)); // не сохранялось
        }

        /// <summary>Включатель «Голос» (S156, T156): голос выключается целиком — источник молчит,
        /// включатели «да» жестами не тронуты, настройка сохраняется.</summary>
        [Fact]
        public void ApplyMethodToggle_Voice_TogglesVoiceOnly()
        {
            feature.ApplyMethodToggle(SettingsMethod.Voice, value: false);

            Assert.False(host.TuningValue.Voice);
            Assert.False(voice.VoiceAllowed);
            Assert.False(inputOptions.Microphone);
            Assert.True(host.TuningValue.Nod);
            Assert.True(gestures.Methods.Nod); // в маске только пять жестовых способов, голоса там нет
            Assert.Equal(host.TuningValue.HoldSec, gestures.HoldSec);
            var saved = TuningStore.Load(host.TuningPathValue);
            Assert.False(saved.Voice);
        }

        /// <summary>Маска способов из настройки (S156, T156): пять жестовых полей переносятся
        /// один к одному, голос (шестое поле настройки) в маску не входит.</summary>
        [Fact]
        public void MethodsMask_MapsAllFiveConfirmMethods()
        {
            host.TuningValue = new TuningSettings(2.0, nod: true, shake: false, sideArm: true, foot: false, cursorHold: true, voice: false);

            var mask = feature.MethodsMask();

            Assert.True(mask.Nod);
            Assert.False(mask.Shake);
            Assert.True(mask.SideArm);
            Assert.False(mask.Foot);
            Assert.True(mask.CursorHold);
        }

        /// <summary>Площадка передаётся фиче после создания (T112s-c8a, ревью): до передачи
        /// событие размера не обрабатывается — нет ни падения, ни вызовов; после передачи
        /// ApplyPlayArea зовёт SetPlayAreaSize с прежними числами.</summary>
        [Fact]
        public void ApplyPlayArea_BeforeHandover_NoCalls_AfterHandover_WritesSize()
        {
            feature.ApplyPlayArea(); // поверхность ещё не передана: ни падения, ни вызовов

            var playArea = new StubPlayAreaView { PlayAreaHostWidthValue = 1600, PlayAreaHostHeightValue = 900 };
            feature.UsePlayAreaView(playArea);
            feature.ApplyPlayArea();

            Assert.Single(playArea.SetPlayAreaSizeCalls); // операция вида задана из фичи
            Assert.Equal((1600.0, 900.0, 0.0, 0.0, 0.0, 0.0), playArea.SetPlayAreaSizeCalls[0]);
        }
    }
}
