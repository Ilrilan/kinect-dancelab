// Features/SceneSetupPlaceStep.cs — шаг места полной настройки (T111f8sl18): игра требует
// сместиться в зону места, выдержка зоны копится на часах настройки, подсказка места
// обновляется каждый тик (S128, T110af3b). Вынесено из Features/SceneSetupFeature.cs слово
// в слово: host-backed поля — напрямую через ISceneSetupHost, состояние хода (выдержка зоны,
// последнее смещение) — через SceneSetupRoundState, журнал и раковина событий до игры
// переданы конструктором; приём показа сбрасывает тот же экземпляр, что и фича.
// T112s-b12-b: целевой шаг приходит параметром из ребра таблицы (поле To строки), этап и
// шаг вида пишет единственный метод фичи EnterStep, переданный конструктором.

using System;
using System.Globalization;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Шаг места полной настройки (S128, T110af3b): вход в зону места, выдержка
    /// SetupPlaceSettleSec, подсказка «куда сместиться».</summary>
    internal sealed class SceneSetupPlaceStep
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SessionJournal? journal;
        private readonly SceneSetupShowAccept sceneSetupAccept;
        private readonly IPreGameFlow flow; // раковина событий до игры: выдержка места подаёт Elapsed (T111f4d, часть b1)
        private readonly SceneSetupRoundState roundState;
        private readonly Action<string> enterStep; // T112s-b12-b: единственный писатель этапа и шага вида

        internal SceneSetupPlaceStep(ISceneSetupHost host, ISceneSetupView preGame, SessionJournal? journal,
            SceneSetupShowAccept sceneSetupAccept, IPreGameFlow flow, SceneSetupRoundState roundState, Action<string> enterStep)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.sceneSetupAccept = sceneSetupAccept;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            this.roundState = roundState;
            this.enterStep = enterStep ?? throw new ArgumentNullException(nameof(enterStep)); // как у соседнего flow
        }

        /// <summary>Начало шага места (S128, T110af3b): игра требует сместиться в зону места;
        /// выдержка зоны с нуля, приём показа сброшен, подсказка места ставится по текущему
        /// кадру. Кивок и покачивание на шаге ничего не делают (S121, в PreGameChrome уже так).
        /// Целевой шаг приходит из ребра таблицы (T112s-b12-b); стадию и шаг вида пишет
        /// EnterStep на месте прежнего вызова вида, между сбросами стадию никто не читает.</summary>
        internal void BeginSceneSetupPlace(SceneSetupPlace place, string step)
        {
            host.SceneSetupPlace = place;
            host.SceneSetupPoint = 0;
            roundState.SceneSetupZoneSince = null;
            host.SceneSetupZoneAsked = false;
            sceneSetupAccept.Reset();
            enterStep(step); // T112s-b12-b: стадия Place и шаг вида из To строки таблицы
            preGame.SetSceneSetupPassLine(SceneSetupPassLine());
            preGame.SetSceneSetupHold(0.0);
            preGame.SetSceneSetupResult(string.Empty);
            preGame.SetSceneSetupStatus(string.Empty); // подсказку места ведёт панель поля содержания
            UpdateSceneSetupPlaceHint(SceneSetupPlayerOffset());
            SayDebug("Настройка сцены: шаг места, круг "
                + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupPlaceName(host.SceneSetupPlace));
        }

        /// <summary>Тик шага места (S128, T110af3b): смещение игрока от центра считается по
        /// кадру; в зоне время выдержки копится, вне зоны и без человека — сбрасывается;
        /// подсказка места обновляется каждый тик. Непрерывные SetupPlaceSettleSec в зоне —
        /// заметка журнала и показы точек этого места с первой точки.</summary>
        internal void StepSceneSetupPlace()
        {
            var offset = SceneSetupPlayerOffset();
            roundState.SceneSetupPlayerOffsetM = offset ?? double.NaN;
            if (offset is { } inZoneOffset && SceneSetupZoneEnter(inZoneOffset))
            {
                roundState.SceneSetupZoneSince ??= host.SceneSetupClock; // вошёл в зону: выдержка пошла
            }
            else
            {
                roundState.SceneSetupZoneSince = null; // вне зоны или человека нет — выдержка с начала
            }

            UpdateSceneSetupPlaceHint(offset);
            if (roundState.SceneSetupZoneSince is { } since && host.SceneSetupClock - since >= host.SetupPlaceSettleSec)
            {
                journal?.Note("event", "место: круг " + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                    + ", " + SceneSetupPlaceName(host.SceneSetupPlace)
                    + ", игрок в зоне, смещение "
                    + offset!.Value.ToString("0.00", CultureInfo.InvariantCulture) + " м"); // зона выдержана (T110af3b, контракт «Явные причины»)
                flow.Emit(CommandKind.Elapsed, null); // выдержка места истекла: шаг ведёт действие строки (T111f4d, часть b1)
            }
        }

        /// <summary>Подсказка шага места (S128, T110af3b): заголовок — куда сместиться; вторая
        /// строка — «Стойте на месте» в зоне, иначе «Осталось N см» (N округлён вверх до пяти
        /// сантиметров); человека нет — остаётся вся дистанция места. Тело — в
        /// SceneSetupPlaceHint (T111f8sl2).</summary>
        internal void UpdateSceneSetupPlaceHint(double? offsetM)
        {
            var (title, line) = SceneSetupPlaceHint.Lines(host.SceneSetupPlace, offsetM);
            preGame.SetSceneSetupPlaceHint(title, line);
        }

        // --- Узкие пересылки, те же, что у фичи (T111f8aj, T111f8sl2) ---
        private void SayDebug(string line) => host.SayDebug(line);

        /// <summary>Строка круга над точками (S113, T110af3b). Тело — в SceneSetupTexts (T111f8aj).</summary>
        private string SceneSetupPassLine() => SceneSetupTexts.PassLine(host.SceneSetupRound, host.SetupMaxRounds, host.SceneSetupPlace);

        /// <summary>Имя места круга для строк и журнала (T110af3b). Тело — в SceneSetupTexts (T111f8aj).</summary>
        private string SceneSetupPlaceName(SceneSetupPlace place) => SceneSetupTexts.PlaceName(place);

        /// <summary>Смещение игрока от центра настройки (S128, T110af3b). Тело — в SceneSetupPoseMath (T111f8sl2).</summary>
        private double? SceneSetupPlayerOffset()
            => SceneSetupPoseMath.PlayerOffset(host.GestureDemoPose ?? host.NearestPoseForGestures(),
                host.SceneSetupCenterX, host.SceneSetupCenterZ);

        /// <summary>Игрок в зоне места на шаге места (S128, T110af3b). Тело — в SceneSetupZoneRule (T111f8aj).</summary>
        private bool SceneSetupZoneEnter(double offsetM) => SceneSetupZoneRule.Enter(host.SceneSetupPlace, offsetM);
    }
}
