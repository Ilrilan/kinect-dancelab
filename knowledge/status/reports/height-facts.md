# Факты: расчёт роста в мерках

## Ход
- 2026-12-20: сбор фактов, только чтение. Прочитаны src/DanceLab.Core/Profiles (BodyMeasures, RitualTracker, RitualDemo, UserProfile), floor-логика tools/player_trial/MainWindow.cs, экран мерок tools/player_trial/PreGameChrome.cs, спека specs/player/trial-pre-game.md (140-180), тесты ProfileTests/RitualDemoTests/ProfileStoreTests.

## Подтверждено
1. Формула: `heightM = head.Y - floorYm + HeadTopM` (BodyMeasures.cs:105), `HeadTopM = 0.11` (BodyMeasures.cs:14; спека trial-pre-game.md:169). Суставы: Head + плечи/локти/запястья/таз/колени/лодыжки обеих сторон (BodyMeasures.cs:64-76); любой Invalid — все числа NaN (88-97).
2. Фазы: образцы собираются в Settle (RitualTracker.cs:237) и ArmsOut (271); в Done — медиана ArmsOut (275, 326-327), fallback — медиана стойки; в TimedOut — медиана стойки при >=5 образцах (103, 225). Медиана покомпонентная (BodyMeasures.cs:120-153).
3. Верх головы — сустав «Head» (BodyMeasures.cs:64). Пол — аргумент floorYm: FloorY Kinect приоритетен (сглаживание alpha 0.3), fallback — 2-й перцентиль Y лодыжек (MainWindow.cs:1170-1188, 4923-4927, 4941-4959). Ankle/Foot в формулу роста не входят.
4. Константы: HeadTopM 0.11 (спека, происхождение не указано); FloorSampleCap 300, FloorMinSamples 30, FloorRecalcTicks 30, KinectFloorAlpha 0.3 (MainWindow.cs:1172-1175, отсылки S15/T17); перцентиль 0.02 (MainWindow.cs:4925). Демо-поза: FloorYm 0.0, Head 1.70, Ankle 0.09, Foot 0.02 (RitualDemo.cs:24, 45-59).
5. Тесты: Head Y=1.70, floor 0 -> рост 1.81 (ProfileTests.cs:22, 88-90); floor 0.10 -> 1.71 (92-95); демо-стойка 1.81 (RitualDemoTests.cs:141); roundtrip 1.82/1.83 (ProfileStoreTests.cs:64-71). Источник — синтетические фикстуры.
6. Показ и хранение: «Рост N см» из profile.Reference = среднее версий (UserProfile.cs:140-173), округление Math.Round(м*100) (PreGameChrome.cs:6932, 6943, 7157). История: Versions до 20 (UserProfile.cs:13, 121-125); запись при входе и перезаписи мерок (MainWindow.cs:7800-7806, 7815-7826).

## Гипотезы занижения 12-13 см
- Пол по лодыжкам выше настоящего пола: лодыжка ~0.09 над полом в собственной фикстуре проекта (RitualDemo.cs:56-57), Foot 0.02 (58-59); floorYm = 2-й перцентиль лодыжек => рост занижен примерно на эти ~9 см. Тест прямо подтверждает направление: пол выше на 0.10 -> рост ниже на 0.10 (ProfileTests.cs:92-95). Что 20.12 пол был в режиме лодыжек — не подтверждено (данных сеанса нет).
- Согнутые колени/наклон: RitualTracker проверяет только углы рук (RitualTracker.cs:184-186, 230-335), прямизну ног/спины не проверяет — занижение возможно, числом не подтверждено.
- Рост по ширине плеч/размаху — опровергнуто (BodyMeasures.cs:105).
- «Head занижает рост» — опровергнуто: завышение HeadTopM дало бы завышение роста.
- Сглаживание пола alpha 0.3 — переходный процесс, вклад мал (MainWindow.cs:1175, 4955).

## Пропущено
- SkeletonFrame.PickFloorSource и вычисление FloorY в слое захвата — вне списка файлов брифа.
- Записи сеансов 20.12 — data/ запрещён к чтению.
- ProfileMatcher — к формуле роста не относится, не читан.
