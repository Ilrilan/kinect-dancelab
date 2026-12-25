// Startup/WindowVoiceRoute.cs — маршрут голосовых команд окна (T111f8in3): тела OnVoiceCommand(),
// LegacyVoiceCommand() и StepSpeedVoice() из MainWindow.Input.cs перенесены слово в слово;
// в окне остаются переходники одной строкой. Члены окна читаются через параметр window.
using System;
using DanceLab.Core.Flow;
using DanceLab.Voice;

namespace DanceLab.Player
{
    /// <summary>
    /// Маршрут голосовых команд окна (T111f8in3): команда текущего экрана через VoiceGate,
    /// временный маршрут действий вне таблицы, ступень скорости на карточке записи.
    /// </summary>
    internal static class WindowVoiceRoute
    {
        /// <summary>Голосовая команда вызывает то же действие, что и кнопка текущего экрана (S87): переходник к VoiceGate (T111f8in2).</summary>
        internal static void OnVoiceCommand(MainWindow window, VoiceCommand command)
            => window.voiceGate.OnVoiceCommand(command);


        /// <summary>Временный маршрут голосовых действий, ещё не перенесённых в таблицу
        /// (T111f3, T111f5c): голосовое «назад» остаётся здесь до решения владельца (заметка
        /// в спеке под T111f2b2), команды экранов до игры — до T111f4; команды ступени Play
        /// («продолжить», «сначала», «старт», «к трекам», «ракурс N», «два/один ракурс»,
        /// «дальше» и «назад» на экране положений) переводит VoiceInput по таблице
        /// PlayCommandOf (T111f3b2). «Нет» ушёл в таблицу как Cancel(Voice) (S155, T155).
        /// «Старт» на карточке записи ушёл в таблицу как Press цели Record:Start — решает
        /// VoiceInput (T111f4k3b). Строку ввода «voice» и проверку режима оформления
        /// делает источник (VoiceInput).
        /// Дальше — прежний OnVoiceCommand без первой строки, без проверки оформления и без
        /// случаев Yes, No и команд ступени Play: всё в том же порядке.</summary>
        internal static void LegacyVoiceCommand(MainWindow window, VoiceCommand command)
        {
            var records = window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.Records;
            var record = window.stage == Stage.PreGame && window.preGame.CurrentScreen == PreGameScreen.Record;
            var profile = window.stage == Stage.PreGame && ProfilesLibrary.IsProfileScreen(window.preGame.CurrentScreen);
            // листание голосом (T110x2, T110y3a): на листаемом экране до игры зовёт TurnPage;
            // на паузе при открытом экране положений листание ушла в таблицу (PageNext/PagePrev
            // ступени Play, T111f3b2); на «Ракурсах эталона» и в меню паузы, как и вне листаемых
            // экранов, игнорируется. Курсор и направленная рука не нужны: листание голосом
            // работает и с опущенной рукой.
            var pagedPreGame = window.stage == Stage.PreGame && window.preGame.HasPages;
            switch (command.Action)
            {
                case VoiceAction.Style when records:
                    window.preGame.SetGenre(command.GenreCode!); // стиль голосом открывает его записи (S143)
                    break;
                case VoiceAction.FilterBasic when records:
                    window.preGame.SetClass(false); // вкладка класса (T95, раздел 9)
                    break;
                case VoiceAction.FilterAdvanced when records:
                    window.preGame.SetClass(true);
                    break;
                case VoiceAction.FilterFull when records:
                    window.preGame.SetClass(false, true); // вкладка «Полные» (T98, раздел 12)
                    break;
                case VoiceAction.OpenType when records && command.TypeNumber != null:
                    var entry = window.preGame.RecordOfType(command.TypeNumber.Value);
                    if (entry != null)
                    {
                        window.OpenRecord(entry.Seq);
                    }

                    break;
                case VoiceAction.Profile when records:
                    window.OpenProfiles();
                    break;
                // случай VoiceAction.Start на карточке убран (T111f4k3b): «старт» голосом
                // идёт строкой Press цели Record:Start — переводит VoiceInput, решает таблица
                case VoiceAction.Back when record:
                    window.preGame.Show(PreGameScreen.Records); // «назад» голосом ведёт к записям стиля (S145)
                    break;
                case VoiceAction.SpeedDown when record: // скорость голосом только до запуска трека (S92, T93)
                    StepSpeedVoice(window, -1);
                    break;
                case VoiceAction.SpeedUp when record:
                    StepSpeedVoice(window, 1);
                    break;
                case VoiceAction.SpeedNormal when record:
                    window.debugPanel.SpeedSlider.Value = 1.0;
                    break;
                case VoiceAction.ViewAngle when command.TypeNumber != null && record: // ракурс голосом на карточке записи (S93, T108c); на паузе ракурс уходит в таблицу (T111f3b2)
                    window.VoiceViewAngle(command.TypeNumber.Value, onPause: false);
                    break;
                case VoiceAction.ViewsTwo when record: // «два ракурса» на карточке записи (S134, T109zc); на паузе — таблица (T111f3b2)
                    window.SetViewsCount(2);
                    break;
                case VoiceAction.ViewsOne when record: // «один ракурс» на карточке записи (S134, T109zc); на паузе — таблица (T111f3b2)
                    window.SetViewsCount(1);
                    break;
                case VoiceAction.Back when profile:
                    window.preGame.GoBack(); // «назад» голосом ведёт, куда ведёт «‹ Назад» шапки (S142, S147)
                    break;
                // случай VoiceAction.No убран (S155, T155): «нет» голосом идёт через таблицу
                // как Cancel(Voice) — тот же путь, что покачивание и кнопка «Нет» шапки
                // ветки команд ступени Play убраны (T111f3b2): «продолжить», «сначала», «старт»,
                // «к трекам», «ракурс N», «два/один ракурс» и листание экрана положений переводит
                // VoiceInput таблицей PlayCommandOf — путь решает таблица переходов
                // (голосовой «старт» карточки — так же строкой таблицы, T111f4k3b)
                case VoiceAction.PageNext when pagedPreGame:
                    window.preGame.TurnPage(1); // следующая страница листаемого экрана (T110x2, T110y3a)
                    break;
                case VoiceAction.PagePrev when pagedPreGame:
                    window.preGame.TurnPage(-1); // предыдущая страница; на первой TurnPage ничего не делает
                    break;
            }
        }


        /// <summary>Скорость голосом на карточке записи (S92, T93): одна ступень среди ступеней
        /// GameChrome.SpeedSteps — direction −1 «медленнее» (ближайшая меньшая, не выше 0.5 — на месте),
        /// +1 «быстрее» (ближайшая большая, не меньше 2 — на месте). Значение идёт через speedSlider,
        /// как от кнопок игрового экрана.</summary>
        internal static void StepSpeedVoice(MainWindow window, int direction)
        {
            const double tolerance = 0.01;
            var target = window.speedFactor;
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (direction < 0
                    && step < window.speedFactor - tolerance
                    && (target == window.speedFactor || step > target))
                {
                    target = step; // ближайшая меньшая ступень
                }

                if (direction > 0
                    && step > window.speedFactor + tolerance
                    && (target == window.speedFactor || step < target))
                {
                    target = step; // ближайшая большая ступень
                }
            }

            if (Math.Abs(target - window.speedFactor) > tolerance)
            {
                window.debugPanel.SpeedSlider.Value = target;
            }
        }
    }
}
