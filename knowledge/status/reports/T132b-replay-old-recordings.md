# T132b replay of old recordings reads face angles

## Ход работы

- 2026-12-21: задача получена, отчётный файл создан. Читаю `tools/player_trial/PlayerSession.cs` и `tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs`.
- Правка кода: в `TryReadFaceAngles` правило S132 применяется только при заданном номере И наличии ключа `faceBodyId` в кадре; иначе (номер не задан или кадр без пометки — записи до S132) действует прежнее правило «в кадре ровно один человек». XML-документация приведена в соответствие.
- Правка тестов: `RecordingWithoutBodyMark_False_Zeros` (один человек без пометки) приведён к пункту 1 — теперь истинна и те же значения (переименован в `RecordingWithoutBodyMark_SingleUser_True_SameValues`); факт `Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays` заменён двумя: `Replay_OldRecordingWithoutMark_SingleUser_True_SameValues` и `Replay_OldRecordingWithoutMark_TwoUsers_False_Zeros`. Было 9 фактов, стало 10.
- 14:40: сборка решения — 0 ошибок, 0 предупреждений. Тесты решения одним вызовом — все зелёные (неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал, повтор не требовался). CRLF в обоих правленых файлах сохранены (проверка Node: голых LF — 0).

## Итог

### 1. Текст условия до и после

`tools/player_trial/PlayerSession.cs`, метод `TryReadFaceAngles`.

Было (строки 186–193 — документация, 209–221 — условие):

```csharp
        /// <summary>
        /// Углы лица из кадра сенсора (S132, specs/player/trial-scene-players.md; правка правила T110n):
        /// faceBodyId задан — истинно, когда сцена привязывает лицо к этому телу (ключ faceBodyId рядом с
        /// углами ставит KinectPoseSource) и несёт faceTracked = true и конечные faceYawDeg и facePitchDeg
        /// (значения лежат как double, float или строка); кадры без пометки тела (старые записи) — ложь.
        /// faceBodyId не задан — прежнее правило: ровно один человек в кадре. Иначе ложь и нули.
        /// Значения углов не меняются: без инверсии знаков и насыщения.
        /// </summary>
```

```csharp
            if (faceBodyId.HasValue)
            {
                // S132: лицо должно быть привязано к телу игрока, сколько бы людей ни было в кадре.
                if (!TryReadFaceBodyId(other, faceBodyId.Value))
                {
                    return false;
                }
            }
            else if (frame.Users.Count != 1)
            {
                // Прежнее правило (номер тела не задан): углы только при ровно одном человеке.
                return false;
            }
```

Стало (строки 186–194 — документация, 210–223 — условие):

```csharp
        /// <summary>
        /// Углы лица из кадра сенсора (S132, specs/player/trial-scene-players.md; правка правила T110n):
        /// faceBodyId задан и в кадре есть ключ faceBodyId — истинно, когда сцена привязывает лицо к этому
        /// телу (ключ faceBodyId рядом с углами ставит KinectPoseSource) и несёт faceTracked = true и
        /// конечные faceYawDeg и facePitchDeg (значения лежат как double, float или строка); кадр без
        /// пометки тела (старые записи) — прежнее правило: ровно один человек в кадре. faceBodyId не
        /// задан — то же прежнее правило. Иначе ложь и нули.
        /// Значения углов не меняются: без инверсии знаков и насыщения.
        /// </summary>
```

```csharp
            if (faceBodyId.HasValue && other.ContainsKey("faceBodyId"))
            {
                // S132: лицо должно быть привязано к телу игрока, сколько бы людей ни было в кадре.
                if (!TryReadFaceBodyId(other, faceBodyId.Value))
                {
                    return false;
                }
            }
            else if (frame.Users.Count != 1)
            {
                // Прежнее правило (номер не задан или кадр без пометки тела — записи до S132):
                // углы только при ровно одном человеке.
                return false;
            }
```

Остальной код метода, `TryReadFaceBodyId`, `TryReadAngle` и `TryGetUser` не менялись.

### 2. Факты `tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs`

Было фактов: 9. Стало: 10.

| Факт (после правки, строки) | Что проверяет | Изменён |
|---|---|---|
| `TwoUsers_FaceMarkedPlayer_True_SameValues` (69) | пометка своим телом, двое в кадре — истина, значения те же (double и float) | без изменений |
| `FaceMarkedOtherBody_False_Zeros` (83) | пометка чужим телом — ложь и нули | без изменений |
| `RecordingWithoutBodyMark_SingleUser_True_SameValues` (92) | запись без пометки, один человек, номер задан — истина, значения те же (пункт 1) | изменён (был `RecordingWithoutBodyMark_False_Zeros`: без пометки — ложь и нули) |
| `BodyMarkNotANumber_False_Zeros` (103) | нечисловая пометка — ложь и нули | без изменений |
| `NoBodyId_KeepsOneUserRule` (112) | номер не задан: один человек — истина, двое — ложь (правило T110n) | без изменений |
| `TryGetUser_MixesAnglesOnlyIntoPlayerBody` (127) | углы подмешиваются только телу игрока | без изменений |
| `TryGetUser_NoBodyId_SingleUserKeepsAngles` (144) | номер не задан, один человек — углы подмешаны | без изменений |
| `Replay_OldRecordingWithoutMark_SingleUser_True_SameValues` (156) | повтор старой записи, один человек, окно задало номер — углы прочитаны и подмешаны телу игрока (пункт 1, уровень сессии) | новый (замена) |
| `Replay_OldRecordingWithoutMark_TwoUsers_False_Zeros` (171) | повтор старой записи, двое в кадре — ложь и нули, грубый способ остаётся (NaN через `TryGetUser`) (пункт 2) | новый (замена) |
| `FaceBodyId_SourceWithoutSetting_DoesNotThrow` (191) | источник без настройки лица: номер выставляется | без изменений |

Замена по брифу: `Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays` (один человек без пометки — NaN) удалён, вместо него два факта пунктов 1–2. Построения кадров — только существующие помощники `MakeFrame`, `FaceDict`, `MakeSession`.

### 3. Сборка и тесты

- Сборка: `dotnet build C:/work/dancelab-wt/t132b/DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` — «Сборка успешно завершена», предупреждений 0, ошибок 0.
- Тесты одним вызовом: `dotnet test C:/work/dancelab-wt/t132b/DanceLab.sln -p:NuitrackNet=...` — не пройдено 0:
  - DanceLab.View.Tests: пройдено 595, пропущено 0, всего 595;
  - DanceLab.Core.Tests: пройдено 508, пропущено 2, всего 510;
  - DanceLab.Capture.Tests: пройдено 57, всего 57;
  - DanceLab.Voice.Tests: пройдено 9, пропущено 1, всего 10.
- `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement`: не падал, повтор не потребовался (оба результата — зелёные, повтор не был нужен).

### Не подтвердил

- Повтор по реальным записям владельца (в том числе «movements») с окном не запускался — по условию задачи это делает ведущий в основной папке; подтверждено только модульными тестами.
- Изменение числа фактов View.Tests до правки не зафиксировано отдельно (595 после правки против прежнего числа до правки не сравнивалось); сравнение вёл по файлу: было 9 фактов лица, стало 10.
