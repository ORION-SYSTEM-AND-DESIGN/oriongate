--------------------------------------------------------
--  File created - Wednesday-September-20-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTMODIFYREQUESTADD
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTMODIFYREQUESTADD" (
    p_TxnId         IN VARCHAR2,
    p_AcctId        IN VARCHAR2,
    p_AcctName      IN VARCHAR2 DEFAULT '',
    p_Ccy           IN VARCHAR2 DEFAULT '',
    p_Email         IN VARCHAR2 DEFAULT '',	
    p_PhoneNo       IN VARCHAR2 DEFAULT '',
    p_ProxyId       IN VARCHAR2 DEFAULT '',
    p_othrinfo      IN VARCHAR2 DEFAULT '',
    p_OperationType IN NUMBER DEFAULT 1,
    p_AppCode       IN NUMBER DEFAULT 0,
    p_CreatedBy     IN NUMBER DEFAULT 999
)
AS
    v_TxnNo             VARCHAR2(100) := '';
    v_TxnId             VARCHAR2(100);
    v_acctcode          NUMBER;
    v_RespStat          NUMBER := 0;
    v_RespMsg           VARCHAR2(150) := 'Record Saved Successfully';
    v_BankCode          VARCHAR2(100);
    v_BankName          VARCHAR2(100);
    v_OperationTypeName VARCHAR2(100);
    v_PlcAndNm          VARCHAR2(300);
    v_TxtMsg            VARCHAR2(300);
    v_CreDtTm           DATE;
    v_FilePath          VARCHAR2(32767); 
    v_RequestURL        VARCHAR2(32767);
    v_Accountcloseurl   VARCHAR2(32767);
    v_CertPath          VARCHAR2(32767);
    v_CertPwd           VARCHAR2(32767);
    v_AccountId         VARCHAR2(100);
    v_LoginUser         VARCHAR2(100);
    v_LoginPass         VARCHAR2(100);
    v_AttachdDocNm      VARCHAR2(100);
    v_BankBIC           VARCHAR2(20) := '';
    v_Ccy               VARCHAR2(20);
    v_Found             INT;
    v_Found2             INT;
    v_proc_result       SYS_REFCURSOR;
BEGIN
    
        -- Set default values for missing parameters
        v_Ccy := NVL(p_Ccy, 'RWF');

        -- Check if transaction Already Processed
        SELECT COUNT(Id) INTO v_Found FROM AccountModifyRequest a WHERE a.MsgId = p_TxnId;
        IF v_Found <> 0 THEN
            v_RespStat := 1;
            v_RespMsg := 'Transaction Id ' || p_TxnId || ' Already Used';
            GOTO proc_resp;
        END IF;

        -- Parameter validation
        IF p_OperationType = 0 OR p_OperationType IS NULL THEN
            v_RespStat := 1;
            v_RespMsg := 'Operation Type Not selected';
            GOTO proc_resp;
        END IF;

        IF p_OperationType NOT IN (1, 2, 3, 4, 5, 6, 7, 8) THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid Operation Type';
            GOTO proc_resp;
        END IF;

        IF p_TxnId IS NULL OR p_TxnId = '' THEN
            v_RespStat := 1;
            v_RespMsg := 'Transaction Processing Id is Null';
            GOTO proc_resp;
        END IF;

        v_TxnId := TRIM(p_TxnId);

        IF LENGTH(v_TxnId) > 28 THEN
            v_RespStat := 1;
            v_RespMsg := 'Txn Id ' || v_TxnId || ' Length is greater than 28';
            GOTO proc_resp;
        END IF;

        IF p_AcctId IS NULL OR p_AcctId = '' THEN
            v_RespStat := 1;
            v_RespMsg := 'Customer Account No is Null';
            GOTO proc_resp;
        END IF;

        IF p_OperationType IN (1, 2, 3, 4, 5, 6) THEN
            IF p_AcctName IS NULL OR p_AcctName = '' THEN
                v_RespStat := 1;
                v_RespMsg := 'Customer Account Name is Null';
                GOTO proc_resp;
            END IF;

            IF v_Ccy IS NULL OR v_Ccy = '' THEN
                v_RespStat := 1;
                v_RespMsg := 'Customer Account Currency is Null';
                GOTO proc_resp;
            END IF;

            IF p_PhoneNo IS NULL OR p_PhoneNo = '' THEN
                v_RespStat := 1;
                v_RespMsg := 'Customer Phone No is Null';
                GOTO proc_resp;
            END IF;

            IF p_othrinfo IS NULL OR p_othrinfo = '' THEN
                v_RespStat := 1;
                v_RespMsg := 'Reason for Modification is Null';
                GOTO proc_resp;
            END IF;

            -- Check Whether Account was maintained through our gateway
            SELECT COUNT(Id) INTO v_Found FROM AccountOpeningRequest a WHERE a.AcctId = p_AcctId AND a.RStatId = 100;
            IF v_Found = 0 THEN
                SELECT COUNT(Id) INTO v_Found2 FROM AccountOpeningRequestHist a WHERE a.AcctId = p_AcctId AND a.RStatId = 100;
                IF v_Found2 = 0 THEN            
                    v_RespStat := 1;
                    v_RespMsg := 'Account ' || p_AcctId || ' Not Found in OrionGate Database. Not Registered through OrionGate Solution';
                    GOTO proc_resp;
                END IF;
            END IF;             
            IF v_Found <> 0 THEN
                SELECT  
                    NVL(a.AcctId, ''),
                    NVL(a.Idno,''),
                    TO_CHAR(NVL(a.Acctcode,0)),
                    TO_CHAR(NVL(a.Acctcode,0)),
                    NVL(a.Acctcode,0)
                INTO    v_AccountId,
                        v_LoginUser,
                        v_LoginPass,
                        v_AttachdDocNm,
                        v_acctcode
                FROM AccountOpeningRequest a
                WHERE a.AcctId = p_AcctId AND a.RStatId = 100;
            END IF;
            IF v_Found2 <> 0 THEN
                IF v_AccountId IS NULL OR v_AccountId = '' THEN
                    -- Check History
                    SELECT NVL(a.AcctId, ''),
                            NVL(a.Idno,''),
                            TO_CHAR(NVL(a.Acctcode,0)),
                            TO_CHAR(NVL(a.Acctcode,0)),
                            NVL(a.Acctcode,0)
                    INTO    v_AccountId,
                            v_LoginUser,
                            v_LoginPass,
                            v_AttachdDocNm,
                            v_acctcode
                    FROM AccountOpeningRequestHist a
                    WHERE a.AcctId = p_AcctId AND a.RStatId = 100;
                END IF;
            END IF;
        END IF;

        IF p_OperationType IN (7, 8) THEN
            IF p_ProxyId IS NULL OR p_ProxyId = '' THEN
                v_RespStat := 1;
                v_RespMsg := 'Customer Proxy Id/Alias Name is Null';
                GOTO proc_resp;
            END IF;
        END IF;

        IF v_Ccy IS NULL OR v_Ccy = '' THEN
            v_Ccy := 'RWF';
        END IF;

        IF v_Ccy <> 'RWF' THEN
            v_RespStat := 1;
            v_RespMsg := 'Invalid Currency ' || v_Ccy;
            GOTO proc_resp;
        END IF;
        ---Proxy validation		
		IF (p_OperationType IN (7,8) ) THEN		 
			IF (p_ProxyId='' OR p_ProxyId is null ) THEN	
                v_RespStat := 1;
                v_RespMsg := 'Customer Proxy Id/Alias Name is Null ';
                GOTO proc_resp;
			END IF;	
            
			IF(LENGTH(p_ProxyId)<>11) THEN 	
				v_RespStat := 1;
                v_RespMsg := 'Proxy Id '||p_ProxyId||' Required Length is 11 Characters';
                GOTO proc_resp;
			END	IF;		 
		END IF;

        -- Get parameter values from SysParams table
        FOR rec IN(
            SELECT CASE WHEN a.ParamName = 'BANK_CODE' THEN a.ParamValue END AS BankCode,
                   CASE WHEN a.ParamName = 'BANK_NAME' THEN a.ParamValue END AS BankName,
                   CASE WHEN a.ParamName = 'FILE_PATH' THEN a.ParamValue END AS FilePath,
                   CASE WHEN a.ParamName = 'ACCOUNT_MOD_URL' THEN a.ParamValue END AS RequestURL,
                   CASE WHEN a.ParamName = 'ACCOUNT_CLOSE_URL' THEN a.ParamValue END AS Accountcloseurl,
                   CASE WHEN a.ParamName = 'CERT_PATH' THEN a.ParamValue END AS CertPath,
                   CASE WHEN a.ParamName = 'CERT_PWD' THEN a.ParamValue END AS CertPwd,
                   CASE WHEN a.ParamName = 'BANK_SWIFT' THEN a.ParamValue END AS BankBIC
            FROM SysParams a
            WHERE a.ParamName IN (
                'FILE_PATH','ACCOUNT_MOD_URL','CERT_PATH','CERT_PWD','BANK_SWIFT',
                'BANK_CODE','BANK_NAME','ACCOUNT_CLOSE_URL'
            )
        )LOOP
            v_BankCode := NVL(rec.BankCode, v_BankCode);
            v_BankName := NVL(rec.BankName, v_BankName);
            v_FilePath := NVL(rec.FilePath, v_FilePath);
            v_RequestURL := NVL(rec.RequestURL, v_RequestURL);
            v_Accountcloseurl := NVL(rec.Accountcloseurl, v_Accountcloseurl);
            v_CertPath := NVL(rec.CertPath, v_CertPath);
            v_CertPwd := NVL(rec.CertPwd, v_CertPwd);
            v_BankBIC := NVL(rec.BankBIC, v_BankBIC);
        END LOOP;

        IF v_BankCode IS NULL OR v_BankCode = '' THEN
          v_BankCode := '000';
        END IF;

        IF v_BankName IS NULL OR v_BankName = '' THEN
          v_BankName := 'No Bank Name';
        END IF;

        IF p_OperationType = 1 THEN
            -- insert new account
            v_PlcAndNm := 'INSE|account';
            v_TxtMsg := v_BankCode || '|' || p_AcctId; --'bank code|account number|currency code';
        ELSIF p_OperationType = 2 THEN
            -- delete old account
            v_PlcAndNm := 'DELT|account';
            v_TxtMsg := v_BankCode || '|' || p_AcctId; --'bank code|account number|currency code';
        ELSIF p_OperationType = 3 THEN
            -- insert new phone (or any other alias data)
            v_PlcAndNm := 'INSE|MSISDN';
            v_TxtMsg := p_PhoneNo; --'bank code|account number|currency code';
        ELSIF p_OperationType = 4 THEN
            -- delete existing phone alias (or any other alias data)
            v_PlcAndNm := 'DELT|MSISDN';
            v_TxtMsg := p_PhoneNo; --'bank code|account number|currency code';
        ELSIF p_OperationType = 5 THEN
            -- Suspend Account
            v_PlcAndNm := 'DELT';
            v_TxtMsg := ''; 
        ELSIF p_OperationType = 6 THEN
            -- Reactivate Suspended Account
            v_PlcAndNm := 'INSE';
            v_TxtMsg := '';
        ELSIF p_OperationType = 7 THEN
            -- Add proxy existing Proxy_id
            v_PlcAndNm := 'INSE|nickname';--+coalesce(@ProxyId,'');
            v_TxtMsg := NVL(p_ProxyId, p_AcctId);  
        ELSIF p_OperationType = 8 THEN
            -- Update Proxy_id to an existing account_id
            v_PlcAndNm := 'INSE|nickname';--'INSE|'+coalesce(@ProxyId,'');
            v_TxtMsg := NVL(p_ProxyId, p_AcctId);  
        END IF;

        IF p_OperationType = 5 THEN
            IF v_Accountcloseurl IS NULL OR v_Accountcloseurl = '' THEN
                v_RespStat := 2;
                v_RespMsg := 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_CLOSE_URL] Not Maintained';
                GOTO proc_resp;
            END IF;
            v_RequestURL := v_Accountcloseurl;
        ELSE
            IF v_RequestURL IS NULL OR v_RequestURL = '' THEN
                v_RespStat := 2;
                v_RespMsg := 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_MOD_URL] Not Maintained';
                GOTO proc_resp;
            END IF;
        END IF;

        IF v_FilePath IS NULL OR v_FilePath = '' THEN
            v_RespStat := 2;
            v_RespMsg := 'File Destination Path [FILE_PATH] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF v_CertPath IS NULL OR v_CertPath = '' THEN
            v_RespStat := 2;
            v_RespMsg := 'Certificate File Path [CERT_PATH] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF v_CertPwd IS NULL OR v_CertPwd = '' THEN
            v_RespStat := 2;
            v_RespMsg := 'Certificate Password [CERT_PWD] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF v_BankBIC IS NULL OR v_BankBIC = '' THEN
            v_RespStat := 2;
            v_RespMsg := 'Bank Swift Code Not Maintained';
            GOTO proc_resp;
        END IF;
        BEGIN
        -- Generate Transaction No
        v_TxnNo := fn_GenerateTxnNo();

        -- Insert Record
        INSERT INTO AccountModifyRequest (
            TxnNo, 
            MsgId, 
            CreDtTm, 
            AcctId, 
            AcctName, 
            AcctEmail, 
            AcctPhoneNo, 
            Ccy, 
            BkCode, 
            BkName, 
            PlcAndNm, 
            TxtMsg, 
            ProxyId, 
            othrinfo, 
            OperationType, 
            ClientAppCode
        )
        VALUES (
            v_TxnNo, 
            v_TxnId, 
            SYSDATE, 
            p_AcctId, 
            NVL(p_AcctName, ''), 
            NVL(p_Email, ''), 
            NVL(p_PhoneNo, ''), 
            v_Ccy, 
            NVL(v_BankCode, ''), 
            NVL(v_BankName, ''), 
            NVL(v_PlcAndNm, ''), 
            NVL(v_TxtMsg, ''), 
            NVL(p_ProxyId, ''), 
            p_othrinfo, 
            p_OperationType, 
            p_AppCode
        );
        COMMIT; 

    EXCEPTION
        WHEN OTHERS THEN
            v_RespStat := 2;
            v_RespMsg := '0 - Error(s) Occurred: ' || SQLERRM;
            ROLLBACK;
    END;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	
            v_TxnNo AS TxnNo, 
            v_TxnId AS MsgId, 
            SYSDATE AS CreDtTm, 
            p_AcctId AS AcctId, 
            NVL(p_AcctName, '') AS AcctName, 
            NVL(p_Email, '') AS AcctEmail, 
            NVL(p_PhoneNo, '') AS AcctPhoneNo, 
            v_Ccy AS Ccy, 
            NVL(v_BankCode, '') AS BkCode, 
            NVL(v_BankName, '') AS BkName, 
            v_BankBIC AS BIC, 
            NVL(v_PlcAndNm, '') AS XtnsnPlcAndNm, 
            NVL(v_TxtMsg, '') AS XtnsnTxt, 
            v_LoginUser AS LoginUser, 
            v_LoginPass AS LoginPass, 
            v_AttachdDocNm AS AttachdDocNm, 
            v_FilePath  as destPath,
            v_FilePath || '\' || v_TxnNo || '.XML' AS destFile, 
            v_RequestURL RequestURL, 
            v_CertPath AS CertPath, 
            v_CertPwd AS CertPwd, 
            NVL(v_PlcAndNm, '') AS XtnsnPlcAndNmINSE, 
            p_othrinfo AS XtnsnTxtINSE,
            CASE p_OperationType WHEN 8 THEN 'DELT|' || NVL(p_ProxyId, '') ELSE 'DELT|' END AS XtnsnPlcAndNmDEL,
            NVL(p_othrinfo,p_ProxyId) AS XtnsnTxtDEL, 
            p_ProxyId AS ProxyId, 
            p_OperationType AS OperationType, 
            NVL(p_ProxyId, '') AS othrinfo, 
            v_acctcode AS acctcode,
            CASE p_OperationType WHEN 6 THEN 'INSE' WHEN 2 THEN 'DELT' WHEN 3 THEN 'INSE' ELSE 'UPDT' END AS ModScpIndctnheader, 
            CASE p_OperationType WHEN 5 THEN 'INSE' WHEN 6 THEN 'INSE' WHEN 2 THEN 'INSE' WHEN 3 THEN 'INSE'  ELSE 'UPDT' END AS ModScpIndctnbody,
            v_RespStat AS RespStatus, 
            v_RespMsg AS RespMessage
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
