// StartupProfileShots (T111f8st2, вынесен из MainWindow.Startup.cs): ветки лестницы ApplyStartup
// для снимков обучения, профилей, истории, библиотеки и сетки экранов — tutorial-*, measures,
// profile, history*, next-up, profiles*, а также library*, main-menu, settings*, scene-*,
// scene-setup*, scene-3d, records-page2, styles*. Тела веток перенесены слово в слово,
// обращения к членам окна — через window.
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Состояния снимков профилей, истории, сцены и сетки экранов (S147, S80, T109lb): лестница ApplyStartup.</summary>
    internal static class StartupProfileShots
    {
        internal static bool Apply(MainWindow window, string preGameState)
        {
            if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                || preGameState == "tutorial-sidearm" || preGameState == "tutorial-foot"
                || preGameState == "tutorial-hold"
                || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
            {
                window.preGame.Show(PreGameScreen.Tutorial);
                return true;
            }
            else if (preGameState == "measures")
            {
                // снимок «Мерки» (T110y3g): таблица мерок демо-профиля; демо-хранилище,
                // рабочий файл профилей не читается (S68, как у снимков «Истории»)
                window.preGame.Show(PreGameScreen.Measures);
                return true;
            }
            else if (preGameState == "profile" || preGameState == "history"
                || preGameState == "history-page2" || preGameState == "next-up")
            {
                window.preGame.Show(preGameState == "profile" ? PreGameScreen.Profile
                    : preGameState == "history" || preGameState == "history-page2" ? PreGameScreen.History
                    : PreGameScreen.NextUp); // экраны профилей по S147 (T109ld)
                window.EnsureHistory(); // история читается при первом показе экрана профиля (history, раздел 6)
                if (preGameState == "history-page2")
                {
                    window.preGame.TurnPage(1); // вторая страница «Истории» (S147; T110y3a): демо-история 22 попыток
                }
                return true;
            }
            else if (preGameState == "profiles" || preGameState == "profile-edit"
                || preGameState == "profile-colours" || preGameState == "profile-delete")
            {
                // экраны профилей по S147 (S57, T109ld): «Кто играет», «Изменить» текущего,
                // «Цвет» и «Удалить»; история не нужна, список демо-хранилища
                if (preGameState == "profiles")
                {
                    window.preGame.Show(PreGameScreen.Profiles);
                }
                else
                {
                    window.preGame.Show(PreGameScreen.Profile); // выбран текущий профиль (S67, T72a)
                    if (preGameState == "profile-edit")
                    {
                        window.preGame.OpenProfileEdit();
                    }
                    else if (preGameState == "profile-colours")
                    {
                        window.preGame.OpenProfileEdit();
                        window.preGame.OpenProfileColours();
                    }
                    else
                    {
                        window.preGame.OpenProfileDelete();
                    }
                }
                return true;
            }
            else
            {
                return ApplyLibraryStates(window, preGameState);
            }
        }

        /// <summary>Сетка экранов (T109lb): библиотека, меню, настройки; сцена и стили в следующих методах.</summary>
        private static bool ApplyLibraryStates(MainWindow window, string preGameState)
        {
            switch (preGameState)
            {
                case "library-advanced":
                    window.preGame.SetClass(true); // снимок: открыта вкладка «Продвинутые» (T95, раздел 11)
                    window.preGame.Show(PreGameScreen.Records);
                    break;
                case "library-full":
                case "library-full-last":
                    // снимок: открыта вкладка «Полные» (T98, раздел 12), у last — последняя страница.
                    // ShowLastPage перестраивает страницу, только если «Записи» уже открыты
                    // (PreGameChrome.Navigation.cs:86-89), а Show возвращает первую страницу
                    // (Navigation.cs:126) — порядок как у records-page2 (StartupProfileShots.cs:219-222):
                    // сначала Show, потом последняя страница (T112z-e2)
                    window.preGame.SetClass(false, true);
                    window.preGame.Show(PreGameScreen.Records);
                    if (preGameState == "library-full-last")
                    {
                        window.preGame.ShowLastPage();
                    }

                    break;
                case "main-menu":
                    window.preGame.Show(PreGameScreen.Menu);
                    break;
                case "settings":
                    // снимок экрана настроек (specs/player/settings.md, S7, T110ae3):
                    // значение из демо-файла настройки или умолчание
                    window.preGame.Show(PreGameScreen.Settings);
                    break;
                case "settings-methods":
                    // снимок страницы «Способы подтверждения» (S156, S157, T157):
                    // экран открывается программно; на вторую страницу переводит
                    // ApplyGameStateForShot (Shots/GameShots.cs), перед снимком
                    window.preGame.Show(PreGameScreen.Settings);
                    break;
                default:
                    return ApplySceneStates(window, preGameState);
            }

            return true;
        }

        /// <summary>Состояния сцены (scene S119): параметры, настройка, 3D.</summary>
        private static bool ApplySceneStates(MainWindow window, string preGameState)
        {
            switch (preGameState)
            {
                case "scene-params":
                    // снимок параметров сцены (scene S119, T109t1): у файла демо-сцены
                    // экрана может не быть — для снимка подставляется известная сцена
                    if (window.scene.Screen == null)
                    {
                        window.scene = SceneCheckFeature.DemoSceneParams(window.Clock);
                    }

                    window.preGame.SetScene(window.scene);
                    window.preGame.Show(PreGameScreen.SceneParams);
                    break;
                case "scene-params-empty":
                    // снимок параметров сцены без сцены (scene S119, T109t1):
                    // пустое состояние хранилища, «Сцена не настроена»
                    window.scene = SceneSettings.Empty;
                    window.preGame.SetScene(window.scene);
                    window.preGame.Show(PreGameScreen.SceneParams);
                    break;
                case "scene-setup":
                    // снимок полной настройки (scene S119, T110s2): шаг показов,
                    // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                    window.StartSceneSetup();
                    window.GoSceneSetupNext();
                    window.GoSceneSetupReady();
                    break;
                case "scene-setup-place":
                    // снимок шага места (S128, T110af3b): шаг Place первого круга, место
                    // лево; центр — положение демо-человека в стойке, поэтому смещение
                    // нулевое и подсказка показывает всю дистанцию «Осталось 40 см»;
                    // часы настройки стоят (gesturesFrozen ниже) — выдержка не тикает
                    window.StartSceneSetup();
                    window.GoSceneSetupNext();
                    window.GoSceneSetupReady();
                    var placeStance = GestureDemo.Stance();
                    var placeLeftShoulder = placeStance.Find("ShoulderLeft");
                    var placeRightShoulder = placeStance.Find("ShoulderRight");
                    if (placeLeftShoulder != null && placeRightShoulder != null)
                    {
                        window.sceneSetupState.SceneSetupCenterX = (placeLeftShoulder.X + placeRightShoulder.X) / 2.0;
                        window.sceneSetupState.SceneSetupCenterZ = (placeLeftShoulder.Z + placeRightShoulder.Z) / 2.0;
                    }

                    window.BeginSceneSetupPlace(SceneSetupPlace.Left);
                    window.UpdateSceneSetupPlaceHint(0.0); // смещение нулевое: подсказка «Осталось 40 см» без живого сенсора
                    break;
                case "scene-setup-low":
                    // снимок шага «Точность низка» (T110y3b): четыре прохода со смещением,
                    // как в регрессии pregame (чередование ±0,20 ширины экрана демо-сцены),
                    // доведённые до этого шага — проходы крутятся ниже, после ShowPreGame;
                    // сцены в файле может не быть — подставляется известная демо-сцена,
                    // как у «Параметров сцены»
                    if (window.scene.Screen == null)
                    {
                        window.scene = SceneCheckFeature.DemoSceneParams(window.Clock);
                        window.preGame.SetScene(window.scene);
                    }

                    window.StartSceneSetup();
                    window.GoSceneSetupNext();
                    window.GoSceneSetupReady();
                    break;
                case "scene-setup-done":
                    // снимок шага итога (S126, T110ac): полная настройка открыта и стоит
                    // на шаге Done с итогом «Сцена настроена»; часы настройки стоят
                    // (gesturesFrozen ниже) — автоуход в меню не срабатывает
                    window.StartSceneSetup();
                    window.GoSceneSetupNext();
                    window.GoSceneSetupReady();
                    window.ShowSceneSetupDone("Сцена настроена", "Среднее смещение 2.4 см");
                    break;
                case "scene-3d":
                    // снимок 3D сцены (scene S119, T109t2): телевизор, сенсоры, пол
                    // и игрок; у файла демо-сцены экрана может не быть — подставляется
                    // известная сцена, как у «Параметров сцены»
                    if (window.scene.Screen == null)
                    {
                        window.scene = SceneCheckFeature.DemoSceneParams(window.Clock);
                    }

                    window.preGame.SetScene(window.scene);
                    window.preGame.Show(PreGameScreen.Scene3d);
                    break;
                default:
                    return ApplyStyleStates(window, preGameState);
            }

            return true;
        }

        /// <summary>Состояния записей и стилей (S144, S143, S149) и исходный default лестницы.</summary>
        private static bool ApplyStyleStates(MainWindow window, string preGameState)
        {
            switch (preGameState)
            {
                case "records-page2":
                    // вторая страница «Записей» (S144; T110y3a): ряд карточек листается у края
                    window.preGame.Show(PreGameScreen.Records);
                    window.preGame.TurnPage(1);
                    break;
                case "styles":
                    window.preGame.Show(PreGameScreen.Styles);
                    break;
                case "gesture-point":
                    window.preGame.Show(PreGameScreen.Styles);
                    // «Локинг» седьмой в GenreOrder — на второй странице «Стиля»
                    // (пять стилей на странице, редакция 3, T110y1): листаем тем же
                    // вызовом, что и регрессия (TurnStylesPage(1)), иначе
                    // ApplyGestureShot кнопку не находит и снимок остаётся без
                    // курсора и ореолов
                    window.preGame.TurnStylesPage(1);
                    break;
                case "styles-page4":
                    // последняя страница «Стиля» (S143, T110y1): четыре кнопки полосы
                    window.preGame.Show(PreGameScreen.Styles);
                    window.preGame.TurnStylesPage(3);
                    break;
                case "styles-edge":
                    // первая страница «Стиля» с индикатором листания (S149, T110y1):
                    // «›» с заполнением 0,5 ставит окно напрямую; рука за правым краем ниже
                    window.preGame.Show(PreGameScreen.Styles);
                    break;
                default:
                    window.preGame.Show(PreGameScreen.Records);
                    break;
            }

            return true;
        }
    }
}
