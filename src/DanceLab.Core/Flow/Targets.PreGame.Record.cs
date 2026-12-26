// T111f5d2a2: семейство Record — имена целей нажатия до игры: запись, ракурсы, показ записи
// (specs/player/architecture.md, пункт T111f5d2a2; факты — knowledge/status/reports/
// facts-t111f5d2-raise.md, разделы 1 и 3). Правило имени: <Область>.<Кнопка>, первый сегмент
// с приставкой семейства (Record, Camera, View, Preview, Recommend). Цель с аргументом
// строится функцией: ключ строки для неё заканчивается двоеточием, аргумент непустой и без
// двоеточия — по образцу PauseCameraPrefix и PauseCamera в Targets.cs.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Globalization;

    /// <summary>Части класса Targets: семейство Record (запись, ракурсы, показ записи) —
    /// имена целей кнопок до игры (T111f5d2a2).</summary>
    public static partial class Targets
    {
        // --- простые цели: кнопки без аргумента ---

        /// <summary>«Танцевать» меню: к записям стиля (PreGameChrome.Menu.cs:45).</summary>
        public const string RecordDance = "Record.Dance";

        /// <summary>«Старт» карточки записи (PreGameChrome.Card.cs:258).</summary>
        public const string RecordStart = "Record.Start";

        /// <summary>«Ракурс ›» карточки записи (PreGameChrome.Card.cs:257).</summary>
        public const string RecordCamera = "Record.Camera";

        /// <summary>«Посмотреть» предложения показа (PreGameChrome.Card.cs:374).</summary>
        public const string PreviewWatch = "Preview.Watch";

        /// <summary>«Сразу танцевать» предложения показа (PreGameChrome.Card.cs:375).</summary>
        public const string PreviewDance = "Preview.Dance";

        /// <summary>«Танцевать» экрана «Показ закончен» (PreGameChrome.Card.cs:400).</summary>
        public const string PreviewDoneDance = "PreviewDone.Dance";

        /// <summary>«К трекам» экрана «Показ закончен» (PreGameChrome.Card.cs:401).</summary>
        public const string PreviewDoneLibrary = "PreviewDone.Library";

        // --- имена действий строк (T111f4h, specs/player/pregame-states.md,
        // «Записи и показ (старт попытки)»): имена действий больше не обязаны равняться
        // целям кнопок. Действие Record.Start строк «Старта» несёт существующая константа
        // RecordStart, действие Record.Dance строк попытки — существующая константа
        // RecordDance; строка меню «Танцевать» имя действия меняет (см. RecordOpenStyles).

        /// <summary>Действие строки «Старт» под условием предложения показа (T111f4h):
        /// открыть предложение показа вместо попытки.</summary>
        public const string RecordOfferPreview = "Record.OfferPreview";

        /// <summary>Действие «Посмотреть» предложения показа (T111f4h): войти в показ
        /// записи (Play.Preview).</summary>
        public const string RecordWatch = "Record.Watch";

        /// <summary>Действие строки меню «Танцевать»: вид звал Show(Styles)
        /// (PreGameChrome.Menu.cs:45). T111f4h: имя действия больше не равно цели кнопки
        /// RecordDance — имя «Record.Dance» отдано строкам попытки предложения показа
        /// и «Показ закончен».</summary>
        public const string RecordOpenStyles = "Record.OpenStyles";

        /// <summary>«Ракурсы ›» экрана «Ракурс» (PreGameChrome.Camera.cs:129).</summary>
        public const string CameraViews = "Camera.Views";

        /// <summary>«Основной ›» ряда второго ракурса (PreGameChrome.Camera.cs:130).</summary>
        public const string CameraMain = "Camera.Main";

        /// <summary>Back и Cancel на шагах «Ракурса» (T111f4c): из ряда второго ракурса —
        /// в основной ряд, из основного ряда — на карточку записи; тело действия различает
        /// цели по step.To.</summary>
        public const string CameraRowBack = "Camera.RowBack";

        /// <summary>Вкладка класса на «Записях» (базовый разбор): список записей класса,
        /// экран тот же (T111f5d2z1).</summary>
        public const string RecordClassBasic = "Record.ClassBasic";

        /// <summary>Вкладка класса на «Записях» (продвинутый разбор): экран тот же
        /// (T111f5d2z1).</summary>
        public const string RecordClassAdvanced = "Record.ClassAdvanced";

        /// <summary>Вкладка класса на «Записях» (полный список): экран тот же
        /// (T111f5d2z1).</summary>
        public const string RecordClassFull = "Record.ClassFull";

        /// <summary>«Второй ›» экрана «Ракурсы эталона» (PreGameChrome.Camera.cs):
        /// открывает ряд второго ракурса, ведёт на «Ракурс» (T111f5d2z1).</summary>
        public const string CameraSecondRow = "Camera.SecondRow";

        /// <summary>Действие строки ключа Camera:&lt;cNN&gt; на карточке записи: запомнить
        /// выбор положения (T111f11a, specs/player/commands-change.md).</summary>
        public const string RecordViewAngle = "Record.ViewAngle";

        /// <summary>Действие строки ключа PauseViewsCount:&lt;n&gt; на карточке записи
        /// (T111f11a, specs/player/commands-change.md).</summary>
        public const string RecordViewsCount = "Record.ViewsCount";

        // --- приставки ключей строк и строители: кнопки с аргументом ---

        /// <summary>Ключ строки карточки записи: Record.Open:&lt;seq&gt;.</summary>
        public const string RecordOpenPrefix = "Record.Open:";

        /// <summary>Ключ строки выбора исполнения: Record.Take:&lt;seq&gt;.</summary>
        public const string RecordTakePrefix = "Record.Take:";

        /// <summary>Ключ строки выбора положения: Camera.Pick:&lt;n&gt;.</summary>
        public const string CameraPickPrefix = "Camera.Pick:";

        /// <summary>Ключ строки положения второго ракурса: Camera.Second:&lt;n&gt;.</summary>
        public const string CameraSecondPrefix = "Camera.Second:";

        /// <summary>Ключ строки числа ракурсов: Views.Count:&lt;n&gt;.</summary>
        public const string ViewsCountPrefix = "Views.Count:";

        /// <summary>Ключ строки полосы стилей: Record.Genre:&lt;код&gt;.</summary>
        public const string RecordGenrePrefix = "Record.Genre:";

        /// <summary>Ключ строки карточки рекомендации: Recommend.Open:&lt;seq&gt;.</summary>
        public const string RecommendOpenPrefix = "Recommend.Open:";

        /// <summary>Ключ строки голосовой «связка N» на «Записях»: Record.OpenType:&lt;n&gt;
        /// (T111f11a, specs/player/commands-change.md).</summary>
        public const string RecordOpenTypePrefix = "Record.OpenType:";

        /// <summary>Полная цель карточки записи: Record.Open:&lt;seq&gt;; код непустой и без двоеточия.</summary>
        public static string RecordOpen(string seq)
        {
            ArgWithoutColon(seq);
            return RecordOpenPrefix + seq;
        }

        /// <summary>Полная цель выбора исполнения: Record.Take:&lt;seq&gt;; код непустой и без двоеточия.</summary>
        public static string RecordTake(string seq)
        {
            ArgWithoutColon(seq);
            return RecordTakePrefix + seq;
        }

        /// <summary>Полная цель карточки рекомендации: Recommend.Open:&lt;seq&gt;; код непустой и без двоеточия.</summary>
        public static string RecommendOpen(string seq)
        {
            ArgWithoutColon(seq);
            return RecommendOpenPrefix + seq;
        }

        /// <summary>Полная цель голосовой «связка N»: Record.OpenType:&lt;n&gt;, число
        /// инвариантной культурой (T111f11a, specs/player/commands-change.md).</summary>
        public static string RecordOpenType(int number)
        {
            return RecordOpenTypePrefix + number.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Полная цель полосы стилей: Record.Genre:&lt;код&gt;; код непустой и
        /// без двоеточия (T111f5d2z1).</summary>
        public static string RecordGenre(string code)
        {
            ArgWithoutColon(code);
            return RecordGenrePrefix + code;
        }

        /// <summary>Полная цель выбора положения: Camera.Pick:&lt;n&gt;, число инвариантной культурой.</summary>
        public static string CameraPick(int number)
        {
            return CameraPickPrefix + number.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Полная цель положения второго ракурса: Camera.Second:&lt;n&gt;, число инвариантной культурой.</summary>
        public static string CameraSecond(int number)
        {
            return CameraSecondPrefix + number.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Полная цель числа ракурсов: Views.Count:&lt;n&gt;, число инвариантной культурой.</summary>
        public static string ViewsCount(int count)
        {
            return ViewsCountPrefix + count.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Аргумент строителя цели: непустой и без двоеточия (T111f5d2a2, проверка
        /// тестом; ArgumentException).</summary>
        private static void ArgWithoutColon(string arg)
        {
            if (string.IsNullOrEmpty(arg))
            {
                throw new ArgumentException("Аргумент цели пуст");
            }

            if (arg.IndexOf(':') >= 0)
            {
                throw new ArgumentException("Аргумент цели содержит двоеточие: " + arg);
            }
        }
    }
}
