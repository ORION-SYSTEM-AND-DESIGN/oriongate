--------------------------------------------------------
--  File created - Thursday-October-05-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_BPRPOSTCBSSETT
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_BPRPOSTCBSSETT" (    
    p_MakerId  IN NUMBER 
) AS
    v_RespStat NUMBER := 0;
    v_RespMsg VARCHAR2(150) := 'Record Loaded Successfully';     
    v_Data1 VARCHAR2(1000) := ''; 
    v_Data2 VARCHAR2(1000) := ''; 
    v_Data3 VARCHAR2(1000) := '';
    v_Data4 VARCHAR2(1000) := ''; 
    v_Data5 VARCHAR2(1000) := ''; 
    v_CBS_USER  VARCHAR2(1000) := ''; 
    v_CBS_PWD  VARCHAR2(1000) := '';
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN

        --SELECT DATA    

        SELECT CBS_USER,CBS_PWD 
        INTO v_CBS_USER,v_CBS_PWD 
        FROM ClientApps a
        WHERE a.ClientCode =10  AND ROWNUM = 1;        

        IF (v_CBS_USER='' or v_CBS_USER is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'API Parameter CBS_USER Not Maintained';
            GOTO proc_resp;
        END	IF; 
        IF (v_CBS_PWD='' or v_CBS_PWD is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'API Parameter CBS_PWD Not Maintained';
            GOTO proc_resp;
        END	IF;          

       GOTO proc_resp;

    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage, 
                v_CBS_USER as Data1,
                v_CBS_PWD as Data2,
                '' as Data3,
                 '' as Data4,
                  '' as Data5
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
