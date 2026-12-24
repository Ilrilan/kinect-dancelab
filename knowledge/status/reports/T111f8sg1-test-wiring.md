# T111f8sg1: помощники тестов клиента советчика переехать в тесты

Дата: 24.12.2026

## Сделано

1. tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj добавлены точные строки:
   в существующий ItemGroup с проектными ссылками:
   `<ProjectReference Include="..\..\tools\sensor_view\SensorView.csproj" />` и
   `<ProjectReference Include="..\..\tools\voice_probe\VoiceProbe.csproj" />`
   (по образцу ссылки на tools\player_trial\PlayerTrial.csproj, с комментарием T111f8sg1);
   отдельным ItemGroup строка `<Reference Include="System.Net.Http" />`
   (как в tools/player_trial/PlayerTrial.csproj).
2. Перенесены без изменения содержимого и без смены пространства имён PlayerTrial:
   tools/player_trial/AdvisorHttpStubHandler.cs и tools/player_trial/AdvisorHttpTestFactory.cs
   созданы в tests/DanceLab.View.Tests/, старые файлы в tools/player_trial/ удалены.
3. Созданы tools/sensor_view/InternalsVisibleTo.cs и tools/voice_probe/InternalsVisibleTo.cs
   по образцу tools/player_trial/InternalsVisibleTo.cs, имя сборки тестов DanceLab.View.Tests.
   Проверено grep: до правки атрибута InternalsVisibleTo в этих двух проектах не было,
   поэтому новые файлы созданы в обоих.

Проверка: bash /c/work/dancelab/.pm/copy_check.sh s38-testwiring sg1.
Сборка: build exit 0, 0 Warning(s), 0 Error(s).
Тесты: Core 924 всего (922 прошло, 2 пропущено), Capture 93, Voice 23 (22 прошло, 1 пропущено),
View 1133, отказов 0. Совпадает с ожидаемым результатом брифа.

## Неверно или неточно

В комментариях перенесённых файлов остались устаревшие по сути фразы: что в тестовом
проекте нет ссылки System.Net.Http и что csproj тестов менять запрещено. Бриф требует
переносить содержимое без изменений, поэтому комментарии не правились.

## Пропущено

Нет.
