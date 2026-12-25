// Shots/GameShots.cs — прогон снимков и пересылки к водителям снимков (T111f8sl35,
// нарезка этого файла, specs/player/trial-architecture.md): группы снимков вынесены
// в вложенные классы PreGameShots (снимок жеста и шага обучения), GameScreenShots
// (--shot и --game-state), TourRunner и TourMomentSteps (тур ракурсов). Прежние имена
// и сигнатуры MainWindow сохранены однострочными пересылками: их зовут прогон снимков
// и окно (MainWindow.Startup.cs).
using System.Threading.Tasks;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private PreGameShots? _preGameShots;
        /// <summary>Водитель снимков допpregame экранов: жест и обучение (T111f8sl35).</summary>
        private PreGameShots preGameShots => _preGameShots ??= new PreGameShots(this);

        private GameScreenShots? _gameScreenShots;
        /// <summary>Водитель снимков игрового экрана: --shot и --game-state (T111f8sl35).</summary>
        private GameScreenShots gameScreenShots => _gameScreenShots ??= new GameScreenShots(this);

        private TourRunner? _tourRunner;
        /// <summary>Водитель тура ракурсов (T111f8sl35).</summary>
        private TourRunner tourRunner => _tourRunner ??= new TourRunner(this);


        /// <summary>
        /// Снимок жеста (specs/player/trial-gesture-menu.md, редакция 2, S83): демо-человек наводит руку
        /// на кнопку с таким текстом: курсор под рукой, ореолы всех целей показаны, ореол кнопки выбран.
        /// Часы жестов останавливаются, чтобы слой не менялся до снимка.
        /// </summary>
        private void ApplyGestureShot(string buttonText) => preGameShots.ApplyGestureShot(buttonText);


        /// <summary>
        /// Снимок шага обучения (specs/player/trial-gesture-menu.md, S83, редакция 2; редакция 3,
        /// T109ze: добавлен tutorial-stop; S157, T157: шаги новых способов tutorial-sidearm,
        /// tutorial-foot, tutorial-hold): шаг по имени состояния, наставник на 0.3 секунде
        /// показа, часы потом стоят.
        /// </summary>
        private void ApplyTutorialShot(string state) => preGameShots.ApplyTutorialShot(state);


        /// <summary>Визуальная приёмка: --shot файл.png [--shot-after сек], после снимка окно закрывается.</summary>
        private Task ShotIfRequested() => gameScreenShots.ShotIfRequested();


        /// <summary>
        /// Тур ракурсов (S34, T35, часть 2): один запуск без сенсора обходит камеры записи с файлами,
        /// на каждый момент и множитель «Кадр» ставит видео на паузу, прокручивает сглаживание кадра
        /// с шагом тика за 3 с до момента, снимает панели видео и сцены в лист «девять ракурсов»
        /// sheet-z&lt;Z&gt;-t&lt;T&gt;.png и пишет строку числового отчёта в tour.tsv; ход тура — в tour.log.
        /// Таймер окна остановлен: кадр, призрак и HUD обновляются только командами тура.
        /// TourExitCode: 0 — PASS, 1 — FAIL; окно закрывается в конце тура.
        /// </summary>
        private Task RunTourAsync() => tourRunner.RunTourAsync();
    }
}
