// Regression/E2ePreGameScene.cs — часть «до игры» набора e2e: настройки и сцена (T112z-b1,
// довесок b1-b): обе страницы «Настроек» (вторая открывается наведением и кивком на кнопку
// «›»), «Параметры сцены» с голосом «готово» и «да» в полную настройку, «Настройка сцена»
// меню, «3D сцена»; после отказа страницы настроек сцена продолжается с меню (бриф b1-b,
// пункт 3). Быстрая проверка сцены в прогоне без сенсора недостижима — шаг SKIP «нет
// сессии сенсора», не отказ (пункт 10). Кнопки страниц «›» и «‹» — цели Settings.MethodsPage
// и Settings.HoldPage (T111f4c).
using System;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Сегмент «настройки и сцена» набора e2e: Settings обе страницы,
    /// SceneParams, SceneSetup, Scene3d; шаг SceneCheck — SKIP без сессии сенсора.</summary>
    internal sealed class E2ePreGameScene
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;

        public E2ePreGameScene(MainWindow window, E2eWalk walk)
        {
            this.window = window;
            this.walk = walk;
        }

        public async Task<bool> Run()
        {
            if (!walk.EnsureMenu())
            {
                walk.SkipNoMenu(); // нет пути в меню: SKIP вместо «остановлен» (T112z-b1-d, прогон 235)
                return false;
            }

            await RunSettings(); // отказ страницы настроек: сцена продолжается с меню (бриф b1-b, пункт 3)
            return await RunScene();
        }

        /// <summary>«Настройки» главного меню, страница способов наведением и кивком на «›»,
        /// возврат на страницу удержания «‹», выход покачиванием (S2, T110ae3, T156).</summary>
        private async Task<bool> RunSettings()
        {
            if (!walk.EnsureMenu())
            {
                return false;
            }

            if (!await walk.GesturePressButton("Настройки", PreGameScreen.Settings, "«Настройки» главного меню"))
            {
                return false;
            }

            var nextPage = window.preGame.SettingsMethodsForwardButton ?? walk.TargetByFlow(Targets.SettingsMethodsPage);
            if (nextPage == null || !await walk.GesturePress(nextPage, PreGameScreen.Settings,
                    "«›» на страницу способов", () => window.preGame.SettingsPage == 2))
            {
                walk.EnsureMenu();
                return false;
            }

            var holdPage = window.preGame.SettingsHoldBackButton ?? walk.TargetByFlow(Targets.SettingsHoldPage);
            if (holdPage == null || !await walk.GesturePress(holdPage, PreGameScreen.Settings,
                    "«‹» на страницу удержания", () => window.preGame.SettingsPage == 1))
            {
                walk.EnsureMenu();
                return false;
            }

            await walk.GestureShake(PreGameScreen.Menu, "покачивание с «Настроек»");
            return window.preGame.CurrentScreen == PreGameScreen.Menu;
        }

        /// <summary>Параметры сцены и голос «готово»/«да» в полную настройку, «Настройка
        /// сцена» меню, «3D сцена»; шаг быстрой проверки — SKIP без сенсорной сессии.</summary>
        private async Task<bool> RunScene()
        {
            if (!walk.EnsureMenu())
            {
                return false;
            }

            for (var round = 0; round < 2; round++)
            {
                if (!await walk.GesturePressButton("Параметры сцены", PreGameScreen.SceneParams, "«Параметры сцены» главного меню"))
                {
                    return false;
                }

                // сцены нет: шаг NoScreen, «да» (Confirm) ведёт полную настройку (T111f4c)
                var opened = await walk.Voice(round == 0 ? "готово" : "да", PreGameScreen.SceneSetup,
                    "голос «" + (round == 0 ? "готово" : "да") + "» открывает настройку сцены");
                if (opened)
                {
                    if (!await walk.GesturePressButton("‹ Главное", PreGameScreen.Menu, "«‹ Главное» с настройки"))
                    {
                        walk.EnsureMenu();
                    }
                }
                else if (!walk.EnsureMenu())
                {
                    return false;
                }
            }

            await walk.GesturePressButton("3D сцена", PreGameScreen.Scene3d, "«3D сцена» главного меню");
            if (window.preGame.CurrentScreen == PreGameScreen.Scene3d)
            {
                await walk.GesturePressButton("‹ Главное", PreGameScreen.Menu, "«‹ Главное» с 3D сцены");
            }

            await walk.GesturePressButton("Настройка сцены", PreGameScreen.SceneSetup, "«Настройка сцена» главного меню");
            if (window.preGame.CurrentScreen == PreGameScreen.SceneSetup)
            {
                await walk.GesturePressButton("‹ Главное", PreGameScreen.Menu, "«‹ Главное» с полной настройки");
            }

            // быстрая проверка сцены (SceneCheck): путь жестом и голосом есть только после
            // входа с сенсорной сессией (PreGameGuards.SceneCheckWanted, MainWindow.Flow.Misc.cs:140);
            // без сессии сенсора шаг SKIP «нет сессии сенсора», в отказы не считается
            // (бриф T112z-b1-b, пункт 10)
            walk.SkipFact(PreGameScreen.SceneCheck, "жест", "нет сессии сенсора");
            return true;
        }
    }
}
