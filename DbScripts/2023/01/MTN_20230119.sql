IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountTransfersRequestDupl')
BEGIN
CREATE TABLE dbo.AccountTransfersRequestDupl
(
	Id int IDENTITY(1,1)NOT NULL,
	TxnId varchar(100) default(''),
	TxnNo varchar(100) default(''),
	CreDtTm datetime default(getdate()), 
	ArcDtTm datetime default(getdate())
)
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountTransfersRequestDuplHist')
BEGIN
CREATE TABLE dbo.AccountTransfersRequestDuplHist
(
	Id int default(0),
	TxnId varchar(100) default(''),
	TxnNo varchar(100) default(''),
	CreDtTm datetime default(getdate()), 
	ArcDtTm datetime default(getdate())
)
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_RN_IncomingRawData')
BEGIN
	DROP PROCEDURE dbo.SP_RN_IncomingRawData
END
GO
/*-- =============================================
-- Author : Eliud Ndede
-- Create date : 23-April-2020
-- Modified Date:19-Jan-2023
-- Description : Insert Procedure Incoming Callback Data
-- ============================================= */
Create Procedure dbo.SP_RN_IncomingRawData
(
	@RequestData varchar(max)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare
	@RespStat int = 0,
	@RespMsg varchar(150) = 'OK',
	@MessageType varchar(50),
	@Code int = 0,
	@TxnNo varchar(50)='',
	@Bank varchar(50)='';
BEGIN TRY
	If(@RequestData='' or @RequestData is null)
	Begin
		Select 2 as RespStatus, 'Raw Content Not Passed' as RespMessage;
		RETURN;
	End
	set @MessageType='';
	IF (CHARINDEX('pacs.008.001.08',@RequestData) > 0)
	Begin
		SET @MessageType='pacs.008.001.08';
	End
	ELSE IF (CHARINDEX('pacs.002.001.10',@RequestData) > 0)
	Begin
		SET @MessageType='pacs.002.001.10';
	End
	ELSE IF (CHARINDEX('pacs.007.001.09',@RequestData) > 0)
	Begin
		SET @MessageType='pacs.007.001.09';
	End
	ELSE IF (CHARINDEX('pacs.007.001.10',@RequestData) > 0)
	Begin
		SET @MessageType='pacs.007.001.10';
	End
	ELSE IF (CHARINDEX('acmt.010.001.02',@RequestData) > 0)
	Begin
		SET @MessageType='acmt.010.001.02';
	End
	ELSE IF (CHARINDEX('acmt.006.001.06',@RequestData) > 0)
	Begin
		SET @MessageType='acmt.006.001.06';
	End
	ELSE IF (CHARINDEX('acmt.011.001.02',@RequestData) > 0)
	Begin
		SET @MessageType='acmt.011.001.02';
	End
	ELSE IF (CHARINDEX('acmt.014.001.02',@RequestData) > 0)
	Begin
		SET @MessageType='acmt.014.001.02';
	End
	----Insert Raw Data 
	set @TxnNo=NEWID();
	INSERT INTO dbo.IncomingRawData (Reference,RawMessage,OutputDate,MessageType)
	VALUES(@TxnNo,LTRIM(RTRIM(@RequestData)),GETDATE(),@MessageType);  
	--
	Select @Bank =(CASE WHEN ParamName = 'BANK_CODE' THEN ParamValue ELSE @Bank END)
	From SysParams where ParamName in('BANK_CODE'); 
	Select @RespStat as RespStatus, @RespMsg as RespMessage, @TxnNo as TxnNo,cast(@Bank as int) as Code, @MessageType as MessageType;

END TRY
BEGIN CATCH
	EXEC dbo.SP_RethrowError 0;
	Select 3 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;
END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_RN_ProcessIncomingReq')
BEGIN
	DROP PROCEDURE dbo.SP_RN_ProcessIncomingReq
END
GO
/*-- =============================================
-- Author : Eliud Ndede
-- Create date : 12-Jan-2023
-- Description : Process Incoming CallBack
-- ============================================= */
Create Procedure dbo.SP_RN_ProcessIncomingReq
(
	@TxnNo varchar(50)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare
	@RespStat int = 0,
	@RespMsg varchar(150) = 'OK',
	@MessageType varchar(50),   
	@RequestData xml,
	@Code int = 0;
BEGIN TRY

	SELECT top 1  
		@MessageType=MessageType,   
		@RequestData=RawMessage 
	FROM IncomingRawData a 
	WHERE a.Reference=@TxnNo;  


	If( @RequestData is null)
	Begin
		Select 2 as RespStatus, 'Raw Content Not Passed' as RespMessage;
		RETURN;
	End
	IF(@MessageType='acmt.010.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=100,RStatDesc=a.[Status]  
		From dbo.Fn_acmt010(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnId  
	End  
	ELSE IF(@MessageType='acmt.011.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=200,RStatDesc=a.RejectionReason  
		From dbo.Fn_acmt011(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnNo and AccountOpeningRequest.RStatId<>100  
	End  
	ELSE IF(@MessageType='acmt.014.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=(Case a.[Status] when 'rejected' then 200 else 100 end),RStatDesc=a.[Status]  
		From dbo.Fn_acmt014(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnNo and RStatId<>200  
	End  
	ELSE IF(@MessageType='acmt.006.001.06')  
	Begin  
		Update AccountModifyRequest set RStatId=100,RStatDesc=a.[Status]  
		From dbo.Fn_acmt006(@RequestData) a  
		Where a.Ref=AccountModifyRequest.TxnNo  
	End  
	ELSE IF(@MessageType='pacs.002.001.10')  
	Begin  
		Update AccountTransfersRequest set RStatId=(case a.TransactionStatus when 'CANC' then 200 when 'ACSC' then 100 when 'PDNG' then 0 else 0 end) ,RStatDesc=a.TransactionStatus  
		From dbo.Fn_pacs002(@RequestData) a  
		Where a.OriginalEndToEndId=AccountTransfersRequest.EndToEndId  
  
		Update AccountTransfersRequest set RStatId=(case a.TransactionStatus when 'CANC' then 200 when 'ACSC' then 100 when 'PDNG' then 0 else 0 end),RStatDesc=a.TransactionStatus  
		From dbo.Fn_pacs002(@RequestData) a  
		Where a.MsgID=AccountTransfersRequest.TxnNo  
	End  
	ELSE IF(@MessageType='pacs.007.001.09')  
	Begin  
		declare @reversal varchar(1000)='pacs.007.001.09';
		--Update AccountTransfersRequest set RStatId=100,RStatDesc=a.TransactionStatus  
		--From dbo.Fn_pacs002(@contents) a  
		--Where a.OriginalEndToEndId=AccountTransfersRequest.TxnNo  
  
		--Update AccountTransfersRequest set RStatId=100,RStatDesc='Reversed'  
		--From dbo.Fn_pacs007(@contents) a  
		--Where a.OrgnlEndToEndID=AccountTransfersRequest.MsgId  
	End  
	ELSE IF(@MessageType='pacs.008.001.08')  
	Begin  
		Set @code = (NEXT VALUE FOR dbo.sq_Transfers);  
		--Generate Transaction No  
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))  
		INSERT INTO @TxnNoTable  
		Exec sp_GenerateTxnNo   
		Select @TxnNo = TxnNo From @TxnNoTable;   
  
		INSERT INTO dbo.Transfers(TransferCode,TxnNo,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,  
		EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount,SettlementDate,  
		Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,  
		CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,Status,ProcDate)  
		Select top(1) @Code,@TxnNo,a.MsgId,a.CreateDateTime,a.NbOfTxs,a.SttlmInfoMethod,a.GroupInstructingAgent,a.GroupInstructedAgent,a.InstrId,  
		a.EndToEndId,a.TxId,a.PayTypeCategoryPurp,a.InterbankSttlmCurrency,a.InterbankSttlmAmount,a.InterBankSttlmDate,a.Charge,  
		a.InitiatingPartyName,a.InitiatingPartyOrgID,a.InitiatingPartySchemeName,a.DebtorName,a.DebtorAccount,a.DbtrAgent,  
		a.CreditorName,a.CdtrAgent,a.CdtrAcctId,a.PurposeCode,a.UnstructuredRemittance,a.StructuredRemittanceTypeCode,  
		a.StructuredRemittanceNumber,a.StructuredRemittanceDate,0,getdate()  
		From [dbo].[Fn_pacs008](@RequestData) a  
	End  
	Select 0 as RespStatus, 'Successful' as RespMessage; 

END TRY
BEGIN CATCH
	EXEC dbo.SP_RethrowError 0;
	Select 3 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;
END CATCH
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_AccountTransfersRequestAdd')
BEGIN
	DROP PROCEDURE dbo.SP_AccountTransfersRequestAdd
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 30-March-2020
-- Modified date : 19-Jan-2023 to cater for duplicate retries
-- Description : Insert Procedure for Account Transfer
---------------:Request Add 
-- ============================================= */
Create Procedure dbo.SP_AccountTransfersRequestAdd
(
	@TxnId varchar(100), 
	@DestBank varchar(100),
	@Amount decimal(29,2),
	@Currency varchar(100),
	@SettlementDate datetime,	 
	@DbtrName varchar(100),
	@DbtrAcct varchar(100), 
	@CdtrName varchar(100),
	@CdtrAcct varchar(100), 
	@RmtInf  varchar(100),
	@AppCode varchar(20),
	@Apptoken varchar(1000),
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@TxnNo varchar(100)='',
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100),
			@CreDtTm datetime,
			@FilePath varchar(max),			
			@SettlementDate2 date;
    BEGIN TRY
		
		--Check if transaction Already Processed
		IF EXISTS (SELECT * FROM AccountTransfersRequest a where a.TxId=@TxnId)
		BEGIN
			 --Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used/Must be Unique' as RespMessage;	
			 --RETURN;
			 select top 1  @TxnNo=a.TxnNo  from AccountTransfersRequest a where  a.TxId=@TxnId;
			 If(@TxnNo='' or @TxnNo is null)
			 Begin
				set @TxnNo=@TxnId;
			 End
			 Select 9 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used/Must be Unique' as RespMessage,@TxnNo as TxnNo;
			 INSERT INTO dbo.AccountTransfersRequestDupl(TxnId,TxnNo,CreDtTm,ArcDtTm) VALUES(@TxnId,@TxnNo,GETDATE(),GETDATE())
			 RETURN;
		END 
		--Select Bank Code 
		Select	 
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end 
		FROM SysParams a 
		WHERE a.ParamName In('BANK_NAME','BANK_CODE'); 

		set @SettlementDate2=cast(@SettlementDate as date);
		--Parameters Validation
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing/Must be Unique' as RespMessage;	
			 RETURN;
		END 
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Originating Bank Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@DestBank='' or @DestBank is null )
		BEGIN
			 Select 1 as RespStatus, 'Destinating Bank Not set' as RespMessage;	
			 RETURN;
		END 
		IF (@Amount=0)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Amount '+ cast(@Amount as varchar(100)) as RespMessage;	
			 RETURN;
		END 
		IF (@Currency='' or @Currency is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Currency' as RespMessage;	
			 RETURN;
		END 
		 
		IF (ISDATE(@SettlementDate)=0)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Settlement Date '+ cast(@SettlementDate as varchar(100))+' ' as RespMessage;	
			 RETURN;
		END  
		IF (@DbtrAcct='' or @DbtrAcct is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Debtor Account' as RespMessage;	
			 RETURN;
		END 
		IF (@DbtrName='' or @DbtrName is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Debtor Name' as RespMessage;	
			 RETURN;
		END 
		IF (@CdtrName='' or @CdtrName is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Creditor Name' as RespMessage;	
			 RETURN;
		END 
		IF (@CdtrAcct='' or @CdtrAcct is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Creditor Account No' as RespMessage;	
			 RETURN;
		END 
		IF (@RmtInf='' or @RmtInf is null )
		BEGIN
			 Select 1 as RespStatus, 'Payment Information is Blank' as RespMessage;	
			 RETURN;
		END 
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;	
		--Insert Record		
		INSERT INTO dbo.AccountTransfersRequest
		(TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstdAgt,InstgAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,
		IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm,
		DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,
		RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,
		RMsgId,RStatId,RStatDesc,AppCode,Apptoken) VALUES
		(@TxnNo,@TxnNo,getdate(),1,'INDA',@BankCode,@DestBank,@TxnId,@TxnId,@TxnId,'000',@Currency,
		@Amount,@SettlementDate2,'SHAR',@BankName,@BankCode,
		'CHAN',@DbtrName,@DbtrAcct,@BankCode,@DestBank,@CdtrName,@CdtrAcct,'000',@RmtInf,'CINV',
		@TxnId,@TxnId,@SettlementDate2,'','','',@AppCode,@Apptoken)
		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage; 
	END TRY
	BEGIN CATCH
		Rollback Transaction;
		EXEC dbo.SP_RethrowError @MakerId;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
GO

 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TR' AND name = 'Tgr_Insert_Update_Rswitch_Response')
BEGIN
	DROP TRIGGER dbo.Tgr_Insert_Update_Rswitch_Response;
END
GO

--Sp_AccountPaymentStatusRequestAdd