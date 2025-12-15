# Проект автоматизации деятельности автомастерской

## Описание
Веб-приложение на ASP.NET Core Razor Pages для автоматизации деятельности автомастерской.

## Технологии
- .NET 8.0
- ASP.NET Core Razor Pages
- Entity Framework Core 8.0
- PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL)

## Установка и настройка

### 1. Установка пакетов
Все необходимые пакеты уже установлены:
- `Npgsql.EntityFrameworkCore.PostgreSQL` (8.0.0)
- `Microsoft.EntityFrameworkCore.Design` (8.0.0)
- `Microsoft.EntityFrameworkCore.Tools` (10.0.1)

### 2. Создание и настройка базы данных PostgreSQL

**📖 Подробная инструкция находится в файле [Database/README_DATABASE.md](Database/README_DATABASE.md)**

#### Краткая инструкция:

1. **Создайте базу данных PostgreSQL:**
   - Откройте pgAdmin или используйте psql
   - Создайте базу данных с именем `auto_repair_db` (или любое другое)

2. **Создайте структуру базы данных:**
   - Откройте файл `Database/database_schema.sql`
   - Выполните весь скрипт в вашей базе данных
   - (Опционально) Добавьте тестовые данные из `Database/test_data.sql`

3. **Настройте подключение в `appsettings.json`:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ваш_пароль;Persist Security Info=True"
   }
   ```

   Замените параметры на ваши реальные значения!

### 3. Создание моделей из существующей базы данных

Откройте **Package Manager Console** в Visual Studio и выполните команду:

```powershell
Scaffold-DbContext "Server=localhost;Database=YourDataBaseName;Username=YourPostgreSQLDatabseUserName;Password=YourPassword;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models
```

**Важно:** Замените параметры подключения на ваши реальные значения.

После выполнения команды:
- Проверьте, что в папке `Models` появились классы моделей
- Проверьте, что создался класс контекста (обычно называется `YourDataBaseNameContext`)

### 4. Настройка Program.cs

После создания контекста, откройте `Program.cs` и раскомментируйте/обновите строку подключения:

```csharp
builder.Services.AddDbContext<AutoRepair.Models.YourContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Замените `YourContext` на имя вашего контекста.

### 5. Создание Razor Pages для таблиц

Для каждой таблицы, к которой нужен доступ пользователю:

1. В папке `Pages` создайте папку с именем таблицы (например, `Clients`, `Orders`, и т.д.)
2. Правой кнопкой мыши по папке → **Add** → **Razor Page**
3. Выберите шаблон (обычно "Razor Pages using Entity Framework (CRUD)")
4. Выберите модель и контекст из выпадающих списков
5. Нажмите **Add**

### 6. Добавление валидации

Добавьте атрибуты валидации к моделям в папке `Models`:

```csharp
[Required]
[StringLength(100)]
public string Name { get; set; }
```

Полезные ссылки:
- [Валидация в Razor Pages](https://learn.microsoft.com/ru-ru/aspnet/core/tutorials/razor-pages/validation?view=aspnetcore-7.0&tabs=visual-studio)
- [Работа с данными в Razor Pages](https://learn.microsoft.com/ru-ru/aspnet/core/data/ef-rp/intro?view=aspnetcore-7.0&tabs=visual-studio)

## Компиляция проекта

Для компиляции проекта используйте:
- **Visual Studio**: `Shift+Ctrl+B`
- **Командная строка**: `dotnet build`

## Запуск проекта

- **Visual Studio**: Нажмите `F5` или кнопку "Запустить"
- **Командная строка**: `dotnet run`

## Структура проекта

```
AutoRepair/
├── Database/            # SQL скрипты для создания БД
│   ├── database_schema.sql    # Структура базы данных
│   ├── test_data.sql          # Тестовые данные (опционально)
│   └── README_DATABASE.md     # Подробная инструкция по БД
├── Models/              # Модели данных (создаются через Scaffold-DbContext)
├── Pages/               # Razor Pages
│   ├── Index.cshtml     # Главная страница
│   └── [TableName]/     # Папки для каждой таблицы
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       └── Delete.cshtml
├── wwwroot/             # Статические файлы (CSS, JS, изображения)
├── Program.cs           # Точка входа приложения
└── appsettings.json     # Конфигурация (строки подключения)
```

## Примечания

- **Не создавайте страницы для связующих таблиц** (many-to-many), только для основных сущностей
- Убедитесь, что все пакеты установлены (проверьте в **Dependencies** в Visual Studio)
- После каждого изменения моделей или контекста - перекомпилируйте проект

## 📚 Документация и гайды

### Для начинающих:
1. **[VISUAL_STUDIO_GUIDE.md](VISUAL_STUDIO_GUIDE.md)** - 📘 Подробный пошаговый гайд по работе в Visual Studio
2. **[HOW_IT_WORKS.md](HOW_IT_WORKS.md)** - 🔄 Объяснение как работает система и где что писать
3. **[QUICK_REFERENCE.md](QUICK_REFERENCE.md)** - ⚡ Быстрая шпаргалка с типичными задачами
4. **[QUICK_START.md](QUICK_START.md)** - 🚀 Быстрый старт по подключению БД

### Для работы с БД:
- **[Database/README_DATABASE.md](Database/README_DATABASE.md)** - Подробная инструкция по настройке PostgreSQL

## Полезные ссылки

- [Учебник по Razor Pages](https://learn.microsoft.com/ru-ru/aspnet/core/tutorials/razor-pages/razor-pages-start?view=aspnetcore-7.0&tabs=visual-studio)
- [Entity Framework Core с PostgreSQL](https://www.npgsql.org/efcore/)
