# T111f8sg4: дробление tools/capture_report/scene.ts

Дата: 24.12.2026
Статус: готово

## Ход работы

- Бриф прочитан целиком.
- Читатели `./scene` (поиск по `tools/capture_report`, код их не менялся, `scene.ts` остался фасадом):
  - `scene.test.ts`: analyzeScene, backproject, DEFAULT_INTRINSICS, findPlanes, fitPlane, noiseByDistance, pixelStats, rng, type DepthCube, type Plane;
  - `drift.ts`: analyzeScene, readDepth, readSceneHints, type SceneReport.
- Перечень сущностей `scene.ts` (489 строк файла, 448 строк кода) с диапазонами до выноса:
  - 1-5 заголовок, импорты;
  - 7-21 типы записи: Intrinsics (7-12), DepthCube (13-18), DEFAULT_INTRINSICS (20-21);
  - 23-26 Plane;
  - 28-53 чтение записи: readDepth (28-37), readSceneHints (39-53);
  - 55-115 шум: PixelStats (55-59), pixelStats (61-86), NoiseBin (88-94), noiseByDistance (96-115);
  - 117-193 геометрия: backproject (117-120), cross (122-124), smallestEigenvector (127-168), fitPlane (170-193);
  - 196-267 поиск плоскостей: rng (196-205), FoundPlane (207-213), distanceTolerance (216), findPlanes (218-267);
  - 269-305 облако точек: meanCloud (269-282), planeExtent (285-305);
  - 307-445 сводный анализ: MIN_EXTENT_M, dot, angleDeg (307-309), SceneReport (311-333), analyzeScene (335-445);
  - 447-488 формат отчёта и CLI: formatScene (447-478), CLI-блок (480-488).
- npm ci в копии прошёл (код 0).

## Сделано

- Новые модули в `tools/capture_report/` (строк кода без комментариев):
  - run_io.ts (40): Intrinsics, DepthCube, DEFAULT_INTRINSICS, readDepth, readSceneHints;
  - noise.ts (59): PixelStats, pixelStats, NoiseBin, noiseByDistance;
  - geometry.ts (78): Plane, backproject, cross (стал экспортом, нужен planes и cloud), smallestEigenvector (приватный), fitPlane;
  - planes.ts (69): rng, FoundPlane, distanceTolerance, findPlanes;
  - cloud.ts (40): meanCloud, planeExtent;
  - analyze.ts (135): MIN_EXTENT_M, dot, angleDeg, SceneReport, analyzeScene.
- scene.ts стал фасадом (55 строк кода): прежний заголовок, formatScene, CLI-блок и реэкспорты всех прежних экспортов, поэтому scene.test.ts и drift.ts не менялись. Все файлы в пределах нормы 150-200 строк кода.
- Перенос тел слово в слово; менялись только импорты, экспорты и шапки модулей. Новая логика не добавлялась.
- Новые тесты по образцу scene.test.ts, только синтетические данные: run_io.test.ts (4 факта, временная папка с синтетическими run.json/depth.bin/skeleton.jsonl), noise.test.ts (3), geometry.test.ts (3), planes.test.ts (4), cloud.test.ts (4), analyze.test.ts (3). Всего 21 новый факт.
- Скрипт `test` в package.json дополнен шестью новыми файлами через пробел по образцу.
- Прогоны: npm test: 35 тестов, 35 pass, 0 fail (было 14: 35 минус 21 новый; рост ровно на число новых фактов). typecheck и lint в составе check: прошли. Мои файлы prettier: чисто.

## Неверно или неточно

- npm run check целиком не проходит: typecheck и lint зелёные, format:check падает на 12 файлах, которых я не создавал и не менял: drift.ts, report.ts, report.test.ts, preview.ts, arms.ts, arms.test.ts (capture_report), download-videos.ts (aist_download), summary-agg.ts (finedance), drift-series.ts, preflight.ts, session.ts (sensor_probe). Причина: при выгрузке рабочей копии эти файлы получили CRLF, а prettier 3.10.1 из lock требует LF; diff с выводом prettier показывает расхождение каждой строки при одинаковом тексте. Это состояние копии до моих правок: первый прогон check уже показывал эти же файлы, включая ещё не исправленные мной scene.ts и noise.test.ts. Править эти 12 файлов бриф запрещает (вне capture_report или за пределом "только импорты и экспорты"), поэтому тесты запускал отдельной командой npm test.
- Поведенческий эквивалент подтверждён только тестами: scene.test.ts и drift.ts не менялись и проходят. Сверки вывода formatScene на настоящих записях не делал: читать настоящие записи запрещено.

## Пропущено

- Прогон check в основной папке для сравнения не делал: бриф запрещает что-либо запускать в C:\work\dancelab, поэтому причина падения format:check (CRLF копии против LF основного дерева) не подтверждена напрямую.
- Коммит не делал (запрещено); все изменения только в C:\work\dancelab-wt\s41-scenereport.
