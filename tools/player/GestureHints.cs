// Подсказка жестов рамки экранов до трека: сборка текста по включённым способам
// и строки словаря. Вынесены из PreGameChrome.cs, задача T111f8e,
// правило о размерах файлов (specs/player/architecture.md, «Размеры и размещение»).

using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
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

        /// <summary>Слово про голос в конце строки подсказки (ux-login 7, бриф T112z-e3-a):
        /// на экранах рамки голос слушает (VoiceGate, S84: все экраны до игры, кроме главного
        /// меню и обучения), и строка подсказки его называет. Формулировки нет в словаре
        /// specs/player/labels.md: текст добавлен в код, строку словаря ведёт ведущий после
        /// слияния.</summary>
        internal const string GestureHintVoice = "Голос: назовите команду";

        /// <summary>Дописывает слово про голос в собранную строку (ux-login 7, T112z-e3-a).</summary>
        internal static string WithVoice(string hint, bool voice)
        {
            return voice ? hint + " · " + GestureHintVoice : hint;
        }

        /// <summary>Подсказка жестов для экрана по маске способов (S156, T156): единственная
        /// развилка контекста — главное меню (слов «и назад» нет — покачивание отвечает «нет»
        /// на вопрос «Это вы?», правка первого контура T110y2f), прочие экраны рамки — «нет
        /// и назад». Голос называется там, где он слушает (S84): не главное меню и не обучение.
        /// Селектор подсказок и проверки зовут её.</summary>
        internal static string HintTextFor(PreGameScreen screen, ConfirmMethods methods)
        {
            var voice = screen != PreGameScreen.Menu && screen != PreGameScreen.Tutorial;
            return WithVoice(GestureHint(screen == PreGameScreen.Menu, methods.Nod, methods.Shake), voice);
        }

        // Подсказка жестов в рамке с полосой (словарь specs/player/labels.md,
        // «Подсказка жестов в рамке с полосой», правка первого контура T110y1b): стоит в строке
        // подсказки на экранах с полосой, пока строку не заняло особое сообщение экрана;
        // на главном меню слов «и назад» нет, в меню паузы покачивание продолжает танец (S148).
        // Тексты собраны сборщиком GestureHint (S156, T156): база — одна строка про руку,
        // при всех включённых способах это прежние строки словаря. На экранах рамки и на
        // итоговой карточке голос слушает (S84, S151), и строка называет его (ux-login 7);
        // меню и пауза делят одну жестовую строку: в главном меню голоса нет, на паузе
        // голос слушает, и слово добавляет место подключения (PreGameChrome.Menu.MenuHintText,
        // T112z-e3-a-b); GestureHintPause остаётся чистой сборкой жестов.
        internal const string GestureHintArmOnly = "Рука: наведите на кнопку";
        internal static readonly string GestureHintBand = WithVoice(GestureHint(false, true, true), true);
        internal static readonly string GestureHintPause = GestureHint(true, true, true);
        internal static readonly string GestureHintFinal = WithVoice(GestureHint(false, true, false), true);

        /// <summary>Подсказка экрана «Мерки» (ux-profiles 2, бриф T112z-e3-a, S147): кнопок
        /// в поле нет, слова про кнопку и кивок не показываются, остаётся покачивание;
        /// голос на «Мерках» слушает (S84: исключены только меню, обучение и вход) — слово
        /// про голос по общему правилу (T112z-e3-c) в обеих ветках (довесок T112z-e3-c-b):
        /// покачивание выключено — строка из одного слова про голос.</summary>
        internal static string GestureHintShakeOnly(bool shake)
        {
            return shake ? WithVoice("Покачивание: нет и назад", true) : GestureHintVoice;
        }

        // Подсказка шага места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и
        // покачивание на шаге места ничего не делают (S121, S128), кнопок-целей для головы
        // нет — слова про голову вводят в заблуждение, остаётся только про руку.
        // (текст совпадает со сборкой при выключенных кивке и покачивании)

        // Подсказка жестов на итогах (словарь specs/player/labels.md, «Подсказка жестов
        // на итогах»): на итоговой карточке покачивание ничего не делает — слова про
        // покачивание не нужны (S151).

        /// <summary>Подсказка главного меню (словарь specs/player/labels.md): совпадает
        /// с подсказкой паузы, но по словарю это отдельная строка словаря.</summary>
        internal static readonly string GestureHintMenu = GestureHintPause;
    }
}
