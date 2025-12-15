# Быстрый старт - Подключение PostgreSQL

## ✅ Ответы на ваши вопросы:

### 1. Нужно ли подключать PostgreSQL?
**ДА, обязательно!** PostgreSQL - это основная база данных для хранения всей информации:
- Клиенты и их автомобили
- Заявки и заказы
- Мастера и их расписание
- Запчасти на складе
- История обслуживания
- Уведомления

### 2. Как подключить PostgreSQL?

#### Шаг 1: Установите PostgreSQL (если еще не установлен)
Скачайте с https://www.postgresql.org/download/windows/

#### Шаг 2: Создайте базу данных
```sql
CREATE DATABASE auto_repair_db;
```

#### Шаг 3: Выполните скрипт создания структуры
Откройте файл `Database/database_schema.sql` и выполните его в вашей базе данных.

#### Шаг 4: Настройте подключение
Откройте `appsettings.json` и укажите ваши данные:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ВАШ_ПАРОЛЬ;Persist Security Info=True"
}
```

#### Шаг 5: Создайте модели из БД
В **Package Manager Console** (Visual Studio):
```powershell
Scaffold-DbContext "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ВАШ_ПАРОЛЬ;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Context AutoRepairDbContext
```

#### Шаг 6: Активируйте контекст в Program.cs
Раскомментируйте строку в `Program.cs`:
```csharp
builder.Services.AddDbContext<AutoRepair.Models.AutoRepairDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

#### Шаг 7: Скомпилируйте проект
`Shift+Ctrl+B` в Visual Studio

### 3. Про диаграммы
**ДА, пришлите диаграммы!** Они помогут:
- Уточнить структуру базы данных
- Проверить соответствие требованиям
- Улучшить связи между таблицами
- Добавить недостающие поля

Вы можете:
- Приложить изображения диаграмм (ER-диаграммы, схемы БД)
- Описать структуру текстом
- Или я могу предложить структуру на основе ваших требований (уже создал базовую структуру в `database_schema.sql`)

## 📋 Что уже готово:

✅ Проект ASP.NET Core Razor Pages создан
✅ Пакеты для работы с PostgreSQL установлены
✅ Структура БД создана (файл `Database/database_schema.sql`)
✅ Инструкции по подключению готовы

## 📝 Следующие шаги:

1. **Создайте БД и выполните скрипт** из `Database/database_schema.sql`
2. **Настройте подключение** в `appsettings.json`
3. **Создайте модели** через Scaffold-DbContext
4. **Пришлите диаграммы** - я помогу их интегрировать
5. **Создайте Razor Pages** для основных таблиц

## 🆘 Нужна помощь?

Если возникнут вопросы или проблемы:
- Проверьте файл `Database/README_DATABASE.md` - там подробная инструкция
- Или опишите проблему, и я помогу решить


