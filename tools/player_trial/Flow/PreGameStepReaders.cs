// Шаг экрана до игры (specs/player/trial-pregame-states.md, «Механизм» п.1): линза читает шаг
// у реестра читателей — читателя экрана регистрирует его семейство в своём файле окна
// (MainWindow.Flow.<семейство>.cs), читатель берёт шаг из данных фичи или вида, которые уже
// есть. Экран без читателя даёт пустой шаг. Ошибка читателя видна при первой команде:
// шаг не из PreGameSteps экрана — InvalidOperationException, а не тихий переход на строку
// экрана. Читатели шага пользуются только объявленными поверхностями фич и вида.

namespace PlayerTrial
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;

    /// <summary>Реестр «экран → читатель шага» (T111f4b).</summary>
    internal sealed class PreGameStepReaders
    {
        private readonly Dictionary<PreGameScreen, Func<string>> readers =
            new Dictionary<PreGameScreen, Func<string>>();

        /// <summary>Регистрация читателя шага экрана: у экрана нет шагов — ArgumentException,
        /// повторная регистрация — InvalidOperationException с именем экрана.</summary>
        public void Register(PreGameScreen screen, Func<string> reader)
        {
            if (PreGameSteps.Of(screen).Count == 0)
            {
                throw new ArgumentException("у экрана нет шагов: " + screen, nameof(screen));
            }

            if (readers.ContainsKey(screen))
            {
                throw new InvalidOperationException("читатель шага уже зарегистрирован: " + screen);
            }

            readers.Add(screen, reader ?? throw new ArgumentNullException(nameof(reader)));
        }

        /// <summary>Шаг экрана для линзы: читателя нет — пустая строка (экран без шага);
        /// читатель вернул шаг, которого нет у экрана (PreGameSteps.Has ложь), —
        /// InvalidOperationException с именами экрана и шага.</summary>
        public string Read(PreGameScreen screen)
        {
            if (!readers.TryGetValue(screen, out var reader))
            {
                return string.Empty;
            }

            var step = reader();
            if (!PreGameSteps.Has(screen, step))
            {
                throw new InvalidOperationException("читатель вернул шаг не из экрана: " + screen + ", " + step);
            }

            return step;
        }

        /// <summary>Экраны, у которых есть читатель.</summary>
        public IReadOnlyCollection<PreGameScreen> Screens => readers.Keys;
    }
}
