# ⚡ Быстрая шпаргалка - Что и где делать

## 🎯 Главное правило
**ВСЯ РАБОТА В VISUAL STUDIO!** Cursor/этот чат - только для помощи.

---

## 📍 Где что находится

| Что нужно сделать | Где это находится | Что делать |
|------------------|-------------------|------------|
| **Настроить подключение к БД** | `appsettings.json` | Заменить строку подключения на свои данные |
| **Создать модели из БД** | Package Manager Console | Выполнить `Scaffold-DbContext ...` |
| **Активировать БД** | `Program.cs` | Раскомментировать строку с `AddDbContext` |
| **Создать страницу** | `Pages/` → правая кнопка → Add → Razor Page | Выбрать шаблон CRUD |
| **Изменить внешний вид** | `.cshtml` файлы | Редактировать HTML |
| **Добавить логику** | `.cshtml.cs` файлы | Писать C# код |
| **Добавить валидацию** | `Models/*.cs` | Добавить атрибуты `[Required]`, `[StringLength]` |

---

## 🔧 Основные команды в Visual Studio

| Действие | Горячая клавиша | Где |
|----------|----------------|-----|
| Запустить проект | **F5** | Visual Studio |
| Остановить проект | **Shift+F5** | Visual Studio |
| Скомпилировать | **Shift+Ctrl+B** | Visual Studio |
| Найти во всех файлах | **Ctrl+Shift+F** | Visual Studio |
| Форматировать код | **Ctrl+K, Ctrl+D** | Visual Studio |

---

## 📝 Типичные задачи и решения

### Задача: Создать страницу для работы с клиентами

**Решение:**
1. `Pages` → правая кнопка → **New Folder** → `Clients`
2. `Clients` → правая кнопка → **Add** → **Razor Page...**
3. Выбрать: **Razor Pages using Entity Framework (CRUD)**
4. **Model class:** `Client`
5. **Data context:** `AutoRepairDbContext`
6. **Add**

### Задача: Получить список клиентов из БД

**Решение:**
```csharp
// В Pages/Clients/Index.cshtml.cs
public async Task OnGetAsync()
{
    Clients = await _context.Clients
        .Include(c => c.User)
        .ToListAsync();
}
```

### Задача: Сохранить новую заявку в БД

**Решение:**
```csharp
// В Pages/Requests/Create.cshtml.cs
public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
        return Page();

    _context.Requests.Add(Request);
    await _context.SaveChangesAsync();

    return RedirectToPage("./Index");
}
```

### Задача: Добавить валидацию к полю

**Решение:**
```csharp
// В Models/Client.cs
using System.ComponentModel.DataAnnotations;

[Required(ErrorMessage = "Адрес обязателен")]
[StringLength(255, ErrorMessage = "Максимум 255 символов")]
public string? Address { get; set; }
```

### Задача: Показать данные в таблице

**Решение:**
```html
<!-- В .cshtml файле -->
<table class="table">
    <thead>
        <tr>
            <th>Имя</th>
            <th>Адрес</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in Model.Clients)
        {
            <tr>
                <td>@item.User.FullName</td>
                <td>@item.Address</td>
            </tr>
        }
    </tbody>
</table>
```

---

## 🗂️ Структура файлов проекта

```
AutoRepair/
│
├── 📁 Pages/                    ← ЗДЕСЬ ВЫ РАБОТАЕТЕ БОЛЬШЕ ВСЕГО
│   ├── Index.cshtml            ← Главная страница (HTML)
│   ├── Index.cshtml.cs         ← Логика главной страницы (C#)
│   ├── 📁 Clients/
│   │   ├── Index.cshtml        ← Список клиентов
│   │   ├── Create.cshtml      ← Создание клиента
│   │   └── Edit.cshtml         ← Редактирование
│   └── 📁 Requests/
│       └── ...
│
├── 📁 Models/                   ← Модели данных (создаются автоматически)
│   ├── AutoRepairDbContext.cs  ← Контекст БД
│   ├── Client.cs               ← Модель клиента
│   └── ...
│
├── 📁 wwwroot/                  ← Статические файлы (CSS, JS, картинки)
│   └── css/site.css            ← Стили (можно редактировать)
│
├── Program.cs                   ← Настройка приложения (один раз)
└── appsettings.json             ← Настройки (строка подключения к БД)
```

---

## 🔄 Типичный рабочий процесс

```
1. Открыть Visual Studio
   ↓
2. Открыть проект (AutoRepair.csproj)
   ↓
3. Создать/отредактировать страницу в Pages/
   ↓
4. Написать логику в .cshtml.cs файле
   ↓
5. Скомпилировать (Shift+Ctrl+B)
   ↓
6. Запустить (F5)
   ↓
7. Проверить в браузере
   ↓
8. Если ошибка → исправить → вернуться к шагу 5
   ↓
9. Если все ОК → перейти к следующей задаче
```

---

## 📚 Полезные ссылки на документацию

- **Razor Pages:** https://learn.microsoft.com/ru-ru/aspnet/core/razor-pages/
- **Entity Framework:** https://learn.microsoft.com/ru-ru/ef/core/
- **Валидация:** https://learn.microsoft.com/ru-ru/aspnet/core/tutorials/razor-pages/validation

---

## ⚠️ Частые ошибки и решения

### Ошибка: "Cannot connect to database"
**Решение:** Проверьте строку подключения в `appsettings.json`

### Ошибка: "Table 'X' doesn't exist"
**Решение:** Выполните скрипт `database_schema.sql` в БД

### Ошибка: "The type or namespace name 'X' could not be found"
**Решение:** Выполните `Scaffold-DbContext` для создания моделей

### Ошибка: "NullReferenceException"
**Решение:** Проверьте, что данные загружаются из БД (используйте `.Include()`)

---

## 🎓 Порядок изучения (для новичков)

1. ✅ Прочитайте `VISUAL_STUDIO_GUIDE.md` - общий гайд
2. ✅ Прочитайте `HOW_IT_WORKS.md` - как все работает
3. ✅ Создайте БД и выполните скрипт
4. ✅ Создайте модели через Scaffold-DbContext
5. ✅ Создайте первую страницу (Clients)
6. ✅ Запустите и проверьте
7. ✅ Создайте остальные страницы
8. ✅ Добавьте валидацию
9. ✅ Добавьте бизнес-логику

---

**Удачи! 🚀**


