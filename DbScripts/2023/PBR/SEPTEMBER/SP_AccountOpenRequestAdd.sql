--------------------------------------------------------
--  File created - Wednesday-September-20-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTOPENREQUESTADD
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTOPENREQUESTADD" (
    p_txnid          IN VARCHAR2,
    p_acctid         IN VARCHAR2,
    p_acctnm         IN VARCHAR2,
    p_ccy            IN VARCHAR2,
    p_idno           IN VARCHAR2,
    p_phoneno        IN VARCHAR2,
    p_dob            IN VARCHAR2,
    p_cityofbirth    IN VARCHAR2 DEFAULT '',
    p_ctryofbirth    IN VARCHAR2 DEFAULT '',
    p_ctryofopr      IN VARCHAR2 DEFAULT '',
    p_emailadr       IN VARCHAR2 DEFAULT '',
    p_othrinfo       IN VARCHAR2 DEFAULT '',
    p_proxyid        IN VARCHAR2 DEFAULT '',
    p_appcode        IN NUMBER DEFAULT 0,
    p_createdby      IN NUMBER DEFAULT 999
)
AS
    v_Code NUMBER;
    v_respstat NUMBER := 0;
    v_respmsg VARCHAR2(250) := 'Record Saved Successfully.';
    v_TxnNo VARCHAR2(100) := '';
    v_CreDtTm DATE;
    --v_OrgRegnDt VARCHAR2(20);
    --v_OrgRegnDtData DATE;
    v_dobData VARCHAR2(100);
    v_FilePath VARCHAR2(1000);
    v_BkNm VARCHAR2(100);
    v_BkId VARCHAR2(100);
    v_BankBIC VARCHAR2(20) := '';
    v_RequestURL VARCHAR2(32767);
    v_CertPath  VARCHAR2(1000);
    v_CertPwd VARCHAR2(4000);
    v_proxyid VARCHAR2(100);
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
        -- Get settings
        -- Settings
        SELECT ParamValue INTO v_FilePath FROM SysParams WHERE ParamName = 'FILE_PATH';
        SELECT ParamValue INTO v_RequestURL FROM SysParams WHERE ParamName = 'ACCOUNT_REQ_URL';
        SELECT ParamValue INTO v_CertPath FROM SysParams WHERE ParamName = 'CERT_PATH';
        SELECT ParamValue INTO v_CertPwd FROM SysParams WHERE ParamName = 'CERT_PWD';
        SELECT ParamValue INTO v_BankBIC FROM SysParams WHERE ParamName = 'BANK_SWIFT';
        SELECT ParamValue INTO v_BkNm FROM SysParams WHERE ParamName = 'BANK_NAME';
        SELECT ParamValue INTO v_BkId FROM SysParams WHERE ParamName = 'BANK_CODE';
        --SELECT ParamValue INTO v_OrgRegnDt FROM SysParams WHERE ParamName = 'BK_REG_DATE';
         
        --v_OrgRegnDt := NVL(v_OrgRegnDt,'01-JAN-1990');         
        --v_OrgRegnDtData :=TO_DATE(v_OrgRegnDt, 'DD-MM-YY');  
        --v_dobData:=TO_DATE(p_dob);         
        -- Parameter validation
        IF (p_txnid IS NULL OR p_txnid = '') THEN
            v_respstat := 1;
            v_respmsg := 'Transaction Processing No Missing/Must be Unique';
             GOTO proc_resp;
        END IF;

        IF (LENGTH(p_txnid) > 28) THEN
            v_respstat := 1;
            v_respmsg := 'Txn Id ' || p_txnid || ' is more than 28 Characters';
             GOTO proc_resp;
        END IF;

        IF (p_acctid IS NULL OR p_acctid = '') THEN
            v_respstat := 1;
            v_respmsg := 'Customer Account No is Missing';
            GOTO proc_resp;
        END IF;

        IF (p_acctnm IS NULL OR p_acctnm = '') THEN
            v_respstat := 1;
            v_respmsg := 'Customer Account Name is Missing';
            GOTO proc_resp;
        END IF;

        IF (p_ccy IS NULL OR p_ccy = '') THEN
            v_respstat := 1;
            v_respmsg := 'Currency is Missing';
            GOTO proc_resp;
        END IF;

        IF (v_bkid IS NULL OR v_bkid = '') THEN
            v_respstat := 1;
            v_respmsg := 'Bank/Organization Code/Id is Missing';
            GOTO proc_resp;
        END IF;

        IF (v_bknm IS NULL OR v_bknm = '') THEN
            v_respstat := 1;
            v_respmsg := 'Bank/Organization Name is Missing';
            GOTO proc_resp;
        END IF;

        IF (p_idno IS NULL OR p_idno = '') THEN
            v_respstat := 1;
            v_respmsg := 'Account Operator National Id/Passport No is Missing';
            GOTO proc_resp;
        END IF;

        IF (p_phoneno IS NULL OR p_phoneno = '') THEN
            v_respstat := 1;
            v_respmsg := 'Account Operator Phone No is Missing';
            GOTO proc_resp;
        END IF;
        ---Proxy validation
		IF (LENGTH(p_proxyid)>0) AND (LENGTH(p_proxyid)<>11) THEN		 
			v_respstat := 1;
            v_respmsg := 'Proxy Id '||p_proxyid||' Required Length is 11 Characters';
            GOTO proc_resp; 			 
		END IF;

        -- Check if transaction Already Processed
        SELECT COUNT(Id) INTO v_Found  FROM AccountOpeningRequest WHERE TxnId = p_txnid;    
        IF v_Found > 0 THEN
            v_respstat := 1;
            v_respmsg := 'Transaction Id ' || p_txnid || ' Already Used/Must be Unique';
            GOTO proc_resp;
        END IF;

        -- Check if Account Already Processed
        SELECT COUNT(Id) INTO v_Found FROM AccountOpeningRequest WHERE AcctId = p_acctid AND RStatId = 100;    
        IF v_Found > 0 THEN
            v_respstat := 1;
            v_respmsg := 'Account Id ' || p_acctid || ' Already Registered';
            GOTO proc_resp;
         END IF;

        -- Check if Account Already Processed in the history table
        /*
        SELECT COUNT(Id) INTO v_Found FROM AccountOpeningRequestHist WHERE AcctId = p_acctid AND RStatId = 100;    
        IF v_Found > 0 THEN
            v_respstat := 1;
            v_respmsg := 'Account Id ' || p_acctid || ' Already Registered';
            GOTO proc_resp;
        END IF;
        */
        -- Remove Proxy from Account Opening (Note: ProxyId is not being used in the code currently)
        v_proxyid := '';

        IF (v_requesturl IS NULL OR v_requesturl = '') THEN
            v_respstat := 1;
            v_respmsg := 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_REQ_URL] Not Maintained';
            GOTO proc_resp;
         END IF;

        IF (v_filepath IS NULL OR v_filepath = '') THEN
            v_respstat := 1;
            v_respmsg := 'File Destination Path [FILE_PATH] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF (v_certpath IS NULL OR v_certpath = '') THEN
            v_respstat := 1;
            v_respmsg := 'Certificate File Path [CERT_PATH] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF (v_certpwd IS NULL OR v_certpwd = '') THEN
            v_respstat := 1;
            v_respmsg := 'Certificate Password [CERT_PWD] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        IF (v_bankbic IS NULL OR v_bankbic = '') THEN
            v_respstat := 1;
            v_respmsg := 'Bank Swift Code [BANK_SWIFT] Parameter Not Maintained';
            GOTO proc_resp;
        END IF;

        -- Generate Transaction No
        v_TxnNo := fn_GenerateTxnNo();

        -- Generate code
        SELECT sq_AccountCode.NEXTVAL INTO v_code FROM DUAL;

        INSERT INTO AccountOpeningRequest (
            TxnNo,
            acctcode,
            TxnId,
            msgId,
            CreDtTm,
            acctId,
            acctnm,
            ccy,
            bkId,
            bkNm,
            dob,
            cityofbirth,
            ctryofbirth,
            ctryofopr,
            idno,
            phoneno,
            emailadr,
            ProxyId,
            PlcAndNm,
            othrinfo,
            RMsgId,
            RStatId,
            RStatDesc,
            ReqMsg,
            respmsg,
            ClientAppCode
        )
        VALUES (
            v_txnno,
            v_code,
            p_txnid,
            p_txnid,
            SYSDATE,
            p_acctid,
            p_acctnm,
            p_ccy,
            v_bkid,
            v_bknm,
            p_dob,
            COALESCE(p_cityofbirth, 'KGL'),
            COALESCE(p_ctryofbirth, 'RW'),
            COALESCE(p_ctryofopr, 'RW'),
            p_idno,
            p_phoneno,
            p_emailadr,
            COALESCE(v_proxyid, ''),
            CASE WHEN LENGTH(v_proxyid) > 0 THEN 'INSE|nickname' ELSE '' END,
            p_othrinfo,
            '',
            '',
            '',
            '',
            '',
            p_appcode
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
            SELECT v_txnno as txnno,
                    v_code as acctcode,
                    p_txnid AS TxnId,
                    p_txnid AS msgId,
                    SYSDATE AS CreDtTm,
                    p_acctid as acctid,
                    p_acctnm as acctnm,
                    p_ccy as ccy,
                    v_bkid as bkid,
                    v_bknm as bknm,
                    p_dob as dob,
                    COALESCE(p_cityofbirth, 'KGL') as cityofbirth,
                    COALESCE(p_ctryofbirth, 'RW') as ctryofbirth,
                    COALESCE(p_ctryofopr, 'RW') as ctryofopr,
                    p_idno as idno,
                    p_phoneno as phoneno,
                    p_emailadr as emailadr,
                    p_othrinfo as othrinfo,
                    COALESCE(v_proxyid, '') as proxyid,
                    CASE WHEN LENGTH(v_proxyid) > 0 THEN 'INSE|nickname' ELSE '' END AS PlcAndNm,
                    '01-JAN-1990' AS orgregndt,
                    'ENAB' AS acctStat,
                    'BIZZ' AS AdrTp,
                    v_filepath AS destPath,
                    v_filepath || '\' || v_txnno || '.XML' AS destFile,
                    v_requesturl AS RequestURL,
                    v_certpath AS CertPath,
                    v_certpwd AS CertPwd,
                    v_bankbic AS BankBIC,
                    v_respstat AS respstatus,
                    v_respmsg AS RespMessage
                    FROM DUAL; 
 
    DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
