IF NOT EXISTS(select TOP 1 a.Id from SysParams a where a.ParamName='THIRD_PARTY_TOKEN')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_TOKEN','29dca50b445b287824189aac663ed326d423e173','THIRD_PARTY_TOKEN');
END
GO

IF EXISTS(select TOP 1 a.Id from SysParams a where a.ParamName='BANK_CODE' and ParamValue='20')
BEGIN
	UPDATE SysParams SET ParamValue='http://localhost:8080/lookup-internal/' WHERE ParamName='THIRD_PARTY_ACC_CALLBACK';
	UPDATE SysParams SET ParamValue='http://localhost:8080/transfer-callback/' WHERE ParamName='THIRD_PARTY_PYMT_OUT_CALLBACK';
	UPDATE SysParams SET ParamValue='http://localhost:8080/incoming-transfer-request/' WHERE ParamName='THIRD_PARTY_PYMT_IN_CALLBACK';
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAPostingData')
BEGIN
	DROP PROCEDURE dbo.sp_BOAPostingData
END
GO  
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get BOA Posting Data
-- ============================================= */ 
CREATE PROCEDURE [dbo].sp_BOAPostingData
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
			@rmtinf varchar(100)='',
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@LoginJson varchar(max)='',
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)=''

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
		---- Get posting Data
				Select top 1 
					@Code = a.TransferCode,
					@tsp=a.CreateDate,
					@txnid=LTRIM(RTRIM(a.TransactionId)),
					@destbank=LTRIM(RTRIM(a.DebtorAgent)),
					@amount=LTRIM(RTRIM(a.SettlementAmount)),
					@currency=LTRIM(RTRIM(a.SettlementCurrency)),
					@settlementdate=LTRIM(RTRIM(a.SettlementDate)),
					@dbtrname=LTRIM(RTRIM(coalesce(a.DebtorName,'Not Provided'))),
					@dbtracct=LTRIM(RTRIM(a.DebtorAccount)),
					@cdtrname=LTRIM(RTRIM(coalesce(a.CreditorName,'Not Provided'))),
					@cdtracct=LTRIM(RTRIM(a.CreditorAccount)),
					@rmtinf=LTRIM(RTRIM(a.UnstructuredRemittance)),
					@ref_no=LTRIM(RTRIM(a.TransactionId)),
					@user_id='BOA',
					@src_id='BOA',
					@Data1=LTRIM(RTRIM(a.TxnNo))
			From Transfers a
			Where a.MessageId = @MessageId;			

			-- Get posting settings
		Select	
			@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data4 end,
			@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data2 end,
			@Data6 = Case when a.ParamName = 'THIRD_PARTY_LOGIN_CALLBACK' then a.ParamValue else @Data6 end,
			@Data8 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data8 end, 
			@Data9 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data9 end ,
			@Data10 = Case when a.ParamName = 'GL_ACCOUNT' then a.ParamValue else @Data10 end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO','THIRD_PARTY_LOGIN_CALLBACK',
		'THIRD_PARTY_USER','THIRD_PARTY_PWD','GL_ACCOUNT');	
			
		--validation
		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data10='' or @Data10 is null )
		BEGIN
			 Select 1 as RespStatus, 'Debit Account Parameter GL_ACCOUNT Not Maintained' as RespMessage;	
			 RETURN;
		END 
		set @PostJson=''; 
		set @PostJson='<?xml version="1.0" encoding="utf-8"?>
		<TransferIncomingRequest>
		<transfer_ref>"'+@txnid+'"</ transfer_ref>  
		<dr_account>"'+@cdtracct+'"</dr_account> 
		<cr_account>"'+@Data10+'"</cr_account> 
		<transfer_amount>"'+@amount+'"</transfer_amount> 
		<transfer_curr>"'+@currency+'"</transfer_curr> 
		<transfer_narration>"'+@rmtinf+'"</transfer_narration> 
		</TransferIncomingRequest>';		

		--Customer Info Req
		set @CustInfodata=''; 
		set @CustInfodata=' <?xml version="1.0" encoding="utf-8"?>
		<GetAccountInfoRequest>
		<account_number>"'+@cdtracct+'"</account_number>  
		</GetAccountInfoRequest>';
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
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@CustInfodata as Data3,@Data4 as Data4,@PostJson as Data5, 
		@Data6 as Data6,@LoginJson as Data7,'' as Data8,'' as Data9,@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError 999;
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 17-June-2020
-- Description : Load ParameterDetails
-- ============================================= */
ALTER Procedure [dbo].[Sp_SysParamsGetDetails]
(
	@ParamName varchar(100)		 
)
AS
BEGIN
SET NOCOUNT ON; 
Declare 
		@RespStat int = 0,
		@RespMsg varchar(150) = 'Record Loaded Successfully',
		@ParamValue varchar(1000)='',
		@Data1 varchar(100)='',
		@Data2 varchar(100)='',
		@Data3 varchar(100)='',
		@Data4 varchar(100)='',
		@Data5 varchar(100)='',
		@Data6 varchar(100)='',
		@Data7 varchar(100)='',
		@Data8 varchar(100)='',
		@Data9 varchar(100)='',
		@Data10 varchar(100)='',
		@Data11 varchar(100)='',				
		@Bank int=0,
		@BankCode varchar(100)='00';
BEGIN TRY
		set @ParamName=LTRIM(RTRIM(@ParamName));
		IF(@ParamName IS NULL OR @ParamName='')
		Begin
		SELECT 1 as RespStatus, 'Parameter Name not Provided' as RespMessage; 
		Return;
		End
		Select top 1 @BankCode =ParamValue From SysParams where ParamName='BANK_CODE'; 
		Set @Bank=cast(@BankCode as int);
		If(@ParamName='THIRD_PARTY_ACC_CALLBACK')
		Begin
			If(@Bank='20')--AB BANK
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_ACC_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_TOKEN');	
			End
			ELSE IF(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_ACC_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank='900')--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End				
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_OUT_CALLBACK')
		Begin
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_TOKEN');	
			End 
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End 
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End	 
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank='900')--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_IN_CALLBACK')
		Begin				
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_TOKEN');		 
			End
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');		 
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End			
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank='900')--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_RVS_CALLBACK')
		Begin 
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_TOKEN');		 
			End
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');		 
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End

			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			Else If(@Bank='900')--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			
		End
		ELSE
		Begin
		Select distinct   @ParamValue =a.ParamValue  
		FROM SysParams a 
		WHERE a.ParamName=@ParamName;
		End			 	
	SELECT @ParamName as ParamNam,@ParamValue as ParamValue, @Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,@Data6 as Data6, 
	@Data7 as Data7,@Data8 as Data8,@RespStat as RespStatus, @RespMsg as RespMessage; 
END TRY
BEGIN CATCH 
	EXEC dbo.SP_RethrowError 0;		 	
	Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
END CATCH
END
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ABBankPostingData')
BEGIN
	DROP PROCEDURE dbo.sp_ABBankPostingData
END
GO  
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get AB Posting Data
-- ============================================= */ 
CREATE PROCEDURE dbo.sp_ABBankPostingData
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
			@tsp varchar(100)='',
			@txnid varchar(100)='',
			@destbank varchar(100)='',
			@Frombankswt varchar(100)='',
			@FrombankName varchar(100)='',
			@amount varchar(100)='',
			@currency varchar(100)='',
			@settlementdate varchar(100)='',
			@dbtrname varchar(100)='',
			@dbtracct varchar(100)='',
			@cdtrname varchar(100)='',
			@cdtracct varchar(100)='',
			@rmtinf varchar(100)='',
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='', 
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@THIRD_PARTY_PYMT_IN_CALLBACK  varchar(max)='',
			@THIRD_PARTY_PYMT_CUST_INFO  varchar(max)='',			 
			@THIRD_PARTY_TOKEN  varchar(max)='',
			@GL_ACCOUNT  varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)=''
			

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
			set @tsp=FORMAT (getdate(), 'yyyy-MM-ddTHH:mm:ss');
		---- Get posting Data
				Select top 1 
					@Code = a.TransferCode, 
					@txnid=ltrim(rtrim(a.TxnNo)),
					@destbank=ltrim(rtrim(a.DebtorAgent)),
					@amount=ltrim(rtrim(a.SettlementAmount)),
					@currency=ltrim(rtrim(a.SettlementCurrency)),
					@settlementdate=a.SettlementDate,
					@dbtrname=coalesce(ltrim(rtrim(a.DebtorName)),'Not Provided'),
					@dbtracct=ltrim(rtrim(a.DebtorAccount)),
					@cdtrname=coalesce(ltrim(rtrim(a.CreditorName)),'Not Provided'),
					@cdtracct=ltrim(rtrim(a.CreditorAccount)),
					@rmtinf=LTRIM(RTRIM(a.UnstructuredRemittance))+ ' - Msg Id '+ Coalesce(a.TransactionId,''),--- coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
					@ref_no=ltrim(rtrim(a.TransactionId)),
					@user_id='AB',
					@src_id='AB',
					@Data1=ltrim(rtrim(a.TxnNo))
			From Transfers a
			Where a.MessageId = @MessageId;		
			-- Get posting settings
		Select	
			@THIRD_PARTY_PYMT_IN_CALLBACK = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @THIRD_PARTY_PYMT_IN_CALLBACK end,
			@THIRD_PARTY_PYMT_CUST_INFO = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @THIRD_PARTY_PYMT_CUST_INFO end,			
			@THIRD_PARTY_TOKEN = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @THIRD_PARTY_TOKEN end,  
			@GL_ACCOUNT = Case when a.ParamName = 'GL_ACCOUNT' then a.ParamValue else @GL_ACCOUNT end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO','GL_ACCOUNT','THIRD_PARTY_TOKEN');	

		select top 1 
			@Frombankswt=LTRIM(RTRIM(a.SWIFT_CODE)),
			@FrombankName=LTRIM(RTRIM(coalesce(a.LIB_BAN,@destbank)))
		from CODE_BNR_BANQUE a where a.COD_B=@destbank;
		--validation
		IF (@THIRD_PARTY_PYMT_IN_CALLBACK='' or @THIRD_PARTY_PYMT_IN_CALLBACK is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@THIRD_PARTY_PYMT_CUST_INFO='' or @THIRD_PARTY_PYMT_CUST_INFO is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@THIRD_PARTY_TOKEN='' or @THIRD_PARTY_TOKEN is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_TOKEN Not Maintained' as RespMessage;	
			 RETURN;
		END   
		select top 1 @Frombankswt=LTRIM(RTRIM(a.SWIFT_CODE)) from CODE_BNR_BANQUE a where a.COD_B=@destbank;
		--validation
		IF (@Frombankswt='' or @Frombankswt is null )
		BEGIN
			 Select 1 as RespStatus, @destbank+' Swift Code URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		set @PostJson='';  
		set @PostJson='{"amount":'+ @amount+', "beneficiaryAccountNumber":"'+@cdtracct+'","sourceBankCode":"'+ @Frombankswt+'","sourceAccountNumber":"'+@dbtracct+'","sourceAccountHolderName":"'+@dbtrname+'","transaction_id": "'+@ref_no+'"}';
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 		 
		--Customer Info Req 
		set @CustInfodata='';  
		set @CustInfodata='{"credit_account":"'+@cdtracct+'"}';
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END  
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,
		@THIRD_PARTY_TOKEN as Data2, '' as Data3,
		@THIRD_PARTY_PYMT_CUST_INFO as Data4, @CustInfodata as Data5,
		@THIRD_PARTY_PYMT_IN_CALLBACK as Data6, @PostJson  as Data7,@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO



