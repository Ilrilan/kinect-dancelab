# T111f8ai / T111f8aj — L1: вынос интерфейсов (Login, SceneSetup)

Статус: выполнено
Исполнитель: implementer, 2026-12-22
Копия: C:\work\dancelab-wt\ls13, ветка ls13, HEAD a5abec0
Задание: .pm/task.md (две последовательные части); спека specs/player/trial-architecture.md,
задача T111f8, третья волна; разбор knowledge/status/reports/arch-facts-login-scene-setup-split.md,
разделы 4 и 5. Образец оформления: tools/player_trial/Attempt/IPlaybackOwner.cs.

## Сделано

Часть 1 (T111f8aj, шаг С-1) — SceneSetupFeature.cs -> tools/player_trial/SceneSetup/:
- SceneSetup/SceneSetupStage.cs — enum SceneSetupStage (исходник 28-43) с XML-комментариями;
- SceneSetup/SceneSetupPlace.cs — enum SceneSetupPlace (48-55);
- SceneSetup/ISceneSetupView.cs (61-110) — using DanceLab.Core.Flow, DanceLab.Core.Scene;
- SceneSetup/ISceneSetupHost.cs (117-163) — using System.Collections.Generic, System.Windows.Controls,
  DanceLab.Core.Flow, DanceLab.Core.Reconstruction, DanceLab.Core.Scene;
- SceneSetup/ISceneSetupActions.cs (168-177) — без using.
Во всех: заголовочный комментарий (T111f8aj, шаг С-1, ссылка на спеку, «перенесено слово в слово»),
namespace PlayerTrial, типы и комментарии слово в слово, прежние отступы и модификаторы (internal).
Из фичи Features/SceneSetupFeature.cs удалены строки 24-177 (объявления с комментариями);
заголовок файла, директивы using, оставшиеся члены и их порядок не менялись (структурная сверка
скриптом — см. Прогнал). В новых файлах добавлены только недостающие для сборки using (выше).

Часть 2 (T111f8ai, шаг Л-1) — LoginFeature.cs -> tools/player_trial/Login/ (файлы с такими именами
там отсутствовали — проверено перед созданием: DuoLogin.cs, DuoLoginText.cs, LoginRitual.cs):
- Login/ILoginView.cs (41-63) — using DanceLab.Core.Canonical, DanceLab.Core.Flow,
  DanceLab.Core.Profiles и alias `using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;`
  (в тексте интерфейса используется короткое имя DuoSlotButtons; FrameworkElement в тексте полностью
  квалифицирован, using System.Windows ему не нужен);
- Login/ILoginHost.cs (68-117) — using System, DanceLab.Core.Canonical, DanceLab.Core.Flow,
  DanceLab.Core.Play, DanceLab.Core.Profiles (DockPanel и Vec3 в тексте членов полностью
  квалифицированы; Options, PlayerSession, UiMode — namespace PlayerTrial);
- Login/ILoginActions.cs (122-135) — using DanceLab.Core.Profiles.
Из фичи Features/LoginFeature.cs удалены строки 39-135; заголовок файла и все члены класса не менялись.

Мёртвые using во фиче входа (скрипт .pm/verify_move.cjs; поиск по оставшемуся файлу: имена типов
каждого пространства, слово целиком, плюс полное «Имя.Пространства.» перед директивами using):
- сняты (0 употреблений), 10 директив: System.IO, System.Text.RegularExpressions, System.Text.Json,
  System.Threading.Tasks, System.Windows.Documents, System.Windows.Input, System.Windows.Media,
  System.Windows.Media.Imaging, System.Windows.Media.Media3D, DanceLab.Voice;
- кандидаты-совпадения разобраны как ложные: «step.Match» (:394) — свойство RitualState из
  DanceLab.Core.Profiles, а не Regex.Match; «List<BodySpot>» (:432, :628, :720, :729) —
  System.Collections.Generic, а не System.Windows.Documents.List; «journal?.Input(...)» (:569) —
  метод журнала, а не тип System.Windows.Input;
- «using System.Threading;» — такой директивы в файле нет вовсе (есть только System.Threading.Tasks,
  снята); типы System.Threading проверены отдельно — 0 употреблений, снимать нечего;
- не тронуты (не входят в одиннадцать): System, System.Collections.Generic, System.Globalization,
  System.Linq, System.Windows, System.Windows.Controls, System.Windows.Threading, DanceLab.*.

## Прогнал

- dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll —
  сборка успешно завершена, ошибок 0, предупреждений 0.
- dotnet test tests/DanceLab.View.Tests -p:NuitrackNet=... — не пройдено 0, пройдено 765, пропущено 0,
  всего 765 (до задачи: 765).
- dotnet test tests/DanceLab.Core.Tests -p:NuitrackNet=... — не пройдено 0, пройдено 588, пропущено 2,
  всего 590 (до задачи: 590; пропущены OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay и
  OwnerRecording_PointingRay_SolverConverges — SKIP-фикстуры под хозяйские записи, не сбои).
- Сверка переноса скриптом .pm/verify_move.cjs (снапшоты исходников в .pm/snap/):
  - слово в слово: SceneSetup — снято 124 непустых строк, найдено в новых файлах 124, не найдено 0;
    Login — снято 92, найдено 92, не найдено 0;
  - обратная сверка (тело новых файлов от «namespace PlayerTrial» до конца присутствует в исходнике):
    SceneSetup 135 из 139, Login 99 из 101 — всё расхождение это строка «namespace PlayerTrial»
    (в каждом новом файле своя, в исходнике одна; артефакт мультимножества, не пропуск);
  - структурная сверка: LoginFeature.cs = исходник минус 39-135 и минус десять using-строк
    (11, 13, 14, 15, 18, 19, 20, 21, 22, 34) — построчно совпадает; SceneSetupFeature.cs =
    исходник минус 24-177 — построчно совпадает;
  - строки: SceneSetupFeature.cs 1006 -> 853 (wc; код-строки по правилу «непустые, кроме чисто
    комментных, using и namespace считаются»: 705 -> 624); LoginFeature.cs 917 -> 811
    (код-строки: 721 -> 631). Новые файлы, строк (wc) / код-строк: SceneSetupStage.cs 27/13,
    SceneSetupPlace.cs 18/9, ISceneSetupView.cs 64/24, ISceneSetupHost.cs 65/49,
    ISceneSetupActions.cs 20/8, ILoginView.cs 37/30, ILoginHost.cs 66/58, ILoginActions.cs 26/11;
  - все новые и изменённые файлы (8 новых, 2 фичи, этот отчёт): CRLF, UTF-8 без BOM, перевод строки
    в конце — нормированы и перепроверены скриптом.

## Не подтвердил / проблемы

1. Ожидания брифа «705 → около 627» и «721 → около 641» — это код-строки из разбора (счётчик
   scan.cjs, правило счёта в брифе не раскрыто), а не строки файлов: сырые размеры на этом HEAD
   1006 и 917. Мои код-строки 705 -> 624 и 721 -> 631 близки, но точно не совпадают — правило
   счёта моё (using и namespace считаются кодом, чисто комментные — нет). Содержательная сверка
   (слово в слово и структурная) — точная, см. Прогнал.
2. «using System.Threading;» из списка одиннадцати в файле отсутствует — проверить снятие нечего;
   типы пространства проверены: 0 употреблений. Остальные десять сняты.
3. Живые прогоны (pregame/duo/ui с окном) не выполнялись — запрещены брифом; поведение не менялось,
   перенос объявлений подтверждён сборкой, тестами и построчными сверками.
