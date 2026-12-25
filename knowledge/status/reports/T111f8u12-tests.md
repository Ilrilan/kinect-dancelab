# T111f8u12: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026

## Ход работы

- План групп составлен; перенос выполнен сценарием .pm/split_T111f8u12.cjs по диапазонам строк.
- Сверка покрытия: каждая непустая строка исходника ровно в одном новом файле; вне файлов только строка объявления класса, открывающая скобка класса и закрывающие скобки (генерируются заново в каждом файле).

## Отчёт

### Сделано

Перенос выполнен сценарием .pm/split_T111f8u12.cjs по диапазонам строк: текст тестов слово в слово, usings и namespace прежние, каждая группа объявлена как public partial class исходного имени, исходные файлы удалены. Сверка покрытия: каждая непустая строка исходника ровно в одном новом файле; вне новых файлов только строка объявления класса (заменена на partial), открывающая скобка класса и закрывающие скобки (генерируются в каждом файле). Файлы проекта автоглобятся (csproj без явных Compile), правка csproj не нужна.

SettingsFeatureTests.cs (было 317 строк кода, 10 Fact):

| Новый файл | Строк кода | Fact/Theory |
| --- | --- | --- |
| SettingsFeatureTests.MethodToggles.cs | 123 | 4 |
| SettingsFeatureTests.ApplyTuning.cs | 80 | 3 |
| SettingsFeatureTests.FullScreen.cs | 35 | 1 |
| SettingsFeatureTests.Styles.cs | 66 | 2 |
| SettingsFeatureTests.Helpers.cs | 86 | 0 |

SettingsSwitchesScreenTests.cs (было 252, 6 Fact):

| Новый файл | Строк кода | Fact/Theory |
| --- | --- | --- |
| SettingsSwitchesScreenTests.Pages.cs | 88 | 2 |
| SettingsSwitchesScreenTests.Layout.cs | 125 | 2 |
| SettingsSwitchesScreenTests.Hints.cs | 49 | 1 |
| SettingsSwitchesScreenTests.Voice.cs | 32 | 1 |
| SettingsSwitchesScreenTests.Helpers.cs | 30 | 0 |

AttemptPlaybackTests.cs (было 268, 17 Fact):

| Новый файл | Строк кода | Fact/Theory |
| --- | --- | --- |
| AttemptPlaybackTests.PlayPause.cs | 57 | 3 |
| AttemptPlaybackTests.PauseMenu.cs | 37 | 2 |
| AttemptPlaybackTests.Finish.cs | 59 | 4 |
| AttemptPlaybackTests.Actions.cs | 110 | 8 |
| AttemptPlaybackTests.Helpers.cs | 57 | 0 |

Сумма Fact/Theory: до 33 (10 + 6 + 17), после 33 (4+3+1+2 + 2+2+1+1 + 3+2+4+8). Все новые файлы не больше 200 строк кода (максимум 125).

Группы: SFT: MethodToggles 146-270 (4), ApplyTuning 271-353 (3), FullScreen 354-375 (1), Styles 376-433 (2), Helpers 32-140 (0); SSS: Pages 77-160 (2), Layout 161-277 + помощники 58-76 и 162-180 (2), Hints 278-321 (1), Voice 322-340 (1), Helpers 29-45 (0); APT: PlayPause 42-55 и 87-125 (3), PauseMenu 56-86 (2), Finish 140-196 (4), Actions 126-139 и 197-308 (8), Helpers 23-41 и 309-340 (0).

Строка прогона: Passed! - Failed: 0, Passed: 1399, Skipped: 0, Total: 1399 - DanceLab.View.Tests.dll. Остальные: Core 1002/1004 (2 skipped), Capture 93/93, Voice 22/23 (1 skipped). Сборка: exit 0, ошибок 0, предупреждений 0.

### Неверно или неточно

В SettingsSwitchesScreenTests.Helpers.cs и AttemptPlaybackTests.Helpers.cs общие помощники оставлены членами partial-класса (private const, private static методы, вложенные private/internal классы RecordingOwner и StubClock), а не внутренними типами верхнего уровня, как буквально в брифе: превращение в верхнеуровневые типы меняет текст строк (отступы, модификаторы, вложенность) и нарушает требование слово в слово и список допустимых исключений сверки. Видимость всем новым файлам обеспечивает partial-класс. В SettingsFeatureTests.Helpers.cs заглушки верхнеуровневые internal, как в брифе (перенесены слово в слово).

### Пропущено

Нет.
