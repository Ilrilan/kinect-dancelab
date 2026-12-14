# E58: GhostCanvas и окно на новую связку кадра (T50)

Статус: в работе
Начало: 2026-11-24

## План
- [ ] GhostCanvas.cs: SetVideoBox -> SetFrame (пиксели в системе панели сцены)
- [ ] GhostCanvas.cs: ReferencePoseSize(out widthM, out heightM)
- [ ] MainWindow.cs: StepVideoFrame на SetFrame
- [ ] dotnet build DanceLab.sln — 0/0
- [ ] dotnet test tests/DanceLab.View.Tests — 39 зелёных
- [ ] dotnet test tests/DanceLab.Core.Tests — 64/64
- [ ] Пилоты: gHO ... tour-times 5.6 (exit=0), gWA ... tour-times 21.3 (exit=0)
- [ ] Таблица tour.tsv по gWA (9 камер: ghostTop, ghostLeft, ghostRight, winW, winH, curRootDx, ghostRootDx)

## Ход работы

- [x] GhostCanvas.cs: SetVideoBox -> SetFrame (рамка+обувь+корень в системе панели сцены), OnRender-фолбэк на SetFrame(false, 0,0,0,0,0,0, w, h, 1.0)
- [x] GhostCanvas.cs: ReferencePoseSize(out widthM, out heightM) — суставы Solve(reference, lengths, -groundShiftU) с радиусами капсул, купол HeadR*1.15*1.06, козырёк r=0; высота от y=0 (мин 0.3 -> HeightM), ширина вдоль экранной горизонтали (мин 0.05)
- [x] MainWindow.cs StepVideoFrame: обе ветки на SetFrame; rootX = NaN -> CenterX*kx
- Идёт: dotnet build DanceLab.sln
- [x] dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок
- [x] dotnet test tests/DanceLab.View.Tests — 43/43 зелёных (бриф ожидал 39; другой исполнитель параллельно доливает тесты T49, между двумя прогонами было 34 и 43 — все зелёные)
- [x] dotnet test tests/DanceLab.Core.Tests — 64/64
- Идут пилоты тура из tools/player_trial/bin/x64/Debug/net48
- [x] Пилот 1: gHO_sFM_cAll_d21_mHO1_ch16, tour-times 5.6, zooms 1 — exit=0, RESULT: PASS
- [x] Пилот 2: gWA_sFM_cAll_d25_mWA1_ch02, tour-times 21.3, zooms 1 — exit=0, RESULT: PASS; tour.tsv выведен ПМ в отчёт (c04/c05 — curRootDx пуст: ближайшего кадра cams.json нет)
- Статус: завершена, ожидает приёмки ПМ (снимки листов смотрит ПМ)
