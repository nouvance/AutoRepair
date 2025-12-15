-- Бизнес-логика на уровне СУБД (PostgreSQL)
-- Выполните этот файл после database_schema.sql

-- =========================================
-- 1) Триггер: списание запчастей при добавлении OrderParts
--    и автоформирование заявки на пополнение, если ниже минимума
-- =========================================

CREATE OR REPLACE FUNCTION trg_orderparts_after_insert()
RETURNS TRIGGER AS
$$
DECLARE
    v_stock INTEGER;
    v_min INTEGER;
BEGIN
    -- Списываем со склада
    UPDATE parts
    SET quantityinstock = COALESCE(quantityinstock, 0) - NEW.quantity
    WHERE id = NEW.partid;

    -- Проверяем остаток
    SELECT COALESCE(quantityinstock, 0), COALESCE(minimumquantity, 0)
      INTO v_stock, v_min
      FROM parts
     WHERE id = NEW.partid;

    -- Если ушли ниже минимума — создаем заказ на пополнение
    IF v_stock < v_min THEN
        INSERT INTO partorders (partid, quantity, unitprice, status, notes)
        VALUES (NEW.partid, GREATEST(v_min * 2, NEW.quantity), NEW.unitprice, 'Pending',
                'Авто-заказ: остаток ниже минимума после использования в заказе ' || NEW.orderid);
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_orderparts_ai ON orderparts;
CREATE TRIGGER trg_orderparts_ai
AFTER INSERT ON orderparts
FOR EACH ROW
EXECUTE FUNCTION trg_orderparts_after_insert();

-- =========================================
-- 2) Триггер: при завершении заказа пишем в ServiceHistory
-- =========================================

CREATE OR REPLACE FUNCTION trg_orders_after_update()
RETURNS TRIGGER AS
$$
BEGIN
    -- Если статус стал Completed
    IF NEW.status = 'Completed' AND (OLD.status IS DISTINCT FROM NEW.status) THEN
        -- Фиксируем в истории обслуживания
        INSERT INTO servicehistory (orderid, vehicleid, servicedate, masterid, totalcost, notes)
        VALUES (
            NEW.id,
            (SELECT vehicleid FROM requests WHERE id = NEW.requestid),
            COALESCE(NEW.enddate, CURRENT_TIMESTAMP),
            NEW.masterid,
            NEW.totalprice,
            NEW.notes
        );
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_orders_au ON orders;
CREATE TRIGGER trg_orders_au
AFTER UPDATE ON orders
FOR EACH ROW
EXECUTE FUNCTION trg_orders_after_update();

-- =========================================
-- 3) Процедура: пересчет стоимости заказа (услуги + запчасти)
--    Можно вызывать из приложения или вручную.
-- =========================================

CREATE OR REPLACE FUNCTION recalc_order_total(p_order_id INT)
RETURNS NUMERIC AS
$$
DECLARE
    v_services_total NUMERIC := 0;
    v_parts_total NUMERIC := 0;
BEGIN
    SELECT COALESCE(SUM(totalprice),0) INTO v_services_total
      FROM orderservices
     WHERE orderid = p_order_id;

    SELECT COALESCE(SUM(totalprice),0) INTO v_parts_total
      FROM orderparts
     WHERE orderid = p_order_id;

    UPDATE orders
       SET totalprice = v_services_total + v_parts_total,
           updatedat  = CURRENT_TIMESTAMP
     WHERE id = p_order_id;

    RETURN v_services_total + v_parts_total;
END;
$$ LANGUAGE plpgsql;

-- =========================================
-- 4) Ограничение статусов (опционально через CHECK, но оставим справочно)
--    Если нужно ужесточить: добавить CHECK с перечнем статусов.
-- =========================================
-- ALTER TABLE "Orders"
--   ADD CONSTRAINT ck_orders_status CHECK ("Status" IN ('Created','InProgress','WaitingForParts','WaitingForApproval','Completed','Cancelled'));

-- ALTER TABLE "Requests"
--   ADD CONSTRAINT ck_requests_status CHECK ("Status" IN ('New','Confirmed','InProgress','WaitingForParts','WaitingForApproval','Completed','Cancelled'));

-- =========================================
-- 5) Права (пример, если нужно создать пользователя приложения)
-- =========================================
-- CREATE USER app_user WITH PASSWORD 'strong_password';
-- GRANT CONNECT ON DATABASE auto_repair_db TO app_user;
-- GRANT USAGE ON SCHEMA public TO app_user;
-- GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO app_user;
-- ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO app_user;
