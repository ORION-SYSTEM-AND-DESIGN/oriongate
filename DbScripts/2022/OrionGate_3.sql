IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='CBSRespData' AND Object_ID =Object_ID('Transfers'))
BEGIN		  
	ALTER TABLE Transfers Add  CBSRespData varchar(max) default('');
END;
GO
Update Transfers set  CBSRespData='' where CBSRespData is null ;
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UpdatePostingData')
BEGIN
	DROP PROCEDURE dbo.sp_UpdatePostingData
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description:	A stored procedure to update Post status
-- ============================================= */ 
Create PROCEDURE dbo.sp_UpdatePostingData
(	@TransferCode int,
	@CBSRef varchar(200),
	@CBSMessage varchar(300),
	@CBSRespData varchar(max)='',
	@Status int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@DebitAcc varchar(100),
			@CreditAcc varchar(100),
			@Amount int,
			@Description varchar(250),
			@Reference varchar(100),
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@SettData1 varchar(150),
			@SettData2 varchar(150),
			@SettData3 varchar(150),
			@SettData4 varchar(150),
			@SettData5 varchar(150),
			@SettData6 varchar(150),
			@SettData7 varchar(150),
			@SettData8 varchar(300)

    BEGIN TRY

		---- Update record

		Update Transfers set CBSRef = @CBSRef, CBSMessage = @CBSMessage, Status = @Status,
		CBSRespData=@CBSRespData
		Where TransferCode = @TransferCode
			
		
		---- Create response
		Select  @RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError 0;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='TransfersRvsl')
BEGIN
	DROP TABLE TransfersRvsl;
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='TransfersRvslRequest')
BEGIN
	CREATE TABLE dbo.TransfersRvslRequest
	(
		Id int IDENTITY(1,1) NOT NULL,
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
		Status int NOT NULL DEFAULT ((0)),
		CBSRef varchar(200) NULL,
		JsonData varchar(3000) NULL DEFAULT (''),
		TxnNo varchar(50) NULL DEFAULT ((0)),
		ProcDate datetime NULL DEFAULT (getdate()),
		CBSRespData varchar(max) NULL DEFAULT (''),
		RvslMsgId varchar(100) NOT NULL,
		RvslCreDtTm  varchar(100) NOT NULL,
		RvslRsn  varchar(100) NOT NULL,
		RvslId   varchar(100) NOT NULL,
		RvslCBSMessage varchar(300) NULL,
		RvslStatus int NOT NULL DEFAULT ((0)),
		RvslCBSRef varchar(200) NULL,
		RvslJsonData varchar(3000) NULL DEFAULT (''),
		RvslTxnNo varchar(50) NULL DEFAULT ((0)),
		RvslCBSRespData varchar(3000) NULL DEFAULT ('')
	)
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_MTNPostingReversalData')
BEGIN
	DROP PROCEDURE dbo.sp_MTNPostingReversalData
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 13-March-2022
-- Description : Get MTN Posting Reversal Data
-- ============================================= */ 
CREATE PROCEDURE dbo.sp_MTNPostingReversalData	
(
	@RvslMsgId varchar(50),
	@RvslCreDtTm varchar(50),
	@RvslId varchar(50),
	@RvslOrgnlMsgId varchar(50),
	@RvslOrgnlEndToEndId varchar(50),
	@RvslOrgnlTxId varchar(50),
	@RvslRsn varchar(50)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@Data1 varchar(1000)='',
			@Data2 varchar(100)='',
			@Data3 varchar(100)='',
			@Data4 varchar(100)='',
			@Data5 varchar(100)='',
			@Data6 varchar(max)='',
			@Data7 varchar(100)='',
			@Data8 varchar(100)='',
			@Data9 varchar(100)='',
			@Data10 varchar(100)='',
			@Data11 varchar(100)='', 
			@txnid varchar(100)='',
			@destbank varchar(100)='', 
			@CBSRef varchar(100)='',
			@PostJson varchar(max)='', 
			@TxnNo varchar(50),
			@RvslrespStatus varchar(50),
			@RvslrespMessage varchar(100);

    BEGIN TRY
			--Generate Transaction No
			Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
			INSERT INTO @TxnNoTable
			Exec sp_GenerateTxnNo 
			Select @TxnNo = TxnNo From @TxnNoTable;	

			--Insert Reversal Data
			INSERT INTO dbo.TransfersRvslRequest(TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent
			,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId
			,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,
			RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData)
			SELECT TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent
			,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount,SettlementDate,Charge,InitiatingParty
			,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
			,CBSMessage,[Status],CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,
			@RvslMsgId,@RvslCreDtTm,@RvslRsn,@RvslId,'',0,'','',@TxnNo,''
			FROM dbo.Transfers 
			Where EndToEndId=@RvslOrgnlEndToEndId; 

		---- Get posting Data
				Select top 1 
					@Code = a.TransferCode, 
					@txnid=coalesce(a.RvslId,@RvslId),
					@RvslrespStatus='4',
					@RvslrespMessage='Payment Reversed '+ coalesce(a.RvslRsn,'CANC'),
					@destbank=a.DebtorAgent,  
					@CBSRef=coalesce(a.CBSRef,@RvslOrgnlEndToEndId) 
			From TransfersRvslRequest a
			Where a.EndToEndId = @RvslOrgnlEndToEndId;
			If(@Code=0 or @Code is null)
			Begin
				Set @code = (NEXT VALUE FOR dbo.sq_Transfers);
			ENd
			set @PostJson='{"txnno":"'+ @TxnNo +'","txnid":"'+ @txnid +'","OrgTxnId":"'+ @CBSRef +'","respStatus":"'+ @RvslrespStatus +'","respMessage":"'+ @RvslrespMessage +'"}';
		---- Get posting settings
		Select	@Data1 = Case when a.ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' then a.ParamValue else @Data1 end,
		@Data2 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data2 end,
		@Data3 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data3 end,
		@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data4 end,
		@Data5 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data5 end
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');			 
			
			
		UPDATE TransfersRvslRequest set RvslJsonData=@PostJson  where EndToEndId = @RvslOrgnlEndToEndId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,@PostJson as Data6, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError 0;	
		Select  @Code as Code,@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UpdatePostingReversalData')
BEGIN
	DROP PROCEDURE dbo.sp_UpdatePostingReversalData
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 13-Mar-2022
-- Description:	A stored procedure to update Reversal Post status
-- ============================================= */ 
Create PROCEDURE dbo.sp_UpdatePostingReversalData
(	
	@TransferCode int,
	@CBSRef varchar(200),
	@CBSMessage varchar(300),
	@CBSRespData varchar(max)='',
	@Status int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'Record Saved Successfully'

    BEGIN TRY
		---- Update record
		Update TransfersRvslRequest set RvslCBSRef = @CBSRef, RvslCBSMessage = @CBSMessage, RvslStatus = @Status,
		RvslCBSRespData=@CBSRespData
		Where TransferCode = @TransferCode
			
		
		---- Create response
		Select  @RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError 0;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO
