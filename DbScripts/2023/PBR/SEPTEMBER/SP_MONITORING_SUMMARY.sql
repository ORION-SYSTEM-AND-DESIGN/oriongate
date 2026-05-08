--------------------------------------------------------
--  File created - Thursday-August-31-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_MONITORING_SUMMARY
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_MONITORING_SUMMARY" (
    p_DateFrom IN DATE,
    p_DateTo IN DATE,
    p_MakerId IN NUMBER DEFAULT 0
) 
AS
    v_FromDate DATE;
    v_ToDate DATE;
    v_proc_result SYS_REFCURSOR;
BEGIN
    -- Convert parameters to dates
    v_FromDate := TRUNC(p_DateFrom);
    v_ToDate := TRUNC(p_DateTo); 

    OPEN v_proc_result FOR
        SELECT
            TRUNC(a.CreDtTm) AS TXNDATE,
            COUNT(*) AS "COUNT",
            'Account Lookup' AS "TYPE",
            coalesce(TO_CHAR(RStatDesc),'No Status') AS "STATUS"
        FROM AccountLookUpRequest a
        WHERE TRUNC(a.CreDtTm) BETWEEN v_FromDate AND v_ToDate
        GROUP BY TO_CHAR(a.RStatDesc), TRUNC(a.CreDtTm)
        UNION ALL
        SELECT 
            TRUNC(a.CreDtTm) as TXNDATE, 
            count(*) as "COUNT", 
            'Account Lookup' as "TYPE",
            coalesce(TO_CHAR(a.RStatDesc),'No Status') as "STATUS" 
        FROM AccountLookUpRequestHist a WHERE v_FromDate<TRUNC(SYSDATE)
        AND TRUNC(CreDtTm) BETWEEN v_FromDate AND v_ToDate 
        GROUP BY TO_CHAR(a.RStatDesc), TRUNC(a.CreDtTm)
		UNION ALL
		SELECT 
            TRUNC(CreDtTm) as TXNDATE, 
            count(*) as "COUNT",
            'Outbound Transfers'as "TYPE",
            coalesce(TO_CHAR(RStatDesc),'No Status')  as "STATUS" 
		FROM AccountTransfersRequest a 
        WHERE TRUNC(CreDtTm) BETWEEN v_FromDate AND v_ToDate  
        GROUP BY TO_CHAR(a.RStatDesc), TRUNC(a.CreDtTm)
		union all 
		SELECT 
            TRUNC(CreDtTm) as TXNDATE, 
            count(*) as "COUNT",
            'Outbound Transfers' as "TYPE",
            coalesce(TO_CHAR(RStatDesc),'No Status')  as "STATUS" 
		FROM AccountTransfersRequestHist a  where v_FromDate<TRUNC(SYSDATE) 
        AND TRUNC(CreDtTm) BETWEEN v_FromDate AND v_ToDate 
        GROUP BY TO_CHAR(a.RStatDesc), TRUNC(a.CreDtTm)
		UNION ALL
		SELECT 
            TRUNC(ProcDate) as TXNDATE,
            COUNT(*) as "COUNT", 
            'Inbound Transfers' as "TYPE", 
            coalesce(TO_CHAR(CBSMessage),'No Status') as "STATUS" 
		FROM Transfers a  
        WHERE TRUNC(ProcDate) BETWEEN v_FromDate AND v_ToDate 
        GROUP BY TO_CHAR(a.CBSMessage), TRUNC(a.ProcDate)
		union all
		SELECT 
            TRUNC(ProcDate) as TXNDATE,
            COUNT(*) as "COUNT", 
            'Inbound Transfers'as "TYPE", 
            coalesce(TO_CHAR(CBSMessage),'No Status') as "STATUS" 
		FROM TransfersHist a 
        WHERE v_FromDate<TRUNC(SYSDATE) 
        AND TRUNC(ProcDate) BETWEEN v_FromDate AND v_ToDate 
        GROUP BY TO_CHAR(a.CBSMessage), TRUNC(a.ProcDate);

    DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
