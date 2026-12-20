// MainWindow.Tutorial.cs — обучение: шаги туториала, озвучка.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Обучение открывается после входа: у текущего профиля оно не пройдено и сенсорная сессия запущена (S80).</summary>
        private bool TutorialDue()
        {
            return uiMode == UiMode.Game && stage == Stage.PreGame && session != null
                && profiles.Current is { TutorialDoneUtc: null };
        }


        /// <summary>Реальное время между тиками обучения, не больше 0.1 секунды (S80).</summary>
        private double TutorialDt()
        {
            var now = DateTime.UtcNow;
            var dt = tutorialLastTickUtc == DateTime.MinValue ? 0.0 : (now - tutorialLastTickUtc).TotalSeconds;
            tutorialLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }


        /// <summary>Обучение жестам с первого шага (S80, T78): кнопка шапки открывает его с любого экрана до трека.</summary>
        private void OpenTutorial()
        {
            if (uiMode != UiMode.Game || stage != Stage.PreGame)
            {
                return;
            }

            tutorialOn = true;
            StartTutorialStep(TutorialStep.Point);
        }


        private void OpenTutorialFromHeader()
        {
            OpenTutorial();
        }


        /// <summary>Начало шага обучения (S80, S81): часы с нуля, жесты сброшены, показ наставника, пояснение голосом.</summary>
        private void StartTutorialStep(TutorialStep step)
        {
            tutorialStep = step;
            tutorialT = 0.0;
            tutorialPointSec = 0.0;
            tutorialStopTracker.Reset(); // счёт позы остановки начинается заново (S137, T109ze)
            tutorialStopWallSec = 0.0;
            gestures.Reset(); // на каждом шаге курсор и выбор начинаются заново (S80)
            preGame.Show(PreGameScreen.Tutorial);
            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
            ShowTutorialStep();
            if (opts.Regress == null && opts.ShotPath == null)
            {
                tutorialSpeaker.Speak(GestureLeader.Caption(step)); // в регрессиях и на снимках наставник молчит
            }
        }


        /// <summary>Показ текущего шага: наставник в момент часов шага (на шаге остановки — в позе
        /// остановки, S137, T109ze), силуэт человека и сдвиг головы наставника (S81).</summary>
        private void ShowTutorialStep()
        {
            var shift = GestureLeader.HeadShift(tutorialStep, tutorialT);
            var leader = tutorialStep == TutorialStep.Stop
                ? StopPoseDemo.Pose() // наставник стоит в позе остановки (S137, T109ze)
                : GestureLeader.PoseAt(tutorialStep, tutorialT);
            preGame.ShowTutorial(tutorialStep, leader, TutorialUserFrame(), shift.XM, shift.YM, tutorialT);
        }


        /// <summary>Силуэт человека в сцене обучения (S81): кадр ближайшего человека сессии; нет человека или сессии: null.</summary>
        private CanonicalFrame? TutorialUserFrame()
        {
            if (tutorialDemoFrame != null)
            {
                return tutorialDemoFrame; // регрессия шага остановки подаёт StopPoseDemo.Pose() (T109ze)
            }

            var pose = NearestPoseForGestures();
            if (pose == null)
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floorYm);
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>Один шаг обучения: часы наставника, показ, зачёт шага наведения (S80, S81).</summary>
        private void StepTutorial(double dt)
        {
            if (!tutorialOn)
            {
                return;
            }

            // уход из обучения иначе, чем по шагам или «Пропустить»: обучение не отмечается (S80)
            if (uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Tutorial)
            {
                tutorialOn = false;
                tutorialSpeaker.Stop();
                return;
            }

            if (tutorialFrozen)
            {
                return;
            }

            tutorialT += dt;
            ShowTutorialStep();
            if (tutorialStep == TutorialStep.Point)
            {
                // наведение засчитывается, когда курсор показан непрерывно время удержания
                // из настроек (S80, specs/player/trial-settings.md, T110ae2)
                tutorialPointSec = gestures.CursorVisible ? tutorialPointSec + dt : 0.0;
                if (tutorialPointSec >= tuning.HoldSec)
                {
                    NextTutorialStep();
                }
            }
            else if (tutorialStep == TutorialStep.Stop)
            {
                // «Остановка танца» (S137, T109ze): трекер позы с HoldSec из настройки
                // ведёт счёт по реальному времени на кадре игрока; сработал — шаг засчитан
                tutorialStopWallSec += dt;
                if (tutorialStopTracker.Update(tutorialStopWallSec, tutorialT, TutorialUserFrame())
                    == StopPoseState.Fired)
                {
                    NextTutorialStep();
                }
            }
        }


        /// <summary>Шаг засчитан (S80): следующий; после четвёртого обучение закончено (редакция 3,
        /// S137-S138: шаги Point, Nod, Shake, Stop).</summary>
        private void NextTutorialStep()
        {
            if (tutorialStep == TutorialStep.Stop)
            {
                journal?.Reason("обучение пройдено"); // последний шаг засчитан, завершение не от ввода (T110ad4)
                FinishTutorial();
                return;
            }

            // редакция 3 (S137, T109ze): четыре шага; покачивание на шаге «Отмена» открывает
            // шаг остановки танца. Прежний тернарник Point ? Nod : Shake возвращал шаг «Отмена»
            // на себя самого: четвёртый шаг был недостижим жестом, обучение не завершалось
            // (находка T109lk: покачивание засчитано, step остаётся Shake)
            StartTutorialStep(tutorialStep == TutorialStep.Point ? TutorialStep.Nod
                : tutorialStep == TutorialStep.Nod ? TutorialStep.Shake
                : TutorialStep.Stop);
        }


        /// <summary>Обучение пройдено или пропущено (S80): профиль запоминает, хранилище пишется,
        /// открывается главное меню (S138), за ним быстрая проверка сцены (S114, T110d).</summary>
        private void FinishTutorial()
        {
            if (!tutorialOn)
            {
                return;
            }

            tutorialOn = false;
            tutorialSpeaker.Stop();
            var current = profiles.Current;
            if (current != null && current.TutorialDoneUtc == null)
            {
                var done = current.WithTutorialDone(DateTime.UtcNow);
                profiles = new ProfileStoreState(
                    profiles.Profiles.Select(p => p.Id == done.Id ? done : p).ToList(), profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            preGame.Show(PreGameScreen.Menu); // после обучения открывается главное меню (S140)
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены доходит и до прошедших обучение (S114, T110d)
        }


        /// <summary>Кнопка звука обучения (S81): голос включается и выключается.</summary>
        private void ToggleTutorialSpeaker()
        {
            tutorialSpeaker.Enabled = !tutorialSpeaker.Enabled;
            if (!tutorialSpeaker.Enabled)
            {
                tutorialSpeaker.Stop();
            }

            preGame.SetTutorialSpeaker(tutorialSpeaker.Enabled);
        }
    }
}
