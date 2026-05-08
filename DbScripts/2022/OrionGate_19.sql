
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccessPostingData')
BEGIN
	DROP PROCEDURE dbo.sp_AccessPostingData
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 03-Oct-2022
-- Description : Get Access Posting Data
-- ============================================= */ 
Create PROCEDURE dbo.sp_AccessPostingData
(	
	@MessageId varchar(50)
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
			@tsp varchar(100)='',
			@txnid varchar(100)='',
			@destbank varchar(100)='',
			@amount varchar(100)='',
			@currency varchar(100)='',
			@settlementdate varchar(100)='',
			@dbtrname varchar(100)='',
			@dbtracct varchar(100)='',
			@cdtrname varchar(100)='',
			@cdtracct varchar(100)='',
			@GL_ACCOUNT varchar(100)='',
			@rmtinf varchar(100)='',
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)=''--,@CheckTxnId varchar(100)='6770301160';

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
			---- Get posting settings
			Select	
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data4 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data2 end,
				@GL_ACCOUNT = Case when a.ParamName = 'GL_ACCOUNT' then a.ParamValue else @GL_ACCOUNT end 
			FROM SysParams a 
			WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO','GL_ACCOUNT');		
			---- Get posting Data
			Select top 1 
				@Code = a.TransferCode,
				@tsp=a.CreateDate,
				@txnid=a.TxnNo,
				@destbank=a.DebtorAgent,
				@amount=a.SettlementAmount,
				@currency=a.SettlementCurrency,
				@settlementdate=a.SettlementDate,
				@dbtrname=coalesce(a.DebtorName,'Not Provided'),
				@dbtracct=a.DebtorAccount,
				@cdtrname=coalesce(a.CreditorName,'Not Provided'),
				@cdtracct=a.CreditorAccount,
				@rmtinf=coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
				@ref_no=LEFT(@cdtracct,3)+'RNDPS'+ SUBSTRING('000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000',1,(8 - LEN(cast(a.TransferCode as varchar(10))))) +  cast(a.TransferCode as varchar(10)),--LEFT(REPLACE(a.MessageId,'.',''),8)
				@user_id='Access',
				@src_id='Access' 
		From Transfers a
		Where a.MessageId = @MessageId;


			--validation
		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@GL_ACCOUNT='' or @GL_ACCOUNT is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter GL_ACCOUNT Not Maintained' as RespMessage;	
			 RETURN;
		END 
		set @PostJson='';  
		set @PostJson='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:sendTransfer>
			<!--Optional:-->
			<acc:fromAccount>'+@GL_ACCOUNT+'</acc:fromAccount>
			<!--Optional:-->
			<acc:fromAccType>221</acc:fromAccType>
			<!--Optional:-->
			<acc:toAccount>'+@cdtracct+'</acc:toAccount>
			<!--Optional:-->
			<acc:toAccType>241</acc:toAccType>
			<!--Optional:-->
			<acc:sAmt>'+@amount+'</acc:sAmt>
			<!--Optional:-->
			<acc:Reference>'+@ref_no+'</acc:Reference>
			<!--Optional:-->
			<acc:Description>'+@rmtinf+'</acc:Description>
			<!--Optional:-->
			<acc:SecureKey></acc:SecureKey>
		</acc:sendTransfer>
		</soapenv:Body>
		</soapenv:Envelope>';
			 
		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:getAccountSummary>
		<!--Optional:-->
		<acc:ACCTSNO>'+ @cdtracct+'</acc:ACCTSNO>
		</acc:getAccountSummary>
		</soapenv:Body>
		</soapenv:Envelope>';	

		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@CustInfodata as Data3,@Data4 as Data4,@PostJson as Data5, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccesssPostingRetryData')
BEGIN
	DROP PROCEDURE dbo.sp_AccesssPostingRetryData
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 03-Oct-2022
-- Description : Get Accesss Posting Retry Data
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_AccesssPostingRetryData]
	@MessageId varchar(50)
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
			@cdtracct varchar(100)='',
			@ref_no varchar(100)='',
			@PostJson varchar(max)='',
			@user_id varchar(100)='Access',
			@src_id varchar(100)='Access',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='';

    BEGIN TRY 
		---- Get posting settings
		set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
		set @timestamp=substring(@timestampOrg,3,12);

		Select	
			@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data2 end,
			@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data4 end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO');	

		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
			 RETURN;
		END 

		---- Get posting Data
		Select top 1  
			@Code=a.Id, 
			@txnid=a.TxnNo,
			@cdtracct=b.CreditorAccount,  
			@PostJson=a.RetryJsonData,
			@user_id='Access',
			@src_id='Access',
			@ref_no=b.TransactionId
		From TransfersRetry a,Transfers b
		Where a.MessageId = @MessageId and a.MessageId=b.MessageId
		and a.RetryStatus=0;
		
		--Customer Info Req
		set @CustInfodata=''; 

		set @CustInfodata='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:getAccountSummary>
		<!--Optional:-->
		<acc:ACCTSNO>'+ @cdtracct+'</acc:ACCTSNO>
		</acc:getAccountSummary>
		</soapenv:Body>
		</soapenv:Envelope>';
		 
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,
		@PostJson as Data6,@Data7 as Data7,
		@CustInfodata as Data8, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountOpeningParams')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountOpeningParams
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-22
-- Description : Get Account Opening Params
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountOpeningParams
(	 
	@CreatedBy int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'OK',
			@TxnNo varchar(100)='', 
			@BO_ID varchar(1000)='',
			@BO_KEY varchar(1000)='',
			@BO_TOKEN_URL varchar(1000)='',
			@BO_ACC_OPEN_URL varchar(1000)='';

    BEGIN TRY
		 Select	
			@BO_ID = Case when a.ParamName='BO_ID' then a.ParamValue else @BO_ID end,
			@BO_KEY = Case when a.ParamName ='BO_KEY' then a.ParamValue else @BO_KEY end,
			@BO_ACC_OPEN_URL = Case when a.ParamName='BO_ACC_OPEN_URL' then a.ParamValue else @BO_ACC_OPEN_URL end,
			@BO_TOKEN_URL = Case when a.ParamName='BO_TOKEN_URL' then a.ParamValue else @BO_TOKEN_URL end 
		FROM SysParams a 
		WHERE a.ParamName In('BO_ID','BO_KEY','BO_ACC_OPEN_URL','BO_TOKEN_URL');
		IF (@BO_ID='' or @BO_ID is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Client App. Id [BO_ID] Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@BO_KEY='' or @BO_KEY is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Client App. key [BO_KEY] Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@BO_TOKEN_URL='' or @BO_TOKEN_URL is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Token EndPoint [BO_TOKEN_URL] Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@BO_ACC_OPEN_URL='' or @BO_ACC_OPEN_URL is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Open Account EndPoint [BO_ACC_OPEN_URL] Not Maintained' as RespMessage;	
			 RETURN;
		END 
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;
		
		
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 set @TxnNo=NEWID();
		END 
		Select @TxnNo as Data1,@BO_ID as Data2,@BO_KEY as Data3,@BO_ACC_OPEN_URL as Data4,@BO_TOKEN_URL as Data5,@RespStat as RespStatus,  @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO 
 




