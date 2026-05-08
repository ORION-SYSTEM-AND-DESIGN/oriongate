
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
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 30-March-2020
-- Modified date : 19-Jan-2023 to cater for duplicate retries
-- Description : Insert Procedure for Account Transfer
---------------:Request Add 
-- ============================================= */
ALTER Procedure dbo.SP_AccountTransfersRequestAdd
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
