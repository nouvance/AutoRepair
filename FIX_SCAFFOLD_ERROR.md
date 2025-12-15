# 🔧 Решение ошибки Scaffold-DbContext

## ❌ Проблема
```
System.IO.FileNotFoundException: Could not load file or assembly 'System.Runtime, Version=10.0.0.0'
```

Это происходит потому, что Visual Studio Package Manager Console использует старые инструменты.

---

## ✅ Решение 1: Использовать командную строку (РЕКОМЕНДУЕТСЯ)

### Шаг 1: Откройте командную строку или PowerShell

**НЕ в Visual Studio!** Откройте обычную командную строку Windows:
- Нажмите **Win+R**
- Введите `cmd` или `powershell`
- Нажмите **Enter**

### Шаг 2: Перейдите в папку проекта

```cmd
cd d:\projects\auto_repair
```

### Шаг 3: Установите dotnet-ef (если еще не установлен)

```cmd
dotnet tool install --global dotnet-ef --version 8.0.11
```

Если выдает ошибку, попробуйте:
```cmd
dotnet tool update --global dotnet-ef
```

### Шаг 4: Выполните Scaffold-DbContext

```cmd
dotnet ef dbcontext scaffold "Server=localhost;Database=auto_repair_db;Username=postgres;Password=nouvance;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context AutoRepairDbContext
```

**Важно:** Замените `nouvance` на ваш реальный пароль!

---

## ✅ Решение 2: Переустановить пакеты в Visual Studio

### Шаг 1: Удалить старые пакеты

1. В Visual Studio: Правой кнопкой на проект → **Управление пакетами NuGet...**
2. Вкладка **Установленные**
3. Для каждого пакета:
   - `Microsoft.EntityFrameworkCore.Design` → **Удалить**
   - `Microsoft.EntityFrameworkCore.Tools` → **Удалить**
   - `Npgsql.EntityFrameworkCore.PostgreSQL` → **Удалить**

### Шаг 2: Установить заново

1. Вкладка **Обзор** (Browse)
2. Установите пакеты по очереди:
   - Найдите `Microsoft.EntityFrameworkCore.Design`
   - Выберите версию **8.0.11**
   - Нажмите **Установить**

   Повторите для:
   - `Microsoft.EntityFrameworkCore.Tools` версии **8.0.11**
   - `Npgsql.EntityFrameworkCore.PostgreSQL` версии **8.0.11**

### Шаг 3: Закрыть и открыть Visual Studio

1. **Файл** → **Выход** (Exit)
2. Откройте Visual Studio снова
3. Откройте проект

### Шаг 4: Попробовать снова

В **Консоли диспетчера пакетов** выполните:
```powershell
Scaffold-DbContext "Server=localhost;Database=auto_repair_db;Username=postgres;Password=nouvance;Persist Security Info=True" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Context AutoRepairDbContext
```

---

## ✅ Решение 3: Использовать более старую стабильную версию

Если ничего не помогает, используйте версию 8.0.0 (самую стабильную):

1. В файле `AutoRepair.csproj` измените версии на `8.0.0`:
   ```xml
   <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
   <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
   <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.0" />
   ```

2. В Visual Studio: **Проект** → **Восстановить пакеты NuGet**

3. Попробуйте Scaffold-DbContext снова

---

## 🎯 Рекомендация

**Используйте Решение 1** (командная строка) - это самый надежный способ, который обходит проблемы Visual Studio.

После выполнения команды в командной строке, файлы моделей появятся в папке `Models` в Visual Studio автоматически.

---

## ✅ Проверка результата

После успешного выполнения команды:

1. В Visual Studio в **Обозревателе решений** обновите папку `Models` (правой кнопкой → **Обновить**)
2. Вы должны увидеть файлы:
   - `AutoRepairDbContext.cs`
   - `User.cs`
   - `Client.cs`
   - `Vehicle.cs`
   - И другие модели таблиц

---

**Попробуйте Решение 1 - оно должно сработать!** 🚀


