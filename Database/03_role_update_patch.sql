CREATE OR REPLACE PROCEDURE SP_ROLE_UPDATE (
    p_role_id   IN  NUMBER,
    p_role_name IN  VARCHAR2,
    p_rows      OUT NUMBER
) IS
    v_current_name ROLE.ROLE_NAME%TYPE;
    v_new_name     ROLE.ROLE_NAME%TYPE := TRIM(p_role_name);
    v_count        NUMBER;
BEGIN
    SELECT ROLE_NAME
    INTO v_current_name
    FROM ROLE
    WHERE ROLE_ID = p_role_id;

    -- منع إعادة تسمية الأدوار الأساسية أو تحويل أي دور إلى اسم دور أساسي
    IF (UPPER(v_current_name) IN ('ADMIN', 'CUSTOMER')
        OR UPPER(v_new_name) IN ('ADMIN', 'CUSTOMER'))
       AND UPPER(v_current_name) <> UPPER(v_new_name) THEN
        RAISE_APPLICATION_ERROR(-20005, 'ERR_BUILTIN_ROLE_PROTECTED');
    END IF;

    -- منع تكرار الاسم مع دور آخر
    SELECT COUNT(*)
    INTO v_count
    FROM ROLE
    WHERE UPPER(ROLE_NAME) = UPPER(v_new_name)
      AND ROLE_ID <> p_role_id;

    IF v_count > 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'ERR_ROLE_EXISTS');
    END IF;

    UPDATE ROLE
    SET ROLE_NAME = v_new_name
    WHERE ROLE_ID = p_role_id;

    p_rows := SQL%ROWCOUNT;
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        p_rows := 0;
END SP_ROLE_UPDATE;
/