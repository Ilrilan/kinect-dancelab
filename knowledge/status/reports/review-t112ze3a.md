# Ревью T112z-e3-a (тексты и подсказки экранов до игры)

Первый контур. Коммит копии 9727dfab относительно 1fd1447c.

Вердикт: блокирующего нет

## Стоит поправить

1. Мёртвый член после правки. tools/player/Login/DuoLoginText.cs:189 `public static string PanelHeading(bool noSensor) => noSensor ? NoSensorHeading : DuoHeading;` остался без вызовов в продукте: единственное место (LoginDuoStep.cs:175) этот же дифф заменил на NoSensorHeading и DuoFinalHeading. Команда `grep -rn PanelHeading tools/player tests` в копии даёт только определение и тесты (DuoLoginTextTests.cs:205-206, LoginDuoStepTests.cs:80).

2. Устаревший и удвоенный комментарий. tools/player/GestureHints.cs:36-39: прежний summary селектора HintTextFor (`/// и назад». Селектор подсказок и проверки зовут её.</summary>`) остался над новой константой GestureHintVoice (:45) и встал вторым summary (:40-44) на том же члене; над самим HintTextFor та же версия продублирована (:53-56). У константы первый summary описывает не её.

3. Ослабленные проверки. tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.Hints.cs:32 `Assert.Equal(GestureHints.WithVoice(GestureHints.GestureHint(false, true, true), true), GestureHints.GestureHintBand);` и :34 то же для GestureHintFinal: ожидание собрано тем же выражением, каким константа определена (GestureHints.cs:72, :74), упасть не может. Для Final полный литерал закрыт LayoutBandFinalTests.cs:111, для полосы литерал с голосом не проверен нигде: PreGameTextsT112ze3Tests.cs:54-55 только Contains("Голос: назовите команду", GestureHintBand).

4. Поведение без проверки в месте подключения. PreGameTextsT112ze3Tests.cs:47-51 сравнивает константы KnownNote и RemeasureNote с их же литералами, а ветки tools/player/LoginBlockUpdater.cs:120 `? (chrome.remeasureMode ? RemeasureNote : string.Empty)` и :134 `chrome.loginNote.Text = KnownNote;` тестом не покрыты. Команда `grep -rn "loginNote\.Text" tools/player/Regression tests` пуста: возврат к пустому пояснению тесты не заметят.

5. То же для заголовка вдвоём: это единственное место, где текст на экране меняется по ходу входа (LoginDuoStep.cs:175-177), а tests/DanceLab.View.Tests/LoginDuoStepTests.cs:80 проверяет только ветку без сенсора `Assert.Equal(DuoLoginText.PanelHeading(noSensor: true), panel.Heading);`. Итоговый заголовок после счёта через UpdateDuoLoginPanel не проверен.

6. Устаревший summary класса: tools/player/StatusTexts.cs:18-20 (`особое сообщение экрана возвращается как есть. Вне рамки пусто значит пусто.`) не отражает новые ветки :42-46 (две строки на «Историях» и «Что потренировать») и :50-53 («Мерки»).

## Подтверждено (по вопросам 1-5)

1. Пункты и поведение.
- Опечатка: в копии слова «поддержите» нет ни в одном типе файлов tools/player и src (`grep -rn -i поддержите` пуст). src/DanceLab.Core/Gestures/GestureLeader.cs:210 `return "Поднимите вторую руку в сторону и подержите";` и :213 `return "Выдвиньте правую ногу вперёд и подержите: правая — „да“, левая — „нет“";`. Другого источника текста шага в плеере нет: подпись шага приходит из ритуала (LoginDuoStep.cs:156-161, `ritualLeader.StepAt` и `caption`), собственных таблиц шагов с этими словами в tools/player нет.
- Процент: HistoryTexts.cs:43 `+ "\u00A0%";`, идёт в HistoryRowText и RecommendRowText (обновлённые тесты ниже).
- Семейство профилей: StatusTexts.cs:42-46 две строки на History и NextUp; :50-53 на Measures при пустом тексте `GestureHints.GestureHintShakeOnly(confirmMethods.Shake)`, GestureHints.cs:79-81 «Покачивание: нет и назад» либо пусто.
- Вход: LoginBlockUpdater.cs:120 и :134 меняют только loginNote.Text; LoginDuoStep.cs:175-177 меняет только первый аргумент SetRitualDuo (заголовок), DuoFinalHeading (DuoLoginText.cs:197-207) чистая функция уже имеющихся duoRitualFinished и Phase. Ход входа не меняется. Ветка без сенсора сохранена.
- Заголовок: DuoHeading с неразрывным пробелом (DuoLoginText.cs:183), после счёта обоих мест «Счёт окончен» либо «Не получилось, повторим» при таймауте хоть одного.
- Код продукта вне текстов не менялся: в диффе 7 файлов продукта, все изменения текстовые, плюс ожидание в UiSettingsRegression.cs:73.

2. Тесты, «было, стало»:
- DuoLoginTextTests.cs:206: «Вход вдвоём: повторяйте за призраком оба» стало тот же текст с \u00A0 перед «оба». Свойство сохранено.
- HistoryTextsTests.cs:23-24: «72 %», «50 %» стало «72\u00A0%», «50\u00A0%». Сохранено.
- HistoryTextsTests.cs:44: строка ряда с «72 %» стало с «72\u00A0%». Сохранено.
- HistoryTextsTests.cs:70: EndsWith «Последняя оценка 64 %, попыток 5» стало с \u00A0. Сохранено.
- LayoutBandFinalTests.cs:111: «Рука: наведите на кнопку · Кивок: да» стало «… · Голос: назовите команду». Сохранено, добавлено слово про голос.
- SettingsSwitchesScreenTests.Hints.cs:32 и :34: Equal(GestureHint(…), GestureHintBand/GestureHintFinal) стало Equal(WithVoice(того же выражения), константа). Ослаблено, замечание 3.
- SettingsSwitchesScreenTests.Hints.cs:49 и :57: чистая сборка и GestureHintArmOnly стало WithVoice(…, true) для chrome.StatusLineText на «Настройках». Свойство сохранено, в меню (:58) остался GestureHintArmOnly.
- UiSettingsRegression.cs:73 (регрессия продукта): GestureHint(false,false,true) стало WithVoice(…, true). Сохранено.
- Потерянных свойств нет. Новый файл PreGameTextsT112ze3Tests.cs, шесть тестов, покрытие слабое в двух местах (замечания 4, 5).

3. Новые строки интерфейса, которых нет в specs/player/labels.md (проверил поиском по словарю):
- tools/player/GestureHints.cs:45 «Голос: назовите команду».
- tools/player/GestureHints.cs:72 строка полосы: «Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду» (labels.md:244 держит прежнюю строку без голоса).
- tools/player/GestureHints.cs:74 строка итогов: «Рука: наведите на кнопку · Кивок: да · Голос: назовите команду» (labels.md:245 держит прежнюю).
- tools/player/GestureHints.cs:80 «Покачивание: нет и назад» отдельной строкой («Мерки»).
- tools/player/Login/DuoLoginText.cs:185 «Счёт окончен».
- tools/player/Login/DuoLoginText.cs:186 «Не получилось, повторим» (та же строка, что заголовок сольо-ветки LoginBlockUpdater.cs:100, в словаре её тоже нет; в словаре есть только :254 «Не получилось, покажите на точки ещё раз»).
- tools/player/LoginBlockUpdater.cs:40 «Вход выполнится сам. Кивок по «Это я»: да».
- tools/player/LoginBlockUpdater.cs:43 «Повторите движение за призраком» (в словаре :178 только длинная форма «… или выберите профиль из списка»).
- Не проверял: есть ли в словаре строки карточек истории с процентом и заголовок «Вход вдвоём» с неразрывным пробелом (labels.md:153 есть без указания на \u00A0).

4. Слово про голос. Добавляется в GestureHints.HintTextFor (GestureHints.cs:57-61, `var voice = screen != PreGameScreen.Menu && screen != PreGameScreen.Tutorial;`), его зовут StatusTexts.cs:45, :60 и PreGameChrome.Settings.cs:259; ещё в константах GestureHintBand (:72) и GestureHintFinal (:74, FinalBand.cs:61). Не добавляется: GestureHintPause и GestureHintMenu (GestureHints.cs:93-95) через PreGameChrome.Menu.cs:41 `MenuHintText => GestureHints.GestureHintPause` и AttemptPlayback.cs:95 `game.SetPauseMenuHint(owner.MenuHintText)`; GestureHintArmOnly (:71) на шаге места полной настройки (StatusTexts.cs:37).
Согласование со спецификацией: S84 нашёлся не в gesture-menu.md (там его нет), а в specs/player/voice-menu.md:13: голос действует на всех экранах до игры, кроме главного меню и обучения, на паузе и на итоговой карточке; при ритуале входа и в обучении микрофон не слушает. Правило HintTextFor и GestureHintFinal этому соответствуют. Строка меню и паузы: отдельной строки словаря для неё нет, жестовая часть по S148 (gesture-menu.md:306) на обоих экранах одна, так что одна строка допустима; но на паузе микрофон по S84 слушает, и у кнопок паузы есть голосовые фразы (labels.md:222 «продолжить», «сначала», «к трекам»), а слово про голос в строке паузы отсутствует.

5. Размеры (node .pm/locfile.cjs, первое число): GestureHints.cs 40, StatusTexts.cs 35, HistoryTexts.cs 42, LoginBlockUpdater.cs 179, DuoLoginText.cs 157, LoginDuoStep.cs 141, UiSettingsRegression.cs 97, PreGameTextsT112ze3Tests.cs 62. Все до 200. Длину методов счётчик в выводе не дал: не подтвердил инструментом; самый длинный на глаз UpdateLoginState (LoginBlockUpdater.cs:46 и далее, до :158 около 49 строк кода, хвост не считал). Внутреннего ввода (Press, RaiseEvent, SendKey) в диффе нет: дифф прочитан целиком.

## Заметки

1. Пауза и шаг места настройки: по S84 микрофон там слушает, а строка без слова про голос. Для паузы это вне названия задачи (экраны до игры), но внутрь решения «голос в строке подсказок» не попадает; решать ведущему.
2. StatusTexts.cs:42-46 добавляет подсказку к любому непустому тексту на «Историях» и «Что потренировать», включая особое сообщение экрана, которое прежде заменяло подсказку (StatusTexts.cs:11-12). Реальные длинные сообщения на этих экранах не искал: не подтвердил.
3. Ветка :42-46 стоит раньше проверки bandFrame (:55): вне рамки на этих двух экранах теперь тоже две строки. Достижимо ли это состояние, не подтвердил.
4. Прежняя регрессия PreGameTutorialStepsRegression.cs:116 сверяется с подсказкой без голоса: это экран обучения (комментарий :114-115), по HintTextFor голоса там нет, после слияния не упадёт.
5. Отчёт исполнителя называет строки SettingsSwitchesScreenTests.Hints.cs :32-35 и :49; фактические изменения на :32, :34, :49, :57.
6. Теста на «подержите» нет, и правки нет: соответствует пункту 1, замечаний не имею.

Просмотрено: дифф 1fd1447c..HEAD целиком (13 файлов), StatusTexts.cs, LoginBlockUpdater.cs:44-158, LoginDuoStep.cs:150-190, GestureHints.cs (строки по поиску), PreGameTutorialStepsRegression.cs:108-118, specs/player/labels.md, gesture-menu.md, pre-game.md, voice-menu.md (поиск), бриф задачи, отчёт исполнителя. Вызовов инструментов: 14
