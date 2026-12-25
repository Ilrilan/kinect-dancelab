# T111f8sl1: tools/player_trial/Features/ViewsFeature.cs

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl1-viewsfeature (ветка sl1-viewsfeature).

## Перечень сущностей

Исходник: tools/player_trial/Features/ViewsFeature.cs, 575 строк кода. Внутри уже 5 типов
(IViewsView, IViewsPreGameView, IViewsHost, IViewsState, IViewsActions, ViewsFeature).

| Сущность | Обязанность | Члены (диапазоны строк) | Код, строк | Зависимости | Файл, тип |
|---|---|---|---|---|---|
| Коды камер | номер из кода, азимут, подпись, доступность | CameraYawStepDeg (523), CameraYawSign (531), YawRad (535-539), CameraNumber (705-710), AngleButtonLabel (424-434), AngleAvailable (546-582) | ~55 | UiMode, System (чистые функции) | Features/CameraCodes.cs, internal static class CameraCodes |
| Кольцо ракурсов | построение ряда кнопок c01..c09, подсветка | PopulateAngles (440-488), AddRingButton (493-511), StyleRingButton (515-519), currentCamera (177) | ~70 | IViewsHost, IViewsView, CameraRing, CameraCodes | Features/AngleRing.cs, internal sealed class AngleRing |
| Второй вид и число ракурсов | ведение носителя второго вида, подпись, источник, панель | viewCount (178), secondViewCamera (179), UpdateSecondView (241-302), UpdateSecondViewLabel (307-316), ApplySecondViewSource (326-388), SetViewCount (396-420) | ~160 | IViewsHost, IMediaActions, MediaQuirks, CameraCodes | Features/SecondViewController.cs, internal sealed class SecondViewController |
| Карточка и хранилище | положения «Ракурса» карточки, выборы, сохранение | CardViewCameras (684-700), UpdateCardViewCamera (717-730), PickCardView (736-740), SetViewsCount (748-753), PickSecondView (759-770), SaveAppearance (775-787), VoiceViewAngle (793-815) | ~75 | IViewsHost, IViewsPreGameView, SecondViewController, IRecordCardActions, AppearanceStore | Features/CardViewController.cs, internal sealed class CardViewController |
| Остаток: фича-поверхность | узкая поверхность для чужих фич, SwitchAngle, зум, пересыльщики | интерфейсы IViewsState (97-102), IViewsActions (107-123), SwitchAngle (589-675), OnZoomChanged (822-838), шимы и пересыльщики | целевой 80-200 | IViewsHost, IViewsView, вынесенные части | Features/ViewsFeature.cs, ViewsFeature |

Отдельными файлами (перенос без изменений, не новые типы): Features/IViewsView.cs,
Features/IViewsPreGameView.cs, Features/IViewsHost.cs (правило одного типа в файле).

Поверхность ViewsFeature не меняется: все internal/public имена, сигнатуры и конструктор
прежние, вынесенные члены остаются пересыльщиками (их зовут MainWindow.Views.cs,
RecordCardFeature, AttemptFeature, Regression и существующие тесты).

## Ход работы

- Прочитаны брифы, файл отчёта создан.
- Исходник прочитан (575 строк), сущности размечены, поверхность и callers проверены
  (MainWindow.Views.cs:43 конструктор, :59 MainWindow.YawRad -> ViewsFeature.YawRad;
  RecordCardFeature.cs:267-276; AttemptFeature.cs:99; тесты ViewsFeatureTests: 9 фактов).
- Число фактов в DanceLab.View.Tests до задачи: 1435 [Fact] + 14 [Theory].
- Вынесены: Features/CameraCodes.cs, Features/AngleRing.cs, Features/SecondViewController.cs,
  Features/CardViewController.cs; интерфейсы IViewsView.cs, IViewsPreGameView.cs, IViewsHost.cs
  перенесены в свои файлы без изменений; ViewsFeature.cs переписан (пересыльщики, SwitchAngle,
  OnZoomChanged). Тесты: CameraCodesTests (5 фактов), AngleRingTests (4), SecondViewControllerTests (5),
  CardViewControllerTests (6), заглушка ViewsPaneHost в AngleRingTests.cs.
- Запущена copy_check (сборка решения и все тесты).
- copy_check: сборка и все тесты зелёные (4 прогона, правки по ошибкам сборки и STA в тестах).

## Сделано

Сущности (4 новых типа, код перенесён слово в слово, поверхность ViewsFeature не изменилась:
имена, сигнатуры, конструктор прежние, вынесенные члены остались пересыльщиками):

- Features/CameraCodes.cs, internal static class CameraCodes: YawRad, CameraNumber,
  AngleButtonLabel, AngleAvailable (состояние окна передаётся параметрами). 64 строки.
- Features/AngleRing.cs, internal sealed class AngleRing: PopulateAngles, AddRingButton,
  StyleRingButton, владеет CurrentCamera; клик кнопки уходит делегатом в SwitchAngle. 101 строка.
- Features/SecondViewController.cs, internal sealed class SecondViewController: UpdateSecondView,
  UpdateSecondViewLabel, ApplySecondViewSource, SetViewCount; владеет viewCount и
  secondViewCamera. 183 строки.
- Features/CardViewController.cs, internal sealed class CardViewController: CardViewCameras,
  UpdateCardViewCamera, PickCardView, SetViewsCount, PickSecondView, SaveAppearance,
  VoiceViewAngle. 120 строк.
- Осталось в Features/ViewsFeature.cs (179 строк): интерфейсы IViewsState и IViewsActions
  (узкая поверхность), SwitchAngle, OnZoomChanged, пересыльщики и шимы. Интерфейсы IViewsView,
  IViewsPreGameView, IViewsHost перенесены в свои файлы без изменений: Features/IViewsView.cs (8),
  Features/IViewsPreGameView.cs (10), Features/IViewsHost.cs (46). Новых типов больше четырёх
  нет, интерфейсы только переехали (правило одного типа в файле).

Таблица размеров (строки кода):

| Файл | До | После |
|---|---|---|
| Features/ViewsFeature.cs | 575 | 179 |
| Features/CameraCodes.cs | нет | 64 |
| Features/AngleRing.cs | нет | 101 |
| Features/SecondViewController.cs | нет | 183 |
| Features/CardViewController.cs | нет | 120 |
| Features/IViewsView.cs | в исходнике | 8 |
| Features/IViewsPreGameView.cs | в исходнике | 10 |
| Features/IViewsHost.cs | в исходнике | 46 |

Новые тесты (tests/DanceLab.View.Tests/, xunit, окно не создаётся):

- CameraCodesTests.cs: 5 фактов (азимут и знак, номер из кода, подпись по оформлению,
  доступность без видео, доступность по файлам).
- AngleRingTests.cs: 4 факта (ряд без видео, ряд по файлам, имя без кода, перестроение ряда).
- SecondViewControllerTests.cs: 5 фактов (раскладка при том же числе, свойства состояния,
  ранний выход при одном ракурсе, подпись окна второго вида, режим сцены).
- CardViewControllerTests.cs: 6 фактов (девять положений без каталога, ряды до игры при чужом
  коде, выбор положения, сохранение в хранилище, голосовой выбор, второй ракурс вне 1..9).
- Заглушка ViewsPaneHost (настоящие лёгкие Grid/TextBlock/Canvas) в AngleRingTests.cs.

Числа тестов: DanceLab.View.Tests до 1511, после 1531 (рост ровно на 20 новых фактов).
Остальные проекты без изменений. Строки проверки (copy_check, сборка exit 0, тесты exit 0):

- Passed!  - Failed: 0, Passed: 1531, Skipped: 0, Total: 1531 - DanceLab.View.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 1038, Skipped: 2, Total: 1040 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)

## Неверно или неточно

- Четыре прогона copy_check вместо одного: по пути ловил и правил свои ошибки сборки
  (не хватало using System.Windows.Media в AngleRing.cs, using System.Linq в
  CardViewController.cs, шим currentVideoFile был без записи), несоответствие деконструкции
  кортежа в CardViewControllerTests и падение новых тестов на MTA-потоке xunit: WPF-элементы
  требуют STA, факты с ViewsPaneHost обёрнуты в StaRunner (существующий помощник проекта).
- Медиа-пути новых частей без проверки (как и раньше): ApplySecondViewSource с носителем,
  SetViewCount со сменой числа, ветка расхождения в UpdateSecondView, SwitchAngle с видео,
  OnZoomChanged, подсветка кнопок с настоящими кистями. Нужны MediaElement и окно, без окна
  не проверяются, прежняя convention та же.

## Пропущено

- Нет: все пункты брифа выполнены, размеры всех затронутых файлов до 200 строк кода
  (ViewsFeature.cs 179).
