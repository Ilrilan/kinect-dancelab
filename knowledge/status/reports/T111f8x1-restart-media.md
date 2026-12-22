# T111f8x1: перезапуск носителей с нуля: блок из ядра рестарта в статическую функцию RestartMedia.FromZero, контракт IRestartOwner, контракт IPlaybackOwner в своём файле

## Ход работы

- 07:42 — копия af8 на HEAD 80e4096, рабочее дерево чистое. Начал: читаю исходники.
- 07:44 — прочитаны AttemptFeature.cs (блок mediaOk — строки 949-1030 RestartFromZeroCore),
  AttemptPlayback.cs (контракт IPlaybackOwner, строки 16-68), IAttemptHost.cs, тестовые
  прецеденты (AttemptPlaybackTests.cs: RecordingOwner приватно вложен, StubAttemptClock
  в AttemptBodyStubs.cs не запоминает вызовы). Определён лишний using в AttemptPlayback.cs:
  DanceLab.Capture — ни один тип файла из него не приходит (SessionJournal — PlayerTrial).
- 07:47 — базовые строки кода совпали с брифом: AttemptFeature.cs 878, AttemptPlayback.cs 235.
  Исходные блоки сохранены в .pm для сверки переноса.
- 07:50 — созданы IPlaybackOwner.cs, IRestartOwner.cs, RestartMedia.cs (тело собрано скриптом
  из сохранённого блока с таблицей замен — исключает ошибки перепечатки); AttemptFeature.cs:
  строка класса +IPlaybackOwner, IRestartOwner, блок заменён вызовом RestartMedia.FromZero,
  после блока IPlaybackOwner добавлены 17 строк явной реализации IRestartOwner;
  AttemptPlayback.cs: контракт удалён, using DanceLab.Capture удалён.
  Строки кода: AttemptFeature 878→837, AttemptPlayback 235→207, IPlaybackOwner 31,
  IRestartOwner 24, RestartMedia 70. Концы строк CRLF, UTF-8 без BOM. Запускаю сборку.
- 07:55 — сборка решения: ошибок 0, предупреждений 0.
- 07:57 — зонд MediaElement без окна: при LoadedBehavior=Play (умолчание) Stop/Play/Close
  бросают NotSupportedException («Носителем можно управлять, только если свойства
  LoadedBehavior или UnloadedBehavior имеют значение Manual»); при Manual (прецедент
  MediaFeatureTests) Stop/Play/Close/Position/Source работают без окна, Position
  сохраняется. Факты на носителях построены с Manual; зонд удалён.
- 08:00 — RestartMediaTests.cs (6 фактов, 150 строк кода): сборка 0/0, все тесты решения
  одним вызовом — не пройдено 0. Сверка переноса скриптом: блок 59 строк кода — 39 дословно,
  20 после замен, 0 несовпавших; контракт IPlaybackOwner 53/53 строк дословно; из фичи вне
  блока исчезла только строка класса. Отчёт завершён.

## Итог

Сделано (копия af8, HEAD 80e4096):

- `tools/player_trial/Attempt/IPlaybackOwner.cs` — новый файл: контракт IPlaybackOwner
  перенесён из AttemptPlayback.cs слово в слово (XML-комментарий и все 24 члена), шапка
  файла одна строка; из AttemptPlayback.cs контракт удалён, класс/конструктор/методы не
  менялись; удалён using DanceLab.Capture (не нужный: SessionJournal — PlayerTrial, ни один
  тип файла из Capture не приходит; других лишних using не осталось — System нужен классу
  из-за DateTime, остальные заняты).
- `tools/player_trial/Attempt/IRestartOwner.cs` — новый файл: контракт ровно 17 членов по
  брифу, XML-комментарий по образцу IPlaybackOwner.
- `tools/player_trial/Attempt/RestartMedia.cs` — новый файл: internal static class
  RestartMedia с одной функцией FromZero(IRestartOwner owner, MediaElement media,
  MediaElement media2, MediaElement speedMedia, bool stoppedAtZero); тело — прежний блок
  if (mediaOk)/else из RestartFromZeroCore слово в слово со всеми комментариями, замены
  строго по таблице (медиа-параметры media/media2/speedMedia/stoppedAtZero — без замен);
  порядок вычислений не менялся.
- `tools/player_trial/Features/AttemptFeature.cs` — строка класса
  `IAttemptActions, IPlaybackOwner, IRestartOwner`; блок в RestartFromZeroCore заменён
  одной строкой `RestartMedia.FromZero(this, media, media2, speedMedia, stoppedAtZero); //
  перезапуск носителей с нуля (T111f8x1)`; после блока IPlaybackOwner добавлена явная
  реализация IRestartOwner (17 строк через существующие закрытые пересылки, комментарий-
  заголовок в том же стиле); остальное в файле не менялось. Шаг автомата не тронут.
- `tests/DanceLab.View.Tests/RestartMediaTests.cs` — новый файл, 6 фактов: (1) без носителя,
  игра; (2) без носителя, отладка; (3) без носителя, музыки нет — обязательные три, в каждом
  FallbackClock перезапущен ровно один раз, RestartDiag не зовётся, записей RestartClock* и
  SpeedSound* нет; (4) видео, оба вида: носитель на нуле и рестарт на ходу — оба на нуле;
  (5) музыка на ходу с открытым вторым носителем звука: закрытие/переоткрытие, источник тот
  же, диагностика «музыка-закрыта»+«второй-закрыт», окно защиты часов, pending-источник;
  (6) на нуле без видео: RestartClockGuardUtc = MinValue. Носители — настоящие MediaElement
  с LoadedBehavior=Manual.

Сверка переноса (скрипт .pm/verify_transfer.cjs): строк кода блока 59 — совпали дословно
39, совпали после таблицы замен 20, не совпавших 0; строки контракта IPlaybackOwner
совпали с прежними дословно 53/53 (включая XML-комментарий); из фичи вне перенесённого
блока исчезла только строка класса (0 неожиданно исчезнувших).

Файл — строки кода (без комментариев и пустых строк):

| файл | было | стало |
|---|---|---|
| AttemptFeature.cs | 878 | 837 |
| AttemptPlayback.cs | 235 | 207 |
| IPlaybackOwner.cs | — | 31 |
| IRestartOwner.cs | — | 24 |
| RestartMedia.cs | — | 70 |
| RestartMediaTests.cs | — | 150 |

Проверки: сборка решения в копии — ошибок 0, предупреждений 0; все тесты решения одним
вызовом — не пройдено 0: Core 581 всего (579 пройдено, 2 пропущено — SKIP-фактуры
владельца), View 754 (было 748 + 6 новых), Capture 57, Voice 10 (1 пропущен). Концы строк
всех новых и изменённых файлов — CRLF, UTF-8 без BOM, файл заканчивается переводом строки.

Не подтвердил / отклонения от ожиданий брифа (числа):

- «AttemptFeature.cs станет примерно на 50 меньше»: факт −41 (878→837). Блок — 59 строк
  кода (бриф оценивал ~50), убрано 58 кодовых строк (58 строк блока → 1 вызов), добавлено
  17 строк явной реализации IRestartOwner.
- «AttemptPlayback.cs станет около 211»: факт 207 — кроме 24 членов ушли строка объявления
  интерфейса, две скобки и using DanceLab.Capture.
- «IPlaybackOwner.cs около 24»: факт 31; «IRestartOwner.cs около 17»: факт 24 — члены
  соответствуют (24 и 17), остальное — using/namespace/скобки.
- «на один уровень отступа меньше» для тела FromZero: глубина namespace→класс→метод в
  AttemptFeature.cs и RestartMedia.cs одинакова, тело перенесено с прежним отступом
  операторов (12 пробелов), чтобы строки остались слово в слово.
- Фактов на носителях 3 вместо перечисленных в брифе отдельных путей: остановка на нуле и
  рестарт на ходу объединены в факт 4 (лимит 150 строк кода), музыка и второй носитель
  звука — в факт 5. Все вызовы, перечисленные в брифе (остановка, позиция, закрытие,
  Source, пуск, SpeedSoundOpened, SpeedSoundPendingSource, RestartDiag), покрыты и без
  окна не бросают (зонд: без Manual бросали NotSupportedException, текст выше).

## Итог

(не заполнен)
