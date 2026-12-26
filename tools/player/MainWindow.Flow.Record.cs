// MainWindow.Flow.Record.cs — окно: подписки на события вида семейства Record (T111f5d2,
// specs/player/architecture.md): карточка записи (RecordCardFeature), экраны показа
// (MediaFeature), ракурсы (ViewsFeature); «Назад к записям», скорость и «Сразу танцевать»
// по экрану кнопки. Строки подписок перенесены из MainWindow.cs слово в слово; порядок
// подписок прежний: вызовы методов стоят в MainWindow.cs на местах первых строк блока.
// T111f5d2a3: те же тела зовут регистрации действий таблицы (RegisterRecordFlowActions).
// T111f5d2d: командами таблицы стали «Ракурс ›», «Старт», кнопки показа, число ракурсов и
// положения «Ракурса»; их события остались без подъёмов и объявлений (PreGameChrome.cs),
// подписки сняты. T111f5d2i: подписка RecordOpened снята — карточка записи объявляет команду
// Record.Open тем же путём, что кнопки; подъёмов события нет (объявление снято).
// Подписка TakeSelected снята (T111f5d2z): единственный подъём был в мёртвом StepTake,
// выбор соседнего исполнения на карточке — команда таблицы (T111f5d2d). Осталась
// подписка ViewCameraSelected (ряд-исполнение внутри PickCardViewAndClose); скорость
// идёт командой таблицы (T111f11c). Подписка RecommendationOpened снята
// (T111f5d2zb2): строка рекомендаций — команда Recommend.Open, то же действие зовёт
// регистрация RecommendOpenPrefix.
// T111f4c: читатель шага «Ракурса» (Main/Second по признаку ряда второго ракурса вида,
// открытая поверхность SecondRowOpen) и действие Camera.RowBack строк Back и Cancel шагов
// Camera.Main и Camera.Second (тело различает цель по step.To); существующий метод вида
// CameraRowBack остаётся у шапки и строк шагов (T111f4k3a: регистрация моста
// LegacyCameraRowBack снята).
// T111f4: условие клетки «Ракурс ›» CameraSecondRowOpen — та же поверхность вида,
// регистрация лямбдой рядом с читателем шага экрана (SubscribeRecordPreviewFlow).
// T111f11b: голосовые команды «Записей» и карточки записи («связка N», скорость, ракурс,
// число ракурсов) идут строками таблицы — регистрации действий здесь; условие
// «связки N» RecordTypeAvailable читает вид и регистрируется в SubscribeRecordPreviewFlow.
using System;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность узла семейства Record для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface IRecordFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void OpenRecordFromLibrary(string seq);
        void OpenRecordFromCard(string seq);
        /// <summary>Условие PreviewOfferWanted строки «Старта» карточки (T111f4h):
        /// предложение показа записи карточки ещё не показано и попытки нет в истории;
        /// читает запись карточки, а не загруженную запись (условие вычисляется до
        /// действия).</summary>
        bool PreviewOfferWanted();
        /// <summary>Действие Record.OfferPreview (T111f4h): прежняя ветка предложения
        /// показа «Старта» карточки.</summary>
        void OfferPreview();
        /// <summary>Действие Record.Start строк попытки (T111f4h): прежняя ветка старта
        /// «Старта» карточки.</summary>
        void StartRecord();
        void StartPreview();
        void DancePreview();
        void BackToLibrary();
        void PickCardView(int number);
        void PickSecondView(int number);
        /// <summary>Выбор положения основного ряда «Ракурса» и закрытие экрана на карточку
        /// записи (T111f5d2d): прежнее тело кнопки целиком, порядок прежний (S146).</summary>
        void PickCardViewAndClose(int number);
        void SetViewsCount(int count);
        void BackToCameraMainRow();
        void SetGenre(string genreCode);
        void SetClass(bool advanced, bool full);
        void OpenSecondRow();
        /// <summary>Голосовое «связка N» на «Записях» (T111f11b, S2): запись с номером
        /// на открытой вкладке класса есть — открытие её карточки, записи нет — без действия.</summary>
        void OpenRecordOfType(int number);
        /// <summary>Голосовые «медленнее» и «быстрее» на карточке записи (T111f11b, S5):
        /// одна ступень среди ступеней скорости, на краю — на месте.</summary>
        void StepSpeed(int direction);
        /// <summary>Голосовая «обычная скорость» и ступень строки Speed (T111f11b, S5):
        /// значение скорости идёт в метод SetSpeed фичи карточки записи (T111f12b).</summary>
        void SetSpeed(double value);
        /// <summary>Голосовой «ракурс N» на карточке записи (T111f11b, S2): выбор положения
        /// на карточке (положение недоступно — без действия).</summary>
        void CardViewAngle(int number);
        /// <summary>Back и Cancel на шагах «Ракурса» (T111f4c): путь берёт из step.To —
        /// Camera.Main закрывает ряд второго ракурса, экран тот же; Record — выход на
        /// карточку записи, тот же, что у вида; прежний шаг при необходимости в step.From,
        /// состояние автомата тело не читает.</summary>
        void CameraRowBack(FlowStep step);
    }

    internal sealed partial class MainWindow : IRecordFlowNode
    {
        internal void SubscribeRecordFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка RecordOpened снята (T111f5d2i): карточка записи — команда Record.Open,
            // тело зовёт регистрация RecordOpenPrefix; из библиотеки берётся запомненное
            // исполнение связки (T95, раздел 5)
            preGame.LibraryRequested += () => preGame.Show(PreGameScreen.Records); // «Назад» карточки и шапки ведут к записям стиля (S145)
            // подписка StartRequested снята (T111f5d2d): «Старт» — команда Record.Start, тело
            // зовут регистрации Record.OfferPreview и Record.Start (node.OfferPreview,
            // node.StartRecord, T111f4h); объявление события снято
        }

        internal void SubscribeRecordPreviewFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // Экраны показа (S106, dance-flow.md, T109o2): «Посмотреть» — режим показа,
            // «Сразу танцевать» и «Танцевать» — попытка (через ожидание начальной позы при
            // сенсоре), «К трекам» экрана «Показ закончен» — в главное меню.
            // T111f5d2d: подписки PreviewWatchSelected, PreviewDanceSelected,
            // PreviewDoneDanceSelected, PreviewDoneLibrarySelected, ViewsCountSelected и
            // SecondViewSelected сняты — их кнопки стали командами таблицы, те же тела
            // зовут регистрации RegisterRecordFlowActions; объявления событий сняты.
            preGame.ViewCameraSelected += PickCardView; // выбор положения на экране «Ракурс» (S146, T109lc): продолжение PickCardViewAndClose вида — команды Camera.Pick (T111f5d2d)
            // читатель шага «Ракурса» (T111f4c): шаг из открытой поверхности вида — признака
            // ряда второго ракурса; Main в основном ряду, Second в ряду второго
            stepReaders.Register(PreGameScreen.Camera, () => preGame.SecondRowOpen ? "Second" : "Main");
            // условие клетки «Ракурс ›» (T111f4, правило связки): тот же признак вида, что
            // читает читатель шага экрана Camera, без нового члена IRecordFlowNode
            guards.Register(PreGameGuards.CameraSecondRowOpen, step => preGame.SecondRowOpen);
            // условие «связки N» на «Записях» (T111f11a, T111f11b): условие читает вид,
            // окно реализует явно рядом с CameraSecondRowOpen, без члена IRecordFlowNode
            guards.Register(PreGameGuards.RecordTypeAvailable, step => preGame.RecordOfType(Targets.Number(step)) != null);
        }

        /// <summary>Тело команд Record.Open и Recommend.Open (регистрации RecordOpenPrefix
        /// и RecommendOpenPrefix): из библиотеки берётся запомненное исполнение связки.</summary>
        private void OpenRecordFromLibrary(string seq)
        {
            OpenRecord(ResolveTake(seq));
        }

        /// <summary>Тело команд Preview.Dance и PreviewDone.Dance, прежде подписок
        /// PreviewDanceSelected и PreviewDoneDanceSelected (T111f5d2a3): попытка без
        /// оформления до игры.</summary>
        private void DancePreview()
        {
            ShowPreGame(false);
            StartAttempt();
        }

        /// <summary>Условия строк семейства Record до игры (T111f4c-j) регистрируются здесь.
        /// T111f4h: условие предложения показа; GateWanted строки не регистрируют — имя
        /// называет условие ступени Play, зарегистрированное той же проверкой
        /// (MainWindow.Input.cs, RegisterFlowGuards). Условие ряда второго ракурса
        /// CameraSecondRowOpen (T111f4) регистрирует SubscribeRecordPreviewFlow: лямбда на
        /// данные вида рядом с читателем шага экрана Camera, как у условий Misc.</summary>
        internal static void RegisterRecordFlowGuards(FlowGuards guards, IRecordFlowNode node)
        {
            guards.Register(PreGameGuards.PreviewOfferWanted, step => node.PreviewOfferWanted());
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Record
        /// (T111f5d2a3, specs/player/architecture.md:341): имена — действия строк
        /// таблицы, тела — те же методы узла, что зовут подписки; ввидовые Show идут через
        /// ShowScreen. У строк старта попытки имя действия не равно цели кнопки (T111f4h):
        /// Record.OfferPreview, Record.Start, Record.Watch, Record.Dance. Регистрации зовут
        /// переведённые кнопки видов; поведение игры не меняется.</summary>
        internal static void RegisterRecordFlowActions(FlowActions actions, IRecordFlowNode node)
        {
            actions.Register(Targets.RecordOpenStyles, step => node.ShowScreen(PreGameScreen.Styles)); // «Танцевать» библиотеки: вид звал Show(Styles) (PreGameChrome.Menu.cs:45); T111f4h: имя действия Record.OpenStyles, «Record.Dance» отдано строкам попытки
            actions.Register(Targets.RecordGenrePrefix, step => node.SetGenre(Targets.AfterColon(step))); // полоса стилей на «Стилях»: ведёт на «Записи» (T111f5d2z1)
            actions.Register(Targets.RecordClassBasic, step => node.SetClass(false, false)); // вкладки класса на «Записях»: экран тот же (T111f5d2z1)
            actions.Register(Targets.RecordClassAdvanced, step => node.SetClass(true, false));
            actions.Register(Targets.RecordClassFull, step => node.SetClass(false, true));
            actions.Register(Targets.RecordOpenPrefix, step => node.OpenRecordFromLibrary(Targets.AfterColon(step)));
            actions.Register(Targets.RecordTakePrefix, step => node.OpenRecordFromCard(Targets.AfterColon(step)));
            actions.Register(Targets.RecordOfferPreview, step => node.OfferPreview()); // строка «Старта» под условием предложения показа (T111f4h)
            actions.Register(Targets.RecordStart, step => node.StartRecord()); // строки «Старта», «Сразу танцевать» и «Танцевать» без условия: попытка из окна (T111f4h)
            actions.Register(Targets.RecordCamera, step => node.ShowScreen(PreGameScreen.Camera)); // «Ракурс ›» карточки: Show в виде (PreGameChrome.Card.cs:257)
            actions.Register(Targets.RecordWatch, step => node.StartPreview()); // строка «Посмотреть»: показ уводит окно на игровой экран показа (T111f5d2a5)
            actions.Register(Targets.RecordDance, step => node.DancePreview()); // строки «Сразу танцевать» и «Танцевать» после показа: попытка из окна (T111f4h)
            actions.Register(Targets.PreviewDoneLibrary, step => node.BackToLibrary());
            actions.Register(Targets.CameraPickPrefix, step => node.PickCardViewAndClose(Targets.Number(step))); // выбор и закрытие экрана — PickCardViewAndClose вида (T111f5d2d)
            actions.Register(Targets.CameraSecondPrefix, step => node.PickSecondView(Targets.Number(step)));
            actions.Register(Targets.CameraViews, step => node.ShowScreen(PreGameScreen.Views)); // «Ракурсы ›» экрана «Ракурс»: Show в виде (PreGameChrome.Camera.cs:129)
            actions.Register(Targets.CameraMain, step => node.BackToCameraMainRow()); // «Основной ›»: та же ветка возврата во второй ряд (PreGameChrome.Camera.cs:168)
            actions.Register(Targets.CameraSecondRow, step =>
            {
                node.OpenSecondRow();
                node.ShowScreen(PreGameScreen.Camera);
            }); // «Второй ›»: ряд второго ракурса и Show(Camera) — то же, что RebuildViews (T111f5d2z1)
            actions.Register(Targets.ViewsCountPrefix, step => node.SetViewsCount(Targets.Number(step)));
            actions.Register(Targets.RecommendOpenPrefix, step => node.OpenRecordFromLibrary(Targets.AfterColon(step)));
            actions.Register(Targets.CameraRowBack, step => node.CameraRowBack(step)); // Back и Cancel шагов «Ракурса» (T111f4c)
            actions.Register(Targets.RecordOpenTypePrefix, step => node.OpenRecordOfType(Targets.Number(step))); // голосовое «связка N» (T111f11b, S2)
            actions.Register(Targets.SpeedDown, step => node.StepSpeed(-1)); // голос «медленнее» карточки записи (T111f11b, S5)
            actions.Register(Targets.SpeedUp, step => node.StepSpeed(1)); // голос «быстрее» (T111f11b, S5)
            actions.Register(Targets.SpeedNormal, step => node.SetSpeed(1.0)); // голос «обычная скорость» (T111f11b, S5)
            actions.Register(Targets.SpeedPrefix, step => node.SetSpeed(Targets.SpeedValue(step))); // ступень скорости строкой таблицы (T111f11b)
            actions.Register(Targets.RecordViewAngle, step => node.CardViewAngle(CameraCodes.CameraNumber(Targets.AfterColon(step)))); // голосовой «ракурс N» карточки (T111f11b): цель Camera:<cNN>, номер из кода камеры
            actions.Register(Targets.RecordViewsCount, step => node.SetViewsCount(Targets.Number(step))); // «два/один ракурс» карточки (T111f11b)
        }

        // Явные реализации узла семейства Record (T111f5d2a3): переход к методам окна.
        void IRecordFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void IRecordFlowNode.OpenRecordFromLibrary(string seq) => OpenRecordFromLibrary(seq);
        void IRecordFlowNode.OpenRecordFromCard(string seq) => OpenRecord(seq);
        bool IRecordFlowNode.PreviewOfferWanted() => recordCard.PreviewOfferWanted(recordCard.CardSeq); // условие строки «Старта»: запись карточки, не opts.Seq (T111f4h)
        void IRecordFlowNode.OfferPreview() => recordCard.OfferPreview();
        void IRecordFlowNode.StartRecord() => recordCard.StartRecord();
        void IRecordFlowNode.StartPreview() => StartPreview();
        void IRecordFlowNode.DancePreview() => DancePreview();
        void IRecordFlowNode.BackToLibrary() => BackToLibrary();
        void IRecordFlowNode.PickCardView(int number) => PickCardView(number);
        void IRecordFlowNode.PickSecondView(int number) => PickSecondView(number);
        void IRecordFlowNode.PickCardViewAndClose(int number) => preGame.PickCardViewAndClose(number); // выбор и закрытие экрана — тело прежней кнопки (T111f5d2d)
        void IRecordFlowNode.SetViewsCount(int count) => SetViewsCount(count);
        void IRecordFlowNode.BackToCameraMainRow() => preGame.CameraRowBack(); // из второго ряда в основной (PreGameChrome.Camera.cs:46-56)
        void IRecordFlowNode.SetGenre(string genreCode) => preGame.SetGenre(genreCode); // полоса стилей: метод вида (PreGameChrome.Styles.cs)
        void IRecordFlowNode.SetClass(bool advanced, bool full) => preGame.SetClass(advanced, full); // вкладка класса: метод вида (PreGameChrome.Styles.cs)
        void IRecordFlowNode.OpenSecondRow() => preGame.OpenSecondRow(); // ряд второго ракурса: метод вида (PreGameChrome.Camera.cs)

        /// <summary>Голосовое «связка N» (T111f11b, S2; тело прежнего LegacyVoiceCommand,
        /// случай OpenType): запись с номером на вкладке есть — открытие её карточки.</summary>
        void IRecordFlowNode.OpenRecordOfType(int number)
        {
            var entry = preGame.RecordOfType(number);
            if (entry != null)
            {
                OpenRecord(entry.Seq);
            }
        }

        /// <summary>Голосовые «медленнее» и «быстрее» (T111f11b, S5): тело прежнего
        /// StepSpeedVoice — одна ступень среди ступеней GameChrome.SpeedSteps, direction −1
        /// «медленнее» (ближайшая меньшая, не выше 0.5 — на месте), +1 «быстрее» (ближайшая
        /// большая, не меньше 2 — на месте). Значение идёт в метод SetSpeed фичи карточки
        /// записи (T111f12b), записи в ползок нет.</summary>
        void IRecordFlowNode.StepSpeed(int direction)
        {
            const double tolerance = 0.01;
            var target = speedFactor;
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (direction < 0
                    && step < speedFactor - tolerance
                    && (target == speedFactor || step > target))
                {
                    target = step; // ближайшая меньшая ступень
                }

                if (direction > 0
                    && step > speedFactor + tolerance
                    && (target == speedFactor || step < target))
                {
                    target = step; // ближайшая большая ступень
                }
            }

            if (Math.Abs(target - speedFactor) > tolerance)
            {
                recordCard.SetSpeed(target);
            }
        }

        /// <summary>Голосовая «обычная скорость» и ступень строки Speed (T111f11b, S5):
        /// значение скорости идёт в метод SetSpeed фичи карточки записи (T111f12b),
        /// записи в ползок нет.</summary>
        void IRecordFlowNode.SetSpeed(double value) => recordCard.SetSpeed(value);

        /// <summary>Голосовой «ракурс N» карточки записи (T111f11b): выбор положения на
        /// карточке; на паузе голосовой ракурс ведёт строка SwitchAngle таблицы.</summary>
        void IRecordFlowNode.CardViewAngle(int number) => VoiceViewAngle(number);

        /// <summary>Back и Cancel на шагах «Ракурса» (T111f4c): путь по step.To, состояние
        /// автомата тело не читает. Camera.Main — закрыть ряд второго ракурса тем же методом
        /// вида, что у шапки (PreGameChrome.Camera.cs, CameraRowBack); Record — тот же выход,
        /// что сегодня у вида, Show(Record) (S146).</summary>
        void IRecordFlowNode.CameraRowBack(FlowStep step)
        {
            if (step.To == PreGameSteps.State(PreGameScreen.Camera, "Main"))
            {
                preGame.CameraRowBack(); // из ряда второго ракурса — в основной ряд, экран тот же (S146)
                return;
            }

            preGame.Show(PreGameScreen.Record); // из основного ряда — на карточку записи (S146)
        }
    }
}
