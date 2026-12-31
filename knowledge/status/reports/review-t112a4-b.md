# Ревью T112a4-b (первый контур): сужение IRecordCardHost по потребителям

Вердикт: блокирующего нет.

Код читал в копии C:/work/dancelab-wt/t112a4b (HEAD 531c526b, база ae3a48eb); пути ниже от корня копии. Незакоммиченных правок нет: `git status -sb` выдал только строку ветки, `git diff HEAD --stat` пуст. Сборку и тесты не запускал (их делает критик), счётчик строк запускал командой из вопроса 4.

## Стоит поправить

1. Приведения в теле конструктора RecordCardFeature. tools/player/Features/RecordCardFeature.cs:88 `loader = new RecordCardLoader((IRecordCardLoaderHost)host, game, attempt, media, views, TitleEntry);`, :89 `start = new RecordCardStart((IRecordCardStartHost)host, preGame, attempt, history, login, LoadRecord);`, :90 `speed = new RecordCardSpeed((IRecordCardSpeedHost)host, preGame, game, attempt, media);`, а параметр конструктора объявлен как `IRecordCardFeatureHost host` (:75). Класс, реализующий только IRecordCardFeatureHost, соберётся и упадёт с InvalidCastException в конструкторе: требование «хост реализует все четыре поверхности» переехало с компилятора на время выполнения. Это единственное изменение диффа внутри тела метода. Класс тот же, что замечание 1 первого контура T112a4-c (specs/player/arch-critic-t109-change.md:238; решение ведущего там: отдельный параметр конструктора, довесок T112a4-c2). Отчёт исполнителя это видит (T112a4-b.md:44) и считает приведение безопасным: все три сборки дают реализацию объединения (окно MainWindow.Card.cs:21, StubHost tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs:35, SplitHost tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs:23). Сейчас это так. Решение за ведущим: сделать так же, как в T112a4-c2, или записать в спеку допустимость приведений между поверхностями карточки.

2. Устаревшие комментарии в шапках потребителей называют прежнюю поверхность. tools/player/Features/RecordCardFeature.cs:5 `// IRecordCardHost на время переноса; ...`, :11 `// (IRecordCardView, IRecordCardGameView, IRecordCardActions, IRecordCardHost,`, :47 `/// с ней через поверхности IRecordCardHost и IRecordCardView / IRecordCardGameView.</summary>`; tools/player/Features/RecordCardSpeed.cs:7 `// через поверхность IRecordCardHost, ...`. Классы теперь принимают IRecordCardFeatureHost (:50, :75) и IRecordCardSpeedHost (:45, :55). Отчёт (T112a4-b.md:45) говорит, что комментарии не правились, потому что «бриф меняет только типы»; бриф первого контура перечисляет эти файлы как «только типы и комментарии», правка была в области. Заголовки RecordCardStart.cs, RecordCardHostBridge.cs и RecordCardLoader.cs старое имя не упоминают (grep `IRecordCardHost\b`: 0 попаданий).

3. tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs вышел за предел 200 строк кода: `node C:/work/dancelab/.pm/locfile.cjs` дал 209 (в отчёте было 185). Прирост 24 строки: пересылки SplitHost к общим членам. Отчёт в таблице размеров (T112a4-b.md:62) приводит 209 и предела не отмечает, хотя для MainWindow.Card.cs отмечает (:58). Применим ли предел к заглушкам тестов, решать ведущему; если да, файл надо резать. Остальные тронутые файлы в пределах, наибольший MainWindow.Card.cs 135.

4. Мёртвые поля заглушки RecordCardSpeedTests после сужения. tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs:113 `public readonly TextBlock StatusBlock = new TextBlock();`, :115 `public List<RecordEntry> CatalogValue = new List<RecordEntry>();`, :116 `public string CardSeqValue = "";`. Они стояли за членами Status, Catalog, CardSeq, которых в IRecordCardSpeedHost нет, и в RecordCardSpeedTests.cs не читаются (grep `StatusBlock|CatalogValue|CardSeqValue` по файлу: 0 строк). Комментарий заглушки (:109-110) «состояние, которое читает и пишет смена скорости» для них уже неверен. Отчёт убранным называет только MediaGenerationValue (T112a4-b.md:28). Мелочь, прочие файлы частичного класса теста на чтение этих полей не проверял.

## Подтверждено

1. Состав диффа. 15 файлов, 465 добавлений, 286 удалений (`git diff --numstat ae3a48eb HEAD`).

| Файл | + | − |
|---|---|---|
| tools/player/Features/IRecordCardFeatureHost.cs | 34 | 0 |
| tools/player/Features/IRecordCardLoaderHost.cs | 54 | 0 |
| tools/player/Features/IRecordCardSpeedHost.cs | 32 | 0 |
| tools/player/Features/IRecordCardStartHost.cs | 29 | 0 |
| tools/player/Features/IRecordCardHost.cs | 7 | 92 |
| tools/player/Features/RecordCardFeature.cs | 9 | 9 |
| tools/player/Features/RecordCardHostBridge.cs | 3 | 3 |
| tools/player/Features/RecordCardLoader.cs | 1 | 1 |
| tools/player/Features/RecordCardSpeed.cs | 5 | 5 |
| tools/player/Features/RecordCardStart.cs | 5 | 5 |
| tools/player/MainWindow.Card.cs | 69 | 43 |
| tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs | 13 | 46 |
| tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs | 67 | 41 |
| tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs | 67 | 41 |
| knowledge/status/reports/T112a4-b.md | 70 | 0 |

Все 14 ожидаемых файлов на месте, недостающих нет. Лишний против списка один: RecordCardLoader.cs (тип параметра конструктора, :27; см. вопрос 3 и заметку 1).

2. Контракт (К6). IRecordCardFeatureHost 14 членов (IRecordCardFeatureHost.cs:15-32), IRecordCardLoaderHost 28 (IRecordCardLoaderHost.cs:18-52), IRecordCardSpeedHost 11 (IRecordCardSpeedHost.cs:14-30), IRecordCardStartHost 13 (IRecordCardStartHost.cs:15-27). Разных имён 42, все 42 имени базы на месте, ни одного нового. IRecordCardHost.cs:10-12: `internal interface IRecordCardHost : IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardSpeedHost, IRecordCardStartHost` с пустым телом, собственных членов нет. Тип каждого члена тот же, что в `git show ae3a48eb:tools/player/Features/IRecordCardHost.cs` (Status записан коротко, `using System.Windows.Controls` на месте). Доступ тот же, кроме снятых установщиков: Catalog (база :50 `{ get; set; }`, теперь IRecordCardFeatureHost.cs:18 `{ get; }`, установщика нет ни в одной поверхности); Opts (база :49; `{ get; }` в Loader :21, установщик остался в Start :16); CardSeq (база :51; `{ get; }` в Start :15); SpeedFactor (база :52; `{ get; }` в Feature :20); MusicEnded (база :64; `{ get; }` в Speed :16); MediaOk и Media2Ok (база :77 и :79; `{ get; }` в Feature :26-27, Speed :19-20, Start :18 и :21). MediaGeneration имеет установщик в двух поверхностях (Feature :22, Loader :32).

Установщики: 21 объявление на 20 имён (в базе было 21 имя, потерял установщик только Catalog), у каждого писатель.

| Поверхность, свойство (file:line) | Писатель |
|---|---|
| Feature: CardSeq (IRecordCardFeatureHost.cs:19) | RecordCardFeature.cs:154 `cardSeq = seq;` |
| Feature: MediaGeneration (:22) | RecordCardFeature.cs:191 `mediaGeneration++;` |
| Loader: SecondViewCorrections (IRecordCardLoaderHost.cs:23) | RecordCardLoader.cs:54 |
| Loader: CurrentVideoFile2 (:24) | RecordCardLoader.cs:53 |
| Loader: CurrentVideoFile (:25) | RecordCardLoader.cs:144 |
| Loader: ReferenceGroundShift (:26) | RecordCardLoader.cs:95 |
| Loader: Track (:27) | RecordCardLoader.cs:63, :82 |
| Loader: CamTracks (:28) | RecordCardLoader.cs:65, :112 |
| Loader: Follower (:29) | RecordCardLoader.cs:66, :113 |
| Loader: CurrentMusicFile (:30) | RecordCardLoader.cs:61, :189 |
| Loader: MusicEnded (:31) | RecordCardLoader.cs:60 |
| Loader: MediaGeneration (:32) | RecordCardLoader.cs:62 `mediaGeneration++;` |
| Loader: LastVideoSeconds (:33) | RecordCardLoader.cs:68 |
| Loader: MediaOk (:43) | RecordCardLoader.cs:58 |
| Loader: VideoOk (:44) | RecordCardLoader.cs:59, :143, :151 |
| Loader: Media2Ok (:45) | RecordCardLoader.cs:52 |
| Loader: CurrentCamera (:46) | RecordCardLoader.cs:152 |
| Speed: SpeedFactor (IRecordCardSpeedHost.cs:14) | RecordCardSpeed.cs:100 `speedFactor = v;` |
| Speed: RestartClockGuardUtc (:21) | RecordCardSpeed.cs:120 |
| Start: Opts (IRecordCardStartHost.cs:16) | RecordCardStart.cs:75 `opts = opts.WithSeq(cardSeq);` |
| Start: PreviewOfferShownSeq (:17) | RecordCardStart.cs:86 `previewOfferShownSeq = opts.Seq;` |

Записи загрузчика идут через линзы моста (tools/player/Features/RecordCardHostBridge.cs:41-48, :49, :50, :51, :58-61). Установщика без писателя нет. Свойства, которое потребитель пишет без установщика, нет: все оставшиеся установщики линз (RecordCardFeature.cs:109, :112; RecordCardHostBridge.cs:41-48, :49, :50, :51, :58-61; RecordCardSpeed.cs:66, :74; RecordCardStart.cs:46, :47) стоят у членов с установщиком в своей поверхности. Присваиваний линзам, потерявшим установщик, в пяти файлах потребителей нет (grep по 22 именам линз с `=`, `+=`, `++`).

3. Потребители. Поле и параметр: RecordCardFeature.cs:50 и :75 (IRecordCardFeatureHost), RecordCardHostBridge.cs:19 и :24 (IRecordCardLoaderHost), RecordCardSpeed.cs:45 и :55 (IRecordCardSpeedHost), RecordCardStart.cs:23 и :34 (IRecordCardStartHost). RecordCardLoader.cs поля не держит, изменился тип параметра конструктора (:27), уходит в базу. Изменения в этих пяти файлах вне строк типов и комментариев, все: RecordCardFeature.cs:88-90 приведения в конструкторе (замечание 1); :106, :110, :117, :118 сняты установщики линз catalog, speedFactor, mediaOk, media2Ok; RecordCardHostBridge.cs:39 снят установщик линзы opts; RecordCardSpeed.cs:68, :72, :73 сняты установщики линз musicEnded, mediaOk, media2Ok; RecordCardStart.cs:45, :48, :51 сняты установщики линз cardSeq, mediaOk, media2Ok. Других изменений тел нет. Имена линз моста не менялись: RecordCardHostBridge.cs:38-63, те же 26 имён, что в базе. RecordCardLoader.cs менялся не в комментарии: одна строка типа параметра. Против ожидания вопроса 3, но по контракту: загрузчик назван потребителем поверхности (спека :130), отчёт это говорит (T112a4-b.md:24).

Других потребителей и реализаций старого имени нет: grep `IRecordCardHost\b` по tools/player и tests даёт окно (MainWindow.Card.cs:21), две заглушки на объединении, одно приведение в тесте (tests/DanceLab.View.Tests/RecordCardLoaderSecondSceneTests.cs:113, файл не менялся) и комментарии. Новые имена употреблены только в пяти интерфейсах, потребителях, окне и трёх заглушках.

4. Окно. tools/player/MainWindow.Card.cs:21 `internal sealed partial class MainWindow : IRecordCardHost`: реализует объединение, строка не менялась. Явные реализации на :44-113, их 66 (14 + 28 + 11 + 13), каждая названа по интерфейсу, объявившему член. Тел 42, текст каждого совпадает с удалёнными строками диффа; пересылок одной строкой вида `((IRecordCardFeatureHost)this).X` 24. Держатель тела у пишущей поверхности: Opts у Start (:51, пересылка от Loader :52), SpeedFactor у Speed (:56, от Feature :57), MediaOk, VideoOk, Media2Ok у Loader (:90, :94, :95), MediaGeneration у Feature (:73, Loader :74 пересылает get и set). Новых публичных членов нет: добавленные строки, кроме трёх строк комментария, все явные реализации. Строк кода 135 (`locfile.cjs`, первое число), предел 200 соблюдён.

5. Тесты (К8). tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs:111 `private sealed class StubHost : IRecordCardSpeedHost`; 11 членов на :130-138 и :144-145 (SpeedFactor и RestartClockGuardUtc с установщиками, ShowSpeed публичным методом, как и до правки); собственные поля :113-128: StatusBlock, SpeedValueBlock, CatalogValue, CardSeqValue, SpeedFactorValue, ViewCountValue, MusicEndedValue, SpeedSliderValue, MediaValue, Media2Value, MediaOkValue, Media2OkValue, RestartClockGuardUtcValue, ShowSpeedCalls, Fallback, MusicTail. StubHost (RecordCardFeatureTests.Helpers.cs:35) и SplitHost (RecordCardStartTests.Fakes.cs:23) остались на IRecordCardHost; в каждом 65 явных реализаций по объявившему интерфейсу плюс публичный ShowSpeed, у общих членов одно прежнее тело и пересылки строкой (по 24). Изменений утверждений и тел тестов нет: дифф трёх файлов целиком лежит в классах заглушек и комментарии заглушки (RecordCardSpeedTests.Fakes.cs:109-110). Из заглушки скорости убрано одно поле, `MediaGenerationValue`; остаточных чтений в RecordCardSpeed*.cs нет (grep: 0). Собственные члены заглушки скорости, которых нет в её интерфейсе, и где их читают тесты (RecordCardSpeedTests.cs): SpeedFactorValue (:21), SpeedValueBlock (:21), ViewCountValue (:60), MediaOkValue (:58), Media2OkValue (:59), MediaValue и Media2Value (:62), MusicEndedValue (:87), RestartClockGuardUtcValue (:76), Fallback (:76), MusicTail (:89), ShowSpeedCalls (:122), SpeedSliderValue (:133). Все на месте. Не читает никто StatusBlock, CatalogValue, CardSeqValue (замечание 4). В заглушках на объединении строки собственных членов дифф не трогает; где их читают тесты, не сверял.

6. Отчёт исполнителя (C:/work/dancelab-wt/t112a4b/knowledge/status/reports/T112a4-b.md). Статус «выполнена» (:3). Таблица «поверхность, членов, с установщиками, кто пишет» есть (:13-18), числа 14/28/11/13, 2/15/2/2 и все строки писателей совпали с моими. Решения по записям через линзы моста (:20) совпали: 16 линз с установщиками было, 15 пишутся, opts только читается. Размеры (:51-62) совпали с моим замером по всем десяти перечисленным файлам (MainWindow.Card.cs 135, RecordCardStartTests.Fakes.cs 209). Тесты (:70): после правки View 2585 из 2585, до правки в копии 2585, новых тестов нет. Расхождения: счётчик «до» против брифа (заметка 5), файл за пределом не отмечен (замечание 3), четыре файла потребителей в таблице размеров отсутствуют (заметка 2). Методов длиннее 80 строк не подтверждал: счётчик даёт только файл, а дифф не добавляет строк внутри тел (замечание 1 меняет три строки на три), поэтому ни один метод от этой правки предел пересечь не мог.

## Заметки

1. RecordCardLoader.cs отсутствует в ожидаемом списке вопроса 1, но изменён по делу (тип параметра конструктора, одна строка). Для критика: точка сборки теста tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:30 передаёт `Host` (заглушка на объединении), преобразование вверх неявное.
2. В таблице размеров отчёта нет четырёх потребителей: RecordCardFeature.cs 137, RecordCardLoader.cs 153, RecordCardSpeed.cs 96, RecordCardStart.cs 94 (мой замер), все в пределах.
3. tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs: около строки 143 (номер посчитан по счёту строк хунка диффа, не сверялся с файлом) пересылка `string IRecordCardLoaderHost.RepoRoot() => ((IRecordCardFeatureHost)this).RepoRoot();` стоит между полями `public string? RepoRootValue;` и `public bool DuoAttemptOnValue;`, отдельно от остальных реализаций. Стиль.
4. В MainWindow.Card.cs и двух заглушках на объединении по 24 строки пересылок `((...)this).X`. Это цена контракта «окно реализует объединение, одно тело на член», замечанием не считаю.
5. Отчёт называет 2585 тестов до задачи в копии, бриф даёт 2584 до задачи в основной папке. Сообщение базового коммита ae3a48eb (T112a4-a2) само называет 2585 в копии: a2 добавил факт. То же расхождение записано для задачи c (спека :238, замечание 3) и передано критику. Здесь новых тестов нет, числа «до» и «после» в отчёте равны.

Просмотрено: бриф review-t112a4-b.md; дифф ae3a48eb..HEAD целиком (15 файлов); IRecordCard*.cs, RecordCardFeature.cs, RecordCardHostBridge.cs, RecordCardLoader.cs, RecordCardSpeed.cs, RecordCardStart.cs (фрагменты), MainWindow.Card.cs (дифф), три файла заглушек тестов, RecordCardSpeedTests.cs (grep), отчёт T112a4-b.md, specs/player/arch-critic-t109-change.md:119-145 и :238 — Вызовов инструментов: 18
