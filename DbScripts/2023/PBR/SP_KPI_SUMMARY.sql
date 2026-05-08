CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_KPI_SUMMARY" (
    p_DateFrom IN DATE,
    p_DateTo IN DATE,
    p_MakerId IN NUMBER DEFAULT 0
) 
AS
    v_FromDate DATE;
    v_ToDate DATE;
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Success'; 
    v_AccountOpenCnt NUMBER := 0;
    v_AccountOpenCntHist NUMBER := 0;
    v_AccountOpenCntSum NUMBER := 0;
    v_OutTxnCnt NUMBER := 0;
    v_OutTxnCntHist NUMBER := 0;
    v_OutTxnCntSum NUMBER := 0;
    v_OutTxnAmount DECIMAL(29,2):=0.0;
    v_OutTxnAmountHist DECIMAL(29,2):=0.0;
    v_OutTxnAmountSum  DECIMAL(29,2):=0.0;
    v_InTxnCnt   NUMBER := 0; 
    v_InTxnCntHist   NUMBER := 0;
    v_InTxnCntSum  NUMBER := 0;
    v_InTxnAmount decimal(29,2):=0.0;
    v_InTxnAmountHist decimal(29,2):=0.0;
    v_InTxnAmountSum  decimal(29,2):=0.0;
    v_OutTxnFeeAmountSum  decimal(29,2):=0.0;
    v_proc_result SYS_REFCURSOR;
BEGIN
    -- Convert parameters to dates
    v_FromDate := TRUNC(p_DateFrom);
    v_ToDate := TRUNC(p_DateTo); 
    --Total register Users 
    SELECT count(a.Id) INTO v_AccountOpenCnt FROM AccountOpeningRequest a  
    WHERE cast(a.RStatId as int)=100 and TRUNC(a.CreDtTm) BETWEEN v_FromDate AND v_ToDate;
    
    SELECT count(a.Id) INTO v_AccountOpenCntHist FROM AccountOpeningRequestHist a 
    WHERE cast(a.RStatId as int)=100 and TRUNC(a.CreDtTm) BETWEEN v_FromDate AND v_ToDate;     
    
    v_AccountOpenCntSum:=coalesce(v_AccountOpenCnt,0)+coalesce(v_AccountOpenCntHist,0);
    
    --Outgoing Transactions Volume
    SELECT count(a.Id),sum(a.IntrBkSttlmAmt) INTO v_OutTxnCnt,v_OutTxnAmount FROM AccountTransfersRequest a  WHERE cast(a.RStatId as int)=100 and TRUNC(a.CreDtTm) BETWEEN v_FromDate AND v_ToDate; 
    SELECT count(a.Id),sum(a.IntrBkSttlmAmt) INTO v_OutTxnCntHist,v_OutTxnAmountHist FROM AccountTransfersRequestHist a WHERE cast(a.RStatId as int)=100 and TRUNC(a.CreDtTm) BETWEEN v_FromDate AND v_ToDate;  
    v_OutTxnCntSum:=coalesce(v_OutTxnCnt,0)+coalesce(v_OutTxnCntHist,0);
    v_OutTxnAmountSum:=coalesce(v_OutTxnAmount,0)+coalesce(v_OutTxnAmountHist,0);
    
    --Incoming Transactions Volume
    SELECT count(a.Id),sum(cast(a.SettlementAmount as decimal(29,2))) INTO v_InTxnCnt,v_InTxnAmount FROM Transfers a  WHERE a.Status=1 and TRUNC(a.ProcDate) between v_FromDate AND v_ToDate; 	
    SELECT count(a.Id),sum(cast(a.SettlementAmount as decimal(29,2))) INTO v_InTxnCntHist,v_InTxnAmountHist FROM TransfersHist a WHERE a.Status=1 and TRUNC(a.ProcDate) between v_FromDate AND v_ToDate; 
    v_InTxnCntSum:=coalesce(v_InTxnCnt,0)+coalesce(v_InTxnCntHist,0);
    v_InTxnAmountSum:=coalesce(v_InTxnAmount,0)+coalesce(v_InTxnAmountHist,0);
    --4.Transaction fee: Number of outgoing transaction
     v_OutTxnFeeAmountSum:=coalesce(v_OutTxnCntSum,0)*250; 
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	
            v_AccountOpenCntSum as Data1,
            v_OutTxnCntSum as Data2,
            v_OutTxnAmountSum as Data3,
            v_InTxnCntSum as Data4,
            v_InTxnAmountSum as Data5, 
            v_OutTxnFeeAmountSum as Data6,
            v_RespStat AS RespStatus, 
            v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
