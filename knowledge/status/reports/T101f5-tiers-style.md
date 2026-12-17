# T101f5 — ярусы назначения, правило стиля, удаление кода опыта

статус: выполнено (12:00 МСК)

- Спека: specs/studio/music-pick-change.md (S5a, S10, S11, дельты pool/match/apply)
- Файл: tools/aist_import/music_pick.py

Сделано:

- Удалён код опыта T101f4: LOW_BAND_HZ, BEAT_KS, BEAT_F_FRAC, вторая
  огибающая в audio_envelope (теперь возвращает (частота, сигнал)),
  функции beat_resolve и grid_peak, столбцы beatBpm/beatK/beatLow в
  POOL_HEADER, audio_tempo_pool и cmd_match. Исправление про частоту сетки
  tempo_scores сохранено комментарием (docstring tempo_scores).
- cmd_match по S5a: константы OCTAVE_MIN_RATIO=0.8, OCTAVE_AMBIG=0.6,
  MIN_STRENGTH=0.35; кандидаты — основной темп (все треки) и удвоенный при
  octaveUp >= 0,8; ярусы 1/2/3; трек с силой ниже 0,35 вне расчёта;
  порядок лучшего: ярус, своя группа, соседняя, |factor-1|, излишек длины,
  идентификатор; столбец tier в picks.tsv после octave; trackBpm — темп
  выбранного кандидата; итоговая строка с ярусами. В кредитах apply
  столбец tier после octave.
- Правило стиля S11: STYLE_JAZZ_WORDS/STYLE_FUNK_WORDS/STYLE_FOREIGN_WORDS,
  функция style_ok, вызывается в cmd_match (группы JZ/CH/LO, CA — истина)
  и cmd_pool до скачивания (Openverse; ccMixter не фильтруется). В S10
  слова названия дополнены melanchol, chill.

Проверки:

- py_compile: OK; вхождений в файл: beat_resolve 0, beatBpm 0, LOW_BAND 0,
  grid_peak 0 (также beatK/beatLow/BEAT_KS/BEAT_F_FRAC — 0).
- match на настоящем пуле (чтение), вывод в
  data/motorica/music_pick/scratch-t101f5/picks.tsv: треков пула с темпом
  и длиной 303, фильтр музыки отсёк 56, правило стиля отсекло 305,
  слабая сила (ниже 0,35) 80; итог: целей 47, назначено 47, из них
  ярус 1: 35, ярус 2: 5, ярус 3: 7, повторно: 0, без кандидата (0).
- pool.tsv и specs/player/music-pick.tsv не менялись (git status).

Примечание (решение исполнителя, на усмотрение ПМ): бриф не задаёт ярус
для прочерка octaveUp при основном темпе >= 125 (двойной темп вне сетки
50-250, octaveUp законно «--»); таких строк в пуле 272, без яруса они
выпали бы из расчёта — назначен ярус 1 с комментарием в коде. Строк
«прочерк при bpm < 125» в пуле нет (0), как и сказано в брифе.
