--------------------------------------------------------
--  File created - Thursday-August-24-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTINCRPAYMENTSTATUSRESPONSESTAT
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTINCRPAYMENTSTATUSRESPONSESTAT" (
    p_TxnNo VARCHAR2,
    p_MsgId VARCHAR2,
    p_RespStatus INT,
    p_RespMessage CLOB,
    p_ReqMsgXML CLOB DEFAULT EMPTY_CLOB(),
    p_RespMsgXML CLOB DEFAULT EMPTY_CLOB()
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully';
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
        UPDATE AccountInCrPaymentStatusResponse SET
            RMsgId = p_MsgId,
            RStatId = p_RespStatus,
            RStatDesc = p_RespMessage,
            ReqMsg = p_ReqMsgXML,
            RespMsg = p_RespMsgXML
        WHERE TxnNo = p_TxnNo;
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            v_RespStat := 2;
            v_RespMsg := SQLERRM;   
    END;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage,
                P_TxnNo AS TxnNo
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
