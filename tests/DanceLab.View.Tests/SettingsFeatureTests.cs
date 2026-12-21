// T111f5b (+ правка после влива): безоконная проверка фичи «настройки игры»
// (specs/player/trial-architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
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
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubSettingsView : ISettingsView
    {
        public List<TuningSettings> SetTuningCalls { get; } = new List<TuningSettings>();
        public List<ConfirmMethods> SetConfirmMethodsCalls { get; } = new List<ConfirmMethods>();
        public List<string> SetTutorialHoldTextCalls { get; } = new List<string>();
        public List<string> ShowSettingsErrorCalls { get; } = new List<string>();

        public void SetTuning(TuningSettings tuning) => SetTuningCalls.Add(tuning);

        public void SetConfirmMethods(ConfirmMethods methods) => SetConfirmMethodsCalls.Add(methods);

        public void SetTutorialHoldText(string text) => SetTutorialHoldTextCalls.Add(text);

        public void ShowSettingsError(string message) => ShowSettingsErrorCalls.Add(message);
    }

    /// <summary>Записывающая заглушка окна: члены ISettingsHost; состояние (настройка, ритуалы,
    /// включатели, оформление) хранят простые поля — как поля окна, которые фича читает и пишет.</summary>
    internal sealed class StubSettingsHost : ISettingsHost
    {
        public TuningSettings TuningValue = TuningSettings.Default;
        public string TuningPathValue = string.Empty;
        public UiMode UiModeValue = UiMode.Game;
        public RitualTracker RitualValue = new RitualTracker();
        public RitualTracker[] DuoRitualValue = new RitualTracker[2];
        public RitualLeader RitualLeaderValue = new RitualLeader(TuningSettings.DefaultHoldSec);
        public Grid PlayAreaHostValue = null!;
        public Grid PlayAreaValue = null!;
        public double NormalMaxWidthValue = 1320;
        public double NormalMaxHeightValue = 780;
        public double MaxWidthValue;
        public double MaxHeightValue;
        public System.Windows.WindowStyle WindowStyleValue = System.Windows.WindowStyle.SingleBorderWindow;
        public System.Windows.ResizeMode ResizeModeValue = System.Windows.ResizeMode.CanResize;
        public System.Windows.WindowState WindowStateValue = System.Windows.WindowState.Normal;
        public Brush RingIdleValue = null!;
        public Brush TextValue = null!;
        public GestureController GesturesValue = null!;
        public VoiceController VoiceValue = null!;
        public InputOptions InputOptionsValue = null!;
        public SceneSetupShowAccept SceneSetupAcceptValue = null!;
        public SceneSetupShowAccept SceneCheckAcceptValue = null!;
        public StopPoseParams StopPoseParamsValue = null!;
        public EdgePager EdgePagerValue = null!;
        public TuningSettings Tuning { get => TuningValue; set => TuningValue = value; }

        public string TuningPath => TuningPathValue;

        public UiMode UiMode => UiModeValue;

        public RitualTracker Ritual { get => RitualValue; set => RitualValue = value; }

        public RitualTracker[] DuoRitual => DuoRitualValue;

        public RitualLeader RitualLeader { get => RitualLeaderValue; set => RitualLeaderValue = value; }

        public Grid PlayAreaHost => PlayAreaHostValue;

        public Grid PlayArea => PlayAreaValue;

        public double NormalMaxWidth => NormalMaxWidthValue;

        public double NormalMaxHeight => NormalMaxHeightValue;

        public double MaxWidth { set => MaxWidthValue = value; }

        public double MaxHeight { set => MaxHeightValue = value; }

        public System.Windows.WindowStyle WindowStyle { set => WindowStyleValue = value; }

        public System.Windows.ResizeMode ResizeMode { set => ResizeModeValue = value; }

        public System.Windows.WindowState WindowState { set => WindowStateValue = value; }

        public Brush RingIdle => RingIdleValue;

        public Brush Text => TextValue;

        public SessionJournal? Journal => null; // журнал не проверяется без окна: строка журнала не пишется

        public GestureController Gestures => GesturesValue;

        public VoiceController Voice => VoiceValue;

        public InputOptions InputOptions => InputOptionsValue;

        public SceneSetupShowAccept SceneSetupAccept => SceneSetupAcceptValue;

        public SceneSetupShowAccept SceneCheckAccept => SceneCheckAcceptValue;

        public StopPoseParams StopPoseParams => StopPoseParamsValue;

        public EdgePager EdgePager => EdgePagerValue;
    }

    /// <summary>Заглушка фичи карточки записи (правило 9, T111f5b3-2): настройка зовёт строку
    /// состояния карточки на прежнем месте.</summary>
    internal sealed class StubSettingsCard : IRecordCardActions
    {
        public List<string> StatusCalls { get; } = new List<string>();

        public void SetStatus(string text) => StatusCalls.Add(text);

        public void BackToLibrary() { }

        public RecordEntry? TitleEntry(string seq) => null;
    }

    /// <summary>Фича настроек, без окна: включатели способов экрана «Настройки», применение
    /// настройки (S3, T110ae2; S156, T156), полный экран (specs/player/trial-fullscreen.md),
    /// тёмные стили окна.</summary>
    public class SettingsFeatureTests : IDisposable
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
            feature = new SettingsFeature(host, view, () => card); // строка состояния — поверхность карточки (T111f5b3-2)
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
            feature.ApplyMethodToggle(PreGameChrome.SettingsMethod.Nod, value: false);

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

            feature.ApplyMethodToggle(PreGameChrome.SettingsMethod.Nod, value: false);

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
            feature.ApplyMethodToggle(PreGameChrome.SettingsMethod.Voice, value: false);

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

        /// <summary>Применение настройки с другим удержанием (specs/player/trial-settings.md, S3,
        /// T110ae2): трекеры ритуала и вдвоём пересоздаются с новым удержанием, лидер ритуала
        /// пересоздаётся всегда, включатели раздаются, настройка пишется в файл.</summary>
        [Fact]
        public void ApplyTuning_ChangedHold_RebuildsRitualTrackersAndSaves()
        {
            var oldRitual = host.RitualValue;
            var oldLeader = host.RitualLeaderValue;
            var next = new TuningSettings(3.5, nod: true, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false);

            feature.ApplyTuning(next);

            Assert.Same(next, host.TuningValue);
            Assert.NotSame(oldRitual, host.RitualValue);
            Assert.Equal(3.5, host.RitualValue.HoldSec);
            Assert.NotSame(oldRitual, host.DuoRitualValue[0]);
            Assert.NotSame(oldRitual, host.DuoRitualValue[1]);
            Assert.Equal(3.5, host.DuoRitualValue[0].HoldSec);
            Assert.Equal(3.5, host.DuoRitualValue[1].HoldSec);
            Assert.NotSame(oldLeader, host.RitualLeaderValue);
            Assert.Equal(3.5, gestures.HoldSec);
            Assert.False(voice.VoiceAllowed);
            Assert.False(inputOptions.Microphone);
            Assert.Equal(3.5, sceneSetupAccept.NeedHoldSec);
            Assert.Equal(3.5, sceneCheckAccept.NeedHoldSec);
            Assert.Equal(3.5, stopPoseParams.HoldSec);
            Assert.Equal(3.5, edgePager.HoldSec);
            Assert.Same(next, Assert.Single(view.SetTuningCalls));
            Assert.Equal(new[] { "Держите " + TuningSettings.HoldWords(3.5) }, view.SetTutorialHoldTextCalls);
            var mask = Assert.Single(view.SetConfirmMethodsCalls); // в маске нет голоса — поле есть только у настройки
            Assert.True(mask.Nod);
            Assert.True(mask.Shake);
            Assert.True(mask.SideArm);
            Assert.True(mask.Foot);
            Assert.True(mask.CursorHold);
            Assert.Equal(3.5, TuningStore.Load(host.TuningPathValue).HoldSec);
        }

        /// <summary>Применение настройки с тем же удержанием (S3): трекеры ритуала не
        /// пересоздаются (накопленные секунды приёмников показа сохраняются), лидер ритуала
        /// пересоздаётся всегда.</summary>
        [Fact]
        public void ApplyTuning_SameHold_KeepsRitualTrackersAndRefreshesLeader()
        {
            var oldRitual = host.RitualValue;
            var oldDuo0 = host.DuoRitualValue[0];
            var oldLeader = host.RitualLeaderValue;

            feature.ApplyTuning(host.TuningValue);

            Assert.Same(oldRitual, host.RitualValue);
            Assert.Same(oldDuo0, host.DuoRitualValue[0]);
            Assert.NotSame(oldLeader, host.RitualLeaderValue);
            Assert.Same(host.TuningValue, Assert.Single(view.SetTuningCalls));
        }

        /// <summary>Неудача записи настройки (S3, как SaveAppearance): сообщение в строке
        /// состояния, игра не ломается; на игровом экране — короткое сообщение, в отладке —
        /// с путём файла. Путь, у которого место каталога занято файлом, — IOException,
        /// которую окно ловит (путь с недопустимыми знаками падает на GetFullPath раньше,
        /// и это сегодняшний код, фича его сохраняет).</summary>
        [Fact]
        public void ApplyTuning_SaveFailure_ReportsStatusForBothUiModes()
        {
            var next = host.TuningValue.WithHoldSec(3.0);
            var blocker = Path.Combine(root, "blocker");
            File.WriteAllText(blocker, "файл вместо каталога"); // каталог создать нельзя: имя занято файлом
            host.TuningPathValue = Path.Combine(blocker, "tuning.json");
            host.UiModeValue = UiMode.Game;

            feature.ApplyTuning(next);

            Assert.Equal(new[] { "Настройку удержания сохранить не удалось." }, card.StatusCalls);
            Assert.Same(next, host.TuningValue); // настройка применена, несмотря на неудачу записи

            host.UiModeValue = UiMode.Debug;
            feature.ApplyTuning(host.TuningValue.WithHoldSec(3.5));

            var second = Assert.Single(card.StatusCalls.Skip(1));
            Assert.StartsWith("Настройку удержания сохранить не удалось: ", second);
            Assert.Contains("blocker", second);
        }

        /// <summary>Полный экран (specs/player/trial-fullscreen.md, S2): истина — окно без стиля,
        /// без изменения размера, развёрнутое на максимум; ложь — прежние максимумы и рамка.</summary>
        [Fact]
        public void ApplyFullScreen_TurnsOnAndOff_WindowProperties()
        {
            feature.ApplyFullScreen(on: true);

            Assert.Equal(double.PositiveInfinity, host.MaxWidthValue);
            Assert.Equal(double.PositiveInfinity, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.None, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.NoResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Maximized, host.WindowStateValue);

            feature.ApplyFullScreen(on: false);

            Assert.Equal(1320, host.MaxWidthValue);
            Assert.Equal(780, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.SingleBorderWindow, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.CanResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Normal, host.WindowStateValue);
        }

        /// <summary>Тёмный стиль кнопки (S23): фон и подпись из кистей окна, шаблон с тремя
        /// триггерами — наведение и нажатие светят вуаль на «hover», отключение тускнит «bg».</summary>
        [Fact]
        public void CreateDarkButtonStyle_BuildsTemplateWithTriggers()
        {
            StaRunner.Run(() =>
            {
                var ringIdle = Frozen(new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34)));
                var text = Frozen(new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea)));
                host.RingIdleValue = ringIdle;
                host.TextValue = text;

                var style = feature.CreateDarkButtonStyle();

                Assert.Equal(typeof(Button), style.TargetType);
                Assert.Same(ringIdle, ValueOf(style, Control.BackgroundProperty));
                Assert.Same(text, ValueOf(style, Control.ForegroundProperty));
                var template = (ControlTemplate)ValueOf(style, Control.TemplateProperty)!;
                Assert.Equal(3, template.Triggers.Count);
                AssertTrigger(template, UIElement.IsMouseOverProperty, UIElement.OpacityProperty, 0.12, "hover");
                AssertTrigger(template, Button.IsPressedProperty, UIElement.OpacityProperty, 0.24, "hover");
                AssertTrigger(template, UIElement.IsEnabledProperty, UIElement.OpacityProperty, 0.4, "bg");
            });
        }

        /// <summary>Тёмные ComboBox и ComboBoxItem (E32): полные шаблоны из XAML-строк
        /// разбираются в стили нужных типов.</summary>
        [Fact]
        public void CreateDarkComboBoxStyles_ParseToStyles()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(typeof(ComboBox), SettingsFeature.CreateDarkComboBoxStyle().TargetType);
                Assert.Equal(typeof(ComboBoxItem), SettingsFeature.CreateDarkComboBoxItemStyle().TargetType);
            });
        }

        private static object? ValueOf(Style style, DependencyProperty property)
        {
            var setter = style.Setters.Cast<Setter>().Single(s => s.Property == property);
            return setter.Value;
        }

        private static void AssertTrigger(ControlTemplate template, DependencyProperty triggerProperty,
            DependencyProperty setterProperty, double value, string targetName)
        {
            var trigger = template.Triggers.Cast<Trigger>().Single(t => t.Property == triggerProperty);
            var setter = trigger.Setters.Cast<Setter>().Single(s => s.Property == setterProperty);
            Assert.Equal(value, setter.Value);
            Assert.Equal(targetName, setter.TargetName);
        }

        private static Brush Frozen(Brush brush)
        {
            brush.Freeze();
            return brush;
        }
    }
}
