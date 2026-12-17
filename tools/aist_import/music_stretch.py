"""Программа подгонки темпа трека с сохранением высоты тона
(specs/studio/music-pick-change.md, раздел «Contract (дельта)»).

Использует pedalboard (Elastic Time Stretch, лицензия GPL-3.0) -- поэтому
вынесена в отдельную программу и запускается инструментом music_pick.py
(apply) как отдельный процесс тем же интерпретатором окружения импортёров.

Запуск:
  python music_stretch.py <вход> <выход.wav> <factor>

Читает вход через soundfile (float32), меняет скорость в factor раз с
сохранением высоты тона (pedalboard.time_stretch, качество не ниже
умолчания -- high_quality=True), пишет wav 16 бит с частотой и числом
каналов входа; печатает длительности входа и выхода в секундах с двумя
знаками. Длительность выхода равна длительности входа, делённой на factor
(pedalboard: stretch_factor 2.0 удваивает скорость и укорачивает звук
вдвое -- проверено опытом, T101f), допуск 0,05 секунды. Код возврата
0 при успехе, 1 с сообщением при ошибке.
"""
import sys

import numpy as np
import soundfile as sf
from pedalboard import time_stretch

DUR_TOL_SEC = 0.05  # допуск на длительность выхода (контракт)


def main(argv):
    if len(argv) != 4:
        print('использование: music_stretch.py <вход> <выход.wav> <factor>')
        return 1
    src, dst, factor_s = argv[1], argv[2], argv[3]
    try:
        factor = float(factor_s)
    except ValueError:
        print('factor не число: %s' % factor_s)
        return 1
    if not (factor > 0.0):
        print('factor должен быть положительным: %s' % factor_s)
        return 1
    try:
        data, sr = sf.read(src, dtype='float32')
    except Exception as e:
        print('вход не читается %s: %s' % (src, e))
        return 1
    if data.ndim > 2 or data.size == 0:
        print('неожиданная форма входа %s: %s' % (src, data.shape))
        return 1
    in_sec = data.shape[0] / float(sr)
    try:
        # pedalboard.time_stretch ждёт массив (каналы, отсчёты); у моно
        # достаточно (отсчёты,), выход будет (1, отсчёты)
        audio = data.T if data.ndim == 2 else data.reshape(1, -1)
        out = time_stretch(np.ascontiguousarray(audio, dtype=np.float32), sr,
                           stretch_factor=factor)
    except Exception as e:
        print('подгонка не удалась %s: %s' % (src, e))
        return 1
    out = np.asarray(out)  # (каналы, отсчёты)
    out = out.T if out.ndim == 2 else out.reshape(-1, 1)
    out_sec = out.shape[0] / float(sr)
    expected = in_sec / factor
    if abs(out_sec - expected) > DUR_TOL_SEC:
        print('длительность выхода %.2f с, ожидалось %.2f с (вход %.2f с / '
              'factor %.4f)' % (out_sec, expected, in_sec, factor))
        return 1
    try:
        sf.write(dst, out, sr, subtype='PCM_16', format='WAV')
    except Exception as e:
        print('выход не записан %s: %s' % (dst, e))
        return 1
    print('вход %.2f с, выход %.2f с (factor %.4f)' % (in_sec, out_sec, factor))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
