# Awesome File API
REST API for file archiving.

This project is part of a solution to the [Kaspersky Safeboard](https://safeboard.kaspersky.ru) internship selection process for C# developers.

The other part (CLI client) is [here](https://github.com/bottomtext228/Awesome-File-Util).

## Структура API

В папке `backend` находится исходный код API.

В папке `tests` находятся Unit-тесты.

За обработку пользовательских запросов отвечает ArchiveController, имеющие 4 эндпоинта.

Контроллер вызывает методы ArchiveService.

ArchiveService отвечает за основную бизнес-логику проекта.

Для выполнения задач архивации используется класс ArchiveWorker.
Для записи в очередь воркера используется класс ArchiveTaskQueue, а для хранения статуса задач ArchiveTaskRegistry.

Запросы пользователя и основные события логгируются в консоль и в СУБД PostgreSql.

## Endpoints

### GET api/archive
Получение всех файлов.

### POST api/archive
Создание задачи архивации файлов.
Принимает в `body` список названий файлов и возвращает ID задачи.

Принимает:
```
[
    "file1",
    "file2",
]
```
Возвращает:
```
{
    "id": "34d6e220-73be-4af0-b212-695a5c897e8a"
}
```

### GET api/archive/{id}
Получение статуса задачи архивации файлов.
Принимает ID (Guid) задачи архивации и возвращает её статус. (Pending, Running, Done, Error)

Возвращает:
```
{
    "status": "Done"
}
```

### GET api/archive/download/{id}
Скачивание готового архива.
Принимает ID (Guid) задачи архивации и возвращает поток для скачивания.


### Запуск проекта:
Для запуска проекта без Docker Compose необходимо:

Перейти в директорию API (`backend`)

```
cd backend
```

Запустить проект с помощью команды:
```
dotnet run
```

## Настройка проекта:

Настройка проекта осуществляется с помощью appsettings.json

**Обязательно** указать:
- Пути двух директорий (папка с УЖЕ созданными файлами, папка с архивами).
- Строку для подключения к базе данных PostgreSql для хранения логов


Пути директорий:
```
 "Files": {
    "FilesDirectory": "%путь_до_папки_с_файлами%",
    "ArchiveDirectory": "%путь_для_сохранения_архивов"
  }

```

Строка для подключения к базе данных (пример):
```
"connectionString": "Host=localhost;Database=logs;Username=postgres;Password=123"
```

## Docker Compose:

Для запуска через Docker Compose:

Из папки AwesomeFileApi запустить docker-compose

```
docker compose up
```

## Настройка Docker Compose:
В docker compose запускается два контейнера - `api` и база данных `db`.

**Обязательно** указать в docker-compose.yml папки в volumes:

Для `api`:

- Путь к папке с УЖЕ созданными файлами 
- Путь к папке с архивами.
```
volumes:          
    - %путь_до_папки_с_файлами%:/app/files:ro
    - %путь_для_сохранения_архивов":/app/archives
```

Для `db`:

- Путь к хранению данных БД.
```
volumes:
    - %путь_до_папки_для_бд%:/var/lib/postgresql/data
```

## Тесты

В папке `tests` расположены Unit-тесты.

Для их запуска перейдите в директорию с тестами и используйте:
```
dotnet test
```