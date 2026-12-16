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
  python music_pick.py dance-tempo --catalog <файл> --trial <каталог> --out <tsv>
    все танцы каталога (строки без #); столбцы seq, style, durationSec, bpm,
    strength; длительность -- frameCount/fps эталона.
  python music_pick.py audio-tempo --files <пути...> --out <tsv>
    столбцы path, durationSec, bpm, strength; формат wav, flac, ogg, mp3
    (soundfile). Если единственный аргумент -- существующий файл с не-аудио
    расширением, он читается как список путей (по одному в строке, строки
    с # и пустые пропускаются).
  python music_pick.py calibrate --dances <tsv> --wav-dir <каталог> --out <tsv>
    пары «танец, музыка с тем же именем» (<wav-dir>/<seq>.wav); столбцы seq,
    danceBpm, musicBpm, ratio, match (0 или 1; S2: отношение в пределах 4
    процентов от 1, 2 или 0,5); печатает долю совпадений; код возврата 0 при
    доле не ниже 0,9, иначе 1.
  python music_pick.py match --dances <tsv> --pool <tsv> --no-music <файл> --out <tsv>
    для каждого танца из списка --no-music -- лучший трек его группы из пула:
    сначала точность темпа (минимум расстояния до 1, 2, 0,5 в логарифмической
    шкале, допуск S2 -- 4 процента), при равенстве -- меньший излишек длины;
    трек не короче танца; каждый трек -- одному танцу, пока хватает треков
    (дальше повторное назначение помечается reused=1); танцы без кандидата
    называются в stdout. picks.tsv: seq, style, danceBpm, danceSec, trackId,
    trackBpm, trackSec, reused. Группа трека: его столбец group; «общая»
    (common) подходит любому стилю.
  python music_pick.py apply --picks <tsv> --pool-dir <каталог> --music-dir <каталог> --credits <tsv>
    копирует трек в <music-dir>/<имя танца>.wav: wav копируется как есть,
    flac, ogg и mp3 читаются soundfile и пишутся wav (ogg и mp3 -- в 16 бит);
    кредиты из --credits (таблица с id, title, creator, license, licenseUrl,
    sourceUrl, fileUrl [, path]) дописываются в specs/player/music-pick.tsv
    (столбцы seq, title, creator, license, licenseUrl, sourceUrl, fileUrl),
    уже записанные танцы не дублируются.
"""
import argparse
import json
import math
import os
import shutil
import sys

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
GATE_FRACTION = 0.9  # ворота калибровки (S2)
CREDITS_OUT = os.path.join('specs', 'player', 'music-pick.tsv')
AUDIO_EXT = ('.wav', '.flac', '.ogg', '.mp3')
COMMON_GROUPS = ('common', 'общая')  # значение group «общая» в pool.tsv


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


def cmd_audio_tempo(args):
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


def tempo_distance(track_bpm, dance_bpm):
    """Расстояние темпа до 1, 2, 0,5 в логарифмической шкале (октавы)."""
    r = track_bpm / dance_bpm
    return min(abs(math.log2(r) - t) for t in (0.0, 1.0, -1.0))


def cmd_match(args):
    dances = {r['seq']: r for r in read_tsv(args.dances)}
    pool = read_tsv(args.pool)
    wanted = read_list_file(args.no_music)
    tracks = []
    for t in pool:
        try:
            bpm = float(t['bpm'])
            sec = float(t['durationSec'])
        except (KeyError, ValueError):
            continue
        if bpm <= 0.0 or sec <= 0.0:
            continue
        tracks.append({'id': t['id'], 'group': t.get('group', ''), 'bpm': bpm, 'sec': sec})
    rows = []
    no_candidate = []
    used = set()
    for seq in wanted:
        dnc = dances.get(seq)
        if dnc is None:
            no_candidate.append(seq)
            continue
        dance_bpm = float(dnc['bpm'])
        dance_sec = float(dnc['durationSec'])
        style = dnc['style']
        # подходящие треки группы: своя группа или «общая»; длина и темп по S5
        eligible = []
        for t in tracks:
            if t['group'] != style and t['group'] not in COMMON_GROUPS:
                continue
            if t['sec'] < dance_sec:
                continue
            d = tempo_distance(t['bpm'], dance_bpm)
            if d > math.log2(1.0 + MATCH_TOL):
                continue
            eligible.append((d, t['sec'] - dance_sec, t['id'], t))
        if not eligible:
            no_candidate.append(seq)
            continue
        eligible.sort(key=lambda x: (x[0], x[1], x[2]))
        fresh = [x for x in eligible if x[2] not in used]
        pick = fresh[0] if fresh else eligible[0]
        reused = 0 if fresh else 1
        used.add(pick[2])
        t = pick[3]
        rows.append((seq, style, '%.2f' % dance_bpm, '%.2f' % dance_sec,
                     t['id'], '%.2f' % t['bpm'], '%.2f' % t['sec'], reused))
    write_tsv(args.out, ['seq', 'style', 'danceBpm', 'danceSec', 'trackId',
                         'trackBpm', 'trackSec', 'reused'], rows)
    print('танцев: %d, назначено: %d, повторно: %d, без кандидата (%d): %s' %
          (len(wanted), len(rows), sum(int(r[7]) for r in rows),
           len(no_candidate), ', '.join(no_candidate)))
    return 0


def cmd_apply(args):
    picks = read_tsv(args.picks)
    credits = {r['id']: r for r in read_tsv(args.credits)}
    os.makedirs(args.music_dir, exist_ok=True)
    done = []
    if os.path.isfile(CREDITS_OUT):
        done = {r['seq'] for r in read_tsv(CREDITS_OUT)}
    else:
        d = os.path.dirname(CREDITS_OUT)
        if d:
            os.makedirs(d, exist_ok=True)
    credit_rows = []
    copied = 0
    for p in picks:
        seq = p['seq']
        track_id = p['trackId']
        src = None
        c = credits.get(track_id, {})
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
            print('нет файла трека %s (танец %s)' % (track_id, seq))
            continue
        dst = os.path.join(args.music_dir, seq + '.wav')
        if src.lower().endswith('.wav'):
            shutil.copyfile(src, dst)  # окно играет wav -- копия без перекодировки
        else:
            # flac, ogg, mp3 читаются soundfile и пишутся wav (ogg, mp3 -- 16 бит)
            data, sr = sf.read(src, dtype='float64')
            subtype = 'PCM_16' if src.lower().endswith(('.ogg', '.mp3')) else None
            if subtype is None:
                sf.write(dst, data, sr)
            else:
                sf.write(dst, data, sr, subtype=subtype, format='WAV')
        copied += 1
        if seq not in done:
            credit_rows.append((seq, c.get('title', ''), c.get('creator', ''),
                                c.get('license', ''), c.get('licenseUrl', ''),
                                c.get('sourceUrl', ''), c.get('fileUrl', '')))
    if credit_rows:
        with open(CREDITS_OUT, 'a', encoding='utf-8', newline='') as f:
            if not done and os.path.getsize(CREDITS_OUT) == 0:
                f.write('\t'.join(['seq', 'title', 'creator', 'license',
                                   'licenseUrl', 'sourceUrl', 'fileUrl']) + '\n')
            for r in credit_rows:
                f.write('\t'.join(r) + '\n')
    print('скопировано: %d, кредитов дописано: %d -> %s' % (copied, len(credit_rows), CREDITS_OUT))
    return 0


def main(argv=None):
    ap = argparse.ArgumentParser(description='Подбор музыки для танцев без музыки (specs/studio/music-pick.md)')
    sub = ap.add_subparsers(dest='command', required=True)

    p = sub.add_parser('dance-tempo', help='темп всех танцев каталога по эталонам')
    p.add_argument('--catalog', required=True)
    p.add_argument('--trial', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_dance_tempo)

    p = sub.add_parser('audio-tempo', help='темп аудиофайлов (wav, flac, ogg, mp3)')
    p.add_argument('--files', nargs='+', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_audio_tempo)

    p = sub.add_parser('calibrate', help='сверка темпов на парах «танец -- музыка» (ворота S2)')
    p.add_argument('--dances', required=True)
    p.add_argument('--wav-dir', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_calibrate)

    p = sub.add_parser('match', help='назначение треков пула танцам без музыки')
    p.add_argument('--dances', required=True)
    p.add_argument('--pool', required=True)
    p.add_argument('--no-music', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_match)

    p = sub.add_parser('apply', help='копирование треков и кредиты music-pick.tsv')
    p.add_argument('--picks', required=True)
    p.add_argument('--pool-dir', required=True)
    p.add_argument('--music-dir', required=True)
    p.add_argument('--credits', required=True)
    p.set_defaults(func=cmd_apply)

    args = ap.parse_args(argv)
    return args.func(args)


if __name__ == '__main__':
    sys.exit(main())
