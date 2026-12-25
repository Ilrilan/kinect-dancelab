// T111f4b4: факты семейства Record частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        /// <summary>T111f4h: регистрации идут по действиям строк таблицы; у строк старта
        /// попытки имя действия не равно цели кнопки (Record.OfferPreview, Record.Start,
        /// Record.Watch, Record.Dance), «Танцевать» меню — Record.OpenStyles; регистраций
        /// по целям мостов записей нет.</summary>
        [Fact]
        public void RegisterRecord_RegistersFamilyActions()
        {
            var (_, actions) = RegisterAll();
            AssertRegistered(actions, Targets.RecordOpenStyles, Targets.RecordGenrePrefix,
                Targets.RecordOpenPrefix, Targets.RecordTakePrefix, Targets.RecordOfferPreview,
                Targets.RecordStart, Targets.RecordCamera, Targets.RecordWatch, Targets.RecordDance,
                Targets.PreviewDoneLibrary, Targets.CameraPickPrefix, Targets.CameraSecondPrefix,
                Targets.CameraViews, Targets.CameraMain, Targets.ViewsCountPrefix,
                Targets.RecommendOpenPrefix, Targets.RecordClassBasic, Targets.RecordClassAdvanced,
                Targets.RecordClassFull, Targets.CameraSecondRow, Targets.CameraRowBack); // T111f5d2z1, T111f4c
            Assert.False(actions.IsRegistered(Targets.PreviewWatch), "мост снят (T111f4h): действие строки Record.Watch");
            Assert.False(actions.IsRegistered(Targets.PreviewDance), "мост снят (T111f4h): действие строки Record.Dance");
            Assert.False(actions.IsRegistered(Targets.PreviewDoneDance), "мост снят (T111f4h): действие строки Record.Dance");
        }

        [Fact]
        public void RecordBuilders_CallNodeWithSameArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.RecordOpen("s1"));
            Execute(actions, Targets.RecordTake("s2"));
            Execute(actions, Targets.CameraPick(3));
            Execute(actions, Targets.CameraSecond(1));
            Execute(actions, Targets.ViewsCount(2));
            Execute(actions, Targets.RecommendOpen("s3"));
            Execute(actions, Targets.RecordOfferPreview); // T111f4h: строка «Старта» под условием предложения показа
            Execute(actions, Targets.RecordStart); // T111f4h: попытка из окна
            Execute(actions, Targets.RecordWatch); // T111f4h: показ
            Execute(actions, Targets.RecordDance); // T111f4h: попытка после показа
            Execute(actions, Targets.RecordOpenStyles); // T111f4h: «Танцевать» меню, ввидовой Show
            AssertCalls(node, "OpenRecordFromLibrary:s1", "OpenRecordFromCard:s2", "PickCardViewAndClose:3",
                "PickSecondView:1", "SetViewsCount:2", "OpenRecordFromLibrary:s3", "OfferPreview",
                "StartRecord", "StartPreview", "DancePreview", "ShowScreen:Styles");
        }
    }
}
