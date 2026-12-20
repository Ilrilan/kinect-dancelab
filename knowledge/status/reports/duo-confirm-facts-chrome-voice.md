# Факты кода: экран входа, аргументы запуска, голос

Метка времени: 10:48 (date -d '2 hours ago')


## Подтверждено

### 1. Экран входа (PreGameChrome.cs)

Экран: поле `loginScreen` (Grid, Collapsed) — PreGameChrome.cs:526. Сетка входа: 6 строк (2283-2288), 3 колонки (2289-2291). Экран кладётся поверх всей сетки (строки 0-4, шапки нет): 2596-2599.

Одиночный вход:
- сцена с призраком-руководителем: `loginLeaderScene` (734) и `loginUserScene` (736); панели `loginLeaderPanel` = MakeLoginScenePanel("Эталон", ...) :2319, `loginUserPanel` = MakeLoginScenePanel("Вы", ...) :2320; панели в колонках 0 и 2 (:2321-2326); текст «Встаньте перед сенсором» `loginStandText` :773, 3079.
- заголовок: `loginHeading` :739, создаётся :2405-2407.
- подсказка: `loginNote` :742, создаётся :2408-2413 (тексты ставит UpdateLoginState: 3456-3486).
- строка состояния счёта: `loginDigit` :745 + подпись `loginDigitCaption` :748 (ставятся в UpdateLoginState :3489-3493 и UpdateLoginDuo :3306-3310).
- блок состояния: локальный `var loginState = new StackPanel` :2404 (заголовок, подсказка, цифра, полоса, кнопки, duo-панель внутри).
- полоса прогресса человека: `loginProgress` :751 (Border 320x8, :2429-2445).
- ряд кнопок одиночного входа: `loginButtons` (StackPanel Horizontal) :754, :2447-2448.

Вдвоём (блок `loginDuoPanel` :785, Collapsed, дети :2466-2473):
- строки мест: `duoLeftLine` :787, `duoRightLine` :789 (TextBlock 18; текст приходит снаружи через SetRitualDuo — :3239-3240, :3314-3315; литерала «Слева:» в PreGameChrome нет — текст строит окно; док-строки «Слева: …»/«Справа: …» :1971, :1974).
- ряды строк: `duoLeftRow` :802, `duoRightRow` :804 (строка + «Войти одному», BuildDuoSideRow :3339-3348).
- кнопки «Войти одному»: `duoLeftSoloButton` :797 / `duoRightSoloButton` :799, создаются :2455-2458 (GameStyle.MakeSecondaryButton("Войти одному", 150)), клики → события DuoSoloRequested :1067.
- кнопка «Играть вдвоём»: `duoPlayButton` :795, создана :2459-2461 (MakePrimaryButton("Играть вдвоём", 240)), клик → DuoPlayRequested :1064.
- кнопки результата мест: «Это я», «Выбрать профиль», «Новый профиль» в RebuildDuoExtraRow :3353-3369 (:3361-3362 Confirm; :3366-3367 Choose), метод MakeDuoSlotButton :3372-3380; панель `duoLeftExtra` :807, `duoRightExtra` :809.
- одиночные кнопки «Это я» :3527/:3532/:3550, «Выбрать профиль» :3533/:3539/:3553/:3557, «Новый профиль» :3534/:3538 (RebuildLoginButtons :3507-3571), кнопка «Войти вдвоём» :3564.
- сцена входа вдвоём: `loginDuoSceneFrame` :759 (:2386-2402, колонки 0-2, ряд 1, RowSpan 5), силуэты `loginDuoLeft` :779 / `loginDuoCenter` :781 / `loginDuoRight` :783; сцена SetRitualSceneDuo :3217-3228.
- события-состояния: SetRitualDuo :3233-3250, SetDuoJoinOffer :3254-3266; enum DuoSlotButtons :813; флаги duoLoginOn :825, duoPlayVisible :844, duoHeading :827, duoNote :829.

### 2. Переключение одиночный/вдвоём

Метод `SetLoginDuo(bool on)` — :3181-3213. Показывает `loginDuoSceneFrame`, прячет `loginLeaderPanel` и `loginUserPanel`; цитата 3189-3191: `loginDuoSceneFrame.Visibility = on ? Visibility.Visible : Visibility.Collapsed; loginLeaderPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible; loginUserPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;`. Включение: UpdateLoginDuo (:3194-3197); выключение: сброс duo-текстов и флагов (:3202-3208) и UpdateLoginState (:3209-3212). Развилка UpdateLogin :3287-3297 (duoLoginOn ? UpdateLoginDuo : UpdateLoginState).

### 3. Кнопки и жест

- Прикрепление действия: `AddLoginButton(Button button, Action onClick)` :3574-3578 (Click-обработчик; «Кнопка в ряд кнопок входа с промежутком 12»). Для duo: `MakeDuoSlotButton(string text, double width, bool primary, Action onClick)` :3372-3380 (`button.Click += (s, e) => onClick();`). Фабрика вида цели: `MakeTargetButton(string text)` :5724-5735.
- Кнопки входа НЕ в слотах StripMath: loginScreen — своя Grid-сетка (6 строк, 3 колонки, :2283-2291); блок loginState в колонке 1, ряд 2, RowSpan 4 (:2474-2476). Кнопки — в горизонтальных StackPanel внутри блока. StripMath.Row(5)/Slots на экране входа не используется (все вхождения StripMath — другие экраны: полоса bandPanel :175-177, :1881-1911, обучение :3718/:3731, карточки :6411+).
- Жестовый доступ на входе: `GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root` :1562 — на экране входа корень жеста-курсора отключён. Ответ головой: `HeadAnswer` (Yes/No) :1567, `HasHeadAnswer` :1570; ставится в RebuildLoginButtons: кивок «Это я» :3526/:3531, кивок/покачивание :3531, :3549 (S121).
- Кнопки входа вдвоём наружу отдают публичные свойства: `LoginDuoPlayButton` :1978, `LoginDuoLeftSoloButton` :1981, `LoginDuoSideButton(int side, string text)` :2000-2003 (поиск кнопки по тексту в duoLeftRow/duoRightRow/duoLeftExtra/duoRightExtra), `LoginDuoSceneFrameBounds` :2022, `LoginDuoMode` :1984, `LoginDuoLeftLine` :1972, `LoginDuoRightLine` :1975. Кто их потребляет (окно/жест) — не подтвердил (MainWindow не читал).

### 4. Метод показать/спрятать одну кнопку входа

Отдельного метода вида SetLoginDuoButtonVisible НЕТ. Видимость кнопки «Играть вдвоём» управляется флагом `duoPlayVisible` :844: задаётся параметром `playVisible` в SetRitualDuo :3245, применяется в UpdateLoginDuo :3334 (`duoPlayButton.Visibility = duoPlayVisible ? Visibility.Visible : Visibility.Collapsed`). «Войти одному» — по enum: :3326-3331 (DuoSlotButtons.Solo). Публичный геттер LoginDuoPlayButton :1978.

### 5. Program.cs: --players и состояния входа

- `--players` :665-671: `int.TryParse(Opt("--players"), ...) && players >= 1 && players <= 2` → o.Players; значение по умолчанию 1, свойство `Players` :445-447: «2 включает игру вдвоём с демонстрационными профилями без сенсора и без входа; 1 или без аргумента — как сегодня». Неверное значение — игнор (не ошибка).
- Состояния входа в Options.PreGameShotStates :403-420: `login`, `login-count`, `login-known`, `login-new`, `login-timeout`, `login-timeout-new` :405; `login-suggest` :406 («вопрос „Это вы?“ после ритуала, S121»); `login-remeasure` :407; `login-duo`, `login-duo-result` :416. Другие duo-состояния (не login*): `record-duo` :416, `game-duo`, `game-duo-lost` :417. Других login*-состояний нет. Валидация --game-state :649-663 (неизвестное — ParseError, код 2).

### 6. Голос

- Приём команд: `VoiceController` (tools/player_trial/VoiceController.cs:34) над `VoiceListener` из проекта DanceLab.Voice (:6 using DanceLab.Voice; listener :44). Событие `Command` :61 («Фраза из словаря: маршрутизация по экранам делает окно»), `Heard` :64, `StatusChanged` :66; события слушателя переводятся в поток окна через dispatcher (:216-229). Модель: data/models/vosk-model-ru-0.42 (:37). Устройство — микрофонный массив сенсора (:231-250).
- Слушает не везде: `SetAllowed` :101-111, комментарий «Экран входит в список S84 (меню или пауза): там слушает, иначе остановлен»; статус Disabled :13-14. На экране входа слушает/маршрутизирует ли окно команды — не подтвердил (MainWindow не читал).
- Список команд (имена и русские фразы): не подтвердил (вне бюджета) — словарь в src/DanceLab.Voice/VoicePhraseTable.cs (файл найден, не читал: вне списка чтения). Из имён тестов: всего фраз 57 (тест PhraseTable_CountIs57).
- Метод окна, принимающий команды: не подтвердил (вне бюджета) — подписчик Command в MainWindow.
- Тесты: tests/DanceLab.Voice.Tests/VoiceTests.cs — PhraseTable_EachPhraseMapsToItsAction :87, PhraseTable_CountIs57 :104, PhraseTable_YesNoPhrasesGiveTheirActions :111, PhraseTable_PagePhrasesGiveTheirActions :155, PhraseTable_ViewsCountPhrasesGiveTheirActions :203, PhraseTable_CaseAndSpacesDoNotMatter :224, PhraseTable_VariantsMapToTheirCommand :246, PhraseTable_UnknownTextGivesNull :312, ModelPresent_ReportsModelDirectory :320, Fixtures_RecognizedAsTheirPhrases :335 (SkippableFact, прогон wav-фикстур через слушатель).
- Фикстуры (только путь): C:/work/dancelab/data/voice-fixtures (wav: da.wav, gotovo.wav, dva_rakursa.wav, bazovye.wav, ... — имена файло
в, содержимое не читал).
- Регрессия: VoiceController.FeedFixture(byte[] pcm16kMono, int length) :117-134 — звуковой файл подаётся в слушатель без микрофона; ключ --regress голоса в Program.cs нет (допустимы media|ui|pregame|music|catalog|duo|capture, :764-783); снимок-состояние `voice-heard` есть в PreGameShotStates :416, скриншот data/preview/pre-game/voice-heard.png существует (путь, не читал).

### 7. specs/player/trial-voice*.md

Один файл: specs/player/trial-voice-menu.md, строка 1: «# Player: проба голосовых команд в меню и на паузе (voice menu)», строка 2: «> Status: realisation».

## Неверно или неточно

1. «Кнопки входа лежат в ряду и слоте StripMath.Row/Slots» — неточно: на экране входа StripMath не используется; кнопки — в горизонтальных StackPanel (loginButtons :2447, duo-ряды :2464-2471) внутри loginState (Grid loginScreen: колонка 1, ряды 2-5 из 6). Слоты StripMath.Row(5)/Slots — на других экранах (полоса кнопок bandPanel :175-177/:1881-1911, обучение :3718/:3731, карточки :6411+).
2. «Подсказка "пусть останется один"» — в PreGameChrome.cs такой строки нет (поиск «останется»/«осталось» — 0 совпадений). Если она существует — в MainWindow.cs (не читал, вне бюджета). Подсказки входа, которые есть: «Встаньте перед сенсором» :3079, «Встаньте перед сенсором и повторяйте за призраком» :3448, «Кивните: это я. Покачайте головой: другой профиль» :3477 (полный набор 3456-3486).
3. «Метод прикрепления действия жеста к кнопке» — в PreGameChrome кнопкам прикрепляется только Click (AddLoginButton :3574, MakeDuoSlotButton :3372); жест-курсор на входе отключён (GestureRoot → null :1562), вход через жест — HeadAnswer (кивок/покачивание :1567, :3526-3531) и публичные свойства кнопок для окна (LoginDuoPlayButton :1978, LoginDuoSideButton :2000). Кто их потребляет — вне бюджета (MainWindow/GestureController не читал).

## Пропущено

- Список голосовых команд с русскими фразами (src/DanceLab.Voice/VoicePhraseTable.cs) и метод MainWindow, принимающий Command, — вне списка чтения; не подтвердил.
- Каким именно жестом нажимаются «Играть вдвоём»/«Войти одному» (потребители LoginDuoPlayButton/LoginDuoSideButton) — MainWindow.cs не читал по брифу.
- TutorialSpeaker.cs (в имени нет Voice/Speech — не входил в список чтения); содержимое data/voice-fixtures не читал (только имена wav); specs/player/trial-voice-menu.md прочитан до строки 2 по брифу.
