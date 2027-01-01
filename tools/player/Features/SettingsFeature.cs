// Features/SettingsFeature.cs — фича «настройки игры» (экран «Настройки», применение настроек)
// (T111f5b, specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи»): методы
// области переехали из MainWindow.Settings.cs слово в слово (принципы 1, 2, 4, 5, 7, 11).
// Окно и вид общаются с фичей через узкие поверхности: ISettingsView — показ (реализует
// PreGameChrome), IPlayAreaView — площадка окна (реализует HudShellView, T112s-c8a),
// ISettingsHost — члены окна вне области (реализует MainWindow явными
// реализациями в MainWindow.Settings.cs). Состояния у фичи нет: поля области — общее
// состояние приложения и поля окна, фича читает и пишет их через ISettingsHost; устройства
// (журнал, курсор жестов, голос, вход, приёмники удержания, листалка) фича получает напрямую
// в конструкторе.
// T111f8sl8 (правило о размерах файлов): тёмные стили WPF вынесены в Features/SettingsStyles.cs,
// оформление окна (площадь, полный экран) — в Features/SettingsWindowChrome.cs; тела перенесены
// слово в слово, публичные и внутренние методы остались обёртками прежних имён и сигнатур.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи «настройки игры» (принцип 5): ровно те члены вида,
    /// которые переносимый код зовёт сегодня; все уже открыты (public), доступность вида
    /// не менялась.</summary>
    internal interface ISettingsView
    {
        /// <summary>Окно подаёт значение удержания и включатели способов (S3, T110ae2, S156, T156).</summary>
        void SetTuning(TuningSettings tuning);

        /// <summary>Окно подаёт маску включённых способов: подсказки экранов (S156, T156).</summary>
        void SetConfirmMethods(ConfirmMethods methods);

        /// <summary>Окно подаёт счёт обучения из настройки (S1, T110ae4).</summary>
        void SetTutorialHoldText(string text);

        /// <summary>Ошибка нажатия, выключающего последний способ сказать «да» (S156, T156).</summary>
        void ShowSettingsError(string message);
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые переносимый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.
    /// Реализует MainWindow явными реализациями в MainWindow.Settings.cs.</summary>
    internal interface ISettingsHost
    {
        // --- Общее состояние приложения (живёт в окне) ---
        TuningSettings Tuning { get; set; }     // настройка игры: читают методы области, пишет ApplyTuning
        string TuningPath { get; }              // путь файла настройки (TuningStore)
        UiMode UiMode { get; }                  // режим окна: текст статуса при неудаче записи настройки
        RitualTracker Ritual { get; set; }      // трекер ритуала: пересоздаётся при смене удержания
        RitualTracker[] DuoRitual { get; }      // трекеры ритуала вдвоём: пересоздаются при смене удержания
        RitualLeader RitualLeader { get; set; } // лидер ритуала: пересоздаётся при каждом ApplyTuning

        // --- Оформление окна (живёт в окне); размеры площадки — узкая поверхность IPlayAreaView
        // (T112s-c8a, правило 9 шаблона): реализует HudShellView, владелец PlayArea и PlayAreaHost ---
        double NormalMaxWidth { get; }                  // обычный максимум ширины: выход из полного экрана
        double NormalMaxHeight { get; }                 // обычный максимум высоты: выход из полного экрана
        double MaxWidth { set; }                        // максимум ширины окна (полный экран)
        double MaxHeight { set; }                       // максимум высоты окна (полный экран)
        System.Windows.WindowStyle WindowStyle { set; } // рамка окна (полный экран)
        System.Windows.ResizeMode ResizeMode { set; }   // изменение размера окна (полный экран)
        System.Windows.WindowState WindowState { set; } // состояние окна (полный экран)
        Brush RingIdle { get; }                         // кисть спокойного кольца: стиль кнопки
        Brush Text { get; }                             // кисть текста: стиль кнопки

        // --- Устройства и члены окна, создаваемые в конструкторе окна: фича читает их
        // в момент вызова (правка после влива 03c8cd4: конструктор фичи не запоминает
        // члены окна, создаваемые позже первого обращения к свойству фичи) ---
        SessionJournal? Journal { get; }                // журнал занятия: назначается окном, может остаться null
        ISettingsGestures Gestures { get; }             // владелец курсора жестов
        VoiceController Voice { get; }                  // владелец голосового управления
        InputOptions InputOptions { get; }              // включатели источников команд на сеанс
        SceneSetupShowAccept SceneSetupAccept { get; }  // приёмник удержания проверки сцены (T110ae2)
        SceneSetupShowAccept SceneCheckAccept { get; }  // приёмник удержания быстрой проверки сцены (T110ae2)
        StopPoseParams StopPoseParams { get; }          // общие параметры счётчика позы остановки
        EdgePager EdgePager { get; }                    // листалка краёв: удержание из настройки
    }

    /// <summary>Узкая поверхность фичи настроек для чужих фич (правило 9 шаблона выноса):
    /// маска способов подтверждения из включателей настройки. Реализует SettingsFeature;
    /// обучение зовёт TutorialFeature (T111f5b3).</summary>
    internal interface ISettingsActions
    {
        /// <summary>Маска способов из включателей настройки (S156, T156): пять полей настройки,
        /// окно — единственный писатель маски контроллеру.</summary>
        ConfirmMethods MethodsMask();
    }

    /// <summary>Фича «настройки игры»: экран «Настройки» и применение настройки (T111f5b).
    /// Устройства — журнал, курсор жестов, голос, вход, приёмники удержания проверки сцены
    /// и быстрой проверки сцены, счётчик позы остановки, листалка краёв — читаются в момент
    /// вызова через ISettingsHost (правка после влива: фича создаётся в конструкторе окна
    /// раньше, чем окно создаёт устройства); состояние настройки живёт в окне и читается
    /// и пишется через ISettingsHost. Поведение не менялось: методы перенесены слово в слово.
    /// Тёмные стили и оформление окна делегированы: SettingsStyles и SettingsWindowChrome
    /// (T111f8sl8), методы фичи — обёртки прежних имён и сигнатур.</summary>
    internal sealed class SettingsFeature : ISettingsActions
    {
        private readonly ISettingsHost host;
        private readonly ISettingsView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SettingsWindowChrome windowChrome; // оформление окна: площадь и полный экран (T111f8sl8)

        // члены окна вне области, которые перенесённые тела зовут по именам: чтение в момент
        // вызова через поверхность, имена сохранены — перенесённые тела не менялись
        private TuningSettings tuning { get => host.Tuning; set => host.Tuning = value; }
        private string tuningPath => host.TuningPath;
        private UiMode uiMode => host.UiMode;
        private RitualTracker ritual { get => host.Ritual; set => host.Ritual = value; }
        private RitualTracker[] duoRitual => host.DuoRitual;
        private RitualLeader ritualLeader { get => host.RitualLeader; set => host.RitualLeader = value; }
        private Brush RingIdle => host.RingIdle;   // кисти тёмного стиля кнопки (SettingsStyles)
        private Brush Text => host.Text;
        private SessionJournal? journal => host.Journal;                // устройство: назначается окном, может остаться null
        private ISettingsGestures gestures => host.Gestures;            // устройство: владелец курсора, ссылка постоянная
        private VoiceController voice => host.Voice;                    // устройство: владелец голосового управления
        private InputOptions inputOptions => host.InputOptions;         // устройство: включатели источников команд на сеанс
        private SceneSetupShowAccept sceneSetupAccept => host.SceneSetupAccept; // приёмник удержания проверки сцены (T110ae2)
        private SceneSetupShowAccept sceneCheckAccept => host.SceneCheckAccept; // приёмник удержания быстрой проверки сцены (T110ae2)
        private StopPoseParams stopPoseParams => host.StopPoseParams;   // общие параметры счётчика позы остановки
        private EdgePager edgePager => host.EdgePager;                  // листалка краёв: удержание из настройки
        private void SetStatus(string text) => Card.SetStatus(text);

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): метод
        // остаётся internal, член поверхности ведёт к нему. ---
        ConfirmMethods ISettingsActions.MethodsMask() => MethodsMask();

        private readonly Func<IRecordCardActions> cardFactory; // лениво: настройка зовёт карточку записи в ответ (правило 9, T111f5b3-2)

        /// <summary>Фича карточки записи: resolving в момент вызова, не в конструкторе
        /// (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();

        /// <summary>Конструктор фичи запоминает host, вид и отложенную поверхность карточки
        /// записи (Func&lt;IRecordCardActions&gt;); устройства окно отдаёт
        /// в момент вызова через ISettingsHost (правка после влива: члены окна, создаваемые
        /// позже первого обращения к фиче, в конструкторе запоминать нельзя). Площадка окна
        /// приходит методом UsePlayAreaView: фича создаётся в конструкторе окна раньше, чем
        /// hudShell (T112s-c8a, ревью).</summary>
        public SettingsFeature(ISettingsHost host, ISettingsView preGame, Func<IRecordCardActions> card)
        {
            this.host = host;
            this.preGame = preGame;
            this.cardFactory = card;
            windowChrome = new SettingsWindowChrome(host);
        }

        // --- Площадка окна (T112s-c8a, приём T111f5e «окно передаёт элемент хрому один раз»):
        // фича создаётся в конструкторе окна раньше, чем hudShell, поэтому поверхность
        // площадки приходит методом вида, а не параметром конструктора; до передачи
        // событие размера не обрабатывается. ---
        private IPlayAreaView? playArea;

        /// <summary>Соединение фичи с площадкой окна: один вызов окна сразу после создания
        /// HudShellView (T112s-c8a, ревью).</summary>
        public void UsePlayAreaView(IPlayAreaView view) => playArea = view;


        internal static Brush Frozen(Brush brush) => SettingsStyles.Frozen(brush); // тело в SettingsStyles (T111f8sl8)

        /// <summary>Размеры игровой площади в окне (T109lf): считает PlayArea.
        /// Окно не уже 1,65 к 1 — площадь равна окну; окно уже — площадь ниже и по центру
        /// по вертикали, сверху и снизу полосы цвета фона окна (фон окна и так заливает).
        /// Поверхность площадки ещё не передана — событие размера не обрабатывается (T112s-c8a, ревью).</summary>
        internal void ApplyPlayArea()
        {
            var view = playArea;
            if (view == null)
            {
                return;
            }

            windowChrome.ApplyPlayArea(view); // тело в SettingsWindowChrome (T111f8sl8)
        }

        /// <summary>
        /// Полный экран (specs/player/fullscreen.md, контракт): при истине окно без стиля,
        /// без изменения размера, развёрнутое на максимум — закрывает экран целиком; при лжи —
        /// обычное окно: рамка и заголовок, прежние MaxWidth и MaxHeight из конструктора (S2).
        /// </summary>
        internal void ApplyFullScreen(bool on) => windowChrome.ApplyFullScreen(on); // тело в SettingsWindowChrome (T111f8sl8)

        /// <summary>
        /// Тёмный стиль кнопки (S23, аудит 2026-11-23): фон RingIdle и светлая подпись всегда;
        /// наведение и нажатие — светлая полупрозрачная вуаль поверх (hover Opacity 0.12,
        /// pressed 0.24), цвет фона и подпись триггеры не меняют — текст читаем под курсором.
        /// Отключённая кнопка тускнеет (bg Opacity 0.4). Шаблон построен кодом (FrameworkElementFactory),
        /// регистрируется как умолчание окна: Resources.Add(typeof(Button), ...).
        /// </summary>
        internal Style CreateDarkButtonStyle() => SettingsStyles.CreateDarkButtonStyle(RingIdle, Text); // тело в SettingsStyles (T111f8sl8)

        /// <summary>
        /// Тёмный стиль ComboBox (E32, 2026-11-23): полный шаблон по образцу Aero2 —
        /// стилизация одними свойствами не перекрашивает popup, шаблон Aero2 красит его
        /// системными кистями. XAML строится в коде (XamlReader.Parse, XAML-файлов в
        /// проекте нет). Части с x:Name обязательны — их ищет код ComboBox: templateRoot,
        /// toggleButton, contentPresenter, PART_Popup, dropDownBorder. Бокс #FF2A2C34,
        /// рамка #FF3A3D47; при наведении и открытом списке рамка #FF5FB3F8, фон не меняется;
        /// отключённый бокс Opacity 0.5. Список: dropDownBorder #FF1B1C22, радиус 4,
        /// отступ сверху 2. Регистрируется как умолчание окна: Resources.Add(typeof(ComboBox), ...).
        /// </summary>
        internal static Style CreateDarkComboBoxStyle() => SettingsStyles.CreateDarkComboBoxStyle(); // тело в SettingsStyles (T111f8sl8)

        /// <summary>
        /// Тёмный стиль ComboBoxItem (E32, 2026-11-23): пункты выпадающего списка — фон
        /// #FF1B1C22, текст #FFE6E6EA; наведение #FF2F323C, выбран — #FF42A5F5 с тёмным
        /// текстом #FF101114, отключённый — Opacity 0.5. Шаблон: Border (Background и
        /// BorderBrush от шаблона) + ContentPresenter с отступом 10,6. Вторая XAML-строка,
        /// регистрируется как умолчание окна: Resources.Add(typeof(ComboBoxItem), ...).
        /// </summary>
        internal static Style CreateDarkComboBoxItemStyle() => SettingsStyles.CreateDarkComboBoxItemStyle(); // тело в SettingsStyles (T111f8sl8)

        /// <summary>Применение настройки удержания и включателей способов (specs/player/
        /// settings.md, S3, T110ae2; specs/player/gesture-menu.md, S156,
        /// T156): значение действует сразу — потребители читают его на каждом шаге; накопленные
        /// секунды приёмников показа сохраняются. Трекеры ритуала и наставник пересоздаются с
        /// новым удержанием: экран настроек открывается только из главного меню, ритуал в это
        /// время не идёт. Маска способов и выключатель голоса раздаются сразу; значение пишется
        /// в файл настройки; неудача записи — сообщение в строке состояния, игру не ломает
        /// (как SaveAppearance).</summary>
        internal void ApplyTuning(TuningSettings next)
        {
            var changed = Math.Abs(next.HoldSec - tuning.HoldSec) > 1e-9;
            tuning = next;
            gestures.HoldSec = tuning.HoldSec; // удержание курсора — из настройки (S154, T154a)
            gestures.Methods = MethodsMask(); // маска способов — из настройки, действует сразу (S156, T156)
            voice.VoiceAllowed = tuning.Voice; // выключатель голоса (S156, T156): выключен — управление отключено целиком
            inputOptions.Microphone = tuning.Voice && voice.Enabled; // источник голоса молчит при выключенном в настройках (S156)
            sceneSetupAccept.NeedHoldSec = tuning.HoldSec;
            sceneCheckAccept.NeedHoldSec = tuning.HoldSec;
            stopPoseParams.HoldSec = tuning.HoldSec;
            edgePager.HoldSec = tuning.HoldSec;
            if (changed)
            {
                journal?.Note("event", "настройка: удержание " + tuning.HoldSec.ToString("0.0", CultureInfo.InvariantCulture)
                    + " с"); // смена удержания (T110ad2; причина — клик кнопки, он пишется общим обработчиком)
                ritual = new RitualTracker(tuning.HoldSec);
                for (var i = 0; i < duoRitual.Length; i++)
                {
                    duoRitual[i] = new RitualTracker(tuning.HoldSec);
                }
            }

            ritualLeader = new RitualLeader(tuning.HoldSec);
            preGame.SetConfirmMethods(gestures.Methods); // подсказки собираются по включённым способам (S156, T156)
            preGame.SetTuning(tuning);
            preGame.SetTutorialHoldText("Держите " + TuningSettings.HoldWords(tuning.HoldSec)); // счёт обучения из настройки (S1, T110ae4)
            try
            {
                TuningStore.Save(tuningPath, tuning);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                SetStatus(uiMode == UiMode.Game
                    ? "Настройку удержания сохранить не удалось."
                    : "Настройку удержания сохранить не удалось: " + tuningPath + " (" + e.Message + ")");
            }
        }
        /// <summary>Маска способов подтверждения из настройки (S156, T156): пять полей настройки,
        /// окно — единственный писатель маски контроллеру.</summary>
        internal ConfirmMethods MethodsMask()
        {
            return new ConfirmMethods
            {
                Nod = tuning.Nod,
                Shake = tuning.Shake,
                SideArm = tuning.SideArm,
                Foot = tuning.Foot,
                CursorHold = tuning.CursorHold
            };
        }
        /// <summary>Нажатие включателя способа на экране настроек (S156, T156): действует сразу
        /// и сохраняется, как время удержания. Если после переключения не остаётся ни одного
        /// способа сказать «да» (TuningSettings.HasConfirmMethod), настройки не меняются и не
        /// сохраняются — на экране настроек вместо сообщения о сохранении показывается ошибка
        /// контракта, до следующего успешного нажатия.</summary>
        internal void ApplyMethodToggle(SettingsMethod method, bool value)
        {
            var next = method switch
            {
                SettingsMethod.Nod => new TuningSettings(tuning.HoldSec, nod: value, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                SettingsMethod.Shake => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: value, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                SettingsMethod.SideArm => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: value, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                SettingsMethod.Foot => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: value, cursorHold: tuning.CursorHold, voice: tuning.Voice),
                SettingsMethod.CursorHold => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: value, voice: tuning.Voice),
                SettingsMethod.Voice => new TuningSettings(tuning.HoldSec, nod: tuning.Nod, shake: tuning.Shake, sideArm: tuning.SideArm, foot: tuning.Foot, cursorHold: tuning.CursorHold, voice: value),
                _ => tuning
            };

            if (!next.HasConfirmMethod)
            {
                preGame.ShowSettingsError(PreGameChrome.SettingsConfirmMethodsError); // нельзя выключить всё (S156, T156)
                return;
            }

            ApplyTuning(next);
        }
    }
}
