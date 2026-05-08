
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 26-May-2022
-- Description:	A stored procedure to Run EOD
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_EndOfDayProcessHelp] 
(
	@StartDate date,
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'End of Day Process Completed Successfully'

    BEGIN TRY
		BEGIN TRANSACTION
		set @StartDate=cast(@StartDate as date);
		---- Archive record
		 INSERT INTO dbo.AccountCallBackResponseHist(Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,ArcDtTm)
		 SELECT Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,getdate() 
		 FROM AccountCallBackResponse WHERE cast(CreDtTm as date)=@StartDate;
		 		 
		INSERT INTO dbo.AccountInCrPaymentStatusResponseHist(Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,getdate() 
		FROM AccountInCrPaymentStatusResponse  WHERE cast(CreDtTm as date)=@StartDate;
		
		INSERT INTO dbo.AccountLookUpRequestHist(Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,getdate()
		FROM AccountLookUpRequest WHERE cast(CreDtTm as date)=@StartDate;

		INSERT INTO dbo.AccountModifyRequestHist(Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,BkCode,BkName,PlcAndNm,TxtMsg,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,BkCode,BkName,PlcAndNm,TxtMsg,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountModifyRequest WHERE cast(CreDtTm as date)=@StartDate;

		INSERT INTO dbo.AccountOpeningRequestHist(Id,TxnNo,MsgIdId,MsgIdCreDtTm,PrcIdId,PrcIdCreDtTm,AttchdDocNm,AcctId,AcctCcy,BankCode,OrgFullLglNm,OrgCountry,OrgRegnDt,OrgId,OrgSchmeNm,Issr
		,SndrBirthDt,SndrCityOfBirth,SndrId,SndrNmPrfx,SndrNm,SndrMobNb,SndrEmailAdr,SndrOthr,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgIdId,MsgIdCreDtTm,PrcIdId,PrcIdCreDtTm,AttchdDocNm,AcctId,AcctCcy,BankCode,OrgFullLglNm,OrgCountry,OrgRegnDt,OrgId,OrgSchmeNm,Issr
		,SndrBirthDt,SndrCityOfBirth,SndrId,SndrNmPrfx,SndrNm,SndrMobNb,SndrEmailAdr,SndrOthr,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountOpeningRequest WHERE cast(MsgIdCreDtTm as date)=@StartDate;
				
		INSERT INTO dbo.AccountPaymentCheckStatusRequestHist(Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)=@StartDate;

		INSERT INTO dbo.AccountTransfersRequestHist (Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)=@StartDate;

		INSERT INTO dbo.TransfersHist(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,ArcDtTm)
		SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,GETDATE()
		FROM Transfers  WHERE cast(ProcDate as date)=@StartDate;

		INSERT INTO dbo.TransfersRetryHist(Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
		RetryRef,RetryJsonData,RetryRespData,RetryStatus,ArcDtTm)
		SELECT Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
		RetryRef,RetryJsonData,RetryRespData,RetryStatus,GETDATE()
		FROM TransfersRetry  WHERE cast(RetryDate as date)=@StartDate;

		INSERT INTO dbo.TransfersRvslRequestHist(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
		,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
		,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,ArcDtTm)
		SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
		,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
		,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,GETDATE()
		FROM TransfersRvslRequest  WHERE cast(ProcDate as date)=@StartDate;

		INSERT INTO dbo.IncomingRawDataHist(RowId,Reference,MessageType,RawMessage,OutputDate,SystemDate,ArcDtTm)
		SELECT RowId,Reference,MessageType,RawMessage,OutputDate,SystemDate,GETDATE()
		FROM IncomingRawData WHERE cast(SystemDate as date)=@StartDate;

		
		INSERT INTO dbo.AppTokensHist(Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,ArcDtTm)
		SELECT Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,GETDATE()
		FROM AppTokens WHERE cast(CreateTime as date)=@StartDate;

		INSERT INTO dbo.Adt_TrlHist(Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,ArcDtTm)
		SELECT  Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,GETDATE()
		FROM Adt_Trl WHERE cast(AuditDate as date)=@StartDate;
		--Clear Tables 
		DELETE FROM AccountCallBackResponse WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM AccountInCrPaymentStatusResponse  WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM AccountLookUpRequest WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM AccountModifyRequest WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM AccountOpeningRequest WHERE cast(MsgIdCreDtTm as date)=@StartDate;
		DELETE FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)=@StartDate;
		DELETE FROM Transfers  WHERE cast(ProcDate as date)=@StartDate;
		DELETE FROM TransfersRetry  WHERE cast(RetryDate as date)=@StartDate;
		DELETE FROM TransfersRvslRequest  WHERE cast(ProcDate as date)=@StartDate;
		DELETE FROM IncomingRawData WHERE cast(SystemDate as date)=@StartDate;
		DELETE FROM AppTokens WHERE cast(CreateTime as date)=@StartDate
		DELETE FROM Adt_Trl WHERE cast(AuditDate as date)=@StartDate;
		COMMIT TRANSACTION;
		---- Create response
		SET @RespStat = 0;		 
		SET @RespMsg= 'End of Day Process Completed Successfully';
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION;
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;			
	END CATCH
	Select  @RespStat as RespStatus, @RespMsg as RespMessage
END
