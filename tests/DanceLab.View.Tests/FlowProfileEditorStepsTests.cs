// T111f4: проверка окна — шаги экрана ProfileEdit (specs/player/trial-pregame-states.md,
// «Профили и редактор»): читатель шага даёт NewFromList (создание из списка), Edit
// (правка с карточки профиля), New (создание со входа) и DuoNew (карточка места входа
// вдвоём, OpenDuoSlotNewProfile фичи входа); общая проверка шага проходит на NewFromList
// и Edit (вид Cancel). Окно без Show, по образцу FlowProfilesStepsTests.cs; списки и
// карточка кормятся демо-профилями.

using System.Reflection;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экрана ProfileEdit (T111f4). Коллекция без параллельности: создание
    /// MainWindow держит статические незамороженные кисти окна (thread affinity),
    /// как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowProfileEditorStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame, без
        /// Show; вид — поле preGame отражением, координатор — поле окна.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame, out FlowCoordinator coordinator)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            coordinator = window.coordinator;
            return window;
        }

        /// <summary>Фича входа окна: приватное свойство login (создаётся при первом чтении).</summary>
        private static LoginFeature LoginOf(MainWindow window)
        {
            return (LoginFeature)typeof(MainWindow).GetProperty("login", Private)!.GetValue(window)!;
        }

        /// <summary>(1) Читатель шага: создание из списка даёт NewFromList, правка — Edit,
        /// создание со входа — New, карточка места входа вдвоём — DuoNew.</summary>
        [Fact]
        public void StepReader_GivesNewFromListEditNewDuoNew()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame, out _);

                DemoProfilesInto(preGame);
                preGame.OpenNewProfileFromList(); // «Новый профиль» списка: создание из списка
                Assert.Equal("NewFromList", window.stepReaders.Read(PreGameScreen.ProfileEdit));

                preGame.Show(PreGameScreen.Profile); // правка: карточка, затем «Изменить»
                preGame.SetSensor(true); // (как в LayoutFitsCatalogData, строка 129)
                preGame.OpenProfileEdit();
                Assert.Equal("Edit", window.stepReaders.Read(PreGameScreen.ProfileEdit));

                preGame.OpenNewProfileScreen(); // «Новый профиль» входа: создание со входа
                Assert.Equal("New", window.stepReaders.Read(PreGameScreen.ProfileEdit));

                LoginOf(window).OpenDuoSlotNewProfile(PlayerSide.Left); // карточка места: для места
                Assert.Equal("DuoNew", window.stepReaders.Read(PreGameScreen.ProfileEdit));
            });
        }

        /// <summary>(2) Общая проверка шага проходит на NewFromList и Edit (вид Cancel).</summary>
        [Fact]
        public void Coverage_Check_PassesOnNewFromListAndEdit()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame, out _);

                DemoProfilesInto(preGame);
                preGame.OpenNewProfileFromList();
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.ProfileEdit, "NewFromList", CommandKind.Cancel);

                preGame.Show(PreGameScreen.Profile);
                preGame.SetSensor(true);
                preGame.OpenProfileEdit();
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.ProfileEdit, "Edit", CommandKind.Cancel);
            });
        }
    }
}
