
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 15-July-2020
-- Description : Get MTN Posting Data
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_MTNPostingData]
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
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='',
			@CheckTxnId varchar(100)='6770301160';

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12)
			select top 1 @CheckTxnId=a.TxId from AccountTransfersRequest a where a.RStatId=100 order by a.id asc
			if(@CheckTxnId=null or @CheckTxnId='')
			Begin
				set @CheckTxnId='6770301160';
			End
		---- Get posting Data
				Select top 1 
					@Code = a.TransferCode,
					@tsp=a.CreateDate,
					@txnid=a.TransactionId,-- a.TxnNo,
					@destbank=a.DebtorAgent,
					@amount=a.SettlementAmount,
					@currency=a.SettlementCurrency,
					@settlementdate=a.SettlementDate,
					@dbtrname=coalesce(a.DebtorName,'Not Provided'),
					@dbtracct=a.DebtorAccount,
					@cdtrname=coalesce(a.CreditorName,'Not Provided'),
					@cdtracct=dbo.fn_FormatPhone(a.CreditorAccount),
					@rmtinf=coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
					@ref_no=a.TxnNo,
					@user_id='MTN',
					@src_id='MTN' 
			From Transfers a
			Where a.MessageId = @MessageId
set @PostJson='{"tsp":"'+ @timestamp +'",
"content":{"txnid":"'+ @txnid +'","destbank":"'+ @destbank +'","amount":'+ @amount +',"currency":"'+ @currency +'","settlementdate":"'+ replace(@settlementdate,'-','') +'","dbtrname":"'+ @dbtrname +'","dbtracct":"'+ @dbtracct +'", "cdtrname":"'+ @cdtrname +'","cdtracct":"'+ @cdtracct +'","rmtinf":"'+ @rmtinf +'"},
"hdata": {"ref_no":"'+ @ref_no +'","user_id": "uat_user","src_id": "'+ @destbank +'"}}';
		---- Get posting settings
		Select	@Data1 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data1 end,
		@Data2 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data2 end,
		@Data3 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data3 end,
		@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data4 end,
		@Data5 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data5 end,
		@Data7 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CHECK_STAT' then a.ParamValue else @Data7 end
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX','THIRD_PARTY_PYMT_CHECK_STAT');			 
		--Customer Info Req
		set @CustInfodata='<?xml version="1.0" encoding="UTF-8"?>
		<ns2:gettransactionstatusrequest xmlns:ns2="http://www.ericsson.com/em/emm/financial/v1_2">
		<financialtransactionid>"'+@CheckTxnId+'"</financialtransactionid>
		</ns2:gettransactionstatusrequest>';
		--validation
		IF (@Data1='' or @Data1 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_USER Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data3='' or @Data3 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PWD Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_CERTPATHPFX Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data5='' or @Data5 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_CERTPWDPFX Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@Data7='' or @Data6 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CHECK_STAT URL Not Maintained' as RespMessage;	
			 RETURN;
		END 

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
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,@PostJson as Data6,@Data7 as Data7,@CustInfodata as Data8, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO


