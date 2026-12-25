# T54b-1: следящий кадр по плану (S48)

План:
- [x] Прочитать спеку specs/player/player.md (раздел «Кадрирование по плану трека (S48, S49)») и FramingPlan.cs, текущие FrameFollower.cs и FrameFollowerTests.cs
- Проверено: HeadShiftFrac/EdgeZoomHeadroom/MaxTotalZoom вне двух правимых файлов не используются (SceneFollower — AutoZoomFallback, FramingPlan — ShoePadRows, MainWindow — конструктор/Reset/Update/LastTarget: сигнатуры не меняются).
- [x] A. CamTrack: IndexOfNearest → public + XML; добавить RootU(int)
- [x] B. FrameFollower: константы (добавить CentreGainAtSlider1, удалить HeadShiftFrac, EdgeZoomHeadroom), MaxTotalZoom = 12.0
- [x] B. Поля: кеш планов Dictionary<string, FramingPlan> + размеры; выход последнего тика (hasOutput, lastZoom, lastPanX, lastPanY, lastBox); сглаженный центр (hasCentre, centreU, centreV); удалить smoothed*-поля
- [x] B. GetPlan — закрытый метод кеша планов
- [x] B. Reset: hasCentre = false, hasOutput = false, кеш планов не чистится
- [x] B. Update: новый алгоритм по шагам 1-12 брифа; TryGetNearestFrame удалён, TryGetAutoFrame оставлен; XML-комментарии переписаны
- [x] Тесты: удалены 16 устаревших тестов + помощники ZoomTarget, Converge, Lag; оставлены 7 тестов и помощники Tick, SingleCam, RoundedTimesTrack; комментарий над классом обновлен
- [ ] dotnet build src/DanceLab.View/DanceLab.View.csproj — 0 ошибок, 0 предупреждений
- [x] dotnet build src/DanceLab.View/DanceLab.View.csproj — 0 ошибок, 0 предупреждений
- [x] dotnet build DanceLab.sln — 0 ошибок, 0 предупреждений
- [x] dotnet test tests/DanceLab.View.Tests — 43 всего, 42 зелёные, 1 красный (LastTarget_MissingCamera_ZAutoTargetIsFallback: бриф задаёт MaxPan=0 в запасном виде, тест ожидает формулу от зума = 192; тест не удалял, по брифу останавливаюсь — новые тесты пишет следующая задача)

Статус: задача остановлена по правилу брифа о красном оставшемся тесте. Файлы: src/DanceLab.View/FrameFollower.cs, tests/DanceLab.View.Tests/FrameFollowerTests.cs (только эти два, как в брифе). git не трогал.

Результаты проверок (дословно):

1. `dotnet build src/DanceLab.View/DanceLab.View.csproj`:
```
Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0
```
2. `dotnet build DanceLab.sln`:
```
Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0
```
3. `dotnet test tests/DanceLab.View.Tests`:
```
Не пройден DanceLab.View.Tests.FrameFollowerTests.LastTarget_MissingCamera_ZAutoTargetIsFallback [2 ms]
  Сообщение об ошибке:
   Assert.Equal() Failure: Values are not within 12 decimal places
Expected: 192 (rounded from 192)
Actual:   0 (rounded from 0)
  Трассировка стека:
   в DanceLab.View.Tests.FrameFollowerTests.LastTarget_MissingCamera_ZAutoTargetIsFallback() в C:\work\dancelab\tests\DanceLab.View.Tests\FrameFollowerTests.cs:строка 114

Не пройдено: 1, пройдено: 42, пропущено: 0, всего: 43, длительность: 138 ms - DanceLab.View.Tests.dll (net48)
```

Красный оставленный тест (по брифу: не удалять, записать, остановиться):

- **LastTarget_MissingCamera_ZAutoTargetIsFallback** — противоречие брифа и старого теста в запасном виде. Бриф (шаг 1 алгоритма Update): `LastTarget = new FrameTarget(AutoZoomFallback, 0, 0)` — MaxPanX/MaxPanY = 0. Тест (строки 113-114) ожидает от MaxPanX/MaxPanY формулу от возвращённого зума: `max(0, (1.6·1·640 − 640)/2) = 192`. Новые тесты на новый контракт — задача T54b-2.
