USE [OrionGate]
GO
/****** Object:  StoredProcedure [dbo].[sp_EndOfDayProcess]    Script Date: 6/15/2023 6:14:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 26-May-2022
-- Description:	A stored procedure to Run EOD
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_EndOfDayProcess] 
(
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
		---- Archive record
		 INSERT INTO dbo.AccountCallBackResponseHist(Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,ArcDtTm)
		 SELECT Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,getdate() 
		 FROM AccountCallBackResponse WHERE cast(CreDtTm as date)<cast(getdate() as date);
		 		 
		INSERT INTO dbo.AccountInCrPaymentStatusResponseHist(Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,getdate() 
		FROM AccountInCrPaymentStatusResponse  WHERE cast(CreDtTm as date)<cast(getdate() as date);
		
		INSERT INTO dbo.AccountLookUpRequestHist(Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm,ClientAppCode)
		SELECT Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,getdate(),ClientAppCode
		FROM AccountLookUpRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountModifyRequestHist(Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,ArcDtTm,ClientAppCode)
		SELECT Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,GETDATE(),ClientAppCode
		FROM AccountModifyRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountOpeningRequestHist(Id,TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth,ctryofopr,idno,phoneno,emailadr,othrinfo,ProxyId,PlcAndNm,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,ArcDtTm,ClientAppCode)
		SELECT Id,TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth,ctryofopr,idno,phoneno,emailadr,othrinfo,ProxyId,PlcAndNm,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,GETDATE(),ClientAppCode
		FROM AccountOpeningRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
				
		INSERT INTO dbo.AccountPaymentCheckStatusRequestHist(Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm,ClientAppCode)
		SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE(),ClientAppCode
		FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountTransfersRequestHist (Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.TransfersHist(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,ArcDtTm)
		SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,GETDATE()
		FROM Transfers  WHERE cast(ProcDate as date)<cast(getdate() as date);

		INSERT INTO dbo.TransfersRetryHist(Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
		RetryRef,RetryJsonData,RetryRespData,RetryStatus,ArcDtTm)
		SELECT Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
		RetryRef,RetryJsonData,RetryRespData,RetryStatus,GETDATE()
		FROM TransfersRetry  WHERE cast(RetryDate as date)<cast(getdate() as date);

		INSERT INTO dbo.TransfersRvslRequestHist(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
		,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
		,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,ArcDtTm)
		SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
		,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
		,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,GETDATE()
		FROM TransfersRvslRequest  WHERE cast(ProcDate as date)<cast(getdate() as date);

		INSERT INTO dbo.IncomingRawDataHist(RowId,Reference,MessageType,RawMessage,OutputDate,SystemDate,ArcDtTm)
		SELECT RowId,Reference,MessageType,RawMessage,OutputDate,SystemDate,GETDATE()
		FROM IncomingRawData WHERE cast(SystemDate as date)<cast(getdate() as date);

		
		INSERT INTO dbo.AppTokensHist(Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,ArcDtTm)
		SELECT Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,GETDATE()
		FROM AppTokens WHERE cast(CreateTime as date)<cast(getdate() as date);

		INSERT INTO dbo.Adt_TrlHist(Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,ArcDtTm)
		SELECT  Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,GETDATE()
		FROM Adt_Trl WHERE cast(AuditDate as date)<cast(getdate() as date);

		INSERT INTO dbo.BODepositHist(Id,TxnNo,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,CdtrAgt,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,
		CcyStat,Descr,DescrStat,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,RStatDesc,RCnt,CheckerStat,CheckerBy,CheckerMsg,CheckerDtTm,ArcDtTm,MakerStat,TxnId)
		SELECT Id,TxnNo,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,CdtrAgt,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,
		CcyStat,Descr,DescrStat,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,RStatDesc,RCnt,CheckerStat,CheckerBy,CheckerMsg,CheckerDtTm,GETDATE(),MakerStat,TxnId
		FROM BODeposit 
		WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.BOAccountLookUpHist(Id,MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreDtTm,RStatId,RStatDesc,ArcDtTm)
		SELECT Id,MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreDtTm,RStatId,RStatDesc,ArcDtTm
		FROM BOAccountLookUp WHERE cast(CreDtTm as date)<cast(getdate() as date);
		--Clear Tables 
		DELETE FROM AccountCallBackResponse WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountInCrPaymentStatusResponse  WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountLookUpRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountModifyRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountOpeningRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM Transfers  WHERE cast(ProcDate as date)<cast(getdate() as date);
		DELETE FROM TransfersRetry  WHERE cast(RetryDate as date)<cast(getdate() as date);
		DELETE FROM TransfersRvslRequest  WHERE cast(ProcDate as date)<cast(getdate() as date);
		DELETE FROM IncomingRawData WHERE cast(SystemDate as date)<cast(getdate() as date);
		DELETE FROM AppTokens WHERE cast(CreateTime as date)<cast(getdate() as date)
		DELETE FROM Adt_Trl WHERE cast(AuditDate as date)<cast(getdate() as date);
		DELETE FROM BODeposit WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM BOAccountLookUp WHERE cast(CreDtTm as date)<cast(getdate() as date);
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


exec SP_RESET_DB_LOG;