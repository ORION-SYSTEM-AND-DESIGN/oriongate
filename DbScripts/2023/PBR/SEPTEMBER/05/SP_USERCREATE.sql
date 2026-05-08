--------------------------------------------------------
--  File created - Tuesday-September-05-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_USERCREATE
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_USERCREATE" (
	p_ProfileCode IN NUMBER,
	p_Username IN VARCHAR2,
	p_FullNames IN VARCHAR2,
	p_Email IN VARCHAR2,
	p_PhoneNo IN VARCHAR2,
	p_Pwd IN VARCHAR2,
	p_Salt IN VARCHAR2,
	p_CreatedBy IN NUMBER,
	p_RawPwd IN VARCHAR2
)
IS
	v_Code NUMBER;
	v_RespStat NUMBER := 0;
	v_RespMsg VARCHAR2(250) := 'User Created Successfully Pending Approval.';
	v_ProfileStat NUMBER;
	v_PwdValidator VARCHAR2(200) := '';
    v_Check INT;
    v_ActionData MC_ACTION_DATA_TABLE := MC_ACTION_DATA_TABLE();
    v_proc_result SYS_REFCURSOR;
BEGIN
	BEGIN
		-- Validate		
        SELECT COUNT(Id) INTO v_Check FROM Profiles WHERE ProfileCode = p_ProfileCode;
        IF v_Check = 0 THEN
			v_RespStat := 1;
			v_RespMsg := 'Invalid user profile!';
			GOTO proc_resp;
		END IF;

        SELECT a.ProfileStat INTO v_ProfileStat FROM Profiles a WHERE a.ProfileCode = p_ProfileCode;
        IF v_ProfileStat <> 1 THEN
			v_RespStat := 1;
			v_RespMsg := 'Profile currently not active!';
			GOTO proc_resp;
		END IF;

        v_Check := 0;
        SELECT COUNT(Id) INTO v_Check FROM Users WHERE UserName = p_Username;
		IF v_Check > 0 THEN
			v_RespStat := 1;
			v_RespMsg := 'User with the same name already exists!';
			GOTO proc_resp;
		END IF;

		v_PwdValidator := fn_UserPwdValidate(p_RawPwd);

		IF (v_PwdValidator <> '1') THEN
			v_RespStat := 1;
			v_RespMsg := v_PwdValidator;
			GOTO proc_resp;
		END IF;

		-- Generate code
		v_Code := sq_UserCode.NEXTVAL;

		-- Create record
		INSERT INTO Users(
            ID,
            UserCode, 
            ProfileCode, 
            UserName, 
            FullNames, 
            Email, 
            PhoneNo, 
            Pwd, 
            Salt, 
            UserStat, 
            LastLogin, 
            ChangePwd, 
            CreateDate, 
            CreatedBy, 
            PwdChangeDate, 
            Attempts 
        )
		VALUES (v_Code, 
            v_Code, 
            p_ProfileCode, 
            p_Username, 
            p_FullNames, 
            p_Email, 
            p_PhoneNo, 
            p_Pwd, 
            p_Salt, 
            0, 
            SYSDATE, 
            1, 
            SYSDATE, 
            p_CreatedBy, 
            SYSDATE, 
            0 
        );

        -- Create MC Action
		sp_CreateMCAction(1, 11, v_Code, p_CreatedBy, 0, v_ActionData, p_Username, p_RawPwd);	

        COMMIT;
	EXCEPTION
		WHEN OTHERS THEN
            ROLLBACK;
			v_RespMsg := SQLERRM;
			v_RespStat := 2;
    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT v_RespStat AS RespStatus, v_RespMsg AS RespMessage FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
