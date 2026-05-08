create or replace PROCEDURE SP_UPDATEPOSTINGDATA ( 
    p_TransferCode IN NUMBER,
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
        UPDATE Transfers SET 
            CBSRef =p_CBSRef, 
            CBSMessage =SUBSTR(p_CBSMessage,0,299), 
            Status =p_Status,
            CBSRespData=p_CBSRespData
		WHERE TransferCode =p_TransferCode;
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
