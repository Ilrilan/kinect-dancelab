# T111f8sb4: дробление src/DanceLab.Core/Canonical/CanonicalTrack.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s12-canonicaltrack (ветка s12-canonicaltrack)
Исходный файл: 254 строк кода (locfile.cjs, подтверждено).

## Перечень сущностей

Исходный класс CanonicalTrack (public sealed) содержит три изолированные части логики:

| Сущность | Обязанность | Члены в исходнике (строки файла) | Зависимости | Новый файл / тип |
|---|---|---|---|---|
| Чтение canonical.json | Проверка версии формата, разбор кадров, служебные читатели JSON | Load 46-78, ParseFrame 116-202, FrameError 204-207, TryReadVec 209-236 | CanonicalFrame, Vec3, конструктор CanonicalTrack | src/DanceLab.Core/Canonical/CanonicalTrackJson.cs, internal static CanonicalTrackJson |
| Интерполяция кадров | Бинарный поиск соседних кадров, копирование и линейное смешивание кадров (кости, углы, оси торса S39), зажим вне диапазона | Sample 81-114, Copy 238-239, Lerp 241-305 | CanonicalFrame, Vec3 | src/DanceLab.Core/Canonical/CanonicalFrameSampler.cs, internal static CanonicalFrameSampler |
| Трек (доступ к кадрам) | Публичная поверхность: конструктор с сортировкой, свойства, делегирование Load и Sample | ctor 17-31, свойства 33-43, Load и Sample стали делегированием в одну строку | две сущности выше | остаётся в CanonicalTrack.cs, public CanonicalTrack |

Публичная поверхность не меняется: Load(path), Sample(tSec), FormatVersion, Fps, LegLengthM, Frames, Sequence, Video. Код перенесён слово в слово; менялись только шапки новых файлов, объявления типов, квалификация FormatVersion (CanonicalTrack.FormatVersion) и строка `var frames = Frames;` (параметр метода сэмплера). Другие файлы не правились.

## Таблица размеров до/после (строки кода, locfile.cjs)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Canonical/CanonicalTrack.cs | 254 | 30 |
| src/DanceLab.Core/Canonical/CanonicalTrackJson.cs | - | 141 |
| src/DanceLab.Core/Canonical/CanonicalFrameSampler.cs | - | 98 |
| tests/DanceLab.Core.Tests/CanonicalTrackJsonTests.cs | - | 171 |
| tests/DanceLab.Core.Tests/CanonicalFrameSamplerTests.cs | - | 104 |

Методы длиннее 80 строк кода не появились (самый длинный перенесённый ParseFrame около 60).

## Тесты

- CanonicalTrackJsonTests.cs: 6 фактов (поля трека и сортировка кадров, значения по умолчанию, отказ по версии формата, отказ при отсутствии и пустоте frames, обязательность torso.roll/torso.basis/девяти чисел basis, пометка невалидной кости при коротком векторе).
- CanonicalFrameSamplerTests.cs: 5 фактов (единичный кадр в любой момент, зажим вне диапазона, линейная интерполяция костей и скаляров, оси торса S39 покомпонентно/с одной стороны/null, валидность костей после смешивания).
- Прежние тесты не менялись.

## Проверка

bash /c/work/dancelab/.pm/copy_check.sh s12-canonicaltrack sb4 (последний прогон):
- build exit 0: сборка без ошибок и предупреждений.
- DanceLab.Core.Tests.dll: Passed! Failed: 0, Passed: 672, Skipped: 2, Total: 674 (до задачи 663, выросло ровно на 11 новых фактов).
- DanceLab.Capture.Tests.dll: Passed! Failed: 0, Passed: 57 (как до задачи).
- DanceLab.View.Tests.dll: Passed! Failed: 0, Passed: 901 (как до задачи).
- DanceLab.Voice.Tests.dll: Passed! Failed: 0, Passed: 9, Skipped: 1, Total: 10 (как до задачи).
Итог: test exit 0.

## Сделано

- Сущности вынесены: CanonicalTrackJson (141), CanonicalFrameSampler (98), в CanonicalTrack.cs осталась публичная поверхность (30). Код перенесён слово в слово, поведение прежнее.
- Новые типы internal, тестируются напрямую через InternalsVisibleTo (прецедент CoreTestsVisibility.cs, T111f8sa3).
- Новые тесты: 6 + 5 фактов, все зелёные; число тестов Core выросло ровно на 11 (663 до, 674 после).
- Полная проверка копии зелёная: build exit 0, test exit 0, четыре строки Passed!.

## Неверно или неточно

- Два промежуточных прогона проверки были красными: (1) опечатка secondAllValid вместо secondBone0Valid в одном вызове теста — CS1739; (2) два факта сэмплера падали из-за ошибки в моём тестовом построителе кадра (y=-1 задавался и нулевой кости, из-за чего нормированные направления не совпадали с ожиданиями). Обе ошибки были в новом тестовом коде, не в перенесённом; исправлены и закрыты финальным зелёным прогоном.
- Список кандидатов брифа «доступ к кадрам, интерполяция, служебные расчёты» реализован как «трек (доступ) + интерполяция + разбор JSON»: в коде не нашлось отдельной изолированной группы «служебных расчётов» вне интерполяции и разбора, служебные читатели JSON отнесены к сущности загрузки.

## Пропущено

Нет: проверки прогнаны, размеры в норме (80-180 строк кода), бюджет не исчерпан.
