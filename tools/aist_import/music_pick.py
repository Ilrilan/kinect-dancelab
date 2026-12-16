"""Инструмент подбора музыки для танцев без музыки (контракт specs/studio/music-pick.md, разделы 1-3).

Темп танца считается из движения по эталону (data/derived/trial/<seq>.canonical.json),
темп трека -- из звука; метод калибруется на парах «танец -- музыка датасета» с тем
же именем (ворота S2: доля совпадений не ниже 0,9 из 74). Алгоритм темпа (раздел 2
контракта), один и тот же для обоих сигналов:
  движение -- сигнал на кадр: сумма модулей изменения направлений восьми костей
  плюс модули смещения корня (вперёд, в сторону, высота), умноженные на длину
  ноги (legLengthCm); частота 60 кадров в секунду;
  звук -- моно, пересчёт в 22050 Гц; спектр окном 1024 с шагом 256; спектральный
  поток -- положительные приращения логарифма модуля спектра, суммированные по
  частотам; частота огибающей 22050/256 отсчётов в секунду;
  далее для обоих: вычитается скользящее среднее (15 отсчётов), отрицательные
  значения отбрасываются; автокорреляция нормируется (на ac(0) и на длину
  перекрытия); лаги соответствуют 50-250 ударам в минуту; счёт лага --
  ac(lag) + 0,5*ac(2*lag) + 0,25*ac(3*lag); приор -- логнормальный колокол с
  центром 120 ударов в минуту и шириной одна октава; максимум уточняется
  параболой по трём точкам; сила -- значение счёта в максимуме.

Команды (раздел 3 контракта). Запуск из корня репозитория
(python = tools/aist_import/.venv/Scripts/python.exe, PYTHONIOENCODING=utf-8):
  python music_pick.py pool --group <LO|JZ|CH|CA> --queries <запросы через ";">
    --min-sec <число> --max-sec <число> --limit <число> --out-dir <каталог>
    --pool <tsv> [--ccmixter <запрос>] [--archive-list <tsv>]
    собирает кандидатов одной группы из Openverse (лицензии cc0, pdm, by, by-sa;
    форматы mp3, wav, flac, ogg по одному; страницы по 20, пока не собран лимит
    уникальных кандидатов; значение "-" -- в Openverse не искать) и, при
    --ccmixter, из ccMixter (белый список по строке
    license_name: Attribution, Attribution ShareAlike, CC0, Public Domain;
    Noncommercial не берётся). Кандидат проходит, если лицензия из белого списка,
    длительность в пределах от min-sec до max-sec секунд и есть адрес файла.
    Необязательный --archive-list <tsv> добавляет стороны пластинок
    интернет-архива по готовому списку (identifier, group; пустая группа --
    из --group; идентификатор пула ia-<identifier>): для каждой строки
    запрашиваются метаданные элемента, берётся год выпуска не позже 1925
    и ровно один файл VBR MP3 длиной в пределах; лицензия pd, source.json
    получает год выпуска date, метки -- темы записи (subject).
    Скачивание -- в <out-dir>/<id>/<id>.<расширение> (таймаут 60 с, до трёх
    попыток; после ответа 429 пауза 15 секунд), рядом source.json с
    метаданными, строка в pool.tsv
    (id, group, title, creator, license, licenseUrl, sourceUrl, fileUrl, path,
    durationSec, bpm, strength, source; bpm/strength остаются пустыми до
    audio-tempo). Неудачные скачивания и файлы, не декодируемые soundfile.info,
    пропускаются и перечисляются в stdout; пауза между запросами к API не меньше
    0,7 с, между запросами к архиву не меньше 0,5 с; повторный запуск
    пропускает id, уже лежащие в pool.tsv.
  python music_pick.py dance-tempo --catalog <файл> --trial <каталог> --out <tsv>
    все танцы каталога (строки без #); столбцы seq, style, durationSec, bpm,
    strength; длительность -- frameCount/fps эталона.
  python music_pick.py audio-tempo --files <пути...> --out <tsv>
    столбцы path, durationSec, bpm, strength; формат wav, flac, ogg, mp3
    (soundfile). Если единственный аргумент -- существующий файл с не-аудио
    расширением, он читается как список путей (по одному в строке, строки
    с # и пустые пропускаются).
  python music_pick.py audio-tempo --pool <tsv> [--redo <source>]
    второй вид (раздел 3 контракта): темп треков пула, у которых столбец bpm
    пуст; столбцы durationSec, bpm, strength заполняются в самом pool.tsv,
    строки с темпом не трогаются (строка с прочерком в bpm считается имеющей
    темп); файл, который не читается, пропускается и называется в stdout.
    Необязательный --redo <source> пересчитывает также строки, у которых
    source равен значению. Строка источника archive, у которой счёт попал
    в полосу 76-80,5 ударов в минуту (помеха вращения пластинки, раздел 2
    контракта), остаётся без темпа (прочерк в bpm и strength) и в назначение
    не входит; число таких строк печатается как «помеха вращения».
  python music_pick.py calibrate --dances <tsv> --wav-dir <каталог> --out <tsv>
    пары «танец, музыка с тем же именем» (<wav-dir>/<seq>.wav); столбцы seq,
    danceBpm, musicBpm, ratio, match (0 или 1; S2: отношение в пределах 4
    процентов от 1, 2 или 0,5); печатает долю совпадений; код возврата 0 при
    доле не ниже 0,9, иначе 1.
  python music_pick.py match --targets <tsv> --pool <tsv> --out <tsv> [--rejected <файл>]
    назначает треки пула по таблице целей (S4-S6, S9). Трек входит в расчёт,
    если у него есть темп и длина, он проходит фильтр музыки (S9) по своему
    source.json (площадка, название, метки, автор) и не отклонён (--rejected, id
    по одному в строке, файл может не существовать); трек, не прошедший
    фильтр, не берётся ни в одном проходе и ни как повтор. Группа одной
    песни: цели одного стиля, длины в пределах 2 секунд и целевые темпы
    в пределах 3 процентов друг от друга; длина группы -- наибольшая.
    Подходящий трек: группа пула -- своя, «общая» или (для целей JZ и CH)
    соседняя группа раннего джаза (JZ <-> CH, S4), длина не меньше длины
    группы минус 1 секунда (допуск длины, S5), расстояние темпа в
    логарифмической шкале не больше допуска: до 1, 2, 0,5, а для цели с
    основанием original -- только до 1 (S5, поправка 17.12.2026; для всех
    членов группы). Лучший: сначала треки своей группы, затем соседней
    (S4); меньшее расстояние темпа, при равенстве меньший излишек длины,
    при равенстве меньший id. Первый проход с допуском 4 процента: группы
    идут в порядке роста числа подходящих треков; каждый трек достаётся
    одной песне, пока хватает треков, иначе берётся лучший занятый с
    пометкой reused=1. Второй проход с допуском 12 процентов -- для всех
    целей, оставшихся без трека, с пометкой approx=1 (для original --
    тоже только отношение 1, S5). picks.tsv:
    seq, style, targetBpm, basis, danceSec, trackId, trackBpm, trackSec,
    reused, approx, songGroup, status (ok, approx, none); у цели без трека
    поля трека пустые. В stdout -- итог: назначено, из них приблизительных,
    повторно, без кандидата (список имён).
  python music_pick.py apply --picks <tsv> --pool <tsv> --pool-dir <каталог> --music-dir <каталог>
    берёт строки picks со статусом ok и approx и копирует трек в
    <music-dir>/<имя танца>.wav: wav копируется как есть, flac, ogg и mp3
    читаются soundfile и пишутся wav 16 бит; файлы <имя танца>.wav из
    <music-dir>, чьих танцев нет среди назначенных (только имена танцев
    каталога specs/player/game-catalog-motorica.txt), удаляются; файл
    кредитов specs/player/music-pick.tsv переписывается целиком, по строке
    на каждый назначенный танец: seq, title, creator, license, licenseUrl,
    sourceUrl, fileUrl, basis, approx (--pool -- входная таблица пула
    pool.tsv с этими столбцами по id трека).
"""
import argparse
import hashlib
import http.client
import json
import math
import os
import re
import shutil
import sys
import time
import urllib.error
import urllib.parse
import urllib.request

# ccMixter отвечает строкой заголовка длиннее 64 КБ -- http.client обрывает
# соединение (LineTooLong); поднимаем лимит длины строки заголовка
http.client._MAXLINE = 4 * 1024 * 1024

import numpy as np
from scipy import signal
import soundfile as sf

BONES = ['uArmL', 'uArmR', 'lArmL', 'lArmR', 'thighL', 'thighR', 'shinL', 'shinR']
AUDIO_SR = 22050  # частота звука после пересчёта, Гц
SPECTRUM_WINDOW = 1024  # окно спектра, отсчётов
SPECTRUM_HOP = 256  # шаг спектра, отсчётов
BPM_MIN = 50.0
BPM_MAX = 250.0
PRIOR_CENTER = 120.0  # центр приорa, ударов в минуту
PRIOR_WIDTH_OCT = 1.0  # ширина приорa, октав
MATCH_TOL = 0.04  # допуск совпадения темпов, 4 процента (S2)
APPROX_TOL = 0.12  # допуск второго прохода для motion, 12 процентов (S5)
LEN_TOL_SEC = 1.0  # трек не короче танца (группы) минус 1 секунда (S5)
JAZZ_NEIGHBOR = {'JZ': 'CH', 'CH': 'JZ'}  # соседняя группа раннего джаза (S4)
SONG_SEC_TOL = 2.0  # длины в пределах 2 секунд внутри группы одной песни (S6)
SONG_BPM_TOL = 0.03  # целевые темпы в пределах 3 процентов внутри группы (S6)
GATE_FRACTION = 0.9  # ворота калибровки (S2)
CREDITS_OUT = os.path.join('specs', 'player', 'music-pick.tsv')
CATALOG_PATH = os.path.join('specs', 'player', 'game-catalog-motorica.txt')
AUDIO_EXT = ('.wav', '.flac', '.ogg', '.mp3')
COMMON_GROUPS = ('common', 'общая')  # значение group «общая» в pool.tsv
# фильтр музыки (S9, поправки 17.12.2026): музыкальные площадки -- музыка;
# Freesound не берётся; прочие площадки -- по словам в названии, метках,
# жанрах (сравнение по началу слова без регистра); немузыкальные слова
# ищутся и в строке автора (вторая поправка: начитанная статья прошла фильтр
# по названию swing), музыкальные -- нет (строка автора только для
# немузыкальных слов)
MUSIC_HOSTS = ('jamendo.com', 'ccmixter.org', 'freemusicarchive.org',
               'audiomack.com', 'musopen.org')
FORBIDDEN_HOSTS = ('freesound.org',)
MUSIC_WORDS = ('jazz', 'rag', 'ragtime', 'swing', 'blues', 'piano', 'band',
               'orchestra', 'song', 'waltz', 'fox', 'march', 'music',
               'instrumental', 'symphony', 'dance', 'hip hop', 'funk',
               'house', 'techno', 'charleston', 'stomp', 'shimmy')
NONMUSIC_WORDS = ('train', 'speech', 'spoken', 'article', 'voice', 'reading',
                  'narration', 'bird', 'nature', 'noise', 'drone', 'effect',
                  'ambience', 'speaker', 'wikipedia', 'wiki', 'librivox',
                  'audiobook', 'encyclopedia')
WORD_SPLIT_RE = re.compile(r'[^0-9a-zа-яё]+')

# пул кандидатов (разделы 3-4 контракта)
OPENVERSE_LICENSES = ('cc0', 'pdm', 'by', 'by-sa')
OPENVERSE_FORMATS = ('mp3', 'wav', 'flac', 'ogg')  # форматы запрашиваются по одному
OPENVERSE_PAGE_SIZE = 20  # страниц по 20
AUDIO_FORMATS = ('mp3', 'wav', 'flac', 'ogg')
POOL_HEADER = ['id', 'group', 'title', 'creator', 'license', 'licenseUrl',
               'sourceUrl', 'fileUrl', 'path', 'durationSec', 'bpm',
               'strength', 'source']
API_PAUSE_SEC = 0.7  # пауза между запросами к API
DOWNLOAD_TIMEOUT_SEC = 60  # таймаут скачивания
DOWNLOAD_ATTEMPTS = 3  # всего попыток скачивания одного файла
RETRY_PAUSE_SEC = 2.0  # пауза перед повторной попыткой после ошибки
RATE_LIMIT_PAUSE_SEC = 15.0  # пауза после ответа 429 (раздел 4 контракта)
# агент с адресом проекта: без контакта хост Wikimedia отвечает 429
USER_AGENT = ('DanceLab-music-pick/1.0 '
              '(https://github.com/Ilrilan/kinect-dancelab)')
# адрес лицензии ccMixter по её названию (если license_url в ответе нет)
CCMIXTER_LICENSE_URL = {
    'cc0': 'http://creativecommons.org/publicdomain/zero/1.0/',
    'public domain': 'http://creativecommons.org/publicdomain/mark/1.0/',
    'attribution sharealike': 'http://creativecommons.org/licenses/by-sa/',
    'attribution': 'http://creativecommons.org/licenses/by/',
}
# интернет-архив (раздел 4 контракта, дополнение 17.12.2026): оцифровки
# пластинок 78 оборотов; запись не позже 1925 года -- общественное достояние (S3)
ARCHIVE_YEAR_MAX = 1925  # записи до 1925 года включительно
ARCHIVE_PAUSE_SEC = 0.5  # пауза между запросами к архиву
ARCHIVE_MP3_FORMAT = 'VBR MP3'  # формат звукового файла в files
ARCHIVE_LICENSE = 'pd'  # знака лицензии у элемента нет -- общественное достояние
ARCHIVE_LICENSE_URL = 'https://creativecommons.org/publicdomain/mark/1.0/'
# помеха вращения пластинки (раздел 2 контракта, дополнение 17.12.2026):
# щелчок раз за оборот пластинки на 78 оборотов в минуту даёт максимум счёта
# в полосе ARCHIVE_ARTIFACT_BAND; строка источника archive с таким счётом
# остаётся без темпа (прочерк в bpm и strength, вариант C -- раздел
# «Варианты» спеки) и в назначение не входит; повторный счёт с исключёнными
# полосами испробован и надёжного темпа не даёт (измерение T101c5a: кратные
# помехе полосы 115-120 и 50-55, сила ниже 0,2 у 34 из 40 сторон варианта A)
ARCHIVE_ARTIFACT_BAND = (76.0, 80.5)  # полоса помехи вращения (первый счёт)


# ---------- таблицы TSV ----------

def write_tsv(path, header, rows):
    d = os.path.dirname(os.path.abspath(path))
    if d:
        os.makedirs(d, exist_ok=True)
    with open(path, 'w', encoding='utf-8', newline='') as f:
        f.write('\t'.join(header) + '\n')
        for r in rows:
            f.write('\t'.join(str(x) for x in r) + '\n')


def read_tsv(path):
    """Читает TSV с заголовком; строки с # и пустые пропускаются."""
    rows = []
    with open(path, 'r', encoding='utf-8') as f:
        lines = [ln.rstrip('\n') for ln in f]
    data = [ln for ln in lines if ln.strip() and not ln.lstrip().startswith('#')]
    header = data[0].split('\t')
    for ln in data[1:]:
        vals = ln.split('\t')
        rows.append(dict(zip(header, vals)))
    return rows


def read_list_file(path):
    """Список имён (по одному в строке); строки с # и пустые пропускаются."""
    out = []
    with open(path, 'r', encoding='utf-8') as f:
        for ln in f:
            ln = ln.strip()
            if ln and not ln.startswith('#'):
                out.append(ln)
    return out


# ---------- каталог Motorica ----------

def read_catalog(path):
    """Строки каталога: <seq> <стиль> full m<N> motorica [music=<путь>] <песня>.

    Возвращает список dict(seq, style, music); строки с # и пустые пропускаются.
    """
    dances = []
    with open(path, 'r', encoding='utf-8') as f:
        for ln in f:
            ln = ln.strip()
            if not ln or ln.startswith('#'):
                continue
            tok = ln.split()
            music = ''
            for t in tok[1:]:
                if t.startswith('music='):
                    music = t[len('music='):]
            dances.append({'seq': tok[0], 'style': tok[1], 'music': music})
    return dances


# ---------- сигналы ----------

def motion_signal(path):
    """Сигнал движения по эталону (раздел 2 контракта): (частота, сигнал)."""
    with open(path, 'r', encoding='utf-8') as f:
        d = json.load(f)
    L = float(d.get('legLengthCm') or 80.0)
    frames = d['frames']
    n = len(frames)
    B = np.zeros((n, len(BONES), 3))
    R = np.zeros((n, 3))
    for i, fr in enumerate(frames):
        b = fr['bones']
        for j, nm in enumerate(BONES):
            B[i, j] = b[nm]
        r = fr['root']
        R[i] = (r['forward'], r['side'], r['height'])
    e = np.zeros(n)
    # сумма модулей изменения направлений восьми костей
    e[1:] = np.linalg.norm(B[1:] - B[:-1], axis=(1, 2))
    # модули смещения корня (вперёд, в сторону, высота), умноженные на длину ноги
    e[1:] += np.abs(R[1:] - R[:-1]).sum(axis=1) * L
    return float(d['fps']), e


def audio_envelope(path):
    """Огибающая звука через спектральный поток (раздел 2): (частота, сигнал)."""
    x, sr = sf.read(path, dtype='float64')
    if x.ndim > 1:
        x = x.mean(axis=1)  # моно
    if sr != AUDIO_SR:
        g = math.gcd(int(sr), AUDIO_SR)
        x = signal.resample_poly(x, AUDIO_SR // g, int(sr) // g)
    f, t, Z = signal.stft(x, fs=AUDIO_SR, nperseg=SPECTRUM_WINDOW,
                          noverlap=SPECTRUM_WINDOW - SPECTRUM_HOP, boundary=None)
    logm = np.log1p(1000.0 * np.abs(Z))
    flux = np.diff(logm, axis=1)
    flux[flux < 0] = 0.0  # только положительные приращения
    return AUDIO_SR / float(SPECTRUM_HOP), flux.sum(axis=0)


# ---------- темп ----------

def tempo(env, fps):
    """Темп сигнала по автокорреляции (раздел 2 контракта): (bpm, сила).

    Для короткого или пустого сигнала возвращает (0.0, 0.0).
    """
    e = env - np.convolve(env, np.ones(15) / 15.0, mode='same')
    e = np.maximum(e, 0.0)  # отрицательные значения отбрасываются
    e = e - e.mean()
    n = e.shape[0]
    lags = np.arange(int(60.0 * fps / BPM_MAX), int(60.0 * fps / BPM_MIN) + 1)
    if n < 4 * lags[-1] + 2 or np.max(np.abs(e)) <= 0.0:
        return 0.0, 0.0
    ac = signal.correlate(e, e, mode='full')[n - 1:]
    ac = ac / (ac[0] + 1e-12)
    # нормировка на длину перекрытия (меньшая надёжность краёв)
    ac = ac * n / np.maximum(n - np.arange(n), 1)
    sc = ac[lags] + 0.5 * ac[np.minimum(2 * lags, n - 1)] + 0.25 * ac[np.minimum(3 * lags, n - 1)]
    bpms = 60.0 * fps / lags
    prior = np.exp(-0.5 * (np.log2(bpms / PRIOR_CENTER) / PRIOR_WIDTH_OCT) ** 2)
    total = sc * prior
    i = int(np.argmax(total))
    # максимум уточняется параболой по трём точкам
    shift = 0.0
    if 0 < i < len(total) - 1:
        y0, y1, y2 = total[i - 1], total[i], total[i + 1]
        den = y0 - 2.0 * y1 + y2
        if den != 0.0:
            shift = 0.5 * (y0 - y2) / den
            shift = min(max(shift, -1.0), 1.0)
    bpm = 60.0 * fps / (lags[i] + shift)
    # сила -- значение счёта в максимуме (та же парабола, без приорa)
    strength = float(sc[i])
    if 0 < i < len(sc) - 1:
        strength = float(sc[i] - 0.25 * (sc[i - 1] - sc[i + 1]) * shift)
    return float(bpm), max(strength, 0.0)


# ---------- пул кандидатов (разделы 3-4 контракта) ----------

def tsv_field(value):
    """Поле TSV: без табуляции и переводов строк."""
    return str(value if value is not None else '').replace(
        '\t', ' ').replace('\r', ' ').replace('\n', ' ').strip()


def append_pool_row(path, row):
    """Дописывает строку пула; при создании файла пишет заголовок."""
    d = os.path.dirname(os.path.abspath(path))
    if d:
        os.makedirs(d, exist_ok=True)
    new = not os.path.isfile(path) or os.path.getsize(path) == 0
    with open(path, 'a', encoding='utf-8', newline='') as f:
        if new:
            f.write('\t'.join(POOL_HEADER) + '\n')
        f.write('\t'.join(tsv_field(x) for x in row) + '\n')


def http_get(url, timeout=DOWNLOAD_TIMEOUT_SEC):
    """GET с таймаутом; тело ответа как байты.

    Referer -- origin адреса: у файлов ccMixter антихотлинк, без него 403.
    """
    parts = urllib.parse.urlsplit(url)
    origin = '%s://%s/' % (parts.scheme, parts.netloc)
    req = urllib.request.Request(url, headers={'User-Agent': USER_AGENT,
                                               'Referer': origin})
    with urllib.request.urlopen(req, timeout=timeout) as resp:
        return resp.read()


def http_get_json(url):
    return json.loads(http_get(url).decode('utf-8', 'replace'))


def download_file(url, dst):
    """Скачивает файл (таймаут 60 с, до трёх попыток; после ответа 429 пауза
    15 секунд, раздел 4 контракта). True при успехе."""
    err = None
    for attempt in range(1, DOWNLOAD_ATTEMPTS + 1):
        pause = RETRY_PAUSE_SEC
        try:
            data = http_get(url)
            with open(dst, 'wb') as f:
                f.write(data)
            return True
        except urllib.error.HTTPError as e:
            err = e
            if e.code == 429:
                pause = RATE_LIMIT_PAUSE_SEC
        except Exception as e:  # ошибка сети или HTTP
            err = e
        if attempt < DOWNLOAD_ATTEMPTS:
            time.sleep(pause)
    print('  не скачано %s: %s' % (url, err))
    return False


def format_from_url(url):
    """Расширение аудио из адреса файла ('' если не аудио или не известно)."""
    tail = url.split('?')[0].rsplit('/', 1)[-1]
    if '.' not in tail:
        return ''
    ext = tail.rsplit('.', 1)[1].lower()
    return ext if ext in AUDIO_FORMATS else ''


def openverse_filetype(item, url):
    """Формат файла по полю filetype; mp32 -- это mp3; иначе по адресу."""
    ft = str(item.get('filetype') or '').strip().lower()
    if ft == 'mp32':
        return 'mp3'
    if ft in AUDIO_FORMATS:
        return ft
    return format_from_url(url)


def openverse_candidate(item, min_sec, max_sec):
    """Кандидат из результата Openverse или строка-причина пропуска."""
    lic = str(item.get('license') or '').strip().lower()
    if lic not in OPENVERSE_LICENSES:
        return 'license'
    cid = str(item.get('id') or '').strip()
    if not cid:
        return 'id'
    url = str(item.get('url') or '').strip()
    if not url:
        return 'url'
    ext = openverse_filetype(item, url)
    if not ext:
        return 'format'
    dur = item.get('duration')
    if not dur:
        return 'duration'
    sec = float(dur) / 1000.0  # длительность в миллисекундах
    if sec < min_sec or sec > max_sec:
        return 'duration'
    version = str(item.get('license_version') or '').strip()
    tags = [str(t.get('name') or '').strip() for t in (item.get('tags') or [])]
    return {
        'id': cid,
        'title': str(item.get('title') or ''),
        'creator': str(item.get('creator') or ''),
        'license': ' '.join(x for x in (lic, version) if x),
        'licenseUrl': str(item.get('license_url') or ''),
        'sourceUrl': str(item.get('foreign_landing_url') or ''),
        'fileUrl': url,
        'ext': ext,
        'durationSec': sec,
        'source': 'openverse',
        'genres': [str(g) for g in (item.get('genres') or [])],
        'tags': [t for t in tags if t],
        'bpm': '',
    }


def ccmixter_license_ok(name):
    """Белый список по строке license_name: Attribution, Attribution
    ShareAlike, CC0, Public Domain (любой версии); Noncommercial не берётся."""
    n = (name or '').lower()
    if not n or 'noncommercial' in n:
        return False
    return ('attribution' in n or 'cc0' in n or 'public domain' in n)


def ccmixter_license_url(name):
    """Адрес лицензии по её названию (запасной вариант, если license_url нет)."""
    n = (name or '').lower()
    if 'cc0' in n:
        return CCMIXTER_LICENSE_URL['cc0']
    if 'public domain' in n:
        return CCMIXTER_LICENSE_URL['public domain']
    if 'sharealike' in n and 'attribution' in n:
        return CCMIXTER_LICENSE_URL['attribution sharealike']
    return CCMIXTER_LICENSE_URL['attribution']


def ccmixter_file(item):
    """Первый подходящий файл: (download_url, расширение); mp3 предпочитается."""
    best = ('', '')
    for f in item.get('files') or []:
        url = str(f.get('download_url') or '').strip()
        if not url:
            continue
        ext = ''
        info = f.get('file_format_info') or {}
        ext = str(info.get('default-ext') or '').strip().lower()
        if ext not in AUDIO_FORMATS:
            fmt = str(info.get('format-name') or '').lower()
            ext = ('mp3' if 'mp3' in fmt else
                   'flac' if 'flac' in fmt else
                   'ogg' if ('ogg' in fmt or 'vorbis' in fmt) else
                   'wav' if ('wav' in fmt or 'wave' in fmt) else '')
        if ext not in AUDIO_FORMATS:
            ext = format_from_url(url)
        if not ext:
            continue
        if ext == 'mp3':
            return url, ext
        if not best[0]:
            best = (url, ext)
    return best


def ia_str_list(value):
    """Строки поля метаданных архива, которое бывает строкой или массивом."""
    if isinstance(value, list):
        return [str(v).strip() for v in value if str(v).strip()]
    s = str(value or '').strip()
    return [s] if s else []


def ia_year(value):
    """Год выпуска: первые четыре цифры поля date (None, если года нет)."""
    items = ia_str_list(value)
    m = re.search(r'\d{4}', items[0]) if items else None
    return int(m.group(0)) if m else None


def ia_length_sec(value):
    """Длительность файла из поля length в секундах (None, если не число);
    archive.org пишет и секунды, и минуты:секунды."""
    s = str(value or '').strip()
    if not s:
        return None
    try:
        parts = [float(p) for p in s.split(':')]
    except ValueError:
        return None
    sec = 0.0
    for p in parts:
        sec = sec * 60.0 + p
    return sec


def archive_candidate(identifier, group, meta, fname, sec, year):
    """Кандидат из элемента интернет-архива (раздел 4 контракта): лицензия
    pd, страницы и файла от архива, метки -- темы записи (subject), год
    выпуска отдельным полем date."""
    return {
        'id': 'ia-' + identifier,
        'group': group,
        'title': str(meta.get('title') or ''),
        'creator': '; '.join(ia_str_list(meta.get('creator'))),
        'license': ARCHIVE_LICENSE,
        'licenseUrl': ARCHIVE_LICENSE_URL,
        'sourceUrl': 'https://archive.org/details/' + identifier,
        'fileUrl': 'https://archive.org/download/%s/%s' % (
            identifier, urllib.parse.quote(fname)),
        'ext': 'mp3',
        'durationSec': sec,
        'source': 'archive',
        'genres': [],
        'tags': ia_str_list(meta.get('subject')),
        'bpm': '',
        'date': year,
    }


def safe_id(cid):
    """Идентификатор как имя каталога/файла: только буквы, цифры, . _ -"""
    return ''.join(c if (c.isalnum() and c.isascii()) or c in '._-' else '_'
                   for c in cid)


def write_source_json(ddir, cid, fname, sec, cand, group):
    """source.json рядом с файлом: название, автор, лицензия и её адрес, адрес
    страницы, адрес файла, длительность, жанры, метки, источник."""
    doc = {
        'id': cid,
        'group': group,
        'source': cand['source'],
        'title': cand['title'],
        'creator': cand['creator'],
        'license': cand['license'],
        'licenseUrl': cand['licenseUrl'],
        'sourceUrl': cand['sourceUrl'],
        'fileUrl': cand['fileUrl'],
        'file': fname,
        'durationSec': round(sec, 2),
        'genres': cand['genres'],
        'tags': cand['tags'],
    }
    if cand.get('bpm') not in ('', None):
        doc['bpm'] = cand['bpm']
    if cand.get('date') not in ('', None):
        doc['date'] = cand['date']  # год выпуска (интернет-архив, S3)
    with open(os.path.join(ddir, 'source.json'), 'w', encoding='utf-8') as f:
        json.dump(doc, f, ensure_ascii=False, indent=2)


def cmd_pool(args):
    # «-» в --queries означает «в Openverse не искать» (только --archive-list)
    queries = ([] if (args.queries or '').strip() == '-' else
               [q.strip() for q in args.queries.split(';') if q.strip()])
    ccmixter_queries = [q.strip() for q in (args.ccmixter or '').split(';')
                        if q.strip()]
    os.makedirs(args.out_dir, exist_ok=True)
    # повторный запуск пропускает id и адреса файлов, уже лежащие в pool.tsv
    known_ids, known_urls = set(), set()
    if os.path.isfile(args.pool):
        for r in read_tsv(args.pool):
            known_ids.add(r.get('id', ''))
            known_urls.add(r.get('fileUrl', ''))
    stats = {'seen': 0, 'passed': 0, 'downloaded': 0, 'skip': {},
             'failed': [], 'bad_decode': [], 'bad_duration': []}

    def skip(reason):
        stats['skip'][reason] = stats['skip'].get(reason, 0) + 1

    def try_candidate(cand, group):
        """Фильтр, скачивание, source.json, строка в pool.tsv.
        Возвращает True, если трек добавлен в пул."""
        cid = cand['id']
        if cid in known_ids:
            skip('duplicate-id')
            return False
        if cand['fileUrl'] in known_urls:
            skip('duplicate-file')
            return False
        stats['passed'] += 1
        ddir = os.path.join(args.out_dir, safe_id(cid))
        os.makedirs(ddir, exist_ok=True)
        fname = safe_id(cid) + '.' + cand['ext']
        dst = os.path.join(ddir, fname)
        if not download_file(cand['fileUrl'], dst):
            stats['failed'].append(cid)
            shutil.rmtree(ddir, ignore_errors=True)
            return False
        try:
            info = sf.info(dst)  # файл должен декодироваться soundfile.info
        except Exception as e:
            print('  не декодируется %s: %s' % (dst, e))
            stats['bad_decode'].append(cid)
            shutil.rmtree(ddir, ignore_errors=True)
            return False
        sec = info.frames / float(info.samplerate)
        if sec < args.min_sec or sec > args.max_sec:
            print('  длительность не в пределах (%.0f с): %s' % (sec, cid))
            stats['bad_duration'].append(cid)
            shutil.rmtree(ddir, ignore_errors=True)
            return False
        write_source_json(ddir, cid, fname, sec, cand, group)
        rel = os.path.join(args.out_dir, safe_id(cid), fname).replace(os.sep, '/')
        append_pool_row(args.pool, [cid, group, cand['title'],
                                    cand['creator'], cand['license'],
                                    cand['licenseUrl'], cand['sourceUrl'],
                                    cand['fileUrl'], rel, '%.2f' % sec,
                                    '', '', cand['source']])
        known_ids.add(cid)
        known_urls.add(cand['fileUrl'])
        stats['downloaded'] += 1
        print('  [%d/%d] %s (%.0f с, %s)' % (stats['downloaded'], args.limit,
                                             cid, sec, cand['ext']))
        return True

    for q in queries:
        if stats['downloaded'] >= args.limit:
            break
        print('запрос Openverse: %s' % q)
        for fmt in OPENVERSE_FORMATS:
            if stats['downloaded'] >= args.limit:
                break
            page = 1
            while stats['downloaded'] < args.limit:
                url = 'https://api.openverse.org/v1/audio/?' + urllib.parse.urlencode(
                    {'q': q, 'license': ','.join(OPENVERSE_LICENSES),
                     'page_size': OPENVERSE_PAGE_SIZE, 'page': page,
                     'filetype': fmt})
                try:
                    data = http_get_json(url)
                except Exception as e:
                    # пусто или ошибка по формату -- нормально, продолжаем
                    print('  нет ответа (%s, %s, стр. %d): %s' % (q, fmt, page, e))
                    time.sleep(API_PAUSE_SEC)
                    break
                results = data.get('results') or []
                if not results:
                    break
                for item in results:
                    stats['seen'] += 1
                    if stats['downloaded'] >= args.limit:
                        break
                    cand = openverse_candidate(item, args.min_sec, args.max_sec)
                    if isinstance(cand, str):
                        skip(cand)
                        continue
                    try_candidate(cand, args.group)
                page_count = int(data.get('page_count') or 0)
                if page >= max(page_count, 1):
                    break
                page += 1
                time.sleep(API_PAUSE_SEC)
            time.sleep(API_PAUSE_SEC)

    for q in ccmixter_queries:
        if stats['downloaded'] >= args.limit:
            break
        print('запрос ccMixter: %s' % q)
        url = 'http://ccmixter.org/api/query?' + urllib.parse.urlencode(
            {'f': 'json', 'limit': 20, 'search': q})
        try:
            items = http_get_json(url)
        except Exception as e:
            print('  нет ответа ccMixter: %s' % e)
            items = []
        if not isinstance(items, list):
            print('  неожиданный ответ ccMixter (не список)')
            items = []
        for item in items:
            stats['seen'] += 1
            if stats['downloaded'] >= args.limit:
                break
            name = str(item.get('license_name') or '')
            if not ccmixter_license_ok(name):
                skip('license')
                continue
            furl, ext = ccmixter_file(item)
            if not furl:
                skip('file')
                continue
            uid = str(item.get('upload_id') or '').strip()
            if not uid:
                uid = hashlib.md5(furl.encode('utf-8')).hexdigest()[:12]
            extra = item.get('upload_extra') or {}
            tags = [t for t in str(extra.get('usertags') or '').replace(',', ' ').split() if t]
            cand = {
                'id': 'ccm-' + uid,
                'title': str(item.get('upload_name') or ''),
                'creator': str(item.get('user_name') or ''),
                'license': name,
                'licenseUrl': str(item.get('license_url') or '') or ccmixter_license_url(name),
                'sourceUrl': str(item.get('file_page_url') or ''),
                'fileUrl': furl,
                'ext': ext,
                'durationSec': None,  # неизвестна до скачивания -- проверяется после
                'source': 'ccmixter',
                'genres': [],
                'tags': tags,
                'bpm': str(extra.get('bpm') or ''),
            }
            try_candidate(cand, args.group)
        time.sleep(API_PAUSE_SEC)

    # стороны пластинок интернет-архива по готовому списку (раздел 4
    # контракта); обрабатываются после Openverse и ccMixter
    if args.archive_list:
        for r in read_tsv(args.archive_list):
            if stats['downloaded'] >= args.limit:
                break
            stats['seen'] += 1
            identifier = str(r.get('identifier') or '').strip()
            group = str(r.get('group') or '').strip() or args.group
            if not identifier:
                skip('identifier')
                continue
            time.sleep(ARCHIVE_PAUSE_SEC)
            try:
                data = http_get_json(
                    'https://archive.org/metadata/' + identifier)
            except Exception as e:
                print('  нет метаданных архива %s: %s' % (identifier, e))
                skip('metadata')
                continue
            meta = data.get('metadata') or {}
            year = ia_year(meta.get('date'))
            if year is None or year > ARCHIVE_YEAR_MAX:
                skip('date')
                continue
            mp3 = [f for f in (data.get('files') or [])
                   if str(f.get('format') or '').strip() == ARCHIVE_MP3_FORMAT]
            if len(mp3) != 1:
                skip('files')
                continue
            fname = str(mp3[0].get('name') or '').strip()
            sec = ia_length_sec(mp3[0].get('length'))
            if not fname or sec is None:
                skip('duration')
                continue
            if sec < args.min_sec or sec > args.max_sec:
                skip('duration')
                continue
            try_candidate(archive_candidate(identifier, group, meta, fname,
                                            sec, year), group)

    print('итог: просмотрено %d, прошло фильтр %d, скачано %d (лимит %d)' %
          (stats['seen'], stats['passed'], stats['downloaded'], args.limit))
    print('пропущено по причинам: %s' %
          ', '.join('%s: %d' % kv for kv in sorted(stats['skip'].items())))
    if stats['failed']:
        print('не скачано (%d): %s' % (len(stats['failed']),
                                       ', '.join(stats['failed'])))
    if stats['bad_decode']:
        print('не декодируется (%d): %s' % (len(stats['bad_decode']),
                                            ', '.join(stats['bad_decode'])))
    if stats['bad_duration']:
        print('длительность не в пределах (%d): %s' % (len(stats['bad_duration']),
                                                       ', '.join(stats['bad_duration'])))
    return 0


# ---------- команды ----------

def cmd_dance_tempo(args):
    dances = read_catalog(args.catalog)
    rows = []
    missing = []
    for dnc in dances:
        path = os.path.join(args.trial, dnc['seq'] + '.canonical.json')
        if not os.path.isfile(path):
            missing.append(dnc['seq'])
            continue
        fps, sig = motion_signal(path)
        bpm, strength = tempo(sig, fps)
        # длительность танца -- число кадров эталона на частоту кадров
        rows.append((dnc['seq'], dnc['style'], '%.2f' % (len(sig) / fps),
                     '%.2f' % bpm, '%.4f' % strength))
    write_tsv(args.out, ['seq', 'style', 'durationSec', 'bpm', 'strength'], rows)
    if missing:
        print('нет эталона (%d): %s' % (len(missing), ', '.join(missing)))
    print('танцев: %d, строк: %d -> %s' % (len(dances), len(rows), args.out))
    return 0 if not missing else 1


def audio_tempo_pool(pool_path, redo=None):
    """Второй вид audio-tempo (раздел 3 контракта): темп треков пула на месте.

    Для строк pool.tsv с пустым bpm считает темп файла по столбцу path и
    заполняет столбцы durationSec, bpm, strength в самом pool.tsv; строки с
    темпом не трогает (строка с прочерком в bpm считается имеющей темп);
    файл, который не читается, пропускает и называет.
    redo -- значение source (аргумент --redo): строки, у которых source равен
    ему, пересчитываются тоже (в том числе строки с прочерком).
    Помеха вращения пластинки (раздел 2 контракта): строка источника archive,
    у которой счёт попал в полосу ARCHIVE_ARTIFACT_BAND, остаётся без темпа
    (прочерк в bpm и strength, durationSec заполняется) и в назначение не
    входит; такие строки попадают в счётчик «помеха вращения».
    """
    with open(pool_path, 'r', encoding='utf-8') as f:
        lines = [ln.rstrip('\n') for ln in f]
    data = [ln for ln in lines if ln.strip() and not ln.lstrip().startswith('#')]
    header = data[0].split('\t')
    rows = [dict(zip(header, ln.split('\t'))) for ln in data[1:]]
    filled, artifact, bad = 0, 0, []
    for r in rows:
        has_bpm = bool(str(r.get('bpm', '') or '').strip())
        source = str(r.get('source', '') or '').strip()
        if has_bpm and source != redo:
            continue  # строки с темпом не трогаются (кроме --redo <source>)
        path = r.get('path', '')
        try:
            info = sf.info(path)
            fps_env, sig = audio_envelope(path)
        except Exception as e:
            print('  не читается %s: %s' % (path, e))
            bad.append(path)
            continue
        bpm, strength = tempo(sig, fps_env)
        r['durationSec'] = '%.2f' % (info.frames / float(info.samplerate))
        # помеха вращения пластинки: счёт в полосе помехи -- строка остаётся
        # без темпа (вариант C, раздел 2 контракта)
        if (source == 'archive' and
                ARCHIVE_ARTIFACT_BAND[0] <= bpm <= ARCHIVE_ARTIFACT_BAND[1]):
            r['bpm'] = '-'
            r['strength'] = '-'
            artifact += 1
        else:
            r['bpm'] = '%.2f' % bpm
            r['strength'] = '%.4f' % strength
        filled += 1
    with open(pool_path, 'w', encoding='utf-8', newline='') as f:
        f.write('\t'.join(header) + '\n')
        for r in rows:
            f.write('\t'.join(str(r.get(c, '')) for c in header) + '\n')
    print('строк: %d, заполнено: %d, помеха вращения: %d, '
          'не читается: %d -> %s' %
          (len(rows), filled, artifact, len(bad), pool_path))
    if bad:
        print('не читается (%d): %s' % (len(bad), ', '.join(bad)))
    return 0


def cmd_audio_tempo(args):
    if args.pool:
        return audio_tempo_pool(args.pool, redo=args.redo)
    if args.redo:
        print('audio-tempo: --redo работает только с --pool')
        return 2
    if not args.out:
        print('audio-tempo: в режиме --files нужен --out')
        return 2
    files = list(args.files)
    if len(files) == 1 and os.path.isfile(files[0]) and not files[0].lower().endswith(AUDIO_EXT):
        files = read_list_file(files[0])
    rows = []
    for p in files:
        info = sf.info(p)
        fps_env, sig = audio_envelope(p)
        bpm, strength = tempo(sig, fps_env)
        rows.append((p, '%.2f' % (info.frames / float(info.samplerate)), '%.2f' % bpm, '%.4f' % strength))
    write_tsv(args.out, ['path', 'durationSec', 'bpm', 'strength'], rows)
    print('файлов: %d -> %s' % (len(rows), args.out))
    return 0


def ratio_match(ratio):
    """S2: отношение в пределах 4 процентов от 1, 2 или 0,5."""
    return any(abs(ratio / t - 1.0) <= MATCH_TOL for t in (1.0, 2.0, 0.5))


def url_host(url):
    """Имя хоста адреса строчными ('' при пустом адресе или ошибке)."""
    try:
        return (urllib.parse.urlsplit(str(url)).hostname or '').lower()
    except ValueError:
        return ''


def host_is(host, base):
    """Хост равен base или является его поддоменом."""
    return host == base or host.endswith('.' + base)


def word_hits(words, strings):
    """Найденные слова из списка: по началу слова без регистра; многословное
    слово (например «hip hop») -- подряд идущие слова текста. Разделители --
    любые символы, кроме цифр и латинских/русских букв."""
    seq = []
    for s in strings:
        seq.extend(p for p in WORD_SPLIT_RE.split(str(s).lower()) if p)
    hits = set()
    for w in words:
        parts = w.split()
        n = len(parts)
        for i in range(len(seq) - n + 1):
            if all(seq[i + j].startswith(parts[j]) for j in range(n)):
                hits.add(w)
                break
    return hits


def is_music(source_json):
    """Фильтр музыки (S9, поправки 17.12.2026) по source.json трека:
    музыкальная площадка -- музыка; треки ccMixter -- музыка; Freesound не
    берётся; прочие площадки -- музыка, только если в названии, метках или
    жанрах есть музыкальное слово и нет ни одного немузыкального; немузыкальные
    слова ищутся и в строке автора (вторая поправка), музыкальные -- нет
    (строка автора служит только для немузыкальных слов). Без source.json
    трек не берётся."""
    if not source_json:
        return False
    host = url_host(source_json.get('sourceUrl') or source_json.get('fileUrl'))
    if any(host_is(host, b) for b in MUSIC_HOSTS):
        return True
    if str(source_json.get('source') or '').strip().lower() == 'ccmixter':
        return True  # треки ccMixter -- музыка
    if any(host_is(host, b) for b in FORBIDDEN_HOSTS):
        return False
    strings = [str(source_json.get('title') or '')]
    strings += [str(t) for t in (source_json.get('tags') or [])]
    strings += [str(g) for g in (source_json.get('genres') or [])]
    if word_hits(NONMUSIC_WORDS, strings + [str(source_json.get('creator') or '')]):
        return False
    return bool(word_hits(MUSIC_WORDS, strings))


def cmd_calibrate(args):
    dances = {r['seq']: r for r in read_tsv(args.dances)}
    wavs = set()
    if os.path.isdir(args.wav_dir):
        wavs = {f[:-4] for f in os.listdir(args.wav_dir) if f.lower().endswith('.wav')}
    rows = []
    matched = 0
    for seq in sorted(set(dances) & wavs):
        dance_bpm = float(dances[seq]['bpm'])
        fps_env, env = audio_envelope(os.path.join(args.wav_dir, seq + '.wav'))
        music_bpm, _ = tempo(env, fps_env)
        ratio = dance_bpm / music_bpm if music_bpm > 0 else 0.0
        m = 1 if (music_bpm > 0 and dance_bpm > 0 and ratio_match(ratio)) else 0
        matched += m
        rows.append((seq, '%.2f' % dance_bpm, '%.2f' % music_bpm, '%.4f' % ratio, m))
    write_tsv(args.out, ['seq', 'danceBpm', 'musicBpm', 'ratio', 'match'], rows)
    fraction = matched / float(len(rows)) if rows else 0.0
    print('пар: %d, совпадений: %d, доля: %.4f' % (len(rows), matched, fraction))
    return 0 if fraction >= GATE_FRACTION else 1


def tempo_distance(track_bpm, dance_bpm, basis='motion'):
    """Расстояние темпа в логарифмической шкале (октавы): до 1, 2, 0,5 (S5);
    для цели с основанием original -- только до 1 (поправка 17.12.2026)."""
    targets = (0.0,) if basis == 'original' else (0.0, 1.0, -1.0)
    r = track_bpm / dance_bpm
    return min(abs(math.log2(r) - t) for t in targets)


def song_groups(targets):
    """Группы одной песни (S6): цели одного стиля, у которых длины отличаются
    не больше чем на 2 секунды и целевые темпы не больше чем на 3 процента
    друг от друга (попарно внутри группы); длина группы -- наибольшая из
    длин. Возвращает список dict(style, members (цели), idx (индексы целей),
    sec) в порядке первой цели каждой группы."""
    groups = []
    for idx, t in enumerate(targets):
        style = t.get('group', '') or t.get('style', '')
        sec = float(t['danceSec'])
        bpm = float(t['targetBpm'])
        placed = False
        for g in groups:
            if g['style'] != style:
                continue
            ok = all(
                abs(sec - float(m['danceSec'])) <= SONG_SEC_TOL and
                (max(bpm, float(m['targetBpm'])) /
                 max(min(bpm, float(m['targetBpm'])), 1e-9) - 1.0) <= SONG_BPM_TOL
                for m in g['members'])
            if ok:
                g['members'].append(t)
                g['idx'].append(idx)
                g['sec'] = max(g['sec'], sec)
                placed = True
                break
        if not placed:
            groups.append({'style': style, 'members': [t], 'idx': [idx], 'sec': sec})
    return groups


def track_group_ok(track_group, style):
    """Группа трека подходит цели (S4): своя или «общая», для целей JZ и CH
    также соседняя группа раннего джаза (JZ <-> CH)."""
    if track_group == style or track_group in COMMON_GROUPS:
        return True
    return JAZZ_NEIGHBOR.get(style, '') == track_group


def eligible_tracks(group, tracks, tol):
    """Подходящие треки группы одной песни (S4, S5): группа пула -- своя,
    «общая» или (для целей JZ и CH) соседняя группа раннего джаза; длина
    не меньше длины группы минус 1 секунда (допуск длины S5); расстояние
    темпа до 1, 2, 0,5 в логарифмической шкале не больше допуска для всех
    членов группы (для члена с основанием original -- только до 1).
    Список (максимальное расстояние, трек)."""
    max_log = math.log2(1.0 + tol)
    out = []
    for t in tracks:
        if not track_group_ok(t['group'], group['style']):
            continue
        if t['sec'] < group['sec'] - LEN_TOL_SEC:
            continue
        d = max(tempo_distance(t['bpm'], float(m['targetBpm']),
                               m.get('basis', ''))
                for m in group['members'])
        if d <= max_log:
            out.append((d, t))
    return out


def best_track(group, eligible):
    """Лучший трек (S4, S5): сначала треки своей группы, затем соседней;
    меньшее расстояние темпа, при равенстве меньший излишек длины, при
    равенстве меньший идентификатор."""
    own = lambda x: 0 if x[1]['group'] == group['style'] else 1
    return min(eligible,
               key=lambda x: (own(x), x[0], x[1]['sec'] - group['sec'],
                              x[1]['id']))[1]


def cmd_match(args):
    targets = read_tsv(args.targets)
    pool = read_tsv(args.pool)
    rejected = set(read_list_file(args.rejected)) if args.rejected else set()
    # трек пула входит в расчёт, если у него есть темп и длина, он проходит
    # фильтр музыки (S9) и не отклонён; не прошедший фильтр не берётся ни
    # в одном проходе и ни как повтор
    tracks = []
    filter_out = []
    for t in pool:
        # строка с прочерком в bpm (помеха вращения, раздел 2 контракта) не
        # входит в расчёт: float('-') даёт ValueError, строка пропускается
        try:
            bpm = float(t.get('bpm', ''))
            sec = float(t.get('durationSec', ''))
        except ValueError:
            continue
        if bpm <= 0.0 or sec <= 0.0 or t.get('id', '') in rejected:
            continue
        source_json = None
        path = t.get('path', '')
        sj = os.path.join(os.path.dirname(path), 'source.json') if path else ''
        if sj and os.path.isfile(sj):
            try:
                with open(sj, 'r', encoding='utf-8') as f:
                    source_json = json.load(f)
            except Exception:
                source_json = None
        if not is_music(source_json):
            filter_out.append(t.get('id', ''))
            continue
        tracks.append({'id': t['id'], 'group': t.get('group', ''),
                       'bpm': bpm, 'sec': sec})
    print('треков пула с темпом и длиной: %d, фильтр музыки отсёк: %d' %
          (len(tracks), len(filter_out)))
    if filter_out:
        print('не прошли фильтр (%d): %s' % (len(filter_out),
                                             ', '.join(filter_out)))
    groups = song_groups(targets)
    n_eligible = [len(eligible_tracks(g, tracks, MATCH_TOL)) for g in groups]
    # цели идут в порядке роста числа подходящих треков (при равенстве --
    # порядок таблицы целей: сортировка стабильная)
    order = sorted(range(len(groups)), key=lambda gi: (n_eligible[gi], groups[gi]['idx'][0]))
    used = set()
    assigned = {}  # индекс цели -> (трек, reused, approx, статус)

    def assign(gi, tol, approx):
        g = groups[gi]
        elig = eligible_tracks(g, tracks, tol)
        if not elig:
            return False
        fresh = [x for x in elig if x[1]['id'] not in used]
        if fresh:
            track = best_track(g, fresh)
            reused = 0
            used.add(track['id'])
        else:
            # треков меньше, чем песен: лучший занятый, пометка reused
            track = best_track(g, elig)
            reused = 1
        for idx in g['idx']:
            if idx not in assigned:
                assigned[idx] = (track, reused, approx, 'approx' if approx else 'ok')
        return True

    # первый проход: допуск 4 процента, все цели
    for gi in order:
        assign(gi, MATCH_TOL, 0)
    # второй проход: допуск 12 процентов, все цели, оставшиеся без трека
    second = [gi for gi in order
              if any(i not in assigned for i in groups[gi]['idx'])]
    for gi in sorted(second, key=lambda gi: (n_eligible[gi], groups[gi]['idx'][0])):
        assign(gi, APPROX_TOL, 1)

    rows = []
    for idx, t in enumerate(targets):
        a = assigned.get(idx)
        if a is None:
            rows.append((t['seq'], t['style'], t['targetBpm'], t['basis'],
                         t['danceSec'], '', '', '', 0, 0, '', 'none'))
        else:
            track, reused, approx, status = a
            gnum = next(gi for gi, g in enumerate(groups, start=1)
                        if idx in g['idx'])
            rows.append((t['seq'], t['style'], t['targetBpm'], t['basis'],
                         t['danceSec'], track['id'], '%.2f' % track['bpm'],
                         '%.2f' % track['sec'], reused, approx, gnum, status))
    write_tsv(args.out, ['seq', 'style', 'targetBpm', 'basis', 'danceSec',
                         'trackId', 'trackBpm', 'trackSec', 'reused', 'approx',
                         'songGroup', 'status'], rows)
    none_list = [r[0] for r in rows if r[11] == 'none']
    print('целей: %d, назначено: %d, из них приблизительных: %d, повторно: %d, '
          'без кандидата (%d): %s' %
          (len(rows), sum(1 for r in rows if r[11] in ('ok', 'approx')),
           sum(int(r[9]) for r in rows), sum(int(r[8]) for r in rows),
           len(none_list), ', '.join(none_list)))
    return 0


def cmd_apply(args):
    """apply (раздел 3 контракта): файлы <имя танца>.wav и кредиты.

    Берёт строки picks со статусом ok и approx; название, автор, лицензия и
    адреса трека -- из строки пула --pool по trackId (входная таблица пула
    pool.tsv); wav копируется без перекодировки, flac, ogg, mp3 читаются
    soundfile и пишутся wav 16 бит.
    Из <music-dir> удаляются файлы <имя>.wav, чьих танцев нет среди
    назначенных (только имена танцев каталога). Файл кредитов переписывается
    целиком: seq, title, creator, license, licenseUrl, sourceUrl, fileUrl,
    basis, approx.
    """
    picks = read_tsv(args.picks)
    pool = {r['id']: r for r in read_tsv(args.pool)}
    os.makedirs(args.music_dir, exist_ok=True)
    assigned = [p for p in picks if p.get('status') in ('ok', 'approx')]
    assigned_names = {p['seq'] for p in assigned}
    copied, no_file = 0, []
    for p in assigned:
        track_id = p['trackId']
        c = pool.get(track_id, {})
        src = None
        path_col = c.get('path', '')
        if path_col and os.path.isfile(path_col):
            src = path_col
        else:
            dd = os.path.join(args.pool_dir, track_id)
            if os.path.isdir(dd):
                for f in sorted(os.listdir(dd)):
                    if f.lower().endswith(AUDIO_EXT):
                        src = os.path.join(dd, f)
                        break
        if src is None:
            print('нет файла трека %s (танец %s)' % (track_id, p['seq']))
            no_file.append(p['seq'])
            continue
        dst = os.path.join(args.music_dir, p['seq'] + '.wav')
        if src.lower().endswith('.wav'):
            shutil.copyfile(src, dst)  # окно играет wav -- копия без перекодировки
        else:
            # flac, ogg, mp3 читаются soundfile и пишутся wav 16 бит
            data, sr = sf.read(src, dtype='float64')
            sf.write(dst, data, sr, subtype='PCM_16', format='WAV')
        copied += 1
    # файлы танцев, которых нет среди назначенных: только имена танцев каталога
    removed = []
    catalog_names = set()
    if os.path.isfile(CATALOG_PATH):
        catalog_names = {d['seq'] for d in read_catalog(CATALOG_PATH)}
    else:
        print('нет каталога %s -- удаление лишних файлов пропущено' % CATALOG_PATH)
    for f in sorted(os.listdir(args.music_dir)):
        if not f.lower().endswith('.wav'):
            continue
        name = f[:-4]
        if name in catalog_names and name not in assigned_names:
            os.remove(os.path.join(args.music_dir, f))
            removed.append(f)
    # кредиты переписываются целиком, по строке на каждый назначенный танец
    rows = []
    for p in assigned:
        c = pool.get(p['trackId'], {})
        rows.append((p['seq'], c.get('title', ''), c.get('creator', ''),
                     c.get('license', ''), c.get('licenseUrl', ''),
                     c.get('sourceUrl', ''), c.get('fileUrl', ''),
                     p.get('basis', ''), p.get('approx', '')))
    write_tsv(CREDITS_OUT, ['seq', 'title', 'creator', 'license', 'licenseUrl',
                            'sourceUrl', 'fileUrl', 'basis', 'approx'], rows)
    print('назначено: %d, скопировано: %d, нет файла трека: %d, удалено: %d, '
          'кредитов: %d -> %s' %
          (len(assigned), copied, len(no_file), len(removed), len(rows), CREDITS_OUT))
    return 0


def main(argv=None):
    ap = argparse.ArgumentParser(description='Подбор музыки для танцев без музыки (specs/studio/music-pick.md)')
    sub = ap.add_subparsers(dest='command', required=True)

    p = sub.add_parser('pool', help='сбор пула кандидатов с открытыми лицензиями')
    p.add_argument('--group', required=True, help='метка группы (LO, JZ, CH, CA)')
    p.add_argument('--queries', required=True, help='запросы Openverse через ";"')
    p.add_argument('--min-sec', type=float, required=True)
    p.add_argument('--max-sec', type=float, required=True)
    p.add_argument('--limit', type=int, required=True)
    p.add_argument('--out-dir', required=True)
    p.add_argument('--pool', required=True)
    p.add_argument('--ccmixter', default=None,
                   help='добавить результаты ccMixter по запросу')
    p.add_argument('--archive-list', default=None,
                   help='tsv-список сторон пластинок интернет-архива '
                        '(identifier, group; пустая группа -- из --group); '
                        'со значением --queries "-" поиск в Openverse не ведётся')
    p.set_defaults(func=cmd_pool)

    p = sub.add_parser('dance-tempo', help='темп всех танцев каталога по эталонам')
    p.add_argument('--catalog', required=True)
    p.add_argument('--trial', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_dance_tempo)

    p = sub.add_parser('audio-tempo',
                       help='темп аудиофайлов (wav, flac, ogg, mp3) или треков пула')
    g = p.add_mutually_exclusive_group(required=True)
    g.add_argument('--files', nargs='+', default=None,
                   help='пути файлов (или файл-список путей)')
    g.add_argument('--pool', default=None,
                   help='pool.tsv: заполнить durationSec/bpm/strength строк с пустым bpm')
    p.add_argument('--redo', default=None,
                   help='пересчитать также строки с заполненным темпом, '
                        'у которых source равен значению (режим --pool)')
    p.add_argument('--out', default=None, help='файл результата (режим --files)')
    p.set_defaults(func=cmd_audio_tempo)

    p = sub.add_parser('calibrate', help='сверка темпов на парах «танец -- музыка» (ворота S2)')
    p.add_argument('--dances', required=True)
    p.add_argument('--wav-dir', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_calibrate)

    p = sub.add_parser('match', help='назначение треков пула по таблице целей (S5, S6)')
    p.add_argument('--targets', required=True, help='таблица целей specs/studio/music-pick-targets.tsv')
    p.add_argument('--pool', required=True, help='pool.tsv')
    p.add_argument('--out', required=True, help='picks.tsv')
    p.add_argument('--rejected', default=None,
                   help='файл отклонённых id треков (по одному в строке)')
    p.set_defaults(func=cmd_match)

    p = sub.add_parser('apply', help='копирование треков и кредиты music-pick.tsv')
    p.add_argument('--picks', required=True)
    p.add_argument('--pool-dir', required=True)
    p.add_argument('--music-dir', required=True)
    p.add_argument('--pool', required=True,
                   help='входная таблица пула pool.tsv (поля трека по trackId)')
    p.set_defaults(func=cmd_apply)

    args = ap.parse_args(argv)
    return args.func(args)


if __name__ == '__main__':
    sys.exit(main())
