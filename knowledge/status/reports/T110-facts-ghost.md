# T110: факты кода про призраки на входе и в игре

Отчёт explorer T110, 19.12.2026, 15:10 МСК. Только чтение.

## 1. tools/player_trial/GhostCanvas.cs — API и механика рисования

Открытые методы/свойства (файл `tools/player_trial/GhostCanvas.cs`):
- `SetLengths(GhostLengths newLengths)` — GhostCanvas.cs:360-363; «Длины костей для прямой кинематики обоих призраков (проба: одинаковые до калибровки)» (комментарий :359). Поле `private GhostLengths lengths = GhostLengths.FromLeg(0.8);` — :337.
- `SetReference(CanonicalFrame frame)` — :365-368 (просто кладёт `reference`).
- `SetUser(CanonicalFrame? frame, double[]? deviationRad)` — :371-376; null — пользователя нет.
- `SetFrame(...)` — :390-405 (следящий кадр SceneFollower, для игрового экрана).
- `SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX)` — :413-420: «масштаб, линия пола и экранная ось корня заданы напрямую, цель камеры — корень позы эталона»; SceneFollower не вызывается.
- `SetGroundShift(double legUnits)` — :528-532: «поправка высоты корня эталона (S32), доли длины ноги».
- `ResetFrame()` — :535-539.
- Прочее: `ReferencePoseHeightM()` :426-430, `ReferencePoseWidthM()` :436-440, `ReferenceBounds()` :546+, `ReferenceRootX()` :674, `ReferenceRootY()` :684, `static ComputeGroundShift(CanonicalTrack)` :696-726, `static RootOf(CanonicalFrame, GhostLengths)` :868-874; свойства `CameraYawRad` :269, `ShowLabels` :280, `ShowFloor` :283, `ShowDirectionArrow` :286, `ScalePxPerM` :293, `FloorScreenY` :305, `ReferenceOpacity` :308, `HeadShiftXM` :311, `HeadShiftYM` :322.

Как рисуется кадр (OnRender :728-776):
- масштаб/центр одни на оба призрака: `var scale = sceneFrame.ScalePxPerM; ... var cx = sceneFrame.CenterScreenX; var cy = sceneFrame.FloorScreenY - (SceneCenterYm * scale);` — :751-758; запасной вид `scale = h / 3.2` :754.
- эталон: `DrawGhost(dc, reference, ReferenceColor, ReferenceSkin, null, ReferenceOpacity, cx, cy, scale, -groundShiftU, headShiftXM, headShiftYM)` — :766; цвет эталона `ReferenceColor = Color.FromRgb(0xB3, 0x9D, 0xDB)` (сиреневый) :127; пользователь: `DrawGhost(dc, user, UserBaseColor, UserSkin, userDeviation, 0.85, cx, cy, scale, 0.0)` — :771; цвет `UserBaseColor = Color.FromRgb(0xe0, 0xe0, 0xe0)` (серый) :130, прозрачность 0.85.

Длины костей: ОБА призрака рисуются ОДНИМ полем `lengths` холста. `DrawGhost` :976: `var l = lengths;` — не длины из позы. `Solve(f, l, rootShiftU, ...)` :916-964 откладывает кости по `len.*`: elbow `shL + (Bone(0) * len.UpperArm)` :951-954, knee `hipL + (Bone(4) * len.Thigh)` :955-958. `Bone(i)` берёт из позы только НАПРАВЛЕНИЕ кости (нормировка не важна — длина задаётся len), :938-942. Масштабирования позы пользователя под длины эталона в файле нет: grep по `Rescale|Fit|Normalize` даёт только `GhostVec.Normalized()` :91 (нормировка вектора).

Корень фигуры: `Solve` :944: `var root = RootOf(f, len) + (new GhostVec(0, (f.RootHeight + rootShiftU) * leg, 0));` — корень стоит там, где говорит ПОЗА (RootForward/RootSide/RootHeight в долях длины ноги, метры мира), у пользователя rootShiftU = 0, у эталона `-groundShiftU`. `RootOf` :868-874: `(fwdH * (f.RootForward * leg)) + (leftH * (f.RootSide * leg))` — горизонтальное смещение из позы. Канонизация пишет реальное положение: Canonicalizer.cs:209-215: `rootForward = Vec3.Dot(rootPos, fDir) / leg; rootSide = ...; rootHeight = (rootPos.Y - floorYm) / leg;`.
- эталон в статичном виде: цель камеры = корень эталона (`SetStaticView` :415-416 `RootOf(reference, lengths)`), т.е. эталон рисуется в (cx, FloorScreenY) точке корня; проекция `Project` :791-802 с перспективой `f = CameraDistanceM / (CameraDistanceM + pz)` :800 (`CameraDistanceM = 4.0` :251) — фигура дальше/ближе по z меняет видимый размер.

Параметры `SetStaticView(scalePxPerM, floorScreenY, centerScreenX)` — :413-420: масштаб (пикс/м), линия пола (px от верха холста), экранная X оси корня; создают `SceneFollower.Frame(scale, floorY, cx, root.X, root.Z)`.

GhostLengths: struct :11-56; поля UpperArm, LowerArm, Thigh, Shin, HalfShoulder, HalfHip, TorsoLen, NeckToHead, HeadR :24-32; `LegLength => Thigh + Shin` :34; `HeightM => Thigh + Shin + TorsoLen + NeckToHead + (2*HeadR)` :37; доли-константы ThighFrac=0.50, ShinFrac=0.50, UpperArmFrac=0.35, LowerArmFrac=0.28, HalfShoulderFrac=0.18, HalfHipFrac=0.10, TorsoFrac=0.50, NeckToHeadFrac=0.23, HeadRFrac=0.11 :14-22; `FromLeg(legM)` :40-55 — все кости как доли длины ноги.

## 2. Экран входа (ритуал «Три счёта»)

Создание сцены (`tools/player_trial/PreGameChrome.cs`):
- сетка экрана входа `loginScreen` — :1706-1716: 6 строк (17/10/25/10/25/13 Star), 2 колонки по 1 Star; комментарий :1707-1709 «слева сцена 420 на 520, справа блок состояния».
- `loginScene = new GhostCanvas { Width = 420, Height = 520, ShowLabels = false, ShowFloor = false, ShowDirectionArrow = false, CameraYawRad = 0, ... Margin = new Thickness(24) }` — :1718-1731; `loginScene.SetLengths(GhostLengths.FromLeg(0.85));` :1732; `loginScene.SetGroundShift(0);` :1733.
- рамка `loginSceneFrame` (Border, колонка 0, строка 1, RowSpan 5, `HorizontalAlignment.Left`, `VerticalAlignment.Center`) — :1734-1749.
- сцена входа вдвоём `loginDuoLeft/Center/Right` (ширины 180/240/180) — :1750-1791, каждому тоже `SetLengths(GhostLengths.FromLeg(0.85))` :1787-1791.

`SetRitualScene` (PreGameChrome.cs:2465-2476), полный код:
```
public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption)
{
    loginScene.SetReference(leader);
    loginScene.SetUser(user, null);
    loginScene.SetStaticView((520 * 0.84) / 1.9, 520 * 0.92, 210);
    leaderCount = count;
    leaderCaption = caption;
    if (CurrentScreen == PreGameScreen.Login)
    {
        UpdateLogin();
    }
}
```
- вид: масштаб `(520*0.84)/1.9 ≈ 229.9` пикс/м (рост фигуры 1.9 м в 84% высоты холста 520), пол `520*0.92 = 477.6`, ось корня `210` (чуть левее центра 210 = половина 420).
- длины костей: ОДНИ `loginScene.SetLengths(FromLeg(0.85))` :1732 — эталон и человек рисуются одинаковыми длинами (в `Solve` один `len` на оба). Сдвига корня одной из фигур нет (`SetGroundShift(0)` :1733; у пользователя rootShiftU=0 в DrawGhost :771). Корни у фигур разные, если поза человека стоит не в (0,0): у руководителя `RootForward=0, RootSide=0, RootHeight=0.98` (RitualLeader.cs:60, RootHeightM=0.98 :22), у человека — реальные RootForward/RootSide/RootHeight из `ToCanonical` (Canonicalizer.cs:209-215).

Вызовы в `tools/player_trial/MainWindow.cs`:
- сброс входа: `preGame.SetRitualScene(RitualLeader.PoseAt(0), null, 0, string.Empty);` — :4567 (человека нет).
- тик ритуала: :5684 `preGame.SetRitualScene(RitualLeader.PoseAt(leaderT), userFrame, count, caption);` где `userFrame = Canonicalizer.ToCanonical(pose, null, 0.85, floor)` — :5649 (длина ноги фиксированная 0.85, пол `floor` из сцены сенсора :5624). `pose` — живая поза сенсора `s.TryGetUser(userId, out var live, ...)` :5634-5637 или демо `RitualDemo.PoseAt(leaderT)` :5615. Приведения к длинам эталона нет — только канонизация.
- руководитель: `RitualLeader.PoseAt(tSec)` (src/DanceLab.Core/Profiles/RitualLeader.cs:25-61) — синтетические кадры, кости — единичные направления, `RootHeightM = 0.98` :22, heading π :60.

## 3. Призрак игрока в игре

- `ghost.SetUser(userFrame, covered ? comparison.BoneDeviationRad : null);` — MainWindow.cs:3901 (основной игровой тик). `null,null` — :2793, :3888 (в показе S106), :3973, :9451.
- кадр игрока строит `StepUserBody(...)` :3884 (личное состояние soloBody, пол, канонизация, оценка); внутри тот же `Canonicalizer.ToCanonical`.
- `secondGhost.SetUser` и `tutorialScene.SetUser` в MainWindow.cs НЕ вызываются (grep по всем файлам tools/player_trial: второй вид использует тот же userFrame через DrawGhost второго вида? — точнее: grep нашёл только `ghost.SetUser` и `zoneGhost.SetUser`; `tutorialScene` в PreGameChrome.cs:1909 получает `SetLengths(FromLeg(0.85))`).

Длины призрака игрока:
- старт: `private GhostLengths ghostLen = GhostLengths.FromLeg(0.8);` — :999.
- при загрузке трека: `ghostLen = GhostLengths.FromLeg(track.LegLengthM); ghost.SetLengths(ghostLen); secondGhost.SetLengths(ghostLen);` — :2804-2806; то же при сбросе :4020-4021.
- после калибровки человека: :4091-4098 «соло: длины призрака следуют за калибровкой человека»: `ghostLen = GhostLengths.FromLeg(body.CalibLegM); ghostLen.UpperArm = uArm > 0 ? uArm : ...; ghost.SetLengths(ghostLen);` — т.е. ПОСЛЕ калибровки призрак (эталон и пользователь — одни длины холста) рисуется длинами костей ЧЕЛОВЕКА. Калибровка: `CollectCalibration` :4026-4100, медианы длин конечностей реконструктора :4064-4067, `body.CalibLegM = thigh + shin` :4080.
- зоны: `zoneGhostLeft.SetLengths(ghostLen); zoneGhostRight.SetLengths(ghostLen);` — :6537-6538 (пропорции как у центрального). `zoneGhostLeft/Right.SetUser(null,null)` :6498-6499, :6526-6527; демо-кадры игроков в зоны подаёт `zoneGhost.SetUser(frame, deviation)` :6603 (внутри общего кода зон).

Функции ядра про длины костей (src/DanceLab.Core):
- `Canonicalizer.ToCanonical(ReconstructedPose, boneLengths, legLengthM, floorYm, heading)` — Canonical/Canonicalizer.cs:56-218: канонизация, корень в долях длины ноги :209-215, `LegLength(legLengthM, boneLengths)` :220-237 (приоритет явно заданной длины ноги, иначе медиана ног из boneLengths, иначе ArgumentException). Масштабирования позы под эталон НЕТ.
- `PoseReconstructor.SetBoneLengths(string limb, double upper, double lower)` — Reconstruction/PoseReconstructor.cs:82; свойство `BoneLengths` :64.
- `StopPoseDemo` использует `Canonicalizer.ToCanonical(new ReconstructedPose(0, joints), null, legM, 0.0)` — Canonical/StopPoseDemo.cs:47.
- Имен Rescale/Reroot/SkeletonScale/FitBones/WithLengths/NormalizeScale в src/DanceLab.Core grep не нашёл (искал по каталогам Canonical, Reconstruction, Gestures, Profiles).

`GhostLengths` — struct в GhostCanvas.cs:11-56 (см. раздел 1); `FromLeg(legM)` :40-55.

## 5. Состояния снимков входа и файлы

MainWindow.cs, обработка `--game-state` (:3179-3188 собирают preGameState):
- `login` :3281-3285 — «экран входа, ждём человека», просто `ShowLogin()`.
- `login-count`, `login-known`, `login-new`, `login-timeout`, `login-timeout-new`, `ritual-timeout`, `login-remeasure` :3286-3321 — демо-прогон ритуала шагом 1/30 (limit 4.0/6.0/8.5 с :3304), `ritualDemoStand` для таймаутов :3294-3295, `login-remeasure` включает `remeasureProfileId` на профиль «Демо» :3296-3300, снимок на середине счёта 1 :3308-3312, после — `ritualFrozen = true` :3320.
- `login-duo` :3401+, `login-duo-result` :3420+ (вдвоём, T107).

Файлы `data/preview/pre-game/` (только login*, размер в байтах, ls -la):
- login.png 96405; login-count.png 105793; login-known.png 97903; login-live.png 90528; login-new.png 108163; login-remeasure.png 103627; login-timeout.png 102804; login-timeout-new.png 107773; login-duo.png 90972; login-duo-result.png 113685.

## 6. Мерки игрока

- `StanceMeasures()` — src/DanceLab.Core/Profiles/RitualDemo.cs:47-50: `BodyMeasures.FromPose(PoseAt(0), FloorYm)` (мерки демо-человека). Реальные мерки живого человека считает `BodyMeasures.FromPose(ReconstructedPose, floorYm)` — src/DanceLab.Core/Profiles/BodyMeasures.cs:57-117: рост (`head.Y - floorYm + HeadTopM`, HeadTopM=0.11 :14), `ShoulderM`, `HipM`, `ArmM`, `LegM` (бедро+голень, среднее по сторонам :110-111), `TorsoM`, `ShoulderElevDeg`; медианы — `BodyMeasures.Median` :120-153.
- Профиль: `UserProfile` — src/DanceLab.Core/Profiles/UserProfile.cs: поля Id :16, Name :18, ColorHex :20, CreatedUtc :22, LastUsedUtc :24, TutorialDoneUtc :27, `IReadOnlyList<BodyMeasures> Versions` :30, `BodyMeasures Reference` :33 (эталонные мерки). Рост и длины костей хранятся именно внутри BodyMeasures (HeightM, LegM и т.д.).
- Использование кроме узнавания: `ProfileLegM()` — MainWindow.cs:6689-6693 «Длина ноги до собственной калибровки (S61): из текущего профиля, иначе из эталона» — подаётся в `StepUserBody` :3884 как legLengthM для канонизации. Запись мерок входа: `LoginMeasures()` :6696-6701, `profile.WithVersion(login)` :2206-2208, запись в ритуале :4627+, :5699+.

## 4. Спеки

### specs/player/trial-ghost-sides.md
- Заголовок: «Стороны призрака цветом» (строка 1); Status: realisation (строка 3); Parent: index.md, trial.md (S20, S27, S43) (строка 4).
- Сценарии (по одной строке): S1 (строка 9) — лево синее, право янтарное, действует везде, где рисует один `GhostCanvas`: игровой экран, карточка записи, миниатюры библиотеки, экран входа, обучение; S2 (11) — перед/зад различаются по-прежнему (trial.md S20); S3 (13) — центр фигуры без цвета стороны, у эталона сиреневые голова/туловище/стрелка; S4 (15) — различимы с одного взгляда в любом ракурсе; S5 (17) — краска отклонений читается по-прежнему, слои сторон у пользователя полупрозрачны (0,75).
- Про размеры/длины костей в файле ничего нет (grep «размер|длина кост|масштаб» — только про цвета и прозрачность).

### specs/player/trial-pre-game.md
- :322 «Компоновка (токены `GameStyle`, окно 1264 на 705)».
- :325 «Вход: слева сцена 420 на 520 с призраком-руководителем и силуэтом человека; справа блок состояния: строка-приглашение «Встаньте перед сенсором и повторяйте за призраком», крупная цифра счёта (96)...».
- :331 «Сцена входа: ... силуэт человека: поза сенсора, как призрак пользователя в пробе; рост фигуры вписан в высоту сцены с полями 8 процентов».
- :332 «Сцена входа рисуется одним `GhostCanvas`: призрак-руководитель как эталон (синий), силуэт человека как призрак пользователя (серый), без пола, сетки и подписей; статичный вид: фигура ростом 1.9 метра вписана в высоту сцены с полями 8 процентов, пол на 92 процентах высоты, камера на корне призрака; сцена обёрнута в рамку (`PanelBorder`, радиус 14, отступ 12); длины костей `GhostLengths.FromLeg(0.85)`».
- :333 «Призрак-руководитель ... синтетические кадры `PoseAt(tSec)` ... `StepAt(tSec)` даёт номер счёта».
- :334 «Демо-человек (`RitualDemo.cs`) ... `StanceMeasures()` даёт мерки стойки».
- :335 «Правая часть входа по состоянию: человека нет: приглашение «Встаньте перед сенсором и повторяйте за призраком»...».
- :61 «Мерки тела для узнавания: рост, ширина плеч и таза, длины рук, ног и торса ... длина ног из профиля становится начальной калибровкой оценки трека, пока собственная калибровка окна не собрана (T18)».
- :254 «Узнавание: вектор из шести чисел (рост и пять отношений к росту ...); масштабы (0.04 метра, 0.030, ...)».

### specs/core/canonical-pose.md
- :12 S1 «Эти величины не зависят от масштаба тела, положения в комнате и поворота танцора» (поза на кадр — направления костей).
- :28 S9 «Расстояния нормируются на длину ног профиля (бедро плюс голень), поэтому шаг и высота прыжка сравниваются в долях длины ноги».
- :24 S7 «Параметры нормализации берутся из калибровки профиля и в течение сессии не пересчитываются».
- :36 S13 — пол и корень эталона (масштаб последовательности SMPL).
- Слов «LegLength» в файле нет.

### specs/player/trial.md
- :22 S3 «Сцена показывает двух призраков: эталон-призрак по канонической позе эталона, приведённый к пропорциям пользователя по длинам костей, и призрак пользователя по живому сенсору».
- :28 S6 «Сравнение не зависит от роста, пропорций и положения в комнаты... перемещение корня в долях длины ноги».
- :186 контракт «Длины костей пользователя для эталон-призрака и нормировки корня: медиана по первым секундам живого скелета, до этого призрак эталона в длинах эталона».
- :163 «`CanonicalTrack`: `Fps`, `LegLengthM`, кадры».
- :125 S47 «Размер призрака соответствует танцору в текущей позе: масштаб сцены и линия пола считаются по рамке текущего кадра танцора...» (про масштаб сцены, не кости).
- :44 S44, :101 — призрак целиком в панели, масштаб по габариту позы.

### specs/player/trial-dance-flow.md
- Слов «призрак пользователя», «скелет игрока», «силуэт», «пропорц», «длин кост» — не нашёл (grep по файлу пуст); файл про остановку позой, ожидание начальной позы и показ перед прохождением.

### specs/player/trial-labels.md
- :182 «Профиль без мерок | Мерок нет: пройдите вход с ритуалом | Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком».
- :214 «Экран ожидания | «Встаньте, как призрак» | планшет по центру игрового экрана... призрак эталона в позе первого движения».
- :153 «Вход вдвоём ... заголовок «Вход вдвоём: повторяйте за призраком оба»».
- Отдельной надписи «Эталон» (как подписи призрака) в словаре нет: grep «Эталон» находит только «Ракурсы эталона» (:200-210) и «эталона» в текстах прочих строк.

## Неверно/неточно (сверка с брифом)

- Брифт ссылался на «PreGameChrome.cs около 2885-2920» для `tutorialScene.SetStaticView((520 * 0.84) / 1.9, 520 * 0.92, 210)` — подтверждено, но это метод `ShowTutorial` (экран ОБУЧЕНИЯ, PreGameChrome.cs:2883-2898: SetReference/SetUser/SetStaticView на :2896-2898), а не экран входа. Для входа тот же вызов — в `SetRitualScene` (:2469). У `tutorialScene` тоже `SetLengths(FromLeg(0.85))` и `SetGroundShift(0)` (:1909-1910).
- Спека pre-game :332 называет эталона «синий», а в коде `ReferenceColor = FromRgb(0xB3,0x9D,0xDB)` — сиреневый (GhostCanvas.cs:127; trial-ghost-sides S3 :13 тоже называет его сиреневым). Цвет пользователя серый `0xe0e0e0` :130.

## Пропущено (не искал по ограничениям)

- Картинки `data/preview/pre-game/login*.png` не открывал (только список с размерами — раздел 5).
- `data/profiles`, `data/scene/scene.json`, `credentials.json` — не трогал по запрету.
- Вне перечисленных файлов примеры использования не искал: `secondGhost` и `tutorialScene` смотрел только в PreGameChrome.cs/MainWindow.cs (grep `SetUser` по tools/player_trial: `secondGhost.SetUser` не встречается — второй вид, вероятно, рисует тот же userFrame другим механизмом; деталей не добывал — вне бюджета).
- Прогон сборки/тестов/ exe не выполнял по запрету.
