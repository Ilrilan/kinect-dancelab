// T111f4b2: часть заглушки узла — семейство Misc (обучение, настройки): члены
// IMiscFlowNode перенесены из FlowPreGameActionsStubNode.cs слово в слово; факты
// не меняются.

using System.Collections.Generic;

namespace DanceLab.View.Tests
{
    /// <summary>Часть заглушки узла: члены IMiscFlowNode.</summary>
    internal sealed partial class NodeStub
    {
        public void OpenTutorialFromHeader() => Note("OpenTutorialFromHeader");
        public void FinishTutorial() => Note("FinishTutorial");
        public void ShowSettingsScreen() => Note("ShowSettingsScreen");
        public void ShowSettingsMethodsPage() => Note("ShowSettingsMethodsPage");
        public void ShowSettingsHoldPage() => Note("ShowSettingsHoldPage");
        public void ApplyHoldStep(int steps) => Note("ApplyHoldStep:" + steps);
        public void ToggleSettingsMethod(string methodState) => Note("ToggleSettingsMethod:" + methodState);
    }
}
