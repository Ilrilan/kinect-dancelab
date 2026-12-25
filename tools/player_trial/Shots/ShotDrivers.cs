// Shots/ShotDrivers.cs — состав водителей снимков, создающихся лениво с окном (T111f8sl35b,
// specs/player/trial-architecture.md): PreGameShots (снимок жеста и шага обучения),
// GameScreenShots (--shot и --game-state), TourRunner (тур ракурсов). Приём ??= перенесён
// из Shots/GameShots.cs; однострочные пересылки MainWindow сняты, вызовы идут через
// shotDrivers в MainWindow.Startup.cs (T111f8sl35b).
namespace PlayerTrial
{
    /// <summary>Водители снимков и тура (T111f8sl35b): создаются лениво при первом обращении, хранятся вместе.</summary>
    internal sealed class ShotDrivers
    {
        private readonly MainWindow window;

        public ShotDrivers(MainWindow window)
        {
            this.window = window;
        }

        private PreGameShots? _preGame;
        /// <summary>Водитель снимков допpregame экранов: жест и обучение (T111f8sl35).
        /// Снимок жеста (specs/player/trial-gesture-menu.md, редакция 2, S83): демо-человек наводит руку
        /// на кнопку с таким текстом: курсор под рукой, ореолы всех целей показаны, ореол кнопки выбран.
        /// Часы жестов останавливаются, чтобы слой не менялся до снимка.
        /// Снимок шага обучения (specs/player/trial-gesture-menu.md, S83, редакция 2; редакция 3,
        /// T109ze: добавлен tutorial-stop; S157, T157: шаги новых способов tutorial-sidearm,
        /// tutorial-foot, tutorial-hold): шаг по имени состояния, наставник на 0.3 секунде
        /// показа, часы потом стоят.</summary>
        internal PreGameShots PreGame => _preGame ??= new PreGameShots(window);

        private GameScreenShots? _screen;
        /// <summary>Водитель снимков игрового экрана: --shot и --game-state (T111f8sl35).
        /// Визуальная приёмка: --shot файл.png [--shot-after сек], после снимка окно закрывается.</summary>
        internal GameScreenShots Screen => _screen ??= new GameScreenShots(window);

        private TourRunner? _tour;
        /// <summary>Водитель тура ракурсов (T111f8sl35).
        /// Тур ракурсов (S34, T35, часть 2): один запуск без сенсора обходит камеры записи с файлами,
        /// на каждый момент и множитель «Кадр» ставит видео на паузу, прокручивает сглаживание кадра
        /// с шагом тика за 3 с до момента, снимает панели видео и сцены в лист «девять ракурсов»
        /// sheet-z&lt;Z&gt;-t&lt;T&gt;.png и пишет строку числового отчёта в tour.tsv; ход тура — в tour.log.
        /// Таймер окна остановлен: кадр, призрак и HUD обновляются только командами тура.
        /// TourReport.ExitCode: 0 — PASS, 1 — FAIL; окно закрывается в конце тура.</summary>
        internal TourRunner Tour => _tour ??= new TourRunner(window);
    }
}
