-- Создание базы данных для системы автоматизации автомастерской
-- PostgreSQL

-- Создание базы данных (выполните в отдельном подключении к PostgreSQL)
-- CREATE DATABASE auto_repair_db;

-- Таблица пользователей системы (клиенты, администраторы, мастера)
CREATE TABLE IF NOT EXISTS Users (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(255) NOT NULL,
    Phone VARCHAR(20),
    Role VARCHAR(50) NOT NULL CHECK (Role IN ('Client', 'Admin', 'Master')),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN DEFAULT TRUE
);

-- Таблица клиентов (расширенная информация)
CREATE TABLE IF NOT EXISTS Clients (
    Id SERIAL PRIMARY KEY,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    Address TEXT,
    Notes TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица автомобилей
CREATE TABLE IF NOT EXISTS Vehicles (
    Id SERIAL PRIMARY KEY,
    ClientId INTEGER NOT NULL REFERENCES Clients(Id) ON DELETE CASCADE,
    Brand VARCHAR(100) NOT NULL,
    Model VARCHAR(100) NOT NULL,
    Year INTEGER,
    LicensePlate VARCHAR(20) NOT NULL UNIQUE,
    VIN VARCHAR(50),
    Mileage INTEGER,
    Color VARCHAR(50),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица мастеров
CREATE TABLE IF NOT EXISTS Masters (
    Id SERIAL PRIMARY KEY,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    Specialization VARCHAR(255),
    ExperienceYears INTEGER,
    IsAvailable BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица типов работ/услуг
CREATE TABLE IF NOT EXISTS ServiceTypes (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description TEXT,
    BasePrice DECIMAL(10, 2),
    EstimatedDuration INTEGER, -- в минутах
    IsActive BOOLEAN DEFAULT TRUE
);

-- Таблица запчастей (склад)
CREATE TABLE IF NOT EXISTS Parts (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    PartNumber VARCHAR(100),
    Manufacturer VARCHAR(100),
    Price DECIMAL(10, 2) NOT NULL,
    QuantityInStock INTEGER DEFAULT 0,
    MinimumQuantity INTEGER DEFAULT 0, -- минимальный остаток для заказа
    Unit VARCHAR(50) DEFAULT 'шт',
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица заявок от клиентов
CREATE TABLE IF NOT EXISTS Requests (
    Id SERIAL PRIMARY KEY,
    ClientId INTEGER NOT NULL REFERENCES Clients(Id) ON DELETE CASCADE,
    VehicleId INTEGER NOT NULL REFERENCES Vehicles(Id) ON DELETE CASCADE,
    ServiceTypeId INTEGER REFERENCES ServiceTypes(Id),
    Description TEXT NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'New' CHECK (Status IN ('New', 'Confirmed', 'InProgress', 'WaitingForParts', 'WaitingForApproval', 'Completed', 'Cancelled')),
    RequestedDate TIMESTAMP,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица заказов (создаются из заявок администратором)
CREATE TABLE IF NOT EXISTS Orders (
    Id SERIAL PRIMARY KEY,
    RequestId INTEGER NOT NULL REFERENCES Requests(Id) ON DELETE CASCADE,
    MasterId INTEGER REFERENCES Masters(Id),
    Status VARCHAR(50) NOT NULL DEFAULT 'Created' CHECK (Status IN ('Created', 'InProgress', 'WaitingForParts', 'WaitingForApproval', 'Completed', 'Cancelled')),
    TotalPrice DECIMAL(10, 2),
    StartDate TIMESTAMP,
    EndDate TIMESTAMP,
    ScheduledDate TIMESTAMP, -- запланированная дата начала работ
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    Notes TEXT
);

-- Таблица работ в заказе
CREATE TABLE IF NOT EXISTS OrderServices (
    Id SERIAL PRIMARY KEY,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    ServiceTypeId INTEGER NOT NULL REFERENCES ServiceTypes(Id),
    Quantity INTEGER DEFAULT 1,
    UnitPrice DECIMAL(10, 2),
    TotalPrice DECIMAL(10, 2),
    Status VARCHAR(50) DEFAULT 'Planned' CHECK (Status IN ('Planned', 'InProgress', 'Completed', 'Cancelled')),
    Notes TEXT
);

-- Таблица использованных запчастей в заказе
CREATE TABLE IF NOT EXISTS OrderParts (
    Id SERIAL PRIMARY KEY,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    PartId INTEGER NOT NULL REFERENCES Parts(Id),
    Quantity INTEGER NOT NULL,
    UnitPrice DECIMAL(10, 2) NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    UsedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица заказов запчастей (для пополнения склада)
CREATE TABLE IF NOT EXISTS PartOrders (
    Id SERIAL PRIMARY KEY,
    PartId INTEGER NOT NULL REFERENCES Parts(Id),
    Quantity INTEGER NOT NULL,
    UnitPrice DECIMAL(10, 2),
    Status VARCHAR(50) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Ordered', 'Received', 'Cancelled')),
    OrderedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ReceivedAt TIMESTAMP,
    Supplier VARCHAR(255),
    Notes TEXT
);

-- Таблица уведомлений
CREATE TABLE IF NOT EXISTS Notifications (
    Id SERIAL PRIMARY KEY,
    UserId INTEGER NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    OrderId INTEGER REFERENCES Orders(Id) ON DELETE CASCADE,
    Type VARCHAR(50) NOT NULL CHECK (Type IN ('OrderCreated', 'OrderStatusChanged', 'PartsNeeded', 'ApprovalRequired', 'OrderCompleted')),
    Title VARCHAR(255) NOT NULL,
    Message TEXT NOT NULL,
    IsRead BOOLEAN DEFAULT FALSE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица истории обслуживания
CREATE TABLE IF NOT EXISTS ServiceHistory (
    Id SERIAL PRIMARY KEY,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    VehicleId INTEGER NOT NULL REFERENCES Vehicles(Id) ON DELETE CASCADE,
    ServiceDate TIMESTAMP NOT NULL,
    ServiceTypeId INTEGER REFERENCES ServiceTypes(Id),
    MasterId INTEGER REFERENCES Masters(Id),
    TotalCost DECIMAL(10, 2),
    Notes TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица технических осмотров (из диаграммы)
CREATE TABLE IF NOT EXISTS TechnicalInspections (
    Id SERIAL PRIMARY KEY,
    RequestId INTEGER NOT NULL REFERENCES Requests(Id) ON DELETE CASCADE,
    OrderId INTEGER REFERENCES Orders(Id) ON DELETE CASCADE,
    MasterId INTEGER REFERENCES Masters(Id),
    InspectionDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    InspectionResult TEXT NOT NULL,
    AdditionalProblemsFound BOOLEAN DEFAULT FALSE,
    Status VARCHAR(50) DEFAULT 'Completed' CHECK (Status IN ('InProgress', 'Completed', 'Cancelled')),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица дополнительных работ (из диаграммы)
CREATE TABLE IF NOT EXISTS AdditionalWorks (
    Id SERIAL PRIMARY KEY,
    TechnicalInspectionId INTEGER NOT NULL REFERENCES TechnicalInspections(Id) ON DELETE CASCADE,
    ServiceTypeId INTEGER NOT NULL REFERENCES ServiceTypes(Id),
    Description TEXT NOT NULL,
    EstimatedPrice DECIMAL(10, 2),
    ClientApproved BOOLEAN DEFAULT FALSE,
    ClientApprovalDate TIMESTAMP,
    RequestUpdated BOOLEAN DEFAULT FALSE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица актов приема-передачи (из диаграммы)
CREATE TABLE IF NOT EXISTS AcceptanceTransferActs (
    Id SERIAL PRIMARY KEY,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    ClientId INTEGER NOT NULL REFERENCES Clients(Id) ON DELETE CASCADE,
    VehicleId INTEGER NOT NULL REFERENCES Vehicles(Id) ON DELETE CASCADE,
    ActDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ClientSignature VARCHAR(255), -- путь к файлу подписи или текст подписи
    AdministratorSignature VARCHAR(255),
    FinalReport TEXT, -- итоговый отчет
    TotalAmount DECIMAL(10, 2) NOT NULL,
    PaymentStatus VARCHAR(50) DEFAULT 'Pending' CHECK (PaymentStatus IN ('Pending', 'Paid', 'Partial')),
    PaymentDate TIMESTAMP,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Таблица расписания мастеров (для записи на конкретное время)
CREATE TABLE IF NOT EXISTS MasterSchedule (
    Id SERIAL PRIMARY KEY,
    MasterId INTEGER NOT NULL REFERENCES Masters(Id) ON DELETE CASCADE,
    ScheduledDate TIMESTAMP NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    OrderId INTEGER REFERENCES Orders(Id) ON DELETE SET NULL,
    IsAvailable BOOLEAN DEFAULT TRUE,
    Notes TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(MasterId, ScheduledDate, StartTime)
);

-- Индексы для улучшения производительности
CREATE INDEX IF NOT EXISTS idx_requests_client ON Requests(ClientId);
CREATE INDEX IF NOT EXISTS idx_requests_vehicle ON Requests(VehicleId);
CREATE INDEX IF NOT EXISTS idx_requests_status ON Requests(Status);
CREATE INDEX IF NOT EXISTS idx_orders_master ON Orders(MasterId);
CREATE INDEX IF NOT EXISTS idx_orders_status ON Orders(Status);
CREATE INDEX IF NOT EXISTS idx_orders_scheduled_date ON Orders(ScheduledDate);
CREATE INDEX IF NOT EXISTS idx_parts_stock ON Parts(QuantityInStock);
CREATE INDEX IF NOT EXISTS idx_notifications_user ON Notifications(UserId);
CREATE INDEX IF NOT EXISTS idx_notifications_read ON Notifications(IsRead);
CREATE INDEX IF NOT EXISTS idx_technical_inspections_request ON TechnicalInspections(RequestId);
CREATE INDEX IF NOT EXISTS idx_technical_inspections_order ON TechnicalInspections(OrderId);
CREATE INDEX IF NOT EXISTS idx_additional_works_inspection ON AdditionalWorks(TechnicalInspectionId);
CREATE INDEX IF NOT EXISTS idx_acceptance_acts_order ON AcceptanceTransferActs(OrderId);
CREATE INDEX IF NOT EXISTS idx_master_schedule_master ON MasterSchedule(MasterId);
CREATE INDEX IF NOT EXISTS idx_master_schedule_date ON MasterSchedule(ScheduledDate);

-- Комментарии к таблицам
COMMENT ON TABLE Users IS 'Пользователи системы (клиенты, администраторы, мастера)';
COMMENT ON TABLE Clients IS 'Информация о клиентах';
COMMENT ON TABLE Vehicles IS 'Автомобили клиентов';
COMMENT ON TABLE Masters IS 'Мастера автосервиса';
COMMENT ON TABLE ServiceTypes IS 'Типы услуг/работ';
COMMENT ON TABLE Parts IS 'Запчасти на складе';
COMMENT ON TABLE Requests IS 'Заявки от клиентов на ремонт';
COMMENT ON TABLE Orders IS 'Заказы на выполнение работ';
COMMENT ON TABLE OrderServices IS 'Работы в заказе';
COMMENT ON TABLE OrderParts IS 'Использованные запчасти в заказе';
COMMENT ON TABLE PartOrders IS 'Заказы на пополнение склада';
COMMENT ON TABLE Notifications IS 'Уведомления пользователей';
COMMENT ON TABLE ServiceHistory IS 'История обслуживания автомобилей';
COMMENT ON TABLE TechnicalInspections IS 'Технические осмотры автомобилей (из диаграммы)';
COMMENT ON TABLE AdditionalWorks IS 'Дополнительные работы, выявленные при осмотре (из диаграммы)';
COMMENT ON TABLE AcceptanceTransferActs IS 'Акты приема-передачи автомобилей (из диаграммы)';
COMMENT ON TABLE MasterSchedule IS 'Расписание мастеров для записи на конкретное время';
