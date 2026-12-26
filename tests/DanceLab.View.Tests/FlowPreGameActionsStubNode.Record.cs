// T111f4b2: часть заглушки узла — семейство Record (записи, карточка записи, показы,
// «Ракурс», ряды ракурсов): члены IRecordFlowNode перенесены из FlowPreGameActionsStubNode.cs
// слово в слово; факты не меняются. T111f4c: новый член CameraRowBack (Back и Cancel шагов
// «Ракурса»).

using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.View.Tests
{
    /// <summary>Часть заглушки узла: члены IRecordFlowNode.</summary>
    internal sealed partial class NodeStub
    {
        public void OpenRecordFromLibrary(string seq) => Note("OpenRecordFromLibrary:" + seq);
        public void OpenRecordFromCard(string seq) => Note("OpenRecordFromCard:" + seq);
        public bool PreviewOfferWanted() { Note("PreviewOfferWanted"); return false; } // T111f4h: условие строки заглушки даёт ложь
        public void OfferPreview() => Note("OfferPreview"); // T111f4h
        public void StartRecord() => Note("StartRecord"); // T111f4h
        public void StartPreview() => Note("StartPreview");
        public void DancePreview() => Note("DancePreview");
        public void BackToLibrary() => Note("BackToLibrary");
        public void PickCardView(int number) => Note("PickCardView:" + number);
        public void PickCardViewAndClose(int number) => Note("PickCardViewAndClose:" + number);
        public void PickSecondView(int number) => Note("PickSecondView:" + number);
        public void SetViewsCount(int count) => Note("SetViewsCount:" + count);
        public void BackToCameraMainRow() => Note("BackToCameraMainRow");
        public void SetGenre(string genreCode) => Note("SetGenre:" + genreCode); // T111f5d2z1
        public void SetClass(bool advanced, bool full) => Note("SetClass:" + advanced + full);
        public void OpenSecondRow() => Note("OpenSecondRow");
        public void OpenRecordOfType(int number) => Note("OpenRecordOfType:" + number); // T111f11b
        public void StepSpeed(int direction) => Note("StepSpeed:" + direction); // T111f11b
        public void SetSpeed(double value) => Note("SetSpeed:" + value.ToString(System.Globalization.CultureInfo.InvariantCulture)); // T111f11b
        public void CardViewAngle(int number) => Note("CardViewAngle:" + number); // T111f11b
        public void CameraRowBack(FlowStep step) => Note("CameraRowBack:" + step.To.Name); // T111f4c
    }
}
