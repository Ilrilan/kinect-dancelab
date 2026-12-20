// MainWindow.Login.cs — ступени входа: pregame, логин, режимы входа.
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

        /// <summary>Ступень окна (specs/player/trial-pre-game.md, S69, T68): экраны до трека вместо игрового экрана.</summary>
        private void ShowPreGame(bool on)
        {
            stage = on ? Stage.PreGame : Stage.Play; // ступень хранится отдельно: возврат в игру открывает её (S66, T70)
            ApplyStage();
        }


        /// <summary>Видимость ступеней по полю stage (specs/player/trial-pre-game.md, S66, T70).</summary>
        private void ApplyStage()
        {
            var pre = stage == Stage.PreGame;
            preGame.Root.Visibility = pre ? Visibility.Visible : Visibility.Collapsed;
            playRoot.Visibility = pre ? Visibility.Collapsed : Visibility.Visible;
            if (pre)
            {
                // показ свёрнутого корня (возврат из игры, из отладки F4): SizeChanged не
                // придёт, если размер корня не изменился, — рамка пересчитывается от площади (T110y3d)
                preGame.RefreshBandFrame();
            }
        }


        /// <summary>Экран входа (S58, S59): ритуал начинается заново; remeasureProfileId задан: мерки допишутся в этот профиль.</summary>
        private void ShowLogin()
        {
            ritual.Reset();
            ritualT = 0;
            leaderT = 0;
            ritualFinished = false;
            ritualFrozen = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            ritualLastTickUtc = DateTime.MinValue;
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ResetDuoLogin(); // вход вдвоём начинается с чистого листа (trial-duel, раздел 4, T107c)
            preGame.SetRitualScene(ritualLeader.PoseAt(0), null, 0, string.Empty);
            preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
            preGame.Show(PreGameScreen.Login, remeasureProfileId);
            preGame.SetSensor(ritualDemo || session != null); // демо и живая сессия: плашки «Сенсор не подключён» нет (T72c)
        }


        /// <summary>Сброс входа вдвоём (trial-duel, раздел 4, T107c): места, счёты, узнавание
        /// мест и закреплённые профили — с чистого листа; экран возвращается в одиночный вид
        /// до первого шага вдвоём.</summary>
        private void ResetDuoLogin()
        {
            loginSlots = new PlayerSlots();
            duoRitual[0].Reset();
            duoRitual[1].Reset();
            duoRitualState[0] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualState[1] = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            duoRitualMatch[0] = new ProfileMatch(null, 0.0);
            duoRitualMatch[1] = new ProfileMatch(null, 0.0);
            duoRitualMeasures[0] = null;
            duoRitualMeasures[1] = null;
            duoRitualFinished[0] = false;
            duoRitualFinished[1] = false;
            duoSlotProfiles[0] = null;
            duoSlotProfiles[1] = null;
            ApplyKnownBuilds(); // места сброшены — сложения снова по текущему профилю или правило входа (S131, T131b1)
            duoSlotChoosing = null;
            duoSlotCreating = null;
            duoSoloAsked[0] = false; // вопрос «войти одному?» не переживает сброс входа (T110aa, S21)
            duoSoloAsked[1] = false;
            duoHead[0].Reset(); // смотрители голов мест: база и взводы — с чистого листа (T110aa)
            duoHead[1].Reset();
            preGame.SetLoginDuoCreateMode(false);
            duoLeaderAbsentSec = 0;
            duoConfirmDeclined = false; // отказ не переживает сброс входа (trial-duel-change, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос «Играем вдвоём?» скрыт (T110z1)
            preGame.SetLoginDuo(false);
        }


        /// <summary>Тик ритуала: шаг по реальному времени (не больше 0.1 с), только на экране входа
        /// в игре; на входе вдвоём счёт ведут два экземпляра RitualTracker по местам (trial-duel).</summary>
        private void UpdateRitual()
        {
            if (ritualFrozen || uiMode != UiMode.Game || stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Login)
            {
                return;
            }

            journal?.Reason("счёт ритуала телом игрока"); // дальше — шаг трекеров ритуала (T110ad2, контракт «Явные причины»)
            var now = DateTime.UtcNow;
            var dt = ritualLastTickUtc == DateTime.MinValue ? 0.0 : Math.Min(0.1, (now - ritualLastTickUtc).TotalSeconds);
            ritualLastTickUtc = now;
            if (DuoLoginEngaged())
            {
                StepRitualDuo(dt);
            }
            else
            {
                UpdateLoginMode(dt); // смена режима входа по числу людей (trial-duel, раздел 4, T107c2)
                StepRitual(dt);
            }
        }


        /// <summary>Вход вдвоём активен (trial-duel, раздел 4, T107c, T107c2): живой вход — когда
        /// режим включён (ведут UpdateLoginMode и StepRitualDuo, аргументы запуска ни при чём);
        /// перезапись мерок всегда одиночная, демо-вход вдвоём включают состояния снимков и
        /// регрессия.</summary>
        private bool DuoLoginEngaged()
        {
            if (remeasureProfileId != null)
            {
                return false;
            }

            if (ritualDemo)
            {
                return duoLoginDemo;
            }

            return preGame.LoginDuoMode;
        }


        /// <summary>Смена режима входа по числу людей (trial-duel, раздел 4, T107c2; дельта
        /// trial-duel-change, T110z1): самопереключения больше нет — при двух и больше в кадре
        /// показывается вопрос «Играем вдвоём?», вход вдвоём начинается только явным «да».
        /// Число людей: в живой игре — число людей кадра сессии; в демо — зацепка
        /// LoginDemoPeople, когда она задана; демо без зацепки метод не ведёт.</summary>
        private void UpdateLoginMode(double dt)
        {
            if (ritualDemo)
            {
                if (LoginDemoPeople < 0)
                {
                    return; // демо-вход без зацепки ведут состояния снимков и регрессия (T107c2)
                }

                ApplyLoginPeople(LoginDemoPeople); // зацепка проверок: число людей на входе (T110z1, S16)
                return;
            }

            ApplyLoginPeople(session?.Latest?.Users.Count ?? 0);
        }


        /// <summary>Число людей на входе ведёт вопрос и «Войти вдвоём» (trial-duel-change, T110z1):
        /// двое и больше при неоконченном счёте — вопрос, если «нет» ещё не отвечали; режим входа
        /// не меняется (S14). Счёт окончен — «Войти вдвоём» рядом с кнопками результата, как в
        /// Revision 1, вопрос не показывается. Меньше двух — вопрос и «Войти вдвоём» скрыты,
        /// отказ сброшен (S14). Перезапись мерок — вопроса нет.</summary>
        private void ApplyLoginPeople(int people)
        {
            if (preGame.LoginDuoMode)
            {
                return; // вход вдвоём уже начат: число людей вопрос не ведёт (trial-duel-change, T110z1)
            }

            var soloDone = lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut;
            if (people >= 2)
            {
                if (soloDone)
                {
                    preGame.SetDuoJoinOffer(true); // «Войти вдвоём» рядом с кнопками результата
                    preGame.SetDuoConfirmOffer(false); // вопрос не показывается (S1)
                }
                else if (!duoConfirmDeclined)
                {
                    preGame.SetDuoJoinOffer(false);
                    preGame.SetDuoConfirmOffer(remeasureProfileId == null); // вопрос без самопереключения (T110z1)
                }
            }
            else
            {
                duoConfirmDeclined = false; // людей меньше двух: отказ сброшен, вопрос появится снова (S14)
                preGame.SetDuoJoinOffer(false);
                preGame.SetDuoConfirmOffer(false);
            }
        }


        /// <summary>Смена режима входа (trial-duel, раздел 4, T107c2): оба счёта — одиночный и
        /// два парных — начинаются с начала, сцена и блок состояния переключаются целиком
        /// (одиночная сцена и одиночный блок против парных).</summary>
        private void SwitchLoginMode(bool toDuo)
        {
            ritual.Reset();
            ritualFinished = false;
            ritualMatch = new ProfileMatch(null, 0.0);
            ritualMeasures = null;
            lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            leaderAbsentSec = 0;
            ritualDoneT = 0;
            ritualT = 0;
            leaderT = 0;
            ResetDuoLogin(); // парные счёты и строки мест — с чистого листа
            duoConfirmDeclined = false; // отказ не переживает смену режима (trial-duel-change, T110z1)
            preGame.SetDuoConfirmOffer(false); // вопрос скрыт в обоих режимах входа (T110z1)
            preGame.SetLoginDuo(toDuo);
            if (!toDuo)
            {
                preGame.SetDuoJoinOffer(false);
            }
        }
    }
}
