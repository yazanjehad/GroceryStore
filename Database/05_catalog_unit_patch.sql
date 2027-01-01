-- ============================================================================
-- File: Database/05_catalog_unit_patch.sql
-- Adds SP_UNIT_UPDATE and SP_UNIT_DELETE to PKG_CATALOG.
-- Run after 02_packages.sql (and after 04_catalog_category_delete_patch.sql).
-- ============================================================================

CREATE OR REPLACE PACKAGE PKG_CATALOG AS
    PROCEDURE SP_UNIT_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_UNIT_CREATE(p_unit_name IN VARCHAR2, p_unit_id OUT NUMBER);
    PROCEDURE SP_UNIT_UPDATE(p_unit_id IN NUMBER, p_unit_name IN VARCHAR2, p_rows OUT NUMBER);
    PROCEDURE SP_UNIT_DELETE(p_unit_id IN NUMBER, p_rows OUT NUMBER);

    PROCEDURE SP_CATEGORY_GET_ALL(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE SP_CATEGORY_CREATE(p_name IN VARCHAR2, p_description IN VARCHAR2, p_category_id OUT NUMBER);
    PROCEDURE SP_CATEGORY_UPDATE(p_category_id IN NUMBER, p_name IN VARCHAR2, p_description IN VARCHAR2, p_rows OUT NUMBER);
    PROCEDURE SP_CATEGORY_DELETE(p_category_id IN NUMBER, p_rows OUT NUMBER);

    PROCEDURE SP_PRODUCT_GET_CATALOG(
        p_category_id IN  NUMBER DEFAULT NULL,
        p_search      IN  VARCHAR2 DEFAULT NULL,
        p_cursor      OUT SYS_REFCURSOR,
        p_is_active   IN  NUMBER DEFAULT 1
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

    PROCEDURE SP_UNIT_UPDATE(p_unit_id IN NUMBER, p_unit_name IN VARCHAR2, p_rows OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*)
        INTO v_count
        FROM UNIT
        WHERE UPPER(UNIT_NAME) = UPPER(TRIM(p_unit_name))
          AND UNIT_ID <> p_unit_id;

        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20008, 'ERR_UNIT_EXISTS');
        END IF;

        UPDATE UNIT
        SET UNIT_NAME = TRIM(p_unit_name)
        WHERE UNIT_ID = p_unit_id;

        p_rows := SQL%ROWCOUNT;
    END SP_UNIT_UPDATE;

    PROCEDURE SP_UNIT_DELETE(p_unit_id IN NUMBER, p_rows OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*)
        INTO v_count
        FROM PRODUCT
        WHERE UNIT_ID = p_unit_id;

        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20012, 'ERR_UNIT_IN_USE');
        END IF;

        DELETE FROM UNIT
        WHERE UNIT_ID = p_unit_id;

        p_rows := SQL%ROWCOUNT;
    END SP_UNIT_DELETE;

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
        UPDATE CATEGORY
        SET NAME = TRIM(p_name),
            DESCRIPTION = p_description
        WHERE CATEGORY_ID = p_category_id;

        p_rows := SQL%ROWCOUNT;
    END SP_CATEGORY_UPDATE;

    PROCEDURE SP_CATEGORY_DELETE(p_category_id IN NUMBER, p_rows OUT NUMBER) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*)
        INTO v_count
        FROM PRODUCT
        WHERE CATEGORY_ID = p_category_id;

        IF v_count > 0 THEN
            RAISE_APPLICATION_ERROR(-20011, 'ERR_CATEGORY_IN_USE');
        END IF;

        DELETE FROM CATEGORY
        WHERE CATEGORY_ID = p_category_id;

        p_rows := SQL%ROWCOUNT;
    END SP_CATEGORY_DELETE;

    PROCEDURE SP_PRODUCT_GET_CATALOG(
        p_category_id IN  NUMBER DEFAULT NULL,
        p_search      IN  VARCHAR2 DEFAULT NULL,
        p_cursor      OUT SYS_REFCURSOR,
        p_is_active   IN  NUMBER DEFAULT 1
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