// MainWindow.Flow.Record.cs — окно: подписки на события вида семейства Record (T111f5d2,
// specs/player/trial-architecture.md): карточка записи (RecordCardFeature), экраны показа
// (MediaFeature), ракурсы (ViewsFeature); «Назад к записям», скорость и «Сразу танцевать»
// по экрану кнопки. Строки подписок перенесены из MainWindow.cs слово в слово; порядок
// подписок прежний: вызовы методов стоят в MainWindow.cs на местах первых строк блока.
// T111f5d2a3: те же тела зовут регистрации действий таблицы (RegisterRecordFlowActions).
// T111f5d2d: командами таблицы стали только внутри-видовые переходы без событий («Ракурс ›»,
// «Ракурсы ›», «Основной ›»); событийные кнопки остались действиями: подъёмы событий живы,
// иначе объявления в PreGameChrome.cs остались бы без использования (CS0067,
// TreatWarningsAsErrors; снимать объявления запрещено брифом, это делает задача z).
// Подписки не сняты: у каждого события остался подъём.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность узла семейства Record для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface IRecordFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void OpenRecordFromLibrary(string seq);
        void OpenRecordFromCard(string seq);
        void StartFromCard();
        void StartPreview();
        void DancePreview();
        void BackToLibrary();
        void PickCardView(int number);
        void PickSecondView(int number);
        void SetViewsCount(int count);
        void BackToCameraMainRow();
    }

    internal sealed partial class MainWindow : IRecordFlowNode
    {
        private void SubscribeRecordFlow()
        {
            preGame.RecordOpened += OpenRecordFromLibrary; // из библиотеки берётся запомненное исполнение связки (T95, раздел 5)
            preGame.TakeSelected += seq => OpenRecord(seq); // выбор исполнения на карточке записи (T95, раздел 7): «‹»/«›» ряда — действия ряда, команд ряд не несёт (T111f5d2d)
            preGame.LibraryRequested += () => preGame.Show(PreGameScreen.Records); // «Назад» карточки и шапки ведут к записям стиля (S145)
            preGame.StartRequested += () => StartFromCard(); // «Старт» на карточке (S66, T70): кнопка осталась действием, CS0067 объявления (T111f5d2d)
        }

        private void SubscribeRecordPreviewFlow()
        {
            // Экраны показа (S106, trial-dance-flow.md, T109o2): «Посмотреть» — режим показа,
            // «Сразу танцевать» и «Танцевать» — попытка (через ожидание начальной позы при
            // сенсоре), «К трекам» экрана «Показ закончен» — в главное меню. Кнопки остались
            // действиями: подъёмы живы, CS0067 объявлений PreGameChrome.cs (T111f5d2d).
            preGame.PreviewWatchSelected += StartPreview;
            preGame.PreviewDanceSelected += DancePreview;
            preGame.PreviewDoneDanceSelected += DancePreview;
            preGame.PreviewDoneLibrarySelected += () => BackToLibrary();
            preGame.SpeedSelected += v => speedSlider.Value = v; // ступень скорости с карточки записи (S92, T93): тот же путь, что кнопки игрового экрана
            preGame.ViewCameraSelected += PickCardView; // выбор положения на экране «Ракурс» (S146, T109lc): основной ряд — действия, выбор закрывает экран в виде (S146)
            preGame.ViewsCountSelected += SetViewsCount; // кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» (S130, S134, T109zc2)
            preGame.SecondViewSelected += PickSecondView; // положения ряда второго ракурса (S132, T109zc)
        }

        private void SubscribeRecordRecommendFlow()
        {
            preGame.RecommendationOpened += OpenRecordFromLibrary; // «Открыть» рекомендации: тот же путь, что выбор карточки в библиотеке
        }

        /// <summary>Тело подписок RecordOpened и RecommendationOpened (T111f5d2a3):
        /// из библиотеки берётся запомненное исполнение связки.</summary>
        private void OpenRecordFromLibrary(string seq)
        {
            OpenRecord(ResolveTake(seq));
        }

        /// <summary>Тело подписок PreviewDanceSelected и PreviewDoneDanceSelected
        /// (T111f5d2a3): попытка без оформления до игры.</summary>
        private void DancePreview()
        {
            ShowPreGame(false);
            StartAttempt();
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Record
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки; ввидовые Show идут через ShowScreen.
        /// Регистрации никто не зовёт: поведение игры не меняется (перевод кнопок —
        /// следующие задачи семейств).</summary>
        internal static void RegisterRecordFlowActions(FlowActions actions, IRecordFlowNode node)
        {
            actions.Register(Targets.RecordDance, step => node.ShowScreen(PreGameScreen.Styles)); // «Танцевать» библиотеки: вид звал Show(Styles) (PreGameChrome.Menu.cs:45)
            actions.Register(Targets.RecordOpenPrefix, step => node.OpenRecordFromLibrary(Targets.AfterColon(step)));
            actions.Register(Targets.RecordTakePrefix, step => node.OpenRecordFromCard(Targets.AfterColon(step)));
            actions.Register(Targets.RecordStart, step => node.StartFromCard()); // мост: Show(PreviewOffer) под условием (RecordCardFeature.cs:367)
            actions.Register(Targets.RecordCamera, step => node.ShowScreen(PreGameScreen.Camera)); // «Ракурс ›» карточки: Show в виде (PreGameChrome.Card.cs:257)
            actions.Register(Targets.PreviewWatch, step => node.StartPreview()); // мост: показ без Show (PreviewFlow.cs:51)
            actions.Register(Targets.PreviewDance, step => node.DancePreview());
            actions.Register(Targets.PreviewDoneDance, step => node.DancePreview());
            actions.Register(Targets.PreviewDoneLibrary, step => node.BackToLibrary());
            actions.Register(Targets.CameraPickPrefix, step => node.PickCardView(Targets.Number(step)));
            actions.Register(Targets.CameraSecondPrefix, step => node.PickSecondView(Targets.Number(step)));
            actions.Register(Targets.CameraViews, step => node.ShowScreen(PreGameScreen.Views)); // «Ракурсы ›» экрана «Ракурс»: Show в виде (PreGameChrome.Camera.cs:129)
            actions.Register(Targets.CameraMain, step => node.BackToCameraMainRow()); // «Основной ›»: та же ветка возврата во второй ряд (PreGameChrome.Camera.cs:168)
            actions.Register(Targets.ViewsCountPrefix, step => node.SetViewsCount(Targets.Number(step)));
            actions.Register(Targets.RecommendOpenPrefix, step => node.OpenRecordFromLibrary(Targets.AfterColon(step)));
        }

        // Явные реализации узла семейства Record (T111f5d2a3): переход к методам окна.
        void IRecordFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void IRecordFlowNode.OpenRecordFromLibrary(string seq) => OpenRecordFromLibrary(seq);
        void IRecordFlowNode.OpenRecordFromCard(string seq) => OpenRecord(seq);
        void IRecordFlowNode.StartFromCard() => StartFromCard();
        void IRecordFlowNode.StartPreview() => StartPreview();
        void IRecordFlowNode.DancePreview() => DancePreview();
        void IRecordFlowNode.BackToLibrary() => BackToLibrary();
        void IRecordFlowNode.PickCardView(int number) => PickCardView(number);
        void IRecordFlowNode.PickSecondView(int number) => PickSecondView(number);
        void IRecordFlowNode.SetViewsCount(int count) => SetViewsCount(count);
        void IRecordFlowNode.BackToCameraMainRow() => preGame.CameraRowBack(); // из второго ряда в основной (PreGameChrome.Camera.cs:46-56)
    }
}
