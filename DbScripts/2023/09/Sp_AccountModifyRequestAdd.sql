 
 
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
	@AppCode int=0,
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
		SET @TxnId=LTRIM(RTRIM(@TxnId));
		IF (LEN(@TxnId)>28)
		BEGIN
			 Select 1 as RespStatus, 'Txn Id '+@TxnId +' Length is greater than 28' as RespMessage;	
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
			--IF (@Email='' or @Email is null )
			--BEGIN
			--	 Select 1 as RespStatus, 'Customer Email is Null' as RespMessage;	
			--	 RETURN;
			--END 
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
			--If(@AccountId is null or @AccountId='')
			--Begin
			--	Select 2 as RespStatus, 'Customer '+ @AcctId+' Data not Found Under Maintained Accounts'  as RespMessage;
			--	RETURN;
			--End	
		END
		---Proxy validation		
		IF (@OperationType in (7,8) )
		BEGIN
			IF (@ProxyId='' or @ProxyId is null )
			BEGIN
				 Select 1 as RespStatus, 'Customer Proxy Id/Alias Name is Null' as RespMessage;	
				 RETURN;
			END
			 
			IF(LEN(@ProxyId)<>11)
			BEGIN
				Select 1 as RespStatus, 'Proxy Id '+@ProxyId+' Required Length is 11 Characters' as RespMessage;	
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
		Else if(@OperationType=7)-- Add proxy existing Proxy_id
			Begin
				set @PlcAndNm='INSE|nickname';--+coalesce(@ProxyId,'');
				set @TxtMsg=coalesce(@ProxyId,@AcctId);  
			End
		Else if(@OperationType=8)-- Update Proxy_id to an existing account_id
			Begin
				set @PlcAndNm='INSE|nickname';--'INSE|'+coalesce(@ProxyId,'');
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
		INSERT INTO dbo.AccountModifyRequest(TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,ClientAppCode)
		VALUES(@TxnNo,@TxnId,getdate(),@AcctId,coalesce(@AcctName,''),coalesce(@Email,''),coalesce(@PhoneNo,''),@Ccy,coalesce(@BankCode,''),
		coalesce(@BankName,''),coalesce(@PlcAndNm,''),coalesce(@TxtMsg,''),coalesce(@ProxyId,''),@othrinfo,@OperationType,@AppCode)
		
		--Select Data to return		--XtnsnPlcAndNmINSE 
		SELECT top 1 @RespStat as RespStatus, @RespMsg as RespMessage,a.TxnNo,a.MsgId as MsgId,CreDtTm,AcctId,a.AcctName,a.AcctEmail,a.AcctPhoneNo,a.Ccy,a.BkCode,a.BkName,@BankBIC as BIC,
		a.PlcAndNm as  XtnsnPlcAndNm,a.TxtMsg as XtnsnTxt,@LoginUser as loginusr,@LoginPass as loginpwd,
		@AttachdDocNm as AttchdDocNm,@FilePath  as destPath,@FilePath+'\'+@TxnNo+'.XML' as destFile,@RequestURL as RequestURL,
		@CertPath as CertPath,@CertPwd as CertPwd,
		a.PlcAndNm as XtnsnPlcAndNmINSE,a.othrinfo as XtnsnTxtINSE,
		(case a.OperationType when 8 then 'DELT|'+coalesce(a.ProxyId,'') Else 'DELT|' End)  as XtnsnPlcAndNmDEL,
		coalesce(a.othrinfo,a.ProxyId)  as XtnsnTxtDEL,
		a.ProxyId,a.OperationType,a.ProxyId as othrinfo,@acctcode as acctcode,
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

