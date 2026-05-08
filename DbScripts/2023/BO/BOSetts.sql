 
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name = 'BOSetts')
BEGIN
	create table BOSetts
	(
		Id int identity(1,1) Not null,
		BO_ID  Varchar(200) default(''),
		BO_KEY Varchar(200) default(''),
		BO_TOKEN_URL Varchar(200) default(''),
		BO_ACC_LOOKUP_URL Varchar(200) default(''),
		BO_ACC_OPEN_URL Varchar(200) default(''),
		BO_ACC_MODIFY_URL Varchar(200) default(''),
		BO_TXN_CHECK_STAT_URL Varchar(200) default(''),
		BO_ACC_CLOSED_URL Varchar(200) default(''),
		BO_ACC_SUSPEND_URL Varchar(200) default(''),
		BO_ACC_ACTIVATE_URL Varchar(200) default(''),
		BO_ACC_PROXYADD_URL Varchar(200) default(''),
		BO_ACC_PROXYCHANGE_URL Varchar(200) default(''),
		BO_TXN_OUT_SEND_URL  Varchar(200) default(''),
		BO_CALLCODE int default(0)
	)
END
GO

If Not Exists(select * from BOSetts a where a.BO_CALLCODE=100)
Begin
	INSERT dbo.BOSetts(BO_ID,BO_KEY,BO_TOKEN_URL,BO_ACC_LOOKUP_URL,BO_ACC_OPEN_URL,BO_ACC_MODIFY_URL,BO_TXN_CHECK_STAT_URL,BO_ACC_CLOSED_URL,
	BO_ACC_SUSPEND_URL,BO_ACC_ACTIVATE_URL,BO_ACC_PROXYADD_URL,BO_ACC_PROXYCHANGE_URL,BO_TXN_OUT_SEND_URL,BO_CALLCODE ) 
	VALUES 
	('9ab2db5a29644f49bcc1b5ec0552f663',
	'7Ue4mlyY3wPj9OGBuwb3ccYs46xXxJ+CgH9G/MafIRA=',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/auth',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountLookUpByAccountRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountOpeningRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountModifyRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountTransferCheckStatusRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountClosingRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountModifySuspendRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountModifyReactivateRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountModifyAddProxyIdRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountModifyUpdateProxyIdRequest',
	'http://172.26.105.222:5530/OrionGateSTPA/Operation/AccountTransferRequest',
	100
	)
End 
GO  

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
			@BO_ID = a.BO_ID,
			@BO_KEY = a.BO_KEY ,
			@BO_TOKEN_URL = a.BO_TOKEN_URL,
			@BO_ACC_LOOKUP_URL=a.BO_ACC_LOOKUP_URL,
			@BO_ACC_OPEN_URL =a.BO_ACC_OPEN_URL,
			@BO_ACC_MODIFY_URL =a.BO_ACC_MODIFY_URL,
			@BO_TXN_CHECK_STAT_URL=a.BO_TXN_CHECK_STAT_URL,
			@BO_ACC_CLOSED_URL= a.BO_ACC_CLOSED_URL,
			@BO_ACC_SUSPEND_URL= a.BO_ACC_SUSPEND_URL,
			@BO_ACC_ACTIVATE_URL=a.BO_ACC_ACTIVATE_URL,
			@BO_ACC_PROXYADD_URL= a.BO_ACC_PROXYADD_URL,
			@BO_ACC_PROXYCHANGE_URL=a.BO_ACC_PROXYCHANGE_URL,
			@BO_TXN_OUT_SEND_URL=a.BO_TXN_OUT_SEND_URL
		FROM BOSetts a 
		WHERE a.BO_CALLCODE=100;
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


