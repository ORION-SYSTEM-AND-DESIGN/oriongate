Create Procedure dbo.SP_ClearTable_B4Live 
AS
BEGIN
  BEGIN TRY

		truncate table AccountCallBackResponse;
		truncate table AccountCallBackResponseHist;
		truncate table AccountInCrPaymentStatusResponse;
		truncate table AccountInCrPaymentStatusResponseHist;
		truncate table AccountLookUpRequest;
		truncate table AccountLookUpRequestHist;
		truncate table AccountModifyRequest;
		truncate table AccountModifyRequestHist;
		truncate table AccountOpeningRequest;
		truncate table AccountOpeningRequestHist;
		truncate table AccountPaymentCheckStatusRequest;
		truncate table AccountPaymentCheckStatusRequestHist;
		truncate table AccountTransfersRequest;
		truncate table AccountTransfersRequestDupl;
		truncate table AccountTransfersRequestDuplHist;
		truncate table AccountTransfersRequestHist;
		truncate table Adt_Trl;
		truncate table Adt_TrlHist;
		truncate table AppTokens;
		truncate table AppTokensHist;
		truncate table Transfers;
		truncate table TransfersHist;
		truncate table TransfersRetry;
		truncate table TransfersRetryHist;
		truncate table TransfersRvslRequest;
		truncate table TransfersRvslRequestHist;
	END TRY
	BEGIN CATCH
		--Rollback Transaction;
		EXEC dbo.SP_RethrowError 999;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
 