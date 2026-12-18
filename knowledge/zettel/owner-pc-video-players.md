---
name: owner-pc-video-players
description: "Видеоплееры, установленные на компьютере владельца, и их процессы: пока один из них запущен, агент не открывает графические окна (правило тихого режима)."
metadata:
  node_type: reference
  type: reference
---

Список снят 2026-12-18 по реестру установленных программ, ярлыкам и приложениям магазина. Правило использования: [[general-working-rules]], раздел «Тихий режим».

Процессы плееров (запущен хотя бы один: графические окна не открывать):

- `KMPlayer64.exe`: KMPlayer 64X, `C:\Program Files\KMPlayer 64X\`. Основной плеер владельца, ярлык на рабочем столе.
- `mpc-hc64.exe`: Media Player Classic из набора K-Lite Codec Pack 19.3.0, `C:\Program Files (x86)\K-Lite Codec Pack\MPC-HC64\`.
- `Plex.exe`: Plex, `C:\Program Files\Plex\Plex\`.
- `wmplayer.exe`: Проигрыватель Windows Media (устаревший), `C:\Program Files (x86)\Windows Media Player\`.
- `Microsoft.ZuneVideo.exe`: приложение «Кино и телевидение» (магазин Windows).

Не плееры, в список не входят:

- `Plex Media Server.exe`: фоновый сервер домашней медиатеки, работает постоянно.
- `madHcCtrl.exe`, `CodecTweakTool.exe`, `mediainfo.exe`: утилиты набора K-Lite.

Проверка перед запуском: список процессов командой `tasklist /FO CSV /NH`, сравнение имён без учёта регистра. При установке нового плеера владелец сообщает об этом, список пополняется.
