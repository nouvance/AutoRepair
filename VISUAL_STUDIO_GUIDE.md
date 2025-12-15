# 📘 Подробный гайд по работе в Visual Studio

## 🎯 Как это работает - Общая концепция

### Что мы делаем?
Мы создаем **веб-приложение** для автомастерской, которое:
1. **Хранит данные** в базе данных PostgreSQL (клиенты, заявки, заказы, запчасти и т.д.)
2. **Показывает страницы** в браузере (Razor Pages - это HTML страницы с C# кодом)
3. **Обрабатывает действия пользователей** (создание заявки, назначение мастера и т.д.)

### Где работать?
**ДА, вы работаете в Visual Studio!**

- **Visual Studio** - это ваша основная рабочая среда для написания кода
- **Cursor/этот чат** - это помощник для консультаций и автоматизации некоторых задач
- **PostgreSQL** - база данных, которая хранит всю информацию

### Процесс работы:
```
1. Создаете/редактируете код в Visual Studio
2. Компилируете проект (Shift+Ctrl+B)
3. Запускаете проект (F5)
4. Открывается браузер с вашим приложением
5. Тестируете функциональность
6. Если нужно что-то изменить - возвращаетесь к шагу 1
```

---

## 📋 Пошаговый план работы

### ЭТАП 1: Подготовка базы данных (PostgreSQL)

#### Шаг 1.1: Установка PostgreSQL
1. Скачайте PostgreSQL: https://www.postgresql.org/download/windows/
2. Установите, запомните пароль для пользователя `postgres`
3. Проверьте, что служба PostgreSQL запущена

#### Шаг 1.2: Создание базы данных
**⚠️ Важно:** Для PostgreSQL используйте **pgAdmin**, а не Visual Studio!

**Способ через pgAdmin (рекомендуется):**

1. Откройте **pgAdmin** (устанавливается вместе с PostgreSQL)
   - Найдите в меню "Пуск" → "PostgreSQL" → "pgAdmin 4"
   - Или найдите ярлык на рабочем столе

2. При первом запуске введите мастер-пароль (или пропустите)

3. В левой панели найдите сервер **PostgreSQL** (обычно "PostgreSQL 15" или другая версия)
   - Если сервер не виден, нажмите правой кнопкой на "Серверы" → **Создать** → **Сервер**
   - Имя: `PostgreSQL`
   - Хост: `localhost`
   - Порт: `5432`
   - База данных: `postgres`
   - Пользователь: `postgres`
   - Пароль: ваш пароль от PostgreSQL

4. Разверните сервер (кликните на стрелку слева)

5. Правой кнопкой на **Базы данных** (Databases) → **Создать** → **База данных...**

6. В открывшемся окне:
   - **Имя:** `auto_repair_db`
   - **Владелец:** `postgres` (оставьте по умолчанию)
   - Нажмите **Сохранить** (Save)

7. База данных создана! Вы увидите её в списке баз данных.

#### Шаг 1.3: Создание структуры БД
1. В Visual Studio откройте файл `Database/database_schema.sql`
   - В **Обозревателе решений** (Solution Explorer, справа) найдите папку `Database`
   - Дважды кликните на файл `database_schema.sql`

2. Выделите весь текст (Ctrl+A) и скопируйте (Ctrl+C)

3. Вернитесь в **pgAdmin**:
   - Правой кнопкой на базу данных `auto_repair_db` → **Инструменты запросов** (Query Tool)
   - Или выберите базу `auto_repair_db` и нажмите на иконку "Инструменты запросов" вверху

4. В открывшемся окне запросов:
   - Вставьте скопированный SQL код (Ctrl+V)
   - Нажмите кнопку **Выполнить** (Execute) или нажмите **F5**

5. Внизу должно появиться сообщение "Запрос успешно выполнен" (Query returned successfully)

6. Проверьте, что таблицы созданы:
   - В pgAdmin разверните базу `auto_repair_db`
   - Разверните **Схемы** (Schemas) → **public** → **Таблицы** (Tables)
   - Вы должны увидеть список таблиц: Users, Clients, Vehicles, Requests и т.д.

---

### ЭТАП 2: Настройка проекта в Visual Studio

#### Шаг 2.1: Открытие проекта
1. Откройте **Visual Studio**
2. **Файл** (File) → **Открыть** (Open) → **Проект или решение** (Project/Solution)
   - Или нажмите **Ctrl+Shift+O**
3. Перейдите в папку `d:\projects\auto_repair`
4. Выберите файл `AutoRepair.csproj`
5. Нажмите **Открыть** (Open)
6. Проект откроется

#### Шаг 2.2: Настройка подключения к БД
1. В **Обозревателе решений** (Solution Explorer, справа) найдите файл `appsettings.json`
2. Дважды кликните на него, чтобы открыть
3. Найдите строку:
   ```json
   "DefaultConnection": "Server=localhost;Database=YourDataBaseName;..."
   ```
4. Замените на ваши данные (замените `ВАШ_ПАРОЛЬ` на реальный пароль!):
   ```json
   "DefaultConnection": "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ВАШ_ПАРОЛЬ;Persist Security Info=True"
   ```
5. Сохраните файл: **Файл** → **Сохранить** или нажмите **Ctrl+S**

#### Шаг 2.3: Создание моделей из базы данных
1. Откройте консоль диспетчера пакетов:
   - **Вид** (View) → **Другие окна** (Other Windows) → **Консоль диспетчера пакетов** (Package Manager Console)
   - Или найдите вкладку "Консоль диспетчера пакетов" внизу Visual Studio

2. В консоли выполните команду (замените `ВАШ_ПАРОЛЬ` на реальный пароль от PostgreSQL!):
   ```powershell
   Scaffold-DbContext "Server=localhost;Database=auto_repair_db;Username=postgres;Password=ВАШ_ПАРОЛЬ;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Context AutoRepairDbContext
   ```

3. Нажмите **Enter** и подождите, пока выполнится команда (может занять 10-30 секунд)
   - Вы увидите сообщения о создании файлов
   - В конце должно быть: "Build succeeded" или "Сборка успешно завершена"

4. Проверьте в **Обозревателе решений** (Solution Explorer, справа), что в папке `Models` появились файлы:
   - `AutoRepairDbContext.cs` (контекст базы данных)
   - `User.cs`, `Client.cs`, `Vehicle.cs`, `Request.cs` и т.д. (модели таблиц)

   Если папка `Models` не видна, нажмите на стрелку рядом с проектом, чтобы развернуть дерево.

#### Шаг 2.4: Активация контекста в Program.cs
1. В **Обозревателе решений** (Solution Explorer, справа) откройте файл `Program.cs`
   - Дважды кликните на файл `Program.cs`

2. Найдите закомментированные строки (они начинаются с `//`):
   ```csharp
   // builder.Services.AddDbContext<AutoRepair.Models.YourContext>(options =>
   //     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. Раскомментируйте и обновите (уберите `//` и замените `YourContext` на `AutoRepairDbContext`):
   ```csharp
   builder.Services.AddDbContext<AutoRepair.Models.AutoRepairDbContext>(options =>
       options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

4. Сохраните файл: **Файл** → **Сохранить** или нажмите **Ctrl+S**

#### Шаг 2.5: Компиляция проекта
1. Нажмите **Shift+Ctrl+B**
   - Или в меню: **Сборка** (Build) → **Собрать решение** (Build Solution)

2. Внизу в окне **Вывод** (Output) должно быть:
   - `Build succeeded` или `Сборка успешно завершена`
   - `Предупреждений: 0`
   - `Ошибок: 0`

3. Если есть ошибки:
   - Посмотрите в окне **Список ошибок** (Error List, обычно внизу)
   - Прочитайте сообщение об ошибке
   - Обычные проблемы:
     - Неправильный пароль в строке подключения
     - База данных не создана
     - Модели не созданы (нужно выполнить Scaffold-DbContext)

---

### ЭТАП 3: Создание страниц для работы с данными

#### Шаг 3.1: Создание страницы для Клиентов (Clients)

1. В **Обозревателе решений** (Solution Explorer, справа) найдите папку `Pages`

2. Правой кнопкой на папку `Pages` → **Добавить** (Add) → **Новая папка** (New Folder)

3. Назовите папку: `Clients` и нажмите **Enter**

4. Правой кнопкой на папку `Clients` → **Добавить** (Add) → **Страница Razor...** (Razor Page...)

5. В диалоговом окне:
   - Выберите: **Страницы Razor с использованием Entity Framework (CRUD)**
     (Razor Pages using Entity Framework (CRUD))
   - Нажмите **Добавить** (Add)

6. В следующем окне "Добавление шаблонов":
   - **Класс модели** (Model class): выберите `Client` (AutoRepair.Models)
     - Если не видите, разверните список и найдите `AutoRepair.Models.Client`
   - **Класс контекста данных** (Data context class): выберите `AutoRepairDbContext` (AutoRepair.Models)
   - Нажмите **Добавить** (Add)

7. Visual Studio автоматически создаст файлы:
   - `Pages/Clients/Index.cshtml` - список клиентов
   - `Pages/Clients/Create.cshtml` - создание нового клиента
   - `Pages/Clients/Edit.cshtml` - редактирование клиента
   - `Pages/Clients/Delete.cshtml` - удаление клиента
   - И соответствующие `.cs` файлы с кодом (Index.cshtml.cs, Create.cshtml.cs и т.д.)

#### Шаг 3.2: Создание страниц для других таблиц

Повторите шаг 3.1 для следующих таблиц (создайте папки и страницы):
- **Vehicles** (автомобили)
- **Requests** (заявки)
- **Orders** (заказы)
- **Parts** (запчасти)
- **ServiceTypes** (типы услуг)
- **Masters** (мастера)

**Важно:** Не создавайте страницы для связующих таблиц:
- `OrderServices`
- `OrderParts`
- `PartOrders`

#### Шаг 3.3: Проверка созданных страниц
1. Скомпилируйте проект (Shift+Ctrl+B)
2. Запустите проект (F5)
3. В браузере перейдите на:
   - `https://localhost:XXXX/Clients` - список клиентов
   - `https://localhost:XXXX/Vehicles` - список автомобилей
   - И т.д.

---

### ЭТАП 4: Добавление валидации данных

#### Шаг 4.1: Добавление атрибутов валидации к моделям

1. Откройте файл модели, например `Models/Client.cs`
2. Добавьте в начало файла:
   ```csharp
   using System.ComponentModel.DataAnnotations;
   ```
3. Добавьте атрибуты к свойствам:
   ```csharp
   [Required(ErrorMessage = "Поле обязательно для заполнения")]
   [StringLength(255, ErrorMessage = "Максимальная длина 255 символов")]
   public string Address { get; set; }
   ```

**Примеры атрибутов:**
- `[Required]` - поле обязательно
- `[StringLength(100)]` - максимальная длина строки
- `[Range(1900, 2100)]` - диапазон для чисел
- `[EmailAddress]` - проверка email
- `[Phone]` - проверка телефона

#### Шаг 4.2: Проверка валидации
1. Запустите проект (F5)
2. Перейдите на страницу создания клиента
3. Попробуйте создать клиента без обязательных полей
4. Должны появиться сообщения об ошибках

---

### ЭТАП 5: Настройка навигации и главной страницы

#### Шаг 5.1: Обновление главной страницы

1. Откройте `Pages/Index.cshtml`
2. Добавьте ссылки на основные страницы:
   ```html
   <div class="row">
       <div class="col-md-4">
           <h2>Клиенты</h2>
           <p><a class="btn btn-primary" href="/Clients">Управление клиентами</a></p>
       </div>
       <div class="col-md-4">
           <h2>Заявки</h2>
           <p><a class="btn btn-primary" href="/Requests">Просмотр заявок</a></p>
       </div>
       <div class="col-md-4">
           <h2>Заказы</h2>
           <p><a class="btn btn-primary" href="/Orders">Управление заказами</a></p>
       </div>
   </div>
   ```

#### Шаг 5.2: Обновление меню навигации

1. Откройте `Pages/Shared/_Layout.cshtml`
2. Найдите секцию с меню (обычно `<nav>` или `<ul class="navbar-nav">`)
3. Добавьте пункты меню:
   ```html
   <li class="nav-item">
       <a class="nav-link" href="/Clients">Клиенты</a>
   </li>
   <li class="nav-item">
       <a class="nav-link" href="/Requests">Заявки</a>
   </li>
   <li class="nav-item">
       <a class="nav-link" href="/Orders">Заказы</a>
   </li>
   ```

---

### ЭТАП 6: Добавление бизнес-логики

#### Шаг 6.1: Создание страницы для создания заявки клиентом

1. Создайте папку `Pages/Requests`
2. Создайте файл `Pages/Requests/Create.cshtml.cs`:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using Microsoft.AspNetCore.Mvc.RazorPages;
   using AutoRepair.Models;

   namespace AutoRepair.Pages.Requests
   {
       public class CreateModel : PageModel
       {
           private readonly AutoRepairDbContext _context;

           public CreateModel(AutoRepairDbContext context)
           {
               _context = context;
           }

           [BindProperty]
           public Request Request { get; set; }

           public IActionResult OnGet()
           {
               return Page();
           }

           public async Task<IActionResult> OnPostAsync()
           {
               if (!ModelState.IsValid)
               {
                   return Page();
               }

               _context.Requests.Add(Request);
               await _context.SaveChangesAsync();

               return RedirectToPage("./Index");
           }
       }
   }
   ```

3. Создайте файл `Pages/Requests/Create.cshtml` с формой

#### Шаг 6.2: Добавление логики назначения мастера

В файле `Pages/Orders/Edit.cshtml.cs` добавьте логику выбора мастера из списка доступных.

---

## 🛠️ Полезные советы по работе в Visual Studio

### Горячие клавиши:
- **F5** - Запустить проект
- **Shift+F5** - Остановить проект
- **Shift+Ctrl+B** - Скомпилировать проект
- **Ctrl+K, Ctrl+D** - Форматировать код
- **Ctrl+.** - Показать подсказки (Quick Actions)
- **F12** - Перейти к определению
- **Ctrl+Shift+F** - Найти во всех файлах

### Окна Visual Studio:
- **Solution Explorer** (справа) - структура проекта
- **Error List** (внизу) - список ошибок
- **Output** (внизу) - вывод компиляции
- **Package Manager Console** - для команд NuGet

### Отладка:
1. Поставьте точку останова (клик слева от номера строки)
2. Запустите проект (F5)
3. Выполните действие, которое приведет к этой строке
4. Visual Studio остановится, и вы сможете посмотреть значения переменных

---

## 📝 Структура файлов проекта

```
AutoRepair/
├── Pages/                    # Razor Pages (страницы сайта)
│   ├── Index.cshtml          # Главная страница
│   ├── Clients/              # Страницы для работы с клиентами
│   │   ├── Index.cshtml      # Список клиентов
│   │   ├── Create.cshtml     # Создание клиента
│   │   ├── Edit.cshtml       # Редактирование
│   │   └── Delete.cshtml      # Удаление
│   ├── Requests/             # Страницы для заявок
│   └── Orders/               # Страницы для заказов
├── Models/                   # Модели данных (из БД)
│   ├── AutoRepairDbContext.cs # Контекст БД
│   ├── Client.cs             # Модель клиента
│   ├── Vehicle.cs            # Модель автомобиля
│   └── ...
├── wwwroot/                  # Статические файлы (CSS, JS, изображения)
├── Program.cs                # Точка входа приложения
└── appsettings.json          # Настройки (строка подключения к БД)
```

---

## ❓ Частые вопросы

### Q: Где писать код?
**A:** В Visual Studio! Открываете файл `.cs` или `.cshtml` и пишете код.

### Q: Как запустить проект?
**A:** Нажмите F5 в Visual Studio, откроется браузер с вашим приложением.

### Q: Где хранятся данные?
**A:** В базе данных PostgreSQL. Данные сохраняются через Entity Framework.

### Q: Как добавить новую страницу?
**A:** Правой кнопкой на папку `Pages` → Add → Razor Page

### Q: Как изменить внешний вид?
**A:** Редактируйте файлы `.cshtml` (HTML) и `wwwroot/css/site.css` (стили)

### Q: Что делать при ошибках?
**A:**
1. Посмотрите в окно **Error List** (внизу Visual Studio)
2. Прочитайте сообщение об ошибке
3. Исправьте код
4. Скомпилируйте снова (Shift+Ctrl+B)

---

## 🎯 Следующие шаги после базовой настройки

1. ✅ Создайте все необходимые страницы
2. ✅ Добавьте валидацию данных
3. ✅ Настройте навигацию
4. ✅ Добавьте авторизацию (если нужно)
5. ✅ Создайте отчеты
6. ✅ Протестируйте все функции

---

**Удачи в разработке! 🚀**
