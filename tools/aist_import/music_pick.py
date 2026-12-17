"""Инструмент подбора музыки для танцев без музыки (контракт
specs/studio/music-pick.md, изменение specs/studio/music-pick-change.md).

Целевой темп танца -- темп движения по эталону (danceBpm в таблице целей),
для всех 47 танцев (S1); темп оригинальной записи -- только справка в note.
Трек подгоняется под точный темп танца программой music_stretch.py
(отдельный процесс, pedalboard, GPL-3.0), поэтому подходит трек с темпом
в пределах 10 процентов от темпа движения (только отношение 1, S5).
Кандидаты берутся только с музыкальных площадок Jamendo и ccMixter (S9),
с любой лицензией Creative Commons (S3). Для групп JZ и CH кандидат Jamendo
-- инструментальная запись без вокала и спокойного настроя (S10); треки
групп JZ, CH и LO проходят правило стиля (S11: слово джазовой семьи или
funk/disco/groove/soul/boogie/jazz в жанрах, метках или названии и ни
одного чужого слова в жанрах и метках).
Темп трека -- из звука; алгоритм темпа (раздел 2 контракта music-pick.md):
  звук -- моно, пересчёт в 22050 Гц; спектр окном 1024 с шагом 256; спектральный
  поток -- положительные приращения логарифма модуля спектра, суммированные по
  частотам; частота огибающей 22050/256 отсчётов в секунду;
  сигнал пересчитывается на сетку в TEMPO_UPSAMPLE (4) раза чаще кубическим
  сплайном (точность лага выше целого отсчёта; все окна ниже -- в секундах);
  вычитается скользящее среднее (15 отсчётов исходной сетки), отрицательные значения
  отбрасываются; автокорреляция нормируется (на ac(0) и на длину
  перекрытия); лаги соответствуют 50-250 ударам в минуту; счёт лага --
  ac(lag) + 0,5*ac(2*lag) + 0,25*ac(3*lag); приор -- логнормальный колокол с
  центром 120 ударов в минуту и шириной одна октава; максимум уточняется
  параболой по трём точкам; сила -- значение счёта в максимуме.
  У трека бывает второй темп -- вдвое быстрее основного (S5a): отношение
  счёта на удвоенном темпе к счёту на основном -- столбец octaveUp.
  Надёжного способа выбрать настоящую октаву автоматически нет, поэтому
  неоднозначные треки не выбрасываются, а идут младшими ярусами (S5a);
  трек с силой ниже MIN_STRENGTH (0,35) в расчёт не входит -- его темп
  недостоверен.

Команды (раздел 3 контракта). Запуск из корня репозитория
(python = tools/aist_import/.venv/Scripts/python.exe, PYTHONIOENCODING=utf-8):
  python music_pick.py pool --group <LO|JZ|CH|CA> --queries <запросы через ";">
    --min-sec <число> --max-sec <число> --limit <число> --out-dir <каталог>
    --pool <tsv> [--ccmixter <запрос>]
    собирает кандидатов одной группы: Openverse (источник jamendo, лицензии
    cc0, pdm, by, by-sa, by-nc, by-nc-sa, by-nd, by-nc-nd; формат mp3;
    страницы по 20, не больше 12, пока не собран лимит уникальных
    кандидатов) и, при --ccmixter, ccMixter (лицензия -- строка license_name
    начинается с Attribution, CC0 или Public Domain). Для групп JZ и CH
    кандидат Openverse, не прошедший правило S10 по меткам и названию из
    ответа Openverse, не скачивается. Кандидат проходит, если лицензия в
    белом списке, длительность в пределах от min-sec до max-sec секунд и
    есть адрес файла.
    Скачивание -- в <out-dir>/<id>/<id>.<расширение> (таймаут 60 с, до трёх
    попыток; после ответа 429 пауза 15 секунд), рядом source.json с
    метаданными, строка в pool.tsv
    (id, group, title, creator, license, licenseUrl, sourceUrl, fileUrl, path,
    durationSec, bpm, strength, source; bpm/strength остаются пустыми до
    audio-tempo). Неудачные скачивания и файлы, не декодируемые soundfile.info,
    пропускаются и перечисляются в stdout; пауза между запросами к API не меньше
    0,7 с; повторный запуск пропускает id, уже лежащие в pool.tsv.
  python music_pick.py dance-tempo --catalog <файл> --trial <каталог> --out <tsv>
    все танцы каталога (строки без #); столбцы seq, style, durationSec, bpm,
    strength; длительность -- frameCount/fps эталона.
  python music_pick.py audio-tempo --files <пути...> --out <tsv>
    столбцы path, durationSec, bpm, strength; формат wav, flac, ogg, mp3
    (soundfile). Если единственный аргумент -- существующий файл с не-аудио
    расширением, он читается как список путей (по одному в строке, строки
    с # и пустые пропускаются).
  python music_pick.py audio-tempo --pool <tsv>
    второй вид (раздел 3 контракта): темп треков пула, у которых пуст хотя бы
    один из столбцов bpm и octaveUp; столбцы durationSec, bpm, strength,
    octaveUp заполняются в самом pool.tsv, строки с заполненными обоими
    не трогаются (строка с прочерком в bpm считается имеющей темп);
    octaveUp -- максимум счёта без приора в окне плюс-минус 1,5 процента
    вокруг удвоенного основного темпа, делённый на счёт без приора в
    основном темпе (четыре знака, прочерк при удвоенном темпе выше 250);
    новые столбцы -- в конце заголовка, у файла со старым заголовком
    дописываются в конец; файл, который не читается, пропускается и
    называется в stdout.
  python music_pick.py calibrate --dances <tsv> --wav-dir <каталог> --out <tsv>
    пары «танец, музыка с тем же именем» (<wav-dir>/<seq>.wav); столбцы seq,
    danceBpm, musicBpm, ratio, match (0 или 1; S2: отношение в пределах 4
    процентов от 1, 2 или 0,5); печатает долю совпадений; код возврата 0 при
    доле не ниже 0,9, иначе 1.
  python music_pick.py align-calibrate --catalog <файл> --calibration <tsv>
    --trial <каталог> --wav-dir <каталог> --out <tsv>
    таблица сдвигов семей стилей (specs/studio/music-pick-start.md, S4):
    пары «танец, музыка датасета с тем же именем» -- строки калибровки
    с match равным 1; у пары удары музыки по периоду 60/musicBpm (фаза --
    как в разделе 2 music-pick-start.md), акценты движения эталона; сдвиг
    акцента -- расстояние со знаком до ближайшего удара музыки в пределах
    половины периода, сдвиг пары -- медиана сдвигов её акцентов. Семья --
    код стиля танца из каталога; столбцы family, pairs, shiftSec (медиана
    сдвигов пар семьи), spreadSec (межквартильный размах сдвигов пар),
    within10 (доля акцентов семьи в пределах 10 процентов периода).
    Печатает по строке на семью; код возврата 0, если таблица непустая,
    иначе 1.
  python music_pick.py align --targets <tsv> --trial <каталог> --shifts <tsv>
    --music-dir <каталог> --out <tsv>
    точка старта подобранной музыки (specs/studio/music-pick-start.md): для
    каждой строки таблицы целей (семья -- столбец group, длительность и темп
    -- danceSec и danceBpm) с файлом <music-dir>/<имя танца>.wav: удары по
    периоду 60/danceBpm (music_beats), первый акцент движения -- самый
    ранний максимум с высотой не ниже трети типичной (motion_accents),
    сдвиг семьи -- из таблицы --shifts (нет строки -- ноль). Кандидат (j, f):
    f = a - delta + k*T в пределах 0,5-1,5 секунды включительно, не
    превышающее удар b_j; c = b_j - f >= 0; остаток sourceSec - c >=
    danceSec - 1. Выбор: среди кандидатов с сильным ударом старта (сила не
    ниже половины типичной) и со звуком во вступлении (средний квадрат
    отсчётов первых 0,5 секунды нового файла выше минус 60 дБ полной шкалы
    32768) -- наименьшее c, при равенстве -- наибольшее f; таких нет --
    наименьшее c среди остальных. Статус: ok; выбор из остальных -- weak;
    кандидатов нет или нет подходящего акцента -- none (файл не меняется). Файл переписывается с отсчёта
    round(c*частота) до конца: первые 10 мс громкость линейно растёт от
    нуля, wav 16 бит, частота и число каналов прежние. Отчёт --out
    (заголовок раздела 1 контракта): прежнее содержимое сохраняется, новые
    строки дописываются в порядке таблицы целей; строка с этим seq уже
    есть: длительность файла отличается от fileSec строки не больше чем на
    0,05 секунды -- танец пропускается (файл не трогается, строка
    сохраняется), больше -- файл пересобран командой apply (она
    восстанавливает файл целиком): точка старта считается заново, файл
    переписывается, новая строка заменяет прежнюю на её месте в отчёте;
    строки целей без файла в --music-dir пропускаются отдельным числом
    (строка отчёта, если была, сохраняется; код возврата не влияет).
    Итог на экран: танцев, ok, weak, none, пропущено, пересчитано, нет
    файла. Код возврата 0, если каждый обработанный танец получил ok или
    weak, иначе 1.
  python music_pick.py match --targets <tsv> --pool <tsv> --out <tsv> [--rejected <файл>]
    назначает треки пула по таблице целей (S5, S6, S9, S10, S11, S5a). Цель
    читается из danceBpm и danceSec. Кандидаты темпа трека (S5a): основной
    темп (все треки) и при octaveUp >= OCTAVE_MIN_RATIO (0,8) ещё удвоенный;
    ярус: 1 -- основной темп при octaveUp < OCTAVE_AMBIG (0,6), 2 --
    основной темп при octaveUp >= OCTAVE_AMBIG (прочерк или пустой octaveUp
    при основном темпе ниже 125 -- тоже ярус 2: двойной пульс мог быть
    измерен, но не был), 3 -- удвоенный темп. Для трека и цели считается
    factor = danceBpm / trackBpm (четыре знака), trackBpm -- темп
    выбранного кандидата. Трек входит в расчёт, если у него есть темп и
    длина, сила не ниже MIN_STRENGTH (0,35), группа равна коду стиля цели
    или соседняя (JZ и CH), он проходит фильтр музыки (S9: адрес страницы
    sourceUrl на jamendo.com или ccmixter.org) и правило стиля S11 (треки
    групп JZ, CH и LO), для цели JZ или CH кандидат Jamendo проходит
    правило S10 по своему source.json, не отклонён (--rejected, id по
    одному в строке, файл может не существовать), |factor - 1| <= 0,10 и
    trackSec / factor >= danceSec - 1 (для группы одной песни -- наибольшая
    длина). Лучший кандидат: сначала меньший ярус, затем треки своей
    группы, затем соседней; меньшее |factor - 1|; при равенстве меньший
    излишек длины; при равенстве меньший идентификатор. Один трек
    достаётся одной песне, пока хватает треков, иначе берётся лучший
    занятый с пометкой reused=1. Цели идут в порядке роста числа
    подходящих треков. picks.tsv:
    seq, style, danceBpm, danceSec, trackId, trackBpm, octave (1 у
    удвоенного темпа, 0 у основного), tier (ярус S5a: 1, 2 или 3),
    trackSec, factor,
    reused, songGroup, status (ok, none); у цели без трека поля трека
    пустые, octave 0. В stdout -- итог: целей, назначено, из них по ярусам
    1, 2, 3, повторно, без кандидата (список имён).
  python music_pick.py apply --picks <tsv> --pool <tsv> --pool-dir <каталог> --music-dir <каталог>
    берёт строки picks со статусом ok. Если |factor - 1| < 0,001, трек
    копируется как раньше (wav -- копия, flac, ogg и mp3 читаются soundfile
    и пишутся wav 16 бит); иначе исходник приводится к темпу танца
    программой music_stretch.py (отдельный процесс, тот же интерпретатор),
    результат -- <music-dir>/<имя танца>.wav (wav 16 бит, частота и число
    каналов исходника). Файлы <имя танца>.wav из <music-dir>, чьих танцев
    нет среди назначенных (только имена танцев каталога
    specs/player/game-catalog-motorica.txt), удаляются; файл кредитов
    specs/player/music-pick.tsv переписывается целиком, по строке на каждый
    танец с полученным файлом: seq, title, creator, license, licenseUrl,
    sourceUrl, fileUrl, trackBpm, octave (1 или 0), tier (ярус S5a:
    1, 2 или 3), danceBpm, stretch
    (процент изменения скорости со знаком и одним знаком после запятой:
    (factor - 1)*100; 0.0 у скопированного; --pool -- входная таблица пула
    pool.tsv по id трека). Если у какого-то танца файл не получен (нет
    исходника или подгонка не удалась), печатается причина, кредиты пишутся
    только по полученным, код возврата 1; иначе 0.
"""
import argparse
import hashlib
import http.client
import json
import math
import os
import shutil
import subprocess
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
from scipy.interpolate import CubicSpline
import soundfile as sf

BONES = ['uArmL', 'uArmR', 'lArmL', 'lArmR', 'thighL', 'thighR', 'shinL', 'shinR']
AUDIO_SR = 22050  # частота звука после пересчёта, Гц
SPECTRUM_WINDOW = 1024  # окно спектра, отсчётов
SPECTRUM_HOP = 256  # шаг спектра, отсчётов
# сетка счёта темпа: сигнал пересчитывается в TEMPO_UPSAMPLE раз чаще
# (кубический сплайн) -- точность лага выше целого отсчёта исходной сетки
TEMPO_UPSAMPLE = 4
BPM_MIN = 50.0
BPM_MAX = 250.0
PRIOR_CENTER = 120.0  # центр приорa, ударов в минуту
PRIOR_WIDTH_OCT = 1.0  # ширина приорa, октав
CALIBRATE_TOL = 0.04  # допуск совпадения темпов в калибровке, 4 процента (S2)
STRETCH_TOL = 0.10  # допуск подгонки темпа, 10 процентов (S5)
STRETCH_COPY_TOL = 0.001  # не подгонять при |factor - 1| меньше 0,001 (apply)
# допуск длительности в проверке «без изменений» (apply): 1 секунда --
# длина mp3 в pool.tsv расходится с раскодированным звуком на десятые доли
# секунды, а скопированный трек сохраняет длину исходника
UNCHANGED_TOL_SEC = 1.0
LEN_TOL_SEC = 1.0  # трек не короче танца (группы) минус 1 секунда (S5)
OCTAVE_WINDOW = 0.015  # окно максимума счёта вокруг темпа, 1,5 процента
# ярусы назначения (S5a): у трека бывает второй темп -- вдвое быстрее
# основного; автокорреляция выбирает медленный счёт при сильных акцентах
# через удар, поэтому неоднозначные треки идут младшими ярусами
OCTAVE_MIN_RATIO = 0.8  # удвоенный темп -- кандидат (ярус 3) при octaveUp >= 0,8
OCTAVE_AMBIG = 0.6  # основной темп -- ярус 2 при octaveUp >= 0,6 (неоднозначно)
MIN_STRENGTH = 0.35  # трек с силой ниже 0,35 в расчёт не входит (темп недостоверен)
JAZZ_NEIGHBOR = {'JZ': 'CH', 'CH': 'JZ'}  # соседняя группа раннего джаза (S4)
SONG_SEC_TOL = 2.0  # длины в пределах 2 секунд внутри группы одной песни (S6)
SONG_BPM_TOL = 0.03  # целевые темпы в пределах 3 процентов внутри группы (S6)
GATE_FRACTION = 0.9  # ворота калибровки (S2)
CREDITS_OUT = os.path.join('specs', 'player', 'music-pick.tsv')
CATALOG_PATH = os.path.join('specs', 'player', 'game-catalog-motorica.txt')
AUDIO_EXT = ('.wav', '.flac', '.ogg', '.mp3')
COMMON_GROUPS = ('common', 'общая')  # значение group «общая» в pool.tsv
# фильтр музыки (S9, изменение 17.12.2026): кандидаты берутся только с
# музыкальных площадок Jamendo и ccMixter; адрес страницы (sourceUrl)
# на одном из этих хостов -- музыка
MUSIC_HOSTS = ('jamendo.com', 'ccmixter.org')
STRETCH_PROGRAM = 'music_stretch.py'  # подгонка темпа, отдельный процесс

# точка старта подобранной музыки (specs/studio/music-pick-start.md)
PHASE_STEPS = 200  # число равных шагов фазы удара на период (раздел 2)
ACCENT_SMOOTH_SEC = 0.1  # скользящее среднее сигнала движения, секунд
ACCENT_MIN_DIST_SEC = 0.15  # минимум расстояния между акцентами, секунд
WITHIN10_FRACTION = 0.10  # граница доли акцентов «в пределах», долей периода
ACCENT_MIN_FRACTION = 1.0 / 3.0  # первый акцент -- не ниже трети типичного
INTRO_MIN_SEC = 0.5  # вступление f -- от (раздел 2 контракта music-pick-start)
INTRO_MAX_SEC = 1.5  # вступление f -- до, включительно
MOD_TOL_SEC = 0.02  # допуск кратности f - (a - delta) периоду T, секунд
BEAT_HALF_FRACTION = 0.5  # удар старта силой не ниже половины типичного
FADE_SEC = 0.01  # линейный рост громкости в начале нового файла, секунд
INTRO_CHECK_SEC = 0.5  # длина фрагмента вступления для проверки звука, секунд
INTRO_DB = -60.0  # граница звука во вступлении, дБ полной шкалы
INTRO_SCALE = 32768.0  # полная шкала отсчётов (int16)
REPORT_HEADER = ['seq', 'family', 'danceBpm', 'accentSec', 'shiftSec',
                 'startSec', 'cutSec', 'startBeatSec', 'startBeatStrength',
                 'beatTypical', 'sourceSec', 'fileSec', 'status']
# align: длительность файла против fileSec строки отчёта в пределах допуска --
# файл не пересобран (танец пропускается); больше -- файл пересобран командой
# apply, точка старта считается заново
REALIGN_TOL_SEC = 0.05

# правило S10 (изменение 17.12.2026): кандидат Jamendo для групп JZ и CH --
# инструментальная запись без вокала и спокойного настроя; метки сравниваются
# по точной строке, слова названия -- по вхождению без учёта регистра
S10_GROUPS = ('JZ', 'CH')
S10_REQUIRED_TAG = 'instrumental'
S10_VOCAL_TAGS = ('vocal', 'male', 'female')
S10_CALM_TAGS = ('ballad', 'lounge', 'sad', 'sorrow', 'melancholic', 'calm',
                 'peaceful', 'relaxing', 'ambient', 'atmospheric', 'dark',
                 'sleep', 'meditation', 'nostalgic')
S10_CALM_TITLE_WORDS = ('sad', 'sorrow', 'ballad', 'lounge', 'lullaby',
                        'nocturne', 'elegy', 'ambient', 'drone', 'melanchol',
                        'chill')

# правило стиля (S11): трек групп JZ и CH -- джазовая запись (слово джазовой
# семьи в жанрах, метках или названии), группы LO -- запись с funk, disco,
# groove, soul, boogie или jazz; и ни одного чужого слова в жанрах и метках.
# Слова ищутся подстрокой без учёта регистра. Для группы CA (и «общей»)
# правило не действует.
STYLE_GROUPS = ('JZ', 'CH', 'LO')
STYLE_JAZZ_GROUPS = ('JZ', 'CH')
STYLE_JAZZ_WORDS = (
    'jazz', 'swing', 'bebop', 'manouche', 'gypsy', 'dixieland', 'blues',
    'boogie', 'rag', 'brass', 'bigband', 'big-band', 'charleston', 'foxtrot',
    'fox trot', 'tuba', 'clarinet', 'trumpet', 'trombone', 'saxophone',
    'sousaphone', 'banjo')
STYLE_FUNK_WORDS = ('funk', 'disco', 'groove', 'soul', 'boogie', 'jazz')
STYLE_FOREIGN_WORDS = (
    'metal', 'rock', 'folk', 'country', 'bluegrass', 'americana', 'ambient',
    'ambience', 'soundscape', 'atmospher', 'filmscore', 'film', 'trailer',
    'soundart', 'sound art', 'techno', 'drumnbass', 'drum and bass', 'jungle',
    'breakbeat', 'breaks', 'hiphop', 'hip_hop', 'hip hop', 'rap', 'triphop',
    'trip hop', 'house', 'trance', 'dubstep', 'classical', 'newage',
    'new age', 'punk', 'lofi', 'lo-fi', 'chillout', 'downtempo', 'idm',
    'dub', 'reggae', 'dancehall', 'darkwave', 'pop', 'rnb', 'r&b',
    'bossanova', 'bossa nova', 'latin', 'world', 'experimental', 'avantgarde',
    'avant-garde', 'industrial', 'grunge', 'corporate', 'advertis',
    'commercial', 'christmas', 'holiday', 'field-recording', 'applause',
    'crowd', 'cheering', 'talking', 'street', 'public-garden', 'public-park',
    'fete', 'festival', 'watching', 'people', 'voice', 'vocal', 'singing',
    'train', 'bahnhof', 'pipeorgan', 'videogame', 'game_music', '8bit',
    '8-bit', 'ai_generated', 'singersongwriter', 'spokenword', 'christian',
    'tribal', 'smoothjazz', 'orchestral', 'neoclassical')

# пул кандидатов (разделы 3-4 контракта)
OPENVERSE_LICENSES = ('cc0', 'pdm', 'by', 'by-sa', 'by-nc', 'by-nc-sa',
                      'by-nd', 'by-nc-nd')  # любые лицензии CC (S3)
OPENVERSE_FORMATS = ('mp3',)  # только mp3 (изменение 17.12.2026)
OPENVERSE_PAGE_SIZE = 20  # страниц по 20
OPENVERSE_MAX_PAGES = 12  # глубина листания без регистрации -- 240 результатов
AUDIO_FORMATS = ('mp3', 'wav', 'flac', 'ogg')
POOL_HEADER = ['id', 'group', 'title', 'creator', 'license', 'licenseUrl',
               'sourceUrl', 'fileUrl', 'path', 'durationSec', 'bpm',
               'strength', 'source', 'octaveUp']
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
    """Огибающая звука через спектральный поток (раздел 2).

    Возвращает (частота, сигнал): поток суммируется по всем частотам.
    """
    x, sr = sf.read(path, dtype='float64')
    if x.ndim > 1:
        x = x.mean(axis=1)  # моно
    if sr != AUDIO_SR:
        g = math.gcd(int(sr), AUDIO_SR)
        x = signal.resample_poly(x, AUDIO_SR // g, int(sr) // g)
    _f, _t, Z = signal.stft(x, fs=AUDIO_SR, nperseg=SPECTRUM_WINDOW,
                            noverlap=SPECTRUM_WINDOW - SPECTRUM_HOP, boundary=None)
    logm = np.log1p(1000.0 * np.abs(Z))
    flux = np.diff(logm, axis=1)
    flux[flux < 0] = 0.0  # только положительные приращения
    return AUDIO_SR / float(SPECTRUM_HOP), flux.sum(axis=0)


# ---------- темп ----------

def tempo_scores(env, fps):
    """Счёт темпа по сетке лагов (раздел 2 контракта): два массива значений.

    Перед сглаживанием сигнал пересчитывается на сетку в TEMPO_UPSAMPLE раз
    чаще кубическим сплайном по времени (точность лага выше целого отсчёта
    исходной сетки); все временные окна заданы в секундах, поэтому дальше
    меняется только частота сетки. Возвращает (lags, bpms, sc, total, fps):
    лаги, темпы лагов, счёт без приора (sc), счёт с приором (total = sc,
    умноженный на логнормальный колокол с центром PRIOR_CENTER и шириной
    PRIOR_WIDTH_OCT) и частоту сетки счёта. Для короткого или пустого
    сигнала возвращает (None, None, None, None, fps). Внимание: частота
    сетки счёта увеличена в TEMPO_UPSAMPLE раз -- сигналы и темпы с этой
    частотой повторно в tempo_scores подавать нельзя (сетка пересчитается
    снова и временные окна исказятся).
    """
    e = np.asarray(env, dtype=np.float64)
    # пересчёт на сетку в TEMPO_UPSAMPLE раз чаще: кубический сплайн
    # по времени в секундах, конец сигнала не выходит за исходный диапазон
    if TEMPO_UPSAMPLE > 1 and e.shape[0] >= 4:
        t_old = np.arange(e.shape[0], dtype=float) / fps
        e = CubicSpline(t_old, e)(
            np.arange((e.shape[0] - 1) * TEMPO_UPSAMPLE + 1, dtype=float) /
            (fps * TEMPO_UPSAMPLE))
        fps = fps * TEMPO_UPSAMPLE
    # скользящее среднее -- те же секунды: было 15 отсчётов исходной сетки
    e = e - np.convolve(e, np.ones(15 * TEMPO_UPSAMPLE) /
                        (15.0 * TEMPO_UPSAMPLE), mode='same')
    e = np.maximum(e, 0.0)  # отрицательные значения отбрасываются
    e = e - e.mean()
    n = e.shape[0]
    lags = np.arange(int(60.0 * fps / BPM_MAX), int(60.0 * fps / BPM_MIN) + 1)
    if n < 4 * lags[-1] + 2 or np.max(np.abs(e)) <= 0.0:
        return None, None, None, None, fps
    ac = signal.correlate(e, e, mode='full')[n - 1:]
    ac = ac / (ac[0] + 1e-12)
    # нормировка на длину перекрытия (меньшая надёжность краёв)
    ac = ac * n / np.maximum(n - np.arange(n), 1)
    sc = ac[lags] + 0.5 * ac[np.minimum(2 * lags, n - 1)] + 0.25 * ac[np.minimum(3 * lags, n - 1)]
    bpms = 60.0 * fps / lags
    prior = np.exp(-0.5 * (np.log2(bpms / PRIOR_CENTER) / PRIOR_WIDTH_OCT) ** 2)
    total = sc * prior
    return lags, bpms, sc, total, fps


def tempo_peak(lags, bpms, sc, total, fps):
    """Основной темп и сила по готовым массивам счёта: (bpm, сила)."""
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


def tempo(env, fps):
    """Темп сигнала по автокорреляции (раздел 2 контракта): (bpm, сила).

    Для короткого или пустого сигнала возвращает (0.0, 0.0).
    """
    lags, bpms, sc, total, fps = tempo_scores(env, fps)
    if lags is None:
        return 0.0, 0.0
    return tempo_peak(lags, bpms, sc, total, fps)


def octave_up(sc, bpms, bpm, strength):
    """Отношение счёта на удвоенном темпе к счёту на основном (S5a).

    Максимум счёта без приора в окне плюс-минус OCTAVE_WINDOW (1,5 процента)
    вокруг удвоенного основного темпа, делённый на счёт без приора в
    основном темпе (сила из tempo); четыре знака. Прочерк, если удвоенный
    темп выше BPM_MAX или значение не считается.
    """
    if bpm <= 0.0 or strength <= 0.0 or 2.0 * bpm > BPM_MAX:
        return '--'
    idx = [j for j in range(len(bpms))
           if abs(bpms[j] / (2.0 * bpm) - 1.0) <= OCTAVE_WINDOW]
    if not idx:
        return '--'
    return '%.4f' % (max(sc[j] for j in idx) / strength)


# ---------- точка старта (specs/studio/music-pick-start.md) ----------

def music_beats(path, bpm):
    """Удары музыки по известному периоду (раздел 2 контракта music-pick-start).

    Файл читается как в audio_envelope (моно, 22050 Гц, окно 1024, шаг 256),
    период T = 60 / bpm секунд. Возвращает (фаза p, период T, силы ударов):
    фаза -- лучшая из PHASE_STEPS равных шагов на период по наибольшему
    среднему огибающей (линейная интерполяция по времени) в точках p + i*T
    по всем ударам внутри файла; сила удара -- огибающая в точке удара.
    Время индекса огибающей j -- центр сегмента (j+1): спектральный поток
    есть рост спектра сегмента (j+1) относительно сегмента j, поэтому
    точка удара относится к сегменту, на который пришёлся рост (проверено
    на синтетическом щелчке: фаза совпадает с сеткой щелчков в пределах
    0,01 секунды). Ударов внутри файла нет -- возвращается (0.0, T, []).
    """
    _fps_env, env = audio_envelope(path)
    T = 60.0 / bpm
    t = (np.arange(env.shape[0], dtype=float) + 1.0) * SPECTRUM_HOP / AUDIO_SR \
        + SPECTRUM_WINDOW / (2.0 * AUDIO_SR)
    duration = t[-1] if t.size else 0.0
    best_p, best_mean = 0.0, -1.0
    for j in range(PHASE_STEPS):
        p = j * T / PHASE_STEPS
        n = int(math.floor((duration - p) / T)) + 1
        if n <= 0:
            continue
        m = float(np.mean(np.interp(p + np.arange(n) * T, t, env)))
        if m > best_mean:
            best_mean, best_p = m, p
    if best_mean < 0.0:
        return 0.0, T, []
    n = int(math.floor((duration - best_p) / T)) + 1
    beats = best_p + np.arange(n) * T
    return best_p, T, np.interp(beats, t, env).tolist()


def motion_accents(trial_dir, seq):
    """Акценты движения эталона (раздел 2 контракта music-pick-start).

    Сигнал движения -- motion_signal по эталону
    <trial_dir>/<seq>.canonical.json, сглаженный скользящим средним
    ACCENT_SMOOTH_SEC (0,1) секунды; акценты -- локальные максимумы сигнала,
    отстоящие друг от друга не меньше чем на ACCENT_MIN_DIST_SEC (0,15)
    секунды (при конфликте остаётся более высокий максимум).
    Возвращает (времена акцентов в секундах, высоты максимумов); акцентов
    нет -- два пустых списка.
    """
    path = os.path.join(trial_dir, seq + '.canonical.json')
    fps, sig = motion_signal(path)
    win = max(1, int(round(ACCENT_SMOOTH_SEC * fps)))
    sm = np.convolve(sig, np.ones(win) / win, mode='same')
    dist = max(1, int(round(ACCENT_MIN_DIST_SEC * fps)))
    peaks, _ = signal.find_peaks(sm, distance=dist)
    return (peaks / float(fps)).tolist(), sm[peaks].tolist()


def first_accent(trial_dir, seq):
    """Первый акцент движения (раздел 2 контракта music-pick-start).

    Самый ранний максимум сигнала движения (motion_accents) с высотой не
    ниже трети типичной (типичный акцент -- медиана высот всех максимумов).
    Возвращает время акцента в секундах или None, если максимумов нет или
    нет подходящего.
    """
    times, heights = motion_accents(trial_dir, seq)
    if not heights:
        return None
    typ = float(np.median(heights))
    for t, h in zip(times, heights):
        if h >= ACCENT_MIN_FRACTION * typ:
            return float(t)
    return None


def family_shift(rows, family):
    """Сдвиг семьи delta из таблицы сдвигов (раздел 2 контракта).

    Возвращает (delta, True) для строки с равным family; нет строки --
    (0.0, False) (статус танца тогда не выше weak).
    """
    for r in rows:
        if r.get('family', '') == family:
            try:
                return float(r.get('shiftSec', '') or 0.0), True
            except ValueError:
                return 0.0, False
    return 0.0, False


def align_point(p, T, strengths, a, delta, source_sec, dance_sec,
                intro_sound=None, typical=None):
    """Точка старта без чтения файлов (раздел 2 контракта music-pick-start).

    Чистая функция: удары b_j = p + j*T с силами strengths[j] (типичная
    сила -- медиана strengths или typical), первый акцент движения a,
    сдвиг семьи delta (семья без строки в таблице сдвигов -- ноль),
    длительность исходника source_sec, длительность танца dance_sec,
    intro_sound(c) -- есть ли звук в первых INTRO_CHECK_SEC секундах
    нового файла при отрезании c (по умолчанию звук есть).

    Кандидат (j, f): f = a - delta + k*T (кратно T с допуском MOD_TOL_SEC)
    в пределах от INTRO_MIN_SEC до INTRO_MAX_SEC включительно и не
    превышающее b_j; c = b_j - f >= 0; source_sec - c >= dance_sec - 1.
    Для каждого j берётся наибольшее такое f. Выбор: среди кандидатов с
    сильным ударом старта (e_j >= половины типичной) и со звуком во
    вступлении -- наименьшее c, при равенстве c -- наибольшее f: статус
    'ok' (наличие строки семьи в таблице сдвигов на статус не влияет);
    таких кандидатов нет -- наименьшее c среди остальных: 'weak';
    кандидатов нет -- 'none'.
    Возвращает (j, f, c, status).
    """
    if T <= 0.0 or not strengths:
        return None, None, None, 'none'
    typ = float(np.median(strengths)) if typical is None else float(typical)
    target = a - delta
    good, rest = [], []
    for j in range(len(strengths)):
        b = p + j * T
        upper = min(INTRO_MAX_SEC, b)
        if upper < INTRO_MIN_SEC:
            continue
        k_lo = int(math.ceil((INTRO_MIN_SEC - target) / T)) - 1
        k_hi = int(math.floor((upper - target) / T)) + 1
        best_f = None
        for k in range(k_lo, k_hi + 1):
            f = target + k * T
            if (INTRO_MIN_SEC <= f <= upper and
                    abs(f - target - k * T) <= MOD_TOL_SEC and
                    (best_f is None or f > best_f)):
                best_f = f
        if best_f is None:
            continue
        c = b - best_f
        if c < 0.0 or source_sec - c < dance_sec - 1.0:
            continue
        strong = strengths[j] >= BEAT_HALF_FRACTION * typ
        sound = True if intro_sound is None else bool(intro_sound(c))
        (good if (strong and sound) else rest).append((j, best_f, c))
    for pool, status in ((good, 'ok'), (rest, 'weak')):
        if pool:
            j, f, c = min(pool, key=lambda x: (round(x[2], 6), -x[1]))
            return j, f, c, status
    return None, None, None, 'none'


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
    """Лицензия ccMixter: строка license_name начинается с Attribution, CC0
    или Public Domain (S3 -- любая лицензия Creative Commons)."""
    n = (name or '').lower()
    return (n.startswith('attribution') or n.startswith('cc0') or
            n.startswith('public domain'))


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
    with open(os.path.join(ddir, 'source.json'), 'w', encoding='utf-8') as f:
        json.dump(doc, f, ensure_ascii=False, indent=2)


def cmd_pool(args):
    queries = [q.strip() for q in args.queries.split(';') if q.strip()]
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
                                    '', '', cand['source'], ''])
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
            while stats['downloaded'] < args.limit and page <= OPENVERSE_MAX_PAGES:
                url = 'https://api.openverse.org/v1/audio/?' + urllib.parse.urlencode(
                    {'q': q, 'license': ','.join(OPENVERSE_LICENSES),
                     'source': 'jamendo', 'filetype': fmt,
                     'page_size': OPENVERSE_PAGE_SIZE, 'page': page})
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
                    # правило S10: для групп JZ и CH кандидат, не прошедший
                    # проверку по меткам и названию, не скачивается (S10)
                    if (args.group in S10_GROUPS and
                            not dance_fit({'tags': cand['tags'],
                                           'title': cand['title']})):
                        skip('s10')
                        continue
                    # правило стиля S11: для групп JZ, CH и LO кандидат без
                    # слова своей семьи (или с чужим словом в жанрах и
                    # метках) не скачивается (ccMixter не фильтруется)
                    if not style_ok({'genres': cand['genres'],
                                     'tags': cand['tags'],
                                     'title': cand['title']}, args.group):
                        skip('s11')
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


def audio_tempo_pool(pool_path):
    """Второй вид audio-tempo (раздел 3 контракта): темп треков пула на месте.

    Для строк pool.tsv, у которых пуст хотя бы один из столбцов bpm и
    octaveUp, считает темп файла по столбцу path и заполняет столбцы
    durationSec, bpm, strength, octaveUp в самом pool.tsv; строки, где оба
    заполнены, не трогает (строка с прочерком в bpm считается имеющей
    темп); файл, который не читается, пропускает и называет. Столбец
    octaveUp -- последний в заголовке: у файла со старым заголовком
    дописывается в конец, значения старых строк до пересчёта пустые.
    octaveUp -- максимум счёта без приора в окне плюс-минус 1,5 процента
    вокруг удвоенного основного темпа, делённый на счёт без приора в
    основном темпе (четыре знака); прочерк, если удвоенный темп выше
    BPM_MAX или значение не считается.
    """
    with open(pool_path, 'r', encoding='utf-8') as f:
        lines = [ln.rstrip('\n') for ln in f]
    data = [ln for ln in lines if ln.strip() and not ln.lstrip().startswith('#')]
    old_header = data[0].split('\t')
    header = list(old_header)
    if 'octaveUp' not in header:
        header.append('octaveUp')  # старый заголовок: столбец в конец
    rows = [dict(zip(old_header, ln.split('\t'))) for ln in data[1:]]
    filled, bad = 0, []
    for r in rows:
        if all(bool(str(r.get(c, '') or '').strip())
               for c in ('bpm', 'octaveUp')):
            continue  # строки с заполненными столбцами темпа не трогаются
        path = r.get('path', '')
        try:
            info = sf.info(path)
            fps_env, sig = audio_envelope(path)
        except Exception as e:
            print('  не читается %s: %s' % (path, e))
            bad.append(path)
            continue
        lags, bpms, sc, total, fps_grid = tempo_scores(sig, fps_env)
        if lags is None:
            bpm, strength, oct_col = 0.0, 0.0, '--'
        else:
            bpm, strength = tempo_peak(lags, bpms, sc, total, fps_grid)
            oct_col = octave_up(sc, bpms, bpm, strength)
        r['durationSec'] = '%.2f' % (info.frames / float(info.samplerate))
        r['bpm'] = '%.2f' % bpm
        r['strength'] = '%.4f' % strength
        r['octaveUp'] = oct_col
        filled += 1
    with open(pool_path, 'w', encoding='utf-8', newline='') as f:
        f.write('\t'.join(header) + '\n')
        for r in rows:
            f.write('\t'.join(str(r.get(c, '')) for c in header) + '\n')
    print('строк: %d, заполнено: %d, не читается: %d -> %s' %
          (len(rows), filled, len(bad), pool_path))
    if bad:
        print('не читается (%d): %s' % (len(bad), ', '.join(bad)))
    return 0


def cmd_audio_tempo(args):
    if args.pool:
        return audio_tempo_pool(args.pool)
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
    return any(abs(ratio / t - 1.0) <= CALIBRATE_TOL for t in (1.0, 2.0, 0.5))


def url_host(url):
    """Имя хоста адреса строчными ('' при пустом адресе или ошибке)."""
    try:
        return (urllib.parse.urlsplit(str(url)).hostname or '').lower()
    except ValueError:
        return ''


def host_is(host, base):
    """Хост равен base или является его поддоменом."""
    return host == base or host.endswith('.' + base)


def is_music(source_json):
    """Фильтр музыки (S9, изменение 17.12.2026) по source.json трека:
    адрес страницы (sourceUrl) -- на хосте из MUSIC_HOSTS (jamendo.com или
    ccmixter.org). Без source.json трек не берётся."""
    if not source_json:
        return False
    host = url_host(source_json.get('sourceUrl') or '')
    return any(host_is(host, b) for b in MUSIC_HOSTS)


def dance_fit(source_json):
    """Правило S10 (изменение 17.12.2026) по source.json кандидата Jamendo
    (поле tags -- список строк, title -- название): есть метка instrumental,
    нет меток вокала и меток спокойного настроя (сравнение по точной
    строке), нет спокойных слов в названии (по вхождению без учёта
    регистра)."""
    if not source_json:
        return False
    tags = {str(t).strip() for t in (source_json.get('tags') or [])}
    if S10_REQUIRED_TAG not in tags:
        return False
    if tags.intersection(S10_VOCAL_TAGS) or tags.intersection(S10_CALM_TAGS):
        return False
    title = str(source_json.get('title') or '').lower()
    return not any(w in title for w in S10_CALM_TITLE_WORDS)


def style_ok(source_json, group):
    """Правило стиля (S11) по жанрам, меткам и названию трека: у групп JZ и CH
    в жанрах, метках или названии есть слово джазовой семьи, у группы LO --
    одно из funk, disco, groove, soul, boogie, jazz; и в жанрах и метках нет
    ни одного чужого слова. Слова ищутся подстрокой без учёта регистра.
    Для остальных групп (CA, «общая») правило не действует -- всегда истина.
    """
    if group not in STYLE_GROUPS:
        return True
    if not source_json:
        return False
    genres = ' '.join(str(g) for g in (source_json.get('genres') or [])).lower()
    tags = ' '.join(str(x) for x in (source_json.get('tags') or [])).lower()
    title = str(source_json.get('title') or '').lower()
    words = STYLE_JAZZ_WORDS if group in STYLE_JAZZ_GROUPS else STYLE_FUNK_WORDS
    if not any(w in genres or w in tags or w in title for w in words):
        return False
    return not any(w in genres or w in tags for w in STYLE_FOREIGN_WORDS)


def cmd_calibrate(args):
    dances = {r['seq']: r for r in read_tsv(args.dances)}
    wavs = set()
    if os.path.isdir(args.wav_dir):
        wavs = {f[:-4] for f in os.listdir(args.wav_dir) if f.lower().endswith('.wav')}
    rows = []
    matched = 0
    for seq in sorted(set(dances) & wavs):
        dance_bpm = float(dances[seq]['bpm'])
        fps_env, env = audio_envelope(
            os.path.join(args.wav_dir, seq + '.wav'))
        music_bpm, _ = tempo(env, fps_env)
        ratio = dance_bpm / music_bpm if music_bpm > 0 else 0.0
        m = 1 if (music_bpm > 0 and dance_bpm > 0 and ratio_match(ratio)) else 0
        matched += m
        rows.append((seq, '%.2f' % dance_bpm, '%.2f' % music_bpm, '%.4f' % ratio, m))
    write_tsv(args.out, ['seq', 'danceBpm', 'musicBpm', 'ratio', 'match'], rows)
    fraction = matched / float(len(rows)) if rows else 0.0
    print('пар: %d, совпадений: %d, доля: %.4f' % (len(rows), matched, fraction))
    return 0 if fraction >= GATE_FRACTION else 1


def cmd_align_calibrate(args):
    """align-calibrate (раздел 3 контракта music-pick-start): таблица сдвигов семей.

    Пары «танец, музыка датасета с тем же именем» -- строки таблицы
    калибровки с match равным 1. У пары: удары музыки по периоду
    60/musicBpm (music_beats), акценты движения эталона (motion_accents);
    сдвиг акцента -- расстояние со знаком до ближайшего удара музыки
    (в пределах половины периода), сдвиг пары -- медиана сдвигов её
    акцентов. Семья -- код стиля танца из каталога. Выход -- таблица
    family, pairs, shiftSec, spreadSec, within10: shiftSec -- медиана
    сдвигов пар семьи, spreadSec -- межквартильный размах сдвигов пар,
    within10 -- доля акцентов семьи в пределах WITHIN10_FRACTION (10
    процентов) периода. Печатает по строке на семью; пары без семьи в
    каталоге или без акцентов пропускаются и называются. Код возврата 0,
    если таблица непустая, иначе 1.
    """
    catalog = {d['seq']: d['style'] for d in read_catalog(args.catalog)}
    fam = {}
    skipped = []
    for r in read_tsv(args.calibration):
        if str(r.get('match', '')).strip() != '1':
            continue
        seq = r.get('seq', '')
        style = catalog.get(seq)
        if style is None:
            skipped.append(seq)
            continue
        music_bpm = float(r.get('musicBpm') or 0.0)
        if music_bpm <= 0.0:
            skipped.append(seq)
            continue
        p, T, _strengths = music_beats(
            os.path.join(args.wav_dir, seq + '.wav'), music_bpm)
        times, _heights = motion_accents(args.trial, seq)
        if T <= 0.0 or not times:
            skipped.append(seq)
            continue
        f = fam.setdefault(style, {'pairs': [], 'accent_in': 0,
                                   'accent_total': 0})
        shifts = [a - (p + round((a - p) / T) * T) for a in times]
        f['pairs'].append(float(np.median(shifts)))
        f['accent_total'] += len(shifts)
        f['accent_in'] += sum(1 for s in shifts
                              if abs(s) <= WITHIN10_FRACTION * T)
    rows = []
    for style in sorted(fam):
        ps = np.array(fam[style]['pairs'])
        shift = float(np.median(ps))
        spread = float(np.percentile(ps, 75) - np.percentile(ps, 25))
        within = fam[style]['accent_in'] / float(fam[style]['accent_total'])
        rows.append((style, len(ps), '%.4f' % shift, '%.4f' % spread,
                     '%.4f' % within))
        print('%s: пар %d, сдвиг %.4f с, разброс %.4f с, '
              'в пределах 10%% периода: %.4f' %
              (style, len(ps), shift, spread, within))
    write_tsv(args.out, ['family', 'pairs', 'shiftSec', 'spreadSec',
                         'within10'], rows)
    if skipped:
        print('пары пропущены (%d): %s' % (len(skipped), ', '.join(skipped)))
    print('семей: %d, пар: %d -> %s' %
          (len(rows), sum(len(f['pairs']) for f in fam.values()), args.out))
    return 0 if rows else 1


def cmd_align(args):
    """align (разделы 2-3 контракта music-pick-start): точка старта, файлы, отчёт.

    Для каждой строки таблицы целей с файлом <music-dir>/<seq>.wav: удары
    по периоду 60/danceBpm (music_beats), первый акцент движения
    (first_accent), сдвиг семьи из --shifts (family_shift); кандидат и
    выбор -- align_point, звук во вступлении -- по отсчётам int16
    переписываемого файла. Файл переписывается с индекса round(c*частота)
    до конца: первые FADE_SEC секунд громкость линейно растёт от нуля
    (множитель (i+1)/число отсчётов окна: первый отсчёт почти нулевой,
    полная громкость ровно на границе окна, без ступеньки на стыке), wav
    16 бит с прежней частотой и числом каналов. Отчёт --out: прежнее
    содержимое сохраняется как есть, новые строки дописываются в порядке
    таблицы целей; строка с этим seq уже есть: длительность файла
    (sf.info, кадры на частоту) отличается от fileSec строки не больше
    чем на REALIGN_TOL_SEC (0,05) секунды -- файл не пересобран, танец
    пропускается (файл не трогается, строка сохраняется); больше -- файл
    пересобран командой apply (она восстанавливает файл целиком), точка
    старта считается заново, файл переписывается, новая строка заменяет
    прежнюю на её месте в отчёте; цель без файла в --music-dir
    пропускается отдельным числом (строка отчёта, если была, сохраняется
    как есть). Итог на экран и код возврата -- по разделу 3 контракта.
    """
    targets = read_tsv(args.targets)
    shifts = read_tsv(args.shifts) if os.path.isfile(args.shifts) else []
    existing_lines = []
    have = {}  # seq -> (индекс строки в existing_lines, поля строки отчёта)
    if os.path.isfile(args.out) and os.path.getsize(args.out) > 0:
        with open(args.out, 'r', encoding='utf-8') as fh:
            existing_lines = [ln.rstrip('\n') for ln in fh]
        try:
            parsed = {}
            header = None
            for idx, ln in enumerate(existing_lines):
                if not ln.strip() or ln.lstrip().startswith('#'):
                    continue
                if header is None:
                    header = ln.split('\t')
                    continue
                row = dict(zip(header, ln.split('\t')))
                parsed[row.get('seq', '')] = (idx, row)
            have = parsed
        except Exception:
            have = {}
    lines = list(existing_lines) if existing_lines \
        else ['\t'.join(REPORT_HEADER)]
    counts = {'ok': 0, 'weak': 0, 'none': 0}
    skipped = 0
    recalced = 0
    no_file = []
    for t in targets:
        seq = t.get('seq', '')
        family = t.get('group', '') or t.get('style', '')
        path = os.path.join(args.music_dir, seq + '.wav')
        prev = have.get(seq)
        if not os.path.isfile(path):
            # файла в --music-dir нет: танец считается в «нет файла»
            # (код возврата не влияет); строка отчёта, если была,
            # сохраняется как есть
            no_file.append(seq)
            continue
        info = sf.info(path)
        source_sec = info.frames / float(info.samplerate)
        if prev is not None:
            # строка отчёта есть: длительность файла отличается от fileSec
            # строки не больше чем на REALIGN_TOL_SEC -- файл не пересобран,
            # танец пропускается; иначе файл пересобран командой apply (она
            # восстанавливает файл целиком), точка старта считается заново
            try:
                prev_sec = float(prev[1].get('fileSec', ''))
            except ValueError:
                prev_sec = None
            if prev_sec is not None and \
                    abs(source_sec - prev_sec) <= REALIGN_TOL_SEC:
                skipped += 1
                continue
            recalced += 1
        dance_bpm = float(t['danceBpm'])
        dance_sec = float(t['danceSec'])
        data, sr = sf.read(path, dtype='int16')
        fade_n = max(1, int(round(FADE_SEC * sr)))

        def intro_sound(c, data=data, sr=sr, frames=info.frames,
                        fade_n=fade_n):
            """Звук во вступлении (раздел 2): средний квадрат отсчётов
            первых INTRO_CHECK_SEC секунд нового файла (с учётом
            нарастания громкости) выше INTRO_DB дБ полной шкалы."""
            i0 = int(round(c * sr))
            i1 = min(frames, i0 + int(round(INTRO_CHECK_SEC * sr)))
            if i1 <= i0:
                return False
            seg = np.asarray(data[i0:i1], dtype=np.float64)
            nf = min(fade_n, seg.shape[0])
            ramp = (np.arange(nf, dtype=np.float64) + 1.0) / fade_n
            if seg.ndim > 1:
                seg[:nf] *= ramp.reshape(-1, 1)
            else:
                seg[:nf] *= ramp
            ms = float(np.mean(seg * seg))
            return ms > (INTRO_SCALE * 10.0 ** (INTRO_DB / 20.0)) ** 2

        p, T, strengths = music_beats(path, dance_bpm)
        beat_typ = float(np.median(strengths)) if strengths else 0.0
        a = first_accent(args.trial, seq)
        delta = family_shift(shifts, family)[0]
        status = 'none'
        j = f = c = None
        if a is not None:
            j, f, c, status = align_point(p, T, strengths, a, delta,
                                          source_sec, dance_sec, intro_sound)
        if status == 'none':
            counts['none'] += 1
            print('  none: %s' % seq)
            row = (seq, family, t.get('danceBpm', ''),
                   '%.4f' % a if a is not None else '',
                   '%.4f' % delta,
                   '', '', '',
                   '%.4f' % beat_typ if strengths else '',
                   '%.2f' % source_sec, '%.2f' % source_sec, 'none')
        else:
            # переписывание файла: отсчёты с индекса отрезания, первые 10 мс --
            # громкость линейно растёт от нуля (множитель (i+1)/fade_n: на
            # границе окна множитель ровно 1 -- стык без ступеньки)
            cut_idx = int(round(c * sr))
            new = data[cut_idx:].copy()
            nf = min(fade_n, new.shape[0])
            ramp = (np.arange(nf, dtype=np.float64) + 1.0) / fade_n
            if new.ndim > 1:
                new[:nf] = np.round(new[:nf] * ramp.reshape(-1, 1)).astype(np.int16)
            else:
                new[:nf] = np.round(new[:nf] * ramp).astype(np.int16)
            sf.write(path, new, sr, subtype='PCM_16', format='WAV')
            file_sec = new.shape[0] / float(sr)
            counts[status] += 1
            row = (seq, family, t.get('danceBpm', ''),
                   '%.4f' % a, '%.4f' % delta,
                   '%.4f' % (p + j * T), '%.4f' % (cut_idx / float(sr)),
                   '%.4f' % f, '%.4f' % strengths[j], '%.4f' % beat_typ,
                   '%.2f' % source_sec, '%.2f' % file_sec, status)
            print('  %s: %s' % (status, seq))
        text = '\t'.join(str(x) for x in row)
        if prev is not None:
            lines[prev[0]] = text  # пересборка apply: строка на прежнем месте
        else:
            lines.append(text)
    d = os.path.dirname(os.path.abspath(args.out))
    if d:
        os.makedirs(d, exist_ok=True)
    with open(args.out, 'w', encoding='utf-8', newline='') as fh:
        fh.write('\n'.join(lines) + '\n')
    print('танцев: %d, ok: %d, weak: %d, none: %d, пропущено: %d, '
          'пересчитано: %d, нет файла: %d%s' %
          (len(targets), counts['ok'], counts['weak'], counts['none'],
           skipped, recalced, len(no_file),
           '' if not no_file else ' (' + ', '.join(no_file) + ')'))
    return 0 if counts['none'] == 0 else 1


def song_groups(targets):
    """Группы одной песни (S6): цели одного стиля, у которых длины отличаются
    не больше чем на 2 секунды и целевые темпы (danceBpm) не больше чем на
    3 процента друг от друга (попарно внутри группы); длина группы --
    наибольшая из длин. Возвращает список dict(style, members (цели),
    idx (индексы целей), sec) в порядке первой цели каждой группы."""
    groups = []
    for idx, t in enumerate(targets):
        style = t.get('group', '') or t.get('style', '')
        sec = float(t['danceSec'])
        bpm = float(t['danceBpm'])
        placed = False
        for g in groups:
            if g['style'] != style:
                continue
            ok = all(
                abs(sec - float(m['danceSec'])) <= SONG_SEC_TOL and
                (max(bpm, float(m['danceBpm'])) /
                 max(min(bpm, float(m['danceBpm'])), 1e-9) - 1.0) <= SONG_BPM_TOL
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


def eligible_tracks(group, tracks):
    """Подходящие треки группы одной песни (S4, S5, S9, S10, S11): группа
    пула -- своя, «общая» или (для целей JZ и CH) соседняя группа раннего
    джаза; фильтры музыки (S9) и стиля (S11) применены при построении
    списка треков; для цели JZ или CH кандидат Jamendo проходит правило S10
    по source.json (S10); кандидат (темп, октава, ярус S5a) подходит, если
    для всех членов группы |factor - 1| <= STRETCH_TOL (только отношение 1)
    и trackSec / factor >= длина группы минус 1 секунда (допуск длины S5);
    из кандидатов трека берётся подходящий с меньшим ярусом, при равенстве
    -- с меньшим отклонением (S5a: ярус раньше отклонения).
    Список (максимальное |factor - 1|, трек, темп кандидата, октава, ярус)."""
    out = []
    for t in tracks:
        if not track_group_ok(t['group'], group['style']):
            continue
        if (group['style'] in S10_GROUPS and t['jamendo'] and
                not dance_fit(t['source_json'])):
            continue
        best = None  # (ярус, отклонение, темп, октава)
        for bpm, octv, tier in t['cands']:
            dev = 0.0
            ok = True
            for m in group['members']:
                factor = float(m['danceBpm']) / bpm
                if abs(factor - 1.0) > STRETCH_TOL:
                    ok = False
                    break
                if t['sec'] / factor < group['sec'] - LEN_TOL_SEC:
                    ok = False
                    break
                dev = max(dev, abs(factor - 1.0))
            if ok and (best is None or (tier, dev) < (best[0], best[1])):
                best = (tier, dev, bpm, octv)
        if best is not None:
            out.append((best[1], t, best[2], best[3], best[0]))
    return out


def best_track(group, eligible):
    """Лучший кандидат (S5a, S4, S5): сначала меньший ярус, затем треки
    своей группы, затем соседней; меньшее |factor - 1|, при равенстве
    меньший излишек длины, при равенстве меньший идентификатор. Возвращает
    весь кортеж победителя."""
    own = lambda x: 0 if x[1]['group'] == group['style'] else 1
    return min(eligible,
               key=lambda x: (x[4], own(x), x[0], x[1]['sec'] - group['sec'],
                              x[1]['id']))


def cmd_match(args):
    targets = read_tsv(args.targets)
    pool = read_tsv(args.pool)
    rejected = set(read_list_file(args.rejected)) if args.rejected else set()
    # трек пула входит в расчёт, если у него есть темп, длина и сила не ниже
    # MIN_STRENGTH (S5a), он проходит фильтр музыки (S9: адрес страницы
    # sourceUrl на jamendo.com или ccmixter.org), правило стиля (S11) и не
    # отклонён; не прошедший фильтр не берётся ни в одном проходе и ни как
    # повтор; строка с прочерком в bpm не входит в расчёт (float('-') даёт
    # ValueError, строка пропускается)
    tracks = []
    filter_out = []
    style_out = []
    weak_out = []
    for t in pool:
        try:
            bpm_main = float(t.get('bpm', ''))
            sec = float(t.get('durationSec', ''))
            strength = float(t.get('strength', ''))
        except ValueError:
            continue
        if bpm_main <= 0.0 or sec <= 0.0 or t.get('id', '') in rejected:
            continue
        if strength < MIN_STRENGTH:  # сила ниже MIN_STRENGTH -- темп недостоверен
            weak_out.append(t.get('id', ''))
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
        host = url_host((source_json or {}).get('sourceUrl') or '')
        if not is_music(source_json):
            filter_out.append(t.get('id', ''))
            continue
        group = t.get('group', '')
        if not style_ok(source_json, group):  # правило стиля (S11)
            style_out.append(t.get('id', ''))
            continue
        # кандидаты темпа (S5a): основной темп всегда, при octaveUp >=
        # OCTAVE_MIN_RATIO ещё удвоенный. Ярус основного: 1 при
        # octaveUp < OCTAVE_AMBIG, иначе 2; прочерк или пустой octaveUp при
        # основном темпе ниже 125 -- тоже ярус 2 (двойной пульс мог бы быть
        # измерен, но не был); при темпе 125 и выше удвоенный темп вне сетки
        # 50-250, занижение на октаву невозможно -- основной темп достоверен
        # (ярус 1). Удвоенный темп -- ярус 3 (octave в picks.tsv равен 1)
        oct_s = str(t.get('octaveUp', '') or '').strip()
        try:
            oct_up = float(oct_s)
        except ValueError:
            oct_up = None
        if oct_up is None:
            cands = [(bpm_main, 0, 2 if bpm_main < 125.0 else 1)]
        else:
            cands = [(bpm_main, 0, 1 if oct_up < OCTAVE_AMBIG else 2)]
            if oct_up >= OCTAVE_MIN_RATIO and 2.0 * bpm_main <= BPM_MAX:
                cands.append((2.0 * bpm_main, 1, 3))
        tracks.append({'id': t['id'], 'group': group,
                       'sec': sec, 'source_json': source_json,
                       'jamendo': host_is(host, 'jamendo.com'),
                       'cands': cands})
    print('треков пула с темпом и длиной: %d, фильтр музыки отсёк: %d, '
          'правило стиля отсекло: %d, слабая сила (ниже %.2f): %d' %
          (len(tracks), len(filter_out), len(style_out), MIN_STRENGTH,
           len(weak_out)))
    if filter_out:
        print('не прошли фильтр (%d): %s' % (len(filter_out),
                                             ', '.join(filter_out)))
    if style_out:
        print('не прошли правило стиля (%d): %s' % (len(style_out),
                                                    ', '.join(style_out)))
    if weak_out:
        print('слабая сила темпа (%d): %s' % (len(weak_out),
                                              ', '.join(weak_out)))
    groups = song_groups(targets)
    n_eligible = [len(eligible_tracks(g, tracks)) for g in groups]
    # цели идут в порядке роста числа подходящих треков (при равенстве --
    # порядок таблицы целей: сортировка стабильная)
    order = sorted(range(len(groups)), key=lambda gi: (n_eligible[gi], groups[gi]['idx'][0]))
    used = set()
    assigned = {}  # индекс цели -> (трек, reused, темп, октава, ярус)

    def assign(gi):
        g = groups[gi]
        elig = eligible_tracks(g, tracks)
        if not elig:
            return False
        fresh = [x for x in elig if x[1]['id'] not in used]
        if fresh:
            _, track, cand_bpm, octv, tier = best_track(g, fresh)
            reused = 0
            used.add(track['id'])
        else:
            # треков меньше, чем песен: лучший занятый, пометка reused
            _, track, cand_bpm, octv, tier = best_track(g, elig)
            reused = 1
        for idx in g['idx']:
            if idx not in assigned:
                assigned[idx] = (track, reused, cand_bpm, octv, tier)
        return True

    for gi in order:
        assign(gi)

    rows = []
    for idx, t in enumerate(targets):
        a = assigned.get(idx)
        if a is None:
            rows.append((t['seq'], t['style'], t['danceBpm'], t['danceSec'],
                         '', '', 0, '', '', '', 0, '', 'none'))
        else:
            track, reused, cand_bpm, octv, tier = a
            factor = float(t['danceBpm']) / cand_bpm
            gnum = next(gi for gi, g in enumerate(groups, start=1)
                        if idx in g['idx'])
            rows.append((t['seq'], t['style'], t['danceBpm'], t['danceSec'],
                         track['id'], '%.2f' % cand_bpm, octv, tier,
                         '%.2f' % track['sec'], '%.4f' % factor, reused,
                         gnum, 'ok'))
    write_tsv(args.out, ['seq', 'style', 'danceBpm', 'danceSec', 'trackId',
                         'trackBpm', 'octave', 'tier', 'trackSec', 'factor',
                         'reused', 'songGroup', 'status'], rows)
    none_list = [r[0] for r in rows if r[12] == 'none']
    ok_rows = [r for r in rows if r[12] == 'ok']
    print('целей: %d, назначено: %d, из них ярус 1: %d, ярус 2: %d, '
          'ярус 3: %d, повторно: %d, без кандидата (%d): %s' %
          (len(rows), len(ok_rows),
           sum(1 for r in ok_rows if r[7] == 1),
           sum(1 for r in ok_rows if r[7] == 2),
           sum(1 for r in ok_rows if r[7] == 3),
           sum(int(r[10]) for r in rows),
           len(none_list), ', '.join(none_list)))
    return 0


def cmd_apply(args):
    """apply (раздел 3 контракта изменения): файлы <имя танца>.wav и кредиты.

    Берёт строки picks со статусом ok. Если |factor - 1| < 0,001, трек
    копируется как раньше (wav -- копия, flac, ogg, mp3 читаются soundfile
    и пишутся wav 16 бит); иначе исходник приводится к темпу танца
    программой music_stretch.py -- отдельный процесс тем же интерпретатором
    (pedalboard, GPL-3.0), результат -- <music-dir>/<имя танца>.wav
    (wav 16 бит, частота и число каналов исходника). Название, автор,
    лицензия и адреса трека -- из строки пула --pool по trackId.
    Если у какого-то танца файл не получен (нет исходника или подгонка не
    удалась), причина печатается, кредиты пишутся только по танцам с
    полученным файлом, код возврата 1; если всё получено -- код 0.
    Из <music-dir> удаляются файлы <имя>.wav, чьих танцев нет среди
    назначенных (только имена танцев каталога). Файл кредитов переписывается
    целиком: seq, title, creator, license, licenseUrl, sourceUrl, fileUrl,
    trackBpm, octave (1 у строки со счётом octave равным 1, иначе 0),
    tier (ярус S5a: 1, 2 или 3; ярусы 2 и 3 -- «проверить на слух»),
    danceBpm, stretch (процент изменения скорости со знаком и
    одним знаком после запятая; 0.0 у скопированного). Файл кредитов --
    аргумент --credits, по умолчанию specs/player/music-pick.tsv.
    Танец не пересобирается («без изменений»), если в прежнем файле
    кредитов есть строка с теми же seq, треком и stretch (в кредитах
    отдельного столбца trackId нет, трек сопоставляется по sourceUrl
    и fileUrl строки пула; сравнение строк, stretch в формате %.1f),
    а файл <music-dir>/<seq>.wav существует с длительностью в пределах
    0,1 секунды от trackSec / factor; прежние кредиты читаются до
    перезаписи.
    """
    picks = read_tsv(args.picks)
    pool = {r['id']: r for r in read_tsv(args.pool)}
    os.makedirs(args.music_dir, exist_ok=True)
    assigned = [p for p in picks if p.get('status') == 'ok']
    assigned_names = {p['seq'] for p in assigned}
    copied, stretched, unchanged, no_file, failed = 0, 0, 0, [], []
    obtained = []  # танцы с полученным файлом (по ним пишутся кредиты)
    # прежние кредиты -- до перезаписи: ключ (seq, sourceUrl, fileUrl)
    prev_credits = {}
    if os.path.isfile(args.credits):
        for r in read_tsv(args.credits):
            prev_credits[(r.get('seq', ''), r.get('sourceUrl', ''),
                          r.get('fileUrl', ''))] = r.get('stretch', '')
    stretch_script = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                                  STRETCH_PROGRAM)
    for p in assigned:
        track_id = p['trackId']
        c = pool.get(track_id, {})
        dst = os.path.join(args.music_dir, p['seq'] + '.wav')
        factor = float(p.get('factor') or 1.0)
        stretch = 0.0 if abs(factor - 1.0) < STRETCH_COPY_TOL else \
            (factor - 1.0) * 100.0
        # без изменений: тот же танец, трек и stretch, файл на месте
        # с длительностью в пределах UNCHANGED_TOL_SEC от ожидаемой
        # (копия сохраняет длину исходника, подгонка даёт trackSec / factor)
        if prev_credits.get((p['seq'], str(c.get('sourceUrl', '')),
                             str(c.get('fileUrl', '')))) == \
                '%.1f' % stretch and os.path.isfile(dst):
            try:
                info = sf.info(dst)
            except Exception:
                # повреждённый файл (нулевая длина, обрыв записи) --
                # считаем изменённым и пересобираем обычным путём
                print('  файл не читается, пересобирается: %s' % p['seq'])
            else:
                track_sec = float(p.get('trackSec') or 0.0)
                expected_sec = track_sec \
                    if abs(factor - 1.0) < STRETCH_COPY_TOL else track_sec / factor
                if abs(info.frames / info.samplerate - expected_sec) \
                        <= UNCHANGED_TOL_SEC:
                    print('  без изменений: %s' % p['seq'])
                    unchanged += 1
                    obtained.append(p)
                    continue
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
        if abs(factor - 1.0) < STRETCH_COPY_TOL:
            if src.lower().endswith('.wav'):
                shutil.copyfile(src, dst)  # окно играет wav -- копия без перекодировки
            else:
                # flac, ogg, mp3 читаются soundfile и пишутся wav 16 бит
                data, sr = sf.read(src, dtype='float64')
                sf.write(dst, data, sr, subtype='PCM_16', format='WAV')
            copied += 1
            obtained.append(p)
        else:
            # подгонка темпа -- отдельный процесс (pedalboard, GPL-3.0)
            env = dict(os.environ)
            env['PYTHONIOENCODING'] = 'utf-8'
            r = subprocess.run(
                [sys.executable, stretch_script, src, dst, '%.4f' % factor],
                capture_output=True, text=True, encoding='utf-8', env=env)
            if r.returncode != 0 or not os.path.isfile(dst):
                print('подгонка не удалась %s (танец %s): %s' %
                      (src, p['seq'], (r.stderr or r.stdout).strip()))
                failed.append(p['seq'])
                continue
            print('  подогнан (factor %.4f): %s' %
                  (factor, (r.stdout or '').strip()))
            stretched += 1
            obtained.append(p)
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
    # кредиты переписываются целиком, по строке на каждый танец с файлом
    rows = []
    for p in obtained:
        c = pool.get(p['trackId'], {})
        factor = float(p.get('factor') or 1.0)
        stretch = 0.0 if abs(factor - 1.0) < STRETCH_COPY_TOL else \
            (factor - 1.0) * 100.0
        octv = '1' if str(p.get('octave', '') or '').strip() == '1' else '0'
        rows.append((p['seq'], c.get('title', ''), c.get('creator', ''),
                     c.get('license', ''), c.get('licenseUrl', ''),
                     c.get('sourceUrl', ''), c.get('fileUrl', ''),
                     p.get('trackBpm', ''), octv, p.get('tier', ''),
                     p.get('danceBpm', ''), '%.1f' % stretch))
    write_tsv(args.credits, ['seq', 'title', 'creator', 'license', 'licenseUrl',
                             'sourceUrl', 'fileUrl', 'trackBpm', 'octave',
                             'tier', 'danceBpm', 'stretch'], rows)
    print('назначено: %d, скопировано: %d, подогнано: %d, без изменений: %d, '
          'нет файла трека: %d, не подогнано: %d, удалено: %d, кредитов: %d -> %s' %
          (len(assigned), copied, stretched, unchanged, len(no_file), len(failed),
           len(removed), len(rows), args.credits))
    return 1 if (no_file or failed) else 0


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
                   help='pool.tsv: заполнить durationSec/bpm/strength/octaveUp '
                        'строк с пустым bpm или octaveUp')
    p.add_argument('--out', default=None, help='файл результата (режим --files)')
    p.set_defaults(func=cmd_audio_tempo)

    p = sub.add_parser('calibrate', help='сверка темпов на парах «танец -- музыка» (ворота S2)')
    p.add_argument('--dances', required=True)
    p.add_argument('--wav-dir', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_calibrate)

    p = sub.add_parser('align-calibrate',
                       help='таблица сдвигов семей стилей по парам '
                            '«танец -- музыка датасета» (music-pick-start, S4)')
    p.add_argument('--catalog', required=True)
    p.add_argument('--calibration', required=True)
    p.add_argument('--trial', required=True)
    p.add_argument('--wav-dir', required=True)
    p.add_argument('--out', required=True)
    p.set_defaults(func=cmd_align_calibrate)

    p = sub.add_parser('align',
                       help='точка старта подобранной музыки: отрезание '
                            'вступления и отчёт (music-pick-start)')
    p.add_argument('--targets', required=True,
                   help='таблица целей specs/studio/music-pick-targets.tsv')
    p.add_argument('--trial', required=True,
                   help='каталог эталонов <seq>.canonical.json')
    p.add_argument('--shifts', required=True,
                   help='таблица сдвигов семей specs/studio/music-pick-start-shift.tsv')
    p.add_argument('--music-dir', required=True,
                   help='каталог готовых файлов <имя танца>.wav')
    p.add_argument('--out', required=True,
                   help='отчёт specs/studio/music-pick-start.tsv')
    p.set_defaults(func=cmd_align)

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
    p.add_argument('--credits', default=CREDITS_OUT,
                   help='выходной файл кредитов (по умолчанию specs/player/music-pick.tsv)')
    p.set_defaults(func=cmd_apply)

    args = ap.parse_args(argv)
    return args.func(args)


if __name__ == '__main__':
    sys.exit(main())
