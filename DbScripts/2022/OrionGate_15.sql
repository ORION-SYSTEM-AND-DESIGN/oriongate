--DELETE FROM SysParams WHERE ParamName IN ('POST_URL','API_AGENT','SYSTEM_USER','API_USER','API_PASS');
 

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_PYMT_IN_CALLBACK')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_PYMT_IN_CALLBACK','http://192.168.0.213:8082/api/v1/bankTransfer','THIRD_PARTY_PYMT_IN_CALLBACK')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='http://192.168.0.213:8082/api/v1/bankTransfer' WHERE ParamName='THIRD_PARTY_PYMT_IN_CALLBACK'
END
GO

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_LOGIN_CALLBACK')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_LOGIN_CALLBACK','http://192.168.0.213:8082/login','THIRD_PARTY_LOGIN_CALLBACK')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='http://192.168.0.213:8082/login' WHERE ParamName='THIRD_PARTY_LOGIN_CALLBACK'
END
GO

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_PYMT_CUST_INFO')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_PYMT_CUST_INFO','http://192.168.0.213:8082/','THIRD_PARTY_PYMT_CUST_INFO')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='http://192.168.0.213:8082/' WHERE ParamName='THIRD_PARTY_PYMT_CUST_INFO'
END
GO  -- --sp_CogePostingData--IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_CogePostingData')
--BEGIN
--	DROP PROCEDURE dbo.sp_CogePostingData
--END
--GO 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get Coge Posting Data
-- ============================================= */ 
alter PROCEDURE [dbo].[sp_CogePostingData]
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
			@timestamp varchar(100)=''--,@CheckTxnId varchar(100)='6770301160';

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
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
					@rmtinf=LTRIM(RTRIM(a.UnstructuredRemittance)),--- coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
					@ref_no=a.TransactionId,
					@user_id='Coge',
					@src_id='Coge',
					@Data1=a.TxnNo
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
		--IF (@Data2='' or @Data2 is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
		--	 RETURN;
		--END 
		IF (@Data6='' or @Data6 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_LOGIN_CALLBACK Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data8='' or @Data8 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_USER Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data9='' or @Data9 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_PWD Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data10='' or @Data10 is null )
		BEGIN
			 Select 1 as RespStatus, 'Debit Account Parameter GL_ACCOUNT Not Maintained' as RespMessage;	
			 RETURN;
		END 

		set @PostJson=''; 
		set @PostJson='{"debit_account":"'+ltrim(rtrim(@Data10))+'", "credit_account":"'+ltrim(rtrim(@cdtracct))+'",
		"total_amount":'+ @amount+', "reference_number":"'+ltrim(rtrim(@txnid))+'", "description":"'+@rmtinf+'"}';		

		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata='';
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		set @LoginJson='';
		set @LoginJson='{"username":"'+LTRIM(RTRIM(@Data8))+'","password":"'+LTRIM(RTRIM(@Data9))+'"}';
		IF (@LoginJson='' or @LoginJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post API Login Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		--IF (@CustInfodata='' or @CustInfodata is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
		--	 RETURN;
		--END 

		
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@CustInfodata as Data3,@Data4 as Data4,@PostJson as Data5, 
		@Data6 as Data6,@LoginJson as Data7,@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_USER')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_USER','CLMS','THIRD_PARTY_USER')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='CLMS' WHERE ParamName='THIRD_PARTY_USER'
END
GO  

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_PWD')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_PWD','CLMS321','THIRD_PARTY_PWD')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='CLMS321' WHERE ParamName='THIRD_PARTY_PWD'
END
GO 
 