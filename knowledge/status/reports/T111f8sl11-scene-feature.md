# T111f8sl11: дробление tools/player_trial/Features/SceneFeature.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sl11-scenefeature (ветка sl11-scenefeature)
Отчёт восстановлен повторно после потери копии по ошибке ведущего; правки внесены заново
в копию, созданную из текущей основной ветки, и проверены полным прогоном.

## Что сделано

Исходный файл (264 строк кода без комментариев) разделён по обязанностям.

- SceneFloorEstimator (internal sealed, tools/player_trial/Features/SceneFloorEstimator.cs):
  весь расчёт пола (S15, T17, S133): сэмплы лодыжек, запасной пол по лодыжкам, сырой пол
  трекера, итоговый сглаженный пол со сдвигом, строка HUD, сброс, ForChecks-свойства.
  Тела перенесены слово в слово; сцена (SensorHeightManualM) и измеренная высота пола
  читаются и пишутся через ISceneHost; добавлен internal FloorSource (источник пола для
  SetFloor в UpdateScene). Не вынесено ничего сверх лимита четырёх типов: тип один.
- SceneFeature (tools/player_trial/Features/SceneFeature.cs, фича-фасад): показ живой
  сцены (S16): UpdateScene, RootHeight; три интерфейса поверхностей (ISceneView, ISceneHost,
  ISceneActions) без изменений. Вся прежняя внутренняя поверхность сохранена (FloorYm,
  ClearRawFloor, ResetFloor, все ForChecks, CollectFloorSample, RecalcFloor, TrackFloorY,
  UpdateFloor, FloorHudLine, UpdateScene, ctor): её читают MainWindow, чужие фичи и старые
  тесты; методы пола делегируют в SceneFloorEstimator. UpdateScene читает floor.FloorYm и
  floor.FloorSource.
- tests/DanceLab.View.Tests/SceneFloorEstimatorTests.cs: 8 фактов (минимум валидных лодыжек
  и дедуп по времени кадра; готовность с 30 значений; TrackFloorY и ClearRawFloor; приём
  пола трекера и запись измеренной высоты; сдвиг на внесённую высоту сенсора; запасной пол
  по лодыжкам; строка HUD; сброс). Окно - заглушка StubSceneHost из SceneFeatureTests.cs,
  STA не нужен. Прежние тесты не менялись.
- Другие файлы не правились: InternalsVisibleTo уже открывает DanceLab.View.Tests,
  FloorSource живёт в DanceLab.Capture.

Решения по границам: UpdateScene (57 строк кода) не выносился - меньше 80 строк, тянет и
вид, и пол, вынос дал бы второй фасад без новой изоляции; интерфейсы остались в исходном
файле как поверхности (не логика), файл после выноса короче 200 строк.

## Таблица размеров (счётчик проекта, LOC без комментариев и пустых строк)

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/SceneFeature.cs | 264 | 153 |
| tools/player_trial/Features/SceneFloorEstimator.cs | нет | 171 |
| tests/DanceLab.View.Tests/SceneFloorEstimatorTests.cs | нет | 123 |

Все файлы в пределах 200, идеал 80-180 выдержан; исходный файл короче 200, вопрос
«необходимо ли?» не встаёт. Самый длинный метод UpdateScene, около 40 строк кода (лимит 80).

## Прогон

copy_check.sh sl11-scenefeature, метка T111f8sl11r: build exit 0 (0 ошибок в журнале
сборки), test exit 0, отказов 0:
- DanceLab.Core.Tests: Passed! (1060, skipped 2, всего 1062)
- DanceLab.Capture.Tests: Passed! (93)
- DanceLab.Voice.Tests: Passed! (22, skipped 1, всего 23)
- DanceLab.View.Tests: Passed! (1672; 1664 прежних плюс 8 новых фактов)
Журналы: C:/work/dancelab/.pm/out/T111f8sl11r_build.out, T111f8sl11r_test.out.

## Неверно или неточно

- Методы пола в SceneFeature остались однострочными делегатами: единственный способ
  сохранить внутреннюю поверхность фичи без правок чужих файлов; сама логика перенесена
  слово в слово в SceneFloorEstimator.
- Числа «до» для View.Tests (1664) взяты из ожидания ведущего: прежние файлы тестов
  в новой копии не менялись, рост ровно на 8 новых фактов подтверждён прогоном.

## Пропущено

Нет: вынесены все подходящие сущности; UpdateScene и интерфейсы остаются в исходном
файле по причинам из раздела «Что сделано».

Работа восстановлена повторно после потери копии по ошибке ведущего 25.12.2026, 09:30
