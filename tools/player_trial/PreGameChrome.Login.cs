// PreGameChrome.Login.cs — экран входа: ритуал, вопросы «вдвоём?», выбор места, кнопки входа, вдвоём.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Login» в partial-класс, без изменения кода.
// T111f5d2e: кнопки входа, мест вдвоём, вопроса и ряда «Новый профиль» объявляют команды
// таблицы (FlowDecl), своих обработчиков Click и действий жеста у них нет; голос, кивки
// и покачивания ведут строки шагов таблицы (T111f4k2, T111f4k3a: Confirm и Cancel).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: экран входа: ритуал, вопросы «вдвоём?», выбор места, кнопки входа, вдвоём (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : ILoginView
    {
        /// <summary>Кнопки места (trial-duel, раздел 4, T107c2): None — счёт идёт, Solo — «Войти одному»,
        /// Confirm — «Это я» и «Выбрать профиль», Choose — «Выбрать профиль» и «Новый профиль».</summary>
        public enum DuoSlotButtons
        {
            None,

            Solo,

            Confirm,

            Choose,
        }
        /// <summary>Текст пояснения блока состояния входа — для проверок регрессии (T89b).</summary>
        public string LoginNoteText => loginNote.Text;
        /// <summary>Строка «Слева: …» входа вдвоём — для проверок регрессии (T107c); входа вдвоём нет — пусто.</summary>
        public string LoginDuoLeftLine => duoLeftLine.Text;
        /// <summary>Строка «Справа: …» входа вдвоём — для проверок регрессии (T107c).</summary>
        public string LoginDuoRightLine => duoRightLine.Text;
        /// <summary>Кнопка «Играть вдвоём» входа вдвоём; не показана — null (T107c).</summary>
        public Button? LoginDuoPlayButton => duoLoginView.LoginOn && loginDuoPanelView.DuoPlayButton.Visibility == Visibility.Visible ? loginDuoPanelView.DuoPlayButton : null;
        /// <summary>Кнопка «Да, вдвоём» вопроса входа; вопрос не показан — null (trial-duel-change,
        /// T110z1; условие вопроса — свойство LoginDuoConfirmOffer, T110g3).</summary>
        public Button? LoginDuoConfirmButton => LoginDuoConfirmOffer
            && loginDuoPanelView.DuoConfirmButton.Visibility == Visibility.Visible ? loginDuoPanelView.DuoConfirmButton : null;
        /// <summary>Кнопка «Нет, один» вопроса входа; вопрос не показан — null (trial-duel-change,
        /// T110z1; условие вопроса — свойство LoginDuoConfirmOffer, T110g3).</summary>
        public Button? LoginDuoDeclineButton => LoginDuoConfirmOffer
            && loginDuoPanelView.DuoDeclineButton.Visibility == Visibility.Visible ? loginDuoPanelView.DuoDeclineButton : null;
        /// <summary>Заголовок вопроса «Играем вдвоём?» — для проверок (trial-duel-change, T110z1;
        /// условие вопроса — свойство LoginDuoConfirmOffer, T110g3); вопрос не показан — пусто.</summary>
        public string LoginDuoConfirmHeading => LoginDuoConfirmOffer
            ? loginHeading.Text
            : string.Empty;
        /// <summary>Подсказка вопроса «Играем вдвоём?» — для проверок (trial-duel-change, T110z1;
        /// условие вопроса — свойство LoginDuoConfirmOffer, T110g3); вопрос не показан — пусто.</summary>
        public string LoginDuoConfirmNote => LoginDuoConfirmOffer
            ? loginNote.Text
            : string.Empty;
        /// <summary>Кнопка «Войти одному» левого места; входа вдвоём нет — null (T107c).</summary>
        public Button? LoginDuoLeftSoloButton => duoLoginView.LoginOn ? loginDuoPanelView.DuoLeftSoloButton : null;
        /// <summary>Режим входа вдвоём: сцена и блок состояния на две строки (trial-duel, раздел 4, T107c2).</summary>
        public bool LoginDuoMode => duoLoginView.LoginOn;
        /// <summary>Показан вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1):
        /// в режиме вдвоём и в перезаписи мерок вопрос не рисуется.</summary>
        public bool LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginView.LoginOn && !remeasureMode;
        /// <summary>Карточка создания открыта для места входа вдвоём (trial-duel, раздел 4, T107c3).</summary>
        public bool LoginDuoCreateMode => loginDuoCreateMode;
        /// <summary>Идентификатор редактируемого профиля для действия Ritual.RemeasureMeasures
        /// (T111f5d2e): действие окна зовёт это свойство, потому что id знает вид
        /// (editingProfileId).</summary>
        internal string? EditingProfileId => editingProfileId;
        /// <summary>Ставит флаг «карточка создания для места входа вдвоём» (trial-duel, раздел 4,
        /// T107c3); окно снимает его вместе с duoSlotCreating.</summary>
        public void SetLoginDuoCreateMode(bool on)
        {
            loginDuoCreateMode = on;
        }
        /// <summary>
        /// Видимая кнопка места входа вдвоём с таким текстом (trial-duel, раздел 4, T107c2):
        /// в ряду строки или под ним; side 0 — левое место, 1 — правое; кнопки нет — null.
        /// </summary>
        public Button? LoginDuoSideButton(int side, string text)
        {
            return FindDuoButton(side == 0 ? loginDuoPanelView.DuoLeftRow : loginDuoPanelView.DuoRightRow, text)
                ?? FindDuoButton(side == 0 ? loginDuoPanelView.DuoLeftExtra : loginDuoPanelView.DuoRightExtra, text);
        }
        private static Button? FindDuoButton(Panel panel, string text)
        {
            foreach (var child in panel.Children)
            {
                if (child is Button button && button.Visibility == Visibility.Visible
                    && (button.Content as string ?? (button.Content as TextBlock)?.Text) == text)
                {
                    return button;
                }
            }

            return null;
        }
        /// <summary>Кнопка ряда входа по тексту подписи (T110z4, проверки ряда): null, если такой нет.</summary>
        public Button? LoginButtonByText(string text)
        {
            return FindDuoButton(loginButtons, text);
        }
        /// <summary>Рамка сцены входа вдвоём в координатах корня экранов до трека — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2); рамки нет — пустой прямоугольник.</summary>
        public Rect LoginDuoSceneFrameBounds
        {
            get
            {
                if (!duoLoginView.LoginOn)
                {
                    return Rect.Empty;
                }

                try
                {
                    return loginScenesView.DuoSceneFrame.TransformToAncestor(root).TransformBounds(
                        new Rect(0, 0, loginScenesView.DuoSceneFrame.ActualWidth, loginScenesView.DuoSceneFrame.ActualHeight));
                }
                catch (InvalidOperationException)
                {
                    // рамка ещё не в дереве (старт окна): границ нет
                    return Rect.Empty;
                }
            }
        }
        /// <summary>Ширина колонки сцены входа (экран входа делится пополам) — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2).</summary>
        public double LoginSceneColumnWidth => loginScreen.ActualWidth / 2.0;
        /// <summary>Границы экрана входа в координатах корня экранов до трека (T110g2) — для
        /// проверок «панели целиком в площади» и «строки и кнопки внутри площади»; экрана нет
        /// в дереве — пустой прямоугольник.</summary>
        public Rect LoginScreenBounds => LoginElementBounds(loginScreen);
        /// <summary>Границы блока состояния входа в координатах корня (T110g2) — для проверки
        /// «блок состояния входа вдвоём правее сцены и не наезжает на неё».</summary>
        public Rect LoginStateBounds => LoginElementBounds(loginStateBlockView.State);
        /// <summary>Границы строк мест и кнопок входа вдвоём в координатах корня (T110g2) —
        /// для проверки «строки мест и кнопки входа вдвоём внутри площади».</summary>
        public Rect LoginDuoRowsBounds => LoginElementBounds(loginDuoPanelView.Panel);
        /// <summary>Границы подписи и рамки панели «Эталон» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginLeaderLabelBounds => LoginElementBounds(loginScenesView.LeaderLabel);
        public Rect LoginLeaderFrameBounds => LoginElementBounds(loginScenesView.LeaderFrame);
        /// <summary>Границы подписи и рамки панели «Вы» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginUserLabelBounds => LoginElementBounds(loginScenesView.UserLabel);
        public Rect LoginUserFrameBounds => LoginElementBounds(loginScenesView.UserFrame);
        /// <summary>Границы элемента входа в координатах корня экранов до трека (T110g2):
        /// прямоугольник фактического размера; элемент ещё не в дереве (старт окна) — пустой.</summary>
        private Rect LoginElementBounds(FrameworkElement element)
        {
            try
            {
                return element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // элемент ещё не в дереве: границ нет
            }
        }
        /// <summary>Холст панели «Эталон» входа (S122, T110g) — для проверок раскладки.</summary>
        public GhostCanvas LoginLeaderScene => loginLeaderScene;
        /// <summary>Холст панели «Вы» входа (S122, T110g) — для проверок раскладки.</summary>
        public GhostCanvas LoginUserScene => loginUserScene;
        /// <summary>Видимость спокойного текста «Встаньте перед сенсором» в панели «Вы»
        /// (S122, T110g) — для проверок раскладки.</summary>
        public Visibility LoginStandTextVisibility => loginStandText.Visibility;
        /// <summary>Число колонок экрана входа (S122, T110g): три — «Эталон», блок состояния, «Вы».</summary>
        public int LoginColumnCount => loginScreen.ColumnDefinitions.Count;
        /// <summary>Кнопка «Один» ряда 2 карточки записи (S145, T109lc); при duo видна, вне duo скрыта.</summary>
        public Button? PlayersOneButton => playersOneButton;
        /// <summary>Кнопка «Вдвоём» ряда 2 карточки записи (S145, T109lc); при duo видна, вне duo скрыта.</summary>
        public Button? PlayersTwoButton => playersTwoButton;
        /// <summary>Число игроков для запуска попытки (trial-duel, раздел 4, T107c): ряд
        /// «Игроки: 1 · 2» на карточке записи виден только при duo; карточка перестраивается.</summary>
        public void SetPlayersSwitch(bool duo, int playersCount)
        {
            duoCardOn = duo;
            playersCountShown = playersCount == 2 ? 2 : 1;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord();
            }
        }
        /// <summary>Сенсор запущен: кнопка «Перезаписать мерки» доступна у существующего профиля (S67, T71).</summary>
        public void SetSensor(bool running)
        {
            sensorRunning = running;
            if (CurrentScreen == PreGameScreen.ProfileEdit && bandButtons.Count > 1)
            {
                // «Перезаписать мерки» в полосе «Изменить» (S147, T110y2): доступна при сенсоре
                var remeasure = bandButtons[1];
                remeasure.IsEnabled = running && editingProfileId != null;
                remeasure.Opacity = remeasure.IsEnabled ? 1.0 : 0.4;
            }

            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }
        /// <summary>Холст панели входа (S122, T110g): настройки прежней сцены 420 на 520
        /// (S63, T72a) — без пола, сетки, подписей и стрелки направления; вид задаёт
        /// SetRitualScene; фигура человека рисуется у корня эталона (S123).</summary>
        private static GhostCanvas MakeLoginSceneCanvas() => LoginScenePanels.MakeLoginSceneCanvas();
        /// <summary>Холст панели «Вы» со спокойным текстом «Встаньте перед сенсором» поверх
        /// (S122, T110g): текст виден, только когда кадра игрока нет; видимость ведёт SetRitualScene.</summary>
        private Grid BuildLoginUserSceneHost() => LoginScenePanels.BuildLoginUserSceneHost(this);
        /// <summary>Панель входа (S122, T110g): подпись «Эталон»/«Вы» шрифтом заголовков блока
        /// входа над рамкой; панель по центру колонки. Подпись отдаётся наружу (T110g2):
        /// высоту подписи снимает UpdateLoginPanelSizes.</summary>
        private static StackPanel MakeLoginScenePanel(string caption, Border frame, out TextBlock label)
            => LoginScenePanels.MakeLoginScenePanel(caption, frame, out label);
        /// <summary>Ширина и высота панелей входа (S122, T110g, T110g2): обе панели равны друг другу
        /// и вписываются с блоком состояния не уже 440 в ширину входа; шире 420 панели не растут.
        /// Высота холстов — не больше 520 и не больше высоты строк 2-6 экрана входа (83 из 100 долей)
        /// за вычетом подписи с её отступом 6, полей холста 24 сверху и снизу, рамки 1 и полей рамки
        /// 12 сверху и снизу, чтобы подписи и обе рамки были видны целиком. Вход ещё не размечен —
        /// панели остаются 420 на 520.</summary>
        private void UpdateLoginPanelSizes() => LoginScenePanels.UpdateLoginPanelSizes(this);
        /// <summary>
        /// Сцена входа (specs/player/trial-pre-game.md, S63, T72a, S122, T110g): призрак-руководитель
        /// в панели «Эталон», силуэт человека в панели «Вы», счёт руководителя. Руководитель подаётся
        /// в оба холста (в панели «Вы» он невидим и задаёт камеру), человек — только в панель «Вы»;
        /// в панели «Эталон» игрока нет. Один статичный вид: фигура ростом 1,9 м вписана в высоту
        /// сцены с полями 8 процентов, пол на 92 процентах высоты, камера на корне призрака
        /// по центру холста. Без кадра человека в панели «Вы» виден спокойный текст «Встаньте
        /// перед сенсором».
        /// </summary>
        public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption)
            => loginRitualState.SetRitualScene(leader, user, count, caption);
        /// <summary>Состояние ритуала и совпадение с профилями: обновляет блок состояния входа (S63, T72a).</summary>
        public void SetRitual(RitualState state, ProfileMatch match, string hint)
            => loginRitualState.SetRitual(state, match, hint);
        /// <summary>Вход вдвоём включён или выключен (trial-duel, раздел 4, T107c): сцена и блок
        /// состояния переключаются; при выключении строки мест очищаются. Повторный вызов с тем же
        /// значением ничего не меняет.</summary>
        public void SetLoginDuo(bool on) => duoLoginView.SetLoginDuo(on);
        /// <summary>Сцена входа вдвоём (trial-duel, раздел 4, T107c): призрак-руководитель в центре,
        /// силуэты мест слева и справа; счёт руководителя общий с одиночным входом.</summary>
        public void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption)
            => duoLoginView.SetRitualSceneDuo(leader, left, right, count, caption);
        /// <summary>Состояние входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, прогресс мест; кнопки каждого места по результату счёта и «Играть
        /// вдвоём» — только когда за обоими местами закреплены профили (T107c2).</summary>
        public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible)
            => duoLoginView.SetRitualDuo(heading, note, leftLine, leftProgress01,
                leftButtons, rightLine, rightProgress01, rightButtons, playVisible);
        /// <summary>«Войти вдвоём» на одиночном входе (trial-duel, раздел 4, T107c2): счёт
        /// окончен и в кадре два человека и больше — кнопка рядом с кнопками результата.</summary>
        public void SetDuoJoinOffer(bool on) => duoLoginView.SetDuoJoinOffer(on);
        /// <summary>Вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1, S1):
        /// в кадре двое и больше, счёт одного не окончен, явного ответа ещё не было. Повторный
        /// вызов с тем же значением ничего не меняет.</summary>
        public void SetDuoConfirmOffer(bool on)
        {
            if (loginDuoConfirmOffer == on)
            {
                return;
            }

            loginDuoConfirmOffer = on;
            if (CurrentScreen == PreGameScreen.Login && !duoLoginView.LoginOn)
            {
                UpdateLoginState();
            }
        }
        /// <summary>Вид блока состояния входа по режиму (T107c): duo — две строки, иначе одиночный.</summary>
        internal void UpdateLogin() // internal: DuoLoginStateView (T111f8lg1)
        {
            if (duoLoginView.LoginOn)
            {
                UpdateLoginDuo();
            }
            else
            {
                UpdateLoginState();
            }
        }
        /// <summary>Блок состояния входа вдвоём (trial-duel, раздел 4, T107c): заголовок и пояснение
        /// от окна, цифра счёта руководителя общая, две строки мест: у закончившего счёт — «Войти
        /// одному» в ряду строки и кнопки результата под строкой (T107c2).</summary>
        private void UpdateLoginDuo() => duoLoginView.UpdateLoginDuo();
        /// <summary>Ряд строки места входа вдвоём: строка с переносом по словам и «Войти одному»
        /// в одном ряду (trial-duel, раздел 4, T107c, T107c2); кнопка прячется до конца счёта.</summary>
        private void BuildDuoSideRow(StackPanel row, TextBlock line, Button solo) => DuoLoginStateView.BuildDuoSideRow(row, line, solo);
        /// <summary>Кнопка с командой таблицы и промежутком 12, как в ряду кнопок входа
        /// (T107c2; T111f5d2e): ряд мест вдвоём и ряд входа; мышь и жест ведёт таблица,
        /// своего обработчика нет.</summary>
        internal Button MakeCommandButton(string text, double width, bool primary, string target) // internal: DuoLoginStateView (T111f8lg1)
            => loginBlockUpdater.MakeCommandButton(text, width, primary, target);
        /// <summary>Полоса прогресса места входа вдвоём — как полоса одиночного входа (T107c).</summary>
        private Border MakeDuoBar() => DuoLoginStateView.MakeDuoBar();
        /// <summary>Обновляет блок состояния входа (S63, T72a): заголовок, пояснение, цифру счёта,
        /// полосу прогресса и кнопки по состоянию ритуала, совпадению и режиму перезаписи.</summary>
        internal void UpdateLoginState() // internal: DuoLoginStateView (T111f8lg1)
            => loginBlockUpdater.UpdateLoginState();
        /// <summary>Шаг экрана входа для читателя шага окна (T111f4, specs/player/trial-pregame-states.md,
        /// «Шаги экранов», таблица «Вход (экран Login)»): те же значения, что ключ ряда кнопок
        /// (RebuildLoginButtons): перезапись мерок — Remeasure, вопрос вдвоём — Question, вход
        /// вдвоём — Duo, иначе фаза счёта с совпадением (Done.*, TimedOut.*), без сенсора —
        /// NoSensor, счёт — Counting.</summary>
        internal string LoginStep() => loginRitualState.LoginStep;
        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Сенсор запущен из последнего SetSensor: доступна кнопка «Перезаписать мерки» (S67, T71).</summary>
        internal bool sensorRunning; // internal: ProfileScreens (T111f8pr5)
        /// <summary>Сцены входа (S122, T110g): холст панели «Эталон» и холст панели «Вы», оба одним
        /// статичным видом; в панели «Вы» эталон невидим (ReferenceOpacity 0) и задаёт камеру.</summary>
        internal GhostCanvas loginLeaderScene => loginScenesView.LeaderScene; // internal: LoginScenePanels, LoginRitualState (T111f8lg2)
        internal readonly GhostCanvas loginUserScene; // internal: LoginScenePanels, LoginRitualState (T111f8lg2)
        /// <summary>Заголовок блока состояния входа (S63, T72a).</summary>
        internal TextBlock loginHeading => loginStateBlockView.Heading; // internal: DuoLoginStateView (T111f8lg1)
        /// <summary>Строка пояснения под заголовком входа (S63, T72a).</summary>
        internal TextBlock loginNote => loginStateBlockView.Note; // internal: DuoLoginStateView (T111f8lg1)
        /// <summary>Полоса прогресса человека: заполнение меняет UpdateLoginState (S63, T72a).</summary>
        internal Border loginProgress => loginStateBlockView.Progress; // internal: DuoLoginStateView (T111f8lg1)
        /// <summary>Ряд кнопок входа с переносом по ширине блока состояния (T110g3):
        /// перестраивает UpdateLoginState (S63, T72a).</summary>
        internal WrapPanel loginButtons => loginStateBlockView.Buttons; // internal: DuoLoginStateView (T111f8lg1)
        /// <summary>Ключ состояния ряда кнопок входа (T110z4): ряд перестраивается только при смене
        /// состояния, иначе кнопка под мышью заменяется новой между нажатием и отпусканием и клик
        /// не завершается. Show сбрасывает ключ при показе экрана входа. Живёт в LoginBlockUpdater
        /// (T111f8lg2); свойство-переходник с прежним именем.</summary>
        private string? loginButtonsKey
        {
            get => loginBlockUpdater.ButtonsKey;
            set => loginBlockUpdater.ButtonsKey = value;
        }
        /// <summary>Спокойный текст «Встаньте перед сенсором» поверх холста панели «Вы» (S122, T110g):
        /// виден, только когда кадра игрока нет; строится в BuildLoginUserSceneHost.</summary>
        internal TextBlock loginStandText = null!; // internal: LoginScenePanels, LoginRitualState (T111f8lg2)
        internal TextBlock duoLeftLine => loginDuoPanelView.DuoLeftLine; // internal: DuoLoginStateView (T111f8lg1)
        internal TextBlock duoRightLine => loginDuoPanelView.DuoRightLine; // internal: DuoLoginStateView (T111f8lg1)
        /// <summary>Состояние входа вдвоём и его показ (T111f8lg1): ленивый вид, состояние группы
        /// живёт в типе, элементы класса и операции приходят ему через chrome. (образец
        /// DuoLayoutView в MainWindow.Duo.cs).</summary>
        private DuoLoginStateView? duoLoginViewField;
        /// <summary>Состояние входа вдвоём и его показ: пишут и читают его же методы, читают
        /// диспетчер входа, вопрос на одиночном входе и свойства проверок; свойство внутреннее —
        /// его будут читать типы следующих шагов этой части.</summary>
        internal DuoLoginStateView duoLoginView => duoLoginViewField ??= new DuoLoginStateView(this);
        /// <summary>Вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1): в кадре
        /// двое и больше, счёт одного не окончен; вход вдвоём только после явного «да». В режиме
        /// перезаписи мерок и в режиме вдвоём вопрос не рисуется.</summary>
        private bool loginDuoConfirmOffer;
        /// <summary>Состояние ритуала одиночного входа (T111f8lg2): ленивый тип, состояние группы
        /// живёт в нём, элементы класса и операции приходят через chrome. (образец
        /// DuoLoginStateView, T111f8lg1).</summary>
        private LoginRitualState? loginRitualStateField;
        /// <summary>Состояние ритуала одиночного входа: пишут его же методы, читают панель
        /// сцены входа, блок состояния и переходники части; свойство внутреннее — его будут
        /// читать типы следующих шагов этой части.</summary>
        internal LoginRitualState loginRitualState => loginRitualStateField ??= new LoginRitualState(this);
        /// <summary>Показ блока состояния одиночного входа (T111f8lg2): ленивый тип, состояние
        /// группы (ключ ряда кнопок) живёт в нём, элементы класса и операции приходят через chrome.</summary>
        private LoginBlockUpdater? loginBlockUpdaterField;
        /// <summary>Показ блока состояния одиночного входа: его зовут диспетчер входа, вопрос
        /// на одиночном входе и вид входа вдвоём.</summary>
        internal LoginBlockUpdater loginBlockUpdater => loginBlockUpdaterField ??= new LoginBlockUpdater(this);
        /// <summary>Состояние ритуала: живёт в LoginRitualState (T111f8lg2); свойство-переходник
        /// с прежним именем поля — его пишут по имени тесты шага окна (FlowLoginSoloStepsTests).</summary>
        private RitualState ritualState
        {
            get => loginRitualState.RitualState;
            set => loginRitualState.RitualState = value;
        }
        /// <summary>Совпадение мерок с профилями: живёт в LoginRitualState (T111f8lg2); свойство-переходник
        /// с прежним именем поля — его пишут по имени тесты шага окна (FlowLoginSoloStepsTests).</summary>
        private ProfileMatch ritualMatch
        {
            get => loginRitualState.RitualMatch;
            set => loginRitualState.RitualMatch = value;
        }
        /// <summary>Режим перезаписи мерок: вход открыт с экрана профиля (S67, T72a).</summary>
        internal bool remeasureMode; // internal: LoginRitualState, LoginBlockUpdater (T111f8lg2)
    }
}
