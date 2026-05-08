--------------------------------------------------------
--  File created - Thursday-August-24-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTPAYMENTSTATUSREQUESTPROCESS
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTPAYMENTSTATUSREQUESTPROCESS" (
    p_TxnNo IN VARCHAR2 
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully'; 
    v_Id VARCHAR2(100) := '';
    v_FilePath VARCHAR2(1000) := ''; 
    v_RequestURL  VARCHAR2(1000) := ''; 
    v_CertPath  VARCHAR2(1000) := ''; 
    v_CertPwd  VARCHAR2(1000) := ''; 
    v_MsgId VARCHAR2(100) := '';   
    v_OrgnlEndToEndId VARCHAR2(100) := ''; 
    v_BankId VARCHAR2(100) := '';
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN
    SELECT COUNT(Id) INTO v_Found FROM AccountPaymentCheckStatusRequest a WHERE a.TxnNo = p_TxnNo;
    IF v_Found = 0 THEN
        v_RespStat := 1;
        v_RespMsg  := 'Transaction No ' || p_TxnNo || '  Not Found';
        GOTO proc_resp;
    END IF;
    SELECT ParamValue INTO v_FilePath FROM SysParams WHERE ParamName = 'FILE_PATH'  AND ROWNUM = 1;
    SELECT ParamValue INTO v_RequestURL FROM SysParams WHERE ParamName = 'PAYMENT_CHECK_STATUS_URL'  AND ROWNUM = 1;
    SELECT ParamValue INTO v_CertPath FROM SysParams WHERE ParamName = 'CERT_PATH' AND ROWNUM = 1;
    SELECT ParamValue INTO v_CertPwd FROM SysParams WHERE ParamName = 'CERT_PWD'  AND ROWNUM = 1;

    IF (v_requesturl IS NULL OR v_requesturl = '') THEN
        v_respstat := 1;
        v_respmsg := 'Rswitch PAYMENT CHECK STATUS Endpoint Parameter [PAYMENT_CHECK_STATUS_URL] Not Maintained';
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

     --Select Data
    SELECT MsgId,OrgnlEndToEndId,BankCode
    INTO v_MsgId,v_OrgnlEndToEndId,v_BankId 
    FROM AccountPaymentCheckStatusRequest  WHERE TxnNo = p_TxnNo;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 
            p_TxnNo AS TxnNo, 
            v_MsgId AS MsgId, 
            SYSDATE AS CreDtTm,    
            v_OrgnlEndToEndId AS OrgnlEndToEndId, 
            v_BankId AS BankId, 
            v_FilePath AS destPath,
            v_FilePath ||'\'|| p_TxnNo || '.XML' AS destFile, 
            v_RequestURL AS RequestURL, 
            v_CertPath AS CertPath, 
            v_CertPwd AS CertPwd,
            v_RespStat AS RespStatus, 
            v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
