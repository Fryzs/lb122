# Менеджер завдань — патерн «Команда»

Лабораторна робота на Windows Forms (.NET), що демонструє патерн **Command** з підтримкою Undo/Redo.

## Як працює

Кожна дія над завданням оформлена як окрема команда з методами `Execute()` і `Undo()`:

- `CreateTaskCommand` — створити завдання;
- `DeleteTaskCommand` — видалити;
- `EditTaskCommand` — змінити назву;
- `ChangePriorityCommand` — змінити пріоритет;
- `CompleteTaskCommand` — позначити виконаним.

`CommandManager` зберігає історію у двох стеках, тож будь-яку дію можна скасувати (**Undo**) і повторити (**Redo**).

## Запуск

Відкрийте `lb12.sln` у Visual Studio і натисніть F5.
