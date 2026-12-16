"""Импортёр Motorica из BVH в каноническую позу (контракт specs/studio/import-motorica.md).

Motorica: 121 танец, BVH без видео, 120 кадров в секунду
(data/motorica/extracted/motorica_dance_dataset): bvh/<имя>.bvh, музыка
wav/<имя>.wav (74 файла); перечень data/motorica/bvh_index.txt. Разборщик BVH
свой (в проекте его не было, спека S1-S2). Иерархия -- ROOT/JOINT в порядке
обхода в глубину (End Site не участвует), OFFSET в сантиметрах, ось y вверх,
каналы поворотов в градусах: матрица сустава -- произведение поворотов в
порядке каналов, первый в списке применяется первым (для Zrotation
Xrotation Yrotation матрица Rz @ Rx @ Ry). Мировая матрица G = G_родителя @ R,
мировое положение P = P_родителя + G_родителя @ t, где t -- каналы положения
сустава, если они есть, иначе OFFSET (вариант A спеки: каналы положения
абсолютные, сумма давала бы двойную высоту); корень -- свои каналы положения
и повороты. Кадры MOTION -- матрица float (кадры x каналы), разбор одним
проходом numpy.loadtxt по строкам после MOTION.

Из 51 сустава читаются 14 нужных (Hips, Head, *Arm, *ForeArm, *Hand, *UpLeg,
*Leg, *Foot): любого нет -- запись неудачная с именем сустава. Эталон: кадры
с чётным номером (сетка 60 кадров в секунду, t = номер / 120), раскладка
COCO-17 (плечи *Arm, локти *ForeArm, запястья *Hand, бёдра *UpLeg, колени
*Leg, лодыжки *Foot, голова Head, корень Hips), дальше общая функция
canonical_export.build_track с source="motorica", video="" и без глобальной
проверки пола; смещение лодыжка-подошва 6.4 см * (нога файла / нога модели) --
вариант A спеки, нога -- медиана (бедро + голень). Запись
<out>/<имя>.canonical.json (json.dump, ensure_ascii=False, indent=1);
cams.json не пишется: видео нет.

Режимы запуска (python = tools/aist_import/.venv/Scripts/python.exe из корня
репозитория):
  python motorica_export.py --catalog <файл> [--src ...]
    строки каталога для игры (S3, раздел 5 спеки): по танцу с известным
    кодом стиля (часть имени g..: gLH LH, gKR KR, gPO PO, gLO LO, gJZ JZ,
    gTP TP, gCH CH, gCA CA); строка `<имя> <код> full m<номер> motorica
    [music=<путь>] <песня или ->`. Правило музыки, два правила по старшинству
    (specs/studio/music-pick.md, раздел 5): (1) файл wav/<имя>.wav существует
    (S3: только точное совпадение имени) -- токен music= на него, песня --
    часть имени между ch<цифры>_ и последним _NNN; (2) музыки датасета нет,
    но в data/motorica/music_pick/ есть файл <имя танца>.wav (подбор музыки
    для танцев без музыки) -- токен music=data/motorica/music_pick/<имя>.wav,
    названием песни становится title танца из specs/player/music-pick.tsv;
    у танца без музыки и без подобранного трека название остаётся прежним:
    песня из имени файла, а если её нет, прочерк (название трека ставится
    только танцу с токеном подобранной музыки).
    Неизвестный код -- файл пропускается
    и называется в stdout, код возврата 1. Номер -- порядковый внутри
    стиля по порядку имён файлов, с единицы; порядок строк -- стиль по
    порядку словаря KR, LH, LO, PO, JZ, CH, TP, CA, затем номер.
  python motorica_export.py --batch <файл> [--out <каталог>] [--src ...]
    эталоны для танцев из файла (строки без #, первый токен -- имя танца);
    одна неудачная запись не останавливает остальные; пишет
    <out>/batch-summary-motorica.tsv теми же столбцами, что run_batch
    canonical_export.py. В stdout в конце -- отчёт импорта (S4, раздел 6
    спеки): танцы с музыкой, кандидат по номеру без сцепки (файл музыки с
    теми же стилем, танцором и последними тремя цифрами, но другим полным
    именем), без музыки; записи с разбросом медианной длины любой из
    восьми костей больше 1% ((p90 - p10) / медиана) и с медианной высотой
    таза над полом по треку вне 70-110 см (root.height * legLengthCm).
    Код возврата: 0 -- все записи выведены, иначе 1.
"""
import argparse
import json
import os
import re
import sys
from datetime import date

import numpy as np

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

SRC_DEFAULT = "data/motorica/extracted/motorica_dance_dataset"
NO_SONG = "-"               # прочерк вместо названия песни
# подобранная музыка для танцев без музыки датасета (specs/studio/music-pick.md,
# раздел 5); путь токена -- от корня репозитория, прямой слэш
MUSIC_PICK_DIR = "data/motorica/music_pick"
MUSIC_PICK_CREDITS = os.path.join("specs", "player", "music-pick.tsv")
# нужные суставы BVH (спека, раздел 2)
NEEDED = ("Hips", "Head", "LeftArm", "RightArm", "LeftForeArm", "RightForeArm",
          "LeftHand", "RightHand", "LeftUpLeg", "RightUpLeg", "LeftLeg",
          "RightLeg", "LeftFoot", "RightFoot")
# порядок COCO-17 в колонках 5..16: lsho rsho lelb relb lwri rwri lhip rhip
# lkne rkne lank rank (см. canonical_export)
COCO_FROM = ("LeftArm", "RightArm", "LeftForeArm", "RightForeArm",
             "LeftHand", "RightHand", "LeftUpLeg", "RightUpLeg",
             "LeftLeg", "RightLeg", "LeftFoot", "RightFoot")
# порядок стилей в каталоге для игры (спека, раздел 5)
CATALOG_STYLES = ("KR", "LH", "LO", "PO", "JZ", "CH", "TP", "CA")
# код стиля из части имени (g..)
STYLE_CODE = {"gLH": "LH", "gKR": "KR", "gPO": "PO", "gLO": "LO",
              "gJZ": "JZ", "gTP": "TP", "gCH": "CH", "gCA": "CA"}
SONG_RE = re.compile(r"ch\d+_(.+)$")     # песня: после ch<цифры>_
TAIL_RE = re.compile(r"_(\d{3})$")       # последние три цифры имени
# пороги отчёта импорта (раздел 6 спеки)
BONE_SPREAD_MAX = 0.01       # разброс (p90 - p10) / медиана длины кости
ROOT_HEIGHT_CM = (70.0, 110.0)  # медианная высота таза над полом, см

COLUMNS = ("seq", "source", "frames", "skipped", "durationSec", "legLenCm",
           "floorFlag", "minRootHeight", "maxDHeadingDeg", "headingJumpFrames",
           "maxDBoneDeg", "boneJumpFrames", "solveErrP99Deg", "maxSolveErrDeg")


def parse_bvh(path):
    """Разбор BVH-файла: иерархия и кадры.

    Иерархия -- список суставов в порядке обхода в глубину (End Site не
    участвует): словари {name, parent (индекс или None), offset (3,) или
    None, channels (имена), col (первая колонка кадров)}. OFFSET у End Site
    игнорируется. Кадры -- матрица float (кадры, каналы) одним проходом
    numpy.loadtxt по строкам после MOTION (Frames:/Frame Time: пропускаются).
    Возвращает (joints, frames, frame_time).
    """
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        lines = f.read().splitlines()
    joints = []
    n_channels = 0
    stack = []               # открытые блоки: индекс сустава или None (End Site)
    motion_idx = -1
    for i, raw in enumerate(lines):
        s = raw.strip()
        if s == "MOTION":
            motion_idx = i
            break
        if not s or s == "{":
            continue
        if s == "}":
            stack.pop()
            continue
        tok = s.split()
        if tok[0] == "ROOT":
            joints.append({"name": tok[1], "parent": None, "offset": None,
                           "channels": [], "col": n_channels})
            stack.append(len(joints) - 1)
        elif tok[0] == "JOINT":
            joints.append({"name": tok[1], "parent": stack[-1], "offset": None,
                           "channels": [], "col": n_channels})
            stack.append(len(joints) - 1)
        elif tok[0] == "End" and len(tok) > 1 and tok[1].lower() == "site":
            stack.append(None)  # в файлах встречаются оба регистра: End Site / End site
        elif tok[0] == "OFFSET":
            cur = stack[-1] if stack else None
            if cur is not None:
                joints[cur]["offset"] = np.array([float(v) for v in tok[1:4]])
        elif tok[0] == "CHANNELS":
            cur = stack[-1] if stack else None
            if cur is not None:
                k = int(tok[1])
                joints[cur]["channels"] = tok[2:2 + k]
                joints[cur]["col"] = n_channels
                n_channels += k
    if motion_idx < 0:
        raise canonical_export.ExportError(f"в файле нет MOTION: {path}")
    n_frames = 0
    frame_time = 0.0
    data_start = None
    for i in range(motion_idx + 1, len(lines)):
        s = lines[i].strip()
        if not s:
            continue
        if s.startswith("Frames:"):
            n_frames = int(s.split(":")[1])
        elif s.startswith("Frame Time:"):
            frame_time = float(s.split(":")[1])
        else:
            data_start = i
            break
    if data_start is None or n_frames <= 0:
        raise canonical_export.ExportError(f"в файле нет кадров: {path}")
    frames = np.loadtxt(lines[data_start:data_start + n_frames])
    if frames.shape != (n_frames, n_channels):
        raise canonical_export.ExportError(
            f"кадры неожиданной формы {frames.shape} "
            f"(ожидалась ({n_frames}, {n_channels})): {path}")
    return joints, frames, frame_time


def joint_matrices(rot_names, angles):
    """Матрицы поворота сустава по кадрам (кадры, 3, 3): произведение
    поворотов в порядке каналов, первый в списке применяется первым
    (Zrotation Xrotation Yrotation -> Rz @ Rx @ Ry). Углы в градусах."""
    n = angles.shape[0]
    R = np.broadcast_to(np.eye(3), (n, 3, 3)).copy()
    for k, name in enumerate(rot_names):
        a = np.radians(angles[:, k])
        c, s = np.cos(a), np.sin(a)
        o = np.zeros((n, 3, 3))
        ax = name[0].lower()
        if ax == "x":
            o[:, 0, 0] = 1.0
            o[:, 1, 1] = c
            o[:, 1, 2] = -s
            o[:, 2, 1] = s
            o[:, 2, 2] = c
        elif ax == "y":
            o[:, 0, 0] = c
            o[:, 0, 2] = s
            o[:, 1, 1] = 1.0
            o[:, 2, 0] = -s
            o[:, 2, 2] = c
        elif ax == "z":
            o[:, 0, 0] = c
            o[:, 0, 1] = -s
            o[:, 1, 0] = s
            o[:, 1, 1] = c
            o[:, 2, 2] = 1.0
        else:
            raise canonical_export.ExportError(f"неизвестный канал поворота: {name}")
        R = R @ o
    return R


def joints_frames(joints, frames):
    """Мировые позиции всех суставов по кадрам, сантиметры (кадры, суставы, 3).

    Без цикла по кадрам: матрица сустава -- произведение поворотов в порядке
    каналов; мировая матрица G = G_родителя @ R; мировое положение
    P = P_родителя + G_родителя @ t, где t -- значения каналов положения
    сустава, если они есть, иначе OFFSET (вариант A спеки). Корень -- свои
    каналы положения (мировые) и повороты.
    """
    n = frames.shape[0]
    G = np.zeros((n, len(joints), 3, 3))
    P = np.zeros((n, len(joints), 3))
    for j, joint in enumerate(joints):
        cols = joint["channels"]
        if not cols:
            raise canonical_export.ExportError(f"у сустава {joint['name']} нет каналов")
        vals = frames[:, joint["col"]:joint["col"] + len(cols)]
        pos_names = [c for c in cols if c.endswith("position")]
        rot_names = [c for c in cols if c.endswith("rotation")]
        if pos_names:
            t = vals[:, :len(pos_names)]     # Xposition Yposition Zposition
        elif joint["offset"] is not None:
            t = joint["offset"][None, :]
        else:
            raise canonical_export.ExportError(
                f"у сустава {joint['name']} нет ни каналов положения, ни OFFSET")
        R = joint_matrices(rot_names, vals[:, len(pos_names):])
        p = joint["parent"]
        if p is None:
            G[:, j] = R
            P[:, j] = t
        else:
            G[:, j] = G[:, p] @ R
            P[:, j] = P[:, p] + np.einsum("nij,nj->ni", G[:, p], t)
    return P


def leg_length(W, index):
    """Нога файла: медиана (бедро + голень) по файлу, сантиметры (оба борта,
    та же формула, что leg_len в build_track)."""
    seg = [np.linalg.norm(W[:, index[b]] - W[:, index[a]], axis=1)
           for a, b in (("LeftUpLeg", "LeftLeg"), ("LeftLeg", "LeftFoot"),
                        ("RightUpLeg", "RightLeg"), ("RightLeg", "RightFoot"))]
    return float(np.median(np.concatenate((seg[0] + seg[1], seg[2] + seg[3]))))


def model_leg_length(J):
    """Нога модели: медиана (бедро + голень) по суставам покоя J, метры."""
    seg = [float(np.linalg.norm(J[b] - J[a]))
           for a, b in ((smpl_fk.L_HIP, smpl_fk.L_KNEE),
                        (smpl_fk.L_KNEE, smpl_fk.L_ANKLE),
                        (smpl_fk.R_HIP, smpl_fk.R_KNEE),
                        (smpl_fk.R_KNEE, smpl_fk.R_ANKLE))]
    return float(np.median([seg[0] + seg[1], seg[2] + seg[3]]))


def export_one(name, src, model_path, out_dir):
    """Эталон одного танца: bvh/<name>.bvh -> <out>/<name>.canonical.json.

    Кадры с чётным номером -- сетка 60 кадров в секунду (idx -- позиции на
    сетке, t = idx / 60 = номер / 120); раскладка COCO-17 из нужных суставов;
    смещение лодыжка-подошва 6.4 см * (нога файла / нога модели). cams.json
    не пишется. Возвращает словарь build_track (result, summary, lengths,
    frames, ...).
    """
    bvh_path = os.path.join(src, "bvh", name + ".bvh")
    if not os.path.isfile(bvh_path):
        raise canonical_export.ExportError(f"нет файла BVH: {bvh_path}")
    if not os.path.isfile(model_path):
        raise canonical_export.ExportError(f"нет модели SMPL: {model_path}")
    joints, frames, _ = parse_bvh(bvh_path)
    index = {j["name"]: i for i, j in enumerate(joints)}
    missing = [nm for nm in NEEDED if nm not in index]
    if missing:
        raise canonical_export.ExportError(
            f"нет сустава {missing[0]}: {bvh_path}")
    W = joints_frames(joints, frames)            # (N, суставы, 3), см

    Wg = W[0::2]                                 # чётные кадры: сетка 60 в секунду
    # idx -- позиции на сетке 60 кадров в секунду: t = idx / 60 = номер / 120
    # (спека, раздел 4); с номерами источника (0, 2, 4 ...) шаг t был бы 1/30
    idx = np.arange(len(Wg))
    P = np.zeros((len(Wg), 17, 3))
    P[:, 5:17] = Wg[:, [index[nm] for nm in COCO_FROM]]
    H = Wg[:, index["Head"]]
    root = Wg[:, index["Hips"]]

    leg_file = leg_length(W, index)              # см
    J, _parents = smpl_fk.load_model(model_path)
    leg_model = model_leg_length(J)              # метры
    sole = canonical_export.SOLE_OFFSET_CM * leg_file / (leg_model * 100.0)

    t = canonical_export.build_track(name, "motorica", P, H, root, idx, 0,
                                     video="", floor_global=False,
                                     sole_offset_cm=sole)
    os.makedirs(out_dir, exist_ok=True)
    out_path = os.path.join(out_dir, name + ".canonical.json")
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(t["result"], f, ensure_ascii=False, indent=1)
    return t


def song_from_name(name):
    """Песня: часть имени между ch<цифры>_ и последним _NNN; нет -- прочерк."""
    m = SONG_RE.search(name)
    if not m:
        return NO_SONG
    song = TAIL_RE.sub("", m.group(1))
    return song if song else NO_SONG


def name_parts(name):
    """(часть стиля g.., часть танцора s.., последние три цифры) из имени."""
    parts = name.split("_")
    style = parts[1] if len(parts) > 1 else None
    dancer = parts[2] if len(parts) > 2 else None
    m = TAIL_RE.search(name)
    num = m.group(1) if m else None
    return style, dancer, num


def wav_set(src):
    """Имена wav-файлов без расширения в <src>/wav (пустое множество, если
    каталога нет)."""
    wav_dir = os.path.join(src, "wav")
    if not os.path.isdir(wav_dir):
        return set()
    return {f[:-4] for f in os.listdir(wav_dir) if f.endswith(".wav")}


def pick_titles(repo):
    """Название подобранного трека по имени танца из specs/player/music-pick.tsv
    (specs/studio/music-pick.md, раздел 5); пустой dict, если файла нет."""
    path = os.path.join(repo, MUSIC_PICK_CREDITS)
    if not os.path.isfile(path):
        return {}
    titles = {}
    with open(path, "r", encoding="utf-8") as f:
        lines = [ln.rstrip("\n") for ln in f
                 if ln.strip() and not ln.lstrip().startswith("#")]
    if not lines:
        return {}
    header = lines[0].split("\t")
    for ln in lines[1:]:
        row = dict(zip(header, ln.split("\t")))
        titles[row.get("seq", "")] = row.get("title", "")
    return titles


def music_candidate(name, stems):
    """Кандидат по номеру без сцепки (S3): имя файла музыки с теми же
    стилем, танцором и последними тремя цифрами, но другим полным именем;
    нет -- None."""
    style, dancer, num = name_parts(name)
    if style is None or dancer is None or num is None:
        return None
    for stem in stems:
        if stem == name:
            continue
        s2, d2, n2 = name_parts(stem)
        if s2 == style and d2 == dancer and n2 == num:
            return stem
    return None


def run_catalog(args, repo):
    """Режим --catalog: строки каталога для игры (S3, раздел 5 спеки).

    Обходит bvh (--src), код стиля -- часть имени g.. таблицей STYLE_CODE;
    неизвестный код -- файл пропускается и называется в stdout, код
    возврата 1. Правило музыки, два правила по старшинству
    (specs/studio/music-pick.md, раздел 5): токен music= ставится на
    wav/<имя>.wav, если файл существует (точное совпадение имени), иначе,
    если в data/motorica/music_pick/ есть файл <имя танца>.wav, -- на него,
    а названием песни становится title танца из specs/player/music-pick.tsv;
    у танца без музыки и без подобранного трека название остаётся прежним:
    песня из имени файла, а если её нет, прочерк (название трека ставится
    только танцу с токеном подобранной музыки).
    Номер -- порядковый внутри стиля по порядку имён файлов, с единицы.
    Порядок строк: стиль по CATALOG_STYLES (KR, LH, LO, PO, JZ, CH, TP, CA),
    затем номер. Заголовок -- комментарии (#): назначение со ссылкой на
    спеку, дата, правило музыки, итоги (всего, по стилям, с музыкой --
    датасет и подбор вместе). Эталоны не строятся.
    """
    src = args.src if os.path.isabs(args.src) else os.path.join(repo, args.src)
    catalog_path = args.catalog if os.path.isabs(args.catalog) else os.path.join(repo, args.catalog)
    bvh_dir = os.path.join(src, "bvh")
    if not os.path.isdir(bvh_dir):
        sys.exit(f"нет каталога bvh: {bvh_dir}")
    wavs = wav_set(src)
    picks = pick_titles(repo)
    pick_dir = os.path.join(repo, MUSIC_PICK_DIR)
    # путь токена music= -- от корня репозитория, прямой слэш
    wav_dir = os.path.join(src, "wav")
    wav_rel = os.path.relpath(wav_dir, repo)
    if wav_rel.startswith(".."):
        wav_rel = wav_dir
    wav_token_dir = wav_rel.replace(os.sep, "/")

    entries = {}          # код стиля -> [(имя, песня, есть музыка)]
    skipped = []          # файлы с неизвестным кодом стиля
    for fname in sorted(os.listdir(bvh_dir)):
        if not fname.endswith(".bvh"):
            continue
        name = fname[:-4]
        parts = name.split("_")
        code = STYLE_CODE.get(parts[1]) if len(parts) > 1 else None
        if code is None:
            skipped.append(name)
            continue
        entries.setdefault(code, []).append(
            (name, song_from_name(name), name in wavs))

    lines = []
    style_counts = {}
    n_music = 0            # с музыкой всего: и датасет, и подбор
    n_dataset = 0          # музыка датасета (первое правило)
    n_pick = 0             # подобранная музыка (второе правило)
    no_pick_file = []      # строка в music-pick.tsv есть, файла подбора нет
    for code in CATALOG_STYLES:
        dances = entries.get(code, [])
        if not dances:
            continue
        style_counts[code] = len(dances)
        for i, (name, song, music) in enumerate(dances, start=1):
            tok = ""
            title = song
            if music:
                # первое правило: музыка датасета по точному совпадению имени
                tok = f"music={wav_token_dir}/{name}.wav "
                n_dataset += 1
            else:
                # второе правило (specs/studio/music-pick.md, раздел 5):
                # подобранный трек data/motorica/music_pick/<имя>.wav
                pick_title = picks.get(name, "")
                if pick_title and os.path.isfile(os.path.join(pick_dir, name + ".wav")):
                    tok = f"music={MUSIC_PICK_DIR}/{name}.wav "
                    title = " ".join(pick_title.split())
                    n_pick += 1
                else:
                    if pick_title:
                        no_pick_file.append(name)
                    # у танца без подобранного трека название прежнее: песня
                    # из имени файла, а если её нет, прочерк (раздел 5 спеки)
                    title = song
            lines.append(f"{name} {code} full m{i} motorica {tok}{title}")
            n_music += 1 if tok else 0

    counts_text = ", ".join(f"{c} {n}" for c, n in style_counts.items())
    header = [
        "# Каталог полных танцев Motorica для игры (specs/studio/import-motorica.md, "
        "S3, раздел 5).",
        f"# Сборка: {date.today().isoformat()}, tools/aist_import/motorica_export.py --catalog.",
        "# Правило музыки: токен music= ставится, если wav-файл с тем же именем "
        "существует (точное совпадение имени; совпадение одного номера в конце имени "
        "музыкой не считается); если музыки датасета нет и в data/motorica/music_pick/ "
        "есть файл <имя танца>.wav (подбор музыки, specs/studio/music-pick.md), токен "
        "ставится на него, а названием песни становится название подобранного трека "
        "из specs/player/music-pick.tsv; у танца без музыки и без подобранного трека "
        "название прежнее (песня из имени файла или прочерк).",
        f"# Итоги: всего {len(lines)} ({counts_text}), с музыкой {n_music} "
        f"(датасет {n_dataset}, подбор {n_pick}).",
    ]
    if skipped:
        header.append(f"# Пропущено, код стиля неизвестен: {len(skipped)}.")
    with open(catalog_path, "w", encoding="utf-8", newline="\n") as f:
        for line in header:
            f.write(line + "\n")
        for line in lines:
            f.write(line + "\n")

    print(f"каталог: {catalog_path}")
    print(f"итог: танцев {len(lines)} ({counts_text}), с музыкой {n_music} "
          f"(датасет {n_dataset}, подбор {n_pick})")
    if no_pick_file:
        print("строка в specs/player/music-pick.tsv есть, файла подбора нет (%d): %s"
              % (len(no_pick_file), ", ".join(no_pick_file)))
    if skipped:
        print("пропущены, код стиля неизвестен: " + ", ".join(skipped))
    return 1 if skipped else 0


def run_batch(args, repo):
    """Режим --batch: эталоны для танцев из файла + сводка + отчёт импорта.

    Формат списка: строки без #, первый токен -- имя танца; пустые строки
    и строки с # пропускаются. Одна неудачная запись не останавливает
    остальные. Сводка -- <out>/batch-summary-motorica.tsv теми же столбцами,
    что run_batch canonical_export.py. Отчёт в stdout в конце (S4, раздел 6
    спеки): с музыкой, кандидат по номеру без сцепки, без музыки; записи
    с разбросом медианной длины любой из восьми костей больше 1%
    ((p90 - p10) / медиана, lengths build_track) и с медианной высотой таза
    над полом по треку вне 70-110 см (root.height * legLengthCm).
    Возвращает код возврата: 0 -- все записи выведены, иначе 1.
    """
    src = args.src if os.path.isabs(args.src) else os.path.join(repo, args.src)
    model_path = args.smpl_model if os.path.isabs(args.smpl_model) else os.path.join(repo, args.smpl_model)
    out_dir = args.out if os.path.isabs(args.out) else os.path.join(repo, args.out)
    batch_path = args.batch if os.path.isabs(args.batch) else os.path.join(repo, args.batch)
    if not os.path.isfile(batch_path):
        sys.exit(f"нет файла списка: {batch_path}")
    names = []
    with open(batch_path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith("#"):
                continue
            token = line.split()[0]
            if token not in names:
                names.append(token)
    if not names:
        print(f"в {batch_path} нет ни одной записи")
        return 1

    wavs = wav_set(src)
    stems = sorted(wavs)
    rows = []
    failed = []
    with_music = []       # танцы с файлом музыки (точное совпадение имени)
    candidates = []       # кандидат по номеру, без сцепки
    no_music = []         # без музыки и без кандидата
    bone_spread = []      # разброс длины кости больше 1%: (имя, кость, доля)
    root_height = []      # медианная высота таза вне 70-110 см: (имя, см)
    for name in names:
        try:
            t = export_one(name, src, model_path, out_dir)
        except Exception as e:  # одна неудачная запись не останавливает остальные
            failed.append(name)
            print(f"НЕ УДАЛАСЬ {name}: {e}")
            continue
        r = t["summary"]
        rows.append(r)
        print(f"{name}: источник {r['source']}, кадров {r['frames']}, "
              f"пропущено {r['skipped']}, {r['durationSec']:.2f} с, "
              f"floorFlag {r['floorFlag']}, "
              f"maxDHeadingDeg {r['maxDHeadingDeg']:.2f}, "
              f"headingJumpFrames {r['headingJumpFrames']}, "
              f"maxDBoneDeg {r['maxDBoneDeg']:.2f}, "
              f"boneJumpFrames {r['boneJumpFrames']}, "
              f"solveErrP99Deg {r['solveErrP99Deg']:.3f}, "
              f"maxSolveErrDeg {r['maxSolveErrDeg']:.3f}")
        # ---- музыка (S3): сцепка только по точному совпадению имени ----
        if name in wavs:
            with_music.append(name)
        else:
            cand = music_candidate(name, stems)
            if cand is not None:
                candidates.append((name, cand))
            else:
                no_music.append(name)
        # ---- кости и высота таза (раздел 6) ----
        worst_name, worst = None, 0.0
        for bone, v in t["lengths"].items():
            med = float(np.median(v))
            spread = (float(np.percentile(v, 90)) - float(np.percentile(v, 10))) / med
            if spread > worst:
                worst_name, worst = bone, spread
        if worst > BONE_SPREAD_MAX:
            bone_spread.append((name, worst_name, worst))
        heights = np.array([fr["root"]["height"] for fr in t["frames"]])
        med_h = float(np.median(heights)) * r["legLenCm"]
        if not (ROOT_HEIGHT_CM[0] <= med_h <= ROOT_HEIGHT_CM[1]):
            root_height.append((name, med_h))

    tsv_path = os.path.join(out_dir, "batch-summary-motorica.tsv")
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
    print(f"итог: записей {len(names)}, выведено {len(rows)}, не удалось {len(failed)}"
          + (": " + ", ".join(failed) if failed else ""))

    # ---- отчёт импорта (S4, раздел 6) ----
    print(f"танцы с музыкой: {len(with_music)}")
    for name in with_music:
        print(f"  {name}")
    print(f"кандидат по номеру, без сцепки: {len(candidates)}")
    for name, stem in candidates:
        print(f"  {name} -> {stem}.wav")
    print(f"без музыки: {len(no_music)}")
    for name in no_music:
        print(f"  {name}")
    if bone_spread:
        print("разброс медианной длины кости больше 1%:")
        for name, bone, spread in bone_spread:
            print(f"  {name}: {bone} {spread * 100:.2f}%")
    else:
        print("разброс медианной длины кости больше 1%: нет")
    if root_height:
        print(f"медианная высота таза над полом вне "
              f"{ROOT_HEIGHT_CM[0]:.0f}-{ROOT_HEIGHT_CM[1]:.0f} см:")
        for name, h in root_height:
            print(f"  {name}: {h:.1f} см")
    else:
        print(f"медианная высота таза над полом вне "
              f"{ROOT_HEIGHT_CM[0]:.0f}-{ROOT_HEIGHT_CM[1]:.0f} см: нет")
    return 1 if failed else 0


def main():
    ap = argparse.ArgumentParser(
        description="Motorica BVH -> canonical.json (контракт specs/studio/import-motorica.md)")
    group = ap.add_mutually_exclusive_group(required=True)
    group.add_argument("--catalog", help="файл каталога для игры: строка на танец "
                       "`<имя> <код> full m<номер> motorica [music=<путь>] <песня>`, "
                       "эталоны не строятся")
    group.add_argument("--batch", help="файл со списком танцев: строки без #, первый "
                       "токен -- имя танца, пустые строки и строки с # пропускаются")
    ap.add_argument("--out", default="data/derived/trial",
                    help="каталог эталонов и batch-summary-motorica.tsv (режим --batch)")
    ap.add_argument("--src", default=SRC_DEFAULT,
                    help="каталог датасета Motorica (bvh/, wav/)")
    ap.add_argument("--smpl-model", default=canonical_export.DEFAULT_SMPL_MODEL,
                    help="файл модели SMPL (нулевая форма)")
    args = ap.parse_args()

    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

    if args.catalog:
        sys.exit(run_catalog(args, repo))
    sys.exit(run_batch(args, repo))


if __name__ == "__main__":
    main()
