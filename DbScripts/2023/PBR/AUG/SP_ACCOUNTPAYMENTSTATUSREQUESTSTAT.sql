--------------------------------------------------------
--  File created - Thursday-August-24-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTPAYMENTSTATUSREQUESTSTAT
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTPAYMENTSTATUSREQUESTSTAT" (
    p_TxnNo VARCHAR2,
    p_MsgId VARCHAR2,
    p_RespStatus INT,
    p_RespMessage VARCHAR2,
    p_ReqMsgXML CLOB DEFAULT EMPTY_CLOB(),
    p_RespMsgXML CLOB DEFAULT EMPTY_CLOB()
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully';
    v_OrgnlEndToEndId VARCHAR2(250) := '';
    v_proc_result SYS_REFCURSOR;
BEGIN
    --Select original EndtoEnd Id 
    SELECT OrgnlEndToEndId INTO v_OrgnlEndToEndId FROM ACCOUNTPAYMENTCHECKSTATUSREQUEST WHERE TxnNo=p_TxnNo AND ROWNUM = 1;

    BEGIN
        UPDATE ACCOUNTPAYMENTCHECKSTATUSREQUEST SET
            RMsgId = p_MsgId,
            RStatId =(CASE TRIM(p_RespMessage) WHEN 'ACSC' THEN 100 ELSE 200 END),
            RStatDesc = p_RespMessage,
            ReqMsg = p_ReqMsgXML,
            RespMsg = p_RespMsgXML
        WHERE OrgnlEndToEndId=v_OrgnlEndToEndId AND TxnNo = p_TxnNo; 

        UPDATE ACCOUNTTRANSFERSREQUEST 
        SET RStatId=(CASE TRIM(p_RespMessage) WHEN 'ACSC' THEN 100 ELSE 200 END),
            RMsgId=p_MsgId, 
            RStatDesc=p_RespMessage,
            RespMsg=p_RespMsgXML  
        WHERE EndToEndId=v_OrgnlEndToEndId  AND RStatId<>100;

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
