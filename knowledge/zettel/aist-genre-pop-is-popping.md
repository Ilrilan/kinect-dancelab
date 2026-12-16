---
name: aist-genre-pop-is-popping
description: "Жанр PO базы AIST называется Pop и входит в группу Old School (Break, Pop, Lock, Waack): это уличный стиль поппинг, а не танец под поп-музыку; в словаре окна стиль пока назван «Поп», переименование в «Поппинг» предложено владельцу"
metadata:
  node_type: memory
  type: reference
  modified: 2026-12-16
---

Официальный список жанров AIST Dance DB (страницы Data Formats и Database Structure, aistdancedb.ongaaccel.jp, сверены 16.12.2026): Break (gBR), Pop (gPO), Lock (gLO), Middle Hip-hop (gMH), LA style Hip-hop (gLH), House (gHO), Waack (gWA), Krump (gKR), Street Jazz (gJS), Ballet Jazz (gJB). Группировка: Old School — Break, Pop, Lock, Waack; New School — остальные шесть. В статье ISMIR 2019 тот же список дан короткими именами уличных стилей: break, pop, lock, waack. Значит, Pop здесь — поппинг, как Pop в FineDance и Popping в Motorica: один и тот же стиль во всех трёх датасетах, код PO общий.

**Why:** в реестре длинных танцев общие с AIST++ стили перечислены как «Popping (PO)», а словарь названий (T88) назвал PO «Поп» с голосовой фразой «поп музыка». Расхождение всплыло при подготовке каталога полных танцев: один стиль получал бы два имени.

**How to apply:**

- Названия жанров и стилей сверять с первоисточником (официальная страница базы), не по памяти модели и не по краткому коду.
- В словаре `specs/player/trial-labels.md` переименование PO → «Поппинг» отмечено как предложенное владельцу (16.12.2026); до ответа владельца в окне остаётся «Поп».
- Короткая голосовая фраза «поп» ненадёжна для распознавания (большая модель слышит «по»): при переименовании основная фраза «поппинг», вариант «поп». См. [[aist-video-lookup-and-music-start]], [[vosk-big-model-layout-and-measurement]].
