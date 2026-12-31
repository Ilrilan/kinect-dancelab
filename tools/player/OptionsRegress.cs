// Ключ --regress: регрессионный сценарий за один запуск окна. Вынесено из
// OptionsParser.Parse слово в слово (T111f7f-a, шаг дробления OptionsParser.Parse);
// o.ParseError + return o заменены на return false, а OptionsParser.Parse при false
// возвращает o — очерёдность ошибок ParseError та же.

namespace DanceLab.Player
{
    /// <summary>Ключ --regress (T23, S57; S66/T70; sound T91; T96; duel T107c; replay
    /// S126/T111c): Apply возвращает false и заполняет Options.ParseError при ошибке —
    /// консоль и код возврата 2 до открытия окна.</summary>
    internal static class OptionsRegress
    {
        /// <summary>Сценарий за один запуск окна (лог + скриншот в data/preview): для capture
        /// источник поз сама запись (--replay), сенсор не выключается.</summary>
        internal static bool Apply(string[] args, Options o)
        {
            // --regress media|ui|pregame|music|catalog|duo|capture|stress|e2e (T23, S57; S66/T70; sound T91; T96;
            // duel T107c; replay S126/T111c; T112y-a; T112z-b1): сценарий за один запуск окна (лог + скриншот в
            // data/preview); media — медиа-quirks MediaElement, ui — переключение оформлений по F4, pregame —
            // ступени PreGame/Play и запуск из карточки, music — музыка записи без видео, catalog — библиотека,
            // карточка связки и ряд исполнений, duo — вход вдвоём, переключатель игроков, solo-вход,
            // capture — протокол игры по записи сенсора; для capture источник поз сама запись (--replay),
            // сенсор не выключается (NoSensor остаётся как в ключах: --replay с --no-sensor уже запрещён парой);
            // stress — сегменты-стрессы открытий носителя (T112y-a); e2e — сквозной путь жестами и голосом (T112z-b1)
            var regress = OptionsParser.Opt(args, "--regress");
            if (regress == "media" || regress == "ui" || regress == "pregame" || regress == "music"
                || regress == "catalog" || regress == "duo" || regress == "capture" || regress == "stress"
                || regress == "e2e")
            {
                o.Regress = regress;
                if (regress == "capture" && o.Replay == null)
                {
                    // T111c: без --replay ключ capture даёт ошибку в консоль и код выхода 2,
                    // как неправильные ключи --replay (T111b)
                    o.ParseError = "--regress capture работает только вместе с --replay <skeleton.jsonl>";
                    return false;
                }
            }

            return true;
        }
    }
}
