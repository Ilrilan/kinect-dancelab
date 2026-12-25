// Features/SceneSetupFinishExit.cs — конец и выход полной настройки (T111f8sl36): «Готов»
// шага итога закрывает настройку в меню, выход без сохранения опускает флаг и сбрасывает
// приём показа (S126, T110ac, T109t3). Вынесено из Features/SceneSetupFeature.cs слово
// в слово: host-backed поля — напрямую через ISceneSetupHost, состояние хода — через
// SceneSetupRoundState; приём показа передан конструктором (тот же экземпляр, что у фичи).

using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Конец и выход полной настройки (S126, T110ac): закрывает экран настройки
    /// и сбрасывает ход; навигацию ведёт тот, кто зовёт.</summary>
    internal sealed class SceneSetupFinishExit
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;
        private readonly SceneSetupShowAccept sceneSetupAccept;
        private readonly SceneSetupRoundState roundState;

        internal SceneSetupFinishExit(ISceneSetupHost host, ISceneSetupView preGame,
            SceneSetupShowAccept sceneSetupAccept, SceneSetupRoundState roundState)
        {
            this.host = host;
            this.preGame = preGame;
            this.sceneSetupAccept = sceneSetupAccept;
            this.roundState = roundState;
        }

        /// <summary>Полная настройка закончена (успех или выход): экран закрывается, главное меню.</summary>
        internal void FinishSceneSetup()
        {
            host.SceneSetupActive = false;
            host.SceneSetupPauseUntil = -1.0;
            sceneSetupAccept.Reset();
            if (preGame.CurrentScreen == PreGameScreen.SceneSetup)
            {
                preGame.Show(PreGameScreen.Menu);
            }
        }

        /// <summary>Выход с полной настройки без сохранения (T109t3): флаг вниз, приём показа
        /// и пауза сброшены. Ничего не решает и в меню не ведёт — ведёт тот, кто зовёт
        /// (кнопка «‹ Главное» шапки; покачивание внутри настройки с T110ac ничего не выключает,
        /// S124).</summary>
        internal void AbandonSceneSetup()
        {
            host.SceneSetupActive = false;
            host.SceneSetupPauseUntil = -1.0;
            roundState.SceneSetupDoneUntil = -1.0; // шага итога нет (S126, T110ac)
            sceneSetupAccept.Reset();
        }
    }
}
