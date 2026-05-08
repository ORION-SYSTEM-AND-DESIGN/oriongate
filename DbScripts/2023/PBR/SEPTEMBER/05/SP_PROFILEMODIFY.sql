--------------------------------------------------------
--  File created - Tuesday-September-05-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_PROFILEMODIFY
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_PROFILEMODIFY" (
    p_ProfileCode IN NUMBER,
    p_ProfileName IN VARCHAR2,
    p_Descr IN VARCHAR2,
    p_Mail IN VARCHAR2,
    p_CreatedBy IN NUMBER
) 
AS
    v_RespStat NUMBER := 0;
    v_RespMsg VARCHAR2(500);
    v_OldProfileName VARCHAR2(100);
    v_OldDescr VARCHAR2(100);
    v_OldMail VARCHAR2(100);
    v_Check INT;
    v_ActionData MC_ACTION_DATA_TABLE := MC_ACTION_DATA_TABLE();
    v_proc_result SYS_REFCURSOR;
BEGIN
    -- Validations    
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

    IF LENGTH(p_ProfileName) > 20 THEN
        v_RespStat := 1;
        v_RespMsg  := 'Profile Name ' || p_ProfileName || ' Length is greater than 20';
        GOTO proc_resp;
    END IF;
    SELECT COUNT(Id) INTO v_Check FROM Users WHERE UserCode = p_CreatedBy;
    IF v_Check = 0 THEN
        v_RespStat := 1;
        v_RespMsg := 'Invalid Maker Id';       
        GOTO proc_resp;
    END IF;

    v_Check := 0;
    SELECT COUNT(Id) INTO v_Check FROM Profiles WHERE ProfileCode = p_ProfileCode;
    IF v_Check = 0  THEN
        v_RespStat := 1;
        v_RespMsg := 'Invalid Profile';
        GOTO proc_resp;
    END IF;

    -- Get profile details
    SELECT ProfileName, Descr, GroupMail
    INTO v_OldProfileName, v_OldDescr, v_OldMail 
    FROM Profiles WHERE ProfileCode = p_ProfileCode;
    
    IF v_OldProfileName <> P_ProfileName THEN
        v_Check := 0;
        SELECT COUNT(Id) INTO v_Check FROM Profiles WHERE ProfileName = p_ProfileName;
        IF v_Check<>0 THEN
            v_RespStat := 1;
            v_RespMsg := 'Profile Name ' || p_ProfileName || ' Already Exists';
            GOTO proc_resp;
        END IF;
    END IF;  

--    p_ProfileName := NVL(p_ProfileName, '');
--    p_Descr := NVL(p_Descr, '');
--    p_Mail := NVL(p_Mail, '');    

    BEGIN
        IF v_OldProfileName <> p_ProfileName THEN
--            ActionData.ColID := 'ProfileName';
--            ActionData.ColName := 'Profile Name';
--            ActionData.NewDbVal := ProfileName;
--            ActionData.NewVal := ProfileName;
--            ActionData.OrgVal := OldProfileName;
--            ActionData.TableId := 'Profiles';
--            ActionData.ItemCol := 'ProfileCode';
--            ActionData.ItemCode := ProfileCode;

            v_ActionData.EXTEND();
            v_ActionData(v_ActionData.COUNT()) := MC_ACTION_DATA_TYPE(
                'ProfileName',
                'Profile Name',
                v_OldProfileName,
                '',
                p_ProfileName,
                p_ProfileName,
                'Profiles',
                'ProfileCode',
                p_ProfileCode);
        END IF;

        IF v_OldDescr <> p_Descr THEN           
            v_ActionData.EXTEND();
            v_ActionData(v_ActionData.COUNT()) := MC_ACTION_DATA_TYPE(
                'Descr',
                'Description',
                v_OldDescr,
                '',
                p_Descr,
                p_Descr,
                'Profiles',
                'ProfileCode',
                p_ProfileCode);
        END IF;

        IF v_OldMail <> p_Mail THEN           
            v_ActionData.EXTEND();
            v_ActionData(v_ActionData.COUNT()) := MC_ACTION_DATA_TYPE(
                'GroupMail',
                'Group E-Mail',
                v_OldMail,
                '',
                p_Mail,
                p_Mail,
                'Profiles',
                'ProfileCode',
                p_ProfileCode);
        END IF;

        -- Create MC Action
        sp_CreateMCAction(2, 10, p_ProfileCode, p_CreatedBy, 0, v_ActionData, '', '');

        COMMIT;

        v_RespMsg := 'Profile Saved Pending approval.';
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
