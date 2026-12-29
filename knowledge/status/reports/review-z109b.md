# Ревью T109ze-b (первый контур): вторая сцена в парной игре

Объект: дифф 0ad8f0dc..83b7ae20. Коммит задачи 83b7ae20 (в основной папке тот же коммит e09a49c2, деревья различаются только одним файлом чужого коммита 0aad29a1). Сборку, тесты, регрессии и окно игры не запускал. Номера строк нового файла SecondSceneDuoTests.cs посчитаны по диффу, возможен сдвиг в одну-две строки.

Блокирует

1. Ничего не найдено: расхождений с S6 и пунктами 1-6 брифа, которые давали бы неверное поведение, не нашёл.

Стоит поправить

1. Пропущено место, где secondGhost получает видимость вне контроллера: tools/player/Features/CarrierEvents.cs:206 `host.secondGhost.Visibility = Visibility.Visible;` (Media2Failed, S133). Слои в этой точке не трогаются, правило брифа 2 (всё, что получает secondGhost, получают и слои) здесь не выполнено. Видимого дефекта не нашёл: при двух ракурсах контроллер уже показал все три холста (tools/player/Features/SecondViewController.cs:191-193) до открытия media2. Расхождение возможно, только если отказ media2 придёт после того, как контроллер свернул вторую сцену (SecondViewController.cs:181): тогда secondGhost станет видимым, два слоя останутся свёрнутыми, и тик (tools/player/MainWindow.Startup.cs:110) станет кормить только secondGhost. Поправка в две строки через host.secondUserLeft и host.secondUserRight либо общий помощник на мосту (tools/player/Features/RecordCardHostBridge.cs:63-65).

2. Факт одиночной игры проверяет пустое. tests/DanceLab.View.Tests/SecondSceneDuoTests.cs около :115-116: `var secondUserLeft = new GhostCanvas();` и `var secondUserRight = new GhostCanvas();` дальше никуда не передаются, в chrome уходит только `chrome.AttachSecondScene(second);` (около :119). Поэтому четыре проверки Assert.Null для слоёв (около :126-129) не могут упасть ни при какой реализации SetGhostUser. Содержательна в факте только старая проверка `Assert.Same(f, second.UserAnchor);` (около :124). Содержательная замена: настоящее окно, как в факте раскладки (`new MainWindow(new Options())`, около :30), одиночный тик, затем у window.secondUserLeft якорь игрока пуст; либо DuoZoneRenderer с duoAttemptOn равным false.

3. Очистка покрыта одним путём из трёх. Факт DuoOff_ClearsZones_AndUserLayers (около :80-103) идёт через ранний выход рендерера (tools/player/Features/DuoZoneRenderer.cs:68-77). Без теста остались ветка «кадра игрока нет» DuoZoneRenderer.cs:144-145 `zoneGhost.SetUser(null, null);` и следующей строкой `secondUser.SetUser(null, null);` (один игрок пропал, второй на месте) и делегаты окна tools/player/MainWindow.Duo.cs:82-91, которых зовёт tools/player/DuoLayoutView.cs:138-139. Оба места по коду верные.

Заметки

1. Подтверждено по коду. Создание слоёв с нужными флагами (tools/player/MainWindow.cs:120-121, `ReferenceOpacity = 0`, `UserAtReferenceRoot = true`). Строка 1 общей сетки поверх secondGhost без своей высоты (tools/player/Startup/WindowViewParts.cs:50-53, добавлены после :47; строки Auto :42-43, высоту строке задаёт SecondViewController.cs:102 `secondGhost.Height = layout.PartHeight;`). Угол и видимость (SecondViewController.cs:182-183, 189-193). Длины костей и сдвиг пола списком (tools/player/Features/RecordCardLoader.cs:91-108, помощник SecondSceneCanvases()). Эталон и параметры сцены на тике (MainWindow.Startup.cs:110-114, помощник UpdateSecondSceneView). Кормление теми же аргументами (DuoZoneRenderer.cs:138-139, левая зона в :88, правая в :89). Очистка на всех трёх найденных поиском местах (DuoZoneRenderer.cs:72-73 и :145, MainWindow.Duo.cs:85 и :90). В одиночной игре SetGhostUser кормит только два холста (tools/player/GameChrome.Attempt.cs:195-196, файл не менялся). IAttemptView не менялся.

2. Новые члены интерфейсов: IViewsHost.cs:37-38 (единственный потребитель SecondViewController.cs:57-58) и IRecordCardHost.cs:80-81 (потребитель RecordCardHostBridge.cs:64-65, дальше RecordCardLoader). Мёртвых членов нет. По букве брифа не нарушение: бриф 1 велит вернуть слои тем же способом, что secondGhost, а тот идёт именно через эти члены; правило «остановись и опиши» брифа 3 касается места кормления, там обошлись параметрами конструктора (MainWindow.Duo.cs:101). Цена роста: правки заглушек в 5 классах и 5 файлах (AngleRingTests.cs:136-137, ViewsFeatureTests.Helpers.cs:115-116, RecordCardFeatureTests.Helpers.cs:72-73 и :124-125, RecordCardStartTests.Fakes.cs:60-61 и :113-114, RecordCardSpeedTests.Fakes.cs:153-154) плюс вызов конструктора в DuoZoneRendererTests.cs:42. Путь без роста интерфейсов есть: свойство или параметр конструктора у SecondViewController и у загрузчика, которое заполняет окно. Он снял бы все пять правок заглушек, но добавил бы проверки на null у потребителей в тестах без окна. Решение за ведущим.

3. Бриф 2 («не копируй строки по три раза») выполнен в RecordCardLoader и MainWindow.Startup, а в SecondViewController.cs:182-183 и :189-193 шесть одиночных строк на три холста. Файл 190 строк кода из 200, помощник туда просится с трудом.

4. «Те же отклонения» тестом не доказать: GhostCanvas не отдаёт отклонение наружу (public поверхность GhostCanvas.cs:40-86 и :160). В факте кормления LastComparison задан (около :64), но читаются только якорь и габарит игрока. Равенство подтверждено чтением DuoZoneRenderer.cs:138-139: в оба вызова идут одни переменные frame и deviation.

5. Факт раскладки не проверяет порядок наложения (слои поверх secondGhost). В коде верно, слои добавлены в коллекцию после secondGhost.

6. MainWindow.Startup.cs:144 `new[] { secondGhost, secondUserLeft, secondUserRight }` создаётся на каждом тике, можно полем readonly. Мелочь.

7. ViewsFeatureTests.Helpers.cs:115-116 заглушка возвращает null для новых членов. Путь ApplySecondViewSource с двумя ракурсами через неё дал бы ошибку ссылки на null. По отчёту исполнителя все тесты прошли, значит путь через неё не идёт; сам не проверял.

8. Комментарии теста ссылаются на S7 (SecondSceneDuoTests.cs:1 и около :105). Существование S7 в спеке не подтвердил; по строке 59 раздела Contract случай одиночной игры описан внутри пункта парной игры.

9. Диапазон содержит два коммита: 0aad29a1 (docs, knowledge/status/reports/facts-ui-media-flake.md) и коммит задачи. 24-й файл чужой, изменений вне брифа в коммите задачи нет.

10. Ограничения: все изменённые файлы не длиннее 200 строк кода (максимум SecondViewController.cs 190 и RecordCardStartTests.Fakes.cs 190; GameScreenShots.cs 178, выносить состояние не требовалось). GhostCanvas.cs и SecondViewControllerTests.cs (199 строк) в диффе отсутствуют.

11. Регрессии: по три проверки на каждый файл, внутри блока двух ракурсов (tools/player/Regression/DuoPlayStartRegression.cs:183-197 в блоке :133, tools/player/Regression/DuoNoVideoRegression.cs:93-107 в блоке :75): видимость, угол с допуском 1e-9, непустые якорь и габарит у обоих слоёв. Снимок: случай two-views-duo (tools/player/Shots/GameScreenShots.cs:72-74) и метод, ставящий ракурс c09 и пересчитывающий источник второго вида (около :160-163). Состояние уже было заведено в лестнице старта (tools/player/Startup/StartupRecordShots.cs:87 и :95, tools/player/Startup/StartupPlan.cs:48, tools/player/ShotStates.cs:31).

12. Не подтвердил: сборку и тесты View (2537 из 2537 только по отчёту исполнителя); прогон регрессий duo и снимок (их ведёт ведущий); доходит ли набор duo до блоков двух ракурсов и где нажимается R до них (по соседней проверке счёта зон после блока попытка в этой точке идёт); содержание лестницы StartupRecordShots.cs:87-116; наложение слоёв и выравнивание игроков по корню эталона на глаз (S6).

Просмотрено: дифф целиком (24 файла), бриф T109ze-b.md, строки спеки 26, 54, 59, 65, 66, 75, факты facts-t109ze-duo-channel.md, отчёт T109ze-b.md, DuoZoneRenderer.cs целиком, фрагменты CarrierEvents.cs, DuoLayoutView.cs, SecondViewController.cs, GameScreenShots.cs и обеих регрессий, поиск мест вызова secondGhost и зон по tools/player и tests, счётчики строк 23 файлов, вызовов инструментов: 10.
