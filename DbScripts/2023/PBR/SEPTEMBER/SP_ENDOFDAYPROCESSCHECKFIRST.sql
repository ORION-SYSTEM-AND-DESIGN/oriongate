--------------------------------------------------------
--  File created - Thursday-August-31-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ENDOFDAYPROCESSCHECKFIRST
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ENDOFDAYPROCESSCHECKFIRST" (
    p_CreatedBy IN INT DEFAULT 99
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'End of Day Process Validation Completed'; 
    v_ItemCount NUMBER;
    v_EndOfDate DATE;
    v_proc_result SYS_REFCURSOR;
BEGIN   
     v_ItemCount := 0;
     v_EndOfDate := TRUNC(SYSDATE); 
    --Check Account Lookup
    SELECT COUNT(a.TxnNo) INTO v_ItemCount FROM AccountLookUpRequest a WHERE TRUNC(CreDtTm)<v_EndOfDate;
    --Check Out Transfer
    IF(v_ItemCount=0) THEN 
        SELECT COUNT(a.TxnNo) INTO v_ItemCount FROM AccountTransfersRequest a WHERE TRUNC(CreDtTm)<v_EndOfDate;
    END IF;
    --Check In Transfer
    IF(v_ItemCount=0) THEN 
        SELECT COUNT(a.TxnNo) INTO v_ItemCount FROM Transfers a where TRUNC(a.ProcDate)<v_EndOfDate;
    END IF;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	
            v_ItemCount as Data1,
            v_RespStat AS RespStatus, 
            v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
