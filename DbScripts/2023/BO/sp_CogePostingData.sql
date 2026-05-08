
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get Coge Posting Data
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_CogePostingData]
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
			@CustInfodata varchar(max)='' 

    BEGIN TRY
			 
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
					@rmtinf=LTRIM(RTRIM(a.UnstructuredRemittance))+ ' - TxnId '+ Coalesce(a.EndToEndId,''),--- coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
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

		Select	
			@Data4 =a.PYMT_IN_CALLBACK,
			@Data2 = a.PYMT_CUSTINFO_CALLBACK,
			@Data6 = a.AUTH_TOKEN_CALLBACK,
			@Data8 =a.CBS_USER, 
			@Data9 =a.CBS_PWD,
			@Data10 = a.PYMT_IN_GL 
		FROM ClientApps a  
		WHere a.ClientCode=10;
		
		--validation
		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter PYMT_CUSTINFO_CALLBACK Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data6='' or @Data6 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter AUTH_TOKEN_CALLBACK Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data8='' or @Data8 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter CBS_USER Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data9='' or @Data9 is null )
		BEGIN
			 Select 1 as RespStatus, 'API Parameter CBS_PWD Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data10='' or @Data10 is null )
		BEGIN
			 Select 1 as RespStatus, 'Debit Account Parameter PYMT_IN_GL Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@cdtracct='' or @cdtracct is null )
		BEGIN
			 Select 1 as RespStatus, 'Credited Account is Null' as RespMessage;	
			 RETURN;
		END 
		set @PostJson=''; 
		set @PostJson='{"debit_account":"'+ltrim(rtrim(@Data10))+'", "credit_account":"'+ltrim(rtrim(@cdtracct))+'",
		"total_amount":'+ @amount+', "reference_number":"'+ltrim(rtrim(@txnid))+'", "description":"'+@rmtinf+'"}';		
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Upload Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata=@Data2+''+@cdtracct;
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Validation Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		
		set @LoginJson='';
		set @LoginJson='{"username":"'+LTRIM(RTRIM(@Data8))+'","password":"'+LTRIM(RTRIM(@Data9))+'"}';
		IF (@LoginJson='' or @LoginJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post API Login Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,
		@Data1 as Data1,
		@Data2 as Data2,
		@CustInfodata as Data3,
		@Data4 as Data4,
		@PostJson as Data5, 
		@Data6 as Data6,
		@LoginJson as Data7,'' as Data8,'' as Data9,@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
