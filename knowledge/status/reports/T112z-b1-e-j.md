# T112z-b1-e-j: голос «два ракурса» (классы D и E) и замечания второго контура T112z-e

Статус: сделано (исполнитель, Flash, 2027-01-01). Коммит в копии C:/work/dancelab-wt/t112zb1ej (ветка t112zb1ej).

## Сделано

1. Голос «два ракурса» (D, E):
- Замер voice_probe на data/voice-fixtures/dva_rakursa.wav (2027-01-01): «два курсе», уверенность 0.46, действие ViewsTwo.
- Услышанная форма уже внесена вариантом произношения: src/DanceLab.Voice/VoicePhraseTable.cs:232: Entry «два ракурса» с вариантом «два курсе» (комментарий :229-231, T112z-e1). Словарь и фикстура правки не требовали; тест не ослаблялся.
- Порядок подачи по коду набора: шаг 166 (tools/player/Regression/E2eGameDuoPause.cs:48, VoiceGame «два ракурса» на паузе, после постановки паузы шагом :40-49), шаг 144 (tools/player/Regression/E2ePreGameCard.cs:139-142, RunVoice на открытой карточке); подача (E2eWalkVoice.cs:26-62): проверка модели и файла, FeedFixture, команда через очередь диспетчера, ожидание Await (предел 5 с). Слушатель продукта активен до подачи, подачи раньше активации нет, правка порядка шага не нужна.
2. Ссылки в комментариях (смысл не менялся):
- tools/player/Shots/GameScreenShotsCarrier.cs: в комментариях :17-18 «:118, :229» → «:124, :236» и «:283-285» → «:291-298» (PreviewForShot), :27 «:118, :157, :219, :234» → «:124, :163, :221, :236», :37 «matrix_shots.sh:86, :90» → «:87, :92». Фактические MediaOk-проверки в GameScreenShots.cs: :124 PauseForShot, :163 TwoViewsForShot, :221 FinalForShot, :236 GesturePauseForShot (проверено grep), строки отказа matrix_shots.sh:87 и :92.
- tools/player/Regression/E2eGamePreview.cs:139: «(:93)» → «(:102)», «(:100-101)» → «(:110-111)» (вызовы RequireButton и GesturePressGame того же файла).
3. knowledge/status/reports/T112z-e2-e.md: строка HEAD заменена: итоговый коммит задачи на main d7e2a220 (git log --oneline --grep "T112z-e2-e" main); добавлен абзац про проверку «Сразу танцевать»: E2eGame.cs:131-136 и E2eGameDuo.cs:125-127 (обход после «Старта», открывшего предложение), E2eGamePreview.cs:130-156 RunAttemptFromOffer с веткой «показ не включился» (:113); почему только на ветках отказа и факты прогона 253 (duo шаг 159 OK (start-gate), соло 147 отказ без flow).

## Что слышит модель

vosk-model-ru-0.42 слышит в dva_rakursa.wav «два курсе» (voice_probe 2027-01-01, уверенность 0.46, действие ViewsTwo). Форма внесена вариантом произношения «два ракурса» (T112z-e1, VoicePhraseTable.cs:232); фикстура распознаётся стабильно: три прогона Fixtures_RecognizedAsTheirPhrases: ровно одна команда с действием ViewsTwo на каждую запись манифеста (58 записей, включая dva_rakursa.wav и odin_rakurs.wav).

## Не подтверждено

1. Номера :102 и :110-111 в комментарии E2eGamePreview.cs взяты от критика (critic-t112z-e-batch.md); сплошное чтение E2eGamePreview.cs:80-119 по бюджету не делалось, косвенное подтверждение: структура файла (строка :113 «показ не включился» стоит сразу за блоком подачи жеста).
2. Причина duo-флака «два ракурса» (в прогонах 250/253 duo 0 из 4 подач, соло 2 из 2) не установлена: командный путь и словарь в порядке, фикстура распознаётся в тесте стабильно; различение «не распознано / не сработало» (E2eWalkVoice.cs:58-60) не делалось.
3. Прогон e2e на main после слияния за ведущим (бриф); в копии не запускался.
4. data/ в копии отсутствовал, заведён junction C:/work/dancelab-wt/t112zb1ej/data → C:/work/dancelab/data (mklink /J), иначе тесты не видели бы модель и фикстуры; в гит не попадает.

## Тесты

- bash .pm/copy_test.sh t112zb1ej t112zb1ej-f1 voice Fixtures_RecognizedAsTheirPhrases: build exit 0, test exit 0, Passed 1 / Failed 0 / Skipped 0, COPY TEST RESULT: OK
- bash .pm/copy_test.sh t112zb1ej t112zb1ej-f2 voice Fixtures_RecognizedAsTheirPhrases: Passed 1 / Failed 0 / Skipped 0, COPY TEST RESULT: OK
- bash .pm/copy_test.sh t112zb1ej t112zb1ej-f3 voice Fixtures_RecognizedAsTheirPhrases: Passed 1 / Failed 0 / Skipped 0, COPY TEST RESULT: OK
- bash .pm/copy_test.sh t112zb1ej t112zb1ej view Tests: build exit 0, test exit 0, Passed 2740 / Failed 0 / Skipped 0, COPY TEST RESULT: OK
- Логи: C:/work/dancelab/.pm/out/t112zb1ej-f1_one.out, -f2_one.out, -f3_one.out, t112zb1ej_one.out.

## Правки первого контура

5. Абзац «Сразу танцевать» в T112z-e2-e.md приведён к продукту (замечание 8
   review-t112zb1eij): на пустой истории профиля первый же «Старт» открывает
   предложение показа (MainWindow.Flow.Record.cs:41-45), это штатный исход,
   «Сразу танцевать» лежит и на пути успеха; после слияния T112z-b1-e-i набор
   отвечает «Сразу танцевать» на сочетаниях с двумя ракурсами (E2ePreGameCard.cs).
   Смысл абзаца не расширен (T112z-e2-e.md:97-107).
6. Длинные тире в этом отчёте (строки 9, 10, 13, 14, 18, 22, 24, 25) и в абзаце
   T112z-e2-e.md заменены по смыслу на запятую, двоеточие и скобку (замечание 7
   review-t112zb1eij).
