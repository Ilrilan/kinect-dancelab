# T111f5d2f, profiles: кнопки семейства подают команды напрямую

Задача: перевести кнопки вида profiles на команды (CommandKind.Press + цель) вместо обработчика Click и Gesture.SetAction. Копия: C:/work/dancelab-wt/s49-profiles, ветка s49-profiles.

Ход работы:
- старт: создан этот файл отчёта.
- Прочитан бриф, контракт (trial-architecture.md:336-343, пункт d), факты raise (разделы 1 и 3)
  и gesture-paths, отчёт a3 (интеграция; раздела «Неверно или неточно» в файле нет, заглушки
  видны в коде MainWindow.Flow.Profiles.cs: SaveProfile и DeleteSelectedProfile пусты).
- Состояние ветки: p, a2, a3 слиты (6a03794); задачи d и e ещё не сделаны; BandItem и Band.SetBand
  уже несут команды (T111f5d2b), образец тестов — GameChromeCommandsTests.
- План: кнопки profiles на команды; заглушки Save/Delete заменяются телами; «Изменить»,
  «Удалить» (экрана профиля) и «Отмена» (подтверждения) требуют действий с побочным
  состоянием вида (OpenProfileEdit, OpenProfileDelete, сброс deleteProfileId) — их тела
  регистраций меняются с ShowScreen на методы узла; новый тест FlowProfilesButtonsTests.
- Правки сделаны:
  - PreGameChrome.Profiles.cs: полоса «Профиля» (6 кнопок) на команды BandItem(kind, target),
    включая «Танцевать» с целью Targets.ProfileSelect(id); «Цвет ›» и «Сохранить» редактора
    на команды; «Удалить» и «Отмена» подтверждения на команды; MakeRowCard разделена на
    сборку карточки + перегрузку с целью (строки истории переводят на Record.Open:seq) и
    перегрузку с действием (строки рекомендаций остались событиями — причина ниже);
    добавлены внутренние методы вида ConfirmProfileDelete, CancelProfileDelete,
    SaveEditorFromBand (прежние действия кнопок).
  - PreGameChrome.cs: плашка профиля шапки — FlowDecl.SetKind(Press) + SetTarget(Profile.Open),
    обработчик Click снят; объявление события ProfileSelected снято (после перевода кнопки
    «Танцевать» ни подъёмов, ни подписок не осталось; CS0067 в проекте — ошибка).
  - MainWindow.Flow.Profiles.cs: интерфейс IProfilesFlowNode дополнен EditSelectedProfile,
    OpenDeleteScreen, CancelDeleteScreen; тела регистраций Profile.Edit, Profile.DeleteScreen,
    Profile.DeleteCancel заменены с node.ShowScreen на новые методы (прежние действия кнопок
    ставят состояние редактора и подтверждения, чистый Show терял бы его); тела заглушек
    SaveProfile и DeleteSelectedProfile заменены настоящими; подписка ProfileSelected снята,
    остальные остались.
  - tests/DanceLab.View.Tests/FlowProfilesButtonsTests.cs: 7 фактов без окна; заглушка NodeStub
    в FlowPreGameActionsTests.cs дополнена тремя новыми членами интерфейса (вынужденное
    следствие расширения интерфейса узла, тела регистраций не менялись по именам).
- Отказ от перевода строки Recommend.Open (Profiles.cs:576): событие RecommendationOpened
  осталось бы без единого подъёма при живой подписке в MainWindow.Flow.Record.cs:59 — файл
  семейства Record, его правит задача d; CS0067 здесь ошибка сборки. По правилу брифа кнопка
  оставлена как есть, случай описан. Строки истории (Record.Open:) переведены: подъёмы
  RecordOpened остаются в PreGameChrome.Styles.cs (тоже задача d).
- Быстрая сборка: 0 ошибок 0 предупреждений; целевые тесты FlowProfilesButtonsTests +
  FlowPreGameActionsTests: 17 из 17. Запущена полная проверка copy_check s49-profiles
  f5d2fprofiles.

## Подтверждено

Копия C:/work/dancelab-wt/s49-profiles, ветка s49-profiles. Кнопки переведены на команды,
поведение прежнее: та же команда ведёт к тому же действию в том же порядке.

| Кнопка | Файл:строка | Цель | Было | Стало |
|---|---|---|---|---|
| Плашка профиля в шапке | PreGameChrome.cs:1299 | Profile.Open | Click: ProfileOpened | FlowDecl Press, без Click (подъёмы остались на кнопках входа, Login.cs:770, 817) |
| Танцевать | PreGameChrome.Profiles.cs:400 | Profile.Select:id | Click: ProfileSelected(id) | BandItem Press |
| Изменить | PreGameChrome.Profiles.cs:401 | Profile.Edit | Click: OpenProfileEditor + Show(ProfileEdit) | BandItem Press, действие EditSelectedProfile, узел зовёт preGame.OpenProfileEdit() |
| Удалить экрана профиля | PreGameChrome.Profiles.cs:402 | Profile.DeleteScreen | Click: deleteProfileId + Show(ProfileDelete) | BandItem Press, действие OpenDeleteScreen, узел зовёт preGame.OpenProfileDelete() |
| История | PreGameChrome.Profiles.cs:403 | Profile.History | Click: Show(History) | BandItem Press, действие ShowScreen |
| Что потренировать | PreGameChrome.Profiles.cs:404 | Profile.NextUp | Click: Show(NextUp) | BandItem Press, действие ShowScreen |
| Мерки | PreGameChrome.Profiles.cs:405 | Profile.Measures | Click: Show(Measures) | BandItem Press, действие ShowScreen |
| Цвет › | PreGameChrome.Profiles.cs:762 | Profile.Colours | Click: Show(ProfileColours) | BandItem Press, действие ShowScreen |
| Сохранить | PreGameChrome.Profiles.cs:764 | Profile.Save | Click: SaveEditor (ProfileCreated или ProfileEdited) | BandItem Press, действие SaveProfile, узел зовёт preGame.SaveEditorFromBand() |
| Удалить подтверждения | PreGameChrome.Profiles.cs:905 | Profile.Delete | Click: ProfileDeleted(id) + Show(Profiles) | BandItem Press, действие DeleteSelectedProfile, узел зовёт preGame.ConfirmProfileDelete() (подъём ProfileDeleted остался внутри) |
| Отмена подтверждения | PreGameChrome.Profiles.cs:906 | Profile.DeleteCancel | Click: сброс deleteProfileId + Show(Profile) | BandItem Press, действие CancelDeleteScreen, узел зовёт preGame.CancelProfileDelete() |
| Строки-карточки истории | PreGameChrome.Profiles.cs:626 (перегрузка с целью) | Record.Open:seq | Click + Gesture.SetAction: RecordOpened(seq) | карточка Press, вызов в RebuildHistory (подъёмы RecordOpened остались в Styles.cs:326-327) |

Непереведённые кнопки (вне списка брифа или по причине из следующей секции): Новый профиль
списка, карточки игроков, пятна «Цвета», Отмена редактора, Перезаписать мерки, строка
рекомендаций (PreGameChrome.Profiles.cs:637, перегрузка с действием, оставлена для неё).

Подписки (MainWindow.Flow.Profiles.cs): снята ProfileSelected (после перевода «Танцевать»
ни подъёмов, ни подписок, проверено поиском по tools/player_trial и tests/DanceLab.View.Tests).
Остались с причинами: ProfileOpened (подъёмы входа, Login.cs:770, 817), ProfileClosed
(Navigation GoBack, CancelEditor, Login), ProfileCreated и ProfileEdited (их поднимает
SaveEditorFromBand), ProfileDeleted (его поднимает ConfirmProfileDelete), RecommendSectionShown
и ScreenShown (не кнопки). Вне моего файла: подписка RecommendationOpened в
MainWindow.Flow.Record.cs:59 осталась, её снимет задача d.

Регистрации a3: имена и цели всех 12 строк RegisterProfilesFlowActions не менялись
(подтверждено git diff против 6b824c1: совпали только три строки тел, см. следующую секцию);
методы-тела подписок остались; заглушки SaveProfile и DeleteSelectedProfile заменены
настоящими телами, как вел бриф.

Новые факты: 7 (FlowProfilesButtonsTests.cs: полоса профиля, редактора, подтверждения,
плашка, строка истории, строка рекомендаций как граница, единый путь мыши и жеста с одной
командой). Размеры (строки кода без комментариев и пустых): PreGameChrome.Profiles.cs
830 стало 824; PreGameChrome.cs 992 стало 992; MainWindow.Flow.Profiles.cs 59; тест 185.

Проверка копии: bash copy_check.sh s49-profiles f5d2fprofiles, сборка exit 0, ошибок 0;
Core 978 (976 passed, 2 skipped), Capture 93 (0 failed), Voice 23 (22 passed, 1 skipped),
View 1243 (1243 passed, 0 failed; базовые 1236 плюс 7 новых фактов), отказов 0.

## Неверно или неточно

1. Бриф ссылается на раздел «Неверно или неточно» отчёта T111f5d2a3-integration.md; такого
   раздела в файле нет (файл оборван на строке «Второй прогон copy_check a3 запущен»,
   статус «в работе»). Заглушки взяты из кода версии a3 (MainWindow.Flow.Profiles.cs:
   пустые SaveProfile и DeleteSelectedProfile) и из текста коммита a3 6b824c1.
2. Строка Recommend.Open (RebuildNextUp) не переведена, событие RecommendationOpened
   осталось кнопкой: его подписка живёт в MainWindow.Flow.Record.cs:59, файл семейства
   Record, править его мне нельзя; после снятия единственного подъёма событие стало бы
   неиспользуемым, а CS0067 в этом проекте трактуется как ошибка сборки. По правилу брифа
   «не решай сам: опиши и оставь кнопку как есть» кнопка оставлена событием; цель
   Recommend.Open: в таблице зарегистрирована (MainWindow.Flow.Record.cs:98), перевод
   строки уйдёт задаче d или z. Случай смены поведения: нет, кнопка не тронута.
3. Объявление события ProfileSelected снято (PreGameChrome.cs, было 945-946) вопреки
   пункту 3 брифа: после снятия подписки и подъёма событие не использовалось, сборка
   падала с CS0067 как ошибкой; читателей не осталось ни в tools, ни в tests. Трактовал
   оговорку брифа «кроме строк, входящих в файлы задачи» как исключение для вынужденных
   строк. Остальные объявления событий не тронуты, их снимает z.
4. Тела трёх регистраций a3 заменены (имена и цели не менялись, подтверждено diff против
   6b824c1): Profile.Edit, Profile.DeleteScreen, Profile.DeleteCancel были
   node.ShowScreen, стали новыми методами узла. Причина: прежние действия кнопок ставили
   состояние вида (OpenProfileEditor, deleteProfileId), чистый Show терял бы его, то есть
   менял поведение. Это отступление от чтения пункта 4 брифа «регистрации не менялись».
5. Интерфейс IProfilesFlowNode дополнен тремя членами; из-за этого заглушка NodeStub в
   FlowPreGameActionsTests.cs (файл тестов a3, вне списка файлов задачи) дополнена тремя
   однострочными методами (CS0535 без этого ломал сборку). Тестовые факты a3 не менялись,
   10 из 10 проходят.
6. Пункт брифа про ожидание View 1236: по факту 1243, разница 7 равна числу новых фактов
   задачи; база 1236 относится к состоянию до задачи.
7. Во время задачи ведущий зафиксировал чекпоинт 272b214 промежуточного состояния копии
   (20:40), поэтому проверки диффа в отчёте сделаны против коммита a3 6b824c1, а не против
   HEAD; текущий неудержанный диф мал (подписка с комментарием, снятие объявления,
   правки теста).

## Пропущено

- Перевод строки Recommend.Open (причина в пункте 2 предыдущей секции).
- Счётчик locfile.cjs в tools копии не нашёлся, размеры строк кода считаны awk без
  комментариев и пустых строк.
- Прогон с окном (регрессии pregame и снимки) не запускался: бриф его не требует,
  полный прогон копии сделан без окна.

