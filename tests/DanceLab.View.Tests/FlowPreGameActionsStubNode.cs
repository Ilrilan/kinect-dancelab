// T111f5d2zD: заглушка узла пяти семейств вынесена из FlowPreGameActionsTests.cs
// (правило о размерах файлов, specs/player/trial-architecture.md, «Размеры и размещение»);
// сами факты не меняются. T111f4b2: реализации членов каждого интерфейса семьи разнесены
// по частям FlowPreGameActionsStubNode.<семейство>.cs; здесь класс со списком интерфейсов
// и общие члены (журнал вызовов, запись, общий показ экрана).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка узла всех пяти семейств: каждый вызов записывается строкой
    /// «метод:аргумент».</summary>
    internal sealed partial class NodeStub : IRecordFlowNode, ILoginFlowNode, IProfilesFlowNode, ISceneFlowNode, IMiscFlowNode
    {
        public readonly List<string> Calls = new List<string>();

        private void Note(string call)
        {
            Calls.Add(call);
        }

        public void ShowScreen(PreGameScreen screen) => Note("ShowScreen:" + screen);
    }
}
