// Regression/PreGameVoiceSpeedAngleRegression.cs — сегмент «голос, скорость голосом и ракурс»
// прогона pregame (К16-j, нарезка водителей регрессий, specs/player/trial-architecture.md):
// фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку записи; голос
// меняет скорость на карточке записи; карточка записи и экран «Ракурс»: строка состояния,
// выбор положения, «нет» головой, голос «ракурс сзади» и «ракурс спереди», «Старт» с
// выбранного ракурса, повторная карточка помнит выбор. Код перенесён слово в слово (К16,
// строка T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок —
// через checks, к проверкам интерфейса — через ui.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «голос, скорость голосом и ракурс» прогона pregame: фикстуры голоса
    /// вместо микрофона, карточка записи, экран положений (S92, S106, S145, S146, T87, T93,
    /// T108e, T109b, T109lc, T109o2).</summary>
    internal sealed class PreGameVoiceSpeedAngleRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameVoiceSpeedAngleRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 1g-голос: основная фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку
            // записи выбранного стиля со связкой 5 (trial-labels T87, T82); имя файла — из manifest.json.
            // Голос слушает на «Записях», поэтому перед фикстурой открываются записи «Локинг».
            // Нет модели, фикстуры или записи в манифесте: шаг пропущен
            window.preGame.SetGenre("LO");
            var voiceFixture = MainWindow.VoiceFixturePath("связка пять");
            if (window.voice.ModelPresent && voiceFixture != null && File.Exists(voiceFixture))
            {
                var pcm = MainWindow.ReadWavPcm16(voiceFixture);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                var heard = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(3));
                checks.Assert(heard && window.CardSeqForChecks == window.OptsForChecks.Seq,
                    "фраза «связка пять» открывает карточку записи связки 5",
                    "screen=" + window.preGame.CurrentScreen + ", cardSeq=" + window.CardSeqForChecks + ", genre=" + window.preGame.CurrentGenre);
            }
            else
            {
                checks.Say("шаг=голос пропущен: нет модели или фикстуры (" + (voiceFixture ?? "нет в манифесте") + ")");
            }

            // 1g-скорость: голос меняет скорость на карточке записи (S92, T93): «быстрее» 1.5 с
            // подсвеченной кнопкой 1.5×, «медленнее» 1.0, ещё «медленнее» 0.5, «обычная скорость» 1.0.
            // Нет модели или фикстур: шаг пропущен; карточку открывает сценарий (S145, T109lc)
            if (window.preGame.CurrentScreen != PreGameScreen.Record)
            {
                window.OpenRecord(window.OptsForChecks.Seq);
                window.shell.UpdateLayout();
            }

            var fasterFixture = MainWindow.VoiceFixturePath("быстрее");
            var slowerFixture = MainWindow.VoiceFixturePath("медленнее");
            var normalFixture = MainWindow.VoiceFixturePath("обычная скорость");
            if (window.voice.ModelPresent && window.preGame.CurrentScreen == PreGameScreen.Record
                && fasterFixture != null && File.Exists(fasterFixture)
                && slowerFixture != null && File.Exists(slowerFixture)
                && normalFixture != null && File.Exists(normalFixture))
            {
                var faster = MainWindow.ReadWavPcm16(fasterFixture);
                window.voice.FeedFixture(faster, faster.Length);
                var spedUp = await MainWindow.WaitFor(() => Math.Abs(window.speedFactor - 1.5) <= 0.01, TimeSpan.FromSeconds(3));
                window.shell.UpdateLayout();
                var upButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "1,5×");
                checks.Assert(spedUp && upButton != null
                        && upButton.Background is SolidColorBrush upBg && upBg.Color == GameStyle.AccentColor,
                    "«быстрее» даёт скорость 1.5 и подсвечивает 1.5×",
                    "speedFactor=" + window.speedFactor.ToString("0.0", inv)
                    + ", кнопка=" + (upButton == null
                        ? "нет"
                        : upButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                var slower = MainWindow.ReadWavPcm16(slowerFixture);
                window.voice.FeedFixture(slower, slower.Length);
                var slowedToNormal = await MainWindow.WaitFor(() => Math.Abs(window.speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                checks.Assert(slowedToNormal, "«медленнее» даёт 1.0", "speedFactor=" + window.speedFactor.ToString("0.0", inv));

                window.voice.FeedFixture(slower, slower.Length);
                var slowedToHalf = await MainWindow.WaitFor(() => Math.Abs(window.speedFactor - 0.5) <= 0.01, TimeSpan.FromSeconds(3));
                checks.Assert(slowedToHalf, "ещё «медленнее» даёт 0.5", "speedFactor=" + window.speedFactor.ToString("0.0", inv));

                var normal = MainWindow.ReadWavPcm16(normalFixture);
                window.voice.FeedFixture(normal, normal.Length);
                var backToNormal = await MainWindow.WaitFor(() => Math.Abs(window.speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                checks.Assert(backToNormal, "«обычная скорость» возвращает 1.0", "speedFactor=" + window.speedFactor.ToString("0.0", inv));
            }
            else
            {
                checks.Say("шаг=скорость-голосом пропущен: нет модели, фикстур или карточки записи");
            }

            // 1g-ракурс: карточка записи и экран «Ракурс» (S145, S146, T109lc; соответствие
            // голоса T108e): строка состояния показывает положение, «Ракурс ›» открывает экран
            // положений (девять кнопок или меньше, только положения с файлом, выбранное
            // подсвечено), выбор закрывает экран и запоминает ракурс, «нет» головой ведёт на
            // карточку, голос «ракурс сзади» ставит положение 5 (спина), «ракурс спереди» —
            // 1 (лицо), «Старт» открывает файл камеры 1, повторная карточка помнит выбор.
            // Карточки нет (не открылась от «связка пять») — шаг пропущен; нет фикстур
            // «ракурс сзади»/«ракурс спереди» — пропущены голос и «Старт» после него, ракурс
            // остаётся на выбранном с экрана положении
            if (window.preGame.CurrentScreen == PreGameScreen.Record)
            {
                string CardStatus() => ui.CardStatus();
                static string PositionButtonLabel(int position, CultureInfo labelInv) => position switch
                {
                    1 => "1 Спереди",
                    3 => "3 Справа",
                    5 => "5 Сзади",
                    7 => "7 Слева",
                    _ => position.ToString("0", labelInv),
                };

                window.shell.UpdateLayout();
                checks.Say("шаг=ракурс статус=" + CardStatus());
                checks.Assert(CardStatus().Contains("Ракурс 1"),
                    "строка состояния карточки показывает умолчание 1 «актёр лицом в камеру»",
                    "текст=" + CardStatus());

                // ряды карточки (S145): ступени скорости в ряду 1, «Старт» всегда в последней колонке
                var speedStepButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "1×");
                checks.Assert(speedStepButton != null && speedStepButton.Background is SolidColorBrush speedBrush
                        && speedBrush.Color == GameStyle.AccentColor,
                    "ступень «1×» ряда скорости подсвечена",
                    "кнопка=" + (speedStepButton == null ? "нет"
                        : speedStepButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                var cameraOpen = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Ракурс ›");
                checks.Assert(cameraOpen != null, "кнопка «Ракурс ›» найдена на карточке",
                    "screen=" + window.preGame.CurrentScreen);
                cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.shell.UpdateLayout();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera && window.preGame.HeaderText == "Ракурс",
                    "«Ракурс ›» открывает экран положений",
                    "screen=" + window.preGame.CurrentScreen + ", header=" + window.preGame.HeaderText);
                ui.AssertScreenFits("экран ракурса");
                checks.Assert(window.preGame.CameraButtonCount <= 9
                        && window.preGame.CameraButtonCount == window.preGame.CameraPositions.Count,
                    "на «Ракурсе» показаны только положения с файлом, девять или меньше",
                    "кнопок=" + window.preGame.CameraButtonCount.ToString(inv)
                    + ", положений=" + window.preGame.CameraPositions.Count.ToString(inv));
                var selectedCameraButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "1 Спереди");
                checks.Assert(selectedCameraButton != null && selectedCameraButton.Background is SolidColorBrush selectedBrush
                        && selectedBrush.Color == GameStyle.AccentColor,
                    "на «Ракурсе» выбранное положение подсвечено",
                    "кнопка=" + (selectedCameraButton == null ? "нет"
                        : selectedCameraButton.Background is SolidColorBrush sb ? sb.Color.ToString() : "не акцент"));

                // выбор закрывает экран и запоминает ракурс (S146): первое положение кроме
                // выбранного (с файлом); его нет — возврат по покачиванию
                var otherPosition = window.preGame.CameraPositions.FirstOrDefault(p => p != 1);
                var otherButton = otherPosition > 0
                    ? MainWindow.FindButtonByText(window.preGame.GestureRoot!, PositionButtonLabel(otherPosition, inv))
                    : null;
                if (otherButton != null)
                {
                    otherButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record
                            && window.viewCamera == "c" + otherPosition.ToString("00", inv)
                            && CardStatus().Contains("Ракурс " + otherPosition.ToString("0", inv)),
                        "выбор положения закрывает экран «Ракурс» и запоминает ракурс",
                        "screen=" + window.preGame.CurrentScreen + ", camera=" + window.viewCamera
                        + ", статус=" + CardStatus());

                    // «нет» головой с «Ракурса» ведёт на карточку записи (S146)
                    cameraOpen = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Ракурс ›");
                    cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera, "«Ракурс ›» снова открыла экран положений",
                        "screen=" + window.preGame.CurrentScreen);
                    window.OnGestureShake();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record,
                        "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + window.preGame.CurrentScreen);
                }
                else
                {
                    checks.Say("шаг=ракурс-выбор пропущен: доступно только одно положение");
                    window.OnGestureShake();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record,
                        "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + window.preGame.CurrentScreen);
                }

                var viewBackFixture = MainWindow.VoiceFixturePath("ракурс сзади");
                var viewFrontFixture = MainWindow.VoiceFixturePath("ракурс спереди");
                if (window.voice.ModelPresent && viewBackFixture != null && File.Exists(viewBackFixture)
                    && viewFrontFixture != null && File.Exists(viewFrontFixture))
                {
                    var viewBack = MainWindow.ReadWavPcm16(viewBackFixture);
                    window.voice.FeedFixture(viewBack, viewBack.Length);
                    var voicedBack = await MainWindow.WaitFor(() => CardStatus().Contains("Ракурс 5"), TimeSpan.FromSeconds(3));
                    checks.Assert(voicedBack, "«ракурс сзади» голосом ставит положение 5 (спина)", "текст=" + CardStatus());

                    var viewFront = MainWindow.ReadWavPcm16(viewFrontFixture);
                    window.voice.FeedFixture(viewFront, viewFront.Length);
                    var voicedFront = await MainWindow.WaitFor(() => CardStatus().Contains("Ракурс 1"), TimeSpan.FromSeconds(3));
                    checks.Assert(voicedFront, "«ракурс спереди» голосом ставит положение 1 (лицо)", "текст=" + CardStatus());

                    var viewStart = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
                    checks.Assert(viewStart != null, "кнопка «Старт» найдена для проверки ракурса",
                        "screen=" + window.preGame.CurrentScreen);
                    viewStart!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ui.HandlePreviewOffer("старт-ракурс"); // первый «Старт» запуска открывает предложение показа (S106, T109o2)
                    var viewOpened = await MainWindow.WaitFor(() => window.MediaOkForChecks && window.VideoOkForChecks, TimeSpan.FromSeconds(6));
                    checks.Assert(viewOpened && window.StageForChecks == Stage.Play, "«Старт» с карточки открывает игру после выбора ракурса",
                        "opened=" + viewOpened + ", stage=" + window.StageForChecks);
                    checks.Say("шаг=старт-ракурс camera=" + window.currentCamera
                        + " файл=" + Path.GetFileName(window.currentVideoFile ?? string.Empty)
                        + " подпись=" + ((TextBlock)window.game.CameraTextElement).Text);
                    checks.Assert(window.currentCamera == "c01", "открыта камера положения 1", "camera=" + (window.currentCamera ?? "нет"));
                    checks.Assert(((TextBlock)window.game.CameraTextElement).Text == "Ракурс 1",
                        "подпись ракурса на игровом экране — положение 1",
                        "текст=" + ((TextBlock)window.game.CameraTextElement).Text);
                    checks.Assert(window.currentVideoFile != null && window.currentVideoFile.Contains("c01"),
                        "открыт файл видео камеры 1", "файл=" + Path.GetFileName(window.currentVideoFile ?? "нет"));

                    window.BackToLibrary();
                    window.OpenRecord(window.OptsForChecks.Seq);
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && CardStatus().Contains("Ракурс 1"),
                        "повторная карточка записи помнит выбранное положение",
                        "screen=" + window.preGame.CurrentScreen + ", текст=" + CardStatus());

                    // «ракурс спереди» вернул ракурс к умолчанию 1 «актёр лицом в камеру» (T109b):
                    // дальнейшие шаги грузят файл камеры 1, как до выбора ракурса
                    checks.Assert(CardStatus().Contains("Ракурс 1"), "ракурс на положении по умолчанию после выбора голосом",
                        "текст=" + CardStatus());
                }
                else
                {
                    checks.Say("шаг=ракурс-голосом пропущен: нет модели или фикстуры");
                }
            }
            else
            {
                checks.Say("шаг=ракурс пропущен: нет карточки записи");
            }
        }
    }
}
