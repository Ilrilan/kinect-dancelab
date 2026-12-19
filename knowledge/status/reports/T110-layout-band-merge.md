# T110y3m. Сведение T110y3a с T110y3b и T110y2h: три конфликта (UseBandFrame и сводка состояний), сборка и тесты в копии

## Ход работы

- [00:05] Начало: создан отчёт, перехожу к разбору конфликтов в C:\work\dancelab-wt\t110win2.
- [00:07] Три конфликтных блока найдены и разрешены по брифу (обе стороны сохранены, маркеры убраны):
  PreGameChrome.cs — комментарий над UseBandFrame (3 строки) и условие (сцена T110y3b + 7 экранов T110y3a,
  одна закрывающая «);» в конце PreviewDone); Program.cs — сводка GameState: текст HEAD + «, T110y3a»,
  records-page2 (S144/T110y3a), history-page2 (S147/T110y3a), сохранены scene-setup-low и scene-params-empty.
  Запускаю сборку решения в копии.
- [00:08] Сборка решения: успешно, 0 ошибок, 0 предупреждений (PlayerTrial собрался).
- [00:08] Тесты по решению целиком (--no-build): Core 377 пройдено, Capture 55, View 253, Voice 9 пройдено +
  1 пропуск. Совпадает с ожиданием брифа. Пункт 4 (сквозные поломки двух задач в одном месте) не понадобился:
  ни сборка, ни тесты ничего не вскрыли.

## Итог

### Разрешённые блоки

1) tools/player_trial/PreGameChrome.cs, комментарий над условием UseBandFrame (было «обе стороны добавили
рядом»; итог — три строки, заменяет обе стороны):

```
            // экраны сцены — T110y3b; с T110y3a — ещё Records, History, NextUp, Measures, Tutorial,
            // PreviewOffer, PreviewDone; прежняя сетка «ряд 1 / ряд 2» остаётся только заглушке
            // «В разработке» (Stub)
```

2) tools/player_trial/PreGameChrome.cs, условие UseBandFrame (продолжение общего условия; строки 3851-3864
после сведения): две строки стороны HEAD (SceneCheck/SceneParams, SceneSetup/Scene3d — без «);» в конце
второй строки), затем семь строк стороны коммита, закрывающая «);» одна — в конце PreviewDone:

```
                || screen == PreGameScreen.SceneCheck || screen == PreGameScreen.SceneParams
                || screen == PreGameScreen.SceneSetup || screen == PreGameScreen.Scene3d
                || screen == PreGameScreen.Records
                || screen == PreGameScreen.History
                || screen == PreGameScreen.NextUp
                || screen == PreGameScreen.Measures
                || screen == PreGameScreen.Tutorial
                || screen == PreGameScreen.PreviewOffer
                || screen == PreGameScreen.PreviewDone);
```

3) tools/player_trial/Program.cs, сводка GameState (строка 410 после сведения): текст стороны HEAD,
в который добавлено из стороны коммита: после «T119/T109t2, T110y3b» — «, T110y3a»; после «records,» —
«records-page2 (S144/T110y3a),»; после «history,» — «history-page2 (S147/T110y3a),». Из HEAD сохранены
scene-params-empty и scene-setup-low. Итоговая строка:

```
        /// <summary>Состояние игрового экрана или экранов до трека на снимке --shot (S57, S64/T68, S67/T71, S147/T109ld, S119/T109t1, S119/T109t2, T110y3b, T110y3a): play, pause, pause-menu, countdown, final, camera, camera-view-pause, stop-pose, library*, record, record-card, camera-view, main-menu, styles, records, records-page2 (S144/T110y3a), profiles, profile, profile-edit, profile-colours, profile-delete, history, history-page2 (S147/T110y3a), next-up, scene-params, scene-params-empty, scene-setup, scene-3d, scene-setup-low, login*, login-duo*, record-duo, game-duo*, gesture-point, gesture-pause, voice-heard, tutorial-., два ракурса эталона two-views, two-views-duo, two-views-no-video (S131-S133, T109zb), экран «Ракурсы эталона» views, camera-view-second (S146, T109zc2); меню паузы pause-menu, экран положений на паузе camera-view-pause и поза остановки stop-pose — T109le (S101, S103, S148).</summary>
```

### Сборка

- `dotnet build C:/work/dancelab-wt/t110win2/DanceLab.sln -v m -nologo -p:NuitrackNet=…` — успешно,
  0 ошибок, 0 предупреждений (включая tools/player_trial/PlayerTrial).

### Тесты

- `dotnet test C:/work/dancelab-wt/t110win2/DanceLab.sln -p:NuitrackNet=… --no-build` — по решению целиком:
  - DanceLab.Core.Tests: 377 пройдено, 0 не пройдено (ожидание 377 — совпало);
  - DanceLab.Capture.Tests: 55 пройдено, 0 не пройдено (ожидание 55 — совпало);
  - DanceLab.View.Tests: 253 пройдено, 0 не пройдено (ожидание 253 = 242 в main + 11 новых
    LayoutBandRecordsTests — совпало);
  - DanceLab.Voice.Tests: 9 пройдено, 1 пропуск, 0 не пройдено (ожидание — совпало).

### Находки пункта 4 (сквозные поломки двух задач в одном месте)

Не понадобились: ни сборка, ни тесты не вскрыли конфликтов замыслов T110y3b и T110y3a
(pregame в MainWindow.cs и NarrowScreens в LayoutFitsTests.cs собрались и прошли без правок).
Минимальных исправлений не потребовалось, замысел ни одной задачи не менялся.

## Дополнение (T110y2h): LayoutBandRecordsTests — пустой корень данных в загрузках каталога

- [00:13] Правка только в tests/DanceLab.View.Tests/LayoutBandRecordsTests.cs (копия t110win2, коммит
  8465053): оба вызова RecordCatalog.LoadGame (были строки 552 и 570, RecordsInto и ManyRecommendationsInto)
  получили вторым аргументом пустой корень данных Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data") —
  как GameCatalogInto в LayoutFitsTests.cs. Других вызовов RecordCatalog.Load/LoadGame в файле нет (проверено
  grep по файлу: только эти два). Другие файлы не тронуты. Запускаю сборку и тесты.
- [00:16] Сборка решения: успешно, 0 ошибок, 0 предупреждений. Тесты по решению целиком (--no-build):
  Core 377 (длительность 1 с), Capture 55 (8 с), View 253 (9 с), Voice 9 + 1 пропуск (265 ms).
  Настенное время всего прогона: 18,8 с. Один тест из нового файла
  (RecordsScreen_TabsInBand_CardsRow_ByStripMath, --filter по решению): пройден, 2 с.
  Примечание: в копии t110win2 датасета нет (data/ только с preview), поэтому эффект замедления
  «3 мин 11 с в основной папке с датасетом» воспроизвести не на чем — само замедление и цифру
  «13 секунд» в основной папке не подтвердил; подтверждено лишь то, что обе загрузки больше не
  зависят от корня машины и тесты проходят с прежними числами.

## Итог

(заполняется по завершении)
