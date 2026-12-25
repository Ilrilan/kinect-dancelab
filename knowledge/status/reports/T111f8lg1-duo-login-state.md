# T111f8lg1: вынос состояния входа вдвоём и его показ в DuoLoginStateView

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/lg1-duo
Статус: готово, проверка зелёная

## Сделано

- Новый тип `internal sealed class DuoLoginStateView` в `tools/player_trial/DuoLoginStateView.cs`
  (197 строк кода): конструктор хранит `PreGameChrome chrome`, тела перенесены слово в слово,
  обращения к членам класса через `chrome.`; поля группы со своими док-комментариями.
- `PreGameChrome.Login.cs`: 659 строк кода до задачи, 496 после (норма части 200 не достигнута,
  бриф ожидал 490-510; следующие группы выносят следующие шаги части).
- Ленивый экземпляр: `private DuoLoginStateView? duoLoginViewField;` и
  `internal DuoLoginStateView duoLoginView => duoLoginViewField ??= new DuoLoginStateView(this);`
  на месте прежних полей группы.
- Таблица «член: уехал или переходник»:
  - SetLoginDuo, SetRitualSceneDuo, SetRitualDuo, SetDuoJoinOffer: переходники public, тела в типе public;
  - UpdateLoginDuo: переходник private, в типе internal;
  - BuildDuoSideRow: переходник private, в типе internal static (модификатор static снят у переходника:
    он же передаётся делегатом в `new LoginDuoPanelView(loginState, BuildDuoSideRow, MakeDuoBar)` в
    PreGameChrome.cs:609, строка не менялась);
  - MakeDuoBar: переходник private, в типе internal static (static снят по той же причине);
  - SetDuoSilhouette, RebuildDuoExtraRow: уехали private в тип, без переходников (читателей вне группы нет);
  - MakeCommandButton, UpdateLogin, UpdateLoginState: остались в классе, открыты internal
    (тип зовёт chrome.MakeCommandButton, chrome.UpdateLogin, chrome.UpdateLoginState);
  - вложенный public enum DuoSlotButtons остался в классе.
- Поля: duoLoginOn, duoHeading, duoNote, duoLeftLineText, duoRightLineText, duoLeftProgress01,
  duoRightProgress01, duoLeftButtons, duoRightButtons, duoPlayVisible, duoJoinOffer уехали в тип;
  loginDuoConfirmOffer остался в классе. Свойства типа LoginOn (бывшее duoLoginOn) и
  JoinOffer (бывшее duoJoinOffer), только для чтения. Таблица «поле: уехал, кто читает вне группы»:
  - duoLoginOn: читают вне группы LoginDuoPlayButton, LoginDuoLeftSoloButton, LoginDuoMode,
    LoginDuoConfirmOffer, SetDuoConfirmOffer, диспетчер UpdateLogin, LoginDuoSceneFrameBounds
: все заменены на duoLoginView.LoginOn;
  - duoJoinOffer: читает RebuildLoginButtons (ключ ряда и «Войти вдвоём»): заменено на duoLoginView.JoinOffer;
  - остальные девять полей вне группы не читаются (свойств не требуется, подтверждено сборкой).
- Открыты internal точечными заменами одной строки с пометкой `// internal: DuoLoginStateView (T111f8lg1)`,
  всего 27: в PreGameChrome.Login.cs: loginHeading, loginNote, loginProgress, loginButtons, duoLeftLine,
  duoRightLine, leaderCount, leaderCaption, UpdateLogin, UpdateLoginState, MakeCommandButton (11);
  в PreGameChrome.cs: loginDigit, loginDigitCaption, loginDuoSceneFrame, loginLeaderPanel, loginUserPanel,
  loginDuoLeft, loginDuoCenter, loginDuoRight, loginDuoPanel, duoLeftBar, duoRightBar, duoPlayButton,
  duoLeftSoloButton, duoRightSoloButton, duoLeftExtra, duoRightExtra (16). CurrentScreen уже public: не тронут.
  leaderCount и leaderCaption не были в списке частного брифа: найдены ошибками сборки (их пишет
  SetRitualSceneDuo и читает UpdateLoginDuo; состояние остаётся общим с одиночным входом).
- Читатели уехавших полей заменены только на duoLoginView.LoginOn / duoLoginView.JoinOffer, иных правок
  в методах диспетчера, вопроса, RebuildLoginButtons нет. Сброса в PreGameChrome.Navigation.cs нет
  (grep уехавших полей вне PreGameChrome.Login.cs: 0 вхождений).
- Рефлексия: grep GetField по duoLoginOn/duoJoinOffer/duoHeading/duoPlayVisible: 0 вхождений,
  чужие тестовые файлы не правились.
- Тест `tests/DanceLab.View.Tests/DuoLoginStateViewTests.cs`, 97 строк кода, 4 факта (STA через StaRunner,
  экран строится как в LoginDuoAnswerTests): включение ставит LoginDuoMode и открывает панель мест;
  повторный вызов с тем же значением ничего не меняет; SetRitualDuo пишет строки «Слева»/«Справа»;
  выключение очищает строки мест и снимает режим.
- Числа тестов: до правок по копиям ведущего: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск): 
  совпали с ожидаемыми и после. View: после 2452; точное до-число этой ветки не снято (git не читался
  по запрету), последний полный чужой прогон pr5 показывал 2451. В файле ровно 4 новых факта.
- Проверка `bash /c/work/dancelab/.pm/copy_check.sh lg1-duo lg1`: build exit 0, ошибок 0, предупреждений 0,
  test exit 0, четыре строки Passed! (View 2452, Core 1085, Capture 93, Voice 22).
- Самопроверка отступов: PreGameChrome.Login.cs «pairs 214, same 1, wsonly 0», PreGameChrome.cs
  «pairs 16, same 0, wsonly 0»: wsonly 0 у обеих изменённых частей.
- dead_fwd2: «classes 420; unused forwarders 2»: обе строки чужие (PreGameChrome.Card.cs: MakeStars,
  FormatDuration, другая задача), своих unused-строк сканер не назвал; мёртвых членов после выноса
  в моих файлах нет.

## Неверно или неточно

- Первая копия проверки была красной: три ошибки сборки: пропущенный читатель duoLoginOn в
  LoginDuoSceneFrameBounds (в списке брифа был, я его не заменил) и два вызова статических методов типа
  через экземпляр в переходниках BuildDuoSideRow/MakeDuoBar (CS0176). Исправлено тремя точечными правками,
  перепроверка зелёная.
- Бюджет вызовов превышен: 79 вызовов инструментов против 75 в частном брифе: диагностика красной сборки
  и повторная проверка после исправлений.
- «Число тестов вида выросло ровно на число новых фактов» подтверждено не полностью: до-число ветки
  неизвестно без чтения git (запрещено брифом), сравнение велось с чужими прогонами (2444/2449/2451);
  после: 2452 при ровно 4 фактах в новом файле.
- Переходники BuildDuoSideRow и MakeDuoBar перестали быть static: их зовут и как делегаты (место прежнее,
  без правок чужой строки), и через статические методы типа; имена, параметры и доступность прежние.

## Пропущено

- Норма части «не больше 200 строк кода» не достигнута: 496 строк после выноса; бриф предписывал записать
  фактическое число и продолжать следующими шагами части, отдельная разметка не потребовалась
  (DuoLoginStateView уложился в 197, DuoLoginPanels не создавался).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка lg1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2452 (2448 и 4 новых факта), отказов 0.
- `DuoLoginStateView.cs` прочитан целиком и сверен со старыми телами (старый файл читался в этой сессии): девять методов перенесены слово в слово, обращения через `chrome.`, имя вложенного перечисления записано полностью. Читатели уехавших полей в остальных методах класса заменены на `duoLoginView.LoginOn` и `duoLoginView.JoinOffer`.
- Сверка строк (split_norm.cjs): 33 строки старого файла, которых нет в новых, это заменённые читатели, строки с открытой доступностью, заголовки методов, ставших переходниками, и уехавшие поля. Сверка отступов (pairs_norm.cjs) по трём файлам: 0 пар, изменившихся только пробелами; в `PreGameChrome.cs` правки только сменой модификатора в 16 строках.
- Размеры: часть входа 659 -> 496 (ожидание 490-510, в коридоре; норму дают следующие шаги), `DuoLoginStateView.cs` 197 (в норме, у границы), тест 97 строк кода.
- Отступления исполнителя приняты: переходники `BuildDuoSideRow` и `MakeDuoBar` перестали быть статическими (зовут статические методы типа), вызов делегатом в `PreGameChrome.cs` не менялся; открыты `leaderCount` и `leaderCaption` (их не было в списке брифа). Первая сборка была красной по трём ошибкам (пропущенный читатель и два вызова статических методов через экземпляр), исправлены тем же исполнителем до отчёта.
- Число тестов до правок исполнитель не снял (запрет читать git); база копии 2448 сходится с числом по атрибутам (2368 фактов и 80 строк проверок с данными).
- Расход: один исполнитель, 80 вызовов (бюджет 75), около 2,55 миллиона токенов.
