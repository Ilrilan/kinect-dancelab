# Критик: T67a-T67d (мерки, узнавание, профили, хранилище, ритуал)

1. [ ] BodyMeasures: константы, IsValid, FromPose (13 суставов), формулы
2. [ ] ArmElevationDeg, Median, Mean
3. [ ] UserProfile: MaxVersions, Create, With*, WithVersion, Restore
4. [ ] Нет рефлексии в Profiles/
5. [ ] ProfileStoreState: конструктор, CurrentId, Current, WithProfiles, WithCurrent, Empty
6. [ ] ProfileMatcher: KnownAt/SuggestAt, Similarity, Match
7. [ ] ProfileStore: FormatVersion, DefaultPath, Load, Save, формат
8. [ ] RitualTracker константы
9. [ ] RitualTracker.Update: кадр человека, Waiting, GraceSec, таймаут
10. [ ] RitualTracker.Update: фазы Settle/ArmsOut/ArmsUp/ArmsDown/Done
11. [ ] Покрытие тестами
12. [ ] dotnet build DanceLab.sln
13. [ ] dotnet test tests/DanceLab.Core.Tests
14. [ ] git status --short — область изменений
15. [ ] Спека и код говорят одно

## Прогресс 1 (код прочитан)
1. [x] подтверждено — BodyMeasures.cs:14 (HeadTopM=0.11), 49-50 (IsValid), 64-97 (13 суставов, null/Invalid→Invalid), 104-113 (формулы), 226-239 (угол от вертикали вниз)
2. [x] подтверждено — BodyMeasures.cs:158-177 (ArmElevationDeg, NaN при отсутствии), 119-152+208-215 (Median пораздельно, чётное — среднее двух средних, пусто→Invalid), 180-196 (Mean покомпонентно)
3. [x] подтверждено — UserProfile.cs:13 (MaxVersions=20), 44-54 (Create: GUID, пустые Versions, невалидный Reference, даты=аргумент), 92-105 (WithName/WithColor/WithLastUsed копируют), 108-122 (WithVersion: невалид→this, последние 20), 125-159 (Reference=среднее валидных), 60-90 (Restore сохраняет id/даты/версии)
4. [x] подтверждено — grep дал 0 строк (exit 1); ProfileStore.cs:199-210 собирает профиль только через UserProfile.Restore
5. [x] подтверждено — ProfileStoreState.cs:28 (копия списка), 49-57 (CurrentId null если нет профиля), 59-75 (Current по Id), 34-37 (WithProfiles через конструктор сохраняет валидный CurrentId), 40-43 (WithCurrent null/неизвестный→null), 46 (Empty)
6. [x] подтверждено — ProfileMatcher.cs:25,28 (0.50/0.15), 112-123 (вектор), 31,34 (0.04 и 0.030), 108 (exp(−d²/2)), 94-97 (невалид→0), 62-68 (пропуск невалидного Reference, строго >: первый при равенстве), 52-55,75 (пусто/невалид→null,0)
7. [x] подтверждено — ProfileStore.cs:17 (FormatVersion=1), 303-314 (DefaultPath от предка с DanceLab.sln + data/profiles/profiles.json), 39-43 (catch→Empty), 145-151 (профиль без поля→skip), 184-193 (версия без числа→skip), 58-78 (каталог, .tmp, File.Replace/Move), 25 (camelCase), 358-370 (yyyy-MM-ddTHH:mm:ssZ), 272-275 (NaN-версии не пишутся); currentId без профиля→null через ProfileStoreState
8. [x] подтверждено — RitualTracker.cs:71-98, все 10 констант равны
9. [x] подтверждено — RitualTracker.cs:162-175 (human: мерки+видимость+разница сторон), 191 (Waiting, прогресс 0), 181-189 (GraceSec затем Reset), 211-216 (таймаут, медиана стойки при >= MinMeasures, иначе null)
10. [x] подтверждено — RitualTracker.cs:224-238 (Settle), 242-267 (ArmsOut: 65..115, hold→счёт 1), 273-295 (ArmsUp: >=125, hold→2), 301-321 (ArmsDown: <=35, hold→3, Done), 242-246+273-275 (низкий после начала удержания→Settle, ReturnToSettle 343-351 обнуляет), 247-251 (до удержания ждёт), 354-360 (Freeze), 315-317 (Done: медианы), 146-154 (терминальные до Reset)
11. [x] подтверждено — ProfileTests.cs:85-293 (числа, углы 0/180, стороны, невалидная поза, медиана, Mean, Create+20 версий, Similarity: 210/222/233/235, Match 241-260, Restore 264-293); ProfileStoreTests.cs:33-74 (круг), 77-83 (нет файла), 86-101 (повреждённый+formatVersion 99), 104-129 (неизвестное поле), 132-160 (версия без поля), 163-185 (currentId без профиля), 188-203 (двойное сохранение, нет .tmp), 206-229 (WithCurrent/WithProfiles), 238-245 (DefaultPath); RitualTrackerTests.cs:71-116 (полный), 120-130 (раннее опускание), 134-166 (разница сторон), 170-178 (невалидная лодыжка), 182-201 (короткий пропуск), 205-248 (оба таймаута), 252-300 (терминальные+Reset), 304-325 (таймаут при одиночном пропуске), 329-345 (заморозка), 349-367 (ожидание в ArmsOut), 371-383 (плавный подъём 20/50/90)
12. [x] подтверждено — dotnet build DanceLab.sln: «Сборка успешно завершена. Предупреждений: 0. Ошибок: 0» (exit 0)
13. [x] подтверждено — dotnet test tests/DanceLab.Core.Tests (без --no-build): «не пройдено 0, пройдено 118, пропущено 0, всего 118» (exit 0)
14. [x] подтверждено — git status --short: M specs/player/trial-pre-game.md, ?? src/DanceLab.Core/Profiles/ (6 файлов), ?? три тест-файла, ?? T67c-ritual-tracker.md, ?? T67-critic.md; T67a/T67b отчёты уже закоммичены (в списке изменений их нет, ничего вне области)
15. [x] подтверждено — спека trial-pre-game.md:164,181-190,203-204,222,239 = код BodyMeasures.cs:14, RitualTracker.cs:71-98, ProfileMatcher.cs:25,28, UserProfile.cs:13, ProfileStore.cs:17; правила фаз спеки 249-252 = RitualTracker.cs:221-325

## Итог
Подтверждено: 15 из 15. Неверно или неточно: нет. Пропущено: нет.
