# Отчёт критика T97-T100

Проверка независимая: код прочитан, проверки перезапущены из корня репозитория
(tools/aist_import/.venv/Scripts/python.exe, -I, скрипты и выводы — в
C:/Users/ilril/AppData/Local/Temp/pg_t94_check/critic/).

1: подтверждено — build_track с keyword-only video/floor_global/sole_offset_cm:
canonical_export.py:278-279; возврат словаря result, summary, frames, leg_len,
floor_p2, floor_y, floor_flag, lengths, neck, root, P, idx, solve_p99,
solve_max, bones_out_dev: 472-488; export_one читает источник (515-563), зовёт
build_track (565), пишет файлы (569-586), прежний контрольный вывод (605-641);
write=False: обе записи под `if write:` (570; в старой версии old_export.py:476
так же), вызов каталога verbose=False, write=False (765).
2: подтверждено — 4 запуска с абсолютными путями, PYTHONPATH=tools/aist_import,
вывод в critic/old|new|old_c|new_c, rc=0 у всех; SHA-256 попарно равны:
gLO_sBM_cAll_d14_mLO5_ch01 canonical 61e86a7b…, cams c121f31b…;
gLO_sFM_cAll_d13_mLO1_ch02 (--source coco) canonical 80298a80…, cams 6f995c7b….
3: подтверждено — finedance_export.py: gs+rot6_to_matrices по первым двум
СТРОКАМ (99-112); 22 сустава -> rotvec, 22 и 23 нули (136-139); корень x100
(140); smpl_fk.joints_world(J, parents, poses, trans_cm, 100.0) (147); сетка
60: чётные idx кадры источника, нечётные середины, idx = arange(0, 2N-1) =
0..2N-2 (150-153); P[:, 5:17] из SMPL_TO_COCO (156), голова smpl_fk.HEAD=15
(smpl_fk.py:34), корень PELVIS=0 (smpl_fk.py:24) (157-158); build_track(…,
"finedance", video="", floor_global=False) (161-162); пишется только
canonical.json (164-167).
4: подтверждено — скриптом check1.py: строк без # ровно 203; счёт BR 13, JS 21,
LO 3, PO 21, MH 18, UR 6, KP 35, MX 10, CC 48, CF 28 — точь-в-точь; порядок
стилей BR,JS,LO,PO,MH,UR,KP,MX,CC,CF = порядок словаря
specs/player/trial-labels.md:99-117 (JB…CA, фильтрованный); токен
music=data/finedance/extracted/finedance/music_wav/<номер>.wav у всех 203,
все 203 wav существуют; название непустое у всех (прочерк "-"
предусмотрен); нумерация m<i> с единицы внутри стиля, нарушений 0.
5: подтверждено — fd*.canonical.json 203 файлов; batch-summary-finedance.tsv
203 строки данных; fd001, fd041, fd211 (check1.py): formatVersion 2, в каждом
кадре 8 костей, torso.roll, basis 9, root 4, шаг t = 1/60 (макс |dt-1/60|
<= 0.0002); медианная высота таза 90.6 / 93.7 / 90.6 см (70-110);
solveErrP99Deg 0.007 < 0.05 (из tsv); разброс длины каждой из 8 костей по
независимому FK из motion-npy: макс 0.911% (fd041 lArmR) < 1%.
6: подтверждено — motorica_export.py: End Site и End site (136-137); каналы в
порядке строки, col = n_channels (142-148); матрица сустава — произведение
поворотов в порядке каналов, первый первым (175-207, комментарий и R = R@o);
G = G_родителя @ R (242); P = P_родителя + G_родителя @ t, t = каналы
положения иначе OFFSET (229-243); корень — свои каналы (238-240); все 14 имён
в NEEDED (77-79); чётные кадры -> сетка 60, idx = позиции сетки (288-291);
sole = 6.4 * нога_файла / (нога_модели * 100) (300); build_track(…,
"motorica", video="", floor_global=False, sole_offset_cm=sole) (302-304);
пишется только canonical.json (305-308).
7: подтверждено — строк без # ровно 121; KR 8, LH 31, LO 6, PO 17, JZ 16,
CH 17, TP 4, CA 22 — точь-в-точь; порядок KR,LH,LO,PO,JZ,CH,TP,CA (словарь
trial-labels.md, фильтрованный; спека import-motorica.md:79); music= ровно
в 74 строках, все файлы существуют; песня или "-" у всех; нумерация с единицы,
нарушений 0.
8: подтверждено — kth*.canonical.json 121; batch-summary-motorica.tsv 121
строка; три танца из каталога: kthstreet_gKR_sFM_cAll_d01_mKR1_ch01 (ширина
кадра BVH 156, End site есть), kthjazz_gTP_sFM_sngl_d01_010 (306),
kthmisc_gCA_sFM_cAll_d01_mCA_ch0; проверки п.5 — все ок (медианная высота
74.0 / 79.1 / 77.8 см, solveErrP99Deg 0.007); собственный разбор BVH + FK:
разбросы 8 костей < 1% (макс 0.366% у gTP), legLengthCm совпал с пересчётом
(76.3 у всех трёх); первый кадр: плечи 32.2 / 32.4 / 31.5 см (25-50), бёдра
19.0 / 19.0 / 19.0 см (10-35).
9: подтверждено — import-finedance.log: «итог: записей 203, выведено 203, не
удалось 0» (точная строка); в разделе музыки ровно 7: fd041, fd043, fd052,
fd053, fd059, fd130, fd131; раздел frames: 203 строки, разница метка/движение
== 1 во всех, > 1 — ни одной. import-motorica.log: «итог: записей 121,
выведено 121, не удалось 0»; «танцы с музыкой: 74» + список 74; «кандидат по
номеру, без сцепки: 15» + список; «без музыки: 32», состав gCA 22 (весь
Свободный стиль) + gJZ 4 + gCH 5 + gLO 1; «разброс … больше 1%: нет»; высота
таза — одна запись kthstreet_gKR_sFM_cAll_d01_mKR4_ch04: 58.8 см.
10: подтверждено — finedance_export.py:235-236: frames_diff наполняется только
при |label - total| > 1; 265-270: раздел печатается только по frames_diff.
11: подтверждено — git status --short: код задачи: M
tools/aist_import/canonical_export.py, ?? finedance_export.py,
?? motorica_export.py, ?? specs/player/game-catalog-finedance.txt,
?? game-catalog-motorica.txt; прочие — M specs/player/game-catalog.txt и
5 файлов tools/player_trial/*.cs (задача окна T96) и ?? отчёты статуса
T96/T97/T100; посторонних кодовых правок нет.
12: подтверждено — git log -3: c6bedc4 docs, c88b394 docs, 3a22591 feat(voice);
коммита импортёров нет (finedance_export.py, motorica_export.py — untracked).

Итог: 12 из 12. Дефектов нет.

Вне чек-листа (одной строкой, не дефект проверки): в отчёт Motorica печатается
устаревшая подсказка «(полный список: ожидалось 10)» и «(ожидалось 37)»
(motorica_export.py:536, 539) против фактических 15 и 32 — числа в начале строк
верные, но подсказки стоит синхронизировать.
