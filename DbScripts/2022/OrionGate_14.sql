IF not EXISTS(select * from SysParams a where a.ParamName='ACCOUNT_CLOSE_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('ACCOUNT_CLOSE_URL','http://172.25.7.5:50200/api/v2/rndps/account_management/closing','RSWITCH ACCOUNT CLOSING URL')
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 17-June-2020
-- Description : Insert Procedure for Account ModificationRequest
-- ============================================= */
ALTER Procedure [dbo].[Sp_AccountModifyRequestAdd]
(
	@TxnId varchar(100),
	@AcctId varchar(100),
	@AcctName varchar(100)='',
	@Ccy varchar(100)='',
	@Email varchar(100)='',	
	@PhoneNo varchar(100)='',
	@ProxyId varchar(100)='',
	@othrinfo varchar(100)='',
	@OperationType int=1, 
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@TxnNo varchar(100)='',
			@RespStat int = 0,
			@acctcode int,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100),
			@OperationTypeName varchar(100),
			@PlcAndNm varchar(300),
			@TxtMsg varchar(300),
			@CreDtTm datetime,
			@FilePath varchar(max), 
			@RequestURL varchar(max),
			@Accountcloseurl varchar(max),
			@CertPath varchar(Max),
			@CertPwd varchar(max),
			@AccountId varchar(100),
			@LoginUser varchar(100),
			@LoginPass varchar(100),
			@AttachdDocNm varchar(100),
			@BankBIC varchar(20)='';
    BEGIN TRY
		set @Ccy='RWF';
		--Check if transaction Already Processed
		IF EXISTS (SELECT * FROM AccountModifyRequest a where a.MsgId=@TxnId)
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used' as RespMessage;	
			 RETURN;
		END 
		--Parameter validation
		IF (@OperationType=0 or @OperationType is null )
		BEGIN
			 Select 1 as RespStatus, 'Operation Type Not selected' as RespMessage;	
			 RETURN;
		END 
		IF (@OperationType Not in (1,2,3,4,5,6,7,8) )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Operation Type' as RespMessage;	
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing Id is Null' as RespMessage;	
			 RETURN;
		END 
		IF (@AcctId='' or @AcctId is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Account No is Null' as RespMessage;	
			 RETURN;
		END 
		IF (@OperationType in (1,2,3,4,5,6) )
		BEGIN
			IF (@AcctName='' or @AcctName is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Account Name is Null' as RespMessage;	
				 RETURN;
			END 
			IF (@Ccy='' or @Ccy is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Account Currency is Null' as RespMessage;	
				 RETURN;
			END 
			IF (@Email='' or @Email is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Email is Null' as RespMessage;	
				 RETURN;
			END 
			IF (@PhoneNo='' or @PhoneNo is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Phone  No is Null' as RespMessage;	
				 RETURN;
			END
			IF (@othrinfo='' or @othrinfo is null )
			BEGIN
				 Select 1 as RespStatus, 'Reason for Modification is Null' as RespMessage;	
				 RETURN;
			END  
			--Check Whether Account was maintained through our gateway
			Select top 1 
				@AccountId=@AcctId,
				@LoginUser=a.idno,
				@LoginPass=cast(a.acctcode as varchar(100)),
				@AttachdDocNm=cast(a.acctcode as varchar(100)),
				@acctcode=a.acctcode
			from AccountOpeningRequest a
			where  a.AcctId=@AcctId and a.RStatId=100;

			if(@AccountId='' or @AccountId is null)--Check History
			Begin
				Select top 1 
					@AccountId=@AcctId,
					@LoginUser=a.idno,
					@LoginPass=cast(a.acctcode as varchar(100)),
					@AttachdDocNm=cast(a.acctcode as varchar(100)),
					@acctcode=a.acctcode
				from AccountOpeningRequestHist a
				where  a.AcctId=@AcctId and a.RStatId=100;
			End
			If(@AccountId is null or @AccountId='')
			Begin
				Select 2 as RespStatus, 'Customer '+ @AcctId+' Data not Found Under Maintained Accounts'  as RespMessage;
				RETURN;
			End	
		END
		IF (@OperationType in (7,8) )
		BEGIN
			IF (@ProxyId='' or @ProxyId is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Proxy Id/Alias Name is Null' as RespMessage;	
				 RETURN;
			END 			
		END
		 
		IF (@Ccy='' or @Ccy is null )
		BEGIN
				set @Ccy='RWF';
		END 
		IF (@Ccy<>'RWF')
		BEGIN
				Select 1 as RespStatus, 'Invaldi Currency '+ @Ccy+' is Null' as RespMessage;	
				RETURN;
		END 
		 
		Select	
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end,
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@FilePath = Case when a.ParamName = 'FILE_PATH' then a.ParamValue else @FilePath end,
			@RequestURL = Case when a.ParamName = 'ACCOUNT_MOD_URL' then a.ParamValue else @RequestURL end,
			@Accountcloseurl=Case when a.ParamName = 'ACCOUNT_CLOSE_URL' then a.ParamValue else @Accountcloseurl end,
			@CertPath = Case when a.ParamName = 'CERT_PATH' then a.ParamValue else @CertPath end,
			@CertPwd = Case when a.ParamName = 'CERT_PWD' then a.ParamValue else @CertPwd end,
			@BankBIC = Case when a.ParamName = 'BANK_SWIFT' then a.ParamValue else @BankBIC end 
		FROM SysParams a 
		WHERE a.ParamName In('FILE_PATH','ACCOUNT_MOD_URL','CERT_PATH','CERT_PWD','BANK_SWIFT','BANK_CODE','BANK_NAME','ACCOUNT_CLOSE_URL');
		 
		If(@BankCode is null or @BankCode='')
		Begin
			set @BankCode='000';
		End
		If(@BankName is null or @BankName='')
		Begin
			set @BankName='No Bank Name';
		End
		If(@OperationType=1)-- insert new account
			Begin
				set @PlcAndNm='INSE|account';
				set @TxtMsg=@BankCode+'|'+@AcctId; --'bank code|account number|currency code';
			End	 
		Else if(@OperationType=2)-- delete old account
			Begin
				set @PlcAndNm='DELT|account';
				set @TxtMsg=@BankCode+'|'+@AcctId; --'bank code|account number|currency code';
			End
		Else if(@OperationType=3)-- insert new phone (or any other alias data)
			Begin
				set @PlcAndNm='INSE|MSISDN';
				set @TxtMsg=@PhoneNo; --'bank code|account number|currency code';
			End
		Else if(@OperationType=4)-- delete existing phone alias (or any other alias data)
			Begin
				set @PlcAndNm='DELT|MSISDN';
				set @TxtMsg=@PhoneNo; --'bank code|account number|currency code';
			End
		Else if(@OperationType=5)-- Suspend Account 
			Begin
				set @PlcAndNm='DELT';
				set @TxtMsg=''; 
			End
		Else if(@OperationType=6)-- Reactivate Suspended Account
			Begin
				set @PlcAndNm='INSE';
				set @TxtMsg='';
			End
		Else if(@OperationType=7)-- update existing Proxy_id
			Begin
				set @PlcAndNm='INSE|'+coalesce(@ProxyId,'');
				set @TxtMsg=coalesce(@ProxyId,@AcctId);  
			End
		Else if(@OperationType=8)-- Add Proxy_id to an existing account_id
			Begin
				set @PlcAndNm='INSE|'+coalesce(@ProxyId,'');
				set @TxtMsg=coalesce(@ProxyId,@AcctId);  
			End	
		If(@OperationType=5)
		Begin
			If(@Accountcloseurl is null or @Accountcloseurl='')
			Begin 
				Select 2 as RespStatus, 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_CLOSE_URL] Not Maintained'  as RespMessage;
				RETURN;
			End
			set @RequestURL=@Accountcloseurl;
		End
		Else
		Begin
			If(@RequestURL is null or @RequestURL='')
			Begin 
				Select 2 as RespStatus, 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_MOD_URL] Not Maintained'  as RespMessage;
				RETURN;
			End 
		End

		If(@FilePath is null or @FilePath='')
		Begin
			Select 2 as RespStatus, 'File Destination Path [FILE_PATH] Parameter Not Maintained'  as RespMessage;
			RETURN;
		End
		If(@CertPath is null or @CertPath='')
		Begin
			Select 2 as RespStatus, 'Certificate File Path [CERT_PATH] Parameter Not Maintained'  as RespMessage;
			RETURN;
		End
		If(@CertPwd is null or @CertPwd='')
		Begin
			Select 2 as RespStatus, 'Certificate Password [CERT_PWD] Parameter Not Maintained'  as RespMessage;
			RETURN;
		End
		If(@BankBIC is null or @BankBIC='')
		Begin
			Select 2 as RespStatus, 'Bank Swift Code  Not Maintained'  as RespMessage;
			RETURN;
		End

		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;		 
		
		--Insert Record				   
		INSERT INTO dbo.AccountModifyRequest(TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType)
		VALUES(@TxnNo,@TxnId,getdate(),@AcctId,coalesce(@AcctName,''),coalesce(@Email,''),coalesce(@PhoneNo,''),@Ccy,coalesce(@BankCode,''),
		coalesce(@BankName,''),coalesce(@PlcAndNm,''),coalesce(@TxtMsg,''),coalesce(@ProxyId,''),@othrinfo,@OperationType)
		
		--Select Data to return		 
		SELECT top 1 @RespStat as RespStatus, @RespMsg as RespMessage,a.TxnNo,a.TxnNo as MsgId,CreDtTm,AcctId,a.AcctName,a.AcctEmail,a.AcctPhoneNo,a.Ccy,a.BkCode,a.BkName,@BankBIC as BIC,
		a.PlcAndNm as  XtnsnPlcAndNm,a.TxtMsg as XtnsnTxt,@LoginUser as loginusr,@LoginPass as loginpwd,
		@AttachdDocNm as AttchdDocNm,@FilePath  as destPath,@FilePath+'\'+@TxnNo+'.XML' as destFile,@RequestURL as RequestURL,
		@CertPath as CertPath,@CertPwd as CertPwd,
		a.PlcAndNm as XtnsnPlcAndNmINSE,a.othrinfo as XtnsnTxtINSE,
		(case a.OperationType when 8 then 'DELT|'+coalesce(a.ProxyId,'') Else 'DELT|' End)  as XtnsnPlcAndNmDEL,
		coalesce(a.othrinfo,a.ProxyId)  as XtnsnTxtDEL,
		a.ProxyId,a.OperationType,a.othrinfo,@acctcode as acctcode,
		(case a.OperationType when 5 then 'DELT' when 6 then 'INSE' when 2 then 'DELT'  when 3 then 'INSE' Else 'UPDT' End) as ModScpIndctnheader, 
		(case a.OperationType when 5 then 'INSE' when 6 then 'INSE' when 2 then 'INSE' when 3 then 'INSE' Else 'UPDT' End) as ModScpIndctnbody 
		FROM AccountModifyRequest a 
		where a.TxnNo=@TxnNo;
		RETURN;  

	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @CreatedBy;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' as RespMessage;	
	END CATCH
END
GO
IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_PYMT_IN_CALLBACK')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_PYMT_IN_CALLBACK','http://192.168.1.194/OrionGate/InwardCr.aspx','THIRD_PARTY_PYMT_IN_CALLBACK')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='http://192.168.1.194/OrionGate/InwardCr.aspx' WHERE ParamName='THIRD_PARTY_PYMT_IN_CALLBACK'
END
GO

IF not EXISTS(select * from SysParams a where a.ParamName='THIRD_PARTY_PYMT_CUST_INFO')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr)
	VALUES('THIRD_PARTY_PYMT_CUST_INFO','http://192.168.1.194/OrionGate/AcVal.aspx','THIRD_PARTY_PYMT_CUST_INFO')
END
ELSE
BEGIN
	UPDATE SysParams SET ParamValue='http://192.168.1.194/OrionGate/AcVal.aspx' WHERE ParamName='THIRD_PARTY_PYMT_CUST_INFO'
END
GO ---sp_CopeduUpdatePostingReversalData---sp_CopeduPostingReversalData---sp_CopeduTransfersRetryPost---sp_CopeduPostingData
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_CopeduPostingData')
BEGIN
	DROP PROCEDURE dbo.sp_CopeduPostingData
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 07-Sept-2022
-- Description : Get Copedu Posting Data
-- ============================================= */ 
Create PROCEDURE dbo.sp_CopeduPostingData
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
					@rmtinf=coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
					@ref_no=a.TransactionId,
					@user_id='Copedu',
					@src_id='Copedu' 
			From Transfers a
			Where a.MessageId = @MessageId;
			set @PostJson='';
			set @PostJson='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","destbank":"'+ @destbank +'","amount":'+ @amount +',"currency":"'+ @currency +'","settlementdate":"'+ replace(@settlementdate,'-','') +'","dbtrname":"'+ @dbtrname +'","dbtracct":"'+ @dbtracct +'", "cdtrname":"'+ @cdtrname +'","cdtracct":"'+ @cdtracct +'","rmtinf":"'+ @rmtinf +'"},
			"hdata": {"ref_no":"'+ @ref_no +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';
		---- Get posting settings
		Select	
			@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data2 end,
			@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data4 end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO');			 
		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","accno":"'+ @cdtracct +'"},
			"hdata": {"ref_no":"'+ @ref_no +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';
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
Go
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_CopeduPostingRetryData')
BEGIN
	DROP PROCEDURE dbo.sp_CopeduPostingRetryData
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 15-July-2020
-- Description : Get Copedu Posting Retry Data
-- ============================================= */ 
Create PROCEDURE dbo.sp_CopeduPostingRetryData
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
			@user_id varchar(100)='Copedu',
			@src_id varchar(100)='Copedu',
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
			@user_id='Copedu',
			@src_id='Copedu',
			@ref_no=b.TransactionId
		From TransfersRetry a,Transfers b
		Where a.MessageId = @MessageId and a.MessageId=b.MessageId
		and a.RetryStatus=0;
		
		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","accno":"'+ @cdtracct +'"},
			"hdata": {"ref_no":"'+ @ref_no +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';
		 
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

