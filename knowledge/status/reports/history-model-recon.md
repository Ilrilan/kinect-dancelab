# Разведка: локальная модель для рекомендаций «какой трек/связку взять следующим»

Дата: 2026-12-17. Рамки: CPU-only, офлайн, .NET Framework 4.8 (WPF, x64, Windows), модель до 4 млрд параметров, квантованный файл до 3 ГиБ, ответ — короткий русский совет (2–4 предложения) по сводке статистики пользователя. Модель в публичный репозиторий не попадает. Проверка доступности скачивания выполнена с компьютера владельца HEAD-запросами (загрузки не было). Все числа из веб-источников — непроверенные данные сторонних сайтов.

## 1. Сравнение моделей

Размеры, подтверждённые запросом метаданных, помечены «проверено»; остальные — оценки по карточкам/практике, помечены «~». Скорость — порядок величин по открытым бенчмаркам llama.cpp.

| Модель | Параметры | Размер Q4_K_M | Русский (короткий структурированный ответ) | Скорость CPU (6–8 ядер ноутбук) | Память в работе | Лицензия | Источник файла |
|---|---|---|---|---|---|---|---|
| **Qwen3-4B-Instruct-2507** (квант bartowski) | 4B | 2 497 280 736 байт = 2,33 ГиБ (проверено) | Сильнейшая в классе ≤5B по русскому, нет «размышлений» — сразу ответ | ~10–20 t/s генерация, промт в 2–5 раз быстрее | ~3 ГиБ (файл + контекст 2–4k) | Apache 2.0 (семейство Qwen3) | [bartowski GGUF](https://huggingface.co/api/models/bartowski/Qwen_Qwen3-4B-Instruct-2507-GGUF?blobs=true), база [Qwen3-4B-Instruct-2507](https://huggingface.co/Qwen/Qwen3-4B-Instruct-2507) |
| **Qwen3-4B** (гибридная, официальный GGUF) | 4B | 2 497 280 256 байт = 2,33 ГиБ, sha256 `7485fe6f11af29433bc51cab58009521f205840f5b4ae3a32fa7f92e8534fdf5` (проверено) | Тот же русский, но режим «размышлений» надо гасить (/no_think или enable_thinking=false) | ~10–20 t/s; с thinking заметно медленнее (лишние токены) | ~3 ГиБ | Apache 2.0 (подтверждено в метаданных) | [Qwen/Qwen3-4B-GGUF](https://huggingface.co/Qwen/Qwen3-4B-GGUF) — resolve отдаёт 200 с этого ПК |
| Qwen3-1.7B (квант bartowski) | 1.7B | 1 282 439 584 байта = 1,19 ГиБ (проверено) | Заметно слабее 4B, но связный русский для простого совета достаточен | ~15–30 t/s | ~1,8–2 ГиБ | Apache 2.0 (база Qwen3) | [bartowski/Qwen_Qwen3-1.7B-GGUF](https://huggingface.co/api/models/bartowski/Qwen_Qwen3-1.7B-GGUF?blobs=true); в официальном Qwen3-1.7B-GGUF только Q8_0 1,83 ГиБ |
| Qwen3-0.6B | 0.6B | ~0,45 ГиБ | Слабая для русского — [сравнение](https://www.reddit.com/r/LocalLLaMA/comments/1kfrcul/qwen_3_small_models_06b_17b_4b_compared_with/?tl=ru) | ~30–50 t/s | ~1 ГиБ | Apache 2.0 | официальный GGUF Qwen |
| Qwen2.5-3B | 3B | ~1,9 ГиБ | Русский хуже, чем у Qwen3 | ~12–22 t/s | ~2,5 ГиБ | Apache 2.0 | официальный GGUF Qwen |
| Gemma-3-4B-it | 4B | ~2,4–2,5 ГиБ | Хорошая стилистика, 140 языков, но [проигрывает Qwen3](https://t.me/s/neuro_channel?before=2197) | ~8–15 t/s | ~3 ГиБ | Gemma Terms of Use — несвободная кастомная лицензия | google/gemma-3-4b-it + ggml-org GGUF |
| Llama-3.2-3B | 3B | ~2,0 ГиБ | Русский слабее (русского нет в списке 8 официальных языков) | ~12–23 t/s (есть [гайд с ~23 t/s на 3B](https://medium.com/@steve.lacroix32/run-llms-locally-on-cpu-a-complete-guide-with-llama-cpp-763b5354026e)) | ~2,6 ГиБ | Llama 3.2 Community License: требования к брендингу «built with Llama», AUP, страновые ограничения | meta-llama + комьюнити GGUF |
| Phi-4-mini | 3.8B | ~2,4 ГиБ | Преимущественно английская, русский посредственный | ~10–18 t/s | ~3 ГиБ | MIT — лучшая лицензия, но язык не тот | microsoft/Phi-4-mini-instruct |
| SmolLM3-3B | 3B | ~1,9 ГиБ | Русского нет в официальных 6 языках; качество [между Qwen3-1.7B и 4B](https://habr.com/ru/articles/1011784) | ~12–22 t/s | ~2,5 ГиБ | Apache 2.0 | HuggingFaceTB |
| Vikhr-Gemma-2B-instruct | 2B | Q4 ~1,6–1,8 ГиБ (GGUF от 0,83 ГиБ 1-bit до 10,5 ГиБ) | Заточена под русский ([GrandMaster-PRO-MAX](https://huggingface.co/Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF)) | ~18–30 t/s | ~2,2 ГиБ | База Gemma 2 → лицензия Gemma Terms | [Vikhrmodels GGUF](https://huggingface.co/Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF), зеркало [GitCode](https://gitcode.com/hf_mirrors/Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF) |
| (отклонены по размеру >3 ГиБ Q4) | YandexGPT5-Lite-8B (~4,7 ГиБ), ruGPT-3.5 6.1B/13B, saiga 7–9B | — | — | — | — | — | — |

Русскоязычные бенчмарки: MERA/ruMMLU ([mera.a-ai.ru](https://mera.a-ai.ru), [arXiv](https://arxiv.org/html/2401.04531v2)) публикует в основном крупные модели (пример: Qwen2.5-32B ruMMLU 0.747 на [MERA](https://mera.a-ai.ru/en/submits/12190)); систематических ruMMLU-цифр именно для 4B в открытых таблицах не нашёл. Оценка «русский у Qwen3-4B сильнейший в классе» — из [сравнения на Reddit](https://www.reddit.com/r/LocalLLaMA/comments/1kfrcul/qwen_3_small_models_06b_17b_4b_compared_with/?tl=ru) и [обзора архитектур на Habr](https://habr.com/ru/articles/1011784).

## 2. Рекомендация

**Основная: Qwen3-4B-Instruct-2507, квант Q4_K_M от bartowski (2,33 ГиБ).**
- Лучший русский в классе до 4B; в версии 2507 нет режима «размышлений» — модель сразу пишет ответ, что критично для короткого офлайн-совета на CPU.
- Apache 2.0: для открытого кода личного проекта нет никаких условий (ни брендинга, ни AUP, ни ограничений на передачу — в отличие от Llama и Gemma).
- Официальный GGUF того же файла у Qwen отдаёт 401 на resolve (аномалия гейта, проверено 2026-12-17), поэтому рабочий источник — bartowski; запасной — гибридная Qwen3-4B с официальным GGUF (проверена, 200, есть точный sha256) с выключенным thinking.

**Запасная (если 4B медленный/в RAM впритык): Qwen3-1.7B Q4_K_M bartowski (1,19 ГиБ).** Русский проще, но для совета по таблице чисел с готовым списком кандидатов достаточен; примерно вдвое быстрее и вдвое меньше памяти. Третий вариант для максимального русского при малом размере — Vikhr-Gemma-2B, но он тянет за собой несвободную лицензию Gemma — не рекомендую при открытом репозитории.

## 3. Способ встраивания в .NET Framework 4.8

| Вариант | Вердикт | Детали |
|---|---|---|
| **(а) Отдельный процесс llama-server, локальный HTTP** | **Рекомендую** | WPF запускает `llama-server.exe -m model.gguf --jinja -c 4096 --port 8080`, общение через `HttpClient` на `POST /v1/chat/completions` (OpenAI-совместимый API). Для .NET 4.8 нужен только `System.Net.Http` и `Process` — никакой зависимости от целевых фреймворков. Сбой нативного кода не валит приложение (kill/restart процесса). Бинарники — официальный релиз llama.cpp для Windows x64 AVX2 с GitHub Releases (~десятки МБ). Грамматика/JSON-схема поддерживается на стороне сервера. Модель меняется без пересборки приложения. |
| (б) LLamaSharp | Запасной | [LLamaSharp 0.30.0](https://www.nuget.org/packages/LLamaSharp) (от 17.10.2026, MIT, [GitHub](https://github.com/SciSharp/LLamaSharp)) таргетит netstandard2.0 → совместим с .NET Framework 4.8 (4.8 реализует netstandard2.0, [Microsoft](https://learn.microsoft.com/en-us/dotnet/standard/net-standard)). Нужен второй пакет LLamaSharp.Backend.Cpu с нативными библиотеками Windows x64. Минусы: нативный сбой роняет весь WPF-процесс; версии бэкендов лагают за llama.cpp; в истории пакета были релизы с netstandard2.1 — брать именно версии с netstandard2.0 (0.30.0 подходит). |
| (в) ONNX Runtime / onnxruntime-genai | Отпадает | C#-биндинги onnxruntime-genai требуют современный .NET (примеры на .NET 8, [блог](https://nietras.com/2024/04/28/phi-3-mini-csharp-ortgenai)), GGUF не поддерживает (только ONNX-конверсии), CPU не является приоритетной целью ([issue #1098](https://github.com/microsoft/onnxruntime-genai/issues/1098)). Под .NET Framework 4.8 не годится. |

## 4. Откуда качать (проверено с этого ПК 2026-12-17)

- **Прямой Hugging Face — работает.** `https://huggingface.co/Qwen/Qwen3-4B-GGUF/resolve/main/Qwen3-4B-Q4_K_M.gguf` → 302 на CDN → 200, content-length 2 497 280 256. Файл bartowski Qwen3-1.7B и Qwen3-4B-Instruct-2507 лежит там же (размеры см. в таблице).
- **hf-mirror.com — отвечает, но редиректит на huggingface.co** (308 → HF): как независимый источник в текущем виде бесполезен, годится только если прямой HF тормозит, но не если HF заблокирован.
- Запасные зеркала: [GitCode hf_mirrors](https://gitcode.com/hf_mirrors/ustc) (проверено на примере Vikhr), ModelScope (официальные GGUF Qwen, включая 2507-версии) — при необходимости.
- **Контрольные суммы есть**: у LFS-объектов HF sha256 в метаданных (для официального Qwen3-4B-Q4_K_M: `7485fe6f11af29433bc51cab58009521f205840f5b4ae3a32fa7f92e8534fdf5`); для файла bartowski sha256 берётся из API того же репозитория (blobs=true). Проверка локально: `certutil -hashfile файл.gguf SHA256`.

## 5. Чат-шаблон и работа с числами

- Шаблон Qwen3 — ChatML: `<|im_start|>system/user/assistant … <|im_end|>`; EOS `<|im_end|>`. В llama.cpp включать `--jinja`, чтобы применялся встроенный шаблон ([карточка Qwen3-4B-GGUF](https://huggingface.co/Qwen/Qwen3-4B-GGUF)).
- «Размышления»: у гибридной Qwen3 отключаются флагом `enable_thinking=false` или строкой `/no_think` в системном сообщении; у Instruct-2507 режима thinking нет вообще. Если thinking случайно оставить — на CPU модель будет сжигать десятки секунд на `<think>`-токены.
- Сэмплинг (карточка Qwen): non-thinking — temperature 0.7, top_p 0.8, top_k 20; жадный декодинг запрещён («endless repetitions»).
- Ограничения малых моделей на числа: галлюцинируют значения, копят повторы, раздувают длину. Митигации: (1) модель не считает сама — все числа в промте уже посчитаны кодом, модель только выбирает из готового топ-3 и объясняет; (2) жёсткий лимит `n_predict`/`max_tokens` ~200; (3) при желании — GBNF-грамматика или JSON-схема ответа (`response_format: json_schema` в llama-server, `Grammar` в LLamaSharp), например `{"pick": 1-3, "why": "..."}` — ответ гарантированно короткий и парсится кодом; (4) fallback на шаблонную строку при таймауте.

## 6. Что считать правилами без модели, что отдавать модели

**Без модели (детерминированный скоринг, источник истины):**
- давность: дней с последнего танца по треку/связке (штраф растёт);
- недобор: средняя оценка против целевой полосы трека;
- профиль ошибок: какие показатели проседают (timing/точность/амплитуда — по данным capture-слоя) и какая связка их тренирует;
- разнообразие/прогрессия: не повторять вчерашнее, не скакать на 3 уровня выше.

Код отбирает **топ-3 кандидата с готовыми числами и короткими ярлыками причин** («давно не танцевал», «низкая точность рук»).

**Модели (текст, не математика):** выбор одного из трёх и 2–4 предложения по-русски «что взять и почему сейчас», тон, разрешение ничьих между кандидатами. Допустимо и правило «берём первого кандидата», а модель — только формулировка; при сбое/таймауте — готовый шаблон текста, рекомендация работает вообще без модели.

## 7. План проверки жизнеспособности (пилот на один вечер)

1. Скачать `Qwen_Qwen3-4B-Instruct-2507-Q4_K_M.gguf` (2 497 280 736 байт ≈ 2,5 ГБ трафика) с Hugging Face (доступность подтверждена); сверить sha256 с LFS-oid из API.
2. Скачать релиз llama.cpp для Windows x64 (AVX2) с GitHub Releases → `llama-server.exe` + DLL.
3. Запустить: `llama-server -m Qwen3-4B-Instruct-2507-Q4_K_M.gguf --jinja -c 4096 -t 6 --port 8080`.
4. Тест-промт: системное сообщение с правилом «совет 2–4 предложения, только на основе данных, без выдуманных чисел» + ~400 токенов статистики (топ-3 кандидата с причинами). Ожидания на 6–8 ядрах: первый ответ ~1–3 с, генерация ~10–20 t/s → 150 токенов за 8–15 с. Приёмка: грамотный русский, укладывается в 4 предложения, ни одного числа, которого не было в промте.
5. Повторить с JSON-схемой ответа; замерить память (ожидаются ~2,3 ГиБ файл + 1–1,5 ГиБ рабочий набор при ctx 4k).
6. Если медленно или RAM мало: тот же тест на Qwen3-1.7B Q4_K_M (1,19 ГиБ, ожидаемо 15–30 t/s, память ~2 ГиБ суммарно).

## 8. Риски

- **Слабый CPU** (без AVX2 или 4 ядра): 4B может дать 5–8 t/s → ответ 20–30 с. Митигация: 1.7B, сжатый промт (статистика ≤400 токенов), max_tokens 200.
- **RAM 8 ГБ**: 4B при ctx 4k впритык → ctx 2k или модель 1.7B.
- **Галлюцинация чисел**: лечится архитектурой (числа считает код), грамматикой и приёмкой «числа только из промта».
- **Thinking-токены** у гибридной Qwen3: брать Instruct-2507 или жёстко /no_think; проверять, что в ответе нет `<think>`.
- **Гейт аномалий HF**: официальный `Qwen/Qwen3-4B-Instruct-2507-GGUF` отдавал 401 (2026-12-17) — качать у bartowski/unsloth или гибридную Qwen3-4B (проверена 200).
- **hf-mirror редиректит на HF** — не считать его независимым зеркалом.
- **Публичный репозиторий**: файл модели и бинарники llama.cpp в `.gitignore` (`models/`, `tools/.../bin`); в README указать Apache 2.0 и источник модели, чтобы лицензионные обязательства были прозрачны.
- **LLamaSharp как запасной путь**: нативный сбой роняет WPF-процесс — ещё один аргумент за подпроцесс llama-server.

## Источники

- [Reddit: сравнение Qwen3 0.6/1.7/4B с Gemma 3](https://www.reddit.com/r/LocalLLaMA/comments/1kfrcul/qwen_3_small_models_06b_17b_4b_compared_with/?tl=ru)
- [Habr: большое сравнение архитектур LLM (SmolLM3, Qwen3, Gemma 3, Llama 3.2)](https://habr.com/ru/articles/1011784)
- [Telegram «Нейроканал»: переводы Gemma3-4B vs альтернативы](https://t.me/s/neuro_channel?before=2197)
- [MERA — русскоязычный бенчмарк](https://mera.a-ai.ru), [пример Qwen2.5-32B ruMMLU 0.747](https://mera.a-ai.ru/en/submits/12190), [статья MERA на arXiv](https://arxiv.org/html/2401.04531v2)
- [Mozilla AI: бенчмарк llama.cpp/llamafile/LM Studio/Ollama (Q4_K_M)](https://blog.mozilla.ai/benchmarking-local-llm-servers-llama-cpp-llamafile-lm-studio-and-ollama)
- [LlamaPerf: t/s по моделям Qwen3](https://llamaperf.com/model/qwen3)
- [Medium: 3B LLM ~23 t/s на CPU-ноутбуке](https://medium.com/@steve.lacroix32/run-llms-locally-on-cpu-a-complete-guide-with-llama-cpp-763b5354026e)
- [LLamaSharp GitHub](https://github.com/SciSharp/LLamaSharp), [NuGet LLamaSharp 0.30.0](https://www.nuget.org/packages/LLamaSharp), [NuGet LLamaSharp.Backend.Cpu](https://www.nuget.org/packages/LLamaSharp.Backend.Cpu), [docs Get Started](https://scisharp.github.io/LLamaSharp/0.4/GetStarted), [.NET Standard и .NET Framework 4.8](https://learn.microsoft.com/en-us/dotnet/standard/net-standard)
- [onnxruntime-genai docs](https://onnxruntime.ai/docs/genai), [issue #1098: CPU не в приоритете](https://github.com/microsoft/onnxruntime-genai/issues/1098), [пример C# на .NET 8](https://nietras.com/2024/04/28/phi-3-mini-csharp-ortgenai)
- [Qwen/Qwen3-4B-GGUF (шаблон, сэмплинг, /no_think, --jinja)](https://huggingface.co/Qwen/Qwen3-4B-GGUF)
- [bartowski/Qwen_Qwen3-1.7B-GGUF](https://huggingface.co/api/models/bartowski/Qwen_Qwen3-1.7B-GGUF?blobs=true), [bartowski/Qwen_Qwen3-4B-Instruct-2507-GGUF](https://huggingface.co/api/models/bartowski/Qwen_Qwen3-4B-Instruct-2507-GGUF?blobs=true)
- [Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF](https://huggingface.co/Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF), [статья Vikhr (arXiv)](https://arxiv.org/html/2405.13929v1), [зеркало GitCode](https://gitcode.com/hf_mirrors/Vikhrmodels/Vikhr-Gemma-2B-instruct-GGUF)
