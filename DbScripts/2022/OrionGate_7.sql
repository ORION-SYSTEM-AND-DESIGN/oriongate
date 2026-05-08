 
-- =============================================
-- Author:		Ndede
-- Create date: 28/10/2021
-- Description:	A stored procedure to get dashboard data
-- =============================================
ALTER PROCEDURE [dbo].[sp_GetDBoardData]
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@TotalTxns int = 0,
			@OutTxns int = 0,			
			@OutTxnsSuccess int = 0,
			@OutTxnsFailed int = 0,
			@InTxns int = 0,
			@InTxnsSuccess int = 0,
			@InTxnsFailed int = 0,
			@LookupTxns int = 0,
            @LookupTxnsSuccess int = 0,
			@LookupTxnsFailed int = 0;
			 

	Declare @MyData as Table(
		Id int identity,
		DataType int,
        DataCat int,
        DT1 varchar(250),
        DT2 varchar(250),
        DT3 varchar(250),
        DT4 varchar(250),
        DT5 varchar(250),
        DT6 varchar(250),
        DT7 varchar(250),
        DT8 varchar(250),
        DT9 varchar(250),
        DT10 varchar(250),
        DI1 varchar(100),
        DI2 int,
        DI3 int,
        DI4 int,
        DI5 int,
        DI6 int,
        DI7 int,
        DI8 int,
        DI9 int,
        DI10 int,
        DC1 decimal(18,2),
        DC2 decimal(18,2),
        DC3 decimal(18,2),
        DC4 decimal(18,2),
        DD1 datetime,
        DD2 datetime
	)

	--- Get main data 
	Select @LookupTxns = Count(Id) From AccountLookUpRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)	
	Select @OutTxns = Count(Id) From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	Select @InTxns = Count(Id) From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)
	set @OutTxns=coalesce(@OutTxns,0);
	set @InTxns=coalesce(@InTxns,0);
	set @LookupTxns=coalesce(@LookupTxns,0);
	Set @TotalTxns = @OutTxns + @InTxns

	Insert Into @MyData(DataType, DI1, DI2, DI3, DI4) 
	Values(1, @LookupTxns, @TotalTxns, @OutTxns, @InTxns)

	---- Get latest txns
	---- Out
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.IntrBkSttlmAmt, 
		a.TxnNo, 
		Format(a.CreDtTm,'yyyy-MM-dd hh:mm:ss tt'), 
		a.TxId, 
		'OUT' 
	From AccountTransfersRequest a Order By Id desc 
	--- In
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.SettlementAmount, 
		a.TxnNo, 
		Format(a.ProcDate,'yyyy-MM-dd hh:mm:ss tt'), 
		a.MessageId, 
		'IN' 
	From Transfers a Order By Id desc

	--- Get summary 
	Select	@LookupTxnsSuccess = Sum(Case a.RStatId when 0 then 1 else 0 end),
			@LookupTxnsFailed = Sum(Case RStatId when 2 then 1 else 0 end) 
	From AccountLookUpRequest a Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	  
	Select	@OutTxnsSuccess = Sum(Case RStatId when 100 then 1 else 0 end)+Sum(Case RStatId when 0 then 1 else 0 end),
			@OutTxnsFailed = Sum(Case RStatId when 200 then 1 when 2 then 1 else 0 end) 
	From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	 
	Select	@InTxnsSuccess = Sum(Case [Status] when 1 then 1 else 0 end),
			@InTxnsFailed = Sum(Case [Status] when 2 then 1 else 0 end) 
	From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)

	set @LookupTxnsSuccess=coalesce(@LookupTxnsSuccess,0);
	set  @LookupTxnsFailed=coalesce(@LookupTxnsFailed,0);
	set  @OutTxnsSuccess=coalesce(@OutTxnsSuccess,0);
	set  @OutTxnsFailed=coalesce(@OutTxnsFailed,0);
	set  @InTxnsSuccess=coalesce(@InTxnsSuccess,0);
	set  @InTxnsFailed=coalesce(@InTxnsFailed,0);
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI4, DT5, DT6) 
	Values(
		3,
		@LookupTxnsSuccess,
        @LookupTxnsFailed,
        @OutTxnsSuccess,
        @OutTxnsFailed,
        @InTxnsSuccess,
        @InTxnsFailed 
	)

    -- Return data
	Select * From @MyData
END
Go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_OutTransferRequestFailedUpdate')
BEGIN
	DROP PROCEDURE dbo.SP_OutTransferRequestFailedUpdate
END
GO
Create Procedure dbo.SP_OutTransferRequestFailedUpdate
(
	@CreatedBy int=999
)
AS
BEGIN
	select a.Id as Code, a.MsgId as Data1, a.ResMsg as Data2 from AccountCallBackResponse a where a.MsgType='pacs.002.001.10'
	and a.MsgId in (select b.MsgId from AccountTransfersRequest b where b.RStatId=0);
END
Go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_OutTransferRequestFailedProcess')
BEGIN
	DROP PROCEDURE dbo.SP_OutTransferRequestFailedProcess
END
GO
Create Procedure dbo.SP_OutTransferRequestFailedProcess
(
	@Txnno varchar(100),
	@TxSts varchar(100),
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Updated Successfully';
		BEGIN TRY  
		BEGIN
			set @TxSts=LTRIM(RTRIM(@TxSts));
			set @RespStat=0; 
			--INSERT INTO pac002update(Txnno,Statusname,extra,CREATEDTIME)
			--VALUES(@Txnno,@TxSts,'',GETDATE())
			If (@TxSts='ACSC')
			Begin
				UPDATE AccountTransfersRequest SET 
				RStatDesc=@TxSts,
				RStatId='100'
				where TxnNo=@Txnno;
			End
			Else if (@TxSts='RJCT')
			Begin
				UPDATE AccountTransfersRequest SET 
				RStatDesc=@TxSts,
				RStatId='2'
				where TxnNo=@Txnno;
			End
			ELSE
			  RETURN;
		END
		END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH 
END
Go
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='InReqData' AND Object_ID =Object_ID('Transfers'))
BEGIN		  
	ALTER table Transfers add InReqData varchar(max) default('')
END
GO
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='InReqData' AND Object_ID =Object_ID('TransfersHist'))
BEGIN		  
	ALTER table TransfersHist add InReqData varchar(max) default('')
END
GO
 
Update Transfers set InReqData='' where InReqData is null;
GO
Update TransfersHist set InReqData='' where InReqData is null;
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

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersCheck')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersCheck
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 25-Mar-2022
-- Description:	Validate Transfers
-- ============================================= */ 
Create PROCEDURE dbo.sp_TransfersCheck
(
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int, 
			@MsgId varchar(20),
			@TxnNo varchar(20),
			@xmlresp varchar(max)='',
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'Record Saved Successfully';
    BEGIN TRY
		DECLARE Transfer_Cursor CURSOR FOR SELECT DISTINCT a.MessageId,a.TxnNo FROM Transfers a where (a.InReqData='' or a.InReqData is null) and cast(a.ProcDate as date)=cast(getdate() as date)  GROUP BY a.MessageId,a.TxnNo;
		OPEN Transfer_Cursor;
		FETCH NEXT FROM Transfer_Cursor INTO  @MsgId,@TxnNo;
		WHILE @@FETCH_STATUS = 0   
		BEGIN
			set @xmlresp='';
			SELECT top 1 @xmlresp=cast(a.RawMessage  as varchar(max)) FROM IncomingRawData a where cast(a.RawMessage as varchar(max)) like '%'+@MsgId+'%';
			If(LEN(@xmlresp)>0)
			Begin
				UPDATE Transfers SET InReqData=@xmlresp where TxnNo=@TxnNo;
			END
			FETCH NEXT FROM Transfer_Cursor INTO @MsgId,@TxnNo;
		END   
		CLOSE Transfer_Cursor;
		DEALLOCATE Transfer_Cursor;
		---- Create response
		Select  @RespStat as RespStatus,@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_EndOfDayProcessCheckFirst')
BEGIN
	DROP PROCEDURE dbo.sp_EndOfDayProcessCheckFirst
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 26-May-2022
-- Description:	Check whether EOD is Already Done
-- ============================================= */ 
CREATE PROCEDURE dbo.sp_EndOfDayProcessCheckFirst
(
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@ItemCount int=0,
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'End of Day Process Validation Completed'

    BEGIN TRY
		--Check Account Lookup
		select @ItemCount=count(a.TxnNo) from AccountLookUpRequest a where cast(a.CreDtTm as date)<cast(getdate() as date);
		--Check Out Transfer
		If(@ItemCount=0)
		Begin
			select @ItemCount=count(a.TxnNo) from AccountTransfersRequest a where cast(a.CreDtTm as date)<cast(getdate() as date);
		End
		--Check In Transfer
		If(@ItemCount=0)
		Begin
			select @ItemCount=count(a.TxnNo) from Transfers a where cast(a.ProcDate as date)<cast(getdate() as date);
		End
		---- Create response
		SET @RespStat = 0;		 
		SET @RespMsg= 'End of Day Process Validation Completed';
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;			
	END CATCH
	Select  @RespStat as RespStatus, @RespMsg as RespMessage,@ItemCount as Data1
END
GO
