--------------------------------------------------------
--  File created - Thursday-August-24-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTPAYMENTSTATUSREQUESTADD
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTPAYMENTSTATUSREQUESTADD" (
    p_TxnId IN VARCHAR2,
    p_OrgnlEndToEndId IN VARCHAR2,
    p_AppCode IN INT,
    p_Apptoken  IN VARCHAR2 DEFAULT '',
    p_MakerId INT   DEFAULT 0
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully'; 
    v_TxnNo VARCHAR2(50) := ''; 
    v_BankCode VARCHAR2(10) := ''; 
    v_TxtMsg VARCHAR2(300) := '';  
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN

    -- Parameter validation */
    IF (p_TxnId IS NULL OR p_TxnId= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Txn Id is Null';
        GOTO proc_resp;
    END IF;
    IF (p_OrgnlEndToEndId IS NULL OR p_OrgnlEndToEndId= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'OrgnlEndToEndId is Null';
        GOTO proc_resp;
    END IF; 
    -- Select Bank Code 
    SELECT ParamValue INTO v_BankCode FROM SysParams WHERE ParamName = 'BANK_CODE' AND ROWNUM = 1;
    IF (v_BankCode='' or v_BankCode is null ) THEN     
        v_RespStat := 1;
        v_RespMsg  := 'Sending Bank Code [BANK_CODE]Not Maintained';
        GOTO proc_resp;
    END	IF;     

    BEGIN   
         -- Generate txn no
        v_TxnNo := fn_GenerateTxnNo();
        --Insert Record		 
        INSERT INTO  ACCOUNTPAYMENTCHECKSTATUSREQUEST(TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ClientAppCode)
		VALUES(v_TxnNo,p_TxnId,SYSDATE,p_OrgnlEndToEndId,v_BankCode,'',0,'','','',p_AppCode,p_Apptoken,p_AppCode);

        UPDATE ACCOUNTTRANSFERSREQUEST SET AppCode=99 WHERE EndToEndId=p_OrgnlEndToEndId;

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            v_RespStat := 2;
            v_RespMsg :=  '0 - Error(s) Occurred' || SQLERRM;  
    END;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage,
                v_TxnNo AS TxnNo
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
