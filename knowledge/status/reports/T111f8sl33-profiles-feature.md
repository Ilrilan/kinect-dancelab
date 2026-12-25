# T111f8sl33: разбор tools/player_trial/Features/ProfilesFeature.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sl33-profilesfeature (ветка sl33-profilesfeature)
Исходный файл: tools/player_trial/Features/ProfilesFeature.cs

## Порядок работы

1. Создан файл отчёта.
2. Чтение исходного файла и перечень сущностей.

## Разбор исходного файла

Было: 211 строк кода (locfile). Файл задачами разбиения раньше не разбирался (проверка:
файлов Profiles* рядом нет, grep «interface IProfiles» находит три объявления только в этом
файле; IProfilesFlowNode в MainWindow.Flow.Profiles.cs: другой тип). База до правок:
copy_check sl33before зелёный, build exit 0, ошибок 0; DanceLab.View.Tests 2119 тестов
(Core.Tests 1075, 2 пропуска; Capture.Tests 93; Voice.Tests 22, 1 пропуск).

| Сущность | Обязанность | Члены (диапазон строк) | Строк кода | Зависимости | Путь и тип |
|---|---|---|---|---|---|
| IProfilesView | что фича профилей показывает видом до игры | SetProfiles, Show, SetLoginDuoCreateMode, ProfileReturnScreen (17-32) | 7 | ProfileStoreState, PreGameScreen | Features/IProfilesView.cs |
| IProfilesHost | поверхность окна на время переноса | ApplyKnownBuilds (34-43) | 4 | нет | Features/IProfilesHost.cs |
| IProfilesActions | узкая поверхность фичи для чужих фич | SaveProfiles, OpenProfiles, ApplyProfiles (45-58) | 6 | нет | Features/IProfilesActions.cs |
| остаётся в исходном файле | сама фича профилей | поля 67-95, конструктор 97-109, явная реализация IProfilesActions 111-117, пересылки 119-135, OpenProfiles 137-146, CreateProfile 149-182, EditProfile 185-190, SelectProfile 193-235, DeleteProfile 238-244, ApplyProfiles 247-273, SaveProfiles 276-288, ListStep 291-308, CardStep 310-316, CloseProfiles 318-330 | 194 | IProfilesView, IProfilesHost, IProfilesActions, SessionJournal, IHistoryActions, ILoginActions, ITutorialActions, IRecordCardActions, IAttemptActions, ProfileStoreState, ProfileStore, UserProfile, PreGameScreen | Features/ProfilesFeature.cs |

Решение: в файле ровно четыре сущности по порядку файла. Первые три: интерфейсы, уходят в
свои файлы как перенос существующих типов (образец T111f8sl23: интерфейсы новыми типами не
считаются, отдельные тесты на них не заводятся). Четвёртая: сам класс ProfilesFeature:
вынести его целиком нельзя (файл исхода обязан остаться), а изолированных частей с узкой
поверхностью внутри нет: все методы работают на общем изменяемом состоянии (profiles,
duoSlot*, appliedProfileId, remeasureProfileId) и поверхностях фичи; выделение SaveProfiles
или ListStep/CardStep отдельным типом было бы разрезанием по порядку файла, которое правило
владельца дроблением не считает. Остаток 211 - 17 = 194 строки кода, не длиннее 200,
следующий шаг цепочки не требуется; члены класса перечислены в таблице на случай такого
шага у ведущего.

Ограничение брифа: имена и сигнатуры всех четырёх типов прежние; файлы, которые их читают
(окно, чужие фичи, тесты ProfilesFeatureTests.*: 9 файлов), не редактируются.

## Сделано

- Созданы Features/IProfilesView.cs, Features/IProfilesHost.cs, Features/IProfilesActions.cs:
  код и док-комментарии перенесены слово в слово, полный список using скопирован как есть,
  типы internal, namespace PlayerTrial, в каждом файле один тип.
- ProfilesFeature.cs: блок трёх интерфейсов снят, шапка дополнена пометкой о выносе
  (T111f8sl33); список using, класс, члены и тела методов без изменений.
- Новых типов не заводится, новых тестов нет (образец T111f8sl23: интерфейсы считаются
  переносом существующих типов, отдельные тесты на них не пишутся); покрытие прежнее: 
  ProfilesFeatureTests.* (9 файлов).
- Имена проверены поиском до создания: «interface IProfiles» до правок находил три
  объявления только в ProfilesFeature.cs; файлов тестов с именами IProfiles* нет.
- dead_fwd2 по всем файлам tools/player_trial: в ProfilesFeature.cs пометок unused нет,
  строки не снимались; по всему дереву 1 пометка (в чужом файле, не тронута).
- Точность переноса проверена grep -c: исходная формулировка док-комментария в новом файле
  на месте (1 вхождение), в ProfilesFeature.cs объявлений «interface IProfiles» осталось 0.

## Проверка

- copy_check sl33after: build exit 0 (ошибок 0, предупреждения считаются ошибками), test exit 0.
  Строки Passed!:
  - `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077 - DanceLab.Core.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed:     0, Passed:  2119, Skipped:     0, Total:  2119 - DanceLab.View.Tests.dll`
- Числа тестов DanceLab.View.Tests: до 2119, после 2119, рост 0 = число новых фактов
  (новых типов и тестовых файлов нет). Остальные проекты без изменений.

## Размеры (locfile, строк кода без комментариев)

| Файл | Было | Стало |
|---|---|---|
| Features/ProfilesFeature.cs | 211 | 194 |
| Features/IProfilesView.cs | новый | 16 |
| Features/IProfilesHost.cs | новый | 13 |
| Features/IProfilesActions.cs | новый | 15 |

Все файлы не больше 200 строк кода. ProfilesFeature.cs (194) выше идеала 80-180: остаток: 
один связный класс фичи, дробить его дальше нечем (см. раздел «Разбор»); вопрос «необходимо
ли?»: нет, механическое разрезание правило владельца дроблением не считает, следующий шаг
цепочки не требуется.

## Неверно или неточно

- Ведущий предполагал четыре выносимые сущности: в файле их ровно четыре, но четвёртая: 
  сам класс ProfilesFeature, целиком его вынести нельзя (файл исхода обязан остаться),
  а изолированных частей с узкой поверхностью внутри класса нет. Вынесены три интерфейса,
  остаток 194 строки кода: в пределах лимита.

## Пропущено

нет

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 274 непустых строк старого файла не найдена дословно одна, это строка шапки файла с пометкой о переносе; три интерфейса (`IProfilesView`, `IProfilesHost`, `IProfilesActions`) лежат в своих файлах слово в слово, с прежними списками подключений, доступностью и пространством имён. Остаток 194 строки кода, в пределах нормы. Поверхность фичи прежняя, новых типов нет, тесты прежние. Числа тестов в копии (база основной ветки 9ea7ed4): Core 1075 (2 пропуска), View 2119, Capture 93, Voice 22 (1 пропуск), отказов 0, до и после правки те же. Пустых пересылок нет (сканер по всем файлам: 0).

Расход: один исполнитель, 20 вызовов, около 0,53 миллиона токенов, 8 минут.
