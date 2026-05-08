 
Create or alter Procedure dbo.Sp_COGE_CallBackSettings
(
	@Requesttype int,
	@MsgId varchar(100),
	@TxnId varchar(100)
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@ClientCode int=0,
			@TxnNo varchar(100)
			--pacs_007_001_09 = 100,//Payment reversal
			--pacs_007_001_10 = 200,//Payment reversal Incoming Transfer Being Reversed
			--pacs_008_001_08 = 300,//Incoming Transfer			
			
			
			 
	BEGIN TRY	 
		IF(@Requesttype=0 or @Requesttype is null)
		Begin
			SELECT 1 as RespStatus, 'RequestType not Provided' as RespMessage; 
			Return;
		End 
		
		If(@Requesttype=400) --pacs_002_001_10 = 400,//Payment Status Report
		Begin	
			select top 1 @ClientCode=a.ClientAppCode from AccountTransfersRequest a where a.TxId=@TxnId;
			IF(@Requesttype=0 or @Requesttype is null)
			Begin
				SELECT 1 as RespStatus, 'Originator Client Code Not found for this '+@TxnId+' ' as RespMessage; 
				Return;
			End 
			SELECT top 1 PYMT_OUT_CALLBACK, CALLBACK_USER, CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE
			FROM ClientApps a
			WHERE a.ClientCode=@ClientCode;
			RETURN;
		End
		If(@Requesttype=500) --acmt_006_001_06 = 500,//Account Modification 
		Begin	
			select top 1 @ClientCode=a.ClientAppCode,@TxnNo=a.TxnNo from AccountModifyRequest a where a.MsgId=@TxnId;
			IF(@Requesttype=0 or @Requesttype is null)
			Begin
				SELECT 1 as RespStatus, 'Originator Client Code Not found for this '+@TxnId+' ' as RespMessage; 
				Return;
			End 
			SELECT  top 1 ACC_AMEND_CALLBACK, CALLBACK_USER, CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE,
			@TxnNo as TxnNo
			FROM ClientApps a
			WHERE a.ClientCode=@ClientCode;
			RETURN;
		End
		If(@Requesttype=600 or @Requesttype=700) 
		Begin	
			--acmt.014.001.02= 600,//Account Opening acmt.014.001.02
			--acmt_011_001_02 = 700,//Account Opening acmt.011.001.02 Reject
			select top 1 @ClientCode=a.ClientAppCode,@TxnNo=a.TxnNo from AccountOpeningRequest a where a.TxnId=@TxnId;
			IF(@Requesttype=0 or @Requesttype is null)
			Begin
				SELECT 1 as RespStatus, 'Originator Client Code Not found for this '+@TxnId+' ' as RespMessage; 
				Return;
			End 
			SELECT  top 1 ACC_OPEN_CALLBACK, CALLBACK_USER, CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE,
			@TxnNo as TxnNo
			FROM ClientApps a
			WHERE a.ClientCode=@ClientCode;
			RETURN;
		End
		

	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError 0;		 	
		Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END

GO


