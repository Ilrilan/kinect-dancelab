# T111f8sc1: дробление src/DanceLab.View/FrameFollower.cs

Дата: 24.12.2026
Статус: в работе

## План

1. Прочитать исходный файл, выписать сущности таблицей.
2. Вынести сущности (код слово в слово, новые типы internal, InternalsVisibleTo.cs).
3. Тесты на новые типы в tests/DanceLab.View.Tests/.
4. Проверка copy_check.sh, замеры размеров, отчёт.

## Сущности (по коду FrameFollower.cs, 413 строк кода, 607 строк с комментариями)

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Файл |
| --- | --- | --- | --- | --- |
| CamTrack (public, переносится) | Кадры одной камеры: bbox в окне, точный и ближайший root, кадр по индексу, RootU, поиск ближайшего | rows 13; Count 21; TryGetBox 27-69; TryGetRoot 75-105; TryGetNearest 114-130; TryGetRootNearest 138-149; TryGetFrame 155-174; TryGetMoment 183-264 (делегирует); RootU 270-279; IndexOfNearest 282-316 | ~186 | src/DanceLab.View/CamTrack.cs |
| TrackMoment (internal, новый) | Интерполяция рамки и корня момента t между соседними обнаружениями (тур run3) | Get: тело бывшего TryGetMoment 183-264 | ~80 | src/DanceLab.View/TrackMoment.cs |
| FrameTarget (public, переносится) | Отчёт тура: цель авто-зума и пределы панорамы тика | ZAutoTarget/MaxPanX/MaxPanY + ctor 324-341 | ~15 | src/DanceLab.View/FrameTarget.cs |
| FramingPlanCache (internal, новый) | Кеш планов по камере на один набор размеров окна и видео, перестройка при смене размеров | plans 378; plansW..plansVh 379; GetPlan 586-604 | ~25 | src/DanceLab.View/FramingPlanCache.cs |
| остаётся | FrameFollower: константы, LastTarget, ctor, Reset, Update, FallbackView, TryGetAutoFrame | 363-580 | ~165 | src/DanceLab.View/FrameFollower.cs |

Зависимости: CamTrack самодостаточен; TrackMoment берёт rows и индекс ближайшего кадра
параметрами; FramingPlanCache зависит от FramingPlan и CamTrack (обе публичные); FrameFollower
зависит от всех четырёх. Открытая поверхность CamTrack, FrameTarget, FrameFollower не меняется.
Новые типы internal, доступ тестов: src/DanceLab.View/InternalsVisibleTo.cs (имя сборки
DanceLab.View.Tests).

База тестов DanceLab.View.Tests: 850 фактов [Fact] + 36 строк [InlineData] (11 Theory),
MemberData нет: 886 тестов до изменения. Новых фактов: 17.

Поправка к базе выше: MemberData есть (AttemptFlagsTests, DuoLayoutTests), поэтому точное
число «до» взято прогоном до правок: 901 тестов. Новых фактов 18 (CamTrackTests 6,
TrackMomentTests 6, FrameTargetTests 3, FramingPlanCacheTests 3).

## Сделано

- src/DanceLab.View/CamTrack.cs: тип CamTrack перенесён из FrameFollower.cs слово в слово;
  TryGetMoment теперь делегирует в TrackMoment.Get (тело перенесено целиком).
- src/DanceLab.View/TrackMoment.cs: новый internal-тип, интерполяция рамки и корня момента t
  между соседними обнаружениями; нормализация корня (не конечное как NaN) сохранена локальной
  функцией U, как в CamTrack.RootU.
- src/DanceLab.View/FrameTarget.cs: публичный struct перенесён слово в слово.
- src/DanceLab.View/FramingPlanCache.cs: новый internal-тип, кеш планов по камере
  (бывшие поля plans/plansW..plansVh и метод GetPlan, тело слово в слово).
- src/DanceLab.View/FrameFollower.cs: остались константы, LastTarget, Reset, Update,
  FallbackView, TryGetAutoFrame; вызов GetPlan заменён на planCache.Get. Публичная
  поверхность (имена, сигнатуры, доступность) не менялась, другие файлы не правились.
- src/DanceLab.View/InternalsVisibleTo.cs: по образцу CoreTestsVisibility.cs.
- Новые тесты: tests/DanceLab.View.Tests/{CamTrackTests,TrackMomentTests,FrameTargetTests,
  FramingPlanCacheTests}.cs; прежние тесты не менялись.

### Размеры (строки кода без комментариев, locfile.cjs)

| Файл | До | После |
| --- | --- | --- |
| src/DanceLab.View/FrameFollower.cs | 413 | 150 |
| src/DanceLab.View/CamTrack.cs | был в FrameFollower.cs | 169 |
| src/DanceLab.View/TrackMoment.cs | был в TryGetMoment | 84 |
| src/DanceLab.View/FrameTarget.cs | был в FrameFollower.cs | 15 |
| src/DanceLab.View/FramingPlanCache.cs | был в FrameFollower.cs | 26 |
| src/DanceLab.View/InternalsVisibleTo.cs | нет | 1 |
| tests CamTrackTests / TrackMomentTests / FrameTargetTests / FramingPlanCacheTests | нет | 64 / 78 / 30 / 42 |

### Проверка

- bash /c/work/dancelab/.pm/copy_check.sh s19-framefollower T111f8sc1: build exit 0, ошибок 0,
  test exit 0.
- Passed! по всем четырём сборкам тестов; DanceLab.View.Tests: 919 (до 901, рост ровно на 18
  новых фактов); DanceLab.Core.Tests 840 (2 skipped), DanceLab.Capture.Tests 57,
  DanceLab.Voice.Tests 9 (1 skipped) — прежние числа не изменились.
- Базовый прогон View.Tests до правок: Passed 901.

## Неверно или неточно

- Предварительная оценка базы тестов по атрибутам (886) оказалась неточной из-за MemberData:
  заменена реальным прогоном до правок (901). Итоговые числа верны.
- Тело TryGetMoment при переносе: обращения RootU(...) заменены на локальную нормализацию
  U(rows, index) с тем же правилом (не конечное как NaN); границы индексов в этом методе
  всегда валидны, поведение не меняется.

## Пропущено

- нет
