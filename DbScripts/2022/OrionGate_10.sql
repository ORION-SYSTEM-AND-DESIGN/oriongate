
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetDBoardData')
BEGIN
	DROP PROCEDURE dbo.sp_GetDBoardData
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 28/10/2021
-- Description:	A stored procedure to get dashboard data
-- =============================================
CREATE PROCEDURE [dbo].[sp_GetDBoardData]
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@TotalTxns int = 0,
			@OutTxns int = 0,			
			@OutTxnsSuccess int = 0,
			@OutTxnsFailed int = 0,
			@InTxns int = 0,
			@InTxnsSuccess int = 0,
			@InTxnsFailed int = 0,
			@LookupTxns int = 0,
            @LookupTxnsSuccess int = 0,
			@LookupTxnsFailed int = 0;
			 

	Declare @MyData as Table(
		Id int identity,
		DataType int,
        DataCat int,
        DT1 varchar(250),
        DT2 varchar(250),
        DT3 varchar(250),
        DT4 varchar(250),
        DT5 varchar(250),
        DT6 varchar(250),
        DT7 varchar(250),
        DT8 varchar(250),
        DT9 varchar(250),
        DT10 varchar(250),
        DI1 varchar(100),
        DI2 int,
        DI3 int,
        DI4 int,
        DI5 int,
        DI6 int,
        DI7 int,
        DI8 int,
        DI9 int,
        DI10 int,
        DC1 decimal(18,2),
        DC2 decimal(18,2),
        DC3 decimal(18,2),
        DC4 decimal(18,2),
        DD1 datetime,
        DD2 datetime
	)

	--- Get main data 
	Select @LookupTxns = Count(Id) From AccountLookUpRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)	
	Select @OutTxns = Count(Id) From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	Select @InTxns = Count(Id) From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)
	set @OutTxns=coalesce(@OutTxns,0);
	set @InTxns=coalesce(@InTxns,0);
	set @LookupTxns=coalesce(@LookupTxns,0);
	Set @TotalTxns = @OutTxns + @InTxns

	Insert Into @MyData(DataType, DI1, DI2, DI3, DI4) 
	Values(1, @LookupTxns, @TotalTxns, @OutTxns, @InTxns)

	---- Get latest txns
	---- Out
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.IntrBkSttlmAmt, 
		a.TxnNo, 
		Format(a.CreDtTm,'yyyy-MM-dd hh:mm:ss tt'), 
		a.TxId, 
		'OUT' 
	From AccountTransfersRequest a where cast(a.CreDtTm as date)=cast(getdate() as date) Order By Id desc 
	--- In
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.SettlementAmount, 
		a.TxnNo, 
		Format(a.ProcDate,'yyyy-MM-dd hh:mm:ss tt'), 
		a.MessageId, 
		'IN' 
	From Transfers a where cast(a.ProcDate as date)=cast(getdate() as date) Order By Id desc

	--- Get summary 
	Select	@LookupTxnsSuccess = Sum(Case a.RStatId when 0 then 1 when 1 then 1 else 0 end) +Sum(Case when (RStatId=2 and a.TxnNo<>a.RMsgId) then 1 else 0 end),
			@LookupTxnsFailed = Sum(Case RStatId when 3 then 1 else 0 end)+Sum(Case when (RStatId=2 and a.TxnNo=a.RMsgId) then 1 else 0 end)  
	From AccountLookUpRequest a Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	  
	Select	@OutTxnsSuccess = Sum(Case RStatId when 100 then 1 else 0 end)+Sum(Case RStatId when 0 then 1 else 0 end),
			@OutTxnsFailed = Sum(Case RStatId when 200 then 1 when 2 then 1 else 0 end) 
	From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	 
	Select	@InTxnsSuccess = Sum(Case [Status] when 1 then 1 else 0 end),
			@InTxnsFailed = Sum(Case [Status] when 1 then 0 else 1 end) 
	From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)

	set @LookupTxnsSuccess=coalesce(@LookupTxnsSuccess,0);
	set  @LookupTxnsFailed=coalesce(@LookupTxnsFailed,0);
	set  @OutTxnsSuccess=coalesce(@OutTxnsSuccess,0);
	set  @OutTxnsFailed=coalesce(@OutTxnsFailed,0);
	set  @InTxnsSuccess=coalesce(@InTxnsSuccess,0);
	set  @InTxnsFailed=coalesce(@InTxnsFailed,0);
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI4, DT5, DT6) 
	Values(
		3,
		@LookupTxnsSuccess,
        @LookupTxnsFailed,
        @OutTxnsSuccess,
        @OutTxnsFailed,
        @InTxnsSuccess,
        @InTxnsFailed 
	);

    -- Return data
	Select * From @MyData
END
GO


 
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='Reports')
BEGIN
CREATE TABLE dbo.Reports
(
	Id int Identity(1,1) Not null,
	Code int PRIMARY KEY,
	ReportName varchar(100) Unique,
	OrderNo int default(0),
	StatusId int default(0)
)
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 08/06/2021
-- Description:	A store procedure to get items list
-- =============================================
ALTER PROCEDURE  [dbo].[sp_GetListModel]
	@Type int,
	@Code int
AS
BEGIN
	SET NOCOUNT ON;

    If(@Type = 1)
		Select a.UserCode as Value, a.FullNames as Text From Users a --where a.UserStat=1
	Else If(@Type = 2)
		Select a.ProfileCode as Value, a.ProfileName as Text From Profiles a where ProfileStat=1
	Else If(@Type = 10)
		Select a.Code as Value, a.ReportName as Text From Reports a where a.StatusId=1 
	 
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Sp_Reports')
BEGIN
	DROP PROCEDURE dbo.Sp_Reports
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 16-June-2022
-- Description:	A stored procedure Generating Report
-- =============================================
Create PROCEDURE dbo.Sp_Reports
(	
	@Code int,
	@DateFrom date,
	@DateTo date, 
	@MakerId int=0
)
AS
BEGIN
Declare 
	@RespStat int = 0,
	@RespMsg varchar(150) = '';
	
	Declare @MyData as Table(
		Id int identity,
		DataType int,
        DataCat int,
        DT1 varchar(250) default(''),
        DT2 varchar(250) default(''),
        DT3 varchar(250) default(''),
        DT4 varchar(250) default(''),
        DT5 varchar(250) default(''),
        DT6 varchar(250) default(''),
        DT7 varchar(250) default(''),
        DT8 varchar(250) default(''),
        DT9 varchar(250) default(''),
        DT10 varchar(250) default(''),
		DT11 varchar(250) default(''),
		DT12 varchar(250) default(''),
		DT13 varchar(250) default(''),
		DT14 varchar(250) default(''),
		DT15 varchar(250) default(''),
		DT16 varchar(250) default(''),
		DT17 varchar(250) default(''),
		DT18 varchar(250) default(''),
		DT19 varchar(250) default(''),
		DT20 varchar(250) default(''),		 
        DI1 int  default(0),
        DI2 int default(0),
        DI3 int default(0),
        DI4 int default(0),
        DI5 int default(0),
        DI6 int default(0),
        DI7 int default(0),
        DI8 int default(0),
        DI9 int default(0),
        DI10 int default(0),
        DC1 decimal(18,2) default(0),
        DC2 decimal(18,2) default(0),
        DC3 decimal(18,2) default(0),
        DC4 decimal(18,2) default(0),
        DD1 datetime  default(getdate()),
        DD2 datetime  default(getdate()),
		DH1 varchar(250)  default(''),
        DH2 varchar(250)   default(''),
        DH3 varchar(250)  default(''),
        DH4 varchar(250)  default(''),
        DH5 varchar(250)  default(''),
        DH6 varchar(250)  default(''),
        DH7 varchar(250)  default(''),
        DH8 varchar(250)  default(''),
        DH9 varchar(250)  default(''),
        DH10 varchar(250)  default(''),
		DH11 varchar(250)  default(''),
		DH12 varchar(250)  default(''),
		DH13 varchar(250)  default(''),
		DH14 varchar(250)  default(''),
		DH15 varchar(250)  default('')
	)

	BEGIN TRY
		IF(@Code=100)
		Begin
			INSERT INTO @MyData(DataType, DH1, DH2, DH3, DH4, DH5,DH6, DH7,DH8, DH9) 
			VALUES(1,'Txn No','EndToEndId','InstdAgt','Debitor','Creditor','Amount','Ccy','Txn Date','Status');
			 
			INSERT INTO @MyData(DataType, DT1, DT2, DT3, DT4, DT5,DC1, DT6,DD1, DT7) 
			SELECT 2, a.TxnNo,a.EndToEndId,a.InstdAgt,(a.DbtrAcct+' '+ a.DbtrNm),a.CdtrAcct+' '+a.Cdtr as Creditor,a.IntrBkSttlmAmt,a.Ccy,a.CreDtTm,a.RStatDesc 
			FROM AccountTransfersRequest a 
			WHERE a.RStatId=100  and (CAST(a.CreDtTm AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date))
			UNION ALL
			SELECT 2, a.TxnNo,a.EndToEndId,a.InstdAgt,(a.DbtrAcct+' '+ a.DbtrNm),a.CdtrAcct+' '+a.Cdtr as Creditor,a.IntrBkSttlmAmt,a.Ccy,a.CreDtTm,a.RStatDesc 
			FROM AccountTransfersRequestHist a 
			WHERE a.RStatId=100  and (CAST(a.CreDtTm AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date));

			SELECT DataType,DT1, DT2, DT3, DT4, DT5,DC1, DT6,DD1, DT7,DH1, DH2, DH3, DH4, DH5,DH6, DH7,DH8, DH9 from @MyData;
			RETURN;
		End
	 
	END TRY
	BEGIN CATCH	    
		Select 2 as RespStatus, '0 - Error(s) Occurred'  as RespMessage;
		EXEC dbo.SP_RethrowError @MakerId;	
		RETURN;
	END CATCH
END
GO

--CREATE view [dbo].[Vw_Monitoring_Summary]
--as

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_Monitoring_Summary')
BEGIN
	DROP PROCEDURE dbo.SP_Monitoring_Summary
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 27-June-2022
-- Description:	A stored procedure to Monitoring_Summary
-- =============================================
Create PROCEDURE dbo.SP_Monitoring_Summary
(	 
	@DateFrom date,
	@DateTo date, 
	@MakerId int=0
)
AS
BEGIN
	--Declare @MyData as Table
	--(
	--	Id int identity
	--)
	BEGIN TRY
		set @DateFrom=cast(@DateFrom as date);
		set @DateTo=cast(@DateTo as date);
		SELECT cast(a.CreDtTm as date) as TxnDate, count(*)as 'Count', 'Account Lookup' as Type,coalesce(a.RStatDesc,'No Status') as Status 
		FROM AccountLookUpRequest a where cast(a.CreDtTm as date) between @DateFrom and @DateTo group by RStatDesc, cast(CreDtTm as date)
		union all
		SELECT cast(a.CreDtTm as date) as TxnDate, count(*)as 'Count', 'Account Lookup' as Type,coalesce(a.RStatDesc,'No Status') as Status 
		FROM AccountLookUpRequestHist a where cast(a.CreDtTm as date) between @DateFrom and @DateTo group by RStatDesc, cast(CreDtTm as date)
		union all
		SELECT cast(a.CreDtTm as date) as TxnDate, count(*) as 'Count','Outbound Transfers'as Type,coalesce(a.RStatDesc,'No Status')  as Status 
		FROM dbo.AccountTransfersRequest a where cast(a.CreDtTm as date) between @DateFrom and @DateTo group by RStatDesc, cast(CreDtTm as date)
		union all 
		SELECT cast(a.CreDtTm as date) as TxnDate, count(*) as 'Count','Outbound Transfers'as Type,coalesce(a.RStatDesc,'No Status')  as Status 
		FROM dbo.AccountTransfersRequestHist a where cast(a.CreDtTm as date) between @DateFrom and @DateTo group by RStatDesc, cast(CreDtTm as date)
		union all
		SELECT cast(a.ProcDate as date) as TxnDate,COUNT(*)as 'Count', 'Inbound Transfers'as Type, coalesce(a.CBSMessage,'No Status') as Status 
		FROM Transfers a  where cast(a.ProcDate as date) between @DateFrom and @DateTo group by CBSMessage, cast(ProcDate as date)
		union all
		SELECT cast(a.ProcDate as date) as TxnDate,COUNT(*)as 'Count', 'Inbound Transfers'as Type, coalesce(a.CBSMessage,'No Status') as Status 
		FROM TransfersHist a  where cast(a.ProcDate as date) between @DateFrom and @DateTo group by CBSMessage, cast(ProcDate as date)
		 
	END TRY
	BEGIN CATCH	    
		Select 2 as RespStatus, '0 - Error(s) Occurred'  as RespMessage;
		EXEC dbo.SP_RethrowError @MakerId;	
		RETURN;
	END CATCH
 END
 GO

--exec Sp_Reports 100,'2022-06-16','2022-06-16',1

--select * from ErrorLog

 