CREATE OR REPLACE PROCEDURE SP_CLIENTCBSSETTS 
( 
    p_AppCode IN NUMBER, 
	p_CreatedBy  IN NUMBER 
) 
IS 	 
	v_RespStat NUMBER := 0;
	v_RespMsg VARCHAR2(250) := 'Client Created Successfully Pending Approval.';  
    v_ClientCode NUMBER :=0;
    v_ClientName VARCHAR2(100):='';
    v_ClientStat NUMBER :=0;
	v_ClientAppName VARCHAR2(100):='';
    v_ClientAppStat NUMBER :=0;
    v_Check INT; 
    v_proc_result SYS_REFCURSOR; 
BEGIN  
        
        SELECT a.ClientCode,b.ClientName,b.ClientStat,a.AppName,a.AppStat 
        INTO v_ClientCode,v_ClientName,v_ClientStat,v_ClientAppName,v_ClientAppStat  
        FROM ClientApps a,Clients b
		WHERE a.ClientCode=b.ClientCode AND a.AppCode=p_AppCode;         
		 --- Validate
		IF (v_ClientCode=0 or v_ClientCode is null) THEN 
			v_RespStat := 1;
			v_RespMsg := 'Invalid client details!';
			GOTO proc_resp;
		End	If;
		--Update Client App and CBS sett
		Update ClientApps set AppStat=v_ClientStat where ClientCode=v_ClientCode;
		Update ClientCBSSetts set CBSSettStat=v_ClientStat where ClientCode=v_ClientCode;

		IF (v_ClientStat<>1) THEN  
            v_RespStat := 1;
			v_RespMsg := 'Invalid Client Status!!';
			GOTO proc_resp;
		END	IF;
        
        OPEN v_proc_result FOR    
        SELECT a.Id,
        a.AppCode,
        a.ClientCode,
        a.CBSSettCode,
        a.CBSSettName,
        a.CBSSettEndPoint,
        a.CBSSettDescr,
        a.CBSSettUsr,
        a.CBSSettPwd,
        a.CBSSettCertPath,
        a.CBSSettCertPwd
        ,a.CreDtTm,
        a.CreatedBy,
        a.CBSSettStat,
        coalesce((select  c.StatName from StatusTypes c where c.StatCode=a.CBSSettStat AND ROWNUM=1 ),'') as CBSSettStatName,
        coalesce((select u.UserName from Users u where u.UserCode=a.CreatedBy AND ROWNUM=1),'') as Maker		
        FROM ClientCBSSetts a
        Where a.AppCode=p_AppCode;
 
    -- Create response 	 
	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;