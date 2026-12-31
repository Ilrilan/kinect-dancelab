// ProfileScreens.cs — сборка шести экранов профилей: ленивые экраны списков («Кто играет»,
// «История», «Что потренировать», «Мерки»), вид редактора («Изменить», «Цвета») и экран
// «Удалить» (T111f8pr5, правило размеров файлов). Ленивые свойства перенесены из
// PreGameChrome.Profiles.cs слово в слово; состояние и члены окна приходят через `chrome.`,
// закрытые члены держателя открыты internal (помечены в PreGameChrome*.cs).

namespace DanceLab.Player
{
    /// <summary>
    /// Сборка экранов профилей (T111f8pr5): держит ленивые экземпляры шести экранов и
    /// строит их при первом обращении из членов окна. Логики экранов нет — она в самих
    /// типах экранов (T111f8sl25, T111f8pr1) и в ProfilesLibrary (T111f8pr2).
    /// </summary>
    internal sealed class ProfileScreens
    {
        /// <summary>Окно-держатель экранов (T111f8pr5): панели, полоса, строка состояния
        /// и операции класса читаются напрямую.</summary>
        private readonly PreGameChrome chrome;

        // --- T111f8pr5: ленивые экземпляры экранов, прежде поля PreGameChrome (T111f8sl25,
        // T111f8pr1); строятся при первом обращении, как прежде ---
        private ProfilesListScreen? profilesListScreen;
        private HistoryScreen? historyScreen;
        private NextUpScreen? nextUpScreen;
        private MeasuresScreen? measuresScreenBuilder;
        private ProfileEditorView? profileEditorView;
        private ProfileDeleteView? profileDeleteView;

        /// <summary>Сборка экранов профилей (T111f8pr5): экраны строятся лениво, потому
        /// что члены окна доступны только после его конструктора.</summary>
        public ProfileScreens(PreGameChrome chrome)
        {
            this.chrome = chrome;
        }

        /// <summary>Экран «Кто играет» (T111f8sl25): строится лениво; списки карточек и отметка
        /// живут в ProfilesLibrary (T111f8pr2).</summary>
        internal ProfilesListScreen ProfilesList => profilesListScreen ??= new ProfilesListScreen(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            chrome.SetPageIndicator,
            chrome.SetStatusLine,
            () => chrome.bandTitles,
            () => chrome.bandButtons,
            chrome.profilesLibrary.profileCardNames,
            chrome.profilesLibrary.profileCardButtons,
            value => chrome.profilesLibrary.markedProfileCard = value);

        /// <summary>Экран «История» (T111f8sl25): строится лениво; списки строк живут в
        /// ProfilesLibrary (T111f8pr2).</summary>
        internal HistoryScreen HistoryList => historyScreen ??= new HistoryScreen(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            chrome.band.PlaceCardsRow,
            chrome.SetPageIndicator,
            chrome.SetStatusLine,
            () => chrome.GestureHintText, // подсказка строки состояния (ux-profiles 2, T112z-e3-c)
            chrome.MakeRowCard,
            chrome.profilesLibrary.historyRowTexts,
            chrome.profilesLibrary.historyRowButtons);

        /// <summary>Экран «Что потренировать» (T111f8sl25): строится лениво; списки строк и
        /// обновление строки состояния живут в ProfilesLibrary (T111f8pr2).</summary>
        internal NextUpScreen NextUpList => nextUpScreen ??= new NextUpScreen(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            chrome.band.PlaceCardsRow,
            chrome.SetPageIndicator,
            chrome.SetStatusLine,
            () => chrome.GestureHintText, // подсказка строки состояния (ux-profiles 2, T112z-e3-c)
            chrome.MakeRowCard,
            () => chrome.LayoutHeight, // пояснение над рядом собирается с высотой рамки (T112z-e3-c)
            chrome.profilesLibrary.nextUpRowButtons,
            chrome.profilesLibrary.recommendRowTexts,
            () => chrome.RaiseRecommendSectionShown(),
            chrome.profilesLibrary.UpdateNextUpStatusLine);

        /// <summary>Экран «Мерки» (T111f8sl25): строится лениво.</summary>
        internal MeasuresScreen Measures => measuresScreenBuilder ??= new MeasuresScreen(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            chrome.band.CardsRowElements,
            chrome.measuresScreen,
            chrome.ProfileById);

        /// <summary>Шаги «Изменить» и «Цвета» и их действия (T111f8pr1): строятся лениво.</summary>
        internal ProfileEditorView Editor => profileEditorView ??= new ProfileEditorView(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            chrome.SetStatusLine,
            () => chrome.bandButtons,
            () => chrome.LayoutHeight,
            () => chrome.sensorRunning,
            chrome.ProfileById,
            PreGameTargetTables.ProfilePalette,
            PreGameChrome.ColorBrush,
            () => chrome.editorNameField,
            () => chrome.editorName,
            chrome.BuildEditorContent,
            value => chrome.profileCancelButton = value,
            () => chrome.editingProfileId,
            value => chrome.editingProfileId = value,
            () => chrome.loginDuoCreateMode,
            screen => chrome.Show(screen),
            (name, colorHex) => chrome.RaiseProfileCreated(name, colorHex),
            (id, name, colorHex) => chrome.RaiseProfileEdited(id, name, colorHex),
            () => chrome.RaiseProfileClosed());

        /// <summary>Экран «Удалить» и его действия (T111f8pr1): строятся лениво.</summary>
        internal ProfileDeleteView Delete => profileDeleteView ??= new ProfileDeleteView(
            chrome.contentPanel,
            chrome.contentRowElements,
            chrome.contentRowButtons,
            value => chrome.contentRowLabel = value,
            chrome.band.SetBand,
            () => chrome.bandButtons,
            () => chrome.LayoutHeight,
            chrome.ProfileById,
            screen => chrome.Show(screen),
            id => chrome.RaiseProfileDeleted(id));
    }
}
