// Regression/E2ePreGameScene.cs — часть «до игры» набора e2e: настройки и сцена (T112z-b1,
// довесок b1-b, правки b1-e-c): обе страницы «Настроек» (вторая открывается наведением и
// кивком на кнопку «›»), «Параметры сцены» голосом «готово» и «да» по состоянию сцены:
// сцены нет — Confirm ведёт полную настройку (шаг NoScene, T111f4c), сцена есть — обе
// команды остаются на «Параметрах сцены» (шаг Diagonal), затем «Настройка сцена» меню
// ведёт в SceneSetup (T112z-b1-e-c, пункт 2); сцены в среде нет (вход вдвоём ритуал сцены
// не ведёт) — тот же сегмент голосом добавляется подменой среды, подмена снимается к концу
// сегмента (T112z-b1-e-d, пункт 1). «Настройка сцена» меню, «3D сцена»; после отказа
// страницы настроек сцена продолжается с меню (бриф b1-b, пункт 3). Быстрая проверка сцены
// в прогоне без сенсора недостижима — шаг SKIP «нет сессии сенсора», не отказ (пункт 10).
// Кнопки страниц «›» и «‹» — цели Settings.MethodsPage и Settings.HoldPage (T111f4c).
using System;
using System.Threading.Tasks;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Сегмент «настройки и сцена» набора e2e: Settings обе страницы,
    /// SceneParams по состоянию сцены, SceneSetup, Scene3d; шаг SceneCheck — SKIP без
    /// сессии сенсора.</summary>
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
                return false; // SKIP «нет пути в меню» печатает EnsureMenu (T112z-b1-e, пункт Б)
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

        /// <summary>«Параметры сцены» голосом «готово» и «да» по состоянию сцены, «3D сцена»,
        /// «Настройка сцена» меню; шаг быстрой проверки — SKIP без сенсорной сессии. После
        /// основного прохода: сцены в среде нет — тот же сегмент голосом добавляется
        /// подменой среды (T112z-b1-e-c, пункт 2), подмена снимается на всех путях
        /// (T112z-b1-e-d, пункт 1).</summary>
        private async Task<bool> RunScene()
        {
            if (!walk.EnsureMenu())
            {
                return false;
            }

            if (!await RunSceneVoice())
            {
                return false;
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

            // сцены в среде нет (вход вдвоём ритуал сцены не ведёт; прогон 240 вдвоём: шаги
            // сцены прошли без сцены, ветка Diagonal не покрыта): тот же сегмент голосом
            // с сцены — подмена среды, печатается строкой «e2e: подмена среды: ...»;
            // подмена снимается на всех путях (T112z-b1-e-d, пункт 1)
            if (!window.preGame.HasScene)
            {
                window.scene = new SceneSettings(SceneSettings.DefaultDiagonalIn, null,
                    new FloorInfo(1.2, 0.0, 0.0), 0.0,
                    new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0), double.NaN, null, null);
                window.preGame.SetScene(window.scene); // как в PreGameAssumedSceneCheckRegression.cs:135
                walk.SceneSubstituted = true; // подмена была: шаг «среда» различит «подмена не снята» (T112z-b1-e-f, пункт 1)
                walk.Say("e2e: подмена среды: сцена выставлена: сегмент «сцена настроена: остаётся SceneParams» голосом");
                try
                {
                    if (!await RunSceneVoice())
                    {
                        return false;
                    }
                }
                finally
                {
                    RestoreScene();
                }
            }

            // быстрая проверка сцены (SceneCheck): путь жестом и голосом есть только после
            // входа с сенсорной сессией (PreGameGuards.SceneCheckWanted, MainWindow.Flow.Misc.cs:140);
            // без сессии сенсора шаг SKIP «нет сессии сенсора», в отказы не считается
            // (бриф T112z-b1-b, пункт 10)
            walk.SkipFact(PreGameScreen.SceneCheck, "жест", "нет сессии сенсора");
            return true;
        }

        /// <summary>«Параметры сцены» голосом «готово» и «да» по состоянию сцены — HasScene,
        /// тот же источник, каким его берёт продукт (читатель шага, MainWindow.Flow.Scene.cs:126;
        /// правило набором не дублируется; T112z-b1-e-c, пункт 2). Сцены нет — шаг NoScene:
        /// Confirm ведёт полную настройку (PreGameChrome.SceneParams.cs:100-124), как прежде.
        /// Сцена есть — шаг Diagonal: Confirm настройку не открывает (PreGameGuards.SceneParamsNoScene),
        /// обе команды остаются на «Параметрах сцены» — команда ждётся до обработки
        /// (VoiceStays, T112z-b1-e-d, пункт 2), дефект «Confirm с сценой открывает полную
        /// настройку» даёт FAIL, не OK; затем «Настройка сцена» главного меню ведёт в
        /// SceneSetup — кнопки полосы «Настроить сцену» при наличии сцены нет: её несёт
        /// только ветка без сцены (PreGameChrome.SceneParams.cs:116), полоса с сценой —
        /// ступени и «Сохранить» (SceneParamsBandItems.cs).</summary>
        private async Task<bool> RunSceneVoice()
        {
            var words = new[] { "готово", "да" };
            for (var i = 0; i < words.Length; i++)
            {
                if (!await walk.GesturePressButton("Параметры сцены", PreGameScreen.SceneParams, "«Параметры сцены» главного меню"))
                {
                    return false;
                }

                if (window.preGame.HasScene)
                {
                    await walk.VoiceStays(words[i], PreGameScreen.SceneParams, "голос Confirm",
                        "сцена настроена: остаётся SceneParams");
                    if (!walk.EnsureMenu())
                    {
                        return false;
                    }
                }
                else if (!await walk.Voice(words[i], PreGameScreen.SceneSetup,
                        "голос «" + words[i] + "» открывает настройку сцены"))
                {
                    if (!walk.EnsureMenu())
                    {
                        return false;
                    }
                }
                else if (!await walk.GesturePressButton("‹ Главное", PreGameScreen.Menu, "«‹ Главное» с настройки"))
                {
                    walk.EnsureMenu();
                }
            }

            if (window.preGame.HasScene)
            {
                if (!await walk.GesturePressButton("Настройка сцены", PreGameScreen.SceneSetup,
                        "«Настройка сцена» главного меню после «сцена настроена»"))
                {
                    return false;
                }

                await walk.GesturePressButton("‹ Главное", PreGameScreen.Menu, "«‹ Главное» с настройки");
            }

            return true;
        }

        /// <summary>Снятие подмены среды (T112z-b1-e-d, пункт 1): сцена пустая и SetScene тем
        /// же входом, каким ставилась, — как при старте набора (E2eRegression.cs:122-123) и в
        /// образце (PreGameAssumedSceneCheckRegression.cs:175). Печатается строкой
        /// «e2e: среда восстановлена: ...»; подмены не было (сцены нет) — пусто. Снявшаяся
        /// подмена сбрасывает признак SceneSubstituted: «подмена не снята» печатается только
        /// когда подмена действительно осталась (T112z-b1-e-g, пункт 4-б,
        /// замечание 2 review-t112zb1ef).</summary>
        private void RestoreScene()
        {
            if (!window.preGame.HasScene)
            {
                walk.SceneSubstituted = false; // подмены не было или она уже снята
                return;
            }

            window.scene = SceneSettings.Empty;
            window.preGame.SetScene(window.scene);
            if (!window.preGame.HasScene)
            {
                walk.SceneSubstituted = false; // подмена снята: шаг «среда» не печатает «подмена не снята»
            }

            walk.Say("e2e: среда восстановлена: сцена снята, в среде нет сцены, как до подмены");
        }
    }
}
