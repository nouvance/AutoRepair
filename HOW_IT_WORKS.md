# 🔄 Как работает система - Визуальная схема

## 📊 Общая схема работы

```
┌─────────────┐
│   Браузер   │  ← Пользователь видит страницы
└──────┬──────┘
       │ HTTP запросы
       ↓
┌─────────────────────┐
│  ASP.NET Core App   │  ← Ваш код в Visual Studio
│  (Razor Pages)      │
└──────┬──────────────┘
       │
       │ Entity Framework Core
       ↓
┌─────────────────────┐
│   PostgreSQL БД     │  ← Хранилище данных
└─────────────────────┘
```

## 🔀 Поток данных на примере создания заявки

### 1. Клиент создает заявку (из вашей диаграммы)

```
Клиент в браузере
    ↓
Заполняет форму на странице /Requests/Create
    ↓
Нажимает "Создать"
    ↓
┌─────────────────────────────────────┐
│ Pages/Requests/Create.cshtml.cs      │
│ - Проверяет данные (валидация)       │
│ - Создает объект Request            │
│ - Сохраняет в БД через контекст      │
└─────────────────────────────────────┘
    ↓
┌─────────────────────────────────────┐
│ Models/AutoRepairDbContext.cs        │
│ - Entity Framework переводит C#     │
│   объект в SQL запрос               │
└─────────────────────────────────────┘
    ↓
┌─────────────────────────────────────┐
│ PostgreSQL БД                        │
│ INSERT INTO Requests (...)          │
│ - Данные сохраняются в таблице       │
└─────────────────────────────────────┘
    ↓
┌─────────────────────────────────────┐
│ Страница /Requests/Index            │
│ - Показывает список заявок           │
│ - Клиент видит свою заявку           │
└─────────────────────────────────────┘
```

## 📝 Где что находится и что писать

### 1. **База данных (PostgreSQL)**
**Где:** Отдельная программа (pgAdmin или через Visual Studio)
**Что делать:**
- Создать БД один раз
- Выполнить скрипт `database_schema.sql`
- Больше туда не заходите (кроме просмотра данных)

### 2. **Модели данных (Models/)**
**Где:** Visual Studio → папка `Models`
**Что это:** Классы C#, которые представляют таблицы из БД
**Что делать:**
- **НЕ ПИШИТЕ ВРУЧНУЮ!** Они создаются автоматически через `Scaffold-DbContext`
- Можно добавить атрибуты валидации (`[Required]`, `[StringLength]` и т.д.)

**Пример:**
```csharp
// Models/Client.cs (создается автоматически)
public partial class Client
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Address { get; set; }

    // Вы можете добавить валидацию:
    [Required(ErrorMessage = "Адрес обязателен")]
    public string? Notes { get; set; }
}
```

### 3. **Контекст базы данных (Models/AutoRepairDbContext.cs)**
**Где:** Visual Studio → `Models/AutoRepairDbContext.cs`
**Что это:** Класс, который связывает ваши модели с БД
**Что делать:**
- **НЕ ПИШИТЕ ВРУЧНУЮ!** Создается автоматически
- Используется в других файлах для доступа к данным

**Пример использования:**
```csharp
// В Pages/Clients/Index.cshtml.cs
public class IndexModel : PageModel
{
    private readonly AutoRepairDbContext _context;

    public IndexModel(AutoRepairDbContext context)
    {
        _context = context; // Получаем контекст через зависимость
    }

    public IList<Client> Clients { get; set; }

    public async Task OnGetAsync()
    {
        // Получаем данные из БД
        Clients = await _context.Clients.ToListAsync();
    }
}
```

### 4. **Razor Pages (Pages/)**
**Где:** Visual Studio → папка `Pages`
**Что это:** Страницы сайта (HTML + C# код)
**Что делать:**
- **ЗДЕСЬ ВЫ ПИШЕТЕ БОЛЬШУЮ ЧАСТЬ КОДА!**

**Структура:**
- `Index.cshtml` - HTML разметка (что видит пользователь)
- `Index.cshtml.cs` - C# код (логика страницы)

**Пример создания страницы списка клиентов:**

**Pages/Clients/Index.cshtml.cs:**
```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;
using AutoRepair.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoRepair.Pages.Clients
{
    public class IndexModel : PageModel
    {
        private readonly AutoRepairDbContext _context;

        public IndexModel(AutoRepairDbContext context)
        {
            _context = context;
        }

        public IList<Client> Clients { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Загружаем клиентов из БД
            Clients = await _context.Clients
                .Include(c => c.User) // Загружаем связанные данные
                .ToListAsync();
        }
    }
}
```

**Pages/Clients/Index.cshtml:**
```html
@page
@model AutoRepair.Pages.Clients.IndexModel

<h1>Список клиентов</h1>

<table class="table">
    <thead>
        <tr>
            <th>Имя</th>
            <th>Адрес</th>
            <th>Телефон</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var client in Model.Clients)
        {
            <tr>
                <td>@client.User.FullName</td>
                <td>@client.Address</td>
                <td>@client.User.Phone</td>
            </tr>
        }
    </tbody>
</table>
```

### 5. **Program.cs**
**Где:** Visual Studio → `Program.cs` (в корне проекта)
**Что это:** Точка входа приложения, настройка сервисов
**Что делать:**
- Настроить подключение к БД (один раз)
- Добавить другие сервисы при необходимости

**Пример:**
```csharp
var builder = WebApplication.CreateBuilder(args);

// Добавляем Razor Pages
builder.Services.AddRazorPages();

// Добавляем подключение к БД
builder.Services.AddDbContext<AutoRepair.Models.AutoRepairDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Настройка маршрутизации
app.MapRazorPages();

app.Run();
```

### 6. **appsettings.json**
**Где:** Visual Studio → `appsettings.json`
**Что это:** Конфигурация приложения
**Что делать:**
- Указать строку подключения к БД (один раз)

## 🎯 Реализация процессов из ваших диаграмм

### Процесс 1: Создание заявки клиентом

**Файлы:**
- `Pages/Requests/Create.cshtml` - форма создания
- `Pages/Requests/Create.cshtml.cs` - обработка формы

**Код:**
```csharp
// Create.cshtml.cs
public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        return Page();
    }

    // Сохраняем заявку
    _context.Requests.Add(Request);
    await _context.SaveChangesAsync();

    return RedirectToPage("./Index");
}
```

### Процесс 2: Технический осмотр (мастер)

**Файлы:**
- `Pages/TechnicalInspections/Create.cshtml` - форма осмотра
- `Pages/TechnicalInspections/Create.cshtml.cs` - обработка

**Код:**
```csharp
// Создаем технический осмотр
var inspection = new TechnicalInspection
{
    RequestId = RequestId,
    MasterId = MasterId,
    InspectionResult = InspectionResult,
    AdditionalProblemsFound = AdditionalProblemsFound
};

_context.TechnicalInspections.Add(inspection);
await _context.SaveChangesAsync();

// Если найдены дополнительные проблемы
if (AdditionalProblemsFound)
{
    // Создаем уведомление для клиента
    var notification = new Notification
    {
        UserId = ClientId,
        Type = "ApprovalRequired",
        Title = "Требуется согласование дополнительных работ",
        Message = "При осмотре выявлены дополнительные проблемы..."
    };
    _context.Notifications.Add(notification);
    await _context.SaveChangesAsync();
}
```

### Процесс 3: Получение автомобиля и оплата

**Файлы:**
- `Pages/AcceptanceTransferActs/Create.cshtml` - форма акта
- `Pages/AcceptanceTransferActs/Create.cshtml.cs` - обработка

**Код:**
```csharp
// Создаем акт приема-передачи
var act = new AcceptanceTransferAct
{
    OrderId = OrderId,
    ClientId = ClientId,
    VehicleId = VehicleId,
    FinalReport = FinalReport,
    TotalAmount = TotalAmount,
    PaymentStatus = "Paid",
    PaymentDate = DateTime.Now
};

_context.AcceptanceTransferActs.Add(act);
await _context.SaveChangesAsync();
```

## 🔑 Ключевые концепции

### 1. **Razor Pages = HTML + C#**
- `.cshtml` - HTML с вставками C# кода (`@Model.Property`)
- `.cshtml.cs` - C# класс с логикой страницы

### 2. **Entity Framework Core**
- Переводит C# объекты в SQL запросы
- Вы не пишете SQL вручную!
- Используете методы: `ToListAsync()`, `Add()`, `SaveChangesAsync()`

### 3. **Dependency Injection (DI)**
- Контекст БД передается автоматически через конструктор
- Не создавайте `new AutoRepairDbContext()` вручную!

### 4. **Model Binding**
- Данные из формы автоматически попадают в свойства с `[BindProperty]`

## 📚 Порядок работы

1. **Настройка БД** (один раз)
   - Создать БД
   - Выполнить скрипт
   - Создать модели через Scaffold-DbContext

2. **Создание страниц** (для каждой таблицы)
   - Создать папку в `Pages`
   - Добавить Razor Page через Visual Studio
   - Настроить отображение данных

3. **Добавление логики** (по мере необходимости)
   - Валидация данных
   - Бизнес-логика (назначение мастера, проверка запчастей и т.д.)
   - Уведомления

4. **Тестирование**
   - Запустить проект (F5)
   - Проверить все функции
   - Исправить ошибки

## ❓ Частые вопросы

**Q: Где я пишу SQL запросы?**
A: Нигде! Entity Framework делает это автоматически. Вы работаете с C# объектами.

**Q: Как добавить новую таблицу в БД?**
A:
1. Добавьте таблицу в БД через SQL
2. Выполните Scaffold-DbContext снова (обновит модели)
3. Или создайте модель вручную (для новых таблиц)

**Q: Как изменить внешний вид страницы?**
A: Редактируйте `.cshtml` файл - это обычный HTML с Bootstrap.

**Q: Где хранится логика "назначить мастера"?**
A: В файле `Pages/Orders/Edit.cshtml.cs` в методе `OnPostAsync()`.

---

**Теперь вы понимаете, как все работает! Начните с создания страниц для основных таблиц.** 🚀


