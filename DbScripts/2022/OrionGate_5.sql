--drop TABLE dbo.IncomingRawDataHist;
--go
--drop TABLE dbo.Adt_TrlHist;
--go
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='IncomingRawDataHist')
BEGIN
CREATE TABLE dbo.IncomingRawDataHist
(
	RowId int NOT NULL,
	Reference varchar(50) NULL,
	MessageType varchar(50) NULL,
	RawMessage xml NULL,
	OutputDate varchar(50) NULL,
	SystemDate smalldatetime NULL,
	ArcDtTm datetime default(getdate())
)
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='Adt_TrlHist')
BEGIN
CREATE TABLE dbo.Adt_TrlHist
(
	Id int NULL,
	UserCode int NULL,
	ActionDescr varchar(max) NULL,
	ModuleId int NULL,
	MdlFunction varchar(100) NULL,
	AuditDate datetime NULL,
	ClntIP varchar(100) NULL,
	Location_ varchar(100) NULL,
	Browser varchar(100) NULL,
	ArcDtTm datetime default(getdate())
)  
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountCallBackResponseHist')
BEGIN
	CREATE TABLE dbo.AccountCallBackResponseHist(
		Id int NOT NULL,
		MsgId varchar(100) NOT NULL,
		MsgType varchar(100) NOT NULL,
		CreDtTm datetime NULL,
		ResMsg varchar(max) NULL,
		StatuId int NULL,
		StatDesc varchar(max) NULL,
		CallContents varchar(max) NULL,
		ArcDtTm datetime default(getdate())
	)  
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountInCrPaymentStatusResponseHist')
BEGIN
	CREATE TABLE dbo.AccountInCrPaymentStatusResponseHist(
		Id int  NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgId varchar(100) NOT NULL,
		CreDtTm datetime NULL,
		OrgnlInstrId varchar(50) NOT NULL,
		OrgnlEndToEndId varchar(100) NOT NULL,
		OrgnlTxId varchar(100) NOT NULL,
		TxSts varchar(50) NOT NULL,
		StsId varchar(300) NOT NULL,
		RMsgId varchar(50) NULL,
		RStatId int NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
	)  
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountLookUpRequestHist')
BEGIN
	CREATE TABLE dbo.AccountLookUpRequestHist(
		Id int  NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgId varchar(100) NOT NULL,
		CreDtTm datetime NULL,
		ReqTpId varchar(100) NOT NULL,
		MobNb varchar(100) NULL,
		AcctId varchar(100) NULL,
		BankId varchar(100) NULL,
		data1 varchar(100) NULL,
		data2 varchar(100) NULL,
		data3 varchar(100) NULL,
		RMsgId varchar(50) NULL,
		RStatId varchar(2) NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
	)

END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountModifyRequestHist')
BEGIN
	CREATE TABLE dbo.AccountModifyRequestHist(
		Id int  NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgId varchar(100) NOT NULL,
		CreDtTm datetime NULL,
		AcctId varchar(50) NOT NULL,
		AcctName varchar(100) NOT NULL,
		AcctEmail varchar(100) NOT NULL,
		AcctPhoneNo varchar(50) NOT NULL,
		BkCode varchar(50) NOT NULL,
		BkName varchar(100) NOT NULL,
		PlcAndNm varchar(300) NOT NULL,
		TxtMsg varchar(300) NOT NULL,
		RMsgId varchar(50) NULL,
		RStatId int NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
		)
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountOpeningRequestHist')
BEGIN
	CREATE TABLE dbo.AccountOpeningRequestHist(
		Id int  NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgIdId varchar(100) NULL,
		MsgIdCreDtTm datetime NULL,
		PrcIdId varchar(100) NULL,
		PrcIdCreDtTm datetime NULL,
		AttchdDocNm varchar(100) NULL,
		AcctId varchar(100) NULL,
		AcctCcy varchar(100) NULL,
		BankCode varchar(100) NULL,
		OrgFullLglNm varchar(100) NULL,
		OrgCountry varchar(100) NULL,
		OrgRegnDt datetime NULL,
		OrgId varchar(100) NULL,
		OrgSchmeNm varchar(100) NULL,
		Issr varchar(100) NULL,
		SndrBirthDt datetime NULL,
		SndrCityOfBirth varchar(100) NULL,
		SndrId varchar(100) NULL,
		SndrNmPrfx varchar(100) NULL,
		SndrNm varchar(100) NULL,
		SndrMobNb varchar(100) NULL,
		SndrEmailAdr varchar(100) NULL,
		SndrOthr varchar(200) NULL,
		RMsgId varchar(50) NULL,
		RStatId varchar(5) NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountPaymentCheckStatusRequestHist')
BEGIN
	CREATE TABLE dbo.AccountPaymentCheckStatusRequestHist(
		Id int  NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgId varchar(100) NOT NULL,
		CreDtTm datetime NULL,
		OrgnlEndToEndId varchar(100) NOT NULL,
		BankCode varchar(100) NOT NULL,
		RMsgId varchar(50) NULL,
		RStatId int NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
	) 
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountTransfersRequestHist')
BEGIN
	CREATE TABLE dbo.AccountTransfersRequestHist(
		Id int   NOT NULL,
		TxnNo varchar(50) NOT NULL,
		MsgId varchar(100) NOT NULL,
		CreDtTm datetime NOT NULL,
		NbOfTxs int NOT NULL,
		SttlmMtd varchar(50) NOT NULL,
		InstgAgt varchar(50) NOT NULL,
		InstdAgt varchar(100) NOT NULL,
		InstrId varchar(100) NOT NULL,
		EndToEndId varchar(100) NOT NULL,
		TxId varchar(100) NOT NULL,
		CtgyPurp varchar(100) NOT NULL,
		Ccy varchar(100) NOT NULL,
		IntrBkSttlmAmt decimal(29, 2) NOT NULL,
		IntrBkSttlmDt datetime NULL,
		ChrgBr varchar(100) NULL,
		InitgPtyNm varchar(100) NOT NULL,
		OrgId varchar(100) NOT NULL,
		SchmeNm varchar(100) NOT NULL,
		DbtrNm varchar(100) NOT NULL,
		DbtrAcct varchar(100) NOT NULL,
		DbtrAgt varchar(100) NOT NULL,
		CdtrAgt varchar(100) NOT NULL,
		Cdtr varchar(100) NOT NULL,
		CdtrAcct varchar(100) NOT NULL,
		Purp varchar(100) NOT NULL,
		RmtInfUstrd varchar(100) NOT NULL,
		RmtInfStrd varchar(100) NOT NULL,
		RfrdDocInfTp varchar(100) NOT NULL,
		RfrdDocInfNb varchar(100) NOT NULL,
		RfrdDocInfRltdDt datetime NULL,
		RMsgId varchar(50) NULL,
		RStatId varchar(2) NULL,
		RStatDesc varchar(max) NULL,
		ReqMsg xml NULL,
		RespMsg xml NULL,
		AppCode varchar(20) NULL,
		Apptoken varchar(1000) NULL,
		ArcDtTm datetime default(getdate())
	)  
END
GO
 
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AppTokensHist')
BEGIN
CREATE TABLE dbo.AppTokensHist(
	Id int NOT NULL,
	TokenCode int NOT NULL,
	AppCode int NOT NULL,
	CreateTime datetime NOT NULL,
	ExpiryTime datetime NOT NULL,
	AuthToken varchar(100) NOT NULL,
	ArcDtTm datetime default(getdate())
	)
END
GO
  
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='TransfersHist')
BEGIN
CREATE TABLE dbo.TransfersHist(
	Id int  NOT NULL,
	TransferCode int NULL,
	MessageId varchar(100) NOT NULL,
	CreateDate varchar(100) NULL,
	NbOfTxns varchar(100) NULL,
	Settlement varchar(100) NULL,
	InstructingAgent varchar(100) NULL,
	InstructedAgent varchar(100) NULL,
	InstructionId varchar(100) NULL,
	EndToEndId varchar(100) NULL,
	TransactionId varchar(100) NULL,
	CategoryPurpose varchar(100) NULL,
	SettlementCurrency varchar(100) NOT NULL,
	SettlementAmount varchar(100) NOT NULL,
	SettlementDate varchar(100) NULL,
	Charge varchar(100) NULL,
	InitiatingParty varchar(100) NULL,
	InitiatingPartyId varchar(100) NULL,
	InitiatingPartyScheme varchar(100) NULL,
	DebtorName varchar(100) NULL,
	DebtorAccount varchar(100) NOT NULL,
	DebtorAgent varchar(100) NULL,
	CreditorName varchar(100) NULL,
	CreditorAgent varchar(100) NULL,
	CreditorAccount varchar(100) NOT NULL,
	PurposeCode varchar(100) NULL,
	UnstructuredRemittance varchar(100) NULL,
	RemittanceCode varchar(100) NULL,
	RemittanceNumber varchar(100) NULL,
	RemittanceDate varchar(100) NULL,
	CBSMessage varchar(300) NULL,
	Status int NOT NULL,
	CBSRef varchar(200) NULL,
	JsonData varchar(3000) NULL,
	TxnNo varchar(50) NULL,
	ProcDate datetime NULL,
	CBSRespData varchar(max) NULL,
	RetryCount int NULL,
	ArcDtTm datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='TransfersRetryHist')
BEGIN
	CREATE TABLE dbo.TransfersRetryHist(
		Id int  NOT NULL,
		RetryTxnNo varchar(100) NULL,
		MessageId varchar(100) NULL,
		TxnNo varchar(100) NULL,
		EndToEndId varchar(100) NULL,
		RetryDate datetime NULL,
		RetryCount int NULL,
		ChkStatMessage varchar(300) NULL,
		ChkStatus int NULL,
		ChkStatRef varchar(300) NULL,
		ChkStatJsonData varchar(max) NULL,
		ChkStatRespData varchar(max) NULL,
		RetryMessage varchar(300) NULL,
		RetryRef varchar(300) NULL,
		RetryJsonData varchar(max) NULL,
		RetryRespData varchar(max) NULL,
		RetryStatus int NULL,
		ArcDtTm datetime default(getdate())
	)
END
GO



IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='TransfersRvslRequestHist')
BEGIN
CREATE TABLE dbo.TransfersRvslRequestHist(
	Id int   NOT NULL,
	TransferCode int NULL,
	MessageId varchar(100) NOT NULL,
	CreateDate varchar(100) NULL,
	NbOfTxns varchar(100) NULL,
	Settlement varchar(100) NULL,
	InstructingAgent varchar(100) NULL,
	InstructedAgent varchar(100) NULL,
	InstructionId varchar(100) NULL,
	EndToEndId varchar(100) NULL,
	TransactionId varchar(100) NULL,
	CategoryPurpose varchar(100) NULL,
	SettlementCurrency varchar(100) NOT NULL,
	SettlementAmount varchar(100) NOT NULL,
	SettlementDate varchar(100) NULL,
	Charge varchar(100) NULL,
	InitiatingParty varchar(100) NULL,
	InitiatingPartyId varchar(100) NULL,
	InitiatingPartyScheme varchar(100) NULL,
	DebtorName varchar(100) NULL,
	DebtorAccount varchar(100) NOT NULL,
	DebtorAgent varchar(100) NULL,
	CreditorName varchar(100) NULL,
	CreditorAgent varchar(100) NULL,
	CreditorAccount varchar(100) NOT NULL,
	PurposeCode varchar(100) NULL,
	UnstructuredRemittance varchar(100) NULL,
	RemittanceCode varchar(100) NULL,
	RemittanceNumber varchar(100) NULL,
	RemittanceDate varchar(100) NULL,
	CBSMessage varchar(300) NULL,
	Status int NOT NULL,
	CBSRef varchar(200) NULL,
	JsonData varchar(3000) NULL,
	TxnNo varchar(50) NULL,
	ProcDate datetime NULL,
	CBSRespData varchar(max) NULL,
	RvslMsgId varchar(100) NOT NULL,
	RvslCreDtTm varchar(100) NOT NULL,
	RvslRsn varchar(100) NOT NULL,
	RvslId varchar(100) NOT NULL,
	RvslCBSMessage varchar(300) NULL,
	RvslStatus int NOT NULL,
	RvslCBSRef varchar(200) NULL,
	RvslJsonData varchar(3000) NULL,
	RvslTxnNo varchar(50) NULL,
	RvslCBSRespData varchar(3000) NULL,
	ArcDtTm datetime default(getdate())
)  
END
GO

 IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_EndOfDayProcess')
BEGIN
	DROP PROCEDURE dbo.sp_EndOfDayProcess
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 26-May-2022
-- Description:	A stored procedure to Run EOD
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_EndOfDayProcess] 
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
		
		INSERT INTO dbo.AccountLookUpRequestHist(Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,getdate()
		FROM AccountLookUpRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountModifyRequestHist(Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,BkCode,BkName,PlcAndNm,TxtMsg,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,BkCode,BkName,PlcAndNm,TxtMsg,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountModifyRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountOpeningRequestHist(Id,TxnNo,MsgIdId,MsgIdCreDtTm,PrcIdId,PrcIdCreDtTm,AttchdDocNm,AcctId,AcctCcy,BankCode,OrgFullLglNm,OrgCountry,OrgRegnDt,OrgId,OrgSchmeNm,Issr
		,SndrBirthDt,SndrCityOfBirth,SndrId,SndrNmPrfx,SndrNm,SndrMobNb,SndrEmailAdr,SndrOthr,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgIdId,MsgIdCreDtTm,PrcIdId,PrcIdCreDtTm,AttchdDocNm,AcctId,AcctCcy,BankCode,OrgFullLglNm,OrgCountry,OrgRegnDt,OrgId,OrgSchmeNm,Issr
		,SndrBirthDt,SndrCityOfBirth,SndrId,SndrNmPrfx,SndrNm,SndrMobNb,SndrEmailAdr,SndrOthr,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountOpeningRequest WHERE cast(MsgIdCreDtTm as date)<cast(getdate() as date);
				
		INSERT INTO dbo.AccountPaymentCheckStatusRequestHist(Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.AccountTransfersRequestHist (Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
		SELECT Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
		,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,GETDATE()
		FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)<cast(getdate() as date);

		INSERT INTO dbo.TransfersHist(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,ArcDtTm)
		SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
		,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
		,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,GETDATE()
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
		--Clear Tables 
		DELETE FROM AccountCallBackResponse WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountInCrPaymentStatusResponse  WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountLookUpRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountModifyRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountOpeningRequest WHERE cast(MsgIdCreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountPaymentCheckStatusRequest WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM AccountTransfersRequest  WHERE cast(CreDtTm as date)<cast(getdate() as date);
		DELETE FROM Transfers  WHERE cast(ProcDate as date)<cast(getdate() as date);
		DELETE FROM TransfersRetry  WHERE cast(RetryDate as date)<cast(getdate() as date);
		DELETE FROM TransfersRvslRequest  WHERE cast(ProcDate as date)<cast(getdate() as date);
		DELETE FROM IncomingRawData WHERE cast(SystemDate as date)<cast(getdate() as date);
		DELETE FROM AppTokens WHERE cast(CreateTime as date)<cast(getdate() as date)
		DELETE FROM Adt_Trl WHERE cast(AuditDate as date)<cast(getdate() as date);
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
Go