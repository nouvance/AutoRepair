-- Тестовые данные для auto_repair_db (детерминированные вставки)
-- Выполнять после database_schema.sql и db_logic.sql
-- При необходимости очистить данные перед вставкой:
-- TRUNCATE orderparts, orderservices, orders, requests, vehicles, clients, masters, parts, servicetypes, users RESTART IDENTITY CASCADE;

WITH ins_users AS (
    INSERT INTO users (username, email, passwordhash, fullname, phone, role, isactive, createdat) VALUES
    ('admin',    'admin@autorepair.com',   'hashed_password_here', 'Администратор Системы',   '+7 (999) 123-45-67', 'Admin',  true, NOW()),
    ('master1',  'master1@autorepair.com', 'hashed_password_here', 'Иванов Иван Иванович',    '+7 (999) 234-56-78', 'Master', true, NOW()),
    ('master2',  'master2@autorepair.com', 'hashed_password_here', 'Петров Петр Петрович',    '+7 (999) 345-67-89', 'Master', true, NOW()),
    ('client1',  'client1@example.com',    'hashed_password_here', 'Сидоров Сидор Сидорович', '+7 (999) 456-78-90', 'Client', true, NOW()),
    ('client2',  'client2@example.com',    'hashed_password_here', 'Кузнецов Кузьма Кузьмич', '+7 (999) 567-89-01', 'Client', true, NOW()),
    ('client3',  'client3@example.com',    'hashed_password_here', 'Орлов Олег Олегович',     '+7 (999) 678-90-12', 'Client', true, NOW()),
    ('client4',  'client4@example.com',    'hashed_password_here', 'Новиков Никита Никитович','+7 (999) 789-01-23', 'Client', true, NOW()),
    ('client_free', 'clientfree@example.com','hashed_password_here','Свободный Клиент',       '+7 (999) 888-00-00', 'Client', true, NOW())
    ON CONFLICT (username) DO NOTHING
    RETURNING id, username
),
ids AS (
    SELECT
        (SELECT id FROM users WHERE username='admin')      AS admin_id,
        (SELECT id FROM users WHERE username='master1')    AS master1_id,
        (SELECT id FROM users WHERE username='master2')    AS master2_id,
        (SELECT id FROM users WHERE username='client1')    AS client1_uid,
        (SELECT id FROM users WHERE username='client2')    AS client2_uid,
        (SELECT id FROM users WHERE username='client3')    AS client3_uid,
        (SELECT id FROM users WHERE username='client4')    AS client4_uid,
        (SELECT id FROM users WHERE username='client_free')AS client_free_uid
)
INSERT INTO masters (userid, specialization, experienceyears, isavailable, createdat)
SELECT master1_id, 'Двигатель, трансмиссия', 10, true, NOW() FROM ids
UNION ALL
SELECT master2_id, 'Кузов, покраска', 8, true, NOW() FROM ids
ON CONFLICT DO NOTHING;

WITH ids AS (
    SELECT
        (SELECT id FROM users WHERE username='client1')    AS client1_uid,
        (SELECT id FROM users WHERE username='client2')    AS client2_uid,
        (SELECT id FROM users WHERE username='client3')    AS client3_uid,
        (SELECT id FROM users WHERE username='client4')    AS client4_uid
)
INSERT INTO clients (userid, address, notes, createdat)
SELECT client1_uid, 'г. Москва, ул. Примерная, д.1', 'Постоянный клиент', NOW() FROM ids
UNION ALL
SELECT client2_uid, 'г. Москва, ул. Тестовая, д.2', 'Новый клиент', NOW() FROM ids
UNION ALL
SELECT client3_uid, 'г. Москва, ул. Лесная, д.3', 'VIP', NOW() FROM ids
UNION ALL
SELECT client4_uid, 'г. Москва, ул. Полярная, д.4', 'Есть корпоративные скидки', NOW() FROM ids
ON CONFLICT DO NOTHING;

INSERT INTO servicetypes (name, description, baseprice, estimatedduration, isactive) VALUES
('Диагностика', 'Компьютерная диагностика', 2000, 60, true),
('Замена масла', 'Масло + фильтр', 1500, 30, true),
('Ремонт двигателя', 'Работы по ДВС', 15000, 240, true),
('Тормозные колодки', 'Передние/задние', 3000, 60, true),
('Кузовной ремонт', 'Элементы кузова', 20000, 480, true),
('Покраска', 'Покраска элементов', 15000, 360, true)
ON CONFLICT (name) DO NOTHING;

INSERT INTO parts (name, partnumber, manufacturer, price, quantityinstock, minimumquantity, unit, isactive, createdat) VALUES
('Масло 5W-30', 'OIL-5W30-001', 'Castrol', 2500, 12, 5, 'л', true, NOW()),
('Фильтр масляный', 'FILTER-OIL-001', 'MANN', 800, 15, 3, 'шт', true, NOW()),
('Тормозные колодки передние', 'BRAKE-PAD-F-001', 'Brembo', 4500, 6, 4, 'компл', true, NOW()),
('Тормозные колодки задние', 'BRAKE-PAD-R-001', 'Brembo', 3500, 5, 4, 'компл', true, NOW()),
('Свечи зажигания', 'SPARK-PLUG-001', 'NGK', 1200, 24, 6, 'шт', true, NOW()),
('Аккумулятор 60Ah', 'BATTERY-60AH', 'Varta', 8000, 3, 2, 'шт', true, NOW())
ON CONFLICT (partnumber) DO NOTHING;

WITH cte_clients AS (
    SELECT
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 0) AS c1,
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 1) AS c2,
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 2) AS c3,
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 3) AS c4
)
INSERT INTO vehicles (clientid, brand, model, year, licenseplate, vin, mileage, color, createdat)
SELECT c1, 'Toyota', 'Camry', 2020, 'A123AA77', 'JT2BF28K0X0123456', 50000, 'Черный', NOW() FROM cte_clients
UNION ALL
SELECT c1, 'Honda', 'Civic', 2018, 'B234BB77', '19XFC2F59KE123456', 75000, 'Белый', NOW() FROM cte_clients
UNION ALL
SELECT c2, 'BMW', 'X5', 2021, 'C345CC77', 'WBAFR9C50DD123456', 30000, 'Серебристый', NOW() FROM cte_clients
UNION ALL
SELECT c3, 'Audi', 'A4', 2019, 'D456DD77', 'WAUZZZ8K0AA123456', 40000, 'Серый', NOW() FROM cte_clients
ON CONFLICT (licenseplate) DO NOTHING;

WITH ids AS (
    SELECT
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 0) AS c1,
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 1) AS c2,
        (SELECT id FROM clients ORDER BY id LIMIT 1 OFFSET 2) AS c3,
        (SELECT id FROM vehicles ORDER BY id LIMIT 1 OFFSET 0) AS v1,
        (SELECT id FROM vehicles ORDER BY id LIMIT 1 OFFSET 1) AS v2,
        (SELECT id FROM vehicles ORDER BY id LIMIT 1 OFFSET 2) AS v3,
        (SELECT id FROM vehicles ORDER BY id LIMIT 1 OFFSET 3) AS v4,
        (SELECT id FROM servicetypes WHERE name='Диагностика'      LIMIT 1) AS st_diag,
        (SELECT id FROM servicetypes WHERE name='Замена масла'     LIMIT 1) AS st_oil,
        (SELECT id FROM servicetypes WHERE name='Тормозные колодки' LIMIT 1) AS st_brake,
        (SELECT id FROM servicetypes WHERE name='Кузовной ремонт'  LIMIT 1) AS st_body
)
INSERT INTO requests (clientid, vehicleid, servicetypeid, description, status, requesteddate, createdat, updatedat)
SELECT c1, v1, st_diag,  'Стук в двигателе',         'Confirmed',         NOW() + INTERVAL '1 day', NOW(), NOW() FROM ids
UNION ALL
SELECT c1, v2, st_oil,   'Плановая замена масла',    'New',               NOW() + INTERVAL '2 day', NOW(), NOW() FROM ids
UNION ALL
SELECT c2, v3, st_brake, 'Скрипят тормоза',          'InProgress',        NOW() - INTERVAL '1 day', NOW(), NOW() FROM ids
UNION ALL
SELECT c3, v4, st_body,  'Царапина на двери',        'WaitingForApproval',NOW() + INTERVAL '3 day', NOW(), NOW() FROM ids
ON CONFLICT DO NOTHING;

WITH ids AS (
    SELECT
        (SELECT id FROM requests ORDER BY id LIMIT 1 OFFSET 0) AS r1,
        (SELECT id FROM requests ORDER BY id LIMIT 1 OFFSET 1) AS r2,
        (SELECT id FROM requests ORDER BY id LIMIT 1 OFFSET 2) AS r3,
        (SELECT id FROM requests ORDER BY id LIMIT 1 OFFSET 3) AS r4,
        (SELECT id FROM masters ORDER BY id LIMIT 1 OFFSET 0) AS m1,
        (SELECT id FROM masters ORDER BY id LIMIT 1 OFFSET 1) AS m2
)
INSERT INTO orders (requestid, masterid, status, totalprice, startdate, enddate, scheduleddate, createdat, updatedat, notes)
SELECT r1, m1, 'InProgress',        2000, NOW(), NULL, NOW(), NOW(), NOW(), 'Диагностика' FROM ids
UNION ALL
SELECT r3, m2, 'InProgress',        8000, NOW(), NULL, NOW(), NOW(), NOW(), 'Тормоза' FROM ids
UNION ALL
SELECT r4, m2, 'WaitingForApproval',   0, NULL, NULL, NOW() + INTERVAL '2 day', NOW(), NOW(), 'Ожидает согласования' FROM ids
ON CONFLICT DO NOTHING;

WITH ids AS (
    SELECT
        (SELECT id FROM orders ORDER BY id LIMIT 1 OFFSET 0) AS o1,
        (SELECT id FROM orders ORDER BY id LIMIT 1 OFFSET 1) AS o2,
        (SELECT id FROM servicetypes WHERE name='Диагностика'       LIMIT 1) AS st_diag,
        (SELECT id FROM servicetypes WHERE name='Тормозные колодки' LIMIT 1) AS st_brake
)
INSERT INTO orderservices (orderid, servicetypeid, quantity, unitprice, totalprice, status, notes)
SELECT o1, st_diag,  1, 2000, 2000, 'InProgress', 'Диагностика' FROM ids
UNION ALL
SELECT o2, st_brake, 1, 3000, 3000, 'InProgress', 'Передние колодки' FROM ids
ON CONFLICT DO NOTHING;

WITH ids AS (
    SELECT
        (SELECT id FROM orders ORDER BY id LIMIT 1 OFFSET 1) AS o2,
        (SELECT id FROM parts WHERE partnumber='BRAKE-PAD-F-001' LIMIT 1) AS p_f,
        (SELECT id FROM parts WHERE partnumber='BRAKE-PAD-R-001' LIMIT 1) AS p_r
)
INSERT INTO orderparts (orderid, partid, quantity, unitprice, totalprice)
SELECT o2, p_f, 3, 4500, 13500 FROM ids
UNION ALL
SELECT o2, p_r, 1, 3500, 3500 FROM ids
ON CONFLICT DO NOTHING;

-- Проверки после вставки:
-- 1) Триггер склада: в parts.quantityinstock уменьшится; если ниже минимума — появится запись в partorders.
-- 2) Триггер ServiceHistory: выполните
--    UPDATE orders SET status='Completed', enddate=NOW() WHERE id = (SELECT id FROM orders ORDER BY id LIMIT 1);
--    Должна появиться запись в servicehistory.
-- 3) Пересчет суммы заказа:
--    SELECT recalc_order_total((SELECT id FROM orders ORDER BY id LIMIT 1 OFFSET 1));
