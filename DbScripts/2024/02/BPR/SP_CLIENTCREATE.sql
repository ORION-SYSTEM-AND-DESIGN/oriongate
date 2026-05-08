create or replace PROCEDURE SP_CLIENTCREATE 
( 
    p_ClientName IN VARCHAR2,
	p_EMail IN VARCHAR2,
	p_Contacts IN VARCHAR2,
	p_PAddress IN VARCHAR2,
	p_CreatedBy  IN NUMBER,
	p_AppId IN VARCHAR2,
	p_AppKey IN VARCHAR2,
	p_Salt IN VARCHAR2
  
) 
IS  
	v_Code NUMBER;
    v_AppCode NUMBER;
	v_RespStat NUMBER := 0;
	v_RespMessage VARCHAR2(250) := 'Client Created Successfully Pending Approval.'; 
    v_Contacts VARCHAR2(200) := '';
    v_PAddress VARCHAR2(200) := '';
    v_Check INT;
    v_ActionData MC_ACTION_DATA_TABLE := MC_ACTION_DATA_TABLE();
    v_proc_result SYS_REFCURSOR;
BEGIN     
      v_Contacts:= TRIM(p_Contacts);
      v_PAddress := TRIM(p_PAddress); 

    IF (v_Contacts='' or v_Contacts is null) THEN
        v_Contacts := '000-00000000';
    END IF;
    IF (v_PAddress='' or v_PAddress is null) THEN
        v_PAddress := 'admin@gmail.com';
    END IF;
    -- Validate		
    IF (p_ClientName='' or p_ClientName is null) THEN
        v_RespStat := 1;
        v_RespMessage := 'Client Name OR App Not Provided!';
        GOTO proc_resp;
     END IF;
     IF (p_EMail='' or p_EMail is null) THEN
        v_RespStat := 1;
        v_RespMessage := 'Client Email Not Provided!';
        GOTO proc_resp;
     END IF;
     IF (p_AppId='' or p_AppId is null) THEN
        v_RespStat := 1;
        v_RespMessage := 'Client App Id Not Created!';
        GOTO proc_resp;
     END IF;
     IF (p_AppKey='' or p_AppKey is null) THEN
        v_RespStat := 1;
        v_RespMessage := 'Client App Key Not Created!';
        GOTO proc_resp;
     END IF;
     IF (p_Salt='' or p_Salt is null) THEN
        v_RespStat := 1;
        v_RespMessage := 'Client App Salt Not Created!';
        GOTO proc_resp;
     END IF;

    --Validate Maker Id  
    SELECT COUNT(Id) INTO v_Check FROM Users a WHERE a.UserCode = p_CreatedBy;
    IF v_Check = 0 THEN
        v_RespStat := 1;
        v_RespMessage := 'Invalid Maker User Details!';
        GOTO proc_resp;
    END IF;
    --Validate Client Name
    SELECT COUNT(Id) INTO v_Check FROM Clients a WHERE TRIM(a.ClientName)= TRIM(p_ClientName);
    IF v_Check > 0 THEN
        v_RespStat := 1;
        v_RespMessage := 'Client Name '|| p_ClientName ||' Already Exists!';
        GOTO proc_resp;
    END IF;   

    BEGIN         
        --INSERT CLIENT FIRST 
        --SELECT  sq_ClientCode.NEXTVAL INTO v_Code FROM dual;
        v_Code := sq_ClientCode.NEXTVAL; 
        INSERT INTO Clients(
            ClientCode,
            ClientName,
            EMail,
            Contacts,
            PAddress,
            CreateDate,
            CreatedBy,
            ClientStat,
            CLIENTTYPE
        )
        VALUES(
            v_Code,
            TRIM(p_ClientName),
            TRIM(p_EMail),
            TRIM(v_Contacts),
            TRIM(v_PAddress),
            SYSDATE,
            p_CreatedBy,
            0,
            '00000'
        );
        --INSERT CLIENT APP
        
        v_AppCode:=sq_AppCode.NEXTVAL;
       
        INSERT INTO ClientApps(
            AppCode, 
            ClientCode,
            AppName,
            AppStat,
            AppId,
            AppKey,
            CreateDate,
            Salt,
            PYMT_IN_GL,
            ACC_OPEN_CALLBACK,
            ACC_AMEND_CALLBACK,
            PYMT_OUT_CALLBACK,
            PYMT_RVS_CALLBACK,
            PYMT_CUSTINFO_CALLBACK,
            PYMT_IN_CALLBACK,
            PYMT_CHECK_STAT_CALLBACK,
            AUTH_TOKEN_CALLBACK,
            CALLBACK_USER,
            CALLBACK_PWD,
            CALLBACK_BANKID,
            CALLBACK_BRANCHID,
            CBS_USER,
            CBS_PWD,
            CERT_PATH,
            CERT_PWD,
            CALLBACK_CODE,
            AUTH_TOKEN_DATA
        )
        VALUES
        (
            v_AppCode,
            v_Code,
            TRIM(p_ClientName) || ' App',
            0,
            TRIM(p_AppId),
            TRIM(p_AppKey),
            SYSDATE,
            TRIM(p_Salt),
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '', 
            ''
        );    
        
        
        v_ActionData.EXTEND();
        v_ActionData(v_ActionData.COUNT()) := MC_ACTION_DATA_TYPE(
        'ClientName',
        'Client Name',
        p_ClientName, 
        '',
        p_ClientName,
        p_ClientName,
        'Clients',
        'ClientCode',
        v_Code);     
          -- Create MC Action
		sp_CreateMCAction(1, 20, v_Code, p_CreatedBy, 0, v_ActionData);
        
        
    COMMIT;
    
      --v_RespMessage := 'Client ' || p_ClientName || ' -App Saved Pending approval.';
      
	EXCEPTION
		WHEN OTHERS THEN
            ROLLBACK;
			v_RespMessage := SQLERRM;
			v_RespStat := 2;
    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 
            v_RespStat AS RespStatus,
            v_RespMessage AS RespMessage FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;