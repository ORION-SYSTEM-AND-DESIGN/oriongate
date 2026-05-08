CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_INFILEPARAMS"  
AS 
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Success'; 
    v_ParamValue VARCHAR2(1000):='';
    v_Data1 VARCHAR2(100):='';
    v_Data2 VARCHAR2(100):=''; 		
    v_Bank NUMBER:=0;
    V_BankCode varchar(100):='00';  
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
    --BANK_CODE
    SELECT COALESCE(a.ParamValue,'00') INTO v_BankCode FROM SysParams a  WHERE  a.ParamName='BANK_CODE';
     
    --FILE_LOCAL_OR_DB
    SELECT COALESCE(a.ParamValue,'0') INTO v_Data1 FROM SysParams a  WHERE  a.ParamName='FILE_LOCAL_OR_DB';
    --IN_TRANSFERS_FOLDER
    SELECT COALESCE(a.ParamValue,'') INTO v_Data2 FROM SysParams a  WHERE  a.ParamName='IN_TRANSFERS_FOLDER';
    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	
            cast(v_BankCode as int) as Code,
            v_Data1 as Data1,
            v_Data2 as Data2, 
            v_RespStat AS RespStatus, 
            v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
