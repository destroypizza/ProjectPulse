# ProjectPulse

Кроссплатформенное десктопное приложение для управления задачами, построенное на C# (.NET 8) с использованием Avalonia UI.

## Возможности

- 📋 **Канбан-доска** с колонками: Backlog, In Progress, Testing, Done
- ➕ **CRUD-операции** для задач (создание, редактирование, удаление)
- 🔄 **Перемещение задач** между статусами
- 💾 **SQLite база данных** через Entity Framework Core
- 📊 **Генерация отчётов** в формате CSV
- ⚙️ **Настройки** через settings.json
- 🌙 **Тёмная тема** интерфейса

## Архитектура

Приложение построено по паттерну **MVVM** (Model-View-ViewModel):

```
ProjectPulse/
├── Core/
│   ├── Models/          # Task, Project, Sprint
│   ├── Services/        # DatabaseService, ReportService
│   └── Data/            # Entity Framework контекст
├── UI/
│   ├── Views/           # MainWindow, TaskBoardView
│   └── ViewModels/      # MainViewModel, TaskBoardViewModel
├── Config/
│   └── settings.json    # Настройки приложения
└── Templates/           # Шаблоны (если нужны)
```

## Требования

- .NET 8.0 SDK
- Windows 10+, macOS 10.15+, или Linux (Ubuntu 18.04+)

## Установка и запуск

1. **Клонируйте репозиторий:**
   ```bash
   git clone <repository-url>
   cd ProjectPulse
   ```

2. **Восстановите зависимости:**
   ```bash
   dotnet restore
   ```

3. **Соберите приложение:**
   ```bash
   dotnet build
   ```

4. **Запустите приложение:**
   ```bash
   dotnet run
   ```

## Использование

### Основные функции

1. **Добавление задач:** Нажмите кнопку "Add Task" для создания новой задачи
2. **Редактирование:** Выберите задачу и нажмите "Edit Task"
3. **Удаление:** Выберите задачу и нажмите "Delete Task"
4. **Перемещение:** Кликните на задачу для выбора, затем используйте кнопки для изменения статуса
5. **Отчёты:** Нажмите "Generate Report" для создания CSV отчёта

### Настройки

Файл `Config/settings.json` содержит настройки приложения:

```json
{
  "TelegramApiToken": "",
  "UserName": "User",
  "DatabasePath": "",
  "Theme": "Dark",
  "Language": "en"
}
```

## База данных

Приложение использует SQLite базу данных, которая автоматически создаётся при первом запуске в папке:
- **Windows:** `%APPDATA%\ProjectPulse\projectpulse.db`
- **macOS:** `~/Library/Application Support/ProjectPulse/projectpulse.db`
- **Linux:** `~/.local/share/ProjectPulse/projectpulse.db`

## Разработка

### Структура проекта

- **Models:** Определения сущностей (Task, Project, Sprint)
- **Services:** Бизнес-логика (DatabaseService, ReportService)
- **ViewModels:** Логика представлений с привязкой данных
- **Views:** XAML интерфейс пользователя

### Добавление новых функций

1. Создайте модель в `Core/Models/`
2. Добавьте методы в соответствующий сервис
3. Обновите ViewModel для работы с новыми данными
4. Создайте или обновите View для отображения

## Лицензия

MIT License

## Поддержка

Для вопросов и предложений создавайте Issues в репозитории проекта.
