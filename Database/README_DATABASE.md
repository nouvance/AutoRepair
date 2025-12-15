# Инструкция по подключению и настройке базы данных PostgreSQL

## Шаг 1: Установка PostgreSQL

Если PostgreSQL еще не установлен:
1. Скачайте PostgreSQL с официального сайта: https://www.postgresql.org/download/windows/
2. Установите PostgreSQL, запомните пароль для пользователя `postgres`
3. Убедитесь, что служба PostgreSQL запущена

## Шаг 2: Создание базы данных

### Вариант 1: Через pgAdmin (графический интерфейс)
1. Откройте pgAdmin
2. Подключитесь к серверу PostgreSQL
3. Правой кнопкой на "Databases" → "Create" → "Database"
4. Имя базы: `auto_repair_db`
5. Нажмите "Save"

### Вариант 2: Через командную строку (psql)
```sql
-- Подключитесь к PostgreSQL
psql -U postgres

-- Создайте базу данных
CREATE DATABASE auto_repair_db;

-- Выйдите из psql
\q
```

## Шаг 3: Создание структуры базы данных

1. Откройте файл `database_schema.sql` в редакторе
2. Подключитесь к базе данных `auto_repair_db` в pgAdmin или через psql
3. Выполните весь скрипт из файла `database_schema.sql`

Или через командную строку:
```bash
psql -U postgres -d auto_repair_db -f database_schema.sql
psql -U postgres -d auto_repair_db -f db_logic.sql   # триггеры и процедуры
```

## Шаг 4: Настройка подключения в проекте

### 4.1. Обновите appsettings.json

Откройте файл `appsettings.json` и замените строку подключения на ваши данные:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ваш_пароль;Persist Security Info=True"
  },
  ...
}
```

**Важно:** Замените:
- `auto_repair_db` на имя вашей базы данных (если использовали другое)
- `postgres` на ваше имя пользователя PostgreSQL
- `ваш_пароль` на ваш пароль от PostgreSQL

### 4.2. Создание моделей через Scaffold-DbContext

Откройте **Package Manager Console** в Visual Studio (View → Other Windows → Package Manager Console) и выполните:

```powershell
Scaffold-DbContext "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ваш_пароль;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Context AutoRepairDbContext -ContextDir Models
```

**Важно:** Замените параметры подключения на ваши реальные значения!

После выполнения команды:
- ✅ Проверьте, что в папке `Models` появились классы для всех таблиц
- ✅ Проверьте, что создался класс `AutoRepairDbContext` (или другое имя, если указали)

### 4.3. Активация контекста в Program.cs

Откройте `Program.cs` и раскомментируйте/обновите строку подключения:

```csharp
builder.Services.AddDbContext<AutoRepair.Models.AutoRepairDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**Важно:** Замените `AutoRepairDbContext` на имя вашего контекста, если оно отличается.

### 4.4. Компиляция проекта

Нажмите `Shift+Ctrl+B` или выполните:
```bash
dotnet build
```

## Шаг 5: Проверка подключения

Запустите проект (`F5` в Visual Studio). Если все настроено правильно, приложение должно запуститься без ошибок.

## Структура базы данных

База данных включает следующие основные таблицы:

1. **Users** - Пользователи системы (клиенты, администраторы, мастера)
2. **Clients** - Дополнительная информация о клиентах
3. **Vehicles** - Автомобили клиентов
4. **Masters** - Мастера автосервиса
5. **ServiceTypes** - Типы услуг/работ
6. **Parts** - Запчасти на складе
7. **Requests** - Заявки от клиентов
8. **Orders** - Заказы на выполнение работ
9. **OrderServices** - Работы в заказе
10. **OrderParts** - Использованные запчасти
11. **PartOrders** - Заказы на пополнение склада
12. **Notifications** - Уведомления пользователей
13. **ServiceHistory** - История обслуживания

## Тестовые данные (опционально)

После создания структуры можно добавить тестовые данные для разработки. Создайте файл `test_data.sql` с тестовыми записями.

## Устранение проблем

### Ошибка подключения
- Проверьте, что PostgreSQL запущен
- Проверьте правильность пароля и имени пользователя
- Убедитесь, что база данных создана

### Ошибка при Scaffold-DbContext
- Убедитесь, что все пакеты установлены
- Проверьте строку подключения на правильность
- Убедитесь, что база данных существует и содержит таблицы

### Ошибка компиляции
- Проверьте, что все пакеты восстановлены: `dotnet restore`
- Убедитесь, что имя контекста в Program.cs совпадает с созданным
