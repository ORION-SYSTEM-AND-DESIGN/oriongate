 
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023  
-- Description:	A stored procedure to create a new client
-- =============================================
CREATE or alter PROCEDURE [dbo].[sp_ClientCreate]
(	
	@ClientName Varchar(35),
	@EMail Varchar(50),
	@Contacts Varchar(35),
	@PAddress varchar(150),
	@CreatedBy int,
	@AppId varchar(50),
	@AppKey varchar(200),
	@Salt varchar(100)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = '',
			@AppCode int

    BEGIN TRY
		set @ClientName=LTRIM(RTRIM(@ClientName));
		set @EMail=LTRIM(RTRIM(@EMail));
		set @Contacts=LTRIM(RTRIM(@Contacts));
		set @PAddress=LTRIM(RTRIM(@PAddress));
		set @AppId=LTRIM(RTRIM(@AppId));
		set @AppKey=LTRIM(RTRIM(@AppKey));
		set @Salt=LTRIM(RTRIM(@Salt));
		--- Validate
		If (@ClientName='' or @ClientName is null)
		Begin
			Select  1 as RespStatus, 'Client Name/App Not Provided!' as RespMessage
			Return
		End	
		If (@EMail='' or @EMail is null)
		Begin
			Select  1 as RespStatus, 'Client Email Not Provided!' as RespMessage
			Return
		End	
		If (@Contacts='' or @Contacts is null)
		Begin
			set @Contacts='000-00000000';
			--Select  1 as RespStatus, 'Client Contact(s) Not Provided!' as RespMessage
			--Return
		End	
		If (@PAddress='' or @PAddress is null)
		Begin
			set @PAddress='000-00000000';
			--Select  1 as RespStatus, 'Client Address Not Provided!' as RespMessage
			--Return
		End	
		If (@AppId='' or @AppId is null)
		Begin
			Select  1 as RespStatus, 'Client App Id Not Created!' as RespMessage
			Return
		End	
		If (@AppKey='' or @AppKey is null)
		Begin
			Select  1 as RespStatus, 'Client App Key Not Created!' as RespMessage
			Return
		End	
		If (@Salt='' or @Salt is null)
		Begin
			Select  1 as RespStatus, 'Client App Salt Not Created!' as RespMessage
			Return
		End	
		If Not Exists(Select Id From Users a Where a.UserCode = @CreatedBy)
		Begin
			Select  1 as RespStatus, 'Invalid user details!' as RespMessage
			Return
		End	
		If Exists(Select Id From Clients a Where LTRIM(RTRIM(a.ClientName))= @ClientName)
		Begin
			Select  1 as RespStatus, 'Client Name '+ @ClientName+' Already Exists!' as RespMessage
			Return
		End 

			BEGIN TRANSACTION
			---- Generate code
			Set @Code = (NEXT VALUE FOR dbo.sq_ClientCode)
			Insert Into Clients(ClientCode,ClientName,EMail,Contacts,PAddress,CreateDate,CreatedBy,ClientStat)
			Values(@Code,@ClientName,@EMail,@Contacts,@PAddress,GETDATE(),@CreatedBy,0)

			---- Generate code
			Set @AppCode = (NEXT VALUE FOR dbo.sq_AppCode)
			Insert Into ClientApps(AppCode, ClientCode,AppName,AppStat,AppId,AppKey,CreateDate,Salt)
			Values(@AppCode,@Code,@ClientName + '-App',0,@AppId,@AppKey,GETDATE(),@Salt)
			 
			---- Create MC action
			Declare @ActionData dbo.MCActionDataTable
			Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
			Insert Into @ResultTable(RespStatus, RespMessage)
			Exec sp_CreateMCAction 1, 20, @Code, @CreatedBy, 0, @ActionData
			set	@RespStat=0
			set @RespMsg= 'Client   '+@ClientName +'-App  Saved Pending approval.'; 
			COMMIT
			-- Create response
			Select	@RespStat as RespStatus,  @RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		ROLLBACK 
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select	2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO


