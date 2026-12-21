// Подсказка жестов рамки экранов до трека: сборка текста по включённым способам
// и строки словаря. Вынесены из PreGameChrome.cs, задача T111f8e,
// правило о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    internal static class GestureHints
    {
        /// <summary>Сборка подсказки жестов по включённым способам (S156, T156): рука — всегда;
        /// «Кивок: да» — только при включённом кивке, «Покачивание: нет [и назад]» — только при
        /// включённом покачивании; оба выключены — одна строка про руку. pause — экраны, где
        /// покачивание отвечает только «нет» (главное меню, пауза), прочие экраны рамки —
        /// «нет и назад». Единственный сборщик текста: его же зовут селектор подсказок
        /// и проверки. Новые способы (вторая рука, нога, удержание) в подсказках не называются,
        /// как теперь.</summary>
        internal static string GestureHint(bool pause, bool nod, bool shake)
        {
            var hint = "Рука: наведите на кнопку"; // база словаря — тоже GestureHintArmOnly (ниже)
            if (nod)
            {
                hint += " · Кивок: да";
            }

            if (shake)
            {
                hint += pause ? " · Покачивание: нет" : " · Покачивание: нет и назад";
            }

            return hint;
        }

        /// <summary>Подсказка жестов для экрана по маске способов (S156, T156): единственная
        /// развилка контекста — главное меню (слов «и назад» нет — покачивание отвечает «нет»
        /// на вопрос «Это вы?», правка первого контура T110y2f), прочие экраны рамки — «нет
        /// и назад». Селектор подсказок и проверки зовут её.</summary>
        internal static string HintTextFor(PreGameScreen screen, ConfirmMethods methods)
        {
            return GestureHint(screen == PreGameScreen.Menu, methods.Nod, methods.Shake);
        }

        // Подсказка жестов в рамке с полосой (словарь specs/player/trial-labels.md,
        // «Подсказка жестов в рамке с полосой», правка первого контура T110y1b): стоит в строке
        // подсказки на экранах с полосой, пока строку не заняло особое сообщение экрана;
        // на главном меню слов «и назад» нет, в меню паузы покачивание продолжает танец (S148).
        // Тексты собраны сборщиком GestureHint (S156, T156): база — одна строка про руку,
        // при всех включённых способах это прежние строки словаря.
        internal const string GestureHintArmOnly = "Рука: наведите на кнопку";
        internal static readonly string GestureHintBand = GestureHint(false, true, true);
        internal static readonly string GestureHintPause = GestureHint(true, true, true);
        internal static readonly string GestureHintFinal = GestureHint(false, true, false);

        // Подсказка шага места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и
        // покачивание на шаге места ничего не делают (S121, S128), кнопок-целей для головы
        // нет — слова про голову вводят в заблуждение, остаётся только про руку.
        // (текст совпадает со сборкой при выключенных кивке и покачивании)

        // Подсказка жестов на итогах (словарь specs/player/trial-labels.md, «Подсказка жестов
        // на итогах»): на итоговой карточке покачивание ничего не делает — слова про
        // покачивание не нужны (S151).

        /// <summary>Подсказка главного меню (словарь specs/player/trial-labels.md): совпадает
        /// с подсказкой паузы, но по словарю это отдельная строка словаря.</summary>
        internal static readonly string GestureHintMenu = GestureHintPause;
    }
}
