"""Подготовка вариантов звука записей на игровых ступенях скорости с
сохранением высоты тона (specs/player/trial-sound-change.md, Contract,
пункты 1-2; сценарии S7, S13).

На игровых ступенях 0,5; 1,5; 2 окно пробы играет заранее подготовленный
файл: исходник звука записи, растянутый в 1/ступень раз с сохранением
высоты тона (на ступени 0,5 -- растяжение в 2 раза, на 2 -- сжатие в 2).
Растяжение делает программа music_stretch.py (pedalboard, Elastic) тем
же вызовом, что в команде apply инструмента music_pick.py: отдельный
процесс, тот же интерпретатор окружения импортёров. Каждый рабочий
процесс (--jobs) идёт с приоритетом ниже обычного, чтобы партия не
мешала остальной работе.

Исходник звука записи (specs/player/trial-sound.md, раздел 1): путь из
токена music=<путь> строки каталога, а для записи AIST++ (пятый токен
строки smpl или coco) без токена -- пьеса data/aist/audio/wav/mXXN.wav
по части mXXN имени записи. Записи без исходника пропускаются и
считаются. Один исходник готовится один раз, сколько бы записей его ни
использовали. Имя варианта -- имя файла исходника без каталога и
расширения (у записи AIST++ -- имя пьесы, например mLO1; у танца
Motorica -- имя файла подобранной музыки, равное имени танца).

Результат (вне git): data/derived/music-speed/<ступень>/<имя>.wav --
wav 16 бит, частота и число каналов как у исходника; <ступень> пишется
как 0.5, 1.5, 2 (--data-dir команды render переносит каталог вариантов
и манифеста, умолчание -- data/derived/music-speed). Манифест
data/derived/music-speed/manifest.tsv со столбцами speed, file,
source, sourceBytes, sourceHash (sha256 исходника), stretch, sec.
Строка с теми же speed, source, sourceHash и stretch и целым файлом
(длительность файла в пределах 0,05 секунды от sec) -- не
пересобирается (S13). Манифест пишется по ходу: после каждого готового
файла его строка дописывается или заменяется на своём месте, не одним
куском в конце, поэтому партию можно останавливать в любой момент --
сделанное сохраняется; файл манифеста заменяется целиком через
временный файл, обрыв в любой момент (остановка партии, падение
рабочего процесса) не портит его. При записи манифеста прежние строки
не теряются и не дублируются (ключ -- speed и source).

Команды. Запуск из корня репозитория (python =
tools/aist_import/.venv/Scripts/python.exe, PYTHONIOENCODING=utf-8):

  python music_speed.py render [--catalog <файл>]... [--speeds 0.5,1.5,2]
      [--jobs N] [--only <имя>,<имя>] [--data-dir <каталог>]
    готовит недостающие варианты. Каталоги по умолчанию -- все
    specs/player/game-catalog*.txt по алфавиту; --catalog (можно
    несколько) заменяет их. --only оставляет записи с этими именами
    вариантов (манифест при этом дополняется, прежние строки
    сохраняются). --data-dir переносит каталог вариантов и манифеста
    (умолчание -- data/derived/music-speed). Растяжение -- множитель
    1/ступень; каждый готовый файл проверяется: длительность равна
    длительности исходника, делённой на ступень, в пределах 0,05
    секунды, частота и число каналов как у исходника. Файл варианта,
    которого нет в манифесте, но который уже лежит на диске (партия
    была остановлена раньше записи строки), принимается без пересборки:
    если его длительность равна длительности исходника, делённой на
    ступень, в пределах 0,05 секунды, а частота и число каналов как у
    исходника, строка манифеста дописывается с текущими исходником,
    его размером, sha256 и ступенью (файл по этому пути мог появиться
    только от этого инструмента с этим исходником и этой ступенью);
    такие пары считаются в «готово». Строка манифеста пишется после
    каждого готового файла, не одним куском в конце. Параллельность
    --jobs N процессов (умолчание -- число процессоров). Итог на экран:
    исходников, готово (уже лежали, включая принятые без пересборки),
    пересобрано (сделано сейчас), пропущено записей (без исходника),
    не удалось; счёт готово/пересобрано/не удалось ведётся по файлам
    вариантов (пара «исходник, ступень»). Код возврата 0, если нет
    неудач, иначе 1.
  python music_speed.py check [--catalog <файл>]... [--speeds 0.5,1.5,2]
    печатает, у скольких исходников есть файлы всех ступеней, и список
    недостающих файлов; готовность -- существование файла варианта.
    Код возврата 0, если всё готово, иначе 1.
"""
import argparse
import glob
import hashlib
import multiprocessing
import os
import re
import subprocess
import sys
import time

import soundfile as sf

from music_pick import tsv_field

CATALOG_GLOB = os.path.join('specs', 'player', 'game-catalog*.txt')
OUT_DIR = 'data/derived/music-speed'  # умолчание --data-dir render; косые
# черты: путь и строка манифеста
MANIFEST_HEADER = ['speed', 'file', 'source', 'sourceBytes', 'sourceHash',
                   'stretch', 'sec']
DEFAULT_SPEEDS = '0.5,1.5,2'  # игровые ступени (спека, решение по умолчанию)
DUR_TOL_SEC = 0.05  # допуск длительности варианта и целости файла (контракт)
PIECE_RE = re.compile(r'm[A-Z]{2}\d+')  # часть mXXN имени записи AIST++
AIST_SOURCES = ('smpl', 'coco')  # пятый токен строки каталога AIST++
STRETCH_PROGRAM = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), 'music_stretch.py')
BELOW_NORMAL_PRIORITY_CLASS = 0x4000  # win32: приоритет ниже обычного


# ---------- ступени и каталоги ----------

def speed_tag(speed):
    """Имя ступени для каталога вариантов и манифеста: 0.5, 1.5, 2."""
    return '%g' % speed


def parse_speeds(text):
    """Список ступеней из строки через запятую, без повторов, все > 0."""
    out = []
    for part in text.split(','):
        part = part.strip()
        if not part:
            continue
        s = float(part)
        if not s > 0.0:
            raise ValueError('ступень должна быть положительной: %s' % part)
        if all(abs(s - x) > 1e-9 for x in out):
            out.append(s)
    if not out:
        raise ValueError('список ступеней пуст: %s' % text)
    return out


def parse_only(text):
    """Множество имён вариантов из строки через запятую."""
    return {p.strip() for p in text.split(',') if p.strip()}


def catalog_files(explicit):
    """Файлы каталогов: явные или все specs/player/game-catalog*.txt
    по алфавиту."""
    if explicit:
        return list(explicit)
    return sorted(glob.glob(CATALOG_GLOB))


def read_catalog_rows(path):
    """Строки каталога: dict(seq, dataset, music); строки с # и пустые
    пропускаются. dataset -- пятый токен строки (smpl/coco -- запись
    AIST++, motorica, finedance), music -- путь из токена music=."""
    rows = []
    with open(path, 'r', encoding='utf-8') as f:
        for ln in f:
            ln = ln.strip()
            if not ln or ln.startswith('#'):
                continue
            tok = ln.split()
            dataset = tok[4] if len(tok) > 4 else ''
            music = ''
            for t in tok[1:]:
                if t.startswith('music='):
                    music = t[len('music='):]
            rows.append({'seq': tok[0], 'dataset': dataset, 'music': music})
    return rows


def source_for(row):
    """Исходник звука записи (trial-sound.md, раздел 1): токен music=,
    иначе для записи AIST++ пьеса data/aist/audio/wav/mXXN.wav по части
    mXXN имени; None -- исходника нет."""
    if row['music']:
        return row['music']
    if row['dataset'] in AIST_SOURCES:
        m = PIECE_RE.search(row['seq'])
        if m:
            return 'data/aist/audio/wav/%s.wav' % m.group(0)
    return None


def variant_name(source):
    """Имя варианта: имя файла исходника без каталога и расширения."""
    return os.path.splitext(os.path.basename(source))[0]


def variant_path(data_dir, speed, name):
    """Путь варианта: <каталог данных>/<ступень>/<имя>.wav."""
    return '%s/%s/%s.wav' % (data_dir, speed_tag(speed), name)


def manifest_path(data_dir):
    """Путь манифеста: <каталог данных>/manifest.tsv."""
    return data_dir + '/manifest.tsv'


def collect_sources(records, only=None):
    """Уникальные исходники в порядке первого появления: список пар
    (исходник, имя варианта); второе значение -- число записей без
    исходника (считается только без --only: с --only набор сужается до
    записей с этими именами вариантов)."""
    order = []
    seen = set()
    skipped = 0
    for row in records:
        src = source_for(row)
        if src is None:
            if only is None:
                skipped += 1
            continue
        name = variant_name(src)
        if only is not None and name not in only:
            continue
        if src not in seen:
            seen.add(src)
            order.append((src, name))
    return order, skipped


def file_sha256(path):
    """sha256 файла (исходник только читается)."""
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for chunk in iter(lambda: f.read(1 << 20), b''):
            h.update(chunk)
    return h.hexdigest()


# ---------- манифест ----------

def load_manifest(path):
    """Манифест: (все строки как есть, заголовок или None, строки-словари).
    Строки с # и пустые в rows не входят, но в lines сохраняются."""
    if not os.path.isfile(path):
        return [], None, []
    with open(path, 'r', encoding='utf-8') as f:
        lines = [ln.rstrip('\n') for ln in f]
    header = None
    rows = []
    for ln in lines:
        if not ln.strip() or ln.lstrip().startswith('#'):
            continue
        if header is None:
            header = ln.split('\t')
            continue
        rows.append(dict(zip(header, ln.split('\t'))))
    return lines, header, rows


def manifest_row_text(speed, out_path, source, nbytes, sha, stretch, sec):
    """Текст строки манифеста: поля в порядке MANIFEST_HEADER."""
    return '\t'.join(tsv_field(x) for x in
                     (speed_tag(speed), out_path, source, nbytes, sha,
                      '%.6f' % stretch, '%.3f' % sec))


def update_manifest(path, new_rows):
    """Дописывает и заменяет строки манифеста; прежние строки не теряются
    и не дублируются (ключ -- speed и source): строка с тем же ключом
    заменяется на своём месте, новая дописывается в конец, строки
    комментариев и пустые сохраняются как есть. new_rows -- тексты строк
    (поля в порядке MANIFEST_HEADER); при пустом new_rows файл не
    переписывается вовсе. Файл заменяется целиком через временный файл
    и os.replace: обрыв в любой момент (остановка партии, падение
    процесса) оставляет на месте либо прежний, либо новый целый файл --
    манифест не портится."""
    if not new_rows:
        return
    lines, header, _rows = load_manifest(path)
    if header is None:
        body = ['\t'.join(MANIFEST_HEADER)] + list(new_rows)
    else:
        idx_by_key = {}
        header_seen = False
        for i, ln in enumerate(lines):
            if not ln.strip() or ln.lstrip().startswith('#'):
                continue
            if not header_seen:
                header_seen = True
                continue
            r = dict(zip(header, ln.split('\t')))
            key = (r.get('speed', ''), r.get('source', ''))
            if key in idx_by_key:
                lines[i] = None  # повтор ключа в старом файле -- убирается
            else:
                idx_by_key[key] = i
        for txt in new_rows:
            r = dict(zip(MANIFEST_HEADER, txt.split('\t')))
            i = idx_by_key.get((r['speed'], r['source']))
            if i is not None:
                lines[i] = txt
            else:
                lines.append(txt)
        body = [ln for ln in lines if ln is not None]
    d = os.path.dirname(os.path.abspath(path))
    if d:
        os.makedirs(d, exist_ok=True)
    tmp = path + '.tmp'
    with open(tmp, 'w', encoding='utf-8', newline='') as f:
        for ln in body:
            f.write(ln + '\n')
        f.flush()
        os.fsync(f.fileno())
    os.replace(tmp, path)


def variant_is_ready(rows, speed, source, stretch, sha, out_path):
    """Вариант готов и не пересобирается (S13): в манифесте есть строка с
    теми же speed, source, sourceHash и stretch, файл существует и цел --
    его длительность в пределах 0,05 секунды от sec строки."""
    for r in rows:
        if r.get('source', '') != source:
            continue
        try:
            if abs(float(r.get('speed', '')) - speed) > 1e-9:
                continue
            if abs(float(r.get('stretch', '')) - stretch) > 1e-6:
                continue
            sec = float(r.get('sec', ''))
        except ValueError:
            continue
        if r.get('sourceHash', '') != sha:
            continue
        if r.get('file', '') != out_path or not os.path.isfile(out_path):
            continue
        try:
            info = sf.info(out_path)
        except Exception:
            continue
        if abs(info.frames / float(info.samplerate) - sec) > DUR_TOL_SEC:
            continue
        return True
    return False


def manifest_has_key(rows, speed, source):
    """Есть ли в манифесте строка с этой парой (speed, source) -- ключом
    манифеста."""
    for r in rows:
        if r.get('source', '') != source:
            continue
        try:
            if abs(float(r.get('speed', '')) - speed) <= 1e-9:
                return True
        except ValueError:
            continue
    return False


def existing_variant_sec(out_path, src_sr, src_ch):
    """Готовый файл варианта без строки манифеста: длительность, если
    файл читается и частота и число каналов как у исходника, иначе
    None. Длительность против исходника проверяет вызывающий."""
    try:
        info = sf.info(out_path)
    except Exception:
        return None
    if info.samplerate != src_sr or info.channels != src_ch:
        return None
    return info.frames / float(info.samplerate)


# ---------- работа (процессы --jobs) ----------

def _set_below_normal_priority():
    """Приоритет процесса ниже обычного: партия не мешает остальной работе."""
    try:
        if sys.platform == 'win32':
            import ctypes
            k = ctypes.windll.kernel32
            k.SetPriorityClass(k.GetCurrentProcess(),
                               BELOW_NORMAL_PRIORITY_CLASS)
        else:
            os.nice(5)
    except Exception:
        pass


def _init_worker():
    _set_below_normal_priority()


def _build_one(job):
    """Рабочий процесс: растяжение одного исходника на одну ступень
    программой music_stretch.py (тот же вызов, что в apply
    music_pick.py: отдельный процесс, тот же интерпретатор) и проверка
    результата по контракту. Возвращает dict с итогом."""
    (src, name, speed, out_path, sha, nbytes,
     src_sec, src_sr, src_ch) = job
    t0 = time.time()
    res = {'ok': False, 'msg': '', 'sec': 0.0, 'speed': speed, 'name': name,
           'out': out_path, 'source': src, 'sha': sha, 'nbytes': nbytes}
    # У music_stretch.py аргумент -- множитель скорости: длительность
    # выхода равна длительности входа, делённой на factor. Вариант
    # ступени s должен длиться src/s, поэтому factor равен самой ступени;
    # растяжение (множитель длины, столбец stretch манифеста) = 1/ступень.
    factor = float(speed)
    # music_stretch.py пишет sf.write без создания каталогов (в apply
    # каталог уже есть) -- каталог варианта создаём здесь
    d = os.path.dirname(os.path.abspath(out_path))
    if d:
        os.makedirs(d, exist_ok=True)
    env = dict(os.environ)
    env['PYTHONIOENCODING'] = 'utf-8'
    try:
        r = subprocess.run(
            [sys.executable, STRETCH_PROGRAM, src, out_path, '%.4f' % factor],
            capture_output=True, text=True, encoding='utf-8', env=env)
    except Exception as e:
        res['msg'] = 'запуск растяжения не удался: %s' % e
        return res
    if r.returncode != 0 or not os.path.isfile(out_path):
        res['msg'] = ((r.stderr or r.stdout) or
                      'код возврата %d' % r.returncode).strip()
        return res
    try:
        info = sf.info(out_path)
    except Exception as e:
        res['msg'] = 'результат не читается: %s' % e
        return res
    out_sec = info.frames / float(info.samplerate)
    if abs(out_sec - src_sec / speed) > DUR_TOL_SEC:
        res['msg'] = ('длительность %.2f с, ожидалось %.2f с '
                      '(исходник %.2f с / ступень %g)' %
                      (out_sec, src_sec / speed, src_sec, speed))
        return res
    if info.samplerate != src_sr or info.channels != src_ch:
        res['msg'] = ('частота/каналы %d/%d, у исходника %d/%d' %
                      (info.samplerate, info.channels, src_sr, src_ch))
        return res
    res['ok'] = True
    res['sec'] = out_sec
    res['msg'] = '%.1f с -> %.1f с (factor %.4f) за %.0f с' % (
        src_sec, out_sec, factor, time.time() - t0)
    return res


# ---------- команды ----------

def cmd_render(args):
    speeds = parse_speeds(args.speeds)
    only = parse_only(args.only) if args.only else None
    data_dir = args.data_dir.replace('\\', '/').rstrip('/')
    files = catalog_files(args.catalog)
    if not files:
        print('каталоги не найдены: %s' % CATALOG_GLOB)
        return 1
    for p in files:
        if not os.path.isfile(p):
            print('каталог не найден: %s' % p)
            return 1
    records = []
    for p in files:
        records.extend(read_catalog_rows(p))
    sources, skipped = collect_sources(records, only)
    man_path = manifest_path(data_dir)
    _lines, _header, man_rows = load_manifest(man_path)
    jobs = []
    ready = 0
    failed = 0
    for src, name in sources:
        if not os.path.isfile(src):
            print('нет исходника %s (вариант %s)' % (src, name))
            failed += len(speeds)
            continue
        sha = file_sha256(src)
        try:
            info = sf.info(src)
        except Exception as e:
            print('исходник не читается %s: %s' % (src, e))
            failed += len(speeds)
            continue
        src_sec = info.frames / float(info.samplerate)
        nbytes = os.path.getsize(src)
        for speed in speeds:
            out_path = variant_path(data_dir, speed, name)
            stretch = 1.0 / speed
            if variant_is_ready(man_rows, speed, src, stretch, sha, out_path):
                ready += 1
                continue
            # Файл варианта есть, а строки в манифесте нет (партия была
            # остановлена раньше записи строки): принять файл без
            # пересборки, если он подходит, -- файл по этому пути мог
            # появиться только от этого инструмента с этим исходником и
            # этой ступенью.
            accepted = False
            if (os.path.isfile(out_path)
                    and not manifest_has_key(man_rows, speed, src)):
                sec = existing_variant_sec(out_path, info.samplerate,
                                           info.channels)
                if (sec is not None
                        and abs(sec - src_sec / speed) <= DUR_TOL_SEC):
                    ready += 1
                    accepted = True
                    print('принят без пересборки: %s' % out_path)
                    update_manifest(man_path, [manifest_row_text(
                        speed, out_path, src, nbytes, sha, stretch, sec)])
            if accepted:
                continue
            jobs.append((src, name, speed, out_path, sha, nbytes,
                         src_sec, info.samplerate, info.channels))
    rebuilt = 0
    if jobs:
        ctx = multiprocessing.get_context('spawn')
        with ctx.Pool(processes=max(1, min(args.jobs, len(jobs))),
                      initializer=_init_worker) as pool:
            done = 0
            for res in pool.imap_unordered(_build_one, jobs):
                done += 1
                # Строка манифеста -- сразу после каждого готового
                # файла, не одним куском в конце: остановка партии в
                # любой момент не теряет сделанное.
                if res['ok']:
                    rebuilt += 1
                    update_manifest(man_path, [manifest_row_text(
                        res['speed'], res['out'], res['source'],
                        res['nbytes'], res['sha'], 1.0 / res['speed'],
                        res['sec'])])
                    mark = 'готово'
                else:
                    failed += 1
                    mark = 'НЕ УДАЛОСЬ'
                print('  [%d/%d] %s %s: %s -- %s' %
                      (done, len(jobs), speed_tag(res['speed']), res['name'],
                       res['msg'], mark))
    print('итог: исходников %d, готово %d, пересобрано %d, '
          'пропущено записей %d, не удалось %d' %
          (len(sources), ready, rebuilt, skipped, failed))
    return 0 if failed == 0 else 1


def cmd_check(args):
    speeds = parse_speeds(args.speeds)
    files = catalog_files(args.catalog)
    if not files:
        print('каталоги не найдены: %s' % CATALOG_GLOB)
        return 1
    for p in files:
        if not os.path.isfile(p):
            print('каталог не найден: %s' % p)
            return 1
    records = []
    for p in files:
        records.extend(read_catalog_rows(p))
    sources, skipped = collect_sources(records, None)
    missing = []
    full = 0
    for src, name in sources:
        ok = True
        for speed in speeds:
            p = variant_path(OUT_DIR, speed, name)
            if not os.path.isfile(p):
                missing.append('%s (исходник %s)' % (p, src))
                ok = False
        if ok:
            full += 1
    print('исходников: %d, со всеми ступенями (%s): %d, '
          'недостающих файлов: %d, записей без исходника: %d' %
          (len(sources), ', '.join(speed_tag(s) for s in speeds), full,
           len(missing), skipped))
    for m in missing:
        print('  нет %s' % m)
    if not sources:
        print('исходников нет -- готовность не подтверждена')
        return 1
    return 0 if not missing else 1


def main(argv=None):
    ap = argparse.ArgumentParser(
        description='Варианты звука записей на игровых ступенях скорости '
                    '(specs/player/trial-sound-change.md)')
    sub = ap.add_subparsers(dest='command', required=True)

    p = sub.add_parser('render', help='готовит недостающие варианты звука')
    p.add_argument('--catalog', action='append', default=None,
                   help='файл каталога (можно несколько; умолчание -- все '
                        'specs/player/game-catalog*.txt по алфавиту)')
    p.add_argument('--speeds', default=DEFAULT_SPEEDS,
                   help='ступени через запятую (умолчание 0.5,1.5,2)')
    p.add_argument('--jobs', type=int,
                   default=max(1, os.cpu_count() or 1),
                   help='число рабочих процессов (умолчание -- число '
                        'процессоров), приоритет ниже обычного')
    p.add_argument('--only', default=None,
                   help='имена вариантов через запятую: только эти записи')
    p.add_argument('--data-dir', default=OUT_DIR,
                   help='каталог вариантов и манифеста (умолчание '
                        'data/derived/music-speed)')
    p.set_defaults(func=cmd_render)

    p = sub.add_parser('check', help='каких вариантов не хватает')
    p.add_argument('--catalog', action='append', default=None,
                   help='файл каталога (можно несколько; умолчание -- все '
                        'specs/player/game-catalog*.txt по алфавиту)')
    p.add_argument('--speeds', default=DEFAULT_SPEEDS,
                   help='ступени через запятую (умолчание 0.5,1.5,2)')
    p.set_defaults(func=cmd_check)

    args = ap.parse_args(argv)
    return args.func(args)


if __name__ == '__main__':
    sys.exit(main())
