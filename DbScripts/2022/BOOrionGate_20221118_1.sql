IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountMngtParams')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountMngtParams
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-22
-- Description : Get Account Management Params
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountMngtParams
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
			@BO_ACC_OPEN_URL varchar(1000)='',
			@BO_ACC_MODIFY_URL varchar(1000)='',
			@BO_ACC_LOOKUP_URL VARCHAR(1000)='';

    BEGIN TRY
		 Select	
			@BO_ID = Case when a.ParamName='BO_ID' then a.ParamValue else @BO_ID end,
			@BO_KEY = Case when a.ParamName ='BO_KEY' then a.ParamValue else @BO_KEY end,
			@BO_TOKEN_URL = Case when a.ParamName='BO_TOKEN_URL' then a.ParamValue else @BO_TOKEN_URL end,
			@BO_ACC_LOOKUP_URL= Case when a.ParamName='BO_ACC_LOOKUP_URL' then a.ParamValue else @BO_ACC_LOOKUP_URL end,
			@BO_ACC_OPEN_URL = Case when a.ParamName='BO_ACC_OPEN_URL' then a.ParamValue else @BO_ACC_OPEN_URL end,
			@BO_ACC_MODIFY_URL = Case when a.ParamName='BO_ACC_MODIFY_URL' then a.ParamValue else @BO_ACC_MODIFY_URL end 
		FROM SysParams a 
		WHERE a.ParamName In('BO_ID','BO_KEY','BO_TOKEN_URL','BO_ACC_LOOKUP_URL','BO_ACC_OPEN_URL','BO_ACC_MODIFY_URL');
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
		--IF (@BO_ACC_OPEN_URL='' or @BO_ACC_OPEN_URL is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'BackOffice Open Account EndPoint [BO_ACC_OPEN_URL] Not Maintained' as RespMessage;	
		--	 RETURN;
		--END 
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;
		
		
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 set @TxnNo=NEWID();
		END 
		Select @TxnNo as Data1,
		@BO_ID as Data2,
		@BO_KEY as Data3,
		@BO_TOKEN_URL as Data4,
		@BO_ACC_LOOKUP_URL  as Data5,
		@BO_ACC_OPEN_URL as Data6,
		@BO_ACC_MODIFY_URL as Data7,
		@RespStat as RespStatus, 
		@RespMsg as RespMessage 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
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
	@idno varchar(100),
	@phoneno varchar(100),
	@dob datetime=null,
	@cityofbirth varchar(5)='',
	@ctryofbirth  varchar(5)='',
	@ctryofopr varchar(5)='',	
	@emailadr varchar(100)='',
	@othrinfo varchar(100)='',
	@ProxyId  varchar(100)='', 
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
		set @cityofbirth=coalesce(@cityofbirth,'');
		set @ctryofbirth=coalesce(@ctryofbirth,'');
		set @ctryofopr=coalesce(@ctryofopr,'');	
		set @emailadr=coalesce(@emailadr,'');
		set @othrinfo=coalesce(@othrinfo,'');
		set @ProxyId=coalesce(@ProxyId,'');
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
		IF (@idno='' or @idno is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator National Id/Passport No is Missing' as RespMessage;	
			 RETURN;
		END  
		IF (@phoneno='' or @phoneno is null )
		BEGIN
			 Select 1 as RespStatus, 'Account Operator Phone No is Missing' as RespMessage;	
			 RETURN;
		END    
		--IF (@ctryofopr='' or @ctryofopr is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Country of Operation is Missing' as RespMessage;	
		--	 RETURN;
		--END 
		
		--IF (@cityofbirth='' or @cityofbirth is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'City of Birth is Missing' as RespMessage;	
		--	 RETURN;
		--END  
		--IF (@ctryofbirth='' or @ctryofbirth is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Country of Birth is Missing' as RespMessage;	
		--	 RETURN;
		--END  
		
		--IF (@othrinfo='' or @othrinfo is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Account Operator Other/Extra Info. is Missing' as RespMessage;	
		--	 RETURN;
		--END
		--IF (@ProxyId='' or @ProxyId is null )
		--BEGIN
		--	set @ProxyId='nickname';
		--	 --Select 1 as RespStatus, 'Account Operator Proxy Id/Alias Name is Missing' as RespMessage;	
		--	 --RETURN;
		--END 
		
		--IF (@emailadr='' or @emailadr is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Account Operator Email is Missing' as RespMessage;	
		--	 RETURN;
		--END   
		 
		--IF (@ProxyId='' or @ProxyId is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Customer Proxy/Alias Name Not Provided' as RespMessage;	
		--	 RETURN;
		--END 

		--IF (ISDATE(@dob)=0)
		--BEGIN
		--	 Select 1 as RespStatus, 'Invalid Account Operator Birth Date '+ cast( @dob as varchar(100))+' ' as RespMessage;	
		--	 RETURN;
		--END  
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
		VALUES (@TxnNo,@Code,@TxnId,@TxnId,getdate(),@acctid,@acctnm,@Ccy,@BkId,@BkNm,@dob,coalesce(@cityofbirth,'KGL'),coalesce(@ctryofbirth,'RW'),coalesce(@ctryofopr,'RW'),@idno,@phoneno,@emailadr,
		coalesce(@ProxyId,''),'INSE|nickname',@othrinfo,'','','','',''); 
		 
		SELECT top 1 TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth ,ctryofopr,idno,phoneno,emailadr,othrinfo,
		a.ProxyId, 
		(case when len(a.ProxyId)>0 then 'INSE|nickname' else '' End) as PlcAndNm,
		cast(@OrgRegnDt as date) as OrgRegnDt,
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
Go

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='BOAccountLookUp')
BEGIN
CREATE TABLE dbo.BOAccountLookUp
(
	Id int IDENTITY(1,1)NOT NULL,
	MsgId varchar(100) default(''),
	AcctId varchar(100) default(''),
	Nm varchar(100) default(''),
	MobNb varchar(100) default(''),
	EmailAdr varchar(100) default(''),
	FinInstnId varchar(100) default(''),
	ProxyId varchar(100) default(''),
	CreatedBy int  default(0),
	CreateDate datetime default(getdate())
)
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='BOAccountLookUpHist')
BEGIN
CREATE TABLE dbo.BOAccountLookUpHist
(
	Id int default(0),
	MsgId varchar(100) default(''),
	AcctId varchar(100) default(''),
	Nm varchar(100) default(''),
	MobNb varchar(100) default(''),
	EmailAdr varchar(100) default(''),
	FinInstnId varchar(100) default(''),
	ProxyId varchar(100) default(''),
	CreatedBy int  default(0),
	CreateDate datetime default(getdate()),
	ArcDtTm datetime default(getdate())
)
END
GO
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Sp_BOAccountLookUpAdd')
BEGIN
	DROP PROCEDURE dbo.Sp_BOAccountLookUpAdd
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 16-DEC-2022
-- Description : Insert Procedure for BO Acc LookUp 
-- ============================================= */
Create Procedure dbo.Sp_BOAccountLookUpAdd
( 
	@MsgId varchar(100)='',
	@AcctId varchar(100)='',
	@Nm varchar(100)='',
	@MobNb varchar(100)='',
	@EmailAdr varchar(100)='',
	@FinInstnId varchar(100)='',
	@ProxyId varchar(100)='',
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully';
    BEGIN TRY	 
		 
		INSERT INTO dbo.BOAccountLookUp(MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreateDate)
		VALUES(@MsgId,@AcctId,@Nm,@MobNb,@EmailAdr,@FinInstnId,@ProxyId,@CreatedBy,GETDATE())
		--Response
		SELECT @MsgId as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError 0;		 	
		Select @MsgId as TxnNo,2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
GO

 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'Vw_BOAccountLookUp')
BEGIN
	DROP VIEW dbo.Vw_BOAccountLookUp
END
GO

Create View Vw_BOAccountLookUp
AS
SELECT top 100 percent a.Id , a.Id as Code,
a.MsgId as msgid,
a.AcctId as AcctId,
a.Nm as accname,
a.MobNb as mobnb,
a.EmailAdr as emailadr,
a.FinInstnId as bankid,
a.ProxyId as proxyid,
a.CreatedBy,
a.CreateDate,
b.UserName as Maker
FROM dbo.BOAccountLookUp a,Users b
WHERE a.CreatedBy=b.UserCode and cast(a.CreateDate as date)=cast(getdate() as date) 
order by a.Id desc
Go
