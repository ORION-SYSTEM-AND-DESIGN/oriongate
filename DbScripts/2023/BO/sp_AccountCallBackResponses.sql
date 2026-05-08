
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccountCallBackResponses')
BEGIN
	DROP PROCEDURE dbo.sp_AccountCallBackResponses
END
GO  
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-May-2023
-- Description : Get Callbacks
-- ============================================= */ 
Create PROCEDURE dbo.sp_AccountCallBackResponses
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

		SELECT a.Id,a.MsgId,a.MsgType,'' as MsgTypeDesc,a.CreDtTm,a.ResMsg,a.StatuId,a.StatDesc,a.EndToEndId,a.CreDtTm as ArcDtTm
		FROM dbo.AccountCallBackResponse a
		WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT  a.Id,a.MsgId,a.MsgType,'' as MsgTypeDesc,a.CreDtTm,a.ResMsg,a.StatuId,a.StatDesc,a.EndToEndId,a.ArcDtTm
		FROM AccountCallBackResponseHist a 
		WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END

 

