# T56: прогон по всей длине, --scan (S49)

План:
- [x] A. TrialData.cs — LoadCameras и ReadSet (написан; LoadCameras проверяет ValueKind у t/root/bbox и конечность всех семи чисел, ReadSet бросает FileNotFoundException)
- [x] B. MainWindow.cs — LoadCamRoot заменён обёрткой над TrialData.LoadCameras (комментарий дополнен «разбор в TrialData.LoadCameras»); Program.RunTourSet — разбор списка через TrialData.ReadSet, проверка «файла нет» перед ним сохранена
- [x] C. Program.cs — Options: Scan, ScanWindowW = 617.667, ScanWindowH = 548.707; Parse: `--scan`, `--scan-window WxH` (regex + InvariantCulture, оба > 0); WithSeq переносит все три; Main: до `new Application()` ветка `opts.Scan != null → RunScan(opts)`; RunScan: root/outDir, список из --tour-set через TrialData.ReadSet (FileNotFoundException → scan.log «RESULT: FAIL: нет файла списка ...», код 1), иначе один --seq; zooms = TourZooms ?? {1.0}; вызов FrameScan.Run
- [x] D. FrameScan.cs — Run по (запись, камера, множитель): свежий FrameFollower, тики 1/30 с от 0 до конца трека, noData по допуску BboxWindowSec, margin/cut (< −0.5), fill, rootOut, capped (по follower.LastTarget.ZAutoTarget), персентили fill (индекс (int)Math.Round(p·(n−1)), пусто → 0); scan.tsv с шапкой, scan.log: первая строка window/video/zooms/records, строка params из FramingPlan (точный инвариантный формат, не «0.#» — иначе PadFraction 0.03 печатался как «0»), строка на запись по первому множителю (медиана fillP50 по камерам), итог RESULT + до 20 строк «seq/cam cut=N» (только zoom ≈ 1, допуск 1e-9); лог — один File.WriteAllLines в конце

Отступление от буквы брифа: `r.LastTarget` из брифа — Update возвращает кортеж (Zoom, PanX, PanY, Box), LastTarget — свойство follower; использовано `follower.LastTarget.ZAutoTarget` (тот же смысл: цель плана тика без слайдера).

Проверки (команды из C:\work\dancelab, вывод дословно):
1. `dotnet build DanceLab.sln` → «Сборка успешно завершена. Предупреждений: 0 Ошибок: 0».
   (Первая сборка: 5 ошибок в FrameScan.cs — r.LastTarget у кортежа и перегрузка File.WriteAllLines с CultureInfo; исправлено, пересборка чистая. Вторая правка: точный формат чисел в строках window/params лога; снова 0/0.)
2. `dotnet test tests/DanceLab.View.Tests` (без --no-build) → «не пройдено 0, пройдено 54, пропущено 0, всего 54, длительность 283 ms» (ожидалось 54 — совпало).
3. Пилот из `tools\player_trial\bin\x64\Debug\net48`:
   `./player_trial.exe --scan data/preview/scan-pilot --seq gBR_sFM_cAll_d04_mBR0_ch01 --tour-zooms 1,3`
   Код возврата: 0. Занял несколько секунд.

data/preview/scan-pilot/scan.log целиком:
```
scan: window 617.667x548.707, video 1920x1080, zooms 1,3, records 1
params: HeadPadRows 48, HandPadPx 70, PadFraction 0.03, HoldSec 0.5, ZoomInPerSec 0.35, ZoomOutPerSec 0.8, MaxAutoZoom 4
gBR_sFM_cAll_d04_mBR0_ch01: cameras 9, ticks 12707 (zoom 1), cut 0, fillP50-median 91.6%
RESULT: PASS
```

scan.tsv, первые 4 строки:
```
seq	cam	zoom	frames	noData	cut	minMarginPx	fillP10	fillP50	rootOut	capped
gBR_sFM_cAll_d04_mBR0_ch01	c01	1	1408	0	0	11.5	83.4	91.6	0	0
gBR_sFM_cAll_d04_mBR0_ch01	c01	3	1408	0	1408	-502.1	250.3	274.9	0	0
gBR_sFM_cAll_d04_mBR0_ch01	c02	1	1406	0	0	11.4	83.6	91.5	0	0
```

Итог пилота: PASS, cut на x1 = 0; на x3 cut = все тики (1408 у c01) — на множителе 3 рамка выйдет за окно, скан это фиксирует; вердикт считается только по x1 по спеке.

Картинки не читал; другие каталоги data не трогал; git не трогал.
Статус: завершено 2026-12-14.
