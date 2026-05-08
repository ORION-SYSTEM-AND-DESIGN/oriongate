create or replace PROCEDURE "SP_USERCHANGEPASSWORD" (
    p_UserCode IN NUMBER,
    p_Pwd IN VARCHAR2,
    p_Salt IN VARCHAR2,
    p_RawPwd IN VARCHAR2
) AS
    v_Code NUMBER;
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully';
    v_PwdValidator VARCHAR2(200);
    v_OldPwd VARCHAR2 (300):='';
	v_PwdOrder INT :=1;
    v_PwdCount INT :=0;
    v_MIN_PASS_HIST INT :=3;
	v_MaxPwdOrder INT:=0;
    v_ID INT :=0;
    v_Check INT;
    v_CheckHist INT:=0;
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
        -- Validate and update
        SELECT COUNT(a.UserCode) INTO v_Check FROM Users a  WHERE UserCode = p_UserCode;
        IF v_Check = 0 THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid user details!';
            GOTO proc_resp;
        END IF;

        IF p_Pwd IS NULL OR p_Pwd = '' THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid/Null Password!';
            GOTO proc_resp;
        END IF;

        IF p_Salt IS NULL OR p_Salt = '' THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid/Null Password Salt!';
            GOTO proc_resp;
        END IF;

        IF p_RawPwd IS NULL OR p_RawPwd = '' THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid/Null Password Salt!';
            GOTO proc_resp;
        END IF;
        --Select Old Password
        SELECT Pwd INTO v_OldPwd FROM Users WHERE UserCode=p_UserCode; 
        IF (v_OldPwd='' or v_OldPwd is null) THEN  
            v_RespStat := 1;
            v_RespMsg := 'Old Password is Blank/Null!';
            GOTO proc_resp;
        END IF;
        IF LTRIM(RTRIM(p_Pwd))=LTRIM(RTRIM(v_OldPwd)) THEN	 
            v_RespStat := 1;
            v_RespMsg := 'Old and New Password Cannot be the Same!';
            GOTO proc_resp;
        END IF;
        
        v_PwdValidator := fn_UserPwdValidate(p_RawPwd);
        IF v_PwdValidator <> '1' THEN
            v_RespStat := 1;
            v_RespMsg := v_PwdValidator;
            GOTO proc_resp;
        END IF;
        
        --Validate Password History	--MIN_PASS_HIST          
        SELECT CAST(coalesce(ItemValue,'3') AS INT) INTO v_MIN_PASS_HIST FROM SECSETTINGS WHERE ItemName='MIN_PASS_HIST'; 
        IF(v_MIN_PASS_HIST=0) THEN
            v_MIN_PASS_HIST :=3;
        END IF;
        
        --Get History and check whether Max is reached 
        SELECT COUNT(a.UserCode),COALESCE(MAX(a.PwdOrder), 0) INTO v_PwdCount,v_MaxPwdOrder FROM UserPwdHists a WHERE a.UserCode=p_UserCode; 
         --Handle History			
        IF(v_PwdCount>v_MIN_PASS_HIST) THEN  
           --CLEAR OLD PWD
           SP_USERPWHISTORYPURGE (p_UserCode,(v_PwdCount-v_MIN_PASS_HIST));
         
        END	IF;
        
        SELECT COUNT(a.UserCode) INTO v_CheckHist FROM UserPwdHists a  WHERE  a.UserCode = p_UserCode and LTRIM(LTRIM(a.Pwd))=LTRIM(LTRIM(p_Pwd));
        IF v_CheckHist>0 THEN
            v_RespStat := 1;
            v_RespMsg := 'Password already exists in the history. Please choose a different password!';
            GOTO proc_resp;
        END IF; 
        -- Update user
        UPDATE Users SET 
            ChangePwd = 0,
            Pwd = p_Pwd,
            --Salt = p_Salt,
            PwdChangeDate = SYSDATE, 
            Attempts = 0 
        WHERE UserCode = p_UserCode;
        	--Update Password History
        INSERT INTO UserPwdHists (UserCode,PwdOrder,Pwd,CreDtTm)
        VALUES(p_UserCode,v_MaxPwdOrder+1,v_OldPwd,SYSDATE);
        
        COMMIT;

    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            v_RespStat := 2;
            v_RespMsg := SQLERRM;
    END;

	-- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, v_RespMsg AS RespMessage
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;

