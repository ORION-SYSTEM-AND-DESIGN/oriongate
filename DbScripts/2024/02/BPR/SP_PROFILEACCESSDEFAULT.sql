CREATE OR REPLACE PROCEDURE SP_PROFILEACCESSDEFAULT
(
    p_ProfileCode IN NUMBER,
    p_CreatedBy IN NUMBER
)  
 
IS
 v_PACode NUMBER;
BEGIN   
   
     -- Insert Access Menus
    FOR rec IN(
        SELECT DISTINCT MenuCode FROM menus WHERE StatusId = 1 AND MenuLevel > 0 ORDER BY MenuCode ASC
    )LOOP
        SELECT sq_ProfileAccessCode.NEXTVAL INTO v_PACode FROM DUAL;

        INSERT INTO ProfileAccess (ProfileAccessCode, MenuCode, ProfileCode, Granted, ProfileAccessStat, CreateDate, CreatedBy)
        VALUES (v_PACode, rec.MenuCode, p_ProfileCode, 0, 1, SYSDATE, p_CreatedBy);
    END LOOP;
    COMMIT;
END; 

  