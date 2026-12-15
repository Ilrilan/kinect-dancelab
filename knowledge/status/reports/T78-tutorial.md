# T78a: экран обучения жестам (T78a)

Статус: в работе
Файлы: tools/player_trial/PreGameChrome.cs, GhostCanvas.cs, MainWindow.cs, Program.cs
Источник кода: C:\Users\ilril\AppData\Local\Temp\t78a_code.txt (части 1-10 дословно)

- [x] A. PreGameChrome: экран обучения (части 1-7 внесены)
- [x] B. GhostCanvas: сдвиг головы (часть 8 внесена)
- [x] C. MainWindow: снимки шагов (часть 9 внесена)
- [x] D. Program.cs (часть 10 внесена)
- [x] E. сборка: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок
- [x] F. регрессии: pregame PASS/62 PASS/0 FAIL, ui PASS, media PASS
- [x] G. снимки: tutorial-point/dwell/nod/shake + library созданы (размеры в отчёте)
- [x] H. тесты Core: 145 пройдено, 0 не пройдено (всего 145)

Статус: завершена. Все части 1-10 из t78a_code.txt перенесены дословно; все проверки пройдены.

# T78b (поток обучения, голос, регрессия)

Статус: в работе
Файлы: tools/player_trial/TutorialSpeaker.cs (новый), PlayerTrial.csproj, MainWindow.cs, GestureOverlay.cs, PreGameChrome.cs, GhostCanvas.cs
Источник кода: C:\Users\ilril\AppData\Local\Temp\t78b_code.txt (части 1-14 дословно)

- [x] A. поля и подписки
- [x] B. TutorialSpeaker и csproj
- [x] C. ApplyProfiles
- [x] D. методы обучения
- [x] E. OnGestureShake и Activated
- [x] F. регрессия — после поправки ПМ («Демо» → «Гость» в блоке «выход из обучения», 2 строки):
  pregame RESULT: PASS, 73 ASSERT PASS (62+11), 0 FAIL. До поправки было InvalidOperationException
  на First(p => p.Name == "Демо") — в хранилище регрессии «Демо» нет (DemoProfiles.Build(withDemo: false)).
- [x] G. исправления 11-14
- [x] H. сборка (dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок)
- [ ] I. регрессии
- [x] I. регрессии: ui PASS, media PASS (pregame FAIL — см. F)
- [x] J. снимки (6 созданы, после пересборки с поправкой): tutorial-point 98474, tutorial-dwell 102558,
  tutorial-nod 98398, tutorial-shake 93738, gesture-point 122402, gesture-dwell 115290 байт
- [x] K. тесты (dotnet test DanceLab.sln): Core 145, View 56, Capture 45 — все пройдены, 0 не пройдено

Статус: завершена. Все части 1-14 из t78b_code.txt перенесены дословно; по ходу внесена поправка ПМ
(«Демо» → «Гость» в блоке «выход из обучения» части 10, 2 строки). Все проверки пройдены после неё.
