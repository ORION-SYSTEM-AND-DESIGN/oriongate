create or replace PROCEDURE "SP_AUDITTRAILS" (
    p_DateFrom IN DATE,
    p_DateTo IN DATE,
    p_UserCode IN INT DEFAULT 0,
    p_ModuleId IN INT DEFAULT 0, 
    p_MakerId IN INT DEFAULT 0
) 
AS
    v_FromDate DATE;
    v_ToDate DATE;
    v_proc_result SYS_REFCURSOR;
BEGIN
    -- Convert parameters to dates
    v_FromDate := TRUNC(p_DateFrom);
    v_ToDate := TRUNC(p_DateTo);        
		 
    IF p_UserCode=0 THEN--All 
        OPEN v_proc_result FOR
        SELECT 
            a.Id,
            a.Id  as AdtTrlId,
            a.UserCode,
            coalesce((select  ma.UserName|| '-' ||  ma.FullNames  from Users ma where a.UserCode=ma.UserCode),'') as UserName,
            a.ActionDescr as ActionDescr,
            a.MdlFunction as ModuleName,
            coalesce(a.AuditDate,SYSDATE) as AuditDate,
            coalesce(a.ClntIP,'127.0.0.0') as IPAddress,
            coalesce(a.Browser,'') as Browser,
            a.Location_,
            '' as OperatorName,
            '' as ClientName
        FROM ADT_TRL a
        Where a.ModuleId=1 and  TRUNC(a.AuditDate) between v_FromDate AND v_ToDate
        UNION ALL
        SELECT 
            a.Id,
            a.Id  as AdtTrlId,
            a.UserCode,
            coalesce((select  ma.UserName|| '-' ||  ma.FullNames  from Users ma where a.UserCode=ma.UserCode),'') as UserName,
            a.ActionDescr as ActionDescr,
            a.MdlFunction as ModuleName,
            coalesce(a.AuditDate,SYSDATE) as AuditDate,
            coalesce(a.ClntIP,'127.0.0.0') as IPAddress,
            coalesce(a.Browser,'') as Browser,
            a.Location_,
            '' as OperatorName,
            '' as ClientName
        FROM ADT_TRLHIST a
        Where a.ModuleId=1 and  TRUNC(a.AuditDate) between v_FromDate AND v_ToDate; 
    ELSE 
        OPEN v_proc_result FOR
        SELECT 
            a.Id,
            a.Id  as AdtTrlId,
            a.UserCode,
            coalesce((select ma.UserName|| '-' ||  ma.FullNames  from Users ma where a.UserCode=ma.UserCode),'') as UserName,
            a.ActionDescr  as ActionDescr,
            a.MdlFunction as ModuleName,
            coalesce(a.AuditDate,SYSDATE) as AuditDate,
            coalesce(a.ClntIP,'127.0.0.0') as IPAddress,
            coalesce(a.Browser,'') as Browser,
            a.Location_,
            '' as OperatorName,
            '' as ClientName
        FROM Adt_Trl a
        Where a.ModuleId=1 and a.UserCode=p_UserCode and TRUNC(a.AuditDate) between v_FromDate AND v_ToDate 
        UNION ALL
        SELECT 
            a.Id,
            a.Id  as AdtTrlId,
            a.UserCode,
            coalesce((select ma.UserName|| '-' ||  ma.FullNames  from Users ma where a.UserCode=ma.UserCode),'') as UserName,
            a.ActionDescr  as ActionDescr,
            a.MdlFunction as ModuleName,
            coalesce(a.AuditDate,SYSDATE) as AuditDate,
            coalesce(a.ClntIP,'127.0.0.0') as IPAddress,
            coalesce(a.Browser,'') as Browser,
            a.Location_,
            '' as OperatorName,
            '' as ClientName
        FROM ADT_TRLHIST a
        Where a.ModuleId=1 and a.UserCode=p_UserCode and TRUNC(a.AuditDate) between v_FromDate AND v_ToDate; 
    END IF;
		 
	  DBMS_SQL.RETURN_RESULT(v_proc_result);
END;