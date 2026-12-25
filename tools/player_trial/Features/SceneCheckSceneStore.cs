// Features/SceneCheckSceneStore.cs — запись сцены в файл этого запуска как сущность
// (T111f8sl29, specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса фичи): тело
// переехало из SceneCheckFeature.cs слово в слово (принцип 11). Сцена и путь файла — через
// ISceneCheckHost, показ — ISceneCheckView, отладка — SayDebug поверхности окна.
using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Запись сцены в файл этого запуска (S110, T109s): прежняя версия сохраняется,
    /// новая становится текущей; неудача — строка в отладке, окно продолжает работать.
    /// Сцена и путь файла — ISceneCheckHost, показ — ISceneCheckView.</summary>
    internal sealed class SceneCheckSceneStore
    {
        private readonly ISceneCheckHost host;
        private readonly ISceneCheckView preGame; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly SessionJournal? journal;

        // данные через узкие поверхности, имена сохранены — перенесённые тела не менялись
        private SceneSettings scene => host.Scene;
        private string scenePath => host.ScenePath;
        private void SayDebug(string line) => host.SayDebug(line);

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public SceneCheckSceneStore(ISceneCheckHost host, ISceneCheckView preGame, SessionJournal? journal)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
        }

        /// <summary>Пишет сцену в файл этого запуска (S110, T109s): прежняя версия сохраняется,
        /// новая становится текущей; неудача — строка в отладке, окно продолжает работать.</summary>
        internal void SaveScene()
        {
            if (scenePath.Length == 0)
            {
                return;
            }

            try
            {
                var previous = SceneStore.Load(scenePath);
                var versions = new List<SceneSettings>(previous.Versions) { previous.Current };
                SceneStore.Save(scenePath, new SceneStoreState(scene, versions));
                preGame.SetScene(scene); // экран «Параметры сцены» показывает свежую сцену (S117, T109t1)
                journal?.Note("event", "сцена сохранена: версия " + versions.Count.ToString(CultureInfo.InvariantCulture)
                    + ", экран " + (scene.Screen != null ? "записан" : "не записан")); // сохранение сцены (T110ad2)
            }
            catch (Exception ex)
            {
                SayDebug("Сцена не сохранена (" + scenePath + "): " + ex.Message);
            }
        }
    }
}
