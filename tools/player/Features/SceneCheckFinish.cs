// Features/SceneCheckFinish.cs — итог быстрой проверки сцены как сущность (T111f8sl29,
// specs/player/architecture.md, раздел «Фичи», шаблон выноса фичи): тела переехали из
// SceneCheckFeature.cs слово в слово (принцип 11). Сцена — через ISceneCheckHost (запись
// WithCheck), запись файла — через ISceneCheckActions (узкая поверхность фичи), состояние —
// SceneCheckState, показ — ISceneCheckView.
using System;
using System.Globalization;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Итог быстрой проверки сцены (specs/player/scene.md, S114, T110s3):
    /// условие пройдена, итог с записью проверки в сцену и сроком автоухода, обёртки
    /// Passed/Failed от строк таблицы (T111f4, часть e). Состояние — SceneCheckState,
    /// показ — ISceneCheckView, члены окна вне области — ISceneCheckHost.</summary>
    internal sealed class SceneCheckFinish
    {
        private readonly ISceneCheckHost host;
        private readonly ISceneCheckActions actions; // запись сцены: узкая поверхность фичи (T111f8sl29)
        private readonly ISceneCheckView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SceneCheckState state; // состояние проверки (T111f8sl29)
        private readonly SessionJournal? journal;

        // данные через узкие поверхности, имена сохранены — перенесённые тела не менялись
        private SceneSettings scene { get => host.Scene; set => host.Scene = value; }
        private void SaveScene() => actions.SaveScene();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public SceneCheckFinish(ISceneCheckHost host, ISceneCheckActions actions, ISceneCheckView preGame,
            SceneCheckState state, SessionJournal? journal)
        {
            this.host = host;
            this.actions = actions;
            this.preGame = preGame;
            this.state = state;
            this.journal = journal;
        }

        /// <summary>Средняя ошибка зафиксированных точек в допуске (T111f4, часть e):
        /// та же формула, что в FinishSceneCheck; условие строки шага Point3.</summary>
        internal bool SceneCheckPassed()
        {
            return SceneCheckAimError.Mean(state.sceneCheckErrors) <= SceneCheckState.SceneCheckTolM;
        }

        /// <summary>Часы всемирного времени (D2, T112s-a8): запись проверки в сцену.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Итог быстрой проверки (S114, T110s3): решение приходит от строки
        /// таблицы (T111f4, часть e) — на шаге Point3 условие SceneCheckPassed выбирает
        /// действие SceneCheck.Passed или SceneCheck.Failed. Средняя ошибка по ResidualM
        /// не больше SceneCheckTolM — сцена верна, результат пишется в файл сцены и итог
        /// стоит до автоухода. Иначе — «точность ниже допуска», кнопки «Настроить сцену»
        /// и «Позже» с ответом головой; запись проверки в файл не делается.</summary>
        internal void FinishSceneCheck(bool passed)
        {
            var mean = SceneCheckAimError.Mean(state.sceneCheckErrors);
            journal?.Note("event", "проверка: средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см → " + (passed ? "верна" : "неверна")); // итог быстрой проверки (T110ad2, контракт «Явные причины»)
            var result = "Средняя ошибка " + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см — "
                + (passed ? "сцена верна" : "точность ниже допуска");
            state.sceneCheckActive = false;
            state.sceneCheckFailed = !passed; // тот же признак, что ставит вид (SetSceneCheckOverTolerance(true)) (T111f4, часть e)
            if (passed)
            {
                preGame.SetSceneCheck(0, SceneCheckState.SceneCheckPoints.Length, result);
                scene = scene.WithCheck(mean, Clock.UtcNow);
                SaveScene();
                state.sceneCheckDoneUntil = state.sceneCheckClock + SceneCheckState.SceneCheckDoneSec; // итог стоит с результатом, меню само (S126, T110ac)
                return;
            }

            // ошибка выше допуска (S114, T110s3): предложение полной настройки теми же
            // кнопками и ответом головой, что на варианте без экрана; перестройка экрана
            // стирает счётчик и результат — результат ставится следом
            preGame.SetSceneCheckOverTolerance(true);
            preGame.SetSceneCheck(0, SceneCheckState.SceneCheckPoints.Length, result);
        }

        /// <summary>Итог «сцена верна» от строки таблицы (T111f4, часть e): счётчик точек
        /// плюс один и итог; зовётся действием SceneCheck.Passed.</summary>
        internal void FinishPassed()
        {
            state.sceneCheckIndex++;
            FinishSceneCheck(true);
        }

        /// <summary>Итог «точность ниже допуска» от строки таблицы (T111f4, часть e):
        /// счётчик точек плюс один и итог; зовётся действием SceneCheck.Failed.</summary>
        internal void FinishFailed()
        {
            state.sceneCheckIndex++;
            FinishSceneCheck(false);
        }
    }
}
