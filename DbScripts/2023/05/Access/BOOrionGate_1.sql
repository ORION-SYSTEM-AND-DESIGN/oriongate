 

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
	CreDtTm datetime default(getdate()),
	RStatId int,
	RStatDesc varchar(max) default(''),
	ArcDtTm datetime default(getdate())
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
	CreDtTm datetime default(getdate()),
	RStatId int,
	RStatDesc varchar(max) default(''),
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
	@RStatId int=0,
	@RStatDesc varchar(max)='',
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully';
    BEGIN TRY	 
		 
		INSERT INTO dbo.BOAccountLookUp(MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreDtTm,RStatId,RStatDesc)
		VALUES(@MsgId,@AcctId,@Nm,@MobNb,@EmailAdr,@FinInstnId,@ProxyId,@CreatedBy,GETDATE(),@RStatId,@RStatDesc)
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
a.CreDtTm as CreateDate,
b.UserName as Maker,
a.RStatId,
a.RStatDesc
FROM dbo.BOAccountLookUp a,Users b
WHERE a.CreatedBy=b.UserCode and cast(a.CreDtTm as date)=cast(getdate() as date) 
order by a.Id desc
Go


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountLookUpRequests')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountLookUpRequests
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get Account Lookup Data by Date Criteria
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountLookUpRequests	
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

		SELECT a.Id,a.Id as Code,a.MsgId,a.MsgId as TxnNo,a.AcctId as AcctId,a.Nm as accname,a.MobNb as mobnb,a.EmailAdr as emailadr,a.FinInstnId as bankid,a.ProxyId as proxyid,
		a.CreatedBy,a.CreDtTm as CreateDate,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,a.RStatId as RespStatus,a.RStatDesc as RespMessage,
		'{"TxnNo":"'+ a.MsgId +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
		FROM BOAccountLookUp a
		WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT a.Id,a.Id as Code,a.MsgId,a.MsgId as TxnNo,a.AcctId as AcctId,a.Nm as accname,a.MobNb as mobnb,a.EmailAdr as emailadr,a.FinInstnId as bankid,a.ProxyId as proxyid,
		a.CreatedBy,a.CreDtTm as CreateDate,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker,a.RStatId as RespStatus,a.RStatDesc as RespMessage,
		'{"TxnNo":"'+ a.MsgId +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
		FROM BOAccountLookUpHist a
		WHERE  (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
