# T92 — скорость голосом, библиотека распознавания

статус: начато

- Дата: 2026-12-16, исполнитель: implementer (сабагент).
- Бриф: C:\Users\ilril\AppData\Local\Temp\pg_longdance\t92_brief.md
- Объём: VoicePhraseTable.cs (три новые команды скорости), VoiceTests.cs
  (таблица 28 фраз, проверки 28/32), пересборка data/voice-fixtures.
- Прогон: build → test → регрессия player_trial.

Ход 12:xx
- VoicePhraseTable.cs: в VoiceAction после ToTracks добавлены SpeedDown,
  SpeedUp, SpeedNormal с док-комментариями (S92); в словарь после «к трекам»
  добавлены «медленнее» («замедли», «в два раза медленнее»), «быстрее»
  («ускорь», «в два раза быстрее»), «обычная скорость» («обычный темп»,
  «нормальная скорость»); числа в док-комментариях класса и Variants
  поправлены на 28 и 32.
- VoiceTests.cs: таблица доведена до 28 фраз (три без жанра и номера),
  проверки 28 и 32, шесть новых пар вариантов, явные проверки «в два раза
  медленнее» → SpeedDown/Text «медленнее» и «обычный темп» →
  SpeedNormal/Text «обычная скорость»; прежние проверки не ослаблены.
- Дальше: dotnet build DanceLab.sln, затем пересборка фикстур, тесты,
  регрессия player_trial.

Ход 21:40
- Сборка DanceLab.sln: 0 ошибок, 0 предупреждений.
- Фикстуры: старые wav и manifest.json удалены, пересобраны voice_probe
  --tts: создано 28 файлов + манифест на 28 пар (новые medlennee.wav,
  bystree.wav, obychnaya_skorost.wav).
- dotnet test DanceLab.sln: всё прошло — View 56, Core 151, Capture 45,
  Voice 7 (0 не пройдено, 0 пропущено; тест фикстур выполнился: 28 из 28
  фраз распознаны).
- Дальше: регрессия player_trial pregame (окно, ожидание PASS 75 / FAIL 0).

Итог (21:45)
- Выполнено полностью, все проверки зелёные.
- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений.
- dotnet test DanceLab.sln: View 56, Core 151, Capture 45, Voice 7 — все
  прошли, 0 не пройдено, 0 пропущено; тест фикстур: 28 из 28 распознаны.
- Регрессия pregame (21:38:47 старт): ASSERT PASS 75, FAIL 0,
  RESULT: PASS (шаг голоса взял фикстуру «связка пять» из нового манифеста).
- Изменённые файлы: src/DanceLab.Voice/VoicePhraseTable.cs,
  tests/DanceLab.Voice.Tests/VoiceTests.cs; data/voice-fixtures/ пересобрана
  (28 wav + manifest.json, вне гита).
- Не подтвердил: ничего; отклонений от брифа нет. Git не коммитил (только
  status/diff для отчёта), файл статуса — новый в knowledge/status/reports/.

