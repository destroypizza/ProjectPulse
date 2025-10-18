# Установка и запуск ProjectPulse

## Требования

### .NET 8.0 SDK
Приложение требует .NET 8.0 SDK для компиляции и запуска.

#### Windows
1. Скачайте .NET 8.0 SDK с официального сайта: https://dotnet.microsoft.com/download/dotnet/8.0
2. Установите загруженный файл
3. Перезапустите командную строку

#### macOS
```bash
# Через Homebrew
brew install --cask dotnet-sdk

# Или скачайте с официального сайта
```

#### Linux (Ubuntu/Debian)
```bash
# Добавьте репозиторий Microsoft
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb

# Установите .NET SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

## Проверка установки

Откройте командную строку/терминал и выполните:
```bash
dotnet --version
```

Должна отобразиться версия 8.x.x

## Запуск приложения

### Способ 1: Через скрипты (рекомендуется)

#### Windows
```bash
# Дважды кликните на run.bat
# Или выполните в командной строке:
run.bat
```

#### macOS/Linux
```bash
# Сделайте скрипт исполняемым
chmod +x run.sh

# Запустите
./run.sh
```

### Способ 2: Через командную строку

1. Откройте командную строку/терминал в папке проекта
2. Выполните команды:

```bash
# Восстановите зависимости
dotnet restore

# Соберите проект
dotnet build

# Запустите приложение
dotnet run
```

### Способ 3: Через IDE

#### Visual Studio (Windows)
1. Откройте файл `ProjectPulse.csproj`
2. Нажмите F5 или кнопку "Start"

#### Visual Studio Code
1. Откройте папку проекта
2. Установите расширение "C# Dev Kit"
3. Нажмите F5 или используйте команду "Run and Debug"

#### JetBrains Rider
1. Откройте папку проекта
2. Нажмите Shift+F10 или кнопку "Run"

## Возможные проблемы

### Ошибка "No .NET SDKs were found"
**Решение:** Установите .NET 8.0 SDK согласно инструкциям выше

### Ошибка "The command could not be loaded"
**Решение:** 
1. Убедитесь, что .NET SDK установлен
2. Перезапустите командную строку
3. Проверьте переменную PATH

### Ошибка компиляции
**Решение:**
1. Убедитесь, что все файлы проекта на месте
2. Выполните `dotnet clean` затем `dotnet build`
3. Проверьте версию .NET SDK: `dotnet --version`

### Приложение не запускается
**Решение:**
1. Проверьте логи в консоли
2. Убедитесь, что все зависимости установлены
3. Попробуйте запустить через `dotnet run` для получения подробных ошибок

## Структура проекта

```
ProjectPulse/
├── run.bat          # Скрипт запуска для Windows
├── run.sh           # Скрипт запуска для Linux
├── run.command      # Скрипт запуска для macOS
├── ProjectPulse.csproj
├── Program.cs
└── ... (остальные файлы)
```

## Дополнительная информация

- База данных SQLite создается автоматически при первом запуске
- Настройки находятся в файле `Config/settings.json`
- Отчёты сохраняются на рабочий стол пользователя
- Приложение поддерживает Windows, macOS и Linux
