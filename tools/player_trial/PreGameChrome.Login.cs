// PreGameChrome.Login.cs — экран входа: ритуал, вопросы «вдвоём?», выбор места, кнопки входа, вдвоём.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Login» в partial-класс, без изменения кода.
// T111f5d2e: кнопки входа, мест вдвоём, вопроса и ряда «Новый профиль» объявляют команды
// таблицы (FlowDecl), своих обработчиков Click и действий жеста у них нет; кивки и
// покачивания (HeadAnswer) и голос ведут события вида, как раньше.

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
        public Button? LoginDuoPlayButton => duoLoginOn && duoPlayButton.Visibility == Visibility.Visible ? duoPlayButton : null;
        /// <summary>Кнопка «Да, вдвоём» вопроса входа; вопрос не показан — null (trial-duel-change,
        /// T110z1; условие вопроса — свойство LoginDuoConfirmOffer, T110g3).</summary>
        public Button? LoginDuoConfirmButton => LoginDuoConfirmOffer
            && duoConfirmButton.Visibility == Visibility.Visible ? duoConfirmButton : null;
        /// <summary>Кнопка «Нет, один» вопроса входа; вопрос не показан — null (trial-duel-change,
        /// T110z1; условие вопроса — свойство LoginDuoConfirmOffer, T110g3).</summary>
        public Button? LoginDuoDeclineButton => LoginDuoConfirmOffer
            && duoDeclineButton.Visibility == Visibility.Visible ? duoDeclineButton : null;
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
        public Button? LoginDuoLeftSoloButton => duoLoginOn ? duoLeftSoloButton : null;
        /// <summary>Режим входа вдвоём: сцена и блок состояния на две строки (trial-duel, раздел 4, T107c2).</summary>
        public bool LoginDuoMode => duoLoginOn;
        /// <summary>Показан вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1):
        /// в режиме вдвоём и в перезаписи мерок вопрос не рисуется.</summary>
        public bool LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode;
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
            return FindDuoButton(side == 0 ? duoLeftRow : duoRightRow, text)
                ?? FindDuoButton(side == 0 ? duoLeftExtra : duoRightExtra, text);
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
                if (!duoLoginOn)
                {
                    return Rect.Empty;
                }

                try
                {
                    return loginDuoSceneFrame.TransformToAncestor(root).TransformBounds(
                        new Rect(0, 0, loginDuoSceneFrame.ActualWidth, loginDuoSceneFrame.ActualHeight));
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
        public Rect LoginStateBounds => LoginElementBounds(loginState);
        /// <summary>Границы строк мест и кнопок входа вдвоём в координатах корня (T110g2) —
        /// для проверки «строки мест и кнопки входа вдвоём внутри площади».</summary>
        public Rect LoginDuoRowsBounds => LoginElementBounds(loginDuoPanel);
        /// <summary>Границы подписи и рамки панели «Эталон» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginLeaderLabelBounds => LoginElementBounds(loginLeaderLabel);
        public Rect LoginLeaderFrameBounds => LoginElementBounds(loginLeaderFrame);
        /// <summary>Границы подписи и рамки панели «Вы» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginUserLabelBounds => LoginElementBounds(loginUserLabel);
        public Rect LoginUserFrameBounds => LoginElementBounds(loginUserFrame);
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
        private static GhostCanvas MakeLoginSceneCanvas()
        {
            var canvas = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(24),
                UserAtReferenceRoot = true,
            };
            canvas.SetLengths(GhostLengths.FromLeg(0.85));
            canvas.SetGroundShift(0);
            return canvas;
        }
        /// <summary>Холст панели «Вы» со спокойным текстом «Встаньте перед сенсором» поверх
        /// (S122, T110g): текст виден, только когда кадра игрока нет; видимость ведёт SetRitualScene.</summary>
        private Grid BuildLoginUserSceneHost()
        {
            var host = new Grid();
            host.Children.Add(loginUserScene);
            loginStandText = GameStyle.MakeText("Встаньте перед сенсором", 15, GameStyle.Solid(GameStyle.DimColor));
            loginStandText.HorizontalAlignment = HorizontalAlignment.Center;
            loginStandText.VerticalAlignment = VerticalAlignment.Center;
            loginStandText.TextWrapping = TextWrapping.Wrap;
            loginStandText.TextAlignment = TextAlignment.Center;
            loginStandText.Margin = new Thickness(24);
            loginStandText.IsHitTestVisible = false; // текст поверх холста, целей жеста не даёт (S74)
            host.Children.Add(loginStandText);
            return host;
        }
        /// <summary>Панель входа (S122, T110g): подпись «Эталон»/«Вы» шрифтом заголовков блока
        /// входа над рамкой; панель по центру колонки. Подпись отдаётся наружу (T110g2):
        /// высоту подписи снимает UpdateLoginPanelSizes.</summary>
        private static StackPanel MakeLoginScenePanel(string caption, Border frame, out TextBlock label)
        {
            label = GameStyle.MakeText(caption, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.Margin = new Thickness(0, 0, 0, 6);
            var panel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            panel.Children.Add(label);
            panel.Children.Add(frame);
            return panel;
        }
        /// <summary>Ширина и высота панелей входа (S122, T110g, T110g2): обе панели равны друг другу
        /// и вписываются с блоком состояния не уже 440 в ширину входа; шире 420 панели не растут.
        /// Высота холстов — не больше 520 и не больше высоты строк 2-6 экрана входа (83 из 100 долей)
        /// за вычетом подписи с её отступом 6, полей холста 24 сверху и снизу, рамки 1 и полей рамки
        /// 12 сверху и снизу, чтобы подписи и обе рамки были видны целиком. Вход ещё не размечен —
        /// панели остаются 420 на 520.</summary>
        private void UpdateLoginPanelSizes()
        {
            var total = loginScreen.ActualWidth;
            var totalHeight = loginScreen.ActualHeight;
            if (total <= 0 || totalHeight <= 0)
            {
                return;
            }

            const double panelChrome = (2 * 24) + 2 + (2 * 12); // поля холста 24, рамка 1, поля рамки 12
            const double stateChrome = 2 * 24; // поля блока состояния
            const double stateMinWidth = 440; // блок состояния не уже (S122, T110g)
            var width = Math.Floor(Math.Min(420.0,
                Math.Max(0.0, total - (stateMinWidth + stateChrome) - (2 * panelChrome)) / 2.0));
            loginLeaderScene.Width = width;
            loginUserScene.Width = width;

            // высота холстов (T110g2, S122): подписи и рамки панелей целиком в высоте строк 2-6
            const double rowsShare = 83.0 / 100.0; // строки 2-6 входа: 83 из 100 долей высоты
            const double panelHeightChrome = 6 + (2 * 24) + 2 + (2 * 12); // отступ подписи 6, поля холста 24, рамка 1, поля рамки 12
            var labelHeight = Math.Max(loginLeaderLabel.ActualHeight, loginUserLabel.ActualHeight);
            if (labelHeight <= 0)
            {
                labelHeight = 32; // подпись 24 пт до первой разметки: оценка высоты строки
            }

            var height = Math.Floor(Math.Min(520.0,
                Math.Max(0.0, (totalHeight * rowsShare) - labelHeight - panelHeightChrome)));
            loginLeaderScene.Height = height;
            loginUserScene.Height = height;
            if (ritualLeader != null)
            {
                ApplyLoginSceneView(); // ось корня по центру новой ширины (S122, T110g)
            }
        }
        /// <summary>Статичный вид обеих панелей входа (S122, T110g): одинаковый масштаб, линия пола
        /// и ось корня по центру холста — фигуры обеих панелей одного размера и одной высоты над полом.
        /// Масштаб и пол считаются по фактической высоте холста, а не от прежней сцены 520 (T110g2).</summary>
        private void ApplyLoginSceneView()
        {
            var sceneHeight = loginLeaderScene.Height;
            if (double.IsNaN(sceneHeight) || sceneHeight <= 0)
            {
                sceneHeight = 520; // до разметки: прежняя сцена 420 на 520 (S63, T72a)
            }

            var centerX = loginUserScene.Width / 2.0;
            loginLeaderScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
            loginUserScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
        }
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
        {
            loginLeaderScene.SetReference(leader);
            loginLeaderScene.SetUser(null, null); // в панели «Эталон» игрока нет (S122, T110g)
            loginUserScene.SetReference(leader); // невидимый эталон: цель камеры, ReferenceOpacity 0
            loginUserScene.SetUser(user, null);
            ritualLeader = leader;
            ApplyLoginSceneView();
            loginStandText.Visibility = user == null ? Visibility.Visible : Visibility.Collapsed;
            leaderCount = count;
            leaderCaption = caption;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }
        /// <summary>Состояние ритуала и совпадение с профилями: обновляет блок состояния входа (S63, T72a).</summary>
        public void SetRitual(RitualState state, ProfileMatch match, string hint)
        {
            ritualState = state;
            ritualMatch = match;
            ritualHint = hint;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }
        /// <summary>Вход вдвоём включён или выключен (trial-duel, раздел 4, T107c): сцена и блок
        /// состояния переключаются; при выключении строки мест очищаются. Повторный вызов с тем же
        /// значением ничего не меняет.</summary>
        public void SetLoginDuo(bool on)
        {
            if (duoLoginOn == on)
            {
                return;
            }

            duoLoginOn = on;
            loginDuoSceneFrame.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            loginLeaderPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            loginUserPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            if (on)
            {
                if (CurrentScreen == PreGameScreen.Login)
                {
                    UpdateLoginDuo();
                }

                return;
            }

            duoLeftLine.Text = string.Empty;
            duoRightLine.Text = string.Empty;
            duoPlayVisible = false;
            duoLeftButtons = DuoSlotButtons.None;
            duoRightButtons = DuoSlotButtons.None;
            duoHeading = string.Empty;
            duoNote = string.Empty;
            HeadAnswer = (null, null); // уход с входа вдвоём: ответ голосом без места снят (T110aa)
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLoginState();
            }
        }
        /// <summary>Сцена входа вдвоём (trial-duel, раздел 4, T107c): призрак-руководитель в центре,
        /// силуэты мест слева и справа; счёт руководителя общий с одиночным входом.</summary>
        public void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption)
        {
            SetDuoSilhouette(loginDuoCenter, leader);
            SetDuoSilhouette(loginDuoLeft, left);
            SetDuoSilhouette(loginDuoRight, right);
            leaderCount = count;
            leaderCaption = caption;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }
        /// <summary>Состояние входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, прогресс мест; кнопки каждого места по результату счёта и «Играть
        /// вдвоём» — только когда за обоими местами закреплены профили (T107c2).</summary>
        public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible)
        {
            duoHeading = heading;
            duoNote = note;
            duoLeftLineText = leftLine;
            duoRightLineText = rightLine;
            duoLeftProgress01 = leftProgress01;
            duoRightProgress01 = rightProgress01;
            duoLeftButtons = leftButtons;
            duoRightButtons = rightButtons;
            duoPlayVisible = playVisible;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLoginDuo();
            }
        }
        /// <summary>«Войти вдвоём» на одиночном входе (trial-duel, раздел 4, T107c2): счёт
        /// окончен и в кадре два человека и больше — кнопка рядом с кнопками результата.</summary>
        public void SetDuoJoinOffer(bool on)
        {
            if (duoJoinOffer == on)
            {
                return;
            }

            duoJoinOffer = on;
            if (CurrentScreen == PreGameScreen.Login && !duoLoginOn)
            {
                UpdateLoginState();
            }
        }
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
            if (CurrentScreen == PreGameScreen.Login && !duoLoginOn)
            {
                UpdateLoginState();
            }
        }
        /// <summary>Силуэт места на сцене входа вдвоём (T107c): копия призрака руководителя,
        /// масштаб вписывает позу в колонку силуэта; человека на месте нет — силуэт прячется.</summary>
        private void SetDuoSilhouette(GhostCanvas canvas, CanonicalFrame? frame)
        {
            if (frame == null)
            {
                canvas.Visibility = Visibility.Collapsed;
                return;
            }

            canvas.Visibility = Visibility.Visible;
            canvas.SetReference(frame);
            var hScale = (520 * 0.84) / 1.9;
            var widthM = canvas.ReferencePoseWidthM();
            var scale = widthM > 0.3 ? Math.Min(hScale, (canvas.Width * 0.88) / widthM) : hScale;
            canvas.SetStaticView(scale, 520 * 0.92, canvas.Width / 2);
        }
        /// <summary>Вид блока состояния входа по режиму (T107c): duo — две строки, иначе одиночный.</summary>
        private void UpdateLogin()
        {
            if (duoLoginOn)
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
        private void UpdateLoginDuo()
        {
            loginHeading.Text = duoHeading;
            loginNote.Text = duoNote;
            var showDigit = leaderCount > 0 && !duoPlayVisible;
            loginDigit.Text = showDigit
                ? leaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            loginDigitCaption.Text = showDigit ? leaderCaption : string.Empty;
            loginProgress.Visibility = Visibility.Collapsed;
            loginButtons.Visibility = Visibility.Collapsed;
            loginDuoPanel.Visibility = Visibility.Visible;
            duoLeftLine.Text = duoLeftLineText;
            duoRightLine.Text = duoRightLineText;
            if (duoLeftBar.Child is Border leftFill)
            {
                leftFill.Width = Math.Max(0.0, Math.Min(1.0, duoLeftProgress01)) * 320;
            }

            if (duoRightBar.Child is Border rightFill)
            {
                rightFill.Width = Math.Max(0.0, Math.Min(1.0, duoRightProgress01)) * 320;
            }

            duoLeftSoloButton.Visibility = duoLeftButtons == DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            duoRightSoloButton.Visibility = duoRightButtons == DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            RebuildDuoExtraRow(duoLeftExtra, duoLeftButtons, PlayerSide.Left);
            RebuildDuoExtraRow(duoRightExtra, duoRightButtons, PlayerSide.Right);
            duoPlayButton.Visibility = duoPlayVisible ? Visibility.Visible : Visibility.Collapsed;

            // ответ голосом без места (T110aa, S23): «да» и «нет» идут в окно, адресата и
            // однозначность решает правило ответов (DuoLoginAnswers.Decide)
            void VoiceYes()
            {
                DuoAnswerRequested?.Invoke(true);
            }

            void VoiceNo()
            {
                DuoAnswerRequested?.Invoke(false);
            }

            HeadAnswer = (VoiceYes, VoiceNo);
        }
        /// <summary>Ряд строки места входа вдвоём: строка с переносом по словам и «Войти одному»
        /// в одном ряду (trial-duel, раздел 4, T107c, T107c2); кнопка прячется до конца счёта.</summary>
        private static void BuildDuoSideRow(StackPanel row, TextBlock line, Button solo)
        {
            line.VerticalAlignment = VerticalAlignment.Center;
            line.Width = 360;
            line.TextWrapping = TextWrapping.Wrap;
            row.Children.Add(line);
            solo.Margin = new Thickness(12, 0, 0, 0);
            solo.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(solo);
        }
        /// <summary>Кнопки результата места под строкой (trial-duel, раздел 4, T107c2): «Это я»
        /// и «Выбрать профиль» при предложении, «Выбрать профиль» и «Новый профиль» без узнавания;
        /// до конца счёта и с закреплённым профилем ряд пуст. Кнопки объявляют команды таблицы
        /// (T111f5d2e): Duo.SlotAccept:, Duo.SlotProfile:, Duo.SlotNewProfile: со стороной места.</summary>
        private void RebuildDuoExtraRow(StackPanel row, DuoSlotButtons buttons, PlayerSide side)
        {
            row.Children.Clear();
            row.Margin = buttons == DuoSlotButtons.None || buttons == DuoSlotButtons.Solo
                ? new Thickness(0)
                : new Thickness(0, 8, 0, 0);
            if (buttons == DuoSlotButtons.Confirm)
            {
                row.Children.Add(MakeCommandButton("Это я", 180, true, Targets.DuoSlotAccept(side.ToString())));
                row.Children.Add(MakeCommandButton("Выбрать профиль", 200, false, Targets.DuoSlotProfile(side.ToString())));
            }
            else if (buttons == DuoSlotButtons.Choose)
            {
                row.Children.Add(MakeCommandButton("Выбрать профиль", 200, false, Targets.DuoSlotProfile(side.ToString())));
                row.Children.Add(MakeCommandButton("Новый профиль", 200, false, Targets.DuoSlotNewProfile(side.ToString())));
            }
        }
        /// <summary>Кнопка с командой таблицы и промежутком 12, как в ряду кнопок входа
        /// (T107c2; T111f5d2e): ряд мест вдвоём и ряд входа; мышь и жест ведёт таблица,
        /// своего обработчика нет.</summary>
        private Button MakeCommandButton(string text, double width, bool primary, string target)
        {
            var button = primary ? GameStyle.MakePrimaryButton(text, width) : GameStyle.MakeSecondaryButton(text, width);
            button.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            return button;
        }
        /// <summary>Готовая кнопка ряда входа с командой таблицы (T111f5d2ze): промежуток 12,
        /// как AddLoginButton, и объявление команды средствами FlowDecl, как MakeCommandButton;
        /// своего обработчика Click и действия жеста у кнопки нет — мышь и жест ведёт таблица.</summary>
        private void AddCommandLoginButton(Button button, string target)
        {
            button.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            loginButtons.Children.Add(button);
        }
        /// <summary>Полоса прогресса места входа вдвоём — как полоса одиночного входа (T107c).</summary>
        private static Border MakeDuoBar()
        {
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            return new Border
            {
                Width = 320,
                Height = 8,
                Margin = new Thickness(0, 8, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = GameStyle.Solid(GameStyle.TrackColor),
                Child = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Background = fillBrush,
                },
            };
        }
        /// <summary>Обновляет блок состояния входа (S63, T72a): заголовок, пояснение, цифру счёта,
        /// полосу прогресса и кнопки по состоянию ритуала, совпадению и режиму перезаписи.</summary>
        private void UpdateLoginState()
        {
            // вопрос «Играем вдвоём?» (trial-duel-change, T110z1, S1): показан вместо блока
            // состояния — цифра счёта, полоса прогресса и подсказка окна не рисуются; в режиме
            // перезаписи мерок вопроса нет
            if (LoginDuoConfirmOffer)
            {
                loginDuoPanel.Visibility = Visibility.Collapsed;
                loginProgress.Visibility = Visibility.Collapsed;
                loginButtons.Visibility = Visibility.Visible;
                loginHeading.Text = "В кадре двое. Играем вдвоём?";
                loginNote.Text = "Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра";
                loginDigit.Text = string.Empty;
                loginDigitCaption.Text = string.Empty;
                if (loginProgress.Child is Border confirmFill)
                {
                    confirmFill.Width = 0;
                }

                RebuildLoginButtons(false, false);
                return;
            }

            // блок входа вдвоём виден только в режиме duo (его ведёт UpdateLoginDuo)
            loginDuoPanel.Visibility = Visibility.Collapsed;
            loginProgress.Visibility = Visibility.Visible;
            loginButtons.Visibility = Visibility.Visible;
            var phase = ritualState.Phase;
            var profile = ritualMatch.Profile;
            // итог ритуала: Done (мерки «в стороны») или TimedOut с мерками стойки (S63); в перезаписи узнавания нет
            // вычисление совпадения одно на фичу и вид (T111f4): те же пороги читает MatchKind фичи
            var (final, known, suggest) = LoginFeature.LoginMatch(ritualState, ritualMatch, remeasureMode);

            // заголовок (S63, T72a; specs/player/trial-labels.md, раздел 5): в перезаписи имя режима;
            // после ритуала приветствие, вопрос или «Похоже, вы здесь впервые»; при таймауте
            // успокаивающая строка; иначе подсказка окна, а при пустой — приглашение к ритуалу
            if (remeasureMode)
            {
                loginHeading.Text = remeasureName.Length > 0 ? "Перезапись мерок: " + remeasureName : "Перезапись мерок";
            }
            else if (known)
            {
                loginHeading.Text = "Привет, " + profile!.Name;
            }
            else if (suggest)
            {
                loginHeading.Text = "Это вы, " + profile!.Name + "?";
            }
            else if (phase == RitualPhase.Done)
            {
                loginHeading.Text = "Похоже, вы здесь впервые";
            }
            else if (phase == RitualPhase.TimedOut)
            {
                loginHeading.Text = "Не получилось, повторим";
            }
            else
            {
                // без сенсора причина названа заголовком
                loginHeading.Text = ritualHint.Length > 0
                    ? ritualHint
                    : sensorRunning ? "Встаньте перед сенсором и повторяйте за призраком" : "Сенсор не подключён";
            }

            // пояснение (S63; specs/player/trial-labels.md, раздел 5): числа сходства на экране нет
            // (оно в журнале окна); до финала ритуала и в перезаписи — по сенсору (без сенсора —
            // как смотреть треки и как получить оценку); после финала узнавание и «Это вы, Имя?» —
            // пусто, полный ритуал без совпадения зовёт создать или выбрать профиль, иначе ветка
            // таймаута (final гарантирует Done или TimedOut)
            if (!final)
            {
                loginNote.Text = sensorRunning
                    ? string.Empty
                    : "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else if (phase == RitualPhase.TimedOut)
            {
                // таймаут (specs/player/trial-scene.md, S111, T109s): ритуал перезапустится сам через
                // 1,5 секунды, подсказка зовёт встать в кадр и повторить — и при узнавании по стойке тоже;
                // кнопки «Повторить» больше нет
                loginNote.Text = ritualHint.Length > 0 ? ritualHint : "Встаньте в кадр и повторите";
            }
            else if (known)
            {
                loginNote.Text = string.Empty; // вход выполнится сам через две секунды (S60); кивок входит сразу (S121)
            }
            else if (suggest)
            {
                // ответ головой (S121, T110b; specs/player/trial-labels.md, «Ответ головой…»):
                // слот один — подсказка одной строкой, перенос ведёт ширина
                loginNote.Text = "Кивните: это я. Покачайте головой: другой профиль";
            }
            else if (phase == RitualPhase.Done)
            {
                // вторая строка — ответ головой этого состояния (T110z4): кивок «Новый профиль»,
                // покачивание «Выбрать профиль», те же действия, что у кнопок ряда
                loginNote.Text = "Создайте профиль или выберите из списка"
                    + "\nКивните — новый профиль, покачайте головой — выбрать из списка";
            }
            else
            {
                loginNote.Text = "Повторите движение за призраком или выберите профиль из списка";
            }

            // цифра счёта (S63, T72a): счёт руководителя виден, пока ритуал не завершён и не сорван
            var showDigit = leaderCount > 0 && phase != RitualPhase.Done && phase != RitualPhase.TimedOut;
            loginDigit.Text = showDigit
                ? leaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            loginDigitCaption.Text = showDigit ? leaderCaption : string.Empty;

            // полоса прогресса человека (S63, T72a): заполнение слева шириной Progress01 * 320
            if (loginProgress.Child is Border fill)
            {
                fill.Width = Math.Max(0.0, Math.Min(1.0, ritualState.Progress01)) * 320;
            }

            RebuildLoginButtons(known, suggest);
        }
        /// <summary>Ряд кнопок входа с промежутком 12 по состоянию (S63, T72a);
        /// в режиме перезаписи мерок добавляется «Отмена». После ритуала при узнавании
        /// или предложении задаёт ответ головой (S121, T110b) теми же действиями.</summary>
        private void RebuildLoginButtons(bool known, bool suggest)
        {
            // ключ состояния ряда (T110z4): тот же — выходим, не трогая ряд и HeadAnswer, иначе
            // SetRitual каждым тиком заменял бы кнопку под мышью новой и клик не завершался
            var key = $"{ritualState.Phase}|{known}|{suggest}|{sensorRunning}|{duoJoinOffer}|{LoginDuoConfirmOffer}|{remeasureMode}";
            if (key == loginButtonsKey)
            {
                return;
            }

            loginButtonsKey = key;
            loginButtons.Children.Clear();
            HeadAnswer = (null, null); // вопроса нет, пока его не поставит ветка после ритуала (S121)
            // вопрос «Играем вдвоём?» (trial-duel-change, T110z1, S1): в ряду две кнопки, других
            // кнопок входа нет; ответ головой — те же действия (S121): кивок «Да, вдвоём»,
            // покачивание «Нет, один»
            if (LoginDuoConfirmOffer)
            {
                void Confirm()
                {
                    DuoConfirmRequested?.Invoke(); // «Да, вдвоём»: вход вдвоём ведёт окно (T110z1)
                }

                void Decline()
                {
                    DuoDeclineRequested?.Invoke(); // «Нет, один»: вопрос закрывается (T110z1, S13)
                }

                HeadAnswer = (Confirm, Decline);
                duoConfirmButton.Visibility = Visibility.Visible;
                duoDeclineButton.Visibility = Visibility.Visible;
                loginButtons.Children.Add(duoConfirmButton);
                loginButtons.Children.Add(duoDeclineButton);
                return;
            }

            void Accept()
            {
                LoginAccepted?.Invoke(); // «Это я» (S58, T72a)
            }

            void PickProfile()
            {
                ProfileOpened?.Invoke(); // «Выбрать профиль» (S67)
            }

            var phase = ritualState.Phase;
            if (phase == RitualPhase.Done)
            {
                if (known)
                {
                    HeadAnswer = (Accept, null); // кивок входит сразу, не дожидаясь двух секунд (S121)
                    loginButtons.Children.Add(MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe));
                }
                else if (suggest)
                {
                    HeadAnswer = (Accept, PickProfile); // кивок «Это я», покачивание «Выбрать профиль» (S121)
                    loginButtons.Children.Add(MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe));
                    AddCommandLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
                    loginButtons.Children.Add(MakeCommandButton("Новый профиль", 200, primary: false, Targets.LoginNewProfile));
                }
                else
                {
                    // без совпадения тоже есть ответ головой (T110z4): кивок «Новый профиль»,
                    // покачивание «Выбрать профиль» — те же действия, что у кнопок ряда
                    HeadAnswer = (OpenNewProfileScreen, PickProfile);
                    loginButtons.Children.Add(MakeCommandButton("Новый профиль", 200, primary: true, Targets.LoginNewProfile));
                    AddCommandLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
                }
            }
            else if (phase == RitualPhase.TimedOut)
            {
                // «Повторить» больше нет (specs/player/trial-scene.md, S111, T109s): через 1,5 секунды
                // ритуал начинается сам; «Это я» и «Выбрать профиль» остаются — выбор, кем входить,
                // после выбора нужен пройденный ритуал (узнавание по меркам, как раньше)
                if (known || suggest)
                {
                    HeadAnswer = (Accept, suggest ? (Action?)PickProfile : null);
                    loginButtons.Children.Add(MakeCommandButton("Это я", 180, primary: true, Targets.LoginThisIsMe));
                }
                else
                {
                    // таймаут без совпадения: и кивок, и покачивание открывают выбор профиля (T110z4)
                    HeadAnswer = (PickProfile, PickProfile);
                }

                AddCommandLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
            }
            else if (!sensorRunning)
            {
                AddCommandLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), Targets.LoginPickProfile);
            }

            // «Войти вдвоём» (trial-duel, раздел 4, T107c2): счёт одного окончен, в кадре два
            // человека и больше — режим входа не меняется, кнопка ведёт на вход вдвоём с начала;
            // команда Duo.Join ведёт таблица (T111f5d2e)
            if (duoJoinOffer && !remeasureMode)
            {
                loginButtons.Children.Add(MakeCommandButton("Войти вдвоём", 200, primary: false, Targets.DuoJoin));
            }

            if (remeasureMode)
            {
                AddLoginButton(GameStyle.MakeSecondaryButton("Отмена", 180), () => ProfileClosed?.Invoke());
            }
        }
        /// <summary>Шаг экрана входа для читателя шага окна (T111f4, specs/player/trial-pregame-states.md,
        /// «Шаги экранов», таблица «Вход (экран Login)»): те же значения, что ключ ряда кнопок
        /// (RebuildLoginButtons): перезапись мерок — Remeasure, вопрос вдвоём — Question, вход
        /// вдвоём — Duo, иначе фаза счёта с совпадением (Done.*, TimedOut.*), без сенсора —
        /// NoSensor, счёт — Counting.</summary>
        internal string LoginStep()
        {
            if (remeasureMode)
            {
                return "Remeasure"; // режим перезаписи (S67)
            }

            if (LoginDuoConfirmOffer)
            {
                return "Question"; // вопрос «Играем вдвоём?» (trial-duel-change, T110z1)
            }

            if (LoginDuoMode)
            {
                return "Duo"; // вход вдвоём (trial-duel, раздел 4, T107c2)
            }

            var (_, known, suggest) = LoginFeature.LoginMatch(ritualState, ritualMatch, remeasureMode);
            if (ritualState.Phase == RitualPhase.Done)
            {
                return known ? "Done.Known" : suggest ? "Done.Suggest" : "Done.None";
            }

            if (ritualState.Phase == RitualPhase.TimedOut)
            {
                return known ? "TimedOut.Known" : suggest ? "TimedOut.Suggest" : "TimedOut.None";
            }

            return !sensorRunning ? "NoSensor" : "Counting";
        }
        /// <summary>Кнопка в ряд кнопок входа с промежутком 12 (S63, T72a).</summary>
        private void AddLoginButton(Button button, Action onClick)
        {
            button.Margin = new Thickness(0, 0, 12, 0);
            button.Click += (s, e) => onClick();
            loginButtons.Children.Add(button);
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Сенсор запущен из последнего SetSensor: доступна кнопка «Перезаписать мерки» (S67, T71).</summary>
        private bool sensorRunning;
        /// <summary>Сцены входа (S122, T110g): холст панели «Эталон» и холст панели «Вы», оба одним
        /// статичным видом; в панели «Вы» эталон невидим (ReferenceOpacity 0) и задаёт камеру.</summary>
        private readonly GhostCanvas loginLeaderScene;
        private readonly GhostCanvas loginUserScene;
        /// <summary>Заголовок блока состояния входа (S63, T72a).</summary>
        private readonly TextBlock loginHeading;
        /// <summary>Строка пояснения под заголовком входа (S63, T72a).</summary>
        private readonly TextBlock loginNote;
        /// <summary>Полоса прогресса человека: заполнение меняет UpdateLoginState (S63, T72a).</summary>
        private readonly Border loginProgress;
        /// <summary>Ряд кнопок входа с переносом по ширине блока состояния (T110g3):
        /// перестраивает UpdateLoginState (S63, T72a).</summary>
        private readonly WrapPanel loginButtons;
        /// <summary>Ключ состояния ряда кнопок входа (T110z4): ряд перестраивается только при смене
        /// состояния, иначе кнопка под мышью заменяется новой между нажатием и отпусканием и клик
        /// не завершается. Show сбрасывает ключ при показе экрана входа.</summary>
        private string? loginButtonsKey;
        /// <summary>Спокойный текст «Встаньте перед сенсором» поверх холста панели «Вы» (S122, T110g):
        /// виден, только когда кадра игрока нет; строится в BuildLoginUserSceneHost.</summary>
        private TextBlock loginStandText = null!;
        /// <summary>Руководитель последнего SetRitualScene (S122, T110g): после смены ширины панелей
        /// статичный вид переигрывается, если руководитель уже подан.</summary>
        private CanonicalFrame? ritualLeader;
        private readonly TextBlock duoLeftLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
        private readonly TextBlock duoRightLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
        /// <summary>Вход вдвоём показан: сцена и блок состояния на две строки.</summary>
        private bool duoLoginOn;
        private string duoHeading = string.Empty;
        private string duoNote = string.Empty;
        private string duoLeftLineText = string.Empty;
        private string duoRightLineText = string.Empty;
        private double duoLeftProgress01;
        private double duoRightProgress01;
        private DuoSlotButtons duoLeftButtons = DuoSlotButtons.None;
        private DuoSlotButtons duoRightButtons = DuoSlotButtons.None;
        /// <summary>«Играть вдвоём» показана: за обоими местами закреплены профили (T107c2).</summary>
        private bool duoPlayVisible;
        /// <summary>«Войти вдвоём» на одиночном входе: счёт окончен, в кадре два человека и больше (T107c2).</summary>
        private bool duoJoinOffer;
        /// <summary>Вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1): в кадре
        /// двое и больше, счёт одного не окончен; вход вдвоём только после явного «да». В режиме
        /// перезаписи мерок и в режиме вдвоём вопрос не рисуется.</summary>
        private bool loginDuoConfirmOffer;
        /// <summary>Состояние ритуала из последнего SetRitual (S63, T72a).</summary>
        private RitualState ritualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        /// <summary>Совпадение мерок с профилями из последнего SetRitual (S63, T72a).</summary>
        private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);
        /// <summary>Подсказка окна из последнего SetRitual: показывается вместо приглашения (S63, T72a).</summary>
        private string ritualHint = string.Empty;
        /// <summary>Счёт руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private int leaderCount;
        /// <summary>Подпись счёта руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private string leaderCaption = string.Empty;
        /// <summary>Режим перезаписи мерок: вход открыт с экрана профиля (S67, T72a).</summary>
        private bool remeasureMode;
        /// <summary>Ответ голосом без места на входе вдвоём (T110aa, S23): истина — «да»,
        /// ложь — «нет»; голос не знает, кто сказал, адресата и однозначность решает окно
        /// (DuoLoginAnswers.Decide).</summary>
        public event Action<bool>? DuoAnswerRequested;
    }
}
