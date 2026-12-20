# Факты: кивок на карточке записи

## Ход
- 20.12.2026: старт сбора фактов, только чтение указанных файлов.
- Прочитаны: trial-catalog.md, trial-layout-gesture.md, trial-gesture-menu.md, trial-duel.md,
  GestureController.cs (целиком), PreGameChrome.cs (RebuildRecord, SetBand, SetContentRow,
  шапка, MakeBandButton, RebuildProfilePlate), MainWindow.cs (подписки жестов 1854-1879,
  OnGestureShake 5874-5948, AnswerHead 5850-5866, OnGestureActivated 6095-6107, ButtonLabel
  2146-2167, StartFromCard 2507-2528, OpenRecord 2447-2463, StartAttempt 9748-9785,
  обработчик кликов 1341-1357, маршрутизация голоса 6244-6261, регистрация наблюдений
  2064-2084), SessionJournal.cs (Watch/Input/Reason 157-237).
- Итог: кивок на карточке записи при наведённой цели нажимает цель; кивок без цели по коду
  ничего не делает (HeadAnswer карточки пуст) — журнал это подтверждает. Кивок без цели
  начинает игру только на экранах-вопросах (вход, проверка сцены, «Точность низка»).
  Прямого обещания в спеках нет. Подробности с номерами строк — в ответе агента.
