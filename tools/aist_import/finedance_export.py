"""Импортёр FineDance в каноническую позу (контракт specs/studio/import-finedance.md).

FineDance: 203 танца, движение без видео, 30 кадров в секунду
(data/finedance/extracted/finedance, формат измерен 2026-11-10 --
docs/long-dance-datasets.md): motion/<номер>.npy -- массив (N, 315) float32,
колонки 0-2 -- положение корня в метрах (y вверх, первый кадр ноль), колонки
3-314 -- 52 сустава по 6 значений: первые две строки матрицы вращения
(вращения локальные); первые 22 сустава -- тело в порядке SMPL, кисти не
читаются. Метки: label_json/<номер>.json (ключи name, style1, style2, frames);
музыка: music_wav/<номер>.wav.

Построение эталона одного танца (спека, раздел 4): строки с нечисловыми
значениями пропускаются (считаются); вращения 22 суставов -> матрицы
(ортонормализация Грама-Шмидта, первые две строки) -> оси-углы (scipy
Rotation.from_matrix(...).as_rotvec()), массив (N, 24, 3), суставы кистей 22
и 23 -- нули; прямая кинематика smpl_fk.joints_world(J, parents, poses,
trans_cm, 1.0) по нулевой форме SMPL (trans в сантиметрах); сетка 60 кадров
в секунду: idx = 0..2N-2, нечётные idx -- середина между соседними кадрами;
дальше общая функция canonical_export.build_track с source="finedance",
video="" и без глобальной проверки пола (S3: положение корня относительное,
глобальной медианы нет). cams.json не пишется: видео нет. Эталон:
<out>/fd<номер>.canonical.json (формат версии 2, окно отличает по полю source,
S1-S2).

Режимы запуска (python = tools/aist_import/.venv/Scripts/python.exe из корня
репозитория):
  python finedance_export.py --catalog <файл> [--src ...]
    строки каталога для игры (S5, раздел 6): по танцу с файлом движения и
    известной второй меткой стиля; строка `fd<номер> <код> full m<номер>
    finedance music=data/finedance/extracted/finedance/music_wav/<номер>.wav
    <название песни>`; название -- поле name, пустое -- прочерк "-".
    Неизвестная метка -- танец пропускается и называется в stdout, код
    возврата 1. Танцы без движения (частичный датасет) -- пропускаются и
    называются в stdout, на код возврата не влияют.
  python finedance_export.py --batch <файл> [--out <каталог>]
    эталоны для танцев из файла каталога (первый токен строки без #,
    fd<номер>); одна неудачная запись не останавливает остальные; пишет
    <out>/batch-summary-finedance.tsv теми же столбцами, что действующий
    импортёр, и строку на запись в stdout. В stdout в конце -- отчёт: танцы,
    где длина музыки (по заголовку WAV) отличается от длины движения (N/30)
    больше чем на секунду, и танцы, где frames из label_json не равно N
    (раздел 7 спеки). Код возврата: 0 -- все записи выведены, иначе 1.
"""
import argparse
import json
import os
import sys
import wave
from datetime import date

import numpy as np
from scipy.spatial.transform import Rotation

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import canonical_export
import smpl_fk

# при пайпе stdout в Windows может получить кодировку без символов вроде ‖;
# замещаем некодируемые символы, а не роняем прогон после записи JSON
if hasattr(sys.stdout, "reconfigure"):
    try:
        sys.stdout.reconfigure(errors="replace")
    except Exception:
        pass

FPS_SRC = 30.0              # кадров в секунду в исходнике FineDance
SRC_DEFAULT = "data/finedance/extracted/finedance"
MUSIC_PATH = "data/finedance/extracted/finedance/music_wav"
NO_NAME = "-"               # прочерк вместо названия песни
# порядок стилей в каталоге для игры: продолжение CATALOG_GENRES
# canonical_export (спека import-finedance, раздел 6)
CATALOG_STYLES = ("JB", "BR", "WA", "JS", "KR", "LH", "LO", "PO", "MH", "HO",
                  "UR", "KP", "MX", "CC", "CF", "JZ", "CH", "TP", "CA")
# вторая метка стиля (style2, без учёта регистра) -> код стиля (раздел 6 спеки)
STYLE2_CODE = {
    "popping": "PO",
    "jazz": "JS",
    "hiphop": "MH",
    "breaking": "BR",
    "locking": "LO",
    "urban": "UR",
    "korean": "KP",
    "chinese": "MX",
    "choreography": "MX",
    "shenyun": "CC",
    "hantang": "CC",
    "dunhuang": "CC",
    "kun": "CC",
    "dai": "CF",
    "miao": "CF",
    "wei": "CF",
}

COLUMNS = ("seq", "source", "frames", "skipped", "durationSec", "legLenCm",
           "floorFlag", "minRootHeight", "maxDHeadingDeg", "headingJumpFrames",
           "maxDBoneDeg", "boneJumpFrames", "solveErrP99Deg", "maxSolveErrDeg")


def gs(a, b):
    """Ортонормализация Грама-Шмидта: x по a, y по b перпендикулярно x, z = x cross y."""
    x = a / np.linalg.norm(a, axis=-1, keepdims=True)
    b = b - (x * b).sum(-1, keepdims=True) * x
    y = b / np.linalg.norm(b, axis=-1, keepdims=True)
    return x, y, np.cross(x, y)


def rot6_to_matrices(d6):
    """6D-вращение -> матрица: a, b -- первые две СТРОКИ матрицы (проверено
    finedance_check.py, режим rows)."""
    a, b = d6[..., :3], d6[..., 3:]
    x, y, z = gs(a, b)
    return np.stack([x, y, z], axis=-2)


def wav_seconds(path):
    """Длительность WAV по заголовку (кадры / частота), секунды."""
    with wave.open(path, "rb") as w:
        return w.getnframes() / float(w.getframerate())


def export_one(num, src, model_path, out_dir):
    """Эталон одного танца: motion/<num>.npy -> <out>/fd<num>.canonical.json.

    Строки с нечисловыми значениями пропускаются (считаются). Возвращает
    (сводка build_track, total -- строк в файле движения). cams.json не пишется.
    """
    motion_path = os.path.join(src, "motion", num + ".npy")
    if not os.path.isfile(motion_path):
        raise canonical_export.ExportError(f"нет файла движения: {motion_path}")
    d = np.load(motion_path).astype(np.float64)
    total = len(d)
    ok = np.isfinite(d).all(axis=1)
    kept = d[ok]
    skipped = total - len(kept)

    rot = kept[:, 3:].reshape(len(kept), 52, 6)
    R = rot6_to_matrices(rot[:, :22])                      # (n, 22, 3, 3)
    poses = np.zeros((len(kept), 24, 3))
    poses[:, :22] = Rotation.from_matrix(R).as_rotvec().reshape(len(kept), 22, 3)
    trans_cm = kept[:, :3] * 100.0                         # метры -> сантиметры

    J, parents = smpl_fk.load_model(model_path)
    # J из load_model в метрах: scaling 100.0 переводит метры в сантиметры
    # (у AIST ту же роль играет smpl_scaling около 90-95). Формула брифа/спеки
    # называет 1.0, но тогда W в метрах и legLengthCm выходит 0.8 -- эталон
    # несоизмерим с проверками высоты (см. отчёт T97); в сантиметрах даёт 100.0.
    W = smpl_fk.joints_world(J, parents, poses, trans_cm, 100.0)  # (n, 24, 3), см

    # сетка 60 кадров в секунду: нечётные idx -- середина между соседними кадрами
    grid = np.empty((2 * len(W) - 1, 24, 3))
    grid[0::2] = W
    grid[1::2] = (W[:-1] + W[1:]) / 2.0
    idx = np.arange(0, 2 * len(W) - 1)

    P = np.zeros((len(grid), 17, 3))
    P[:, 5:17] = grid[:, canonical_export.SMPL_TO_COCO]
    H = grid[:, smpl_fk.HEAD]
    root = grid[:, smpl_fk.PELVIS]

    seq = "fd" + num
    t = canonical_export.build_track(seq, "finedance", P, H, root, idx, skipped,
                                     video="", floor_global=False)

    os.makedirs(out_dir, exist_ok=True)
    out_path = os.path.join(out_dir, seq + ".canonical.json")
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(t["result"], f, ensure_ascii=False, indent=1)
    return t["summary"], total


def run_batch(args, repo):
    """Режим --batch: эталоны для танцев из файла каталога + сводка + отчёт.

    Формат списка: первый токен строки без # -- fd<номер>; пустые строки и
    строки с # пропускаются. Неудачная запись не останавливает остальные.
    В конце -- отчёт в stdout (раздел 7 спеки): танцы, где длина музыки (по
    заголовку WAV) отличается от длины движения (total/30) больше чем на
    секунду, и танцы, где frames из label_json не равно числу строк движения.
    Возвращает код возврата: 0 -- все записи выведены, иначе 1.
    """
    src = args.src if os.path.isabs(args.src) else os.path.join(repo, args.src)
    model_path = args.smpl_model if os.path.isabs(args.smpl_model) else os.path.join(repo, args.smpl_model)
    out_dir = args.out if os.path.isabs(args.out) else os.path.join(repo, args.out)
    batch_path = args.batch if os.path.isabs(args.batch) else os.path.join(repo, args.batch)
    if not os.path.isfile(batch_path):
        sys.exit(f"нет файла списка: {batch_path}")
    nums = []
    with open(batch_path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith("#"):
                continue
            token = line.split()[0]
            num = token[2:] if token.startswith("fd") else token
            if num not in nums:
                nums.append(num)
    if not nums:
        print(f"в {batch_path} нет ни одной записи")
        return 1

    rows = []
    failed = []
    music_diff = []   # длина музыки и движения расходятся больше секунды
    frames_diff = []  # frames из label_json не равно числу строк движения
    for num in nums:
        seq = "fd" + num
        try:
            r, total = export_one(num, src, model_path, out_dir)
        except Exception as e:  # одна неудачная запись не останавливает остальные
            failed.append(seq)
            print(f"НЕ УДАЛАСЬ {seq}: {e}")
            continue
        rows.append(r)
        print(f"{seq}: источник {r['source']}, кадров {r['frames']}, "
              f"пропущено {r['skipped']}, {r['durationSec']:.2f} с, "
              f"floorFlag {r['floorFlag']}, "
              f"maxDHeadingDeg {r['maxDHeadingDeg']:.2f}, "
              f"headingJumpFrames {r['headingJumpFrames']}, "
              f"maxDBoneDeg {r['maxDBoneDeg']:.2f}, "
              f"boneJumpFrames {r['boneJumpFrames']}, "
              f"solveErrP99Deg {r['solveErrP99Deg']:.3f}, "
              f"maxSolveErrDeg {r['maxSolveErrDeg']:.3f}")
        # ---- отчёт импорта (раздел 7): музыка и метка против движения ----
        wav_path = os.path.join(src, "music_wav", num + ".wav")
        if os.path.isfile(wav_path):
            music_sec = wav_seconds(wav_path)
            if abs(music_sec - total / FPS_SRC) > 1.0:
                music_diff.append((seq, music_sec, total / FPS_SRC))
        else:
            music_diff.append((seq, None, total / FPS_SRC))
        label_path = os.path.join(src, "label_json", num + ".json")
        if os.path.isfile(label_path):
            with open(label_path, "r", encoding="utf-8") as f:
                label = json.load(f)
            if abs(int(label.get("frames", -1)) - total) > 1:
                frames_diff.append((seq, label.get("frames"), total))

    tsv_path = os.path.join(out_dir, "batch-summary-finedance.tsv")
    os.makedirs(out_dir, exist_ok=True)
    with open(tsv_path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\t".join(COLUMNS) + "\n")
        for r in rows:
            f.write("\t".join([
                r["seq"], r["source"], str(r["frames"]), str(r["skipped"]),
                f"{r['durationSec']:.2f}", f"{r['legLenCm']:.1f}", str(r["floorFlag"]),
                f"{r['minRootHeight']:.4f}", f"{r['maxDHeadingDeg']:.2f}",
                str(r["headingJumpFrames"]), f"{r['maxDBoneDeg']:.2f}",
                str(r["boneJumpFrames"]),
                f"{r['solveErrP99Deg']:.3f}", f"{r['maxSolveErrDeg']:.3f}",
            ]) + "\n")
    print(f"сводка: {tsv_path}")
    print(f"итог: записей {len(nums)}, выведено {len(rows)}, не удалось {len(failed)}"
          + (": " + ", ".join(failed) if failed else ""))

    # ---- отчёт импорта (раздел 7) ----
    if music_diff:
        print("длина музыки отличается от длины движения больше чем на секунду:")
        for seq, music_sec, motion_sec in music_diff:
            if music_sec is None:
                print(f"  {seq}: музыки нет (движение {motion_sec:.1f} с)")
            else:
                print(f"  {seq}: музыка {music_sec:.1f} с, движение {motion_sec:.1f} с")
    else:
        print("длина музыки отличается от длины движения больше чем на секунду: нет")
    if frames_diff:
        print("frames из label_json не равно числу кадров движения:")
        for seq, label_frames, total in frames_diff:
            print(f"  {seq}: в метке {label_frames}, в движении {total}")
    else:
        print("frames из label_json не равно числу кадров движения: нет")
    return 1 if failed else 0


def run_catalog(args, repo):
    """Режим --catalog: строки каталога для игры (спека import-finedance, S5 и раздел 6).

    Обходит label_json (--src), для танца с файлом движения ставит код стиля
    по второй метке (style2, без учёта регистра) таблицей STYLE2_CODE;
    неизвестная метка -- танец пропускается и называется в stdout, код
    возврата 1. Танцы без файла движения (частичный датасет) называются
    в stdout и на код возврата не влияют. Номер танца в стиле -- по
    возрастанию номера, с единицы. Строка файла: `fd<номер> <код> full
    m<номер> finedance music=data/finedance/extracted/finedance/music_wav/
    <номер>.wav <название песни>`; название -- поле name, пустое -- прочерк.
    Порядок строк: стиль по CATALOG_STYLES, затем номер танца как число.
    Заголовок файла -- комментарии (#): назначение со ссылкой на спеку, дата,
    правило соответствия, итоги (всего и по стилям). Эталоны не строятся.
    """
    src = args.src if os.path.isabs(args.src) else os.path.join(repo, args.src)
    catalog_path = args.catalog if os.path.isabs(args.catalog) else os.path.join(repo, args.catalog)
    label_dir = os.path.join(src, "label_json")
    motion_dir = os.path.join(src, "motion")

    entries = {}      # код стиля -> [(номер, название)]
    unknown = []      # танцы с неизвестной меткой
    no_motion = []    # танцы без файла движения
    for fname in sorted(os.listdir(label_dir)):
        if not fname.endswith(".json"):
            continue
        num = fname[:-5]
        with open(os.path.join(label_dir, fname), "r", encoding="utf-8") as f:
            label = json.load(f)
        code = STYLE2_CODE.get(str(label.get("style2", "")).strip().lower())
        if code is None:
            unknown.append(num)
            continue
        if not os.path.isfile(os.path.join(motion_dir, num + ".npy")):
            no_motion.append(num)
            continue
        name = label.get("name")
        name = os.path.splitext(str(name).strip())[0] if name is not None else ""
        entries.setdefault(code, []).append((num, name or NO_NAME))

    lines = []
    style_counts = {}
    for code in CATALOG_STYLES:
        dances = sorted(entries.get(code, []), key=lambda nd: int(nd[0]))
        if not dances:
            continue
        style_counts[code] = len(dances)
        for i, (num, name) in enumerate(dances, start=1):
            lines.append(f"fd{num} {code} full m{i} finedance "
                         f"music={MUSIC_PATH}/{num}.wav {name}")

    counts_text = ", ".join(f"{c} {n}" for c, n in style_counts.items())
    header = [
        "# Каталог полных танцев FineDance для игры (specs/studio/import-finedance.md, "
        "S5, раздел 6).",
        f"# Сборка: {date.today().isoformat()}, tools/aist_import/finedance_export.py --catalog.",
        "# Правило: код стиля по второй метке (style2, без учёта регистра): Popping PO, "
        "Jazz JS, Hiphop MH, Breaking BR, Locking LO, Urban UR, Korean KP, "
        "Chinese/Choreography MX, ShenYun/HanTang/DunHuang/Kun CC, Dai/Miao/Wei CF; "
        "номер в стиле -- по возрастанию номера танца, с единицы.",
        f"# Итоги: всего {len(lines)} ({counts_text})",
        f"# Пропущено: без движения {len(no_motion)}, метка неизвестна {len(unknown)}.",
    ]
    with open(catalog_path, "w", encoding="utf-8", newline="\n") as f:
        for line in header:
            f.write(line + "\n")
        for line in lines:
            f.write(line + "\n")

    print(f"каталог: {catalog_path}")
    print(f"итог: танцев {len(lines)}"
          + (f" ({counts_text})" if counts_text else ""))
    if no_motion:
        print("пропущены, нет движения: " + ", ".join(no_motion))
    if unknown:
        print("пропущены, метка неизвестна: " + ", ".join(unknown))
    return 1 if unknown else 0


def main():
    ap = argparse.ArgumentParser(
        description="FineDance motion -> canonical.json (контракт specs/studio/import-finedance.md)")
    group = ap.add_mutually_exclusive_group(required=True)
    group.add_argument("--catalog", help="файл каталога для игры: строка на танец "
                       "`fd<номер> <код> full m<номер> finedance music=<путь> <название>`, "
                       "эталоны не строятся")
    group.add_argument("--batch", help="файл со списком танцев: первый токен строки без # -- "
                       "fd<номер>, пустые строки и строки с # пропускаются")
    ap.add_argument("--out", default="data/derived/trial",
                    help="каталог эталонов и batch-summary-finedance.tsv (режим --batch)")
    ap.add_argument("--src", default=SRC_DEFAULT,
                    help="каталог датасета FineDance (motion/, label_json/, music_wav/)")
    ap.add_argument("--smpl-model", default=canonical_export.DEFAULT_SMPL_MODEL,
                    help="файл модели SMPL (нулевая форма)")
    args = ap.parse_args()

    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

    if args.catalog:
        sys.exit(run_catalog(args, repo))
    sys.exit(run_batch(args, repo))


if __name__ == "__main__":
    main()
