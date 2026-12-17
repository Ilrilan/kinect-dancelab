# Локальная модель для советов по тренировкам

Раздел профиля «Что потренировать дальше» пишет пояснение локальной моделью: на процессоре, без сети, отдельным процессом. Варианты и причины считает код, модель только формулирует текст; без модели раздел работает на готовых фразах ([../specs/player/trial-history.md](../specs/player/trial-history.md), S9-S11).

## Что нужно положить

Оба файла лежат вне git (каталог `data/` игнорируется).

| Что | Где лежит | Размер |
| --- | --- | --- |
| Модель Qwen3-4B-Instruct-2507, квантование Q4_K_M (сборка bartowski), лицензия Apache 2.0 | `data/models/qwen3-4b-instruct-2507-q4km/Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf` | 2 497 280 736 байт |
| Программа запуска llama.cpp, официальный выпуск для Windows x64 (процессор), лицензия MIT | `data/models/llama-server/llama-server.exe` (и её библиотеки рядом) | архив 27 446 602 байт |

## Как скачать

Из корня репозитория (Git Bash или PowerShell):

```sh
curl -L -o data/models/qwen3-4b-instruct-2507-q4km/Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf "https://huggingface.co/bartowski/Qwen_Qwen3-4B-Instruct-2507-GGUF/resolve/main/Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf"
```

Программа запуска: со страницы выпуска [b13368](https://github.com/ggml-org/llama.cpp/releases/tag/b13368) файл `llama-b13368-bin-win-cpu-x64.zip`; распаковать в `data/models/llama-server/` так, чтобы `llama-server.exe` лежал прямо в нём; архив после распаковки удалить. Подходит и более новый выпуск той же сборки (`win-cpu-x64`).

## Как проверить

Контрольная сумма модели (SHA-256): `2fde00ce69dd4899c70d020845e2638353015bba0fdf161b3eb965f2bca4464e` (та же сумма указана в метаданных файла на Hugging Face, поле `lfs.sha256`).

```sh
certutil -hashfile data/models/qwen3-4b-instruct-2507-q4km/Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf SHA256
```

Пробный запуск (из корня репозитория; порт 18790 — тот, что использует игра):

```sh
data/models/llama-server/llama-server.exe -m data/models/qwen3-4b-instruct-2507-q4km/Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf --jinja -c 2048 -t 8 --port 18790
```

Через 10-15 секунд `http://127.0.0.1:18790/health` отвечает кодом 200. Остановить — Ctrl+C в этом окне.

## Замер на компьютере владельца (17.12.2026)

Готовность через 9-11 секунд после запуска (в живой проверке окна 11,3 секунды); память около 4,4 ГБ; тёплый ответ в 62-97 токенов за 20-25 секунд, первый настоящий ответ с новым текстом вопроса 33-40 секунд на свободной машине (пилотные 14-22 секунды — повтор того же текста, когда вопрос уже в кэше); проверка окна: `tools/player_trial/bin/x64/Debug/net48/player_trial.exe --advisor-check`, отчёт `data/preview/advisor-check.log`. Лимиты окна — в `specs/player/trial-history.md`, раздел 5 (сейчас 45 секунд на ответ). Запасная модель Qwen3-1.7B проверена и отвергнута: тратит весь лимит на скрытые рассуждения. Подробности: [`history-model-pilot.md`](../knowledge/status/reports/history-model-pilot.md) и [`T103d1-advisor-client.md`](../knowledge/status/reports/T103d1-advisor-client.md).
