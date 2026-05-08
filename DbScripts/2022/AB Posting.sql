
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get AB Posting Data
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_ABBankPostingData]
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
			--@Data2 varchar(100)='',
			--@Data3 varchar(100)='',
			--@Data4 varchar(100)='',
			--@Data5 varchar(100)='',
			--@Data6 varchar(max)='',
			--@Data7 varchar(100)='',
			--@Data8 varchar(100)='',
			--@Data9 varchar(100)='',
			--@Data10 varchar(100)='',
			--@Data11 varchar(100)='',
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
			@LoginUrl varchar(1000)='',
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@THIRD_PARTY_PYMT_IN_CALLBACK  varchar(max)='',
			@THIRD_PARTY_PYMT_CUST_INFO  varchar(max)='',
			@THIRD_PARTY_LOGIN_CALLBACK  varchar(max)='',
			@THIRD_PARTY_USER  varchar(max)='',
			@THIRD_PARTY_PWD  varchar(max)='',
			@GL_ACCOUNT  varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)=''
			

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
		---- Get posting Data
				Select top 1 
					@Code = a.TransferCode,
					@tsp=ltrim(rtrim(a.CreateDate)),
					@txnid=ltrim(rtrim(a.TxnNo)),
					@destbank=ltrim(rtrim(a.DebtorAgent)),
					@amount=ltrim(rtrim(a.SettlementAmount)),
					@currency=ltrim(rtrim(a.SettlementCurrency)),
					@settlementdate=a.SettlementDate,
					@dbtrname=coalesce(ltrim(rtrim(a.DebtorName)),'Not Provided'),
					@dbtracct=ltrim(rtrim(a.DebtorAccount)),
					@cdtrname=coalesce(ltrim(rtrim(a.CreditorName)),'Not Provided'),
					@cdtracct=ltrim(rtrim(a.CreditorAccount)),
					@rmtinf=LTRIM(RTRIM(a.UnstructuredRemittance)),--- coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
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
			@THIRD_PARTY_LOGIN_CALLBACK = Case when a.ParamName = 'THIRD_PARTY_LOGIN_CALLBACK' then a.ParamValue else @THIRD_PARTY_LOGIN_CALLBACK end,
			@THIRD_PARTY_USER = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @THIRD_PARTY_USER end, 
			@THIRD_PARTY_PWD = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @THIRD_PARTY_PWD end ,
			@GL_ACCOUNT = Case when a.ParamName = 'GL_ACCOUNT' then a.ParamValue else @GL_ACCOUNT end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO','THIRD_PARTY_LOGIN_CALLBACK',
		'THIRD_PARTY_USER','THIRD_PARTY_PWD','GL_ACCOUNT');	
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
		IF (@THIRD_PARTY_LOGIN_CALLBACK='' or @THIRD_PARTY_LOGIN_CALLBACK is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_LOGIN_CALLBACK Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@THIRD_PARTY_USER='' or @THIRD_PARTY_USER is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_USER Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@THIRD_PARTY_PWD='' or @THIRD_PARTY_PWD is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter THIRD_PARTY_PWD Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@GL_ACCOUNT='' or @GL_ACCOUNT is null )
		BEGIN
			 Select 1 as RespStatus, 'Debit Account Parameter GL_ACCOUNT Not Maintained' as RespMessage;	
			 RETURN;
		END 

		set @PostJson='';  
		--set @PostJson='{
		--"externalId":"'+ltrim(rtrim(@txnid))+'",
		--"amount":'+ @amount+',
		--"currency":"'+@currency+'",
		--"beneficiaryAccountNumber":"'+ltrim(rtrim(@cdtracct))+'",
		--"sourceBankCode":"'+ @destbank+'",
		--"sourceBankName":"'+@destbank+'",
		--"sourceAccountNumber":"'+@dbtracct+'",
		--"sourceAccountHolderName":"'+@dbtrname+'",
		--"transferType": "NATIONAL", 
		--"transmissionDateTime":"'+@tsp+'",
		--"referenceNumber":"'+@ref_no+'",
		--"channelCode": "eKash",
		--"narrative":"'+@rmtinf+'",
		--"isRepetition": true
		--}';
		set @PostJson='{
		"ExternalId":"'+ltrim(rtrim(@txnid))+'",
		"Amount":'+ @amount+',
		"Currency":"'+@currency+'",
		"SourceBankCode":"'+ @destbank+'",
		"SourceBankName":"'+@destbank+'",
		"SourceAccountHolderName":"'+@dbtrname+'",
		"SourceAccountNumber":"'+@dbtracct+'",
		"BeneficiaryAccountNumber":"'+@cdtracct+'",
		"TransmissionDateTime":"'+@tsp+'",
		"ReferenceNumber":"'+@ref_no+'",
		"SenderMobileNumber":null,
		"CardNumber":null,
		"TransferType":0,
		"ChannelCode":4,
		"ChannelDetails":null,
		"Narrative":"eKash '+@rmtinf+'",
		"Fee":"0",
		"ExchangeFee":null,
		"IsRepetition":false
		}';
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		--Auth Info Req 
		set @LoginJson='';
		set @LoginJson=coalesce(@THIRD_PARTY_USER,'')+':'+coalesce(@THIRD_PARTY_PWD,'');
		IF (@LoginJson='' or @LoginJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post API Login Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		--Customer Info Req 
		set @CustInfodata='';
		--set @CustInfodata=@THIRD_PARTY_PYMT_CUST_INFO+'/'+ltrim(rtrim(@cdtracct))+'/AccountInformation'; 
		set @CustInfodata=@cdtracct;
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END  
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,
		@THIRD_PARTY_LOGIN_CALLBACK as Data2, @LoginJson as Data3,
		@THIRD_PARTY_PYMT_CUST_INFO as Data4, @CustInfodata as Data5,
		@THIRD_PARTY_PYMT_IN_CALLBACK as Data6, @PostJson  as Data7,@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
