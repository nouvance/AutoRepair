-- Тестовые данные для разработки
-- ВНИМАНИЕ: Выполняйте только на тестовой базе данных!

-- Пользователи
INSERT INTO Users (Username, Email, PasswordHash, FullName, Phone, Role) VALUES
('admin', 'admin@autorepair.com', 'hashed_password_here', 'Администратор Системы', '+7 (999) 123-45-67', 'Admin'),
('master1', 'master1@autorepair.com', 'hashed_password_here', 'Иванов Иван Иванович', '+7 (999) 234-56-78', 'Master'),
('master2', 'master2@autorepair.com', 'hashed_password_here', 'Петров Петр Петрович', '+7 (999) 345-67-89', 'Master'),
('client1', 'client1@example.com', 'hashed_password_here', 'Сидоров Сидор Сидорович', '+7 (999) 456-78-90', 'Client'),
('client2', 'client2@example.com', 'hashed_password_here', 'Кузнецов Кузьма Кузьмич', '+7 (999) 567-89-01', 'Client');

-- Клиенты
INSERT INTO Clients (UserId, Address, Notes) VALUES
(4, 'г. Москва, ул. Примерная, д. 1', 'Постоянный клиент'),
(5, 'г. Москва, ул. Тестовая, д. 2', 'Новый клиент');

-- Автомобили
INSERT INTO Vehicles (ClientId, Brand, Model, Year, LicensePlate, VIN, Mileage, Color) VALUES
(1, 'Toyota', 'Camry', 2020, 'А123БВ777', 'JT2BF28K0X0123456', 50000, 'Черный'),
(1, 'Honda', 'Civic', 2018, 'В456ГД777', '19XFC2F59KE123456', 75000, 'Белый'),
(2, 'BMW', 'X5', 2021, 'С789ЕЖ777', 'WBAFR9C50DD123456', 30000, 'Серебристый');

-- Мастера
INSERT INTO Masters (UserId, Specialization, ExperienceYears, IsAvailable) VALUES
(2, 'Двигатель, трансмиссия', 10, TRUE),
(3, 'Кузовной ремонт, покраска', 8, TRUE);

-- Типы услуг
INSERT INTO ServiceTypes (Name, Description, BasePrice, EstimatedDuration, IsActive) VALUES
('Диагностика', 'Компьютерная диагностика автомобиля', 2000.00, 60, TRUE),
('Замена масла', 'Замена моторного масла и фильтра', 1500.00, 30, TRUE),
('Ремонт двигателя', 'Ремонт и обслуживание двигателя', 15000.00, 240, TRUE),
('Замена тормозных колодок', 'Замена передних и задних тормозных колодок', 3000.00, 60, TRUE),
('Кузовной ремонт', 'Ремонт кузовных элементов', 20000.00, 480, TRUE),
('Покраска', 'Покраска кузовных элементов', 15000.00, 360, TRUE);

-- Запчасти
INSERT INTO Parts (Name, PartNumber, Manufacturer, Price, QuantityInStock, MinimumQuantity, Unit) VALUES
('Масло моторное 5W-30', 'OIL-5W30-001', 'Castrol', 2500.00, 20, 5, 'л'),
('Фильтр масляный', 'FILTER-OIL-001', 'MANN', 800.00, 15, 3, 'шт'),
('Тормозные колодки передние', 'BRAKE-PAD-F-001', 'Brembo', 4500.00, 8, 2, 'компл'),
('Тормозные колодки задние', 'BRAKE-PAD-R-001', 'Brembo', 3500.00, 6, 2, 'компл'),
('Свечи зажигания', 'SPARK-PLUG-001', 'NGK', 1200.00, 24, 6, 'шт'),
('Аккумулятор 60Ah', 'BATTERY-60AH', 'Varta', 8000.00, 4, 1, 'шт');

-- Заявки
INSERT INTO Requests (ClientId, VehicleId, ServiceTypeId, Description, Status, RequestedDate) VALUES
(1, 1, 1, 'Проверить работу двигателя, слышен стук', 'Confirmed', '2025-12-15 10:00:00'),
(1, 2, 2, 'Плановое ТО, замена масла', 'New', '2025-12-20 14:00:00'),
(2, 3, 4, 'Замена тормозных колодок, скрипят', 'InProgress', '2025-12-14 09:00:00');

-- Заказы
INSERT INTO Orders (RequestId, MasterId, Status, TotalPrice, ScheduledDate, StartDate) VALUES
(1, 1, 'InProgress', 2000.00, '2025-12-15 10:00:00', '2025-12-15 10:00:00'),
(3, 2, 'InProgress', 8000.00, '2025-12-14 09:00:00', '2025-12-14 09:00:00');

-- Работы в заказе
INSERT INTO OrderServices (OrderId, ServiceTypeId, Quantity, UnitPrice, TotalPrice, Status) VALUES
(1, 1, 1, 2000.00, 2000.00, 'InProgress'),
(2, 4, 1, 3000.00, 3000.00, 'InProgress');

-- Использованные запчасти
INSERT INTO OrderParts (OrderId, PartId, Quantity, UnitPrice, TotalPrice) VALUES
(2, 3, 1, 4500.00, 4500.00),
(2, 4, 1, 3500.00, 3500.00);

-- Уведомления
INSERT INTO Notifications (UserId, OrderId, Type, Title, Message, IsRead) VALUES
(4, 1, 'OrderStatusChanged', 'Статус заказа изменен', 'Ваш заказ №1 принят в работу', FALSE),
(5, 2, 'OrderStatusChanged', 'Статус заказа изменен', 'Ваш заказ №2 принят в работу', FALSE);
