// Shots/PreGameShots.cs — снимки допpregame экранов: жест и шаг обучения (T111f8sl35,
// нарезка Shots/GameShots.cs, specs/player/trial-architecture.md). Код перенесён слово
// в слово из Shots/GameShots.cs: обращение к членам окна — через window (вложенный
// класс, как ClockForward в MainWindow.Card.cs), состояние игры — через IGameChecks.
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        /// <summary>Снимки допpregame экранов (T111f8sl35): демо-человек наводит руку на кнопку
        /// меню жестов, наставник обучения показывает шаг; часы жестов потом стоят.</summary>
        internal sealed class PreGameShots
        {
            private readonly MainWindow window;

            public PreGameShots(MainWindow window)
            {
                this.window = window;
            }


            /// <summary>
            /// Снимок жеста (specs/player/trial-gesture-menu.md, редакция 2, S83): демо-человек наводит руку
            /// на кнопку с таким текстом: курсор под рукой, ореолы всех целей показаны, ореол кнопки выбран.
            /// Часы жестов останавливаются, чтобы слой не менялся до снимка.
            /// </summary>
            public void ApplyGestureShot(string buttonText)
            {
                var root = window.preGame.GestureRoot;
                window.shell.UpdateLayout();
                var button = root == null ? null : MainWindow.FindButtonByText(root, buttonText);
                if (button == null)
                {
                    window.SetStatus("Снимок жеста: кнопка «" + buttonText + "» не найдена.");
                    return;
                }

                var aim = window.GestureAimAt(button);
                window.DriveGestures(window.GesturePointAt(aim.X, aim.Y), 9);
                window.Checks.SetGesturesFrozen(true);
            }


            /// <summary>
            /// Снимок шага обучения (specs/player/trial-gesture-menu.md, S83, редакция 2; редакция 3,
            /// T109ze: добавлен tutorial-stop; S157, T157: шаги новых способов tutorial-sidearm,
            /// tutorial-foot, tutorial-hold): шаг по имени состояния, наставник на 0.3 секунде
            /// показа, часы потом стоят.
            /// </summary>
            public void ApplyTutorialShot(string state)
            {
                var step = state == "tutorial-point" ? TutorialStep.Point
                    : state == "tutorial-nod" ? TutorialStep.Nod
                    : state == "tutorial-sidearm" ? TutorialStep.SideArm
                    : state == "tutorial-foot" ? TutorialStep.Foot
                    : state == "tutorial-hold" ? TutorialStep.Hold
                    : state == "tutorial-shake" ? TutorialStep.Shake
                    : TutorialStep.Stop;
                var shift = GestureLeader.HeadShift(step, 0.3);
                // наставник шага остановки стоит в позе остановки, как в потоке обучения (S137, T109ze)
                var leader = step == TutorialStep.Stop ? StopPoseDemo.Pose() : GestureLeader.PoseAt(step, 0.3);
                window.preGame.SetConfirmMethods(window.tutorial.StepMethodsMask(step)); // подсказка снимка — по маске шага, как в настоящем потоке (T157b, T157c)
                window.preGame.Show(PreGameScreen.Tutorial);
                window.preGame.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
                window.Checks.SetGesturesFrozen(true);
                window.tutorialFrozen = true;
            }
        }
    }
}
