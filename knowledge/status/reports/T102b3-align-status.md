# T102b3 — align: статус ok не зависит от наличия семьи в таблице сдвигов

- Статус: в работе
- Начато: 2026-12-17
- Область: tools/aist_import/music_pick.py — только align_point и cmd_align + их описания

## Шаги

- [x] Прочитана спека specs/studio/music-pick-start.md (Contract → 2. Алгоритм)
- [x] Прочитан music_pick.py; align_point вызывается только из cmd_align (grep)
- [x] Правка align_point: family_known убран из сигнатуры, good-пул всегда 'ok'
- [x] Правка cmd_align: delta = family_shift(...)[0], fam_known убран из вызова
- [x] Docstrings: align_point и модуль (align) поправлены; в docstring cmd_align про слабый статус без строки семьи ничего не было — править нечего
- [x] py_compile без ошибок
- [x] Прогон 1 в %TEMP%\pg_t102b3: «танцев: 47, ok: 3, weak: 0, none: 0, пропущено: 0, пересчитано: 0, нет файла: 44»; LO (boogiewonderland_001) — shiftSec 0.0000, статус ok
- [x] Прогон 2: «танцев: 47, ok: 0, weak: 0, none: 0, пропущено: 3, пересчитано: 0, нет файла: 44»

## Итог

Завершено 2026-12-17. Правки только в tools/aist_import/music_pick.py:
- align_point: параметр family_known убран; good-пул всегда даёт 'ok' (наличие строки семьи на статус не влияет)
- cmd_align: fam_known убран (delta = family_shift(...)[0]); вызов align_point без fam_known
- docstring align_point и описание команды align в докстринге модуля поправлены; docstring cmd_align про слабый статус без строки семьи не говорил — править было нечего

Проверки: py_compile OK; прогон 1 и прогон 2 совпали с ожиданием брифа.
Настоящие файлы data/motorica/music_pick/, копии data/motorica/music_pick_full/ и отчёт specs/studio/music-pick-start.tsv не тронуты.

Примечание для ПМ: docstring family_shift («статус танца тогда не выше weak») устарел; family_shift вне области задачи — не правил.
