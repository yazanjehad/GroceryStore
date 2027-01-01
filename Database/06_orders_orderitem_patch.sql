-- ============================================================================
-- File: Database/06_orders_orderitem_patch.sql
-- Full PKG_ORDERS spec + body with SP_ORDERITEM_UPDATE and SP_ORDERITEM_DELETE.
-- Run after 02_packages.sql (and previous patches).
-- ============================================================================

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
    PROCEDURE SP_ORDERITEM_UPDATE(
        p_order_item_id IN  NUMBER,
        p_quantity      IN  NUMBER,
        p_rows          OUT NUMBER
    );
    PROCEDURE SP_ORDERITEM_DELETE(
        p_order_item_id IN  NUMBER,
        p_rows          OUT NUMBER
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

    PROCEDURE SP_ORDERITEM_UPDATE(
        p_order_item_id IN  NUMBER,
        p_quantity      IN  NUMBER,
        p_rows          OUT NUMBER
    ) IS
        v_order_id      NUMBER;
        v_product_id    NUMBER;
        v_old_qty       NUMBER;
        v_diff          NUMBER;
        v_status        ORDERS.STATUS%TYPE;
        v_restock_batch NUMBER;
        v_total         NUMBER;
    BEGIN
        IF p_quantity <= 0 THEN
            RAISE_APPLICATION_ERROR(-20021, 'ERR_INVALID_QTY');
        END IF;

        BEGIN
            SELECT oi.ORDER_ID, oi.PRODUCT_ID, oi.QUANTITY, o.STATUS
            INTO v_order_id, v_product_id, v_old_qty, v_status
            FROM ORDERITEM oi
            JOIN ORDERS o ON o.ORDER_ID = oi.ORDER_ID
            WHERE oi.ORDER_ITEM_ID = p_order_item_id
            FOR UPDATE OF oi.QUANTITY;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                p_rows := 0;
                RETURN;
        END;

        IF v_status IN ('CANCELLED', 'DELIVERED') THEN
            RAISE_APPLICATION_ERROR(-20033, 'ERR_INVALID_ORDER_STATUS');
        END IF;

        v_diff := p_quantity - v_old_qty;

        IF v_diff > 0 THEN
            PKG_INVENTORY.SP_DEDUCT_STOCK_FEFO(v_product_id, v_diff);
        ELSIF v_diff < 0 THEN
            SELECT MAX(BATCH_ID) INTO v_restock_batch
            FROM INVENTORYBATCH
            WHERE PRODUCT_ID = v_product_id
              AND (EXPIRY_DATE IS NULL OR TRUNC(EXPIRY_DATE) >= TRUNC(SYSDATE));

            IF v_restock_batch IS NOT NULL THEN
                UPDATE INVENTORYBATCH
                SET QUANTITY = QUANTITY + ABS(v_diff)
                WHERE BATCH_ID = v_restock_batch;
            ELSE
                PKG_INVENTORY.SP_BATCH_ADD(
                    p_product_id  => v_product_id,
                    p_batch_code  => 'RESTOCK-OI-' || p_order_item_id,
                    p_quantity    => ABS(v_diff),
                    p_expiry_date => ADD_MONTHS(TRUNC(SYSDATE), 3),
                    p_batch_id    => v_restock_batch
                );
            END IF;
        END IF;

        UPDATE ORDERITEM
        SET QUANTITY = p_quantity
        WHERE ORDER_ITEM_ID = p_order_item_id;

        p_rows := SQL%ROWCOUNT;

        IF p_rows > 0 THEN
            SP_ORDER_FINALIZE_TOTAL(v_order_id, v_total);
        END IF;
    END SP_ORDERITEM_UPDATE;

    PROCEDURE SP_ORDERITEM_DELETE(
        p_order_item_id IN  NUMBER,
        p_rows          OUT NUMBER
    ) IS
        v_order_id      NUMBER;
        v_product_id    NUMBER;
        v_qty           NUMBER;
        v_status        ORDERS.STATUS%TYPE;
        v_restock_batch NUMBER;
        v_total         NUMBER;
    BEGIN
        BEGIN
            SELECT oi.ORDER_ID, oi.PRODUCT_ID, oi.QUANTITY, o.STATUS
            INTO v_order_id, v_product_id, v_qty, v_status
            FROM ORDERITEM oi
            JOIN ORDERS o ON o.ORDER_ID = oi.ORDER_ID
            WHERE oi.ORDER_ITEM_ID = p_order_item_id
            FOR UPDATE OF oi.QUANTITY;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                p_rows := 0;
                RETURN;
        END;

        IF v_status IN ('CANCELLED', 'DELIVERED') THEN
            RAISE_APPLICATION_ERROR(-20033, 'ERR_INVALID_ORDER_STATUS');
        END IF;

        SELECT MAX(BATCH_ID) INTO v_restock_batch
        FROM INVENTORYBATCH
        WHERE PRODUCT_ID = v_product_id
          AND (EXPIRY_DATE IS NULL OR TRUNC(EXPIRY_DATE) >= TRUNC(SYSDATE));

        IF v_restock_batch IS NOT NULL THEN
            UPDATE INVENTORYBATCH
            SET QUANTITY = QUANTITY + v_qty
            WHERE BATCH_ID = v_restock_batch;
        ELSE
            PKG_INVENTORY.SP_BATCH_ADD(
                p_product_id  => v_product_id,
                p_batch_code  => 'RESTOCK-OI-' || p_order_item_id,
                p_quantity    => v_qty,
                p_expiry_date => ADD_MONTHS(TRUNC(SYSDATE), 3),
                p_batch_id    => v_restock_batch
            );
        END IF;

        DELETE FROM ORDERITEM
        WHERE ORDER_ITEM_ID = p_order_item_id;

        p_rows := SQL%ROWCOUNT;

        IF p_rows > 0 THEN
            SP_ORDER_FINALIZE_TOTAL(v_order_id, v_total);
        END IF;
    END SP_ORDERITEM_DELETE;
END PKG_ORDERS;
/