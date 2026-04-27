# WinForms MySQL Prototype

Прототип приложения на WinForms с подключением к базе данных MySQL.

## Требования

- .NET 8.0 SDK
- MySQL Server (версия 5.7 или выше)
- Visual Studio 2022 или JetBrains Rider (рекомендуется для разработки под Windows)

## Установка и настройка

### 1. Настройка базы данных

Выполните SQL скрипт `database_setup.sql` в вашей MySQL базе данных:

```bash
mysql -u root -p < database_setup.sql
```

Или выполните команды вручную через любой клиент MySQL (MySQL Workbench, phpMyAdmin и т.д.).

### 2. Настройка строки подключения

Откройте файл `MainForm.cs` и измените строку подключения в начале класса `MainForm`:

```csharp
private string connectionString = "Server=localhost;Database=testdb;User=root;Password=yourpassword;";
```

Замените параметры на ваши:
- `Server` - адрес сервера MySQL
- `Database` - имя базы данных
- `User` - пользователь MySQL
- `Password` - пароль пользователя

### 3. Сборка и запуск

На компьютере с Windows выполните:

```bash
dotnet restore
dotnet build
dotnet run
```

Или откройте проект в Visual Studio/Rider и запустите его.

## Структура проекта

```
WinFormsMySQLPrototype/
├── WinFormsMySQLPrototype.csproj  # Файл проекта .NET
├── Program.cs                     # Точка входа приложения
├── MainForm.cs                    # Основная форма с UI логикой
├── database_setup.sql             # SQL скрипт для создания БД
└── README.md                      # Этот файл
```

## Возможности прототипа

1. **Просмотр данных** - кнопка "Загрузить данные" отображает записи из таблицы `users`
2. **Добавление записей** - поле ввода имени и кнопка "Добавить запись" для добавления новых пользователей
3. **Асинхронная работа** - все операции с БД выполняются асинхронно
4. **Обработка ошибок** - реализована базовая обработка исключений

## Примечания

- Проект использует библиотеку [MySqlConnector](https://mysqlconnector.net/) для работы с MySQL
- Приложение предназначено для запуска в среде Windows (требуется для WinForms)
- Для продакшн-использования необходимо добавить валидацию данных, логирование и улучшить обработку ошибок
