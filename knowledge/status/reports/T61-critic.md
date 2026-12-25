# T61, T61b, T62: критик доведений по туру run3
Статус: в работе

1. ✅ — SceneFollower.cs:147 возвращает Frame(scalePxPerM, floorScreenY, centerScreenX, rootXm, rootZm) без сглаживания цели; полей linkAXm/linkAZm/linkBXm/linkBZm/hasTarget нет (grep — 0 вхождений); Reset = только hasView=false (строки 45-48); gain = Math.Min(0.5, 0.2*sliderZoom) со зажимом слайдера 1..3 (строка 73), сглаживаются только scaleSmoothed/floorSmoothed (строки 128-129).
2. ✅ — SceneFollowerTests.cs:238 CameraTarget_StaysOnGhostRootEveryTick; grep по TwoSerialLinks_IndependentRecomputation и HigherZoomConvergesFaster — 0 вхождений.
3. ✅ — FramingPlan.cs: два прохода (строки 99-107 видимые рамки, 113-150 объединение); сосед через if (i>0) / if (i<n-1) (строки 119, 127); MinVisiblePx строка 141; boxLeft/boxTop/boxRight/boxBottom (137-140) и спрос зума (147-148) из объединённой рамки.
4. ✅ — FramingPlanTests.cs:188 VisibleBox_UnionWithNeighbourDetections; трек из трёх кадров с bbox (100,100,200,400),(600,100,700,400),(100,100,200,400) (строки 194-196); Assert left=100-HandPadPx, right=700+HandPadPx для всех трёх (строки 206-207).
5. ✅ — FrameFollower.cs: пустой трек false (190-193); IndexOfNearest (195); f зажат 0..1 (235-237); края линейные (238-241); корень оба/один/NaN (244-261); один сосед — крайнее (220-230); одно обнаружение — его рамка (209-218).
6. ✅ — FrameFollower.cs: шаг 2 прежний (426-437); TryGetMoment сразу после шага 2 (439-441); шаг 6 visLeft/visRight/visTop/visBottom/rootU из m*/momentRootU (467-471); шаг 10 cur*/rootX из m*/rootU (514-526); зум plan.Zoom(i) (445), plan.Box(i) (453), box/bottom/feetY из TryGetBox (510-516).
7. ✅ — FrameFollowerTests.cs:537 Moment_InterpolatedBetweenDetections; :574 RootX_FollowsInterpolatedRoot; :496 ScreenBox_UnionAndCurrentBySameMapping ожидает значения момента (t=0.9, f=0.375: CurLeft 650, CurRight 750, RootX 700, строки 500-527).
8. ✅ — FrameScan.cs:120 TryGetMoment для истины и корня; пропуск по FrameFollower.BboxWindowSec (109-115); строка «истина: рамка, интерполированная между обнаружениями» в params scan.log (строка 50); grep prevIdx — 0 вхождений.
9. ✅ — MainWindow.cs:2559 Task<int>; без видео 0 (2561-2564); снимок до перемотки и хеш (2566-2567); цикл <2000 мс с Task.Delay(250) (2571-2579); break при первом отличном хеше (2575-2578); ImageHash: Bgra32 (2592-2595), FNV-1a по каждому 4-му байту (2601-2607), исключение -> 0 (2610-2613); в цикле по камерам при waited>750 строка «кадр ждал ... мс (cam, t=...)» (2475-2479).
10. ✅ — specs/player/player.md:80 S34 «не дольше 2 секунд»; :321 «не дольше 2000 мс»; :341 правило 1 — объединение с рамками соседних обнаружений i-1 и i+1, если они есть; :318 подраздел «Доведения по туру run3» описывает TryGetMoment (интерполяция, крайнее у концов, корень оба/один/NaN, false для пустого).
11. ✅ — dotnet build DanceLab.sln: «Предупреждений: 0», «Ошибок: 0».
12. ✅ — dotnet test tests/DanceLab.View.Tests: «не пройдено 0, пройдено 56, всего 56»; dotnet test tests/DanceLab.Core.Tests: «не пройдено 0, пройдено 64, всего 64».
13. ✅ — скан завершился с кодом 0; tail -3 scan.log: «RESULT: PASS»; awk 'NR>1 && $3==1 && $6>0' scan.tsv | wc -l → 0.
14. ✅ — тур завершился с кодом 0; tail -2 tour.log: «RESULT: PASS»; sheet = 5; «кадр ждал» = 0.
15. ❌ — awk по столбцам 32 (curRootDx) и 33 (ghostRootDx, сверены с заголовком tsv) даёт три наибольших: 8.377, 23.172, 46.314; 46.314 > 30. Уточнение: 23.172 (c05, t=24.6) и 46.314 (c07, t=4.9) — строки с пустым curRootDx (корень момента NaN, 7 из 45 строк), awk читает пустое как 0 и разрыв равен |ghostRootDx|; среди 38 строк с непустым curRootDx максимум 8.377 (c01, t=24.6) ≤ 30. Как сформулирован чек-лист (команда и «все три не больше 30») — не подтвердил.
16. ✅ — tail -1 trial-regress-media.log: «RESULT: PASS»; tail -1 trial-regress-ui.log: «RESULT: PASS»; запуски по очереди, перед каждым tasklist без player_trial.

Итог: 15 из 16

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16.

Неверно или неточно: —

Пропущено: 15 — расхождение корня: три наибольших 8.377 / 23.172 / 46.314, третий больше 30; оба превышения 30 — строки с пустым curRootDx (корень NaN), где awk считает пустое нулём; на строках с конечным корнем максимум 8.377.

Статус: завершено
