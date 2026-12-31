# Ревью T112a5-c (поверхности входа по потребителям), первый контур

Вердикт: блокирующего нет

Коммит 9f48eb83 копии t112a5c поверх базы 77a13321. Сборку и тесты не запускал, их делает критик партии; числа прогона взяты из отчёта исполнителя.

## Стоит поправить

1. Устаревшие комментарии в четырёх потребителях: классы принимают узкие поверхности, а шапки, сводки и комментарии блоков зовут поверхность ILoginHost. Всего 13 строк: tools/player/Features/LoginDuoAnswers.cs:5 («Тип получает ILoginHost целиком»), :46 («через ILoginHost, счёт мест», фрагмент), :67 («Общее состояние окна: читается и пишется через ILoginHost»); tools/player/Features/LoginEntryStep.cs:6 («Тип получает ILoginHost целиком»), :22, :48; tools/player/Features/LoginSoloStep.cs:7, :26, :51; tools/player/Features/LoginDuoStep.cs:7, :20, :40, :60 («Член окна, оставшийся в окне: доступен через ILoginHost»). Доказательство: grep "ILoginHost" по tools/player, кроме окна и самого интерфейса; в LoginReturn.cs таких строк нет. Только комментарии, на поведение не влияют.

2. Комментарий окна неточно описывает правило носителя. tools/player/MainWindow.Login.cs:44: «Тело члена одно: его несёт носитель (ILoginHost или единственная поверхность, пишущая член)». У шести членов писателей несколько, ни один из них не из тринадцати, а носитель один из писателей: RitualT и LeaderT несёт ILoginSoloStepHost (:65-66), пишут ещё LoginEntryStep.cs:55-56 и LoginDuoStep.cs:41-42; LastRitualState и RitualMatch несёт ILoginSoloStepHost (:64, :68), второй писатель LoginEntryStep.cs:50, :60; DuoSlotChoosing и DuoSlotCreating несёт ILoginDuoAnswersHost (:87-88), второй писатель LoginEntryStep.cs:70-71. Та же формулировка в отчёте исполнителя, строка 22.

3. Мёртвые методы EnterDuo в шести заглушках тестов: член снят, методы остались. tests/DanceLab.View.Tests/LoginFeatureTests.Helpers.cs:176-179 («public void EnterDuo() { Calls.Add("EnterDuo"); }»), LoginEntryStepTests.cs:233, LoginReturnTests.Helpers.cs:80, LoginDuoAnswersTests.cs:232, LoginDuoStepTests.cs:207, LoginSoloStepTests.cs:206 («public void EnterDuo() { }»). Вызовов нет: grep "Host\.EnterDuo\|host\.EnterDuo" по tests и tools/player даёт 0 строк. Задача c заглушки не трогает верно (бриф и строка задачи), но в T112a5-d входят пять файлов, LoginFeatureTests.Helpers.cs не меняется, и текст d говорит, что собственные поля заглушек остаются. Без прямого упоминания EnterDuo в брифе d методы переживут и её.

## Подтверждено (по вопросам 1-7)

1. Состав диффа: ровно 14 файлов, лишнего нет (git diff --numstat 77a13321 HEAD; всего 315 добавлений, 95 удалений).
   - knowledge/status/reports/T112a5-c.md +38 -0
   - tests/DanceLab.View.Tests/LoginFeatureTests.Reset.cs +2 -2
   - tools/player/Features/LoginDuoAnswers.cs, LoginDuoStep.cs, LoginEntryStep.cs, LoginReturn.cs, LoginSoloStep.cs: каждый +2 -2
   - tools/player/Login/ILoginDuoAnswersHost.cs +27 -0
   - tools/player/Login/ILoginDuoStepHost.cs +37 -0
   - tools/player/Login/ILoginEntryStepHost.cs +47 -0
   - tools/player/Login/ILoginHost.cs +16 -46
   - tools/player/Login/ILoginReturnHost.cs +19 -0
   - tools/player/Login/ILoginSoloStepHost.cs +36 -0
   - tools/player/MainWindow.Login.cs +83 -37

2. Состав поверхностей (П4): с фактами (вопрос 5 и строка «Писатели») расхождений нет: лишних и недостающих членов, лишних и недостающих установщиков, других типов нет (типы сверены с удалёнными строками старого ILoginHost.cs).
   - ILoginReturnHost.cs:16-17: 2 члена, Stage только чтение, Profiles с установщиком (LoginReturn.cs:48).
   - ILoginSoloStepHost.cs:16-34: 19 членов, 8 с установщиком (LastRitualState, RitualT, LeaderT, RitualFinished, RitualMatch, RitualMeasures, RitualFacingRad, RitualRootPos).
   - ILoginDuoAnswersHost.cs:17-25: 9 членов, 5 с установщиком (Duo, PlayersCount, RemeasureProfileId, DuoSlotChoosing, DuoSlotCreating).
   - ILoginEntryStepHost.cs:17-45: 29 членов, 13 с установщиком (Stage, LoginSlots, LastRitualState, RitualT, LeaderT, RitualFinished, RitualFrozen, RitualLastTickUtc, RitualMatch, RitualMeasures, DuoSlotChoosing, DuoSlotCreating, DuoConfirmDeclined).
   - ILoginDuoStepHost.cs:17-35: 19 членов, 2 с установщиком (RitualT, LeaderT).
   - ILoginHost.cs:19 наследует пять поверхностей, :21-33 объявляет ровно 13 членов LoginFeature, 7 с установщиком (Profiles, Duo, PlayersCount, RitualFinished, RitualMeasures, RemeasureProfileId, DuoDemoRightBodyId), их пишут LoginFeature.cs:102, 104-109.
   EnterDuo: в ILoginHost его нет (в диффе удалены «void EnterDuo();» и «void ILoginHost.EnterDuo() => EnterDuo();»). Обращений через хост в tools/player и tests нет. Оставшиеся совпадения grep относятся к другим членам с тем же именем: приватный метод окна MainWindow.Duo.cs:121, член ILoginFlowNode (MainWindow.Flow.Login.cs:32, 218), метод DuoEntryOps.cs:110, заглушки других интерфейсов (LoginDuoAnswerTests.cs:61, FlowPreGameActionsStubNode.Login.cs:15), строка сценария FlowPreGameActionsTests.Login.cs:46, комментарии LoginDuoStep.cs:134, 137, LoginFeature.cs:44, DuoLogin.cs:75, и шесть мёртвых методов заглушек (замечание 3).

3. Одинаковые имена: член объявлен в каждой поверхности, которая его читает (Session в Solo, Entry и DuoStep; Profiles в Return, Solo и DuoStep; Stage в Return и Entry, и так далее по спискам вопроса 2). В ILoginHost восемь одноимённых членов записаны с new, чтобы не было CS0108: ILoginHost.cs:22 «new PlayerSession? Session { get; }», :24 new ProfileStoreState Profiles, :25 new bool Duo, :26 new int PlayersCount, :27 new bool RitualFinished, :28 new BodyMeasures? RitualMeasures, :29 new string? RemeasureProfileId, :30 new int DuoDemoLeftId. Остальные пять (Opts, Track, DuoDemoRightBodyId, DuoHeaderText, FillDemoPlayer) больше нигде не объявлены, new нет. Предупреждения по отчёту исполнителя («Неверно или неточно», пункт 2): бриф объявлял ILoginHost без new, скрытие даёт CS0108, при TreatWarningsAsErrors это ошибка; итоговая сборка: ошибок 0, предупреждений 0.

4. П3: пять потребителей принимают свою поверхность, в каждом файле изменены ровно две строки, тип поля и тип параметра конструктора: LoginReturn.cs:19, 26 (ILoginReturnHost); LoginSoloStep.cs:30, 40 (ILoginSoloStepHost); LoginDuoAnswers.cs:49, 56 (ILoginDuoAnswersHost); LoginEntryStep.cs:26, 35 (ILoginEntryStepHost); LoginDuoStep.cs:24, 30 (ILoginDuoStepHost). Тела не менялись. LoginFeature.cs в диффе отсутствует, по-прежнему принимает ILoginHost (LoginFeature.cs:36, 57) и передаёт хост под-шагам.

5. П5: MainWindow.Login.cs:34 «internal sealed partial class MainWindow : Window, ILoginHost» вне диффа. Явных реализаций 91 (grep по имени поверхности с точкой): ILoginHost 13 (:46-58), ILoginReturnHost 2 (:59-60), ILoginSoloStepHost 19 (:61-79), ILoginDuoAnswersHost 9 (:80-88), ILoginEntryStepHost 29 (:89-117), ILoginDuoStepHost 19 (:118-136). Прежние тела всех 46 членов перенесены в носитель дословно (сверено с минус-строками диффа, то есть с версией 77a13321), остальные 45 реализаций переходят к носителю одной строкой приведением, например :59 «Stage ILoginReturnHost.Stage => ((ILoginEntryStepHost)this).Stage;». Цепочки пересылок конечны, циклов нет. Набор доступов совпадает с интерфейсами (например, у трёх поверхностей RemeasureProfileId только чтение, у ILoginDuoAnswersHost чтение и запись); сборка по отчёту с 0 ошибок. Строк с public среди добавленных нет (grep: 0). Носитель Stage стоит в ILoginEntryStepHost, а не в ILoginReturnHost из примера брифа исполнителя: у ILoginReturnHost.Stage нет установщика, исполнитель это объяснил (отчёт, «Неверно или неточно», пункт 1).

6. Тесты: правка только LoginFeatureTests.Reset.cs:53-54, «Assert.Null(typeof(ILoginSoloStepHost).GetMethod("NearestUserId"));» и «Assert.NotNull(typeof(ILoginSoloStepHost).GetProperty("PlayerId"));». Других файлов тестов в диффе нет. Шесть заглушек остались на ILoginHost: LoginEntryStepTests.cs:185, LoginFeatureTests.Helpers.cs:125, LoginDuoStepTests.cs:159, LoginSoloStepTests.cs:156, LoginReturnTests.Helpers.cs:32, LoginDuoAnswersTests.cs:184.

7. Отчёт исполнителя: тесты названы, View 2580 из 2580 (ожидалось 2580), Failed 0, Skipped 0. Таблица «поверхность, число членов, из них с установщиком» (строки 13-18 отчёта) совпадает с моим подсчётом по всем шести строкам. Размеры я измерил счётчиком tools/code_size/code_size.ts в копии: MainWindow.Login.cs 141, LoginEntryStep.cs 199, LoginFeature.cs 192, как в отчёте; файлов свыше 200 строк кода нет («over 200 code lines: 0»), за предел не вышел никто. Файлы интерфейсов меньше порога вывода счётчика, посчитаны по диффу вручную: ILoginHost.cs 24, ILoginReturnHost.cs 13, ILoginSoloStepHost.cs 30, ILoginDuoAnswersHost.cs 20, ILoginEntryStepHost.cs 40, ILoginDuoStepHost.cs 30, совпадает с отчётом. Расхождений нет.

## Заметки

1. Сборку решения отчёт не называет: прогон copy_test.sh с видом view, то есть сборка и тесты View. Окно и шесть заглушек, все реализаторы изменённых интерфейсов, собираются прогоном View; сборку решения получит критик партии (строка задачи: «сборка решения и тесты View в копии»).
2. Отрицательная проверка GetMethod("NearestUserId") == null теперь смотрит только на ILoginSoloStepHost: имя в другой поверхности или в ILoginHost тест не заметит. Так велит бриф и строка задачи, замечанием не считаю.
3. Комментарий над изменёнными строками (LoginFeatureTests.Reset.cs:51 «Поверхность фичи») теперь описывает поверхность шага соло, а не фичи.
4. В пяти новых файлах пять строк using скопированы из ILoginHost.cs; часть не нужна, например «using System;» в ILoginReturnHost.cs:4, где типов из System нет. Лишний using предупреждением сборки не является.
5. С new у ILoginHost 91 отдельный член (13 своих и 78 унаследованных). Явная реализация должна закрыть все 91, как окно; заглушки с публичными членами закрывают их одним свойством по имени.
6. MainWindow.Duo.cs:112 («фича входа через ILoginHost») остаётся верным: фича входа LoginFeature по-прежнему на ILoginHost.

Просмотрено: C:/work/dancelab/.pm/briefs/audit/review-t112a5-c.md; дифф 77a13321..HEAD копии C:/work/dancelab-wt/t112a5c по 14 файлам: tools/player/Login/ILoginHost.cs, ILoginReturnHost.cs, ILoginSoloStepHost.cs, ILoginDuoAnswersHost.cs, ILoginEntryStepHost.cs, ILoginDuoStepHost.cs; tools/player/MainWindow.Login.cs; tools/player/Features/LoginReturn.cs, LoginSoloStep.cs, LoginDuoAnswers.cs, LoginEntryStep.cs, LoginDuoStep.cs; tests/DanceLab.View.Tests/LoginFeatureTests.Reset.cs; knowledge/status/reports/T112a5-c.md (копия); а также knowledge/status/reports/facts-t112a5-login-host.md, specs/player/arch-critic-t109-change.md (строки 100-205), tools/code_size/code_size.ts (первые 70 строк). Вызовов инструментов: 17
