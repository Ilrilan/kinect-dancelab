// MainWindow.Flow.Record.cs — окно: подписки на события вида семейства Record (T111f5d2,
// specs/player/trial-architecture.md): карточка записи (RecordCardFeature), экраны показа
// (MediaFeature), ракурсы (ViewsFeature); «Назад к записям», скорость и «Сразу танцевать»
// по экрану кнопки. Строки подписок перенесены из MainWindow.cs слово в слово; порядок
// подписок прежний: вызовы методов стоят в MainWindow.cs на местах первых строк блока.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private void SubscribeRecordFlow()
        {
            preGame.RecordOpened += seq => OpenRecord(ResolveTake(seq)); // из библиотеки берётся запомненное исполнение связки (T95, раздел 5)
            preGame.TakeSelected += seq => OpenRecord(seq); // выбор исполнения на карточке записи (T95, раздел 7)
            preGame.LibraryRequested += () => preGame.Show(PreGameScreen.Records); // «Назад» карточки и шапки ведут к записям стиля (S145)
            preGame.StartRequested += () => StartFromCard(); // «Старт» на карточке (S66, T70)
        }

        private void SubscribeRecordPreviewFlow()
        {
            // Экраны показа (S106, trial-dance-flow.md, T109o2): «Посмотреть» — режим показа,
            // «Сразу танцевать» и «Танцевать» — попытка (через ожидание начальной позы при
            // сенсоре), «К трекам» экрана «Показ закончен» — в главное меню
            preGame.PreviewWatchSelected += StartPreview;
            preGame.PreviewDanceSelected += () => { ShowPreGame(false); StartAttempt(); };
            preGame.PreviewDoneDanceSelected += () => { ShowPreGame(false); StartAttempt(); };
            preGame.PreviewDoneLibrarySelected += () => BackToLibrary();
            preGame.SpeedSelected += v => speedSlider.Value = v; // ступень скорости с карточки записи (S92, T93): тот же путь, что кнопки игрового экрана
            preGame.ViewCameraSelected += PickCardView; // выбор положения на экране «Ракурс» (S146, T109lc)
            preGame.ViewsCountSelected += SetViewsCount; // кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» (S130, S134, T109zc2)
            preGame.SecondViewSelected += PickSecondView; // положения ряда второго ракурса (S132, T109zc)
        }

        private void SubscribeRecordRecommendFlow()
        {
            preGame.RecommendationOpened += seq => OpenRecord(ResolveTake(seq)); // «Открыть» рекомендации: тот же путь, что выбор карточки в библиотеке
        }
    }
}
