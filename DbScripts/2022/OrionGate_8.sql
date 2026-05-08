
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
Create PROCEDURE dbo.sp_GetDBoardData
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
	From AccountTransfersRequest a Order By Id desc 
	--- In
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.SettlementAmount, 
		a.TxnNo, 
		Format(a.ProcDate,'yyyy-MM-dd hh:mm:ss tt'), 
		a.MessageId, 
		'IN' 
	From Transfers a Order By Id desc

	--- Get summary 
	Select	@LookupTxnsSuccess = Sum(Case a.RStatId when 0 then 1 when 1 then 1 else 0 end) +Sum(Case when (RStatId=2 and a.TxnNo<>a.RMsgId) then 1 else 0 end),
			@LookupTxnsFailed = Sum(Case RStatId when 3 then 1 else 0 end)+Sum(Case when (RStatId=2 and a.TxnNo=a.RMsgId) then 1 else 0 end)  
	From AccountLookUpRequest a Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	  
	Select	@OutTxnsSuccess = Sum(Case RStatId when 100 then 1 else 0 end)+Sum(Case RStatId when 0 then 1 else 0 end),
			@OutTxnsFailed = Sum(Case RStatId when 200 then 1 else 0 end) 
	From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	 
	Select	@InTxnsSuccess = Sum(Case [Status] when 1 then 1 else 0 end),
			@InTxnsFailed = Sum(Case [Status] when 2 then 1 else 0 end) 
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

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersRetryData')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersRetryData
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 25-Mar-2022
-- Description:	A stored procedure to Load Data for Retry
-- ============================================= */ 
Create PROCEDURE dbo.sp_TransfersRetryData
(
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@TotalRecord int=0,
			@MsgId varchar(20),
			@EndToEndId varchar(50),
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY
		DECLARE Transfer_Cursor CURSOR FOR SELECT DISTINCT a.MessageId,a.EndToEndId FROM Transfers a where a.RetryCount<3 and a.Status=2 and cast(a.ProcDate as date)=cast(getdate() as date)  GROUP BY a.MessageId,a.EndToEndId;
		OPEN Transfer_Cursor;
		FETCH NEXT FROM Transfer_Cursor INTO  @MsgId,@EndToEndId;
		WHILE @@FETCH_STATUS = 0   
		BEGIN
			If Not exists(Select top 1 a.Id from TransfersRetry a where a.EndToEndId=@EndToEndId)
			Begin
				--Generate Transaction No  
				Declare @TxnNo varchar(20)='';
				Declare @TxnNoTable TABLE  (TxnNo Varchar(20))  
				INSERT INTO @TxnNoTable  
				Exec sp_GenerateTxnNo   
				Select @TxnNo = TxnNo From @TxnNoTable;	
				
				INSERT INTO dbo.TransfersRetry(RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,
				ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,
				RetryMessage,RetryRef,RetryJsonData,RetryRespData,RetryStatus)
				select @TxnNo,a.MessageId,a.TxnNo,a.EndToEndId,getdate(),a.RetryCount, 
				'',0,'','','',
				'','',a.JsonData,'',0
				from Transfers a 
				where a.EndToEndId=@EndToEndId; 
				set @TotalRecord=@TotalRecord+1;
				 
			End
			FETCH NEXT FROM Transfer_Cursor INTO @MsgId,@EndToEndId;
		END   
		CLOSE Transfer_Cursor;
		DEALLOCATE Transfer_Cursor;
		--Get Post Details

		---- Create response
		Select  @RespStat as RespStatus,@RespMsg as RespMessage,@TotalRecord as Data1
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersRetryPost')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersRetryPost
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 09-June-2022
-- Description : Get MTN Posting Data to Repost
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_TransfersRetryPost]
(
	@CreatedBy int=999
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare  
			@THIRD_PARTY_PYMT_IN_CALLBACK varchar(1000)='',
			@THIRD_PARTY_USER varchar(100)='',
			@THIRD_PARTY_PWD varchar(100)='',
			@THIRD_PARTY_CERTPATHPFX varchar(100)='',
			@THIRD_PARTY_CERTPWDPFX varchar(100)='';

			Create Table #Uploads
			(
				Code int,
				Data1 varchar(max),
				Data2 varchar(max),
				Data3 varchar(max),
				Data4 varchar(max),
				Data5 varchar(max),
				Data6 varchar(max),
				Data7 varchar(max),
				RespStat int,
				RespMsg varchar(max) 
			);
    BEGIN TRY
		---- Get posting settings
		Select	@THIRD_PARTY_PYMT_IN_CALLBACK = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @THIRD_PARTY_PYMT_IN_CALLBACK end,
		@THIRD_PARTY_USER = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @THIRD_PARTY_USER end,
		@THIRD_PARTY_PWD = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @THIRD_PARTY_PWD end,
		@THIRD_PARTY_CERTPATHPFX = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @THIRD_PARTY_CERTPATHPFX end,
		@THIRD_PARTY_CERTPWDPFX = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @THIRD_PARTY_CERTPWDPFX end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');			 
		 
		--validation
		IF (@THIRD_PARTY_PYMT_IN_CALLBACK='' or @THIRD_PARTY_PYMT_IN_CALLBACK is null )
		BEGIN 
			 INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,RespStat,RespMsg)
			 values(0,'','','','','','',1,'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained');
			 select * from #Uploads;
			 RETURN;
		END
		IF (@THIRD_PARTY_USER='' or @THIRD_PARTY_USER is null )
		BEGIN 
			 INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
			 values(0,'','','','','','','',1,'Parameter THIRD_PARTY_USER Not Maintained');
			 select * from #Uploads;
			 RETURN;
		END 
		IF (@THIRD_PARTY_PWD='' or @THIRD_PARTY_PWD is null )
		BEGIN 
			 INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
			 values(0,'','','','','','','',1,'Parameter THIRD_PARTY_PWD Not Maintained');
			 select * from #Uploads;
			 RETURN;
		END
		IF (@THIRD_PARTY_CERTPATHPFX='' or @THIRD_PARTY_CERTPATHPFX is null )
		BEGIN			 
			 INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
			 values(0,'','','','','','','',1,'Parameter THIRD_PARTY_CERTPATHPFX Not Maintained');
			 select * from #Uploads;
			 RETURN;
		END 
		IF (@THIRD_PARTY_CERTPWDPFX='' or @THIRD_PARTY_CERTPWDPFX is null )
		BEGIN 
			 INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
			 values(0,'','','','','','','',1,'Parameter THIRD_PARTY_CERTPWDPFX Not Maintained');
			 select * from #Uploads;
			 RETURN;
		END  
		---- Get posting Data
		INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
		SELECT a.Id,
			@THIRD_PARTY_PYMT_IN_CALLBACK,
			@THIRD_PARTY_USER,
			@THIRD_PARTY_PWD,
			@THIRD_PARTY_CERTPATHPFX,
			@THIRD_PARTY_CERTPWDPFX,
			a.RetryJsonData,
			a.EndToEndId,
			0,
			'OK' 
		FROM TransfersRetry a where a.RetryStatus=0 order by a.Id desc ;

		--INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
		--SELECT a.Id,
		--	@THIRD_PARTY_PYMT_IN_CALLBACK,
		--	@THIRD_PARTY_USER,
		--	@THIRD_PARTY_PWD,
		--	@THIRD_PARTY_CERTPATHPFX,
		--	@THIRD_PARTY_CERTPWDPFX,
		--	a.RetryJsonData, 
		--	a.EndToEndId,
		--	0,
		--	'OK' 
		--FROM TransfersRetry a where a.RetryStatus=2 and RetryCount<3 order by a.Id desc
		---Update loaded data status
		update TransfersRetry set RetryStatus=9
		where EndToEndId in (select Data7 from #Uploads);
		---- Create response
		Select * FROM #Uploads;
		RETURN;
				
	END TRY
	BEGIN CATCH 
			
		INSERT INTO #Uploads(Code,Data1,Data2,Data3,Data4,Data5,Data6,Data7,RespStat,RespMsg)
		values(0,'','','','','','','',2,ERROR_MESSAGE());
		EXEC dbo.SP_RethrowError 0;
		select * from #Uploads;
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UpdateRePostingData')
BEGIN
	DROP PROCEDURE dbo.sp_UpdateRePostingData
END
GO 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description:	A stored procedure to update RePost status
-- ============================================= */ 
CREATE PROCEDURE dbo.sp_UpdateRePostingData
(	
	@EndToEndId varchar(50),
	@CBSRef varchar(200),
	@CBSMessage varchar(300),
	@CBSRespData varchar(max)='',
	@Status int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0, 
			@RespMsg varchar(150) = 'Record Saved Successfully' 

    BEGIN TRY
		---- Update record
		--drop  table Test
		--create table Test(EndToEndId  varchar(100), RetryRef varchar(100),RetryMessage varchar(200),RetryStatus int, RetryRespData varchar(max),createddate datetime)
		--insert into Test(EndToEndId,RetryRef,RetryMessage,RetryStatus,RetryRespData,createddate)
		--values(@EndToEndId,@CBSRef,@CBSMessage,@Status,@CBSRespData,getdate());
		If(@Status=1)
		Begin
			Update TransfersRetry 
			set 
				RetryRef = @CBSRef, 
				RetryMessage = @CBSMessage, 
				RetryStatus = @Status,
				RetryRespData=@CBSRespData,
				RetryCount=+1
			Where EndToEndId=@EndToEndId;
		
			Update Transfers 
			set 
				RetryCount =+1,
				Status=@Status 
			where EndToEndId=@EndToEndId
		End
		If(@Status=2)
		Begin
			Update TransfersRetry 
			set 
				RetryRef = @CBSRef, 
				RetryMessage = @CBSMessage, 
				RetryStatus = @Status,
				RetryRespData=@CBSRespData,
				RetryCount=+1
			Where TxnNo=@CBSRef;
		
			Update Transfers 
			set 
				RetryCount =+1
			where TxnNo=@CBSRef;
		End
		If(@Status=3)
		Begin
			Update TransfersRetry 
			set 
				RetryRef = @CBSRef, 
				RetryMessage = @CBSMessage, 
				RetryStatus = @Status,
				RetryRespData=@CBSRespData,
				RetryCount=+1
			Where EndToEndId=@EndToEndId;		
			Update Transfers  set  RetryCount =+1 where EndToEndId=@EndToEndId;
		End
		---- Create response
		Select  @RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError 0;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

