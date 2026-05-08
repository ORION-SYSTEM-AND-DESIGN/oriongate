

IF NOT EXISTS(SELECT * FROM MC_Groups a WHERE a.TableName='Clients' and IDCol='ClientCode'  and GroupCode=20)
BEGIN
	 INSERT MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat)
	 VALUES(20,1,'Client ','Clients','ClientCode',0)
END
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a WHERE a.TableName='ClientApps' and IDCol='AppCode'  and GroupCode=21)
BEGIN
	 INSERT MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat)
	 VALUES(21,1,'Client Apps ','ClientApps','AppCode',0)
END
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a WHERE a.TableName='ClientCBSSetts' and IDCol='CBSSettCode' and GroupCode=22)
BEGIN
	 INSERT MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat)
	 VALUES(22,1,'Client CBS Settings','ClientCBSSetts','CBSSettCode',0)
END
GO


 
IF NOT EXISTS(SELECT * FROM sys.objects WHERE type = 'SO' AND name='sq_CBSSettCode')
BEGIN
	CREATE SEQUENCE dbo.sq_CBSSettCode
	 AS [int]
	 START WITH 10
	 INCREMENT BY 1
	 MINVALUE 10
	 MAXVALUE 2147483647
	 NO CACHE 
END
GO
 
 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='ClientCBSSetts')
BEGIN
CREATE TABLE dbo.ClientCBSSetts
(
	Id int IDENTITY(1,1)NOT NULL,
	AppCode int Not null CONSTRAINT FK_ClientCBSSett_ClientApps_AppCode FOREIGN KEY (AppCode) REFERENCES ClientApps(AppCode),
	CBSSettCode int not null CONSTRAINT PK_ClientCBSSett_Code PRIMARY KEY (CBSSettCode),
	ClientCode int Not null CONSTRAINT FK_ClientCBSSett_Clients_ClientCode FOREIGN KEY (ClientCode) REFERENCES Clients(ClientCode),
	CBSSettName varchar(50) not null,
	CBSSettEndPoint varchar(1000) default(''),
	CBSSettDescr varchar(1000) default(''),
	CBSSettUsr varchar(50) default(''),
	CBSSettPwd varchar(100) default(''),
	CBSSettCertPath varchar(1000) default(''),
	CBSSettCertPwd varchar(1000) default(''),
	CreDtTm datetime default(getdate()), 
	CreatedBy int default(0) CONSTRAINT FK_ClientCBSSetts_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(UserCode),
	CBSSettStat int default(0)      
)
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSSettAdd')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSSettAdd
END
GO 
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023
-- Description:	Create New CBS Setting
-- =============================================
CREATE PROCEDURE dbo.sp_ClientCBSSettAdd
(	
	@AppCode int,
	@CBSSettName varchar(50),
	@CBSSettEndPoint varchar(1000),
	@CBSSettDescr varchar(1000), 
	@CBSSettUsr varchar(50), 
	@CBSSettPwd varchar(100), 
	@CBSSettCertPath varchar(1000), 
	@CBSSettCertPwd varchar(1000), 
	@CreatedBy int
)
AS
	BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@ClientCode int,@ClientName varchar(100),@ClientStat int,
			@ClientAppName varchar(100),@ClientAppStat int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully';

	BEGIN TRY
		--- Validate
		If Not Exists(Select Id From ClientApps a Where a.AppCode=@AppCode)
		Begin
			Select  1 as RespStatus, 'Invalid client app details!' as RespMessage
			Return
		End	
		Select top 1
			@ClientCode=a.ClientCode,
			@ClientName=b.ClientName,
			@ClientStat=b.ClientStat,
			@ClientAppName=a.AppName,
			@ClientAppStat=a.AppStat
		from ClientApps a,Clients b
		where a.ClientCode=b.ClientCode and a.AppCode=@AppCode;

		If (@ClientCode=0 or @ClientCode is null)
		Begin
			Select  1 as RespStatus, 'Invalid client details!' as RespMessage
			Return
		End	
		If (@ClientStat<>1)
		Begin
			Select  1 as RespStatus, 'Invalid Client Status!' as RespMessage
			Return
		End	
		--If (@ClientAppStat<>1)
		--Begin
		--	Select  1 as RespStatus, 'Invalid Client Apps. Status!' as RespMessage
		--	Return
		--End	
	  
		If (@CBSSettName='' or @CBSSettName is null)
		Begin
			Select  1 as RespStatus, 'Null CBS Setting Name!' as RespMessage
			Return
		End	
		If (@CBSSettEndPoint='' or @CBSSettEndPoint is null)
		Begin
			Select  1 as RespStatus, 'Null CBS Setting EndPoint/URL!' as RespMessage
			Return
		End		 

		If Exists(Select top 1 Id From ClientCBSSetts Where CBSSettName = @CBSSettName)
		Begin
			Select  1 as RespStatus, 'The CBS Setting Name '+ @CBSSettName+' already exists!' as RespMessage
			Return
		End
		If Not Exists(Select Id From Users Where UserCode = @CreatedBy)
		Begin
			Select  1 as RespStatus, 'The user does not exists!' as RespMessage
			Return
		End

		If (@CBSSettDescr='' or @CBSSettDescr is null)
		Begin
			set @CBSSettDescr=@CBSSettName;
		End	
		---- Generate code
		Set @Code = (NEXT VALUE FOR dbo.sq_CBSSettCode);

		--- Create record
		INSERT INTO dbo.ClientCBSSetts(AppCode,CBSSettCode,ClientCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
		Values(@AppCode,@Code,@ClientCode,@CBSSettName,@CBSSettEndPoint,@CBSSettDescr,@CBSSettUsr,@CBSSettPwd,@CBSSettCertPath,@CBSSettCertPwd,@CreatedBy,GETDATE(),0)
		 
		--End Access Menus  
		---- Create MC action
		Declare @ActionData dbo.MCActionDataTable
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 1, 22, @Code, @CreatedBy, 0, @ActionData
		set	@RespStat=0
		set @RespMsg= 'Client CBS Setting  Client  '+@ClientName +' App '+@ClientAppName +'  Saved Pending approval.'; 
		--- Create response
		Select  @RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError @CreatedBy;  
		Select  2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END	 

GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSSettEdit')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSSettEdit
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023
-- Description:	Modify CBS Setting
-- =============================================
Create PROCEDURE dbo.sp_ClientCBSSettEdit
(	
	@CBSSettCode int, 
	@AppCode int,
	@CBSSettName varchar(50),
	@CBSSettEndPoint varchar(1000),
	@CBSSettDescr varchar(1000), 
	@CBSSettUsr varchar(50), 
	@CBSSettPwd varchar(100), 
	@CBSSettCertPath varchar(1000), 
	@CBSSettCertPwd varchar(1000),  
	@CBSSettStat int,
	@CreatedBy int
)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @RespStat INT=0,
			@RespMsg VARCHAR(500)='CBS Setting Saved Pending approval.',
			@OldCBSSettName varchar(50),
			@OldCBSSettEndPoint varchar(1000),
			@OldCBSSettDescr varchar(1000), 
			@OldCBSSettUsr varchar(50), 
			@OldCBSSettPwd varchar(100), 
			@OldCBSSettCertPath varchar(1000), 
			@OldCBSSettCertPwd varchar(1000),
			@OldMaker VARCHAR(100),
			@ClientCode int,@ClientName varchar(100),@ClientStat int,
			@ClientAppName varchar(100),@ClientAppStat int
	
	
	BEGIN TRY
		--Validations 
		If Not Exists(Select Id From ClientApps a Where a.AppCode=@AppCode)
		Begin
			Select  1 as RespStatus, 'Invalid client app details!' as RespMessage
			Return
		End	
		Select top 1
			@ClientCode=a.ClientCode,
			@ClientName=b.ClientName,
			@ClientStat=b.ClientStat,
			@ClientAppName=a.AppName,
			@ClientAppStat=a.AppStat
		from ClientApps a,Clients b
		where a.ClientCode=b.ClientCode and a.AppCode=@AppCode;

		If (@ClientCode=0 or @ClientCode is null)
		Begin
			Select  1 as RespStatus, 'Invalid client details!' as RespMessage
			Return
		End	
		If (@ClientStat<>1)
		Begin
			Select  1 as RespStatus, 'Invalid Client Status!' as RespMessage
			Return
		End	
		--If (@ClientAppStat<>1)
		--Begin
		--	Select  1 as RespStatus, 'Invalid Client Apps. Status!' as RespMessage
		--	Return
		--End	
	  
		If (@CBSSettName='' or @CBSSettName is null)
		Begin
			Select  1 as RespStatus, 'Null CBS Setting Name!' as RespMessage
			Return
		End	
		If (@CBSSettEndPoint='' or @CBSSettEndPoint is null)
		Begin
			Select  1 as RespStatus, 'Null CBS Setting EndPoint/URL!' as RespMessage
			Return
		End		 

		If Exists(Select top 1 Id From ClientCBSSetts a Where CBSSettName = @CBSSettName and a.CBSSettCode<>@CBSSettCode)
		Begin
			Select  1 as RespStatus, 'The CBS Setting Name '+ @CBSSettName+' already exists!' as RespMessage
			Return
		End
		 
		IF NOT EXISTS(SELECT top 1 usercode FROM users WHERE UserCode=@CreatedBy)
		BEGIN
			SELECT 1 RespStatus,'Invalid Maker Id' RespMessage
			RETURN;
		END
		IF NOT EXISTS(SELECT top 1  CBSSettCode FROM ClientCBSSetts WHERE CBSSettCode = @CBSSettCode)
		BEGIN
			SELECT 1 RespStatus,'Invalid CBS Setting' RespMessage
			RETURN;
		END
		--Get the old items
		SELECT top 1
			@OldCBSSettName=coalesce(CBSSettName,''),
			@OldCBSSettEndPoint=coalesce(CBSSettEndPoint,''),
			@OldCBSSettDescr=coalesce(CBSSettDescr,''), 
			@OldCBSSettUsr=coalesce(CBSSettUsr,''), 
			@OldCBSSettPwd=coalesce(CBSSettPwd,''), 
			@OldCBSSettCertPath=coalesce(CBSSettCertPath,''), 
			@OldCBSSettCertPwd=coalesce(CBSSettCertPwd,'')
		FROM ClientCBSSetts a 
		Where a.CBSSettCode=@CBSSettCode;
		 
		DECLARE @ActionData dbo.MCActionDataTable 		 

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('ClientCode','Client Apps.', @ClientCode, @ClientName+' '+@ClientAppName, @OldCBSSettName, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('AppCode','Client Apps.', @AppCode, @ClientName+' '+@ClientAppName, @OldCBSSettName, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		 
		IF(coalesce(@OldCBSSettName,'')<>@CBSSettName)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettName','CBS Setting Name', @CBSSettName, @CBSSettName, @OldCBSSettName, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettEndPoint,'')<>@CBSSettEndPoint)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettEndPoint','CBS Setting EndPoint', @CBSSettEndPoint,@CBSSettEndPoint, @OldCBSSettEndPoint, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettDescr,'')<>@CBSSettDescr)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettDescr','CBS Setting Description', @CBSSettDescr,@CBSSettDescr, @OldCBSSettDescr, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettUsr,'')<>@CBSSettUsr)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettUsr','CBS Setting UserName', @CBSSettUsr,@CBSSettUsr, @OldCBSSettUsr, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettPwd,'')<>@CBSSettPwd)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettPwd','CBS Setting Password',@CBSSettPwd,@CBSSettPwd,@OldCBSSettPwd, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettCertPath,'')<>@CBSSettCertPath)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettCertPath','CBS Cert. Path',@CBSSettCertPath,@CBSSettCertPath,@OldCBSSettCertPath, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		IF(coalesce(@OldCBSSettCertPwd,'')<>@CBSSettCertPwd)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettCertPwd','CBS Cert. Password',@CBSSettCertPwd,@CBSSettCertPwd,@OldCBSSettCertPwd, 'ClientCBSSetts', 'CBSSettCode', @CBSSettCode)
		END
		 
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2,22,@CBSSettCode, @CreatedBy, 0, @ActionData, '', '' 

		SELECT 0 RespStatus,'Client CBS Setting Saved Pending approval.' RespMessage

	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select 2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSSettChangeStat')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSSettChangeStat
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023
-- Description:	Modify CBS Setting Status
-- =============================================
Create PROCEDURE dbo.sp_ClientCBSSettChangeStat
(	
	@CBSSettCode int,
	@Stat int,
	@CreatedBy int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'CBS Setting Saved Pending approval.',
			@UserRole int,
			@CBSSettStat int,
			@CBSSettName varchar(50),
			@SettData1 varchar(150),
			@SettData2 varchar(150),
			@SettData3 varchar(150),
			@SettData4 varchar(150),
			@SettData5 varchar(150),
			@SettData6 varchar(150),
			@SettData7 varchar(150),
			@SettData8 varchar(150);

	BEGIN TRY
		--- Validate
		IF NOT EXISTS(SELECT top 1 usercode FROM users WHERE UserCode=@CreatedBy)
		BEGIN
			SELECT 1 RespStatus,'Invalid Maker Id' RespMessage
			RETURN;
		END
		Select top 1 
		@CBSSettStat =a.CBSSettStat, 
		@CBSSettName =a.CBSSettName 
		From ClientCBSSetts a
		Where CBSSettCode= @CBSSettCode;

		If(@CBSSettStat =0 or @CBSSettStat is null)
		Begin
			Select 1 as RespStatus, 'Invalid CBS Setting!' as RespMessage
			Return
		End

		Select @SettData1 = b.StatName from StatusTypes b
		INNER JOIN ClientCBSSetts a on a.CBSSettStat = b.StatCode and a.CBSSettCode=@CBSSettCode
		Select @SettData2 = b.StatName from StatusTypes b where b.StatCode=@Stat 
		---- Create MC action
		Declare @ActionData dbo.MCActionDataTable;		
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250));

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('CBSSettStat','Status Change', @Stat, @SettData2, @SettData1, 'ClientCBSSetts','CBSSettCode', @CBSSettCode)

		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2, 22, @CBSSettCode, @CreatedBy, 0, @ActionData, '','';		 

		-- Create response 
		Select @RespStat as RespStatus, @RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select 2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSSetts')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSSetts
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023
-- Description:	Load CBS Settings
-- =============================================
Create PROCEDURE dbo.sp_ClientCBSSetts
(		 
	@AppCode int, 
	@CreatedBy int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Loaded Successfully',
			@ClientCode int,@ClientName varchar(100),@ClientStat int,
			@ClientAppName varchar(100),@ClientAppStat int;

	BEGIN TRY
		
		Select top 1
			@ClientCode=a.ClientCode,
			@ClientName=b.ClientName,
			@ClientStat=b.ClientStat,
			@ClientAppName=a.AppName,
			@ClientAppStat=a.AppStat
		from ClientApps a,Clients b
		where a.ClientCode=b.ClientCode and a.AppCode=@AppCode;
		
		 --- Validate
		If (@ClientCode=0 or @ClientCode is null)
		Begin
			Select  1 as RespStatus, 'Invalid client details!' as RespMessage
			Return
		End	
		--Update Client App and CBS sett
		Update ClientApps set AppStat=@ClientStat where ClientCode=@ClientCode;
		Update ClientCBSSetts set CBSSettStat=@ClientStat where ClientCode=@ClientCode;

		If (@ClientStat<>1)
		Begin			
			Select  1 as RespStatus, 'Invalid Client Status!' as RespMessage
			Return
		End	
		 
		If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode)
		Begin
			--Insert Parameters if not exists
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_ACC_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_ACC_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD PARTY ACCOUNT OPENING CALLBACK URL','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_OUT_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_OUT_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_OUT_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_RVS_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_RVS_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_RVS_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_IN_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_IN_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_IN_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_CUST_INFO')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_CUST_INFO','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_CUST_INFO','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_CHECK_STAT')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_CHECK_STAT','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_CHECK_STAT','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_LOGIN_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@ClientCode,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_LOGIN_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_LOGIN_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			--End {arameters ifnot exists  
		End
		SELECT a.Id,a.AppCode,a.ClientCode,a.CBSSettCode,a.CBSSettName,a.CBSSettEndPoint,a.CBSSettDescr,a.CBSSettUsr,a.CBSSettPwd,a.CBSSettCertPath,a.CBSSettCertPwd
		,a.CreDtTm,a.CreatedBy,a.CBSSettStat,
		coalesce((select top 1 c.StatName from StatusTypes c where c.StatCode=a.CBSSettStat),'') as CBSSettStatName,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'') as Maker		
		FROM dbo.ClientCBSSetts a
		Where a.AppCode=@AppCode
		-- Create response 
		Select @RespStat as RespStatus, @RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select 2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'Vw_ClientApps')
BEGIN
	DROP VIEW dbo.Vw_ClientApps
END
GO

Create View Vw_ClientApps
AS
SELECT a.ClientCode,a.ClientName,a.EMail,a.Contacts,a.PAddress,b.AppCode,b.AppName,b.AppId,b.AppKey,b.Salt,a.CreateDate,
a.ClientStat,
coalesce((select top 1 s.StatName from StatusTypes s where s.StatCode=a.ClientStat),'Unknown') as ClientStatName,
b.AppStat,
coalesce((select top 1 s.StatName from StatusTypes s where s.StatCode=b.AppStat),'Unknown') as AppStatName,
a.CreatedBy,coalesce((Select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'Unknown') as Maker
FROM Clients a, ClientApps b
Where a.ClientCode=b.ClientCode  
GO

    
-- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to perform maker checker action
-- =============================================
ALTER PROCEDURE [dbo].[sp_MCTakeAction]
	@ActionCode int,
	@UserCode int,
	@MCAction int,--- 1-Approve, 0-Reject
	@Reason varchar(200)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = '',
			@UserRole int,
			@GroupCode int,
			@ItemCode int,
			@ActionType int,
			@ActionID int,
			@CreatedBy int,
			@ResultAction int = 0,
			@RowIndex int = 1,
			@LastRow int = 0,
			@ActionSql varchar(1000),
			@ExtraData1 varchar(200),
			@ExtraData2 varchar(200),
			@ExtraData3 varchar(200),
			@ExtraData4 varchar(200),
			@SendMessage varchar(max) = '',
			@MessageTitle varchar(150),
			@SettData1 varchar(150),
			@SettData2 varchar(150),
			@SettData3 varchar(500),
			@SettData4 varchar(150),
			@SettData5 varchar(max),
			@SettData6 varchar(150),
			@SettData7 varchar(150),
			@SettData8 varchar(150)

    BEGIN TRY
		---- Get action details
		Select	@GroupCode = a.GroupCode, 
				@ItemCode = a.ItemCode,	
				@CreatedBy = a.CreatedBy,			
				@UserRole = b.RoleCode,
				@ActionType = a.TypeCode,
				@ActionID = a.ActionID,
				@ExtraData1 = a.ExtraData1,
				@ExtraData2 = a.ExtraData2,
				@ExtraData3 = a.ExtraData3
		From MC_Actions a 
		Inner Join MC_Groups b on a.GroupCode = b.GroupCode
		where a.ActionCode = @ActionCode

		If(@GroupCode Is Null)
		Begin
			Select  1 as RespStatus, 'Invalid maker checker action!' as RespMessage
			Return
		End

		If Exists(Select a.Id From Users a Where a.UserCode = @UserCode  and a.UserCode= @CreatedBy)
		Begin
			Select  1 as RespStatus, 'You cannot perform this action!' as RespMessage
			Return
		End

		---- Reject or Approve
		If(@MCAction = 0)
		Begin
			--- ====> Reject
			Update MC_Actions Set ActionStat = 2 , Remarks = @Reason, ActionBy = @UserCode, ActionTime = GETDATE() 
			Where ActionCode = @ActionCode

			-- Delete if rejected
			If(@ActionType =1)
			Begin
				If(@GroupCode = 10)
				Begin
					--Profile and Acess
					Delete ProfileAccess Where ProfileCode = @ItemCode;
					Delete Profiles  Where ProfileCode = @ItemCode;		
				End				 
				If(@GroupCode = 11)
				Begin
					--- Remove users
					Delete From Users Where UserCode = @ItemCode;
				End
				If(@GroupCode =20)
				Begin
					--- Remove   
					DELETE ClientCBSSetts FROM ClientCBSSetts  WHERE ClientCode=@ItemCode;
					Delete From ClientApps Where ClientCode=@ItemCode;
					Delete From Clients Where ClientCode=@ItemCode;
				End
				   
			End
		End
		Else
		Begin
			BEGIN TRANSACTION

			--- ====> Approve
			Update MC_Actions Set ActionStat = 1 , ActionBy = @UserCode, ActionTime = GETDATE() Where ActionCode = @ActionCode
			If(@GroupCode = 10)
			Begin
				-- ====> update user groups
				If(@ActionType = 1)
				Begin
					--- Update profile
					Update Profiles Set ProfileStat = 1 Where ProfileCode = @ItemCode
				End		
			End
			Else If(@GroupCode = 11)
			Begin
				-- ====> User
				If(@ActionType = 1)
				Begin
					--- Update record
					Update Users Set UserStat = 1 Where UserCode = @ItemCode

					Set @ResultAction = 0

					Select @ExtraData3 = FullNames, @SettData6 = Email From Users Where UserCode = @ItemCode
					--declare @Moburl varchar(200)='http://154.117.212.150/Transflow';
					------ Create message
					--Set @SendMessage = '<h3>Dear ' + @ExtraData3 +',</h3>'  +
					--	'You have been created as Transflow user, your login details are as below:<br/><br/>' +
					--	'Username: <strong>' + @ExtraData1 + '</strong><br/>' +
					--	'Password: <strong>' + @ExtraData2 + '</strong><br/><br/>' +
					--	'<p>Use these login details to login your Transflow</p>' +
					--	'<p>Pesaflash Link '+ @Moburl+'</p>' +						
					--	'<p>Regards,<br/>Transflow Team</p>'					

					--Set @MessageTitle = 'You are now a Transflow user!'
					--INSERT INTO dbo.EmailLog(DestEmail,Mailsubject,EmailMessage,EmailDate,
					--Sent,SendEmail,Emailref,CreatedBy,Attempt,Data1)
					--values(@SettData6,@MessageTitle,@SendMessage,getdate(),0,1,@ItemCode,@UserCode,0,'')

				End	
				Else If(@ActionType = 2 and @ActionID = 1)
				Begin	
					---- Password reset
					Set @ResultAction = 0
					Select @ExtraData3 = FullNames, @SettData6 = Email From Users Where UserCode = @ItemCode
					declare @Moburl2 varchar(200)='http://154.117.212.150/Transflow';
					--Set @SendMessage = '<h3>Dear ' + @ExtraData3 +',</h3>'  +
					--	'Your Transflow password has been reset:<br/><br/>' +
					--	'New Password: <strong>' + @ExtraData1 + '</strong><br/><br/>' +
					--	'<p>You will be required to change your password when you login.</p>' +
					--	'<p>Transflow Link '+ @Moburl2+'</p>' +
					--	'<p>Regards,<br/>Transflow Team</p>'					

					--Set @MessageTitle = 'Transflow Password Reset!'
					--INSERT INTO dbo.EmailLog(DestEmail,Mailsubject,EmailMessage,EmailDate,
					--Sent,SendEmail,Emailref,CreatedBy,Attempt,Data1)
					--values(@SettData6,@MessageTitle,@SendMessage,getdate(),0,1,@ItemCode,@UserCode,0,'');

				End
				Else If(@ActionType=2)
				Begin
						Select	@ExtraData1 = Case when  ColName = 'Email' then NewDbVal  else @ExtraData1 End,
								@ExtraData2 = Case when  ColName = 'PhoneNo' then NewDbVal  else @ExtraData2 End,
								@ExtraData3 = Case when  ColName = 'FullNames' then NewDbVal  else @ExtraData3 End,
								@ExtraData4 = Case when  ColName = 'UserCode' then NewDbVal  else @ExtraData4 End
						From MC_ActionData Where ColName In ('Email','PhoneNo','FullNames','UserCode')
						Update Users Set Email= @ExtraData1, PhoneNO= @ExtraData2, FullNames = @ExtraData3 where UserCode= @ExtraData4
				End
			End			 
			
			If(@GroupCode =20)
			Begin
				-- ====> update CLients
				If(@ActionType =1)
				Begin
					--- Update Client
					Update Clients Set ClientStat = 1 Where ClientCode=@ItemCode; 
				End		
			End

			If(@ActionType = 2)
			Begin
				Declare @ActionScripts Table(Id int not null identity, ActionSql varchar(1000))

				--- Create update scripts
				If(@ActionID = 2)
				Begin
					Insert Into @ActionScripts(ActionSql)
					Select	'Update ' + a.TableId + ' Set ' + a.ColID + '=''' + a.NewDbVal + 
							''' Where ' + c.IDCol + '=' + Cast(b.ItemCode as varchar(20)) +
							' and ' + a.ItemCol + '=' + Cast(a.ItemCode as varchar(20))
					From MC_ActionData a
					Inner Join MC_Actions b on a.ActionCode = b.ActionCode
					Inner Join MC_Groups c on b.GroupCode = c.GroupCode
					Where a.ActionCode = @ActionCode 

					 
				End
				Else
				Begin					
					Insert Into @ActionScripts(ActionSql)
					Select 'Update ' + c.TableName + ' Set ' + a.ColID + '=''' + a.NewDbVal + 
							''' Where ' + c.IDCol + '=' + Cast(b.ItemCode as varchar(20))  
					From MC_ActionData a
					Inner Join MC_Actions b on a.ActionCode = b.ActionCode
					Inner Join MC_Groups c on b.GroupCode = c.GroupCode
					Where a.ActionCode = @ActionCode 
				End

				---- Loop through all records
				Select @LastRow = Max(Id) From @ActionScripts
				While (@RowIndex <= @LastRow)
				Begin
					Select @ActionSql = ActionSql From @ActionScripts Where Id = @RowIndex
					print @ActionSql
					-- Excute script
					Exec(@ActionSql)

					--- Next row
					Set @RowIndex = @RowIndex + 1
				End
			End
			
			COMMIT
		End

		If(@ResultAction = 1)
		Begin
			---- Get email settings
			Select	@SettData1 =(CASE WHEN ParamName = 'EMAIL_HOST' THEN ParamValue ELSE @SettData1 END),
					@SettData2 =(CASE WHEN ParamName = 'EMAIL_PORT' THEN ParamValue ELSE @SettData2 END),
					@SettData3 =(CASE WHEN ParamName = 'EMAIL_USING_SSL' THEN ParamValue ELSE @SettData3 END),
					@SettData4 =(CASE WHEN ParamName = 'EMAIL_USER' THEN ParamValue ELSE @SettData4 END),
					@SettData5 =(CASE WHEN ParamName = 'EMAIL_PWD' THEN ParamValue ELSE @SettData5 END)
			From SysParams where ParamName in('EMAIL_HOST','EMAIL_PORT','EMAIL_USING_SSL','EMAIL_USER','EMAIL_PWD')
		End
		  
		-- Create response
		Select	@RespStat as RespStatus, 
				@RespMsg as RespMessage,
				@ResultAction as Data1,
				@SendMessage as Data2,
				@MessageTitle as Data3,
				@SettData1 as Data4,
				@SettData2 as Data5,
				@SettData3 as Data6,
				@SettData4 as Data7,
				@SettData5 as Data8,
				@SettData6 as Data9,
				@SettData7 as Data10,
				@SettData8 as Data11
	END TRY
	BEGIN CATCH
		ROLLBACK
		EXEC dbo.SP_RethrowError @UserCode;	
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select	@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

 

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientChangeStat')
BEGIN
	DROP PROCEDURE dbo.sp_ClientChangeStat
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023 
-- Description:	A stored procedure to change client status
-- =============================================
Create PROCEDURE dbo.sp_ClientChangeStat
(	
	@ClientCode int,
	@Stat int,
	@CreatedBy int
)	
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Client Saved Pending approval.',
			@SettData1 varchar(150),
			@SettData2 varchar(150),
			@SettData3 varchar(150),
			@SettData4 varchar(150),
			@SettData5 varchar(150),
			@SettData6 varchar(150),
			@SettData7 varchar(150),
			@SettData8 varchar(150)

    BEGIN TRY
		--- Validate
		If Not Exists(Select Id From Clients a Where a.ClientCode = @ClientCode)
		Begin
			Select  1 as RespStatus, 'Invalid client details!' as RespMessage
			Return
		End	
		IF NOT EXISTS(SELECT top 1 usercode FROM users WHERE UserCode=@CreatedBy)
		BEGIN
			SELECT 1 RespStatus,'Invalid Maker Id' RespMessage
			RETURN;
		END

		Select @SettData1 = b.StatName,@SettData3=a.ClientName from StatusTypes b
		INNER JOIN Clients a on a.ClientStat = b.StatCode and a.ClientCode=@ClientCode
		Select @SettData2 = b.StatName from StatusTypes b where b.StatCode=@Stat 
		
		---- Create MC action
		Declare @ActionData dbo.MCActionDataTable;		
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250));

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('ClientStat','Client Status Change', @Stat, @SettData2, @SettData1,'Clients','ClientCode', @ClientCode);		 
		
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2, 20, @ClientCode, @CreatedBy,0, @ActionData, @SettData3,'';	
		-- Create response
		Select	@RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select 2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCreate')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCreate
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023  
-- Description:	A stored procedure to create a new client
-- =============================================
CREATE PROCEDURE dbo.sp_ClientCreate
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

			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode)
			Begin
				If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_ACC_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_ACC_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD PARTY ACCOUNT OPENING CALLBACK URL','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_OUT_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_OUT_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_OUT_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_RVS_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_RVS_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_RVS_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_IN_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_IN_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_IN_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_CUST_INFO')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_CUST_INFO','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_CUST_INFO','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_PYMT_CHECK_STAT')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_PYMT_CHECK_STAT','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_PYMT_CHECK_STAT','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			If Not exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.AppCode=@AppCode and CBSSettName='THIRD_PARTY_LOGIN_CALLBACK')
			Begin
				INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
				Values(@AppCode,@Code,(NEXT VALUE FOR dbo.sq_CBSSettCode),'THIRD_PARTY_LOGIN_CALLBACK','http://172.25.2.2:50200/api/v2/rndps/account_management/modifications','THIRD_PARTY_LOGIN_CALLBACK','CLMS','CLMS321','C:\Orion\ECW.pfx','P@$$w0rd',@CreatedBy,GETDATE(),1)
			End
			End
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

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientEdit')
BEGIN
	DROP PROCEDURE dbo.sp_ClientEdit
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023  
-- Description:	A stored procedure to amend client
-- =============================================
CREATE PROCEDURE dbo.sp_ClientEdit
(	
	@ClientCode int,
	@ClientName Varchar(35),
	@EMail Varchar(50),
	@Contacts Varchar(35),
	@PAddress varchar(150),
	@CreatedBy int
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
		@RespStat int = 0,
		@RespMsg varchar(150) = '', 
		@OldClientName Varchar(35),
		@OldEMail Varchar(50),
		@OldContacts Varchar(35),
		@OldPAddress varchar(150)

    BEGIN TRY
		set @ClientName=LTRIM(RTRIM(@ClientName));
		set @EMail=LTRIM(RTRIM(@EMail));
		set @Contacts=LTRIM(RTRIM(@Contacts));
		set @PAddress=LTRIM(RTRIM(@PAddress));
		
		--- Validate
		If Not Exists(Select top 1 Id From Clients a Where a.ClientCode=@ClientCode)
		Begin
			Select  1 as RespStatus, 'Client Not Found!' as RespMessage
			Return
		End 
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
			Select  1 as RespStatus, 'Client Contact(s) Not Provided!' as RespMessage
			Return
		End	
		If (@PAddress='' or @PAddress is null)
		Begin			 
			Select  1 as RespStatus, 'Client Address Not Provided!' as RespMessage
			Return
		End			   
		If Not Exists(Select Id From Users a Where a.UserCode = @CreatedBy)
		Begin
			Select  1 as RespStatus, 'Invalid user details!' as RespMessage
			Return
		End	
		If Exists(Select top 1 Id From Clients a Where ClientName=@ClientName and a.ClientCode<>@ClientCode)
		Begin
			Select  1 as RespStatus, 'Client Name  '+ @ClientName+' already exists!' as RespMessage
			Return
		End

		BEGIN TRANSACTION
		--Get the old items
		SELECT top 1 
			@OldClientName=coalesce(a.ClientName,''),
			@OldEMail=coalesce(a.EMail,''),
			@OldContacts=coalesce(a.Contacts,''),
			@OldPAddress=coalesce(a.PAddress,'')
		FROM Clients a 
		Where a.ClientCode=@ClientCode;
		 
		DECLARE @ActionData dbo.MCActionDataTable 	 

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('ClientCode','Client Code', @ClientCode, @ClientCode, @ClientCode, 'Clients','ClientCode',@ClientCode)
		 
		 
		IF(coalesce(@OldClientName,'')<>@ClientName)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('ClientName','Client Name', @ClientName, @ClientName, @OldClientName, 'Clients','ClientCode',@ClientCode)
		END
		IF(coalesce(@OldEMail,'')<>@EMail)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('Email','Client Email', @EMail, @EMail, @OldEMail, 'Clients','ClientCode',@ClientCode)
		END
		IF(coalesce(@OldContacts,'')<>@Contacts)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('Contacts','Client Contact', @Contacts, @Contacts, @OldContacts, 'Clients','ClientCode',@ClientCode)
		END
		IF(coalesce(@OldPAddress,'')<>@PAddress)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('PAddress','Client Address', @PAddress, @PAddress, @OldPAddress, 'Clients','ClientCode',@ClientCode)
		END		   
		 
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2,20,@ClientCode, @CreatedBy, 0, @ActionData, '', ''
		 

		COMMIT
		-- Create response
		SELECT 0 RespStatus,'Client   '+@ClientName +'-App  Saved Pending approval.' RespMessage
	END TRY
	BEGIN CATCH
		ROLLBACK 
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select	2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSCreate')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSCreate
END
GO
-- ==========================================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023  
-- Description:	A stored procedure to create a new client CBS Sett
-- ================================================================
CREATE PROCEDURE dbo.sp_ClientCBSCreate
(	
	@ClientCode int,
	@AppCode int,
	@CBSSettName varchar(50),
	@CBSSettEndPoint varchar(1000),
	@CBSSettDescr varchar(1000),
	@CBSSettUsr varchar(50),
	@CBSSettPwd varchar(100),
	@CBSSettCertPath varchar(1000),
	@CBSSettCertPwd varchar(1000),
	@CreatedBy int 
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @CBSSettCode int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Pending approval.' 

    BEGIN TRY
		set @CBSSettName=LTRIM(RTRIM(@CBSSettName));
		set @CBSSettEndPoint=LTRIM(RTRIM(@CBSSettEndPoint));
		set @CBSSettDescr=LTRIM(RTRIM(@CBSSettDescr));
		set @CBSSettUsr=LTRIM(RTRIM(@CBSSettUsr));
		set @CBSSettPwd=LTRIM(RTRIM(@CBSSettPwd));
		set @CBSSettCertPath=LTRIM(RTRIM(@CBSSettCertPath));
		set @CBSSettCertPwd=LTRIM(RTRIM(@CBSSettCertPwd));
		--- Validate
		If (@CBSSettName='' or @CBSSettName is null)
		Begin
			Select  1 as RespStatus, 'CBS Setting Parameter Name Not Provided!' as RespMessage
			Return
		End	
		If (@CBSSettEndPoint='' or @CBSSettEndPoint is null)
		Begin
			Select  1 as RespStatus, 'CBS Setting Endpoint Not Provided!' as RespMessage
			Return
		End	
		If (@CBSSettDescr='' or @CBSSettDescr is null)
		Begin
			set @CBSSettDescr=@CBSSettName; 
		End	
		If Not Exists(Select top 1 Id From Clients a Where a.ClientCode=@ClientCode)
		Begin
			Select  1 as RespStatus, 'Client Not Found!' as RespMessage
			Return
		End 
		If Not Exists(Select top 1 Id From ClientApps a Where a.ClientCode=@ClientCode and AppCode=@AppCode)
		Begin
			Select  1 as RespStatus, 'Client App Not Found!' as RespMessage
			Return
		End 
		If exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.ClientCode=@ClientCode and a.AppCode=@AppCode and CBSSettName=@CBSSettName)
		Begin
			Select  1 as RespStatus, 'CBS Parameter '+@CBSSettName+' Already Exists!' as RespMessage
			Return
		End
		If Not Exists(Select Id From Users a Where a.UserCode = @CreatedBy)
		Begin
			Select  1 as RespStatus, 'Invalid user details!' as RespMessage
			Return
		End	
		

		BEGIN TRANSACTION
		---- Generate code
		Set @CBSSettCode = (NEXT VALUE FOR dbo.sq_CBSSettCode) 		 
		INSERT INTO dbo.ClientCBSSetts(AppCode,ClientCode,CBSSettCode,CBSSettName,CBSSettEndPoint,CBSSettDescr,CBSSettUsr,CBSSettPwd,CBSSettCertPath,CBSSettCertPwd,CreatedBy,CreDtTm,CBSSettStat)
		Values(@AppCode,@ClientCode,@CBSSettCode,@CBSSettName,@CBSSettEndPoint,@CBSSettDescr,@CBSSettUsr,@CBSSettPwd,@CBSSettCertPath,@CBSSettCertPwd,@CreatedBy,GETDATE(),0)
		  
		---- Create MC action
		Declare @ActionData dbo.MCActionDataTable
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 1, 22, @CBSSettCode, @CreatedBy, 0, @ActionData
		set	@RespStat=0
		set @RespMsg= 'Client CBS Setting  '+@CBSSettName +'  Saved Pending approval.'; 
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

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ClientCBSEdit')
BEGIN
	DROP PROCEDURE dbo.sp_ClientCBSEdit
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 05-March-2023  
-- Description:	A stored procedure to amend client
-- =============================================
CREATE PROCEDURE dbo.sp_ClientCBSEdit
(	
	@CBSSettCode int,
	@ClientCode int,
	@AppCode int,
	@CBSSettName varchar(50),
	@CBSSettEndPoint varchar(1000),
	@CBSSettDescr varchar(1000),
	@CBSSettUsr varchar(50),
	@CBSSettPwd varchar(100),
	@CBSSettCertPath varchar(1000),
	@CBSSettCertPwd varchar(1000),
	@CreatedBy int 
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
		@RespStat int = 0,
		@RespMsg varchar(150) = '', 
		@OldClientName Varchar(35),
		@OldCBSSettName varchar(50),
		@OldCBSSettEndPoint varchar(1000),
		@OldCBSSettDescr varchar(1000),
		@OldCBSSettUsr varchar(50),
		@OldCBSSettPwd varchar(100),
		@OldCBSSettCertPath varchar(1000),
		@OldCBSSettCertPwd varchar(1000)

    BEGIN TRY
		set @CBSSettName=LTRIM(RTRIM(@CBSSettName));
		set @CBSSettEndPoint=LTRIM(RTRIM(@CBSSettEndPoint));
		set @CBSSettDescr=LTRIM(RTRIM(@CBSSettDescr));
		set @CBSSettUsr=LTRIM(RTRIM(@CBSSettUsr));
		set @CBSSettPwd=LTRIM(RTRIM(@CBSSettPwd));
		set @CBSSettCertPath=LTRIM(RTRIM(@CBSSettCertPath));
		set @CBSSettCertPwd=LTRIM(RTRIM(@CBSSettCertPwd));		
		--- Validate		 
		If Not Exists(Select top 1 Id From Clients a Where a.ClientCode=@ClientCode)
		Begin
			Select  1 as RespStatus, 'Client Not Found!' as RespMessage
			Return
		End 
		If Not Exists(Select top 1 Id From ClientApps a Where a.ClientCode=@ClientCode and AppCode=@AppCode)
		Begin
			Select  1 as RespStatus, 'Client App Not Found!' as RespMessage
			Return
		End 
		If Not Exists(Select top 1 Id From ClientCBSSetts a Where a.ClientCode=@ClientCode and AppCode=@AppCode and CBSSettCode=@CBSSettCode)
		Begin
			Select  1 as RespStatus, 'Client CBS Setting Not Found!' as RespMessage
			Return
		End 

		If exists(Select top 1 a.AppCode from  dbo.ClientCBSSetts a Where a.ClientCode=@ClientCode and a.AppCode=@AppCode and CBSSettName=@CBSSettName and CBSSettCode<>@CBSSettCode)
		Begin
			Select  1 as RespStatus, 'CBS Parameter '+@CBSSettName+' Already Exists!' as RespMessage
			Return
		End
		If (@CBSSettName='' or @CBSSettName is null)
		Begin
			Select  1 as RespStatus, 'CBS Setting Parameter Name Not Provided!' as RespMessage
			Return
		End	
		If (@CBSSettEndPoint='' or @CBSSettEndPoint is null)
		Begin
			Select  1 as RespStatus, 'CBS Setting Endpoint Not Provided!' as RespMessage
			Return
		End	
		If Not Exists(Select Id From Users a Where a.UserCode = @CreatedBy)
		Begin
			Select  1 as RespStatus, 'Invalid user details!' as RespMessage
			Return
		End	

		BEGIN TRANSACTION
		--Get the old items
		SELECT top 1 
			@OldClientName=coalesce(b.ClientName,''),
			@OldCBSSettName=coalesce(a.CBSSettName,''),
			@OldCBSSettEndPoint=coalesce(a.CBSSettEndPoint,''),
			@OldCBSSettDescr=coalesce(a.CBSSettDescr,''),
			@OldCBSSettUsr=coalesce(a.CBSSettUsr,''),
			@OldCBSSettPwd=coalesce(a.CBSSettPwd,''),
			@OldCBSSettCertPath=coalesce(a.CBSSettCertPath,''),
			@OldCBSSettCertPwd=coalesce(a.CBSSettCertPwd,'')
		FROM ClientCBSSetts a, Clients b 
		Where a.ClientCode=b.ClientCode and a.CBSSettCode=@CBSSettCode;
		 
		DECLARE @ActionData dbo.MCActionDataTable 	 

		INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
		VALUES('CBSSettCode','Client CBS Setting Code', @CBSSettCode, @CBSSettCode, @CBSSettCode,'ClientCBSSetts','CBSSettCode',@CBSSettCode)		 
		 
		IF(@OldCBSSettName<>@CBSSettName)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettName','Client CBS Setting Name',@CBSSettName,@CBSSettName,@OldCBSSettName,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END
		IF(@OldCBSSettEndPoint<>@CBSSettEndPoint)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettEndPoint','Client CBS Setting EndPoint', @CBSSettEndPoint, @CBSSettEndPoint, @OldCBSSettEndPoint,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END   
		IF(@OldCBSSettDescr<>@CBSSettDescr)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettDescr','Client CBS Setting Descr', @CBSSettDescr,@CBSSettDescr,@OldCBSSettDescr,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END
		IF(@OldCBSSettUsr<>@CBSSettUsr)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettUsr','Client CBS Setting User', @CBSSettUsr, @CBSSettUsr, @OldCBSSettUsr,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END
		IF(@OldCBSSettPwd<>@CBSSettPwd)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettPwd','Client CBS Setting Password', @CBSSettPwd, @CBSSettPwd, @OldCBSSettPwd,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END
		IF(@OldCBSSettCertPath<>@CBSSettCertPath)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettCertPath','Client CBS Cert. Path', @CBSSettCertPath, @CBSSettCertPath,@OldCBSSettCertPath,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END
		IF(@OldCBSSettCertPwd<>@CBSSettCertPwd)
		BEGIN
			INSERT INTO @ActionData(ColID, ColName, NewDbVal, NewVal, OrgVal, TableId, ItemCol, ItemCode)
			VALUES('CBSSettCertPwd','Client CBS Cert. Password',@CBSSettCertPwd,@CBSSettCertPwd,@OldCBSSettCertPwd,'ClientCBSSetts','CBSSettCode',@CBSSettCode)
		END 
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2,22,@CBSSettCode, @CreatedBy, 0, @ActionData, '', ''	 

		COMMIT
		-- Create response
		SELECT 0 RespStatus,'Client CBS Setting '+@OldClientName +'-'+ @CBSSettName+'  Saved Pending approval.' RespMessage
	END TRY
	BEGIN CATCH
		ROLLBACK 
		EXEC dbo.SP_RethrowError @CreatedBy; 
		Select	2 as RespStatus, ERROR_MESSAGE() as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'Vw_ClientCBSSetts')
BEGIN
	DROP VIEW dbo.Vw_ClientCBSSetts
END
GO

Create View Vw_ClientCBSSetts
AS
SELECT a.Id,a.AppCode,
a.ClientCode,coalesce((select top 1 b.ClientName from Clients b where b.ClientCode=a.ClientCode),'Unknown') as ClientName,
a.CBSSettCode,a.CBSSettName,a.CBSSettEndPoint,a.CBSSettDescr,a.CBSSettUsr,a.CBSSettPwd,a.CBSSettCertPath,a.CBSSettCertPwd
,a.CreDtTm,a.CreatedBy,a.CBSSettStat,
coalesce((select top 1 c.StatName from StatusTypes c where c.StatCode=a.CBSSettStat),'') as CBSSettStatName,
coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'') as Maker		
FROM dbo.ClientCBSSetts a 

GO


 -- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to get maker checker action details
-- =============================================
ALTER PROCEDURE [dbo].[sp_GetMCActionData]
	@AtionCode int,
	@UserCode int
AS
BEGIN
	SET NOCOUNT ON;
	Declare @ActionDataTable Table(
		Id int not null identity,
		ItemType int not null,
		ItemCat int not null default 0,
		Data1 varchar(100) not null,
		Data2 varchar(200),
		Data3 varchar(200),
		Data4 varchar(200),
		Data5 varchar(200)
	)

	Declare @UserRole int,
			@GroupCode int,
			@ItemCode int,
			@ActionId int,
			@CreatedBy int,
			@TypeCode int,
			@CreatedTime datetime,
			@Maker varchar(50),
			@GroupName varchar(50),
			@ActionType varchar(50),
			@Data1 varchar(200),
			@Data2 varchar(200),
			@Data3 varchar(200),
			@Data4 varchar(200),
			@Data5 varchar(200),
			@Data6 varchar(200),
			@Data7 varchar(200),
			@Data8 varchar(200),
			@Data9 varchar(200),
			@Data10 varchar(200),
			@Extra1 varchar(200),
			@Extra2 varchar(200),
			@Extra3 varchar(200)

    Select	@GroupCode = a.GroupCode, 
			@ItemCode = a.ItemCode,
			@CreatedBy = a.CreatedBy,
			@CreatedTime = a.CreateTime,
			@TypeCode = a.TypeCode,
			@ActionId = a.ActionID,
			@UserRole = b.RoleCode,
			@GroupName = b.GroupName,
			@Maker = c.UserName,
			@ActionType = d.TypeName,
			@Extra1 = a.ExtraData1,
			@Extra2 = a.ExtraData2,
			@Extra3 = a.ExtraData3
	From MC_Actions a 
	Inner Join MC_Groups b on a.GroupCode = b.GroupCode
	Inner Join Users c on a.CreatedBy = c.UserCode
	Inner Join MC_ActionTypes d on a.TypeCode = d.TypeCode
	where a.ActionCode = @AtionCode

	If(@GroupCode Is Null)
	Begin
		Select * From @ActionDataTable
		Return
	End

	If Not Exists(Select a.Id From Users a Where a.UserCode <> @CreatedBy)
	Begin
		Select * From @ActionDataTable
		Return
	End

	---- Create header (ItemType: 0)
	Insert Into @ActionDataTable(ItemType, ItemCat, Data1) Values
	(0, 1, Format(Getdate(), 'dd MMM yyyy HH:mm')),
	(0, 2, @ActionType),
	(0, 3, @GroupName),
	(0, 4, @Maker)

	---- Get extra data based on the group
	If(@GroupCode = 10)
	Begin
		--- ===> Profile
		--- Get Profile data
		Select  @Data1 = a.ProfileName,
				@Data2 = a.GroupMail,
				@Data3 = a.Descr,
				@Data5 = (Case a.ProfileStat 
							when 0 then 'INACTIVE'
							when 1 then 'ACTIVE'
							else 'LOCKED'
						  End)
		From Profiles a 
		Where a.ProfileCode = @ItemCode

		If(@TypeCode = 2)
		Begin
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Profile Name', @Data1),
			(1, 'Profile Email', @Data2),
			(1, 'Description', @Data3),
			(1, 'Status', @Data5)
		End
		Else
		Begin	
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Profile Name', @Data1),
			(1, 'Profile Email', @Data2),
			(1, 'Description', @Data3)
		End

	End
	Else If(@GroupCode = 11)
	Begin
		--- ===> User
		--- Get user data
		Select  @Data1 = a.UserName,
				@Data2 = a.FullNames,
				@Data3 = a.PhoneNo,
				@Data4 = a.Email,
				@Data5 = b.ProfileName
		From Users a 
		INNER JOIN Profiles b on b.ProfileCode=a.ProfileCode
		Where a.UserCode = @ItemCode

		If(@TypeCode = 2)
		Begin
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Username', @Data1),
			(1, 'Full Names', @Data2),
			(1, 'Phone No', @Data3),
			(1, 'E-Mail', @Data4),
			(1, 'Profile Name', @Data5)
		End
		Else
		Begin	
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Username', @Data1),
			(1, 'Full Names', @Data2),
			(1, 'Phone No', @Data3),
			(1, 'E-Mail', @Data4),
			(1, 'Profile Name', @Data5)
		End

	End
	Else If(@GroupCode = 12)
			Begin		  
				--- Get Profile Access data
				Select  @Data1 = b.ProfileName,
						@Data2 =c.MenuName,
						@Data3 =(case a.Granted when 1 then 'Yes' else 'No' end),
						@Data4 = coalesce((select k.MenuName from menus k where k.MenuCode=c.ParentId and k.MenuLevel=0),'Unknown Main Menu'),
						@Data5 = ''
				From ProfileAccess a 
				Inner Join Profiles b on a.ProfileCode = b.ProfileCode
				Inner Join Menus c on a.MenuCode = c.MenuCode
				Where a.ProfileAccessCode = @ItemCode

				If(@TypeCode = 2)
				Begin
					-- Add action data
					Insert Into @ActionDataTable(ItemType, Data1, Data2) Values(1, 'Profile Name', @Data1)
					Insert Into @ActionDataTable(ItemType, Data1, Data2) Values(1, 'Main Menu', @Data4)
					Insert Into @ActionDataTable(ItemType, Data1, Data2) Values(1, 'Sub Menu', @Data2)
					--Insert Into @ActionDataTable(ItemType, Data1, Data2) Values(1, 'Granted Access', @Data3)
					if(@ActionId = 2)
					Begin
						Insert Into @ActionDataTable(ItemType, Data1, Data2) Values(1, 'Action', 'Updated settings')
					End
				End
				Else
				Begin	
					-- Add action data
					Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
					(1, 'Profile Name', @Data1),
					(1, 'Main Menu', @Data4),	
					(1, 'Sub Menu', @Data2)
					--(1, 'Phone No', @Data4),
					--(1, 'Profile', @Data5)
				End
			End
	
	--select * from MC_Groups
	If(@GroupCode = 20)
	Begin  
		Select  top 1
			@Data1 = a.ClientName,
			@Data2 = a.EMail, 
			@Data3 = a.PAddress, 
			@Data5 = (Case a.ClientStat when 0 then 'INACTIVE' when 1 then 'ACTIVE' else 'LOCKED' End)
		From Clients a 
		Where a.ClientCode = @ItemCode;
		If(@TypeCode = 2)
		Begin
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Client Name', @Data1),
			(1, 'Client Email', @Data2),
			(1, 'Client P. Address', @Data3),
			(1, 'Status', @Data5)
		End
		Else
		Begin	
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Client Name', @Data1),
			(1, 'Client Email', @Data2),
			(1, 'Client P. Address', @Data3)
		End
	End
	If(@GroupCode = 22)
	Begin  
		--select * from ClientCBSSetts
		Select  top 1
			@Data1 = b.ClientName,
			@Data2 = a.CBSSettName, 
			@Data3 = a.CBSSettEndPoint, 
			@Data4 = a.CBSSettDescr, 
			@Data5 = a.CBSSettUsr, 
			@Data6 = a.CBSSettCertPath, 			
			@Data7 = (Case a.CBSSettStat when 0 then 'INACTIVE' when 1 then 'ACTIVE' else 'LOCKED' End)
		From  ClientCBSSetts a,Clients b
		Where a.CBSSettCode = @ItemCode and a.ClientCode=b.ClientCode;
		If(@TypeCode = 2)
		Begin
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Client Name', @Data1),
			(1, 'CBS Setting Name', @Data2),
			(1, 'CBS Setting URL', @Data3),
			(1, 'CBS Setting Descr', @Data4),
			(1, 'CBS Setting User', @Data5),
			(1, 'CBS Setting Cert. Path', @Data6),
			(1, 'Status', @Data7)
		End
		Else
		Begin	
			-- Add action data
			Insert Into @ActionDataTable(ItemType, Data1, Data2) Values
			(1, 'Client Name', @Data1),
			(1, 'CBS Setting Name', @Data2),
			(1, 'CBS Setting URL', @Data3),
			(1, 'CBS Setting Descr', @Data4),
			(1, 'CBS Setting User', @Data5),
			(1, 'CBS Setting Cert. Path', @Data6)
		End
	End
	--- Get action data
	Insert Into @ActionDataTable(ItemType, Data1, Data2, Data3)
	Select 2, a.ColName, a.OrgVal, a.NewVal From MC_ActionData a Where a.ActionCode = @AtionCode

	---- Create result
	Select * From @ActionDataTable
END
GO

--exec sp_GetMCActionData 178,3