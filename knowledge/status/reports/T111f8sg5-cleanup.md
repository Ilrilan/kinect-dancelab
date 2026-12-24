# T111f8sg5: мелкая чистка по итогам второй линии проверки

Дата: 24.12.2026

## Сделано

1. tools/player_trial/PauseCameraScreens.cs: удалена директива using System.Windows.Media; (была строкой 14). Перед удалением подтверждено grep с границами слов: SolidColorBrush, ColorConverter, FontFamily, Brush, Colors, Pen, Color в файле 0 вхождений.
2. tests/DanceLab.View.Tests/AdvisorHttpStubHandler.cs, строки 1-4: комментарий переписан. Теперь: файл лежит в tests/DanceLab.View.Tests, ссылка System.Net.Http в тестовом проекте есть (задача T111f8sg1). Убраны «менять csproj тестов бриф запрещает» и «из тестов не видны».
3. tests/DanceLab.View.Tests/AdvisorHttpTestFactory.cs, строки 1-6: то же. Убраны «внутри player_trial», «менять csproj бриф запрещает», «чтобы тесты собирались без ссылки».
4. tests/DanceLab.View.Tests/AdvisorHttpTests.cs, строки 4-6: заменено «типы System.Net.Http в тестовом проекте недоступны, поэтому заглушка и фабрика живут в player_trial» на расположение в tests/DanceLab.View.Tests и наличие ссылки (T111f8sg1).
5. Проверка: bash /c/work/dancelab/.pm/copy_check.sh s45-cleanup2 sg5. Итоговая строка скрипта 0, build exit 0, test exit 0. Core 924 (0 отказов, 2 пропущено), Capture 93 (0), Voice 23 (0 отказов, 1 пропущено), View 1133 (0). Совпадает с брифом.

## Неверно или неточно

Пусто: оба пункта брифа подтвердились, проверка сошлась с ожидаемыми числами.

## Пропущено

В AdvisorHttpStubHandler.cs в xml-доке класса (строка 18 до правки) осталось устаревшее «из тестового проекта типы над System.Net.Http не видны». Оно не у строки 5, бриф называет только комментарии около строки 5, поэтому не менял.

## Продолжение 24.12.2026: две правки второй линии

1. tests/DanceLab.View.Tests/AdvisorHttpStubHandler.cs, xml-док класса: убрано устаревшее «из тестового проекта типы над System.Net.Http не видны», осталось «Создаётся только фабрикой AdvisorHttpTestFactory». Только текст комментария.
2. tools/player_trial/Regression/Drivers.cs: удалены 20 директив using и псевдоним DuoSlotButtons (строки 10-36 исходного файла). Остались System, System.Threading.Tasks, System.Windows, System.Windows.Controls, System.Windows.Input, DanceLab.Core.Gestures, DanceLab.Core.Reconstruction. Подтверждение перед удалением, четыре поиска по файлу: квалифицированных упоминаний пространств-кандидатов нет; псевдоним упомянут только в объявлении (строка 36); типовых имён BCL (List, Dictionary, File, Path, Brush, Color, Dispatcher, BitmapImage, Point3D и ещё около 160) и LINQ-вызовов нет; извлечённые из src имена 191 типа пространств-кандидатов (Capture, View, Voice, Core.Canonical, Core.Flow, Core.Play, Core.Profiles, Core.Scene, Core.Settings) в файле не встречаются. Первая попытка пятого поиска сломалась на путях с обратными слэшами, повторена по каталогам src с относительными путями.
3. Проверка: bash /c/work/dancelab/.pm/copy_check.sh s45-cleanup2 sg5b. Итоговая строка скрипта 0, build exit 0, test exit 0. Core 924 (0 отказов, 2 пропущено), Capture 93, Voice 23 (1 пропущено), View 1133, отказов 0. Совпадает с брифом.
