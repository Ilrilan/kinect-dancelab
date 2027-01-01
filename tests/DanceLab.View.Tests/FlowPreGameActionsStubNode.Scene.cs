// T111f4b2: часть заглушки узла — семейство Scene (проверка сцены, параметры сцены,
// полная настройка, «3D сцена»): члены ISceneFlowNode перенесены из
// FlowPreGameActionsStubNode.cs слово в слово; факты не меняются.

using System.Collections.Generic;

namespace DanceLab.View.Tests
{
    /// <summary>Часть заглушки узла: члены ISceneFlowNode.</summary>
    internal sealed partial class NodeStub
    {
        public void SkipSceneCheck() => Note("SkipSceneCheck");
        public void TakeSceneCheckPoint() => Note("TakeSceneCheckPoint"); // T111f4 (часть e): действие строки события точки
        public void FinishPassed() => Note("FinishPassed"); // T111f4 (часть e): действие строки итога «сцена верна»
        public void FinishFailed() => Note("FinishFailed"); // T111f4 (часть e): действие строки итога «ниже допуска»
        public void OpenSceneParams() => Note("OpenSceneParams");
        public void ApplySceneParamsSave() => Note("ApplySceneParamsSave");
        public void ShowSceneParamsHeight() => Note("ShowSceneParamsHeight");
        public void StepSensorHeightDown() => Note("StepSensorHeightDown"); // T111f5d2ze: полоса высоты «Параметров сцены»
        public void StepSensorHeightUp() => Note("StepSensorHeightUp");
        public void SelectHeightBySensor() => Note("SelectHeightBySensor");
        public void ShowDiagonalBand() => Note("ShowDiagonalBand");
        public void SelectSceneParamsDiagonal(string step) => Note("SelectSceneParamsDiagonal:" + step);
        public void StartSceneSetup(string step) => Note("StartSceneSetup"); // T112s-b12-a: целевой шаг приходит из ребра, заглушка его не записывает
        public void OpenScene3d() => Note("OpenScene3d");
        public void GoSceneSetupNext(string step) => Note("GoSceneSetupNext");
        public void GoSceneSetupReady(string step) => Note("GoSceneSetupReady");
        public void RestartSceneSetupShow(string step) => Note("RestartSceneSetupShow");
        public void RestartSceneSetup(string step) => Note("RestartSceneSetup");
        public void KeepSceneSetupAsIs(string step) => Note("KeepSceneSetupAsIs"); // T112s-b12-b: цель приходит из ребра, заглушка её не записывает
        public void FinishSceneSetupAtDone() => Note("FinishSceneSetupAtDone");
        public void SelectSceneSetupDiagonal(string step) => Note("SelectSceneSetupDiagonal:" + step);
        public bool SceneSetupAccuracyLowNodAllowed() // T111f4d: условие строки Confirm шага AccuracyLow
        {
            Note("SceneSetupAccuracyLowNodAllowed");
            return true;
        }

        public void BeginSceneSetupPoints(string step) => Note("BeginSceneSetupPoints"); // T111f4d (часть b1): действие строки Elapsed шага Place
        public void StartSecondRound(string step) => Note("StartSecondRound"); // T111f4d (часть b1): действие строки Elapsed шага Points
        public bool SceneSetupPauseOver() // T111f4d (часть b1): условие строки Elapsed шага Points
        {
            Note("SceneSetupPauseOver");
            return false;
        }

        public void BeginSceneSetupRetry(string step) => Note("BeginSceneSetupRetry"); // T111f4d (часть b2): действия строк SceneSolved шага Points
        public void BeginNextSceneSetupPlace(string step) => Note("BeginNextSceneSetupPlace");
        public void ShowSceneSetupSolved(string step) => Note("ShowSceneSetupSolved");
        public void StartRoundPause() => Note("StartRoundPause");
        public void BeginSceneSetupAccuracyLow(string step) => Note("BeginSceneSetupAccuracyLow");
    }
}
