// T111f4b4: факты семейства Record частичного класса FlowPreGameActionsTests,
// перенесены из FlowPreGameActionsTests.cs без изменения тел.

using DanceLab.Core.Flow;
using DanceLab.Player;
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

        /// <summary>T111f11e: шаг Press полной цели с явным именем действия: у голосовых
        /// строк карточки (T111f11b) имя действия не выводится из приставки цели.</summary>
        private static void Execute(FlowActions actions, string target, string action)
        {
            actions.Execute(new FlowStep(
                FlowState.PreGame(PreGameScreen.Menu),
                new FlowCommand(CommandKind.Press, target, FlowSource.Pointer),
                FlowState.PreGame(PreGameScreen.Record),
                action,
                null));
        }

        /// <summary>T111f11e: голосовые команды карточки записи (T111f11b) исполняются
        /// через реестр с аргументом полной цели; «ракурс N» берёт номер из кода камеры
        /// (CameraCodes.CameraNumber, авария FormatException на «Camera:c05»), «связка N»,
        /// ступень скорости и число ракурсов — из самой цели.</summary>
        [Fact]
        public void RecordViewAngle_AndOtherVoiceActions_ExecuteWithTargetArgument()
        {
            var (node, actions) = RegisterAll();
            Execute(actions, Targets.Camera("c05"), Targets.RecordViewAngle);
            Execute(actions, Targets.Camera("c01"), Targets.RecordViewAngle);
            Execute(actions, Targets.RecordOpenType(5), Targets.RecordOpenTypePrefix);
            Execute(actions, Targets.Speed(1.5), Targets.SpeedPrefix);
            Execute(actions, Targets.PauseViewsCount(2), Targets.RecordViewsCount);
            Execute(actions, Targets.SpeedDown, Targets.SpeedDown); // имя действия равно имени цели
            Execute(actions, Targets.SpeedUp, Targets.SpeedUp);
            Execute(actions, Targets.SpeedNormal, Targets.SpeedNormal);
            AssertCalls(node, "CardViewAngle:5", "CardViewAngle:1", "OpenRecordOfType:5",
                "SetSpeed:1.5", "SetViewsCount:2", "StepSpeed:-1", "StepSpeed:1", "SetSpeed:1");
        }
    }
}
