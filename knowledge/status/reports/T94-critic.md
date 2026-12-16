# Отчёт критика T94

1: ✅ подтверждено — export_one(..., write=True): canonical_export.py:278; запись canonical.json/cams.json и os.makedirs(out_dir) только внутри `if write:` (canonical_export.py:475-492); расчёт и словарь сводки прежние (canonical_export.py:494-540); прежние вызовы write не передают (умолчание True): batch — canonical_export.py:612, одиночный — canonical_export.py:798; диф с old_export.py меняет только сигнатуру, докстринг и блок записи (267c278, 271a283,285, 461,476c475,492), run_batch не тронут.
2: ✅ подтверждено — --catalog третий член add_mutually_exclusive_group вместе с --seq и --batch (canonical_export.py:763-769); run_catalog обходит keypoints3d, пропускает неподходящие имена, группирует по первым четырём частям (canonical_export.py:674-680); CATALOG_NAME_RE = ^(g[A-Z]{2})_(s[BF]M)_cAll_(d\d+)_(m[A-Z]{2}\d)_ch(\d+)$ (canonical_export.py:162).
3: ✅ подтверждено — при наличии файла движения источник smpl, берётся min по (int(номер ch), имя) (canonical_export.py:690-696).
4: ✅ подтверждено — иначе coco: export_one(seq, "coco", args, repo, verbose=False, write=False) в try/except на каждого кандидата, ошибка не останавливает остальные (canonical_export.py:699-705); выбор min по (headingJumpFrames + boneJumpFrames + 100*floorFlag, затем maxDHeadingDeg + maxDBoneDeg, затем имя) (canonical_export.py:710-713); ни один не удался — исполнение в пропущенные (canonical_export.py:706-708).
5: ✅ подтверждено — строка f"{seq} {g} {basic|advanced} m{mb[3:]} {source}" (canonical_export.py:728-729); порядок: CATALOG_GENRES = JB,BR,WA,JS,KR,LH,LO,PO,MH,HO (canonical_export.py:160), basic раньше advanced, номер связки и танцора как числа (canonical_export.py:719-722); пример строки моего прогона: "gJB_sBM_cAll_d07_mJB0_ch01 gJB basic m0 smpl".
6: ✅ подтверждено — заголовок — комментарии: назначение со ссылкой на specs/player/trial-catalog.md, дата сборки, правило одной строкой, итоги (canonical_export.py:735-745); return 1 if skipped else 0 (canonical_export.py:758); в моём прогоне EXIT=0 при «пропущено 0».
7: ✅ подтверждено — самостоятельный прогон (~8 мин, до конца): stdout «итог: исполнений 298, basic 120, advanced 178, smpl 145, coco 153, пропущено 0», EXIT=0; 298 строк без # моего critic-catalog.txt построчно и в порядке равны 298 строкам без # specs/player/game-catalog.txt (LINES_EQUAL).
8: ✅ подтверждено — specs/player/trial-set.txt: 60 строк без #, все 60 первых токенов есть первыми токенами каталога (missing 0).
9: ✅ подтверждено — 4 прогона (старая old_export.py и новая версии × записи gLO_sBM_cAll_d14_mLO5_ch01 и gLO_sFM_cAll_d13_mLO1_ch02 --source coco, вывод в critic_old/critic_new) — коды возврата 0; SHA-256 по certutil совпали попарно: MATCH по canonical.json и cams.json обеих записей.
10: ✅ подтверждено — git status --short: из кода изменён только tools/aist_import/canonical_export.py (M) и создан specs/player/game-catalog.txt (??); прочие изменённые (tools/player_trial/MainWindow.cs, Program.cs, спеки, STATUS, отчёты) — как в чек-листе, другие задачи.
11: ✅ подтверждено — git log -1 --format=%h = d084dcf.

Полный прогон: canonical_export.py --catalog (фоновый, до конца) — 298/120/178/145/153, пропущено 0, код 0; 4 прогона --seq старой и новой версии — коды 0, хеши SHA-256 совпали. dotnet build/test и окна не запускались (запрет брифа).

Счёт: 11 из 11. Дефектов нет.
