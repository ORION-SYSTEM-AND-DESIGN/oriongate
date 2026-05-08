create or replace PROCEDURE "SP_PROFILECREATE" (
    p_ProfileName IN VARCHAR2,
    p_Descr IN VARCHAR2,
    p_Mail IN VARCHAR2,
    p_Role IN NUMBER DEFAULT 0,
    p_CreatedBy IN NUMBER
) 
AS
    v_Code NUMBER;
    v_RespStat NUMBER := 0;
    v_RespMsg VARCHAR2(150) := 'Record Saved Successfully';
    v_Check INT;
    v_PACode NUMBER;
    v_ActionData MC_ACTION_DATA_TABLE := MC_ACTION_DATA_TABLE();
    v_proc_result SYS_REFCURSOR;
BEGIN
    
        -- Validate
        IF p_ProfileName IS NULL OR p_ProfileName = '' THEN
            v_RespStat := 1;
            v_RespMsg  := 'ProfileName is Null';
            GOTO proc_resp;
        END IF;
         IF p_Descr IS NULL OR p_Descr = '' THEN
            v_RespStat := 1;
            v_RespMsg  := 'Description is Null';
            GOTO proc_resp;
        END IF;
        IF p_Mail IS NULL OR p_Mail = '' THEN
            v_RespStat := 1;
            v_RespMsg  := 'Email is Null';
            GOTO proc_resp;
        END IF;
    
        IF LENGTH(p_ProfileName) > 20 THEN
            v_RespStat := 1;
            v_RespMsg  := 'Profile Name ' || p_ProfileName || ' Length is greater than 20';
            GOTO proc_resp;
        END IF;
        
        SELECT COUNT(Id) INTO v_Check FROM Profiles WHERE ProfileName = p_ProfileName;
        IF v_Check > 0 THEN
            v_RespStat := 1;
            v_RespMsg := 'The profile name already exists!';
            GOTO proc_resp;
        END IF;

        v_Check :=0;
        SELECT COUNT(Id) INTO v_Check FROM Users WHERE UserCode = p_CreatedBy;
        IF v_Check = 0 THEN
            v_RespStat := 1;
            v_RespMsg := 'The user does not exist!';
            GOTO proc_resp;
        END IF;
    BEGIN
        -- Generate code
        SELECT sq_ProfileCode.NEXTVAL INTO v_Code FROM DUAL;

        -- Create record
        INSERT INTO Profiles (ProfileCode, ProfileName, Descr, GroupMail, CreateDate, ProfileStat, CreatedBy)
        VALUES (v_Code, p_ProfileName, p_Descr, p_Mail, SYSDATE, 0, p_CreatedBy);
        --INSERT DEFAULT MENUS
        BEGIN
            SP_PROFILEACCESSDEFAULT(v_Code,p_CreatedBy);
        END;
        -- Insert Access Menus
        --FOR rec IN(
        --    SELECT DISTINCT MenuCode FROM menus WHERE StatusId = 1 AND MenuLevel > 0 ORDER BY MenuCode ASC
        --)LOOP
        --    SELECT sq_ProfileAccessCode.NEXTVAL INTO v_PACode FROM DUAL;
           -- INSERT INTO ProfileAccess (ProfileAccessCode, MenuCode, ProfileCode, Granted, ProfileAccessStat, CreateDate, CreatedBy)
           -- VALUES (v_PACode, rec.MenuCode, v_Code, 0, 1, SYSDATE, p_CreatedBy);
        --END LOOP;

        -- Create MC action
        --INSERT INTO ResultTable (RespStatus, RespMessage)
        --CURSOR resultCursor IS
        v_ActionData.EXTEND();
        v_ActionData(v_ActionData.COUNT()) := MC_ACTION_DATA_TYPE(
            'ProfileName',
            'Profile Name',
            p_ProfileName,
            '',
            p_ProfileName,
            p_ProfileName,
            'Profiles',
            'ProfileCode',
            v_Code);
        sp_CreateMCAction(1, 10, v_Code, p_CreatedBy, 0, v_ActionData);

        COMMIT;

        v_RespMsg := 'User Profile ' || p_ProfileName || ' Saved Pending approval.';
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            v_RespMsg := SQLERRM;
            v_RespStat := 2;
    END;

	-- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus,v_RespMsg AS RespMessage
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;