create or replace PROCEDURE SP_UPDATEPOSTOUTDATA ( 
    p_TxnNo IN VARCHAR2,
	p_CBSRef IN VARCHAR2 DEFAULT '',
	p_CBSMessage IN VARCHAR2 DEFAULT '',
	p_CBSRespData IN VARCHAR2 DEFAULT '',
	p_Status IN NUMBER DEFAULT 0
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully'; 
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN     

    BEGIN    
        UPDATE ACCOUNTTRANSFERSREQUEST SET  
             CBSRESPDATA=p_CBSRespData,
             CBSREF=p_CBSRef,
             CBSMSG=p_CBSMessage,
             CBSSTAT=p_Status,
             --EndToEndId=CASE WHEN p_Status=1 THEN p_CBSRef ELSE EndToEndId END,
             Rstatid=CASE WHEN p_Status=1 THEN 0 ELSE 3 END,
             rstatdesc=CASE WHEN p_Status>1 THEN SUBSTR(p_CBSMessage,0,299) ELSE '' END 
		WHERE TXNNO =p_TxnNo;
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
                v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;