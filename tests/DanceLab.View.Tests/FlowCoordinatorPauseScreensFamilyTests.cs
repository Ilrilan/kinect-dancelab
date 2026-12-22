// Изменение specs/player/trial-architecture-change.md, этап B, задачи B5 и B6 (экраны
// ракурсов паузы, выход из попытки): безоконная проверка координатора на настоящей таблице
// с настоящими FlowGuards, FlowActions и журналом (образец
// FlowCoordinatorPlayPauseFamilyTests.cs): варианты строк экранов паузы выбираются
// условиями GameUi, CameraScreensOnPlay и AngleAvailable; действие по эффекту ставит
// окно-двойник в цель строки, при ложном условии клетки выбора ракурса исполняется
// безусловный вариант и экран остаётся. Состояние-двойник окна — замыкания gameUi,
// cameraScreensOnPlay и angleAvailable; условия зарегистрированы теми же строками, что
// в окне (MainWindow.RegisterFlowGuards); выход из попытки (ToTracks с Final) идёт
// действием LeaveFinal без записи шага. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: строки экранов ракурсов паузы и выход из попытки (B5, B6).</summary>
    public class FlowCoordinatorPauseScreensFamilyTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorPauseScreensFamilyTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-pause-screens-family-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Стенд: настоящая таблица, настоящие реестры, координатор и журнал;
        /// условия и действия — замыкания на двойники окна (в игре: gameUi истинно).</summary>
        private sealed class Harness : IDisposable
        {
            public FlowMachine Machine { get; }
            public FlowCoordinator Coordinator { get; }
            public SessionJournal Journal { get; }
            public string Executed { get; private set; } = string.Empty;
            public bool GameUi { get; set; } = true; // окно в игре (S148)
            public bool CameraScreensOnPlay { get; set; }
            public bool AngleAvailable { get; set; } = true;
            public FlowState WindowState { get; private set; }

            public Harness(string root, FlowState initial)
            {
                WindowState = initial;
                Journal = SessionJournal.Start(root, string.Empty, () => 0)!;
                Machine = new FlowMachine(PlayerFlow.Table, initial);

                var guards = new FlowGuards();
                guards.Register(PlayGuards.GameUi, _ => GameUi); // те же строки, что в RegisterFlowGuards окна
                guards.Register(PlayGuards.CameraScreensOnPlay, _ => CameraScreensOnPlay);
                guards.Register(PlayGuards.AngleAvailable, _ => AngleAvailable);

                var actions = new FlowActions();
                actions.Register("PauseAndOpenPauseCamera", step => { Executed = "PauseAndOpenPauseCamera"; WindowState = step.To; });
                actions.Register("PauseCameraOpen", step => { Executed = "PauseCameraOpen"; WindowState = step.To; });
                actions.Register("PauseCameraClose", step => { Executed = "PauseCameraClose"; WindowState = step.To; });
                actions.Register("PauseViewsClose", step => { Executed = "PauseViewsClose"; WindowState = step.To; });
                actions.Register("PauseCameraPage", step => { Executed = "PauseCameraPage"; WindowState = step.To; });
                actions.Register("SwitchAngle", step => { Executed = "SwitchAngle"; WindowState = step.To; });
                actions.Register("LeaveFinal", step => { Executed = "LeaveFinal"; WindowState = step.To; });

                Coordinator = new FlowCoordinator(Machine, actions, guards, Journal, () => WindowState);
            }

            /// <summary>Закрытие журнала писателя.</summary>
            public void Dispose()
            {
                Journal.Dispose();
            }

            /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite).</summary>
            public string[] FlowLines()
            {
                using var stream = new FileStream(Journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream, new UTF8Encoding(false));
                var lines = new List<string>();
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parsed = JournalLine.Parse(line);
                    if (parsed.Kind == "flow")
                    {
                        lines.Add(parsed.Details);
                    }
                }

                return lines.ToArray();
            }

            /// <summary>Всякий ли отказ записан: поиск «отказано» по всем строкам журнала.</summary>
            public bool HasRefusal()
            {
                using var stream = new FileStream(Journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream, new UTF8Encoding(false));
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (JournalLine.Parse(line).Details.IndexOf("отказано", StringComparison.Ordinal) >= 0)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>(B7c) Окно закрыло экраны паузы само (отказ носителя, смена оформления):
        /// событие PauseScreensClosed с шагов экранов ведёт действием PauseCameraClose в меню
        /// паузы с тем же суффиксом; с шага меню строки нет, команда ничего не делает.</summary>
        [Fact]
        public void PauseScreensClosed_LeadsToPauseMenuWithSameSuffix()
        {
            using (var views = new Harness(root, FlowState.Play(PlaySteps.PauseViews + PlaySteps.StopSuffix)))
            {
                views.Coordinator.Handle(new FlowCommand(CommandKind.PauseScreensClosed, null, FlowSource.Program));

                Assert.Equal("PauseCameraClose", views.Executed);
                Assert.Equal(FlowState.Play(PlaySteps.PauseMenu + PlaySteps.StopSuffix), views.Machine.State);
                Assert.Equal(new[] { "Play.PauseViews.Stop → Play.PauseMenu.Stop; PauseScreensClosed; Program" }, views.FlowLines());
            }

            using (var camera = new Harness(root, FlowState.Play(PlaySteps.PauseCamera)))
            {
                camera.Coordinator.Handle(new FlowCommand(CommandKind.PauseScreensClosed, null, FlowSource.Program));

                Assert.Equal(FlowState.Play(PlaySteps.PauseMenu), camera.Machine.State);
            }

            using (var menu = new Harness(root, FlowState.Play(PlaySteps.PauseMenu)))
            {
                menu.Coordinator.Handle(new FlowCommand(CommandKind.PauseScreensClosed, null, FlowSource.Program));

                Assert.Equal(FlowState.Play(PlaySteps.PauseMenu), menu.Machine.State);
                Assert.Equal(string.Empty, menu.Executed);
            }
        }

        /// <summary>(а, B5) «◉» на идущем треке в игре: условие CameraScreensOnPlay истинно —
        /// пауза с меню и экран положений; в журнале «Play.Playing → Play.PauseCamera»,
        /// окончания «окно осталось» нет (S103, T109le3).</summary>
        [Fact]
        public void Playing_PressPauseCameraScreen_GuardTrue_PauseCamera()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Playing));
            h.CameraScreensOnPlay = true;

            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PauseCameraScreen, FlowSource.Gesture));

            Assert.Equal("PauseAndOpenPauseCamera", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.Machine.State);
            Assert.Equal(new[] { "Play.Playing → Play.PauseCamera; Press [PauseCameraScreen]; Gesture" }, h.FlowLines());
            Assert.DoesNotContain("окно осталось", h.FlowLines()[0], StringComparison.Ordinal);
        }

        /// <summary>(б, B5) Кнопка «◉» на паузе с меню после позы остановки: условие GameUi
        /// истинно — экран положений с тем же суффиксом: PauseMenu.Stop → PauseCamera.Stop.</summary>
        [Fact]
        public void PauseMenuStop_PressPauseCameraScreen_GameUi_PauseCameraStop()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseMenu + PlaySteps.StopSuffix));

            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PauseCameraScreen, FlowSource.Gesture));

            Assert.Equal("PauseCameraOpen", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera + PlaySteps.StopSuffix), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera + PlaySteps.StopSuffix), h.Machine.State);
            Assert.Equal(new[] { "Play.PauseMenu.Stop → Play.PauseCamera.Stop; Press [PauseCameraScreen]; Gesture" }, h.FlowLines());
        }

        /// <summary>(в, B5) «Нет» головой на экране положений: Cancel ведёт в меню паузы
        /// с тем же суффиксом: PauseCamera.Stop → PauseMenu.Stop.</summary>
        [Fact]
        public void PauseCameraStop_Cancel_PauseMenuStop()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseCamera + PlaySteps.StopSuffix));

            h.Coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal("PauseCameraClose", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseMenu + PlaySteps.StopSuffix), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseMenu + PlaySteps.StopSuffix), h.Machine.State);
            Assert.Equal(new[] { "Play.PauseCamera.Stop → Play.PauseMenu.Stop; Cancel; Gesture" }, h.FlowLines());
        }

        /// <summary>(г, B5) Кнопка «‹ Назад» на «Ракурсах эталона»: PauseViewsClose ведёт
        /// на экран положений с тем же суффиксом: PauseViews.Stop → PauseCamera.Stop.</summary>
        [Fact]
        public void PauseViewsStop_PressPauseViewsClose_PauseCameraStop()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseViews + PlaySteps.StopSuffix));

            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PauseViewsClose, FlowSource.Gesture));

            Assert.Equal("PauseViewsClose", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera + PlaySteps.StopSuffix), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera + PlaySteps.StopSuffix), h.Machine.State);
            Assert.Equal(new[] { "Play.PauseViews.Stop → Play.PauseCamera.Stop; Press [PauseViewsClose]; Gesture" }, h.FlowLines());
        }

        /// <summary>(д, B5) Листание экрана положений: шаг не меняется, «окно осталось» нет.</summary>
        [Fact]
        public void PauseCamera_PageNext_StepKept_NoWindowRemained()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseCamera));

            h.Coordinator.Handle(new FlowCommand(CommandKind.PageNext, null, FlowSource.Gesture));

            Assert.Equal("PauseCameraPage", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.Machine.State);
            Assert.Equal(new[] { "Play.PauseCamera → Play.PauseCamera; PageNext; Gesture" }, h.FlowLines());
            Assert.DoesNotContain("окно осталось", h.FlowLines()[0], StringComparison.Ordinal);
        }

        /// <summary>(е, B5) Выбор недоступного ракурса: условие AngleAvailable ложно —
        /// исполняется безусловный вариант SwitchAngle на тот же шаг, экран остаётся:
        /// отказа и «окно осталось» нет (S5).</summary>
        [Fact]
        public void PauseCamera_AngleUnavailable_ScreenKept()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.PauseCamera));
            h.AngleAvailable = false;

            h.Coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.Camera("c09"), FlowSource.Gesture));

            Assert.Equal("SwitchAngle", h.Executed);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.WindowState);
            Assert.Equal(FlowState.Play(PlaySteps.PauseCamera), h.Machine.State);
            Assert.Equal(new[] { "Play.PauseCamera → Play.PauseCamera; Press [Camera:c09]; Gesture" }, h.FlowLines());
            Assert.False(h.HasRefusal());
            Assert.DoesNotContain("окно осталось", h.FlowLines()[0], StringComparison.Ordinal);
        }

        /// <summary>(ж, B6) «К трекам» под итоговой карточкой: LeaveFinal ведёт в меню до игры
        /// без записи шага: в журнале одна строка flow перехода (S151, T110y4).</summary>
        [Fact]
        public void Final_ToTracks_LeaveFinal_PreGameMenu_NoStep()
        {
            using var h = new Harness(root, FlowState.Play(PlaySteps.Final));

            h.Coordinator.Handle(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Gesture));

            Assert.Equal("LeaveFinal", h.Executed);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), h.WindowState);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), h.Machine.State);
            Assert.Equal(new[] { "Play.Final → PreGame.Menu; ToTracks; Gesture" }, h.FlowLines());
        }
    }
}
