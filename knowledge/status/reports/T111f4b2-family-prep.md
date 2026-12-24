# T111f4b2: подготовка к задачам семейств

Статус: готово.

Итог полной проверки (copy_check.sh f4b2 t111f4b2): сборка решения 0 ошибок,
0 предупреждений, build exit 0; Core 996 прошло, 0 упало (было 994, плюс 2);
Capture 93 (совпадает с ожиданием); Voice 22 прошло + 1 пропущено = 23 (совпадает);
View 1376 прошло, 0 упало (было 1373, плюс 3). Отказов 0.

Замечания:
- Бриф называет GestureTargetsTree.cs файлом в 157 строк, в копии он 205 строк
  (комментарий над VariantStates на строке 71 совпал); правки внесены по описанию,
  не по строкам.
- ShowScreen оставлен в исходном файле заглушки как общий член (объявлен в четырёх
  интерфейсах семей: Record, Login, Profiles, Scene); в части Misc он не входит.


Сделано:
- Ядро: StepCell и AddStepRow в PlayerFlow.PreGameSteps.cs; PreGameGuards.cs (пустой partial);
  факты (6) и (7) в PreGameStepRowsTests.cs. Прогон copy_test.sh core PreGameStep:
  сборка 0 ошибок, 13 тестов прошло, 0 упало.
- Заглушка узла: NodeStub объявлен partial, члены семей разнесены в 5 файлов
  FlowPreGameActionsStubNode.{Record,Login,Profiles,Scene,Misc}.cs; в исходном файле
  класс, список интерфейсов и общие члены (Calls, Note, ShowScreen); число членов 64 не менялось.
- Каталог состояний: GestureTargetsTree partial; VariantStates после шести дополнений
  перечисляет SceneVariants, MiscVariants, RecordVariants, ProfilesVariants, LoginVariants;
  5 новых файлов с yield break; комментарий над VariantStates: 34 исправлено на 37,
  дополнений пять на шесть.
- PreGameStepRowsCoverage.Check (stepReaders, CollectTargets, machine.Rows) и
  PreGameStepRowsCoverageTests (3 факта).

Дальше: прогоны view (PreGameStepRowsCoverage, FlowPreGameActions), потом полный copy_check.

Прогоны view (copy_test.sh): PreGameStepRowsCoverage: сборка 0 ошибок, 3 прошло, 0 упало;
FlowPreGameActions: сборка 0 ошибок, 10 прошло, 0 упало. Запущен полный copy_check
(f4b2 t111f4b2). Ограничения строк кода: PreGameStepRowsCoverage.cs 50 строк всего,
PreGameStepRowsCoverageTests.cs 108 строк всего, оба в лимитах (90 и 140).



