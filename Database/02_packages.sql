///////////////////////////
-- ============================================================================
-- File: Database/02_packages.sql
-- Project: Grocery Store (Group 9) - Complete Oracle Packages & Procedures
-- Note: Transactions (COMMIT / ROLLBACK) are managed by the ASP.NET Core layer.
-- ============================================================================

-------------------------------------------------------------------------------
-- 1. PKG_AUTH_ROLE (Roles + Auth/Users Management)
-------------------------------------------------------------------------------
CREATE OR REPLACE PACKAGE PKG_AUTH_ROLE AS
    PROCEDURE SP_ROLE_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_ROLE_GET_BY_ID(p_role_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_ROLE_CREATE(p_role_name IN VARCHAR2, p_role_id OUT NUMBER);
    PROCEDURE SP_ROLE_UPDATE(p_role_id IN NUMBER, p_role_name IN VARCHAR2, p_rows OUT NUMBER);
    PROCEDURE SP_ROLE_DELETE(p_role_id IN NUMBER, p_rows OUT NUMBER);

    PROCEDURE SP_USER_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_USER_REGISTER(
        p_role_id       IN  NUMBER,
        p_full_name     IN  VARCHAR2,
        p_email         IN  VARCHAR2,
        p_password_hash IN  VARCHAR2,
        p_phone         IN  VARCHAR2 DEFAULT NULL,
        p_user_id       OUT NUMBER
    );
    PROCEDURE SP_USER_GET_BY_EMAIL(p_email IN VARCHAR2, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_USER_GET_BY_ID(p_user_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_USER_SET_ACTIVE(p_user_id IN NUMBER, p_is_active IN NUMBER, p_rows OUT NUMBER);
    PROCEDURE SP_USER_UPDATE_PASSWORD(p_user_id IN NUMBER, p_password_hash IN VARCHAR2, p_rows OUT NUMBER);
END PKG_AUTH_ROLE;
/

CREATE OR REPLACE PACKAGE BODY PKG_AUTH_ROLE AS
    PROCEDURE SP_ROLE_GET_ALL(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT ROLE_ID, ROLE_NAME FROM ROLE ORDER BY ROLE_ID;
    END SP_ROLE_GET_ALL;

    PROCEDURE SP_ROLE_GET_BY_ID(p_role_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT ROLE_ID, ROLE_NAME FROM ROLE WHERE ROLE_ID = p_role_id;
    END SP_ROLE_GET_BY_ID;

    PROCEDURE SP_ROLE_CREATE(p_role_name IN VARCHAR2, p_role_id OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM ROLE WHERE UPPER(ROLE_NAME) = UPPER(TRIM(p_role_name));
        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20001, 'ERR_ROLE_EXISTS');
        END IF;

        INSERT INTO ROLE (ROLE_NAME) VALUES (TRIM(p_role_name))
        RETURNING ROLE_ID INTO p_role_id;
    END SP_ROLE_CREATE;

    PROCEDURE SP_ROLE_UPDATE(p_role_id IN NUMBER, p_role_name IN VARCHAR2, p_rows OUT NUMBER) IS
    BEGIN
        UPDATE ROLE SET ROLE_NAME = TRIM(p_role_name) WHERE ROLE_ID = p_role_id;
        p_rows := SQL%ROWCOUNT;
    END SP_ROLE_UPDATE;

    PROCEDURE SP_ROLE_DELETE(p_role_id IN NUMBER, p_rows OUT NUMBER) IS
        v_users_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_users_count FROM LOGIN WHERE ROLE_ID = p_role_id;
        IF v_users_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20002, 'ERR_ROLE_IN_USE');
        END IF;

        DELETE FROM ROLE WHERE ROLE_ID = p_role_id;
        p_rows := SQL%ROWCOUNT;
    END SP_ROLE_DELETE;

    PROCEDURE SP_USER_GET_ALL(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT l.USER_ID, l.ROLE_ID, r.ROLE_NAME, l.FULL_NAME, l.EMAIL, l.PHONE, l.IS_ACTIVE, l.CREATED_AT
            FROM LOGIN l
            JOIN ROLE r ON r.ROLE_ID = l.ROLE_ID
            ORDER BY l.USER_ID DESC;
    END SP_USER_GET_ALL;

    PROCEDURE SP_USER_REGISTER(
        p_role_id       IN  NUMBER,
        p_full_name     IN  VARCHAR2,
        p_email         IN  VARCHAR2,
        p_password_hash IN  VARCHAR2,
        p_phone         IN  VARCHAR2 DEFAULT NULL,
        p_user_id       OUT NUMBER
    ) IS
        v_exists NUMBER;
        v_role_exists NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_role_exists FROM ROLE WHERE ROLE_ID = p_role_id;
        IF v_role_exists = 0 THEN
            RAISE_APPLICATION_ERROR(-20003, 'ERR_INVALID_ROLE');
        END IF;

        SELECT COUNT(*) INTO v_exists FROM LOGIN WHERE LOWER(EMAIL) = LOWER(TRIM(p_email));
        IF v_exists > 0 THEN
            RAISE_APPLICATION_ERROR(-20004, 'ERR_EMAIL_EXISTS');
        END IF;

        INSERT INTO LOGIN (ROLE_ID, FULL_NAME, EMAIL, PASSWORD_HASH, PHONE, IS_ACTIVE, CREATED_AT)
        VALUES (p_role_id, TRIM(p_full_name), LOWER(TRIM(p_email)), p_password_hash, p_phone, 1, SYSTIMESTAMP)
        RETURNING USER_ID INTO p_user_id;
    END SP_USER_REGISTER;

    PROCEDURE SP_USER_GET_BY_EMAIL(p_email IN VARCHAR2, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT l.USER_ID, l.ROLE_ID, r.ROLE_NAME, l.FULL_NAME, l.EMAIL, l.PASSWORD_HASH, l.PHONE, l.IS_ACTIVE
            FROM LOGIN l
            JOIN ROLE r ON r.ROLE_ID = l.ROLE_ID
            WHERE LOWER(l.EMAIL) = LOWER(TRIM(p_email));
    END SP_USER_GET_BY_EMAIL;

    PROCEDURE SP_USER_GET_BY_ID(p_user_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT l.USER_ID, l.ROLE_ID, r.ROLE_NAME, l.FULL_NAME, l.EMAIL, l.PHONE, l.IS_ACTIVE
            FROM LOGIN l
            JOIN ROLE r ON r.ROLE_ID = l.ROLE_ID
            WHERE l.USER_ID = p_user_id;
    END SP_USER_GET_BY_ID;

    PROCEDURE SP_USER_SET_ACTIVE(p_user_id IN NUMBER, p_is_active IN NUMBER, p_rows OUT NUMBER) IS
    BEGIN
        UPDATE LOGIN SET IS_ACTIVE = p_is_active WHERE USER_ID = p_user_id;
        p_rows := SQL%ROWCOUNT;
    END SP_USER_SET_ACTIVE;

    PROCEDURE SP_USER_UPDATE_PASSWORD(p_user_id IN NUMBER, p_password_hash IN VARCHAR2, p_rows OUT NUMBER) IS
    BEGIN
        UPDATE LOGIN SET PASSWORD_HASH = p_password_hash WHERE USER_ID = p_user_id;
        p_rows := SQL%ROWCOUNT;
    END SP_USER_UPDATE_PASSWORD;
END PKG_AUTH_ROLE;
/

-------------------------------------------------------------------------------
-- 2. PKG_CATALOG (Units, Categories, Products + Stock & Nearest Expiry)
-------------------------------------------------------------------------------
CREATE OR REPLACE PACKAGE PKG_CATALOG AS
    PROCEDURE SP_UNIT_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_UNIT_CREATE(p_unit_name IN VARCHAR2, p_unit_id OUT NUMBER);

    PROCEDURE SP_CATEGORY_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_CATEGORY_CREATE(p_name IN VARCHAR2, p_description IN VARCHAR2, p_category_id OUT NUMBER);
    PROCEDURE SP_CATEGORY_UPDATE(p_category_id IN NUMBER, p_name IN VARCHAR2, p_description IN VARCHAR2, p_rows OUT NUMBER);

    PROCEDURE SP_PRODUCT_GET_CATALOG(
        p_category_id IN  NUMBER DEFAULT NULL,
        p_search      IN  VARCHAR2 DEFAULT NULL,
        p_cursor      OUT SYS_REFCURSOR,
        p_is_active   IN NUMBER DEFAULT 1
    );
    PROCEDURE SP_PRODUCT_GET_BY_ID(p_product_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_PRODUCT_CREATE(
        p_category_id IN  NUMBER,
        p_unit_id     IN  NUMBER,
        p_name        IN  VARCHAR2,
        p_description IN  VARCHAR2 DEFAULT NULL,
        p_price       IN  NUMBER,
        p_image_url   IN  VARCHAR2 DEFAULT NULL,
        p_product_id  OUT NUMBER
    );
    PROCEDURE SP_PRODUCT_UPDATE(
        p_product_id  IN  NUMBER,
        p_category_id IN  NUMBER,
        p_unit_id     IN  NUMBER,
        p_name        IN  VARCHAR2,
        p_description IN  VARCHAR2,
        p_price       IN  NUMBER,
        p_image_url   IN  VARCHAR2,
        p_is_active   IN  NUMBER,
        p_rows        OUT NUMBER
    );
END PKG_CATALOG;
/

CREATE OR REPLACE PACKAGE BODY PKG_CATALOG AS
    PROCEDURE SP_UNIT_GET_ALL(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR SELECT UNIT_ID, UNIT_NAME FROM UNIT ORDER BY UNIT_ID;
    END SP_UNIT_GET_ALL;

    PROCEDURE SP_UNIT_CREATE(p_unit_name IN VARCHAR2, p_unit_id OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM UNIT WHERE UPPER(UNIT_NAME) = UPPER(TRIM(p_unit_name));
        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20008, 'ERR_UNIT_EXISTS');
        END IF;

        INSERT INTO UNIT (UNIT_NAME) VALUES (TRIM(p_unit_name))
        RETURNING UNIT_ID INTO p_unit_id;
    END SP_UNIT_CREATE;

    PROCEDURE SP_CATEGORY_GET_ALL(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR SELECT CATEGORY_ID, NAME, DESCRIPTION FROM CATEGORY ORDER BY CATEGORY_ID;
    END SP_CATEGORY_GET_ALL;

    PROCEDURE SP_CATEGORY_CREATE(p_name IN VARCHAR2, p_description IN VARCHAR2, p_category_id OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM CATEGORY WHERE UPPER(NAME) = UPPER(TRIM(p_name));
        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20009, 'ERR_CATEGORY_EXISTS');
        END IF;

        INSERT INTO CATEGORY (NAME, DESCRIPTION)
        VALUES (TRIM(p_name), p_description)
        RETURNING CATEGORY_ID INTO p_category_id;
    END SP_CATEGORY_CREATE;

    PROCEDURE SP_CATEGORY_UPDATE(p_category_id IN NUMBER, p_name IN VARCHAR2, p_description IN VARCHAR2, p_rows OUT NUMBER) IS
    BEGIN
        UPDATE CATEGORY SET NAME = TRIM(p_name), DESCRIPTION = p_description WHERE CATEGORY_ID = p_category_id;
        p_rows := SQL%ROWCOUNT;
    END SP_CATEGORY_UPDATE;

    PROCEDURE SP_PRODUCT_GET_CATALOG(
        p_category_id IN  NUMBER DEFAULT NULL,
        p_search      IN  VARCHAR2 DEFAULT NULL,
        p_cursor      OUT SYS_REFCURSOR,
        p_is_active   IN NUMBER DEFAULT 1
    ) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT
                p.PRODUCT_ID, p.CATEGORY_ID, c.NAME AS CATEGORY_NAME,
                p.UNIT_ID, u.UNIT_NAME, p.NAME, p.DESCRIPTION, p.PRICE, p.IMAGE_URL, p.IS_ACTIVE,
                NVL((
                    SELECT SUM(b.QUANTITY)
                    FROM INVENTORYBATCH b
                    WHERE b.PRODUCT_ID = p.PRODUCT_ID
                      AND b.QUANTITY > 0
                      AND (b.EXPIRY_DATE IS NULL OR TRUNC(b.EXPIRY_DATE) >= TRUNC(SYSDATE))
                ), 0) AS AVAILABLE_QTY,
                (
                    SELECT MIN(b.EXPIRY_DATE)
                    FROM INVENTORYBATCH b
                    WHERE b.PRODUCT_ID = p.PRODUCT_ID
                      AND b.QUANTITY > 0
                      AND (b.EXPIRY_DATE IS NULL OR TRUNC(b.EXPIRY_DATE) >= TRUNC(SYSDATE))
                ) AS NEAREST_EXPIRY_DATE
            FROM PRODUCT p
            JOIN CATEGORY c ON c.CATEGORY_ID = p.CATEGORY_ID
            JOIN UNIT u ON u.UNIT_ID = p.UNIT_ID
            WHERE (p_is_active IS NULL OR p.IS_ACTIVE = p_is_active)
              AND (p_category_id IS NULL OR p.CATEGORY_ID = p_category_id)
              AND (p_search IS NULL OR LOWER(p.NAME) LIKE '%' || LOWER(TRIM(p_search)) || '%')
            ORDER BY p.PRODUCT_ID DESC;
    END SP_PRODUCT_GET_CATALOG;

    PROCEDURE SP_PRODUCT_GET_BY_ID(p_product_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT
                p.PRODUCT_ID, p.CATEGORY_ID, c.NAME AS CATEGORY_NAME,
                p.UNIT_ID, u.UNIT_NAME, p.NAME, p.DESCRIPTION, p.PRICE, p.IMAGE_URL, p.IS_ACTIVE,
                NVL((
                    SELECT SUM(b.QUANTITY)
                    FROM INVENTORYBATCH b
                    WHERE b.PRODUCT_ID = p.PRODUCT_ID
                      AND b.QUANTITY > 0
                      AND (b.EXPIRY_DATE IS NULL OR TRUNC(b.EXPIRY_DATE) >= TRUNC(SYSDATE))
                ), 0) AS AVAILABLE_QTY,
                (
                    SELECT MIN(b.EXPIRY_DATE)
                    FROM INVENTORYBATCH b
                    WHERE b.PRODUCT_ID = p.PRODUCT_ID
                      AND b.QUANTITY > 0
                      AND (b.EXPIRY_DATE IS NULL OR TRUNC(b.EXPIRY_DATE) >= TRUNC(SYSDATE))
                ) AS NEAREST_EXPIRY_DATE
            FROM PRODUCT p
            JOIN CATEGORY c ON c.CATEGORY_ID = p.CATEGORY_ID
            JOIN UNIT u ON u.UNIT_ID = p.UNIT_ID
            WHERE p.PRODUCT_ID = p_product_id;
    END SP_PRODUCT_GET_BY_ID;

    PROCEDURE SP_PRODUCT_CREATE(
        p_category_id IN  NUMBER,
        p_unit_id     IN  NUMBER,
        p_name        IN  VARCHAR2,
        p_description IN  VARCHAR2 DEFAULT NULL,
        p_price       IN  NUMBER,
        p_image_url   IN  VARCHAR2 DEFAULT NULL,
        p_product_id  OUT NUMBER
    ) IS
    BEGIN
        IF p_price <= 0 THEN
            RAISE_APPLICATION_ERROR(-20010, 'ERR_INVALID_PRICE');
        END IF;

        INSERT INTO PRODUCT (CATEGORY_ID, UNIT_ID, NAME, DESCRIPTION, PRICE, IMAGE_URL, IS_ACTIVE)
        VALUES (p_category_id, p_unit_id, TRIM(p_name), p_description, p_price, p_image_url, 1)
        RETURNING PRODUCT_ID INTO p_product_id;
    END SP_PRODUCT_CREATE;

    PROCEDURE SP_PRODUCT_UPDATE(
        p_product_id  IN  NUMBER,
        p_category_id IN  NUMBER,
        p_unit_id     IN  NUMBER,
        p_name        IN  VARCHAR2,
        p_description IN  VARCHAR2,
        p_price       IN  NUMBER,
        p_image_url   IN  VARCHAR2,
        p_is_active   IN  NUMBER,
        p_rows        OUT NUMBER
    ) IS
    BEGIN
        IF p_price <= 0 THEN
            RAISE_APPLICATION_ERROR(-20010, 'ERR_INVALID_PRICE');
        END IF;

        UPDATE PRODUCT
        SET CATEGORY_ID = p_category_id,
            UNIT_ID     = p_unit_id,
            NAME        = TRIM(p_name),
            DESCRIPTION = p_description,
            PRICE       = p_price,
            IMAGE_URL   = p_image_url,
            IS_ACTIVE   = p_is_active
        WHERE PRODUCT_ID = p_product_id;
        p_rows := SQL%ROWCOUNT;
    END SP_PRODUCT_UPDATE;
END PKG_CATALOG;
/

-------------------------------------------------------------------------------
-- 3. PKG_INVENTORY (Batches CRUD, FEFO Deduction, Expiry & Low-Stock Alerts)
-------------------------------------------------------------------------------
CREATE OR REPLACE PACKAGE PKG_INVENTORY AS
    PROCEDURE SP_BATCH_ADD(
        p_product_id  IN  NUMBER,
        p_batch_code  IN  VARCHAR2,
        p_quantity    IN  NUMBER,
        p_expiry_date IN  DATE,
        p_batch_id    OUT NUMBER
    );
    PROCEDURE SP_BATCH_UPDATE(
        p_batch_id    IN  NUMBER,
        p_quantity    IN  NUMBER,
        p_expiry_date IN  DATE,
        p_rows        OUT NUMBER
    );
    PROCEDURE SP_BATCH_DELETE(p_batch_id IN NUMBER, p_rows OUT NUMBER);
    PROCEDURE SP_BATCH_GET_BY_PRODUCT(p_product_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_DEDUCT_STOCK_FEFO(p_product_id IN NUMBER, p_qty_needed IN NUMBER);
    PROCEDURE SP_GET_ALERTS(
        p_low_stock_threshold IN NUMBER DEFAULT 10,
        p_expiry_days         IN NUMBER DEFAULT 7,
        p_cursor              OUT SYS_REFCURSOR
    );
END PKG_INVENTORY;
/

CREATE OR REPLACE PACKAGE BODY PKG_INVENTORY AS
    PROCEDURE SP_BATCH_ADD(
        p_product_id  IN  NUMBER,
        p_batch_code  IN  VARCHAR2,
        p_quantity    IN  NUMBER,
        p_expiry_date IN  DATE,
        p_batch_id    OUT NUMBER
    ) IS
    BEGIN
        IF p_quantity <= 0 THEN
            RAISE_APPLICATION_ERROR(-20020, 'ERR_INVALID_BATCH_QTY');
        END IF;

        INSERT INTO INVENTORYBATCH (PRODUCT_ID, BATCH_CODE, QUANTITY, EXPIRY_DATE, RECEIVED_AT)
        VALUES (p_product_id, TRIM(p_batch_code), p_quantity, p_expiry_date, SYSDATE)
        RETURNING BATCH_ID INTO p_batch_id;
    END SP_BATCH_ADD;

    PROCEDURE SP_BATCH_UPDATE(
        p_batch_id    IN  NUMBER,
        p_quantity    IN  NUMBER,
        p_expiry_date IN  DATE,
        p_rows        OUT NUMBER
    ) IS
    BEGIN
        IF p_quantity < 0 THEN
            RAISE_APPLICATION_ERROR(-20020, 'ERR_INVALID_BATCH_QTY');
        END IF;

        UPDATE INVENTORYBATCH
        SET QUANTITY = p_quantity,
            EXPIRY_DATE = p_expiry_date
        WHERE BATCH_ID = p_batch_id;
        p_rows := SQL%ROWCOUNT;
    END SP_BATCH_UPDATE;

    PROCEDURE SP_BATCH_DELETE(p_batch_id IN NUMBER, p_rows OUT NUMBER) IS
    BEGIN
        DELETE FROM INVENTORYBATCH WHERE BATCH_ID = p_batch_id;
        p_rows := SQL%ROWCOUNT;
    END SP_BATCH_DELETE;

    PROCEDURE SP_BATCH_GET_BY_PRODUCT(p_product_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT BATCH_ID, PRODUCT_ID, BATCH_CODE, QUANTITY, EXPIRY_DATE, RECEIVED_AT
            FROM INVENTORYBATCH
            WHERE PRODUCT_ID = p_product_id
            ORDER BY EXPIRY_DATE ASC NULLS LAST, BATCH_ID ASC;
    END SP_BATCH_GET_BY_PRODUCT;

    PROCEDURE SP_DEDUCT_STOCK_FEFO(p_product_id IN NUMBER, p_qty_needed IN NUMBER) IS
        v_remaining NUMBER := p_qty_needed;
        v_take      NUMBER;
        CURSOR c_batches IS
            SELECT BATCH_ID, QUANTITY
            FROM INVENTORYBATCH
            WHERE PRODUCT_ID = p_product_id
              AND QUANTITY > 0
              AND (EXPIRY_DATE IS NULL OR TRUNC(EXPIRY_DATE) >= TRUNC(SYSDATE))
            ORDER BY EXPIRY_DATE ASC NULLS LAST, BATCH_ID ASC
            FOR UPDATE;
    BEGIN
        IF p_qty_needed <= 0 THEN
            RAISE_APPLICATION_ERROR(-20021, 'ERR_INVALID_QTY');
        END IF;

        FOR r IN c_batches LOOP
            EXIT WHEN v_remaining <= 0;
            v_take := LEAST(r.QUANTITY, v_remaining);
            UPDATE INVENTORYBATCH SET QUANTITY = QUANTITY - v_take WHERE BATCH_ID = r.BATCH_ID;
            v_remaining := v_remaining - v_take;
        END LOOP;

        IF v_remaining > 0 THEN
            RAISE_APPLICATION_ERROR(-20022, 'ERR_INSUFFICIENT_STOCK');
        END IF;
    END SP_DEDUCT_STOCK_FEFO;

    PROCEDURE SP_GET_ALERTS(
        p_low_stock_threshold IN NUMBER DEFAULT 10,
        p_expiry_days         IN NUMBER DEFAULT 7,
        p_cursor              OUT SYS_REFCURSOR
    ) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT
                p.PRODUCT_ID, p.NAME AS PRODUCT_NAME,
                b.BATCH_ID, b.BATCH_CODE, b.QUANTITY, b.EXPIRY_DATE,
                CASE
                    WHEN b.EXPIRY_DATE IS NOT NULL AND TRUNC(b.EXPIRY_DATE) < TRUNC(SYSDATE) THEN 'EXPIRED'
                    WHEN b.EXPIRY_DATE IS NOT NULL AND TRUNC(b.EXPIRY_DATE) <= TRUNC(SYSDATE) + p_expiry_days THEN 'EXPIRING_SOON'
                    WHEN b.QUANTITY <= p_low_stock_threshold THEN 'LOW_STOCK'
                    ELSE 'OK'
                END AS ALERT_TYPE
            FROM INVENTORYBATCH b
            JOIN PRODUCT p ON p.PRODUCT_ID = b.PRODUCT_ID
            WHERE b.QUANTITY <= p_low_stock_threshold
               OR (b.EXPIRY_DATE IS NOT NULL AND TRUNC(b.EXPIRY_DATE) <= TRUNC(SYSDATE) + p_expiry_days)
            ORDER BY b.EXPIRY_DATE ASC NULLS LAST;
    END SP_GET_ALERTS;
END PKG_INVENTORY;
/

-------------------------------------------------------------------------------
-- 4. PKG_ORDERS (Guest/User Checkout, COD, FEFO Deduction & Safe Cancel)
-------------------------------------------------------------------------------
CREATE OR REPLACE PACKAGE PKG_ORDERS AS
    PROCEDURE SP_ORDER_CREATE_HEADER(
        p_user_id          IN  NUMBER DEFAULT NULL,
        p_customer_name    IN  VARCHAR2,
        p_customer_phone   IN  VARCHAR2,
        p_delivery_address IN  VARCHAR2,
        p_payment_method   IN  VARCHAR2 DEFAULT 'COD',
        p_order_id         OUT NUMBER
    );
    PROCEDURE SP_ORDER_ADD_ITEM_AND_DEDUCT(
        p_order_id   IN NUMBER,
        p_product_id IN NUMBER,
        p_quantity   IN NUMBER
    );
    PROCEDURE SP_ORDER_FINALIZE_TOTAL(p_order_id IN NUMBER, p_total OUT NUMBER);
    PROCEDURE SP_ORDER_GET_BY_USER(p_user_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_ORDER_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_ORDER_GET_ITEMS(p_order_id IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_ORDER_UPDATE_STATUS(
        p_order_id   IN  NUMBER,
        p_new_status IN  VARCHAR2,
        p_rows       OUT NUMBER
    );
END PKG_ORDERS;
/

CREATE OR REPLACE PACKAGE BODY PKG_ORDERS AS
    PROCEDURE SP_ORDER_CREATE_HEADER(
        p_user_id          IN  NUMBER DEFAULT NULL,
        p_customer_name    IN  VARCHAR2,
        p_customer_phone   IN  VARCHAR2,
        p_delivery_address IN  VARCHAR2,
        p_payment_method   IN  VARCHAR2 DEFAULT 'COD',
        p_order_id         OUT NUMBER
    ) IS
    BEGIN
        INSERT INTO ORDERS (USER_ID, CUSTOMER_NAME, CUSTOMER_PHONE, DELIVERY_ADDRESS, PAYMENT_METHOD, STATUS, TOTAL_AMOUNT, CREATED_AT)
        VALUES (p_user_id, TRIM(p_customer_name), TRIM(p_customer_phone), TRIM(p_delivery_address), UPPER(TRIM(p_payment_method)), 'PENDING', 0, SYSTIMESTAMP)
        RETURNING ORDER_ID INTO p_order_id;
    END SP_ORDER_CREATE_HEADER;

    PROCEDURE SP_ORDER_ADD_ITEM_AND_DEDUCT(
        p_order_id   IN NUMBER,
        p_product_id IN NUMBER,
        p_quantity   IN NUMBER
    ) IS
        v_price     NUMBER;
        v_is_active NUMBER;
    BEGIN
        SELECT PRICE, IS_ACTIVE INTO v_price, v_is_active FROM PRODUCT WHERE PRODUCT_ID = p_product_id;
        IF v_is_active = 0 THEN
            RAISE_APPLICATION_ERROR(-20030, 'ERR_PRODUCT_INACTIVE');
        END IF;

        PKG_INVENTORY.SP_DEDUCT_STOCK_FEFO(p_product_id, p_quantity);

        INSERT INTO ORDERITEM (ORDER_ID, PRODUCT_ID, QUANTITY, UNIT_PRICE)
        VALUES (p_order_id, p_product_id, p_quantity, v_price);
    END SP_ORDER_ADD_ITEM_AND_DEDUCT;

    PROCEDURE SP_ORDER_FINALIZE_TOTAL(p_order_id IN NUMBER, p_total OUT NUMBER) IS
    BEGIN
        SELECT NVL(SUM(QUANTITY * UNIT_PRICE), 0) INTO p_total FROM ORDERITEM WHERE ORDER_ID = p_order_id;
        UPDATE ORDERS SET TOTAL_AMOUNT = p_total WHERE ORDER_ID = p_order_id;
    END SP_ORDER_FINALIZE_TOTAL;

    PROCEDURE SP_ORDER_GET_BY_USER(p_user_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT ORDER_ID, USER_ID, CUSTOMER_NAME, CUSTOMER_PHONE, DELIVERY_ADDRESS, PAYMENT_METHOD, STATUS, TOTAL_AMOUNT, CREATED_AT
            FROM ORDERS WHERE USER_ID = p_user_id ORDER BY CREATED_AT DESC;
    END SP_ORDER_GET_BY_USER;

    PROCEDURE SP_ORDER_GET_ALL(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT o.ORDER_ID, o.USER_ID, o.CUSTOMER_NAME, o.CUSTOMER_PHONE, o.DELIVERY_ADDRESS,
                   o.PAYMENT_METHOD, o.STATUS, o.TOTAL_AMOUNT, o.CREATED_AT
            FROM ORDERS o
            ORDER BY o.CREATED_AT DESC;
    END SP_ORDER_GET_ALL;

    PROCEDURE SP_ORDER_GET_ITEMS(p_order_id IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT oi.ORDER_ITEM_ID, oi.ORDER_ID, oi.PRODUCT_ID, p.NAME AS PRODUCT_NAME, oi.QUANTITY, oi.UNIT_PRICE
            FROM ORDERITEM oi
            JOIN PRODUCT p ON p.PRODUCT_ID = oi.PRODUCT_ID
            WHERE oi.ORDER_ID = p_order_id;
    END SP_ORDER_GET_ITEMS;

    PROCEDURE SP_ORDER_UPDATE_STATUS(
        p_order_id   IN  NUMBER,
        p_new_status IN  VARCHAR2,
        p_rows       OUT NUMBER
    ) IS
        v_current_status VARCHAR2(30);
        v_target_status  VARCHAR2(30) := UPPER(TRIM(p_new_status));
        v_restock_batch  NUMBER;
    BEGIN
        BEGIN
            SELECT STATUS INTO v_current_status FROM ORDERS WHERE ORDER_ID = p_order_id FOR UPDATE;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                p_rows := 0;
                RETURN;
        END;

        IF v_current_status = 'CANCELLED' THEN
            RAISE_APPLICATION_ERROR(-20031, 'ERR_ORDER_ALREADY_CANCELLED');
        END IF;

        IF v_current_status = 'DELIVERED' AND v_target_status = 'CANCELLED' THEN
            RAISE_APPLICATION_ERROR(-20032, 'ERR_CANNOT_CANCEL_DELIVERED');
        END IF;

        IF v_target_status IS NULL OR NOT (
            (v_current_status = 'PENDING' AND v_target_status IN ('CONFIRMED', 'CANCELLED'))
            OR (v_current_status = 'CONFIRMED' AND v_target_status IN ('SHIPPED', 'CANCELLED'))
            OR (v_current_status = 'SHIPPED' AND v_target_status IN ('DELIVERED', 'CANCELLED'))
        ) THEN
            RAISE_APPLICATION_ERROR(-20033, 'ERR_INVALID_ORDER_STATUS');
        END IF;

        IF v_target_status = 'CANCELLED' THEN
            FOR item IN (SELECT PRODUCT_ID, QUANTITY FROM ORDERITEM WHERE ORDER_ID = p_order_id) LOOP
                SELECT MAX(BATCH_ID) INTO v_restock_batch
                FROM INVENTORYBATCH
                WHERE PRODUCT_ID = item.PRODUCT_ID
                  AND (EXPIRY_DATE IS NULL OR TRUNC(EXPIRY_DATE) >= TRUNC(SYSDATE));

                IF v_restock_batch IS NOT NULL THEN
                    UPDATE INVENTORYBATCH SET QUANTITY = QUANTITY + item.QUANTITY WHERE BATCH_ID = v_restock_batch;
                ELSE
                    PKG_INVENTORY.SP_BATCH_ADD(
                        p_product_id  => item.PRODUCT_ID,
                        p_batch_code  => 'RESTOCK-ORD-' || p_order_id,
                        p_quantity    => item.QUANTITY,
                        p_expiry_date => ADD_MONTHS(TRUNC(SYSDATE), 3),
                        p_batch_id    => v_restock_batch
                    );
                END IF;
            END LOOP;
        END IF;

        UPDATE ORDERS SET STATUS = v_target_status WHERE ORDER_ID = p_order_id;
        p_rows := SQL%ROWCOUNT;
    END SP_ORDER_UPDATE_STATUS;
END PKG_ORDERS;
/

-------------------------------------------------------------------------------
-- 5. PKG_DASHBOARD (Admin KPIs & Revenue by Category Chart)
-------------------------------------------------------------------------------
CREATE OR REPLACE PACKAGE PKG_DASHBOARD AS
    PROCEDURE SP_DASHBOARD_KPIS(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_REVENUE_BY_CATEGORY(p_cursor OUT SYS_REFCURSOR);
END PKG_DASHBOARD;
/

CREATE OR REPLACE PACKAGE BODY PKG_DASHBOARD AS
    PROCEDURE SP_DASHBOARD_KPIS(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT
                (SELECT COUNT(*) FROM PRODUCT WHERE IS_ACTIVE = 1) AS TOTAL_PRODUCTS,
                (SELECT COUNT(*) FROM CATEGORY) AS TOTAL_CATEGORIES,
                (SELECT COUNT(*) FROM ORDERS) AS TOTAL_ORDERS,
                (SELECT COUNT(*) FROM ORDERS WHERE STATUS = 'PENDING') AS PENDING_ORDERS,
                NVL((SELECT SUM(TOTAL_AMOUNT) FROM ORDERS WHERE STATUS != 'CANCELLED'), 0) AS TOTAL_SALES
            FROM DUAL;
    END SP_DASHBOARD_KPIS;

    PROCEDURE SP_REVENUE_BY_CATEGORY(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT
                c.CATEGORY_ID,
                c.NAME AS CATEGORY_NAME,
                NVL(SUM(oi.QUANTITY * oi.UNIT_PRICE), 0) AS REVENUE
            FROM CATEGORY c
            LEFT JOIN PRODUCT p ON p.CATEGORY_ID = c.CATEGORY_ID
            LEFT JOIN ORDERITEM oi ON oi.PRODUCT_ID = p.PRODUCT_ID
            LEFT JOIN ORDERS o ON o.ORDER_ID = oi.ORDER_ID AND o.STATUS != 'CANCELLED'
            GROUP BY c.CATEGORY_ID, c.NAME
            ORDER BY REVENUE DESC;
    END SP_REVENUE_BY_CATEGORY;
END PKG_DASHBOARD;
/