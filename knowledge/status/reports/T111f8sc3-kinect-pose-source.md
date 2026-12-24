# T111f8sc3: разбить src/DanceLab.Capture.Kinect/KinectPoseSource.cs

Дата: 24.12.2026. Копия: C:\work\dancelab-wt\s21-kinectsource (ветка s21-kinectsource).

## Ход работы

- Прочитаны частный и общий брифы.
- Исходный файл прочитан целиком (349 строк кода без комментариев).
- Проверено использование: KinectPoseSource читают src/DanceLab.Capture/Frames.cs, CoreTestsVisibility.cs, tools/player_trial, tools/sensor_probe, tools/sensor_view, тесты. KinectPoseSource.FaceBindsToBody вызывается из FaceBindingTests (не меняется, сигнатура сохранена).
- Kinect-сборки подключены прямыми Reference без транзитивности: новые тесты не называют Kinect-типы.

## Сущности (перечень по коду)

| Сущность | Обязанность | Члены исходника (строки файла) | LOC | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| Лицо (Face API) | состояние лица, привязка к телу (S132), углы из кватерниона | поля 25-33; QuaternionToPitchYaw 219-225; FaceBindsToBody 227-236; OnFaceFrame 238-268; блоки Start 94-102, Stop 117-128, OnBodyFrame 309-316 и 339-358 | ~110 | Microsoft.Kinect.Face, KinectPoseSource.FaceBodyId | KinectFaceTracker.cs / internal sealed |
| Кадры изображений | читатели глубины и цвета, конвертация в ImageFrame (Depth16, Yuy2/Bgra) | depthReader, colorReader, depthBuffer 22-34; StartImages 134-151; StopImages 153-173; OnDepthFrame 365-393; OnColorFrame 395-425 | ~105 | Microsoft.Kinect, DanceLab.Capture.ImageFrame | KinectImageReaders.cs / internal sealed |
| Отображение данных кадра | чистые функции: имя состояния сустава, плоскость пола, интринсики глубины | StateName 206-217; пол 319-320; интринсики 322-337 | ~35 | Microsoft.Kinect, Dictionary | KinectFrameMapping.cs / internal static |
| Остаток в исходном файле | публичная поверхность IPoseSource/IRawImageSource, жизненный цикл сенсора, кадр тела | поля 17-24, 34-37; ctor 39-51; EnableFace/FaceBodyId 53-65; Start/Stop/StartImages/StopImages/Dispose 82-185; OpenSensor/CloseSensorIfIdle 187-204; OnBodyFrame 270-363 без лица и отображений; FaceBindsToBody как делегат | ~140 | Microsoft.Kinect, новые типы | KinectPoseSource.cs / public (не меняется) |

Примечания: публичные имена и сигнатуры исходника прежние; FaceBindsToBody остаётся на KinectPoseSource делегатом в KinectFaceTracker (FaceBindingTests без правок). InternalsVisibleTo остаётся в KinectPoseSource.cs. Плановые тесты: KinectFaceTrackerTests (7), KinectImageReadersTests (4), KinectFrameMappingTests (4).

## Выполнено

- Записаны KinectFaceTracker.cs, KinectImageReaders.cs, KinectFrameMapping.cs; переписан KinectPoseSource.cs (код перенесён слово в слово, менялись только обращения к приватным членам, using и шапки файлов).
- Записаны тесты KinectFaceTrackerTests.cs (7 фактов), KinectImageReadersTests.cs (4), KinectFrameMappingTests.cs (4): итого 15 новых фактов, прежние тесты не менялись.
- Запущена проверка copy_check.sh (сборка решения и все тесты в копии).
- Первый прогон (t111f8sc3): build exit 1, ошибка CS0246 Dictionary в KinectFaceTracker.cs — не хватало using System.Collections.Generic. Исправлено.
- Повторный прогон (t111f8sc3b): build exit 0, ошибок 0; test exit 0.

## Размеры (до / после, счётчик locfile.cjs, строк кода без комментариев)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Capture.Kinect/KinectPoseSource.cs | 349 | 178 |
| src/DanceLab.Capture.Kinect/KinectFaceTracker.cs (новый) | - | 110 |
| src/DanceLab.Capture.Kinect/KinectImageReaders.cs (новый) | - | 101 |
| src/DanceLab.Capture.Kinect/KinectFrameMapping.cs (новый) | - | 37 |
| tests/DanceLab.Capture.Tests/KinectFaceTrackerTests.cs (новый) | - | 65 |
| tests/DanceLab.Capture.Tests/KinectImageReadersTests.cs (новый) | - | 33 |
| tests/DanceLab.Capture.Tests/KinectFrameMappingTests.cs (новый) | - | 37 |

## Проверка (t111f8sc3b)

- `Passed!` по всем четырём проектам: DanceLab.Capture.Tests 72 (Failed 0, Skipped 0); DanceLab.Core.Tests 840 (+2 skipped); DanceLab.View.Tests 901; DanceLab.Voice.Tests 9 (+1 skipped).
- Число тестов Capture.Tests: было 57 (расчётно: 72 минус 15 новых фактов; прежние файлы тестов не менялись, все новые факты — обычные [Fact], Theory в новых файлах нет), стало 72, рост ровно 15.

## Сделано

- KinectPoseSource.cs (349 → 178 строк кода): остались публичная поверхность IPoseSource/IRawImageSource без изменений имён и сигнатур, жизненный цикл сенсора (OpenSensor/CloseSensorIfIdle), кадр тела (OnBodyFrame), FaceBindsToBody как делегат (FaceBindingTests работает без правок); InternalsVisibleTo остался в файле.
- KinectFaceTracker.cs, internal sealed (110): состояние лица Kinect Face API, Open/Close, HasSource, BindIfNeeded (перепривязка S132), ApplyTo (запись в Scene.Other), OnFaceFrame, QuaternionToPitchYaw (плюс перегрузка по компонентам, доступная тестам), FaceBindsToBody.
- KinectImageReaders.cs, internal sealed (101): читатели глубины и цвета, Open/Close, IsOpen, конвертация в ImageFrame (Depth16 little-endian, Yuy2/Bgra), DepthBytes как чистая функция для тестов.
- KinectFrameMapping.cs, internal static (37): StateName, FloorPlane, IntrinsicsToDictionary (чистые отображения кадра).
- Новые тесты: KinectFaceTrackerTests 7 фактов, KinectImageReadersTests 4, KinectFrameMappingTests 4; всего 15, прежние тесты не менялись.

## Неверно или неточно

- Первый прогон упал (CS0246 Dictionary в KinectFaceTracker.cs), после добавления using всё зелёное; зафиксировано выше.
- StateName не покрыт новым тестом: перечисление TrackingState из Microsoft.Kinect недоступно тестам (Reference не транзитивны), а править csproj бриф запрещает.
- «До» для Capture.Tests (57) расчётное, не измеренное: до правки тесты проекта не прогонялись (первый прогон упал на сборке).
- KinectFrameMapping 37 строк — ниже идеального коридора 80-180, но жёсткий предел 200 соблюдён; это три чистые функции, раздувать нечего.

## Пропущено

Нет.
