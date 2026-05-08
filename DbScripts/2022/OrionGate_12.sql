DROP TABLE AccountModifyRequest;
GO
DROP TABLE AccountModifyRequestHist;
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountModifyRequest')
BEGIN
 
	CREATE TABLE dbo.AccountModifyRequest
	(
		Id int IDENTITY(1,1) NOT NULL,
		TxnNo varchar(50) NOT NULL PRIMARY KEY ,
		MsgId varchar(100) NOT NULL UNIQUE,
		CreDtTm datetime DEFAULT (getdate()),
		AcctId varchar(50) NOT NULL,
		AcctName varchar(100) DEFAULT(''),
		AcctEmail varchar(100) DEFAULT(''),
		AcctPhoneNo varchar(50) DEFAULT(''),
		Ccy varchar(5)  DEFAULT('RWF'),
		BkCode varchar(50) DEFAULT(''),
		BkName varchar(100) DEFAULT(''),
		PlcAndNm varchar(300) DEFAULT(''),
		TxtMsg varchar(300) DEFAULT(''),
		ProxyId varchar(100) DEFAULT(''),
		othrinfo varchar(200) DEFAULT(''),
		OperationType int DEFAULT(1),
		RMsgId varchar(50) DEFAULT(''),
		RStatId int DEFAULT(''),
		RStatDesc varchar(max) DEFAULT(''),
		ReqMsg xml DEFAULT(''),
		RespMsg xml DEFAULT('')	
	)

END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountModifyRequestHist')
BEGIN
 
	CREATE TABLE dbo.AccountModifyRequestHist
	(
		Id int  default(0),
		TxnNo varchar(50) DEFAULT(''),
		MsgId varchar(100) DEFAULT(''),
		CreDtTm datetime DEFAULT (getdate()),
		AcctId varchar(50) DEFAULT(''),
		AcctName varchar(100) DEFAULT(''),
		AcctEmail varchar(100) DEFAULT(''),
		AcctPhoneNo varchar(50) DEFAULT(''),
		Ccy varchar(5)  DEFAULT('RWF'),
		BkCode varchar(50) DEFAULT(''),
		BkName varchar(100) DEFAULT(''),
		PlcAndNm varchar(300) DEFAULT(''),
		TxtMsg varchar(300) DEFAULT(''),
		ProxyId varchar(100) DEFAULT(''),
		othrinfo varchar(200) DEFAULT(''),
		OperationType int DEFAULT(1),
		RMsgId varchar(50) DEFAULT(''),
		RStatId int DEFAULT(''),
		RStatDesc varchar(max) DEFAULT(''),
		ReqMsg xml DEFAULT(''),
		RespMsg xml DEFAULT('')	
	)

END
GO
DROP TABLE AccountOpeningRequest;
GO
DROP TABLE AccountOpeningRequestHist;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountOpeningRequest')
BEGIN
 CREATE TABLE dbo.AccountOpeningRequest
(
	Id int IDENTITY(1,1) NOT NULL,
	TxnNo varchar(50) NOT NULL PRIMARY KEY,
	acctcode int NOT NULL UNIQUE,
	TxnId varchar(50) NOT NULL UNIQUE,
	msgId varchar(100) NOT NULL UNIQUE,
	CreDtTm datetime NOT NULL Default(getdate()),
	acctId varchar(100) default(''),
	acctnm varchar(100) default(''),
	ccy varchar(100) default('RWF'),
	bkId varchar(100) default(''),
	bkNm varchar(100) default(''),
	dob date default(getdate()),
	cityofbirth varchar(50) default('KGL'),
	ctryofbirth varchar(50) default('RW'),
	ctryofopr varchar(100) default('RW'),
	idno varchar(100) default(''),
	phoneno varchar(100) default(''),
	emailadr varchar(200) default(''),
	othrinfo varchar(300) default(''),
	ProxyId varchar(100) default(''),
	PlcAndNm varchar(70) default(''),
	RMsgId varchar(50) default(''),
	RStatId varchar(5) default(''),
	RStatDesc varchar(max) default(''),
	ReqMsg xml default(''),
	RespMsg xml default('')
)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AccountOpeningRequestHist')
BEGIN
 CREATE TABLE dbo.AccountOpeningRequestHist
(
	Id int default(0),
	TxnNo varchar(50) default(''),
	acctcode int default(0),
	TxnId varchar(50) default(''),
	msgId varchar(100) default(''),
	CreDtTm datetime NOT NULL Default(getdate()),
	acctId varchar(100) default(''),
	acctnm varchar(100) default(''),
	ccy varchar(100) default('RWF'),
	bkId varchar(100) default(''),
	bkNm varchar(100) default(''),
	dob date default(getdate()),
	cityofbirth varchar(50) default('KGL'),
	ctryofbirth varchar(50) default('RW'),
	ctryofopr varchar(100) default('RW'),
	idno varchar(100) default(''),
	phoneno varchar(100) default(''),
	emailadr varchar(200) default(''),
	othrinfo varchar(300) default(''),
	ProxyId varchar(100) default(''),
	PlcAndNm varchar(70) default(''),
	RMsgId varchar(50) default(''),
	RStatId varchar(5) default(''),
	RStatDesc varchar(max) default(''),
	ReqMsg xml default(''),
	RespMsg xml default('')
)
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 19-March-2020
-- Description : Account Opening Request add
-- ============================================= */
ALTER Procedure [dbo].[SP_AccountOpenRequestAdd]
(
	@txnid varchar(100),
	@acctid varchar(100),
	@acctnm varchar(100),
	@ccy varchar(5),	
	@dob datetime,
	@cityofbirth varchar(5),
	@ctryofbirth  varchar(5),
	@ctryofopr varchar(5),
	@idno varchar(100),
	@phoneno varchar(100),
	@emailadr varchar(100),
	@othrinfo varchar(100),
	@ProxyId  varchar(100), 
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare
			@TxnNo varchar(100)='',
			@Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',			 
			@CreDtTm datetime,
			@OrgRegnDt date,
			@FilePath varchar(max), 
			@BkNm varchar(100),
			@BkId varchar(100), 
			@BankBIC varchar(100), 
			@RequestURL varchar(max),
			@CertPath varchar(Max),
			@CertPwd varchar(max);
    BEGIN TRY
		set @RequestURL='';
		set @CertPath='';
		set @CertPwd='';
		set @FilePath='';	
		set @BkNm='';
		set @BkId=''; 
		Select	@FilePath = Case when a.ParamName = 'FILE_PATH' then a.ParamValue else @FilePath end,
			@RequestURL = Case when a.ParamName = 'ACCOUNT_REQ_URL' then a.ParamValue else @RequestURL end,
			@CertPath = Case when a.ParamName = 'CERT_PATH' then a.ParamValue else @CertPath end,
			@CertPwd = Case when a.ParamName = 'CERT_PWD' then a.ParamValue else @CertPwd end,
			@BankBIC = Case when a.ParamName = 'BANK_SWIFT' then a.ParamValue else @BankBIC end,
			@BkNm = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BkNm end,
			@BkId = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BkId end,
			@OrgRegnDt = Case when a.ParamName = 'BK_REG_DATE' then a.ParamValue else @OrgRegnDt end 
		FROM SysParams a 
		WHERE a.ParamName In('FILE_PATH','ACCOUNT_REQ_URL','CERT_PATH','CERT_PWD','BANK_SWIFT','BANK_NAME','BANK_CODE',
		'BK_REG_DATE'); 
		   
		set @dob=cast(@dob as date);
		set @OrgRegnDt=cast(coalesce(@OrgRegnDt,getdate()) as date);
		--Check if transaction Already Processed
		IF EXISTS (SELECT * FROM AccountOpeningRequest a where a.TxnId=@TxnId)
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used/Must be Unique' as RespMessage;	
			 RETURN;
		END 
		--Check if Account Already Processed
		IF EXISTS (SELECT * FROM AccountOpeningRequest a where a.AcctId=@AcctId and a.RStatId=100)
		BEGIN
			 Select 1 as RespStatus, 'Account Id' + @AcctId + ' Already Registered' as RespMessage;	
			 RETURN;
		END 
		--Parameters Validation
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing/Must be Unique' as RespMessage;	
			 RETURN;
		END 
		IF (@AcctId='' or @AcctId is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Account No is Missing' as RespMessage;	
			 RETURN;
		END 
		IF (@AcctNm='' or @AcctNm is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Account Name is Missing' as RespMessage;	
			 RETURN;
		END
		IF (@Ccy='' or @Ccy is null )
		BEGIN
			 Select 1 as RespStatus, 'Currency is Missing' as RespMessage;	
			 RETURN;
		END 
		IF (@BkId='' or @BkId is null )
		BEGIN
			 Select 1 as RespStatus, 'Bank/Organization Code/Id is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@BkNm='' or @BkNm is null )
		BEGIN
			 Select 1 as RespStatus, 'Bank/Organization Name is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@ctryofopr='' or @ctryofopr is null )
		BEGIN
			 Select 1 as RespStatus, 'Country of Operation is Missing' as RespMessage;	
			 RETURN;
		END 
		
		IF (@cityofbirth='' or @cityofbirth is null )
		BEGIN
			 Select 1 as RespStatus, 'City of Birth is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@ctryofbirth='' or @ctryofbirth is null )
		BEGIN
			 Select 1 as RespStatus, 'Country of Birth is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@idno='' or @idno is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator National Id/Passport No is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@othrinfo='' or @othrinfo is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator Other/Extra Info. is Missing' as RespMessage;	
			 RETURN;
		END
		IF (@ProxyId='' or @ProxyId is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator Proxy Id/Alias Name is Missing' as RespMessage;	
			 RETURN;
		END 
		IF (@phoneno='' or @phoneno is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator Phone No is Missing' as RespMessage;	
			 RETURN;
		END    
		IF (@emailadr='' or @emailadr is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator Email is Missing' as RespMessage;	
			 RETURN;
		END   
		 
		IF (@ProxyId='' or @ProxyId is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Proxy/Alias Name Not Provided' as RespMessage;	
			 RETURN;
		END 

		IF (ISDATE(@dob)=0)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Account Operator Birth Date '+ cast( @dob as varchar(100))+' ' as RespMessage;	
			 RETURN;
		END  
		If(@RequestURL is null or @RequestURL='')
		Begin 
			Select 2 as RespStatus, 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_REQ_URL] Not Maintained'  as RespMessage;
			RETURN;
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
			Select 2 as RespStatus, 'Bank Swift Code [BANK_SWIFT] Parameter  Not Maintained'  as RespMessage;
			RETURN;
		End
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;	
		--
		---- Generate code
		Set @Code = (NEXT VALUE FOR dbo.sq_AccountCode);
		 
		INSERT INTO dbo.AccountOpeningRequest(TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth ,ctryofopr,idno,phoneno,emailadr,ProxyId,PlcAndNm,othrinfo,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg) 
		VALUES (@TxnNo,@Code,@TxnId,@TxnId,getdate(),@acctid,@acctnm,@Ccy,@BkId,@BkNm,@dob,coalesce(@cityofbirth,'KGL'),coalesce(@ctryofbirth,'RW'),coalesce(@ctryofopr,'RW'),@idno,@phoneno,@emailadr,coalesce(@ProxyId,@acctnm),'INSE|'+coalesce(@ProxyId,@acctnm),@othrinfo,'','','','',''); 
		 
		SELECT top 1 TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth ,ctryofopr,idno,phoneno,emailadr,othrinfo,
		a.ProxyId, (case when len(a.ProxyId)>0 then 'INSE|'+coalesce(LTRIM(RTRIM(a.ProxyId)),'') else '' End) as PlcAndNm,cast(@OrgRegnDt as date) as OrgRegnDt,
		'ENAB' as acctStat,'BIZZ' as AdrTp,
		@FilePath  as destPath,	@FilePath+'\'+@TxnNo+'.XML' as destFile,@RequestURL as RequestURL,@CertPath as CertPath,@CertPwd as CertPwd,@BankBIC as BankBIC,
		@RespStat as RespStatus, @RespMsg as RespMessage
		FROM AccountOpeningRequest a 
		where a.TxnNo=@TxnNo;
		RETURN;
		--SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @CreatedBy;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' as RespMessage;	
	END CATCH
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
			@CertPath = Case when a.ParamName = 'CERT_PATH' then a.ParamValue else @CertPath end,
			@CertPwd = Case when a.ParamName = 'CERT_PWD' then a.ParamValue else @CertPwd end,
			@BankBIC = Case when a.ParamName = 'BANK_SWIFT' then a.ParamValue else @BankBIC end 
		FROM SysParams a 
		WHERE a.ParamName In('FILE_PATH','ACCOUNT_MOD_URL','CERT_PATH','CERT_PWD','BANK_SWIFT','BANK_CODE','BANK_NAME');
		 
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
		If(@RequestURL is null or @RequestURL='')
		Begin 
			Select 2 as RespStatus, 'Rswitch Account Opening Request Endpoint Parameter [ACCOUNT_MOD_URL] Not Maintained'  as RespMessage;
			RETURN;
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
		SELECT top 1 @RespStat as RespStatus, @RespMsg as RespMessage,a.TxnNo,a.TxnNo as MsgId,CreDtTm,AcctId,a.AcctName,a.AcctEmail,a.AcctPhoneNo,a.Ccy,a.BkCode,a.BkName,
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

  