IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountLookUpRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountLookUpRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountLookUpRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountLookUpRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountModifyRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountModifyRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountModifyRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountModifyRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountOpeningRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountOpeningRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountOpeningRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountOpeningRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountPaymentCheckStatusRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountPaymentCheckStatusRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountPaymentCheckStatusRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountPaymentCheckStatusRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestDupl'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestDupl Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestDuplHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestDuplHist Add ClientAppCode int default(0);
END
GO
If Not exists(select * from Menus where MenuCode=305)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	Values(305,'eKash Out','ekashouttxns','ekash','',1,300,305,1)
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out',ActionName='ekashouttxns',Controller='ekash'  where menucode=305
End
GO

If Not exists(select * from Menus where MenuCode=310)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	Values(310,'eKash Out Approvals','ekashoutAuthtxns','ekash','',1,300,310,1)
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out Approvals',ActionName='ekashoutAuthtxns',Controller='ekash'  where menucode=310
End
GO
If Not exists(select * from Menus where MenuCode=311)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	Values(311,'eKash Out History','ekashouttxnhist','ekash','',1,300,311,1)
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out History',ActionName='ekashouttxnhist',Controller='ekash'  where menucode=311
End
GO
IF Not Exists(select * from SysParams  a where a.ParamName='BO_TXN_OUT_SEND_URL')
Begin
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	values('BO_TXN_OUT_SEND_URL','http://localhost/OrionGateSTPA/Operation/AccountTransferRequest','BO_TXN_OUT_SEND_URL')
End
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='CCys')
BEGIN
CREATE TABLE dbo.CCys
(
	Id int IDENTITY(1,1)NOT NULL,
	CCyCode varchar(4) default(''),
	CCyName varchar(50) default(''),
	CreDtTm datetime default(getdate()), 
	CCyStat int default(1)
)
END
GO 

If Not exists(select * from CCys a where a.CCyCode='RWF')
Begin
	INSERT INTO CCys(CCyCode,CCyName) VALUES('RWF','Rwandan Franc')
End
go
 

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetListModel')
BEGIN
	DROP PROCEDURE dbo.sp_GetListModel
END
GO 
-- =============================================
-- Author:		Ndede
-- Create date: 08/06/2021
-- Description:	A store procedure to get items list
-- =============================================
Create PROCEDURE  [dbo].[sp_GetListModel]
	@Type int,
	@Code int
AS
BEGIN
	SET NOCOUNT ON;

    If(@Type = 1)
		Select a.UserCode as Value, a.FullNames as Text From Users a --where a.UserStat=1
	Else If(@Type = 2)
		Select a.ProfileCode as Value, a.ProfileName as Text From Profiles a where ProfileStat=1
	Else If(@Type = 3)
		Select a.CCyCode as Value, a.CCyName as Text From CCys a where CCyStat=1
	Else If(@Type = 10)
		Select a.Code as Value, a.ReportName as Text From Reports a where a.StatusId=1 
	 
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountLookUpRequestByTxnNo')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountLookUpRequestByTxnNo
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get Account Lookup Data by Txn No
-- ============================================= */ 
Create   PROCEDURE [dbo].[sp_BOAccountLookUpRequestByTxnNo]
(	
	@TxnNo varchar(100)='', 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY  
		BEGIN
			SELECT a.Id,a.Id as Code,a.MsgId,a.MsgId as TxnNo,a.AcctId as AcctId,a.Nm as accname,a.MobNb as mobnb,a.EmailAdr as emailadr,a.FinInstnId as bankid,a.ProxyId as proxyid,
			a.CreatedBy,a.CreDtTm as CreateDate,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,a.RStatId as RespStatus,a.RStatDesc as RespMessage
			,'' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM BOAccountLookUp a
			WHERE a.MsgId=@TxnNo
			union all
			SELECT a.Id,a.Id as Code,a.MsgId,a.MsgId as TxnNo,a.AcctId as AcctId,a.Nm as accname,a.MobNb as mobnb,a.EmailAdr as emailadr,a.FinInstnId as bankid,a.ProxyId as proxyid,
			a.CreatedBy,a.CreDtTm as CreateDate,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,a.RStatId as RespStatus,a.RStatDesc as RespMessage
			,'' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM BOAccountLookUpHist a
			WHERE a.MsgId=@TxnNo
			order by a.Id desc;
		END	 

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO
 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='BODeposit')
BEGIN
CREATE TABLE dbo.BODeposit
(
	Id int IDENTITY(1,1)NOT NULL,
	TxnNo varchar(100) default('') UNIQUE,
	TxnId varchar(100) default('') UNIQUE,
	CreDtTm datetime default(getdate()), 
	DbtrNm varchar(100) default(''),
	DbtrAcct varchar(100) default(''),
	DbtrAgt varchar(100) default(''),
	DbtrStat int default(0),
	DbtrMsg varchar(200) default(''),
	CdtrNm varchar(100) default(''),
	CdtrAcct varchar(100) default(''),
	CdtrAgt varchar(100) default(''),
	CdtrStat int default(0),
	CdtrMsg varchar(200) default(''),
	Amnt decimal(29,2) default(0),
	Charge  decimal(29,2) default(0),
	AmntStat int default(0),
	Ccy varchar(10) default(''),
	CcyStat int default(0),
	Descr varchar(100) default(''),
	DescrStat int default(0),
	CbsRef varchar(100) default(''),
	CbsMsg varchar(100) default(''),
	CbsStat int default(0),
	CbsCnt int default(0),
	CreatedBy int  default(0),	
	RStatId int default(0),
	RStatDesc varchar(max) default(''),	
	RCnt int default(0),
	MakerStat int default(0),
	CheckerStat int default(0),
	CheckerBy int  default(0),
	CheckerMsg varchar(100) default(''),
	CheckerDtTm datetime default(getdate()),
	ArcDtTm datetime default(getdate())
)
END
GO 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='BODepositHist')
BEGIN
CREATE TABLE dbo.BODepositHist
(
	Id int default(0),
	TxnNo varchar(100) default(''),
	TxnId varchar(100) default(''),
	CreDtTm datetime default(getdate()), 
	DbtrNm varchar(100) default(''),
	DbtrAcct varchar(100) default(''),
	DbtrAgt varchar(100) default(''),
	DbtrStat int default(0),
	DbtrMsg varchar(200) default(''),
	CdtrNm varchar(100) default(''),
	CdtrAcct varchar(100) default(''),
	CdtrAgt varchar(100) default(''),
	CdtrStat int default(0),
	CdtrMsg varchar(200) default(''),
	Amnt decimal(29,2) default(0),
	Charge  decimal(29,2) default(0),
	AmntStat int default(0),
	Ccy varchar(10) default(''),
	CcyStat int default(0),
	Descr varchar(100) default(''),
	DescrStat int default(0),
	CbsRef varchar(100) default(''),
	CbsMsg varchar(100) default(''),
	CbsStat int default(0),
	CbsCnt int default(0),
	CreatedBy int  default(0),	
	RStatId int,
	RStatDesc varchar(max) default(''),	
	RCnt int default(0),
	MakerStat int default(0),
	CheckerStat int default(0),
	CheckerBy int  default(0),
	CheckerMsg varchar(100) default(''),
	CheckerDtTm datetime default(getdate()),
	ArcDtTm datetime default(getdate())
)
END
GO 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='BODeposit'  AND COLUMN_NAME = 'MakerStat')
BEGIN
    ALTER TABLE BODeposit Add MakerStat int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='BODepositHist'  AND COLUMN_NAME = 'MakerStat')
BEGIN
    ALTER TABLE BODepositHist Add MakerStat int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='BODeposit'  AND COLUMN_NAME = 'TxnId')
BEGIN
    ALTER TABLE BODeposit Add TxnId varchar(100) default('');
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='BODepositHist'  AND COLUMN_NAME = 'TxnId')
BEGIN
    ALTER TABLE BODepositHist Add TxnId varchar(100) default('');
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositDbtrAdd')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositDbtrAdd
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Add BackOffice Deposit Debitor
-- ============================================= */
Create  Procedure dbo.SP_BODepositDbtrAdd
(
	@TxnNo varchar(100), 
	@TxnId varchar(100),
	@DbtrNm varchar(100)='', 
	@DbtrAcct varchar(100)='', 
	@DbtrAgt varchar(100)='', 
	@DbtrStat int=0,
	@DbtrMsg varchar(200)='', 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100); 
    BEGIN TRY 
		Select	 
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end 
		FROM SysParams a 
		WHERE a.ParamName In('BANK_NAME','BANK_CODE');  
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id is Null' as RespMessage
			 RETURN;
		END 
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Originating Bank Not Maintained' as RespMessage	
			 RETURN;
		END 		   
		
		IF (@DbtrAcct='' or @DbtrAcct is null )
		BEGIN
			 Select 1 as RespStatus, 'Debtor Account is Blank/Null' as RespMessage
			 RETURN;
		END 
		If (@DbtrStat=0)
		Begin
			IF (@DbtrNm='' or @DbtrNm is null )
			BEGIN
				 Select 1 as RespStatus, 'Debtor Name is Blank/Null' as RespMessage
				 RETURN;
			END 
			IF (@DbtrAgt='' or @DbtrAgt is null )
			BEGIN
				 Select 1 as RespStatus, 'Debtor Bank/Agent is Blank/Null' as RespMessage
				 RETURN;
			END 		  
			IF (LTRIM(RTRIM(@DbtrAgt))<>LTRIM(RTRIM(@BankCode)))
			BEGIN
				 Select 1 as RespStatus, 'Debitor Bank/Agent Mismatch-Our Bank Code ['+@BankCode+'] while Customer Bank ['+@DbtrAgt+'] ' as RespMessage
				 RETURN;
			END 
		End
		If Not exists(select * from BODeposit a where a.TxnNo=@TxnNo)
		Begin
			--Insert Record		
			INSERT INTO dbo.BODeposit(TxnNo,TxnId,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CreatedBy) 
			VALUES(@TxnNo,@TxnId,getdate(),LTRIM(RTRIM(@DbtrNm)),LTRIM(RTRIM(@DbtrAcct)),LTRIM(RTRIM(@DbtrAgt)),case @DbtrStat when 0 then 1 else 2 end,LTRIM(RTRIM(@DbtrMsg)),@MakerId)
		End
		Else
		Begin
			UPDATE BODeposit SET TxnNo=@TxnNo,DbtrNm=@DbtrNm,DbtrAcct=@DbtrAcct,DbtrAgt=@DbtrAgt,
			@DbtrStat=case @DbtrStat when 0 then 1 else 2 end,DbtrMsg=LTRIM(RTRIM(@DbtrMsg)),CreatedBy=@MakerId
			WHERE TxnId=@TxnId ;
		End
		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	
		INSERT INTO dbo.BODeposit(TxnNo,CreDtTm,DbtrStat,DbtrMsg,CreatedBy) 
		VALUES(@TxnNo,getdate(),2,error_message(),@MakerId);
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage	
	END CATCH
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositCdtrAdd')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositCdtrAdd
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Add BackOffice Deposit Creditor
-- ============================================= */
Create Procedure dbo.SP_BODepositCdtrAdd
(
	@TxnNo varchar(100), 
	@TxnId varchar(100),
	@CdtrNm varchar(100)='', 
	@CdtrAcct varchar(100)='', 
	@CdtrAgt varchar(100)='', 
	@CdtrStat int=0,
	@CdtrMsg varchar(200)='', 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100); 
    BEGIN TRY 
		Select	 
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end 
		FROM SysParams a 
		WHERE a.ParamName In('BANK_NAME','BANK_CODE'); 
		
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id is Missing' as RespMessage
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Debitor Details Not Found' as RespMessage
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.DbtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Debitor Details is InComplete' as RespMessage 
			 RETURN;
		END 
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Originating Bank/Agent Not Maintained' as RespMessage 
			 RETURN;
		END 	
		IF(@CdtrStat=0)
		Begin
			IF (@CdtrNm='' or @CdtrNm is null )
			BEGIN
				 Select 1 as RespStatus, 'Creditor Name is Blank/Null' as RespMessage 
				 RETURN;
			END 
			IF (@CdtrAcct='' or @CdtrAcct is null )
			BEGIN
				 Select 1 as RespStatus, 'Creditor Account is Blank/Null' as RespMessage 	
				 RETURN;
			END 
			IF (@CdtrAgt='' or @CdtrAgt is null )
			BEGIN
				 Select 1 as RespStatus, 'Creditor Bank/Agent is Blank/Null' as RespMessage 
				 RETURN;
			END 
		END
		IF (LTRIM(RTRIM(@CdtrAgt))=LTRIM(RTRIM(@BankCode)))
		BEGIN
			 Select 1 as RespStatus, 'Bank to Bank Transfer Not Allowed. Bank Code ['+@BankCode+'] while Customer Bank ['+@CdtrAgt+'] ' as RespMessage 
			 RETURN;
		END 		 
		--Update Record		
		UPDATE BODeposit  SET 
		CdtrNm=LTRIM(RTRIM(@CdtrNm)), CdtrAcct=LTRIM(RTRIM(@CdtrAcct)), CdtrAgt=LTRIM(RTRIM(@CdtrAgt)),
		CdtrStat=case @CdtrStat when 0 then 1 else 2 end , CdtrMsg=LTRIM(RTRIM(@CdtrMsg))
		Where TxnId=@TxnId;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	
		UPDATE BODeposit  SET CdtrStat=2,CdtrMsg=error_message() Where TxnNo=@TxnNo;
		Select @TxnNo as TxnNo,2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage 	
	END CATCH
END
GO 

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositCdtrOther')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositCdtrOther
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Add BackOffice Deposit Amount,Ccy and Description
-- ============================================= */
Create Procedure dbo.SP_BODepositCdtrOther
(
	@TxnNo varchar(100), 
	@TxnId varchar(100),
	@Amnt decimal(29,2)=0, 
	@Ccy varchar(100), 
	@Descr varchar(100), 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100); 
    BEGIN TRY 
		Select	 
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end 
		FROM SysParams a 
		WHERE a.ParamName In('BANK_NAME','BANK_CODE'); 
		
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage 	
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id Is Missing' as RespMessage 	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Debitor/Creditor Details Not Found' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.DbtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Debitor Details is InComplete' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CdtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Creditor Details is InComplete' as RespMessage 	
			 RETURN;
		END 
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Originating Bank/Agent Not Maintained' as RespMessage 
			 RETURN;
		END 		   
		IF (@Amnt=0 or @Amnt is null or @Amnt<1)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Amount Entered' as RespMessage 
			 RETURN;
		END 
		IF (@Ccy='' or @Ccy is null )
		BEGIN
			 Select 1 as RespStatus, 'Currency is Blank/Null' as RespMessage 	
			 RETURN;
		END 
		IF (@Descr='' or @Descr is null )
		BEGIN
			 Set @Descr='eKash  Outward Transfer';
		END 		  
		 	 
		--Update Record		
		UPDATE BODeposit  SET 
		Amnt=@Amnt, 
		Ccy=@Ccy,
		Descr=LTRIM(RTRIM(@Descr)),
		CcyStat=1, 
		AmntStat=1
		Where TxnId=@TxnId;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage 
	END CATCH
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositCBS')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositCBS
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Update CBS Details
-- ============================================= */
Create Procedure dbo.SP_BODepositCBS
(
	@TxnNo varchar(100), 
	@TxnId varchar(100),
	@CbsRef varchar(100), 
	@CbsMsg varchar(100), 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY  
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage 	
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id Is Missing' as RespMessage 	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Debitor/Creditor Details Not Found' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.DbtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Debitor Details is InComplete' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CdtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Creditor Details is InComplete' as RespMessage 	
			 RETURN;
		END 		 	   
		IF (@CbsRef='' or @CbsRef is null)
		BEGIN
			 Select 1 as RespStatus, 'Null CBS Reference' as RespMessage 
			 RETURN;
		END 
		IF (@CbsMsg='' or @CbsMsg is null )
		BEGIN
			 Select 1 as RespStatus, 'Null CBS Message' as RespMessage 	
			 RETURN;
		END  
		 	 
		--Update Record		
		UPDATE BODeposit  SET  CbsRef=@CbsRef, CbsMsg=@CbsMsg, CbsStat=1,  CbsCnt=1
		Where TxnId=@TxnId;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage 
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BODeposits')
BEGIN
	DROP PROCEDURE dbo.sp_BODeposits
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-Sept-2021
-- Description : Deposit Records
-- ============================================= */ 
Create PROCEDURE dbo.sp_BODeposits	
(	
	@FromDate date,
	@ToDate date, 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY
		set @FromDate=cast(@FromDate as date);
		set @ToDate=cast(@ToDate as date); 

		UPDATE BODeposit SET BODeposit.RStatId = b.RStatId, BODeposit.RStatDesc = b.RStatDesc
		FROM AccountTransfersRequest b 
		WHERE BODeposit.TxnId=b.EndToEndId;

		UPDATE BODepositHist SET BODepositHist.RStatId = b.RStatId, BODepositHist.RStatDesc = b.RStatDesc
		FROM AccountTransfersRequestHist b 
		WHERE BODepositHist.TxnId=b.EndToEndId;

		SELECT	Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgt,
		DbtrStat,DbtrMsg,
		CdtrNm+'-'+ CdtrAcct as CdtrNm,CdtrAcct,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgt,
		CdtrStat,CdtrMsg,
		Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,
		RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,
		RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,
		CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODeposit a
		WHERE a.CreatedBy=@MakerId and a.MakerStat<>1 and (cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgt,
		DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,CdtrAcct,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgt,
		CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODepositHist a
		WHERE  a.CreatedBy=@MakerId and a.MakerStat<>1 and (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BODepositByTxnNo')
BEGIN
	DROP PROCEDURE dbo.sp_BODepositByTxnNo
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-Sept-2021
-- Description : Deposit Record by Txn
-- ============================================= */ 
Create PROCEDURE dbo.sp_BODepositByTxnNo
(	
	@TxnNo varchar(100)='', 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY  
		BEGIN
			SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
			,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
			case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
			coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,'' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM BODeposit a
			WHERE a.TxnNo=@TxnNo --and a.CheckerStat=0
			union all
			SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
			,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
			case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end  as CheckerStatName,
			CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
			coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker, '' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM BODepositHist a
			WHERE a.TxnNo=@TxnNo --and a.CheckerStat=0
			order by a.Id desc;
		END	 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositMakerOut')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositMakerOut
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Maker Close Batch
-- ============================================= */
Create Procedure dbo.SP_BODepositMakerOut
(
	@TxnNo varchar(100), 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY 
		set @TxnNo=LTRIM(RTRIM(@TxnNo));
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage;	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CheckerStat<>0)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CreatedBy<>@MakerId)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Belongs to Another User' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.DbtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Debitor/Sender Details not Completed!' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CdtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Creditor/Receiver Details not Completed!' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.Amnt<1)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Amount' as RespMessage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and len(LTRIM(RTRIM(a.Descr)))<1)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Payment Description' as RespMessage;	
			 RETURN;
		END 
		--Update Record		
		UPDATE BODeposit SET MakerStat=1 Where TxnNo=@TxnNo;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage ; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage ;	
	END CATCH
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositPurge')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositPurge
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Add BackOffice Deposit Amount,Ccy and Description
-- ============================================= */
Create Procedure dbo.SP_BODepositPurge
(
	@TxnNo varchar(100), 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY 
		set @TxnNo=LTRIM(RTRIM(@TxnNo));
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage,1 as NextStage;	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage,1 as NextStage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CheckerStat<>0)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage,1 as NextStage;	
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CreatedBy<>@MakerId)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Belongs to Another User' as RespMessage,1 as NextStage;	
			 RETURN;
		END 
		--Update Record		
		UPDATE BODeposit SET CheckerStat=3,CheckerBy=@MakerId,CheckerDtTm=getdate(),CheckerMsg='Deleted' Where TxnNo=@TxnNo;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage,4 as NextStage; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage,3 as NextStage;	
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BODepositApproval')
BEGIN
	DROP PROCEDURE dbo.sp_BODepositApproval
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-Sept-2021
-- Description : Deposit Approval Records
-- ============================================= */ 
Create PROCEDURE dbo.sp_BODepositApproval	
(	
	@FromDate date,
	@ToDate date, 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY
		set @FromDate=cast(@FromDate as date);
		set @ToDate=cast(@ToDate as date); 

		SELECT	Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,
		CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,
		CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODeposit a
		WHERE a.CreatedBy<>@MakerId and a.MakerStat=1 and a.CheckerStat=0  and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1 and (cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,CdtrAcct,a.CdtrAgt,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODepositHist a
		WHERE  a.CreatedBy<>@MakerId and a.MakerStat=1 and a.CheckerStat=0  and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1  and (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go

--To be ammended
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BODepositSummary')
BEGIN
	DROP PROCEDURE dbo.sp_BODepositSummary
END
GO 
Create PROCEDURE dbo.sp_BODepositSummary
(	
	@TxnNo varchar(100)='', 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY  
		BEGIN
			SELECT Id,TxnNo,TxnId,CreDtTm,DbtrStat,DbtrMsg,CdtrStat,CdtrMsg,AmntStat,CcyStat,Descr,DescrStat
			,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
			case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,CheckerMsg,CheckerDtTm,
			coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,'' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM BODeposit a
			WHERE a.TxnNo=@TxnNo  
			--union all
			--SELECT Id,TxnNo,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,CdtrAgt,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
			--,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
			--case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end  as CheckerStatName,
			--CheckerBy,CheckerMsg,CheckerDtTm,
			--coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker, '' as Data1,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			--FROM BODepositHist a
			--WHERE a.TxnNo=@TxnNo 
			--order by a.Id desc;
		END	 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositMCAction')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositMCAction
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Add BackOffice Deposit Approval
-- ============================================= */
Create Procedure dbo.SP_BODepositMCAction
(
	@TxnNo varchar(100), 
	@MCAction int=0,
	@Reason varchar(200)='',
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY 
		set @TxnNo=LTRIM(RTRIM(@TxnNo));
		set @Reason=LTRIM(RTRIM(@Reason));
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage
			 RETURN;
		END 
		IF (@MCAction not in (1,2) )
		BEGIN
			 Select 1 as RespStatus, 'Invalid MCAction '+ cast(@MCAction as varchar(100)) as RespMessage	
			 RETURN;
		END 
		IF (@MCAction=2 and (@Reason='' or @Reason is null) )
		BEGIN
			 Select 1 as RespStatus, 'Reject Reason Cannot be Null or Empty for this Operation'  as RespMessage	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.UserCode from dbo.Users a where a.UserCode=@MakerId)
		BEGIN
			 Select 1 as RespStatus, 'Invalid User' as RespMessage,1 as NextStage;	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CheckerStat<>0)
		BEGIN
			 Select 1 as RespStatus, 'Transaction Status does Not Allow Approval at the moment' as RespMessage
			 RETURN;
		END 
		If Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CreatedBy=@MakerId)
		BEGIN
			 Select 1 as RespStatus, 'Maker Cannot Approve his/her Own work' as RespMessage
			 RETURN;
		END 
		--Update Record		
		UPDATE BODeposit SET CheckerStat=@MCAction,CheckerBy=@MakerId,CheckerDtTm=getdate(),
		CheckerMsg=(case @MCAction when 1 then 'Approved' when 2 then @Reason else 'Unknown Status' end)
		Where TxnNo=@TxnNo;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage,'1'  as Data1
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, '0 - Error(s) Occurred ' + error_message() as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BODepositHistory')
BEGIN
	DROP PROCEDURE dbo.sp_BODepositHistory
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-Sept-2021
-- Description : Deposit History
-- ============================================= */ 
Create PROCEDURE dbo.sp_BODepositHistory
(	
	@FromDate date,
	@ToDate date, 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY
		set @FromDate=cast(@FromDate as date);
		set @ToDate=cast(@ToDate as date); 

		UPDATE BODeposit SET BODeposit.RStatId = b.RStatId, BODeposit.RStatDesc = b.RStatDesc
		FROM AccountTransfersRequest b 
		WHERE BODeposit.TxnId=b.EndToEndId;

		UPDATE BODepositHist SET BODepositHist.RStatId = b.RStatId, BODepositHist.RStatDesc = b.RStatDesc
		FROM AccountTransfersRequestHist b 
		WHERE BODepositHist.TxnId=b.EndToEndId;

		SELECT	Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,
		CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then a.CheckerMsg when 2 then a.CheckerMsg  when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,
		CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODeposit a
		WHERE  --a.CheckerStat<>1 and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1 and 
		(cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,
		CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then a.CheckerMsg when 2 then a.CheckerMsg  when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODepositHist a
		WHERE  --a.CheckerStat<>1 and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1  and 
		(cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go


 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-22
-- Description : Get Account Management Params
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_BOAccountMngtParams]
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
			@BO_ACC_LOOKUP_URL VARCHAR(1000)='',
			@BO_TXN_CHECK_STAT_URL VARCHAR(1000)='',
			@BO_ACC_CLOSED_URL varchar(1000)='',
			@BO_ACC_SUSPEND_URL varchar(1000)='',
			@BO_ACC_ACTIVATE_URL varchar(1000)='',
			@BO_ACC_PROXYADD_URL varchar(1000)='',
			@BO_ACC_PROXYCHANGE_URL varchar(1000)='',
			@BO_TXN_OUT_SEND_URL varchar(1000)='';

    BEGIN TRY
		 Select	
			@BO_ID = Case when a.ParamName='BO_ID' then a.ParamValue else @BO_ID end,
			@BO_KEY = Case when a.ParamName ='BO_KEY' then a.ParamValue else @BO_KEY end,
			@BO_TOKEN_URL = Case when a.ParamName='BO_TOKEN_URL' then a.ParamValue else @BO_TOKEN_URL end,
			@BO_ACC_LOOKUP_URL= Case when a.ParamName='BO_ACC_LOOKUP_URL' then a.ParamValue else @BO_ACC_LOOKUP_URL end,
			@BO_ACC_OPEN_URL = Case when a.ParamName='BO_ACC_OPEN_URL' then a.ParamValue else @BO_ACC_OPEN_URL end,
			@BO_ACC_MODIFY_URL = Case when a.ParamName='BO_ACC_MODIFY_URL' then a.ParamValue else @BO_ACC_MODIFY_URL end,
			@BO_TXN_CHECK_STAT_URL= Case when a.ParamName='BO_TXN_CHECK_STAT_URL' then a.ParamValue else @BO_TXN_CHECK_STAT_URL end,
			@BO_ACC_CLOSED_URL= Case when a.ParamName='BO_ACC_CLOSED_URL' then a.ParamValue else @BO_ACC_CLOSED_URL end,
			@BO_ACC_SUSPEND_URL= Case when a.ParamName='BO_ACC_SUSPEND_URL' then a.ParamValue else @BO_ACC_SUSPEND_URL end,
			@BO_ACC_ACTIVATE_URL= Case when a.ParamName='BO_ACC_ACTIVATE_URL' then a.ParamValue else @BO_ACC_ACTIVATE_URL end,
			@BO_ACC_PROXYADD_URL= Case when a.ParamName='BO_ACC_PROXYADD_URL' then a.ParamValue else @BO_ACC_PROXYADD_URL end,
			@BO_ACC_PROXYCHANGE_URL=Case when a.ParamName='BO_ACC_PROXYCHANGE_URL' then a.ParamValue else @BO_ACC_PROXYCHANGE_URL end,
			@BO_TXN_OUT_SEND_URL=Case when a.ParamName='BO_TXN_OUT_SEND_URL' then a.ParamValue else @BO_TXN_OUT_SEND_URL end
		FROM SysParams a 
		WHERE a.ParamName In('BO_ID','BO_KEY','BO_TOKEN_URL','BO_ACC_LOOKUP_URL','BO_ACC_OPEN_URL','BO_ACC_MODIFY_URL','BO_TXN_CHECK_STAT_URL',
		'BO_ACC_CLOSED_URL','BO_ACC_SUSPEND_URL','BO_ACC_ACTIVATE_URL','BO_ACC_PROXYADD_URL','BO_ACC_PROXYCHANGE_URL','BO_TXN_OUT_SEND_URL');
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
		@BO_TXN_CHECK_STAT_URL AS Data8,
		@BO_ACC_CLOSED_URL as Data9,
		@BO_ACC_SUSPEND_URL as Data10,
		@BO_ACC_ACTIVATE_URL as Data11,
		@BO_ACC_PROXYADD_URL as Data12,
		@BO_ACC_PROXYCHANGE_URL as Data13,
		@BO_TXN_OUT_SEND_URL as Data14,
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


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_BODepositRswitchUpdate')
BEGIN
	DROP PROCEDURE dbo.SP_BODepositRswitchUpdate
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Rswitch Update
-- ============================================= */
Create Procedure dbo.SP_BODepositRswitchUpdate
(
	@TxnNo varchar(100), 
	@RStatId int,
	@RStatDesc  varchar(3000)
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY 
		set @TxnNo=LTRIM(RTRIM(@TxnNo));		 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Transfer Details Not Found 1' as RespMessage 	
			 RETURN;
		END 
		  
		--Update Record		
		UPDATE BODeposit SET RStatId=@RStatId,RStatDesc=@RStatDesc,RCnt=RCnt+1 Where TxnNo=@TxnNo;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError 999;	 
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage,3 as NextStage;	
	END CATCH
END
GO

UPDATE AccountLookUpRequest SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountLookUpRequestHist SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountModifyRequest SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountModifyRequestHist SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountOpeningRequest SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountOpeningRequestHist SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountPaymentCheckStatusRequest SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountPaymentCheckStatusRequestHist SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountTransfersRequest SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountTransfersRequestHist SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountTransfersRequestDupl SET ClientAppCode=0 where ClientAppCode is null ;
UPDATE AccountTransfersRequestDuplHist SEt ClientAppCode=0 where ClientAppCode is null ;
Go
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 16-March-2021
-- Description : Insert Procedure for Account LookUp
---------------:Request
-- ============================================= */
ALTER Procedure [dbo].[Sp_AccountLookUpRequestAdd]
(
	@TxnId varchar(100),
	@AccountNo varchar(100),
	@PhoneNo varchar(100)='0',
	@BankId varchar(100)='0',
	@AppCode int=0,
	@Apptoken varchar(1000)='',
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@TxnNo varchar(100)='',
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@CreDtTm datetime,
			@FilePath varchar(max);
    BEGIN TRY
		--Check if transaction Already Processed
		IF EXISTS (SELECT * FROM AccountLookUpRequest a where a.ReqTpId=@TxnId)
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used' as RespMessage;	
			 RETURN;
		END 
		--Parameter validation
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing Id is Null' as RespMessage;	
			 RETURN;
		END 
		IF (@AccountNo='' or @AccountNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Customer Account No is Null' as RespMessage;	
			 RETURN;
		END 
		--IF (@PhoneNo='' or @PhoneNo is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Customer Phone  No is Null' as RespMessage;	
		--	 RETURN;
		--END 
		--IF (@BankId='' or @BankId is null )
		--BEGIN
		--	 Select 1 as RespStatus, 'Customer Bank Code is Null' as RespMessage;	
		--	 RETURN;
		--END  
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;		 
		--Select Bank Code
		select top 1 @BankCode=a.ParamValue from SysParams a where a.ParamName='BANK_CODE';
		 
		IF (@BankId='' or @BankId is null )
		BEGIN
		  set @BankId=@BankCode;
		END
		set @PhoneNo=@AccountNo;
		--Insert Record				   
		INSERT INTO dbo.AccountLookUpRequest(TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,AppCode,Apptoken,ClientAppCode)
		VALUES(@TxnNo,@TxnNo,getdate(),@TxnId,@PhoneNo,@AccountNo,@BankId,@AppCode,@Apptoken,@AppCode);
		 
		--RETURN STATUS
		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage;
		RETURN; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
Go 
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
	@AppCode int=0,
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
		 
		INSERT INTO dbo.AccountOpeningRequest(TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth ,ctryofopr,idno,phoneno,emailadr,ProxyId,PlcAndNm,othrinfo,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,ClientAppCode) 
		VALUES (@TxnNo,@Code,@TxnId,@TxnId,getdate(),@acctid,@acctnm,@Ccy,@BkId,@BkNm,@dob,coalesce(@cityofbirth,'KGL'),coalesce(@ctryofbirth,'RW'),coalesce(@ctryofopr,'RW'),@idno,@phoneno,@emailadr,
		coalesce(@ProxyId,''),'INSE|nickname',@othrinfo,'','','','','',@AppCode); 
		 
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
		INSERT INTO dbo.AccountModifyRequest(TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,ClientAppCode)
		VALUES(@TxnNo,@TxnId,getdate(),@AcctId,coalesce(@AcctName,''),coalesce(@Email,''),coalesce(@PhoneNo,''),@Ccy,coalesce(@BankCode,''),
		coalesce(@BankName,''),coalesce(@PlcAndNm,''),coalesce(@TxtMsg,''),coalesce(@ProxyId,''),@othrinfo,@OperationType,@AppCode)
		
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

/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 17-June-2020
-- Description : Insert Procedure for Account PaymentStatusRequest
-- ============================================= */
ALTER Procedure [dbo].[Sp_AccountPaymentStatusRequestAdd]
( 
	@TxnId varchar(100), 
	@OrgnlEndToEndId varchar(100), 
	@AppCode int=0,
	@Apptoken varchar(1000)='',
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@TxnNo varchar(100)='',
			@BankCode  varchar(100)='',
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',			 
			@TxtMsg varchar(300),
			@CreDtTm datetime,
			@FilePath varchar(max);
    BEGIN TRY
		--Check if transaction Already Processed
		--IF EXISTS (SELECT * FROM AccountPaymentCheckStatusRequest a where a.MsgId=@TxnId)
		--BEGIN
		--	 Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Processed' as RespMessage;	
		--	 RETURN;
		--END 
		--IF Not EXISTS (SELECT * FROM AccountTransfersRequest a where a.EndToEndId=@OrgnlEndToEndId)
		--BEGIN
		--	 Select 1 as RespStatus, 'Original EndToEndId ' + @OrgnlEndToEndId + ' Not Found' as RespMessage;	
		--	 RETURN;
		--END 
		--Parameter validation	
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'TxnId is Null' as RespMessage;	
			 RETURN;
		END 	
		IF (@OrgnlEndToEndId='' or @OrgnlEndToEndId is null )
		BEGIN
			 Select 1 as RespStatus, 'OrgnlEndToEndId is Null' as RespMessage;	
			 RETURN;
		END		 
		SELECT top 1 @BankCode=a.ParamValue FROM SysParams a where a.ParamName='BANK_CODE'; 	
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Bank Code Not Maintained' as RespMessage;	
			 RETURN;
		END		 	   
		 
		--BEGIN TRANSACTION;
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;		 
		
		--Insert Record				   
		INSERT INTO dbo.AccountPaymentCheckStatusRequest(TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ClientAppCode)
		VALUES(@TxnNo,@TxnId,getdate(),@OrgnlEndToEndId,@BankCode,'',0,'','','',@AppCode,@Apptoken,@AppCode)

		update AccountTransfersRequest set AppCode=99 where EndToEndId=@OrgnlEndToEndId;
		--COMMIT TRANSACTION;
		--RETURN STATUS
		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage;
		RETURN; 
	END TRY
	BEGIN CATCH
		--ROLLBACK TRANSACTION;
		EXEC dbo.SP_RethrowError 0;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 30-March-2020
-- Description : Insert Procedure for Account Transfer
---------------:Request Add 
-- ============================================= */
ALTER Procedure [dbo].[SP_AccountTransfersRequestAdd]
(
	@TxnId varchar(100), 
	@DestBank varchar(100),
	@Amount decimal(29,2),
	@Currency varchar(100),
	@SettlementDate datetime,	 
	@DbtrName varchar(100),
	@DbtrAcct varchar(100), 
	@CdtrName varchar(100),
	@CdtrAcct varchar(100), 
	@RmtInf  varchar(100),
	@AppCode int=0,
	@Apptoken varchar(1000),
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@TxnNo varchar(100)='',
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully',
			@BankCode varchar(100),
			@BankName varchar(100),
			@CreDtTm datetime,
			@FilePath varchar(max),			
			@SettlementDate2 date;
    BEGIN TRY
		
		--Check if transaction Already Processed
		IF EXISTS (SELECT * FROM AccountTransfersRequest a where a.TxId=@TxnId)
		BEGIN
			 --Select 1 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used/Must be Unique' as RespMessage;	
			 --RETURN;
			 select top 1  @TxnNo=a.TxnNo  from AccountTransfersRequest a where  a.TxId=@TxnId;
			 If(@TxnNo='' or @TxnNo is null)
			 Begin
				set @TxnNo=@TxnId;
			 End
			 Select 9 as RespStatus, 'Transaction Id' + @TxnId + ' Already Used/Must be Unique' as RespMessage,@TxnNo as TxnNo;	
			 RETURN;
		END 
		--Select Bank Code
		--Select Bank Code
		Select	 
			@BankName = Case when a.ParamName = 'BANK_NAME' then a.ParamValue else @BankName end,
			@BankCode = Case when a.ParamName = 'BANK_CODE' then a.ParamValue else @BankCode end 
		FROM SysParams a 
		WHERE a.ParamName In('BANK_NAME','BANK_CODE'); 

		set @SettlementDate2=cast(@SettlementDate as date);
		--Parameters Validation
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing/Must be Unique' as RespMessage;	
			 RETURN;
		END 
		IF (@BankCode='' or @BankCode is null )
		BEGIN
			 Select 1 as RespStatus, 'Originating Bank Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@DestBank='' or @DestBank is null )
		BEGIN
			 Select 1 as RespStatus, 'Destinating Bank Not set' as RespMessage;	
			 RETURN;
		END 
		IF (@Amount=0)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Amount '+ cast(@Amount as varchar(100)) as RespMessage;	
			 RETURN;
		END 
		IF (@Currency='' or @Currency is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Currency' as RespMessage;	
			 RETURN;
		END 
		 
		IF (ISDATE(@SettlementDate)=0)
		BEGIN
			 Select 1 as RespStatus, 'Invalid Settlement Date '+ cast(@SettlementDate as varchar(100))+' ' as RespMessage;	
			 RETURN;
		END  
		IF (@DbtrAcct='' or @DbtrAcct is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Debtor Account' as RespMessage;	
			 RETURN;
		END 
		IF (@DbtrName='' or @DbtrName is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Debtor Name' as RespMessage;	
			 RETURN;
		END 
		IF (@CdtrName='' or @CdtrName is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Creditor Name' as RespMessage;	
			 RETURN;
		END 
		IF (@CdtrAcct='' or @CdtrAcct is null )
		BEGIN
			 Select 1 as RespStatus, 'Invalid Creditor Account No' as RespMessage;	
			 RETURN;
		END 
		IF (@RmtInf='' or @RmtInf is null )
		BEGIN
			 Set @RmtInf='eKash Payment';
		END 
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;	
		--Insert Record		
		INSERT INTO dbo.AccountTransfersRequest
		(TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstdAgt,InstgAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,
		IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm,
		DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,
		RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,
		RMsgId,RStatId,RStatDesc,AppCode,Apptoken,ClientAppCode) VALUES
		(@TxnNo,@TxnNo,getdate(),1,'INDA',@BankCode,@DestBank,@TxnId,@TxnId,@TxnId,'000',@Currency,
		@Amount,@SettlementDate2,'SHAR',@BankName,@BankCode,
		'CHAN',@DbtrName,@DbtrAcct,@BankCode,@DestBank,@CdtrName,@CdtrAcct,'000',@RmtInf,'CINV',
		@TxnId,@TxnId,@SettlementDate2,'','','',@AppCode,@Apptoken,@AppCode)
		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage; 
	END TRY
	BEGIN CATCH
		--Rollback Transaction;
		EXEC dbo.SP_RethrowError @MakerId;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
Go