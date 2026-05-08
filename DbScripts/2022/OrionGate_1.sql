 IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='MC_Groups')
BEGIN 
	 CREATE TABLE [dbo].[MC_Groups]
	(
		[Id] [int] IDENTITY(1,1) NOT NULL CONSTRAINT [pk_MC_Groups] PRIMARY KEY,
		[GroupCode] [int] NOT NULL CONSTRAINT [uk_MC_Groups_GroupCode] UNIQUE,
		[RoleCode] [int] NOT NULL,
		[GroupName] [varchar](30) NOT NULL,
		[TableName] [varchar](50) NOT NULL,
		[IDCol] [varchar](50) NOT NULL,
		[Cat] [int] NOT NULL
	)
END
Go
IF NOT EXISTS (SELECT * FROM MC_Groups WHERE GroupCode=10)
BEGIN
	INSERT [dbo].[MC_Groups] ([GroupCode], [RoleCode], [GroupName], [TableName], [IDCol], [Cat]) VALUES (10, 1, N'User Profiles', N'Profiles', N'ProfileCode', 1)
END
GO
IF NOT EXISTS (SELECT * FROM MC_Groups WHERE GroupCode=11)
BEGIN
	INSERT [dbo].[MC_Groups] ([GroupCode], [RoleCode], [GroupName], [TableName], [IDCol], [Cat]) VALUES (11, 1, N'Users', N'Users', N'UserCode', 1)
END
GO
IF NOT EXISTS (SELECT * FROM MC_Groups WHERE GroupCode=12)
BEGIN
	INSERT [dbo].[MC_Groups] ([GroupCode], [RoleCode], [GroupName], [TableName], [IDCol], [Cat]) VALUES (12, 1, N'Profile Access Rights', N'ProfileAccess', N'ProfileAccessCode', 1) 
END
GO 


 IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='MC_Actions')
BEGIN 
CREATE TABLE [dbo].[MC_Actions](
	[Id] [int] IDENTITY(1,1) NOT NULL CONSTRAINT [pk_MC_Actions] PRIMARY KEY,
	[ActionCode] [int] NOT NULL CONSTRAINT [uk_MC_Actions_ActionCode] UNIQUE,
	[TypeCode] [int] NOT NULL CONSTRAINT [fk_MC_Actions_TypeCode] FOREIGN KEY([TypeCode]) REFERENCES [dbo].[MC_ActionTypes] ([TypeCode]),
	[GroupCode] [int] NOT NULL CONSTRAINT [fk_MC_Actions_GroupCode] FOREIGN KEY([GroupCode]) REFERENCES [dbo].[MC_Groups] ([GroupCode]),
	[ActionStat] [int] NOT NULL DEFAULT ((0)),
	[ItemCode] [int] NOT NULL DEFAULT ((0)),
	[ActionID] [int] NOT NULL DEFAULT ((0)),
	[CreateTime] [datetime] NOT NULL DEFAULT (getdate()),
	[CreatedBy] [int] NOT NULL DEFAULT ((0)),
	[ActionTime] [datetime] NOT NULL DEFAULT (getdate()),
	[ActionBy] [int] NOT NULL DEFAULT ((0)),
	[Remarks] [varchar](250) NULL,
	[ExtraData1] [varchar](200) NULL,
	[ExtraData2] [varchar](200) NULL,
	[ExtraData3] [varchar](200) NULL,
	[ExtraData4] [varchar](200) NULL
	)
  
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='MC_ActionTypes')
BEGIN 
	CREATE TABLE [dbo].[MC_ActionTypes](
		[Id] [int] IDENTITY(1,1) NOT NULL CONSTRAINT [pk_MC_ActionTypes] PRIMARY KEY ,
		[TypeCode] [int] NOT NULL CONSTRAINT [uk_MC_ActionTypes_TypeCode] UNIQUE,
		[TypeName] [varchar](25) NOT NULL,
		[Supervised] [bit] NOT NULL DEFAULT ((1)) 
		)
END
GO
IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=1)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (1,N'Create', 1)
END
GO

IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=2)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (2,N'Modify', 1)
END
GO 
IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=3)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (3,N'Remove', 1)
END
GO 

IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=4)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (4,N'Approve', 1)
END
GO 
IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=5)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (5,N'Acessed', 1)
END
GO 
IF NOT EXISTS (SELECT * FROM MC_ActionTypes WHERE TypeCode=6)
BEGIN
	INSERT [dbo].[MC_ActionTypes] ([TypeCode], [TypeName], [Supervised]) VALUES (6,N'Access Denied', 1)
END
GO 
IF NOT EXISTS(SELECT * FROM sys.objects WHERE type = 'U' AND name = 'MC_ActionData')
Begin
	 CREATE TABLE [dbo].[MC_ActionData](
	[Id] [int] IDENTITY(1,1) NOT NULL CONSTRAINT [pk_MC_ActionData] PRIMARY KEY,
	[ActionCode] [int] NOT NULL CONSTRAINT [fk_MC_ActionData_ActionCode] FOREIGN KEY([ActionCode])REFERENCES [dbo].[MC_Actions] ([ActionCode]),
	[ColID] [varchar](30) NOT NULL,
	[ColName] [varchar](50) NOT NULL,
	[OrgVal] [varchar](500) NULL,
	[OrgDbVal] [varchar](500) NULL,
	[NewVal] [varchar](500) NULL,
	[NewDbVal] [varchar](500) NOT NULL,
	[TableID] [varchar](30) NOT NULL,
	[ItemCol] [varchar](30) NOT NULL DEFAULT (''),
	[ItemCode] [int] NOT NULL DEFAULT (0)
	)
END
GO


IF NOT EXISTS(SELECT * FROM sys.types WHERE name = 'MCActionDataTable')
Begin
	CREATE TYPE [dbo].[MCActionDataTable] AS TABLE(
		[ColID] [varchar](30) NULL,
		[ColName] [varchar](50) NULL,
		[OrgVal] [varchar](500) NULL,
		[OrgDbVal] [varchar](500) NULL,
		[NewVal] [varchar](500) NULL,
		[NewDbVal] [varchar](500) NULL,
		[TableId] [varchar](30) NULL DEFAULT (''),
		[ItemCol] [varchar](30) NULL DEFAULT (''),
		[ItemCode] [int] NULL DEFAULT ((0))
	)
End
GO
IF EXISTS(SELECT 1 FROM sys.columns WHERE Name='GroupCode' AND Object_ID =Object_ID('Users'))
BEGIN
	IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='ProfileCode' AND Object_ID =Object_ID('Users'))
	BEGIN		  
		EXEC sp_rename 'Users.GroupCode', 'ProfileCode', 'COLUMN';
	END;
END
ELSE
	BEGIN		
		IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='ProfileCode' AND Object_ID =Object_ID('Users'))
		BEGIN		  
			ALTER TABLE Users ALTER COLUMN ProfileCode INT;
		END;
	END
GO
IF NOT EXISTS(SELECT * FROM sys.sequences WHERE name = 'sq_ProfileAccessCode')
Begin
	CREATE SEQUENCE [dbo].[sq_ProfileAccessCode] 
	 AS [int]
	 START WITH 10
	 INCREMENT BY 1
	 MINVALUE 10
	 MAXVALUE 2147483647
	 NO CACHE 
End
GO
IF NOT EXISTS(SELECT * FROM sys.sequences WHERE name = 'sq_ProfileCode')
Begin
	CREATE SEQUENCE [dbo].[sq_ProfileCode] 
	 AS [int]
	 START WITH 10
	 INCREMENT BY 1
	 MINVALUE 10
	 MAXVALUE 2147483647
	 NO CACHE 
END
GO
IF NOT EXISTS(SELECT * FROM sys.sequences WHERE name = 'Sq_AccessRights')
Begin
	CREATE SEQUENCE [dbo].[Sq_AccessRights] 
	 AS [bigint]
	 START WITH 100
	 INCREMENT BY 1
	 MINVALUE 1
	 MAXVALUE 9223372036854775807
	 CACHE 
End
GO
IF NOT EXISTS(SELECT * FROM sys. sequences WHERE name = 'sq_UserCode')
Begin
	CREATE SEQUENCE [dbo].[sq_UserCode] 
	AS [int]
	START WITH 10
	INCREMENT BY 1
	MINVALUE 10
	MAXVALUE 2147483647
	NO CACHE 
End
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='SecParams')
BEGIN 
	DROP TABLE dbo.SecParams 
ENd
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='SecSettings')
BEGIN 
	CREATE TABLE dbo.SecSettings
	(
		Id int IDENTITY(1,1) NOT NULL,
		ItemName varchar(30) NULL CONSTRAINT uk_SecSettings_ItemName UNIQUE ,
		ItemValue varchar(100) NULL,
		Descr varchar(500) NULL default('')
	) 
ENd
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASS_LEN')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('PASS_LEN','6','minimum password length')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASSWORD_EXP_DAYS')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES
	('PASSWORD_EXP_DAYS','30','Password expiry days')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='MIN_PASS_HIST')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('MIN_PASS_HIST','3','Password re use count')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='INVALIDPASS_ATT')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('INVALIDPASS_ATT','3','invalid password attempts')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='USER_LOCK_DAYS')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('USER_LOCK_DAYS','30','User_Lock_Days')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASS_NUM')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('PASS_NUM','1','Password to have atleast a numeric letter')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASS_SCHAR')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('PASS_SCHAR','1','Password to have atleast a special character')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASS_UCAPS')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('PASS_UCAPS','1','Password to have atleast an upper case letter')
END
GO
IF NOT Exists(Select * from SecSettings where ItemName='PASS_SCAPS')
BEGIN
	INSERT SecSettings(ItemName,ItemValue,Descr) VALUES 
	('PASS_SCAPS','1','Password to have atleast a lower case letter')
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UserChangePassword')
BEGIN
	DROP PROCEDURE dbo.sp_UserChangePassword
END
GO
	-- =============================================
	-- Author:		Eliud Ndede
	-- Create date: 03/11/2020
	-- Description:	A stored procedure to change user password
	-- =============================================
Create PROCEDURE [dbo].[sp_UserChangePassword]
(	
	@UserCode int,
	@Pwd varchar(200),
	@Salt varchar(100),
	@RawPwd  varchar(100)
)
AS
	BEGIN
		SET NOCOUNT ON;
		Declare @Code int,
				@RespStat int = 0,
				@RespMsg varchar(150) = 'Password Changed Successfully',
				@PwdValidator varchar(200)='';

		BEGIN TRY
			---- Validate and update
			If Not Exists(Select Id From Users Where UserCode = @UserCode)
			Begin
				Select  1 as RespStatus, 'Invalid user details!' as RespMessage
				Return
			End	
			If (@Pwd='' or @Pwd is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null Password!' as RespMessage
				Return
			End	
			If (@Salt='' or @Salt is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null Password Salt!' as RespMessage
				Return
			End	
			If (@RawPwd='' or @RawPwd is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null Password Salt!' as RespMessage
				Return
			End	
			set @PwdValidator=dbo.fn_UserPwdValidate(@RawPwd);
			If(@PwdValidator<>'1')
			Begin
					Select 1 as RespStatus, @PwdValidator as RespMessage
				RETURN; 
			End
			---- Update user
			Update Users Set ChangePwd = 0, Pwd = @Pwd, Salt = @Salt, PwdChangeDate = GETDATE(), Attempts = 0 Where UserCode = @UserCode		

			---- Create response
			Select  @RespStat as RespStatus, 
					@RespMsg as RespMessage
		END TRY
		BEGIN CATCH
			SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
			Select  @RespStat as RespStatus, @RespMsg as RespMessage
		END CATCH
	END
GO 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UserCreate')
BEGIN
	DROP PROCEDURE dbo.sp_UserCreate
END
GO
-- =============================================
-- Author:		ELIUD N
-- Create date: 03/11/2020
-- Description:	A stored procedure to create a new user
-- =============================================
Create PROCEDURE [dbo].[sp_UserCreate]
(
	@ProfileCode int,
	@Username Varchar(20),
	@FullNames Varchar(35),
	@Email Varchar(50),
	@PhoneNo Varchar(50),
	@Pwd varchar(100),
	@Salt varchar(100),
	@CreatedBy int,
	@RawPwd varchar(50)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'User Created Successfully Pending Approval',
			@ProfileStat int,
			@PwdValidator varchar(200)='';

	BEGIN TRY
		--- Validate
		Select @ProfileStat =a.ProfileStat From Profiles a Where a.ProfileCode = @ProfileCode			 
		If(@ProfileStat <> 1 or @ProfileStat Is Null)
		Begin
			Select  1 as RespStatus, 'Profile currently not active!' as RespMessage
			Return
		End	
		If Exists(Select Id From Users Where UserName = @Username)
		Begin
			Select  1 as RespStatus, 'User with the same name already exists!' as RespMessage
			Return
		End	
		set @PwdValidator=dbo.fn_UserPwdValidate(@RawPwd);
		If(@PwdValidator<>'1')
		Begin
				Select 1 as RespStatus, @PwdValidator as RespMessage
			RETURN; 
		End
		---- Generate code
		Set @Code = (NEXT VALUE FOR dbo.sq_UserCode);
		---- Create record
		Insert Into Users(UserCode,ProfileCode,UserName,FullNames,Email,PhoneNo,Pwd,Salt,UserStat,LastLogin,ChangePwd,CreateDate,CreatedBy,PwdChangeDate,Attempts)
		Values(@Code,@ProfileCode,@Username,@FullNames,@Email,@PhoneNo,@Pwd,@Salt,0,GETDATE(),1,GETDATE(),@CreatedBy,GETDATE(),0);

		---- Create MC action
		Declare @ActionData dbo.MCActionDataTable
		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 1, 11, @Code, @CreatedBy, 0, @ActionData, @Username, @RawPwd

		-- Create response
		Select	@RespStat as RespStatus, 
				@RespMsg as RespMessage
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select	@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END

GO 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UserResetPassword')
BEGIN
	DROP PROCEDURE dbo.sp_UserResetPassword
END
GO
-- =============================================
-- Author:		Eliud Ndede
-- Create date: 03/11/2020
-- Description:	A stored procedure to reset user password
-- =============================================
Create PROCEDURE [dbo].[sp_UserResetPassword]
	@UserCode int,
	@Password varchar(250),
	@Salt varchar(150),
	@NewPass varchar(50),
	@ResetBy int
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150)='User password reset pending approval.',
			@UserRole int,
			@UserStat int,
			@UserName varchar(50),
			@SettData1 varchar(150),
			@SettData2 varchar(150),
			@SettData3 varchar(150),
			@SettData4 varchar(150),
			@SettData5 varchar(150),
			@SettData6 varchar(150),
			@SettData7 varchar(150),
			@SettData8 varchar(150),
			@PwdValidator varchar(200)=''

	Declare @ActionData dbo.MCActionDataTable

	BEGIN TRY
		--- Validate
		Select @UserStat = Id, @UserName = FullNames From Users Where UserCode = @UserCode
		If(@UserStat Is Null)
		Begin
			Select  1 as RespStatus, 'Invalid user!' as RespMessage
			Return
		End	
		If(@Password  Is Null or @Password ='')
		Begin
			Select  1 as RespStatus, 'Invalid/null Password!' as RespMessage
			Return
		End	
		If(@Salt  Is Null or @Salt ='')
			Begin
				Select  1 as RespStatus, 'Invalid/null Password Salt!' as RespMessage
				Return
			End	
		If(@NewPass  Is Null or @NewPass ='')
			Begin
				Select  1 as RespStatus, 'Invalid/null Raw Password!' as RespMessage
				Return
			End	
		set @PwdValidator=dbo.fn_UserPwdValidate(@NewPass);
			If(@PwdValidator<>'1')
			Begin
					Select 1 as RespStatus, @PwdValidator as RespMessage
				RETURN; 
			End
			 
		---- Create MC action 
		Insert Into @ActionData(ColID, ColName, NewDbVal, NewVal, OrgDbVal, OrgVal)	Values
		('Pwd','Password Reset', @Password, 'XXXXX', '', 'XXXXX'),
		('Salt','Password Key', @Salt, 'XXXXX', '', 'XXXXX'),
		('ChangePwd','Change Password', '1', 'True', '', 'False')

		Declare @ResultTable Table(RespStatus int, RespMessage varchar(250))
		Insert Into @ResultTable(RespStatus, RespMessage)
		Exec sp_CreateMCAction 2, 11, @UserCode, @ResetBy, 0, @ActionData, '', '' 

		SELECT 0 RespStatus,'User Password Reset Saved Pending approval.' RespMessage

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select	@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO
 IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'vw_ClientApps')
BEGIN
	DROP View dbo.vw_ClientApps
END
GO  
Create View [dbo].[vw_ClientApps]
as
Select	a.ClientCode,
		a.AppCode,
		a.AppId,
		a.AppName,
		a.CreateDate,
		a.AppStat,
		Case a.AppStat 
			when 0 then 'ACTIVE' 
			Else 'BLOCKED'
		End as AppStatName,
		a.AppKey
From ClientApps a
GO
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersOutgoing')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersOutgoing
END
GO
/*-- =============================================
-- Author      : Eliud Ndede/Patrick
-- Create date : 23-Sept-2021
-- Description : Get Outward Transfer Data by Date Criteria
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_TransfersOutgoing]	
(	
	@FromDate date,
	@ToDate date,
	@SearchText varchar(100)='',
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
		IF(@SearchText='')
		BEGIN
			SELECT
			a.Id,
			a.TxnNo,
			a.MsgId,
			a.CreDtTm as CreDtTm,
			a.InstgAgt as BankId,
			a.InstrId,
			a.EndToEndId,
			a.TxId,
			a.Ccy,
			a.IntrBkSttlmAmt  as Amount 
			,a.DbtrAcct,
			a.CdtrAcct,
			coalesce(a.RStatId,'0') as CbsStat,
			coalesce(a.RMsgId,'') as CBSRef,
			coalesce(a.RStatDesc,'') as CBSMessage,
			coalesce(a.RmtInfStrd,'') as RmtInf,
			'' as Data1,
			'' as Data2,
			'' as Data3,
			'' as Data4,
			'' as Data5,
			'' as Data6
			FROM AccountTransfersRequest a
			WHERE cast(a.CreDtTm as date) between @FromDate and @ToDate order by a.id desc;
		END
		ELSE
		BEGIN
			SELECT
			a.Id,
			a.TxnNo,
			a.MsgId,
			a.CreDtTm as CreDtTm,
			a.InstgAgt as BankId,
			a.InstrId,
			a.EndToEndId,
			a.TxId,
			a.Ccy,
			a.IntrBkSttlmAmt  as Amount 
			,a.DbtrAcct,
			a.CdtrAcct,
			coalesce(a.RStatId,'0') as CbsStat,
			coalesce(a.RMsgId,'') as CBSRef,
			coalesce(a.RStatDesc,'') as CBSMessage,
			coalesce(a.RmtInfStrd,'') as RmtInf,
			'' as Data1,
			'' as Data2,
			'' as Data3,
			'' as Data4,
			'' as Data5,
			'' as Data6
			FROM AccountTransfersRequest a
			WHERE cast(a.CreDtTm as date) between @FromDate and @ToDate order by a.id desc;
		END

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersIncoming')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersIncoming
END
GO
/*-- =============================================
-- Author      : Eliud Ndede/Patrick
-- Create date : 23-Sept-2021
-- Description : Get Inward Transfer Data by Date Criteria
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_TransfersIncoming]	
(	
	@FromDate date,
	@ToDate date,
	@SearchText varchar(100)='',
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
		IF(@SearchText='')
		BEGIN
			SELECT
			a.Id,
			a.TxnNo,
			a.MessageId as MsgId,
			a.CreateDate as CreDtTm,
			a.InstructingAgent as BankId,
			a.InstructionId as InstrId,
			a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,
			a.SettlementCurrency as Ccy,
			cast(a.SettlementAmount as decimal(29,2)) as Amount 
			,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,
			a.[Status] as CbsStat,
			coalesce(a.CBSRef,'') as CBSRef,
			coalesce(a.CBSMessage,'') as CBSMessage,
			coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'' as Data1,
			'' as Data2,
			'' as Data3,
			'' as Data4,
			'' as Data5,
			'' as Data6
			FROM Transfers a
			WHERE cast(a.ProcDate as date) between @FromDate and @ToDate order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT
			a.Id,
			a.TxnNo,
			a.MessageId as MsgId,
			a.CreateDate as CreDtTm,
			a.InstructingAgent as BankId,
			a.InstructionId as InstrId,
			a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,
			a.SettlementCurrency as Ccy,
			cast(a.SettlementAmount as decimal(29,2)) as Amount 
			,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,
			a.[Status] as CbsStat,
			coalesce(a.CBSRef,'') as CBSRef,
			coalesce(a.CBSMessage,'') as CBSMessage,
			coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'' as Data1,
			'' as Data2,
			'' as Data3,
			'' as Data4,
			'' as Data5,
			'' as Data6
			FROM Transfers a
			WHERE cast(a.ProcDate as date) between @FromDate and @ToDate order by a.Id desc;
		END

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go

 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetMySupervisorQueue')
BEGIN
	DROP PROCEDURE dbo.sp_GetMySupervisorQueue
END
GO
-- =============================================
-- Author:		Alex Mugo
-- Create date: 28/10/2021
-- Description:	A stored procedure to get user supervisor queue
-- =============================================
Create PROCEDURE [dbo].[sp_GetMySupervisorQueue]
	@UserCode int,
	@Role int
AS
BEGIN 	 
	--- Get the queue
	Select * From vw_SuperisorQueue Where (Cat =@Role) and CreatedBy <> @UserCode order by CreateTime desc
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetMCActionData')
BEGIN
	DROP PROCEDURE dbo.sp_GetMCActionData
END
GO
 -- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to get maker checker action details
-- =============================================
CREATE PROCEDURE [dbo].[sp_GetMCActionData]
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
	 --- Get action data
	Insert Into @ActionDataTable(ItemType, Data1, Data2, Data3)
	Select 2, a.ColName, a.OrgVal, a.NewVal From MC_ActionData a Where a.ActionCode = @AtionCode

	---- Create result
	Select * From @ActionDataTable
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_MCTakeAction')
BEGIN
	DROP PROCEDURE dbo.sp_MCTakeAction
END
GO
-- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to perform maker checker action
-- =============================================
CREATE PROCEDURE [dbo].[sp_MCTakeAction]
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
					declare @Moburl varchar(200)='http://154.117.212.150/Transflow';
					---- Create message
					Set @SendMessage = '<h3>Dear ' + @ExtraData3 +',</h3>'  +
						'You have been created as Transflow user, your login details are as below:<br/><br/>' +
						'Username: <strong>' + @ExtraData1 + '</strong><br/>' +
						'Password: <strong>' + @ExtraData2 + '</strong><br/><br/>' +
						'<p>Use these login details to login your Transflow</p>' +
						'<p>Pesaflash Link '+ @Moburl+'</p>' +						
						'<p>Regards,<br/>Transflow Team</p>'					

					Set @MessageTitle = 'You are now a Transflow user!'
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
					Set @SendMessage = '<h3>Dear ' + @ExtraData3 +',</h3>'  +
						'Your Transflow password has been reset:<br/><br/>' +
						'New Password: <strong>' + @ExtraData1 + '</strong><br/><br/>' +
						'<p>You will be required to change your password when you login.</p>' +
						'<p>Transflow Link '+ @Moburl2+'</p>' +
						'<p>Regards,<br/>Transflow Team</p>'					

					Set @MessageTitle = 'Transflow Password Reset!'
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
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select	@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO
--delete from MC_ActionData;
--go
--delete from MC_Actions
--go
--delete from MC_Groups
--go
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=10)
Begin
	INSERT dbo.MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat) VALUES 
	(10,1,'User Profiles','Profiles','ProfileCode', 1)
End
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=11)
Begin
	INSERT dbo.MC_Groups(GroupCode, RoleCode, GroupName, TableName, IDCol, Cat) VALUES 
	(11,1,'Users','Users','UserCode',1)
End
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=12)
Begin
	INSERT dbo.MC_Groups(GroupCode, RoleCode, GroupName, TableName, IDCol, Cat) VALUES 
	(12,1,'Profile Access Rights','ProfileAccess','ProfileAccessCode', 1)
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetListModel')
BEGIN
	DROP PROCEDURE dbo.sp_GetListModel
END
GO
 
-- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A store procedure to get items list
-- =============================================
CREATE PROCEDURE  [dbo].[sp_GetListModel]
	@Type int,
	@Code int
AS
BEGIN
	SET NOCOUNT ON;

    If(@Type = 1)
		Select a.UserCode as Value, a.FullNames as Text From Users a --where a.UserStat=1
	Else If(@Type = 2)
		Select a.ProfileCode as Value, a.ProfileName as Text From Profiles a where ProfileStat=1
	 
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Sp_RemoveFromQueue')
BEGIN
	DROP PROCEDURE dbo.Sp_RemoveFromQueue
END
GO 
-- =============================================
-- Author:		Ndede
-- Create date: 11-Feb-2022
-- Description:	A store procedure to remove un-approve record
-- =============================================
CREATE PROCEDURE [dbo].[Sp_RemoveFromQueue]
	@ItemCode int,
	@GroupCode int,
	@Maker int
AS
BEGIN
	SET NOCOUNT ON;
	Declare @RespStat int = 0,
			@RespMsg varchar(150) = ''
	If Not Exists(Select Id From Users Where UserCode = @Maker)
	Begin
		Select  1 as RespStatus, 'Invalid user details!' as RespMessage
		Return
	End
	If NOT EXISTS(Select 1 FROM MC_Groups where GroupCode=@GroupCode)
	Begin
		Select  1 as RespStatus, 'Invalid item!' as RespMessage
		Return
	End
	If NOT EXISTS(Select * FROM MC_Actions where GroupCode=@GroupCode and ItemCode=@ItemCode and TypeCode=1 and CreatedBy=@Maker)
	Begin
		Select  1 as RespStatus, 'Action does not exist or you do not have rights to revoke it!' as RespMessage
		Return
	End
	Begin Try
		If(@GroupCode=10)--Profiles
		Begin
			IF exists(select * from Profiles where ProfileCode = @ItemCode and ProfileStat=0)
			Begin
				Delete from ProfileAccess where ProfileCode = @ItemCode;
				Delete from Profiles where ProfileCode = @ItemCode and ProfileStat=0;
			End
		End
		If(@GroupCode=11)--Users
		Begin
			Delete from Users where UserCode = @ItemCode;
		End		 
		   
		--- ====> Reject
		Update MC_Actions Set ActionStat = 2 , Remarks = 'Removed by the maker', ActionBy = @Maker, ActionTime = GETDATE() 
		Where GroupCode=@GroupCode and ItemCode=@ItemCode and TypeCode=1
        select 0 RespStatus,'Action performed successfully' RespMessage
	End Try
	Begin Catch
		Select @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	End Catch
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='Adt_Trl')
BEGIN 
	CREATE TABLE dbo.Adt_Trl(
		Id int IDENTITY(1,1) NOT NULL,
		UserCode int NULL,
		ActionDescr varchar(max) NULL,
		ModuleId int NULL,
		MdlFunction varchar(50) NULL,
		AuditDate datetime default(getdate()),
		ClntIP varchar(50) NULL,
		Location_ varchar(100) NULL,
		Browser varchar(100) NULL,
		CreatedDate datetime default(getdate())
	)
END
GO
IF EXISTS(SELECT 1 FROM sys.columns WHERE Name='AdtTrlId' AND Object_ID =Object_ID('Adt_Trl'))
BEGIN
	IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='Id' AND Object_ID =Object_ID('Adt_Trl'))
	BEGIN		  
		EXEC sp_rename 'Adt_Trl.AdtTrlId', 'Id', 'COLUMN';
	END;
END
ELSE
	BEGIN		
		IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name='Id' AND Object_ID =Object_ID('Adt_Trl'))
		BEGIN		  
			ALTER TABLE Adt_Trl Add  Id INT IDENTITY(1,1) not null;
		END;
	END
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AuditAdd')
BEGIN
	DROP PROCEDURE dbo.sp_AuditAdd
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 01-Mar-2020
-- Description : Procedure for Inserting Audit Trail
-- ============================================= */
Create PROCEDURE [dbo].[sp_AuditAdd]
(
	@UsrCode int,
	@ActDescr varchar(1000),
	@Modid int,
	@ModFunc varchar(50),
	@ClntIP varchar(50),
	@location varchar(100),
	@Browser varchar(100)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) ='Record Saved Successfully';
	BEGIN TRY
		-- Insert statements for procedure here
		Insert into Adt_Trl(UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser) 
		values(@UsrCode,@ActDescr,@Modid,@ModFunc,GETDATE(), @ClntIP,@location,@Browser);
	END TRY
	BEGIN CATCH  	 	
		set @RespStat= 2;
		set @RespMsg='0 - Error(s) Occurred' + error_message();
	END CATCH
	Select	@RespStat as RespStatus, @RespMsg as RespMessage;
END
GO
 
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Sp_AuditTrails')
BEGIN
	DROP PROCEDURE dbo.Sp_AuditTrails
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 26/05/2019
-- Description:	A stored procedure for Loading Audits
-- =============================================
CREATE PROCEDURE [dbo].[Sp_AuditTrails]
(	
	@DateFrom date,
	@DateTo date,
	@UserCode int=0,
	@ModuleId int,
	@ClientCode int=0,
	@OperatorCode int=0,
	@MakerId int=0
)
AS
BEGIN
Declare 
	@RespStat int = 0,
	@RespMsg varchar(150) = '';
 BEGIN TRY
	 
	 IF(@ModuleId=1)
	 BEGIN
		IF(@UserCode=0)--All
			Begin
				SELECT a.Id,a.Id  as AdtTrlId,a.UserCode,coalesce((select top 1 ma.UserName  from Users ma where a.UserCode=ma.UserCode),'') as UserName,coalesce(a.ActionDescr,'') as ActionDescr,
				a.MdlFunction as ModuleName,coalesce(a.AuditDate,getdate()) as AuditDate,coalesce(a.ClntIP,'127.0.0.0') as IPAddress,coalesce(a.Browser,'') as Browser,a.Location_,'' as OperatorName,'' as ClientName
				FROM dbo.Adt_Trl a
				Where a.ModuleId=1 and  (CAST(a.AuditDate AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date));
				RETURN;
			End			
		ELSE
			Begin
				SELECT a.Id,a.Id  as AdtTrlId,a.UserCode,coalesce((select top 1 ma.UserName  from Users ma where a.UserCode=ma.UserCode),'') as UserName,coalesce(a.ActionDescr,'') as ActionDescr,
				a.MdlFunction as ModuleName,coalesce(a.AuditDate,getdate()) as AuditDate,coalesce(a.ClntIP,'127.0.0.0') as IPAddress,coalesce(a.Browser,'') as Browser,a.Location_,'' as OperatorName,'' as ClientName
				FROM dbo.Adt_Trl a
				Where a.ModuleId=1 and a.UserCode=@UserCode and  (CAST(a.AuditDate AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date));
				RETURN;
			End  
		END
	
	 IF(@ModuleId=2)
	 BEGIN
		IF(@OperatorCode=0)--All
			Begin
				SELECT a.Id,a.Id  as AdtTrlId,
				a.UserCode,
				coalesce((select top 1 ma.OperName  from Operators ma where a.UserCode=ma.OperatorCode),'') as OperatorName,
				coalesce(a.ActionDescr,'') as ActionDescr,
				a.MdlFunction as ModuleName,coalesce(a.AuditDate,getdate()) as AuditDate,coalesce(a.ClntIP,'127.0.0.0') as IPAddress,coalesce(a.Browser,'') as Browser,a.Location_,'' as UserName,
				coalesce((select top 1 c.ClientName  from Operators ma,Clients c where a.UserCode=ma.OperatorCode and c.ClientCode=ma.ClientCode),'') as ClientName
				FROM dbo.Adt_Trl a
				Where a.ModuleId=2 and  (CAST(a.AuditDate AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date));
				RETURN;
			End			
		ELSE
			Begin
				SELECT a.Id,a.Id  as AdtTrlId,a.UserCode,coalesce((select top 1 ma.OperName  from Operators ma where a.UserCode=ma.OperatorCode),'') as OperatorName,coalesce(a.ActionDescr,'') as ActionDescr,
				a.MdlFunction as ModuleName,coalesce(a.AuditDate,getdate()) as AuditDate,coalesce(a.ClntIP,'127.0.0.0') as IPAddress,coalesce(a.Browser,'') as Browser,a.Location_,'' as UserName,
				coalesce((select top 1 c.ClientName  from Operators ma,Clients c where a.UserCode=ma.OperatorCode and c.ClientCode=ma.ClientCode),'') as ClientName
				FROM dbo.Adt_Trl a
				Where a.ModuleId=2 and a.UserCode=@OperatorCode and  (CAST(a.AuditDate AS DATE) between cast(@DateFrom as date) AND cast(@DateTo as date));
				RETURN;
			End  
		END
	END TRY
	BEGIN CATCH	    
		Select 2 as RespStatus, '0 - Error(s) Occurred'  as RespMessage 
		RETURN;
	END CATCH
END
 GO
 

IF EXISTS (SELECT * FROM sys.objects WHERE type='FN' and name = 'fn_UserPwdValidate')
BEGIN
	DROP FUNCTION fn_UserPwdValidate
END
GO
 -- =============================================
-- Author:		Eliud Ndede
-- Create date: 09/05/2019
-- Description:	A function to check user password complixity
-- =============================================
Create FUNCTION [dbo].[fn_UserPwdValidate]
(
	@Pwd varchar(100)
)
RETURNS Varchar(250)
AS
BEGIN
	-- Declare variables
	DECLARE @Result varchar(250) = '1',
			@ParamVal varchar(30) = ''

	-- Check legnth
	Select @ParamVal = ItemValue From SecSettings Where ItemName = 'PASS_LEN'
	If(Len(@ParamVal) > 0)
	Begin
		If(Len(@Pwd) < Cast(@ParamVal as int))
			Return 'The password length must be equal to or greater than ' + @ParamVal + '!'
	End

	-- Check require digit
	Set @ParamVal = ''
	Select @ParamVal = ItemValue From SecSettings Where ItemName = 'PASS_NUM'
	If(@ParamVal = '1')
	Begin
		If(PATINDEX('%[0-9]%', @Pwd) = 0)
			Return 'The password require atleast 1 digit!'
	End

	-- Check require lower case
	Set @ParamVal = ''
	Select @ParamVal =ItemValue From SecSettings Where ItemName = 'PASS_SCAPS'
	If(@ParamVal = '1')
	Begin
		If(PATINDEX('%[abcdefghijklmnopqrstuvwxyz]%', @Pwd COLLATE SQL_Latin1_General_CP1_CS_AS) = 0)
			Return 'The password require atleast 1 lowercase character!'
	End

	-- Check require upper case
	Set @ParamVal = ''
	Select @ParamVal =ItemValue From SecSettings Where ItemName = 'PASS_UCAPS'
	If(@ParamVal = '1')
	Begin
		If(PATINDEX('%[ABCDEFGHIJKLMNOPQRSTUVWXYZ]%', @Pwd COLLATE SQL_Latin1_General_CP1_CS_AS) = 0)
			Return 'The password require atleast 1 uppercase character!'
	End

	-- Check require special character
	Set @ParamVal = ''
	Select @ParamVal =ItemValue From SecSettings Where ItemName = 'PASS_SCHAR'
	If(@ParamVal = '1')
	Begin
		If(PATINDEX('%[!@$%&?#]%', @Pwd) = 0)
			Return 'The password require atleast 1 special character!'
	End

	-- Return result
	Return @Result
END
Go




IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'vw_SuperisorQueue')
BEGIN
	DROP VIEW dbo.vw_SuperisorQueue
END
GO
Create view [dbo].[vw_SuperisorQueue]
as
Select	a.ActionCode,
		a.CreateTime,
		a.CreatedBy,
		b.TypeName as ActionType,
		c.GroupName,
		c.RoleCode,
		d.UserName as Maker,
		c.Cat
From MC_Actions a 
Inner Join MC_ActionTypes b on a.TypeCode = b.TypeCode
Inner Join MC_Groups c on a.GroupCode = c.GroupCode
Inner Join Users d on a.CreatedBy = d.UserCode
Where a.ActionStat = 0
GO

 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetMySupervisorQueue')
BEGIN
	DROP PROCEDURE dbo.sp_GetMySupervisorQueue
END
GO
-- =============================================
-- Author:		Alex Mugo
-- Create date: 28/10/2021
-- Description:	A stored procedure to get user supervisor queue
-- =============================================
Create PROCEDURE [dbo].[sp_GetMySupervisorQueue]
	@UserCode int,
	@Role int
AS
BEGIN 	 
	--- Get the queue
	Select * From vw_SuperisorQueue Where (Cat =@Role) and CreatedBy <> @UserCode order by CreateTime desc
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetMCActionData')
BEGIN
	DROP PROCEDURE dbo.sp_GetMCActionData
END
GO
 -- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to get maker checker action details
-- =============================================
CREATE PROCEDURE [dbo].[sp_GetMCActionData]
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
	 --- Get action data
	Insert Into @ActionDataTable(ItemType, Data1, Data2, Data3)
	Select 2, a.ColName, a.OrgVal, a.NewVal From MC_ActionData a Where a.ActionCode = @AtionCode

	---- Create result
	Select * From @ActionDataTable
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_MCTakeAction')
BEGIN
	DROP PROCEDURE dbo.sp_MCTakeAction
END
GO
-- =============================================
-- Author:		Alex Mugo
-- Create date: 08/06/2021
-- Description:	A stored procedure to perform maker checker action
-- =============================================
CREATE PROCEDURE [dbo].[sp_MCTakeAction]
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
delete from MC_ActionData WHERE ActionCode NOT IN (SELECT a.ActionCode from MC_Actions  a where ActionStat=0);
go
delete from MC_Actions where ActionStat=0;
go
--delete from MC_Groups
--go
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=10)
Begin
	INSERT dbo.MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat) VALUES 
	(10,1,'User Profiles','Profiles','ProfileCode', 1)
End
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=11)
Begin
	INSERT dbo.MC_Groups(GroupCode, RoleCode, GroupName, TableName, IDCol, Cat) VALUES 
	(11,1,'Users','Users','UserCode',1)
End
GO
IF NOT EXISTS(SELECT * FROM MC_Groups a where a.GroupCode=12)
Begin
	INSERT dbo.MC_Groups(GroupCode, RoleCode, GroupName, TableName, IDCol, Cat) VALUES 
	(12,1,'Profile Access Rights','ProfileAccess','ProfileAccessCode', 1)
End
GO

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
CREATE PROCEDURE  [dbo].[sp_GetListModel]
	@Type int,
	@Code int
AS
BEGIN
	SET NOCOUNT ON;

    If(@Type = 1)
		Select a.UserCode as Value, a.FullNames as Text From Users a --where a.UserStat=1
	Else If(@Type = 2)
		Select a.ProfileCode as Value, a.ProfileName as Text From Profiles a where ProfileStat=1
	--Else If(@Type = 3)
	--	Select a.CurrencyCode as Value, a.CurrencyName as Text From Currencies a 
	--Else If(@Type = 4)
	--	Select a.ChannelCode as Value, a.ChannelName as Text From Channels a where a.ChannelStat=1
	 
END
GO
  

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='StatusTypes')
BEGIN 
	CREATE TABLE dbo.StatusTypes
	(
		Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
		StatCode int NOT NULL CONSTRAINT uk_StatusTypes_StatCode UNIQUE,
		StatName varchar(25) NOT NULL 
	)
END
GO
If Not Exists(select * from StatusTypes a where a.StatCode=0)
Begin
	INSERT dbo.StatusTypes(StatCode,StatName) VALUES (0,'Created')
End
GO
If Not Exists(select * from StatusTypes a where a.StatCode=1)
Begin
	INSERT dbo.StatusTypes(StatCode,StatName) VALUES (1,'Active')
End
GO
If Not Exists(select * from StatusTypes a where a.StatCode=2)
Begin
	INSERT dbo.StatusTypes(StatCode,StatName) VALUES (2,'Locked')
End
GO
If Not Exists(select * from StatusTypes a where a.StatCode=3)
Begin
	INSERT dbo.StatusTypes(StatCode,StatName) VALUES (3,'Disabled')
End
GO  
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_ProfileAccessRight')
BEGIN
	DROP PROCEDURE dbo.SP_ProfileAccessRight
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 11-Feb-2022
-- Description:	A store procedure to synchronize Access Rights
-- =============================================
CREATE Procedure [dbo].[SP_ProfileAccessRight]
(
	@ProfileCode int
)
AS
BEGIN	
		Declare @CreatedBy int=0;
		--Select Profile make
		select top 1  @CreatedBy=coalesce(a.CreatedBy,0) from Profiles a where a.ProfileCode=@ProfileCode
		--Clean Menus Table
		Delete from ProfileAccess  where menucode not in (select distinct a.MenuCode from menus a where a.StatusId=1);


		--Insert Access Menus
		Declare @MenuCode int;
		DECLARE Menu_Cursor CURSOR FOR SELECT DISTINCT a.MenuCode from menus a where a.StatusId=1 and a.MenuLevel>0 
		and a.MenuCode not in (select distinct c.MenuCode from ProfileAccess c where c.ProfileCode=@ProfileCode)
		order by MenuCode asc;
		OPEN Menu_Cursor;
		FETCH NEXT FROM Menu_Cursor INTO  @MenuCode;
		WHILE @@FETCH_STATUS = 0   
		BEGIN
			Declare @PACode int;
			Set @PACode = (NEXT VALUE FOR dbo.sq_ProfileAccessCode)	
			Insert ProfileAccess(ProfileAccessCode,MenuCode,ProfileCode,Granted,ProfileAccessStat,CreateDate,CreatedBy)
			values(@PACode,@MenuCode,@ProfileCode,0,1,getdate(),@CreatedBy);
		FETCH NEXT FROM Menu_Cursor INTO @MenuCode;
		END   
		CLOSE Menu_Cursor;
		DEALLOCATE Menu_Cursor;
		--ENd Insert Access Menus
		Select a.Id,c.ProfileAccessCode,
		c.ProfileCode,
		a.MenuCode,
		a.MenuName,
		coalesce((select k.MenuName from menus k where k.MenuCode=a.ParentId and k.MenuLevel=0),'Unknown Main Menu') as ParentName,
		c.Granted, 
		c.CreateDate,
		c.ProfileAccessStat,
		(case when (c.Granted=1 and a.MenuLevel=1) then 'Yes' when (c.Granted=1 and a.MenuLevel=0) then '' else 'No' end) as StatusName,
		a.MenuLevel
		From Menus a
		INNER JOIN ProfileAccess c on c.MenuCode = a.MenuCode and  c.ProfileCode=@ProfileCode and a.MenuLevel>0 and a.StatusId=1
		order by a.ParentId, c.MenuCode asc
	End
GO

Delete from SysParams where ParamName='EMAIL_HOST';
Go
Delete from SysParams where ParamName='EMAIL_PORT';
Go
Delete from SysParams where ParamName='EMAIL_USING_SSL';
Go
Delete from SysParams where ParamName='EMAIL_USER';
Go
Delete from SysParams where ParamName='EMAIL_PWD';
Go
Delete from SysParams where ParamName='ORIONGATE_LOOKUP_ENDPOINT';
Go
Delete from SysParams where ParamName='ORIONGATE_ACCOPEN_ENDPOINT';
Go
Delete from SysParams where ParamName='ORIONGATE_ACCMODIFY_ENDPOINT';
Go
Delete from SysParams where ParamName='ORIONGATE_ACCTRANSFER_ENDPOINT';
Go
Delete from SysParams where ParamName='ORIONGATE_ACCTRANSFERSTAT_ENDPOINT';
Go
Delete from SysParams where ParamName='ORIONGATE_APP_ID';
Go
 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='APISettings')
BEGIN 
	CREATE TABLE dbo.APISettings
	(
		Id int IDENTITY(1,1) NOT NULL,
		EndPointName varchar(100) NULL CONSTRAINT uk_APISettings_EndPointName UNIQUE ,
		EndPointValue varchar(300) NULL default(''),
		EndPointUsr  varchar(300) NULL default(''),
		EndPointPwd  varchar(300) NULL default(''),
		EndPointAuthValue varchar(100) NULL  default(''),
		Descr varchar(500) NULL default(''),		
		MakerId int default(0),
		CreatedDate datetime default(getdate()),
		ModifierId int default(0),
		ModifyDate datetime default(getdate()),
		StatusId int default(0)
	) 
ENd
GO
 

IF NOT Exists(Select * from APISettings where EndPointName='ORIONGATE_LOOKUP_ENDPOINT')
BEGIN
	INSERT INTO dbo.APISettings(EndPointName,EndPointValue,EndPointAuthValue,EndPointUsr,EndPointPwd,Descr,MakerId,CreatedDate,ModifierId,ModifyDate,StatusId)
	VALUES('ORIONGATE_LOOKUP_ENDPOINT','https://localhost/OrionGateSTPA/Operation/AccountLookUpByAccountRequest','https://localhost/OrionGateSTPA/Operation/auth','d513f214b26b4bfe96705e5ff0cde386','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=',
	'ORIONGATE LOOKUP ENDPOINT',0,getdate(),0,getdate(),1);
END
GO
IF NOT Exists(Select * from APISettings where EndPointName='ORIONGATE_ACCOPEN_ENDPOINT')
BEGIN
	INSERT INTO dbo.APISettings(EndPointName,EndPointValue,EndPointAuthValue,EndPointUsr,EndPointPwd,Descr,MakerId,CreatedDate,ModifierId,ModifyDate,StatusId)
	VALUES('ORIONGATE_ACCOPEN_ENDPOINT','https://localhost/OrionGateSTPA/Operation/AccountOpeningRequest','https://localhost/OrionGateSTPA/Operation/auth','d513f214b26b4bfe96705e5ff0cde386','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=',
	'ORIONGATE ACCOUNT OPENING ENDPOINT',0,getdate(),0,getdate(),1);
END
GO
IF NOT Exists(Select * from APISettings where EndPointName='ORIONGATE_ACCMODIFY_ENDPOINT')
BEGIN
	INSERT INTO dbo.APISettings(EndPointName,EndPointValue,EndPointAuthValue,EndPointUsr,EndPointPwd,Descr,MakerId,CreatedDate,ModifierId,ModifyDate,StatusId)
	VALUES('ORIONGATE_ACCMODIFY_ENDPOINT','https://localhost/OrionGateSTPA/Operation/AccountModifyRequest','https://localhost/OrionGateSTPA/Operation/auth','d513f214b26b4bfe96705e5ff0cde386','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=',
	'ORIONGATE_ACCMODIFY_ENDPOINT',0,getdate(),0,getdate(),1);
END
GO
IF NOT Exists(Select * from APISettings where EndPointName='ORIONGATE_ACCTRANSFER_ENDPOINT')
BEGIN
	INSERT INTO dbo.APISettings(EndPointName,EndPointValue,EndPointAuthValue,EndPointUsr,EndPointPwd,Descr,MakerId,CreatedDate,ModifierId,ModifyDate,StatusId)
	VALUES('ORIONGATE_ACCTRANSFER_ENDPOINT','https://localhost/OrionGateSTPA/Operation/AccountTransferRequest','https://localhost/OrionGateSTPA/Operation/auth','d513f214b26b4bfe96705e5ff0cde386','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=',
	'ORIONGATE_ACCTRANSFER_ENDPOINT',0,getdate(),0,getdate(),1);
END
GO
IF NOT Exists(Select * from APISettings where EndPointName='ORIONGATE_ACCTRANSFERSTAT_ENDPOINT')
BEGIN
	INSERT INTO dbo.APISettings(EndPointName,EndPointValue,EndPointAuthValue,EndPointUsr,EndPointPwd,Descr,MakerId,CreatedDate,ModifierId,ModifyDate,StatusId)
	VALUES('ORIONGATE_ACCTRANSFERSTAT_ENDPOINT','https://localhost/OrionGateSTPA/Operation/AccountTransferCheckStatusRequest','https://localhost/OrionGateSTPA/Operation/auth','d513f214b26b4bfe96705e5ff0cde386','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=',
	'ORIONGATE_ACCTRANSFERSTAT_ENDPOINT',0,getdate(),0,getdate(),1);
END
GO 

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'Vw_APISettings')
BEGIN
	DROP VIEW dbo.Vw_APISettings
END
GO
Create View Vw_APISettings
as
SELECT 
	a.Id
	,coalesce(a.EndPointName,'') as EndPointName
	,coalesce(a.EndPointValue,'') as EndPointValue
	,coalesce(a.EndPointAuthValue,'')  as EndPointAuthValue
	,coalesce(a.EndPointUsr,'') as EndPointUsr
	,coalesce(a.EndPointPwd,'')  as EndPointPwd
	,coalesce(a.Descr,'')  as Descr
	,coalesce(a.MakerId,0) as MakerId
	,coalesce((select top 1 c.UserName from Users c where c.UserCode=a.MakerId),cast(a.MakerId as varchar(100))) as Maker
	,coalesce(a.CreatedDate,getdate()) as CreatedDate
	,coalesce(a.ModifierId,0) as ModifierId
	,coalesce((select top 1 c.UserName from Users c where c.UserCode=a.ModifierId),cast(a.ModifierId as varchar(100)))  as Modifier
	,coalesce(a.ModifyDate,getdate()) as ModifyDate
	,coalesce(a.StatusId,0) as StatusId,
	(case StatusId when 1 then 'Active' else 'Not Active' end) as StatusName
FROM dbo.APISettings a
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_APISettingModify')
BEGIN
	DROP PROCEDURE dbo.SP_APISettingModify
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 11-Feb-2022
-- Description:	A store procedure to Modify API Setting
-- =============================================
Create PROCEDURE dbo.SP_APISettingModify (@Id int, @EndPointName varchar(100),@EndPointValue varchar(300),@EndPointAuthValue  varchar(300),@EndPointUsr  varchar(300),@EndPointPwd  varchar(300),@Descr  varchar(100),@MakerId int )
AS
	BEGIN
		SET NOCOUNT ON;
		Declare  @RespStat int = 0,@RespMsg varchar(150) = 'API Setting Updated Successfully';
		BEGIN TRY
			---- Validate and update
			If Not Exists(Select Id From Users Where UserCode = @MakerId)
			Begin
				Select  1 as RespStatus, 'Invalid Maker Id!' as RespMessage
				Return
			End	
			If Not Exists(Select top 1 Id From APISettings Where Id=@Id)
			Begin
				Select  1 as RespStatus, 'Invalid API Setting Not Found!' as RespMessage
				Return
			End	
			If (@EndPointName='' or @EndPointName is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null End Point Name!' as RespMessage
				Return
			End	
			If (@EndPointValue='' or @EndPointValue is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null End Point Value!' as RespMessage
				Return
			End	
			If (@EndPointAuthValue='' or @EndPointAuthValue is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null Authorization End Point Value!' as RespMessage
				Return
			End	
			If (@EndPointUsr='' or @EndPointUsr is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null API Id!' as RespMessage
				Return
			End	
			If (@EndPointPwd='' or @EndPointPwd is null)
			Begin
				Select  1 as RespStatus, 'Invalid/Null API Key!' as RespMessage
				Return
			End				 
			---- Update 
			UPDATE dbo.APISettings
			SET 
				EndPointName=LTRIM(RTRIM(@EndPointName)),
				EndPointValue=LTRIM(RTRIM(@EndPointValue)),
				EndPointAuthValue=LTRIM(RTRIM(@EndPointAuthValue)),
				EndPointUsr=LTRIM(RTRIM(@EndPointUsr)),
				EndPointPwd=LTRIM(RTRIM(@EndPointPwd)),
				Descr=LTRIM(RTRIM(@Descr)),
				MakerId=Case when MakerId< 1 then @MakerId else MakerId End,
				CreatedDate=Case when CreatedDate=null then getdate() else CreatedDate End,
				ModifierId=@MakerId,
				ModifyDate=getdate() 
			WHERE Id=@Id;

			---- Create response
			Select  @RespStat as RespStatus, 
					@RespMsg as RespMessage
		END TRY
		BEGIN CATCH
			EXEC dbo.SP_RethrowError @MakerId;	
			SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
			Select  @RespStat as RespStatus, @RespMsg as RespMessage
		END CATCH
	END
GO 



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccountLookUpData')
BEGIN
	DROP PROCEDURE dbo.sp_AccountLookUpData
END
GO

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
Create PROCEDURE [dbo].[sp_BOAccountLookUpRequests]	
(	
	@FromDate date,
	@ToDate date,
	@SearchText varchar(100)='',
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
		set @SearchText=LTRIM(RTRIM(@SearchText));
		IF(@SearchText='')
		BEGIN
			SELECT
			a.Id
			,a.TxnNo 
			,a.MsgId
			,a.CreDtTm
			,a.ReqTpId
			,a.MobNb
			,a.AcctId
			,a.BankId 
			,a.RMsgId
			,a.RStatId
			,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg
			,a.RespMsg 
			,cast(@FromDate as date) as DateTo
			,cast(@ToDate as date) as DateFrom 
			,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2
			,'' as Data3
			,'' as Data4
			,'' as Data5
			,'' as Data6
			FROM AccountLookUpRequest a
			WHERE cast(a.CreDtTm as date) between @FromDate and @ToDate order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT
			a.Id
			,a.TxnNo 
			,a.MsgId
			,a.CreDtTm
			,a.ReqTpId
			,a.MobNb
			,a.AcctId
			,a.BankId 
			,a.RMsgId
			,a.RStatId
			,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg
			,a.RespMsg 
			,cast(@FromDate as date) as DateTo
			,cast(@ToDate as date) as DateFrom 
			,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2
			,'' as Data3
			,'' as Data4
			,'' as Data5
			,'' as Data6
			FROM AccountLookUpRequest a
			WHERE a.TxnNo like '%' +@SearchText +'%' or a.ReqTpId like '%' +@SearchText +'%'
			or a.AcctId like '%' +@SearchText +'%' or a.MobNb like '%' +@SearchText +'%'
			or a.MsgId like '%' +@SearchText +'%' or a.RStatDesc like '%' +@SearchText +'%'
			and cast(a.CreDtTm as date) between @FromDate and @ToDate order by a.Id desc;
		END 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go
 


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TxnXmlDisplay')
BEGIN
	DROP PROCEDURE dbo.sp_TxnXmlDisplay
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get xml data
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_TxnXmlDisplay]
(	 
	@Id int,
	@actn int=0,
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
			If (@actn=1)--Account Lookup
			Begin
				Select top 1 a.Id, coalesce(a.ReqMsg,'') as ReqMsg,coalesce(a.RespMsg,'') as RespMsg ,@actn as Direction  from AccountLookUpRequest a where a.Id=@Id;
				RETURN;
			End
			If (@actn=2)--Account Lookup
			Begin
				Select top 1 a.Id, coalesce(a.ReqMsg,'') as ReqMsg,coalesce(a.RespMsg,'') as RespMsg ,@actn as Direction  from AccountTransfersRequest a where a.Id=@Id;
				RETURN;
			End
		END	
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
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
Create PROCEDURE [dbo].[sp_BOAccountLookUpRequestByTxnNo]	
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
			SELECT
			a.Id
			,a.TxnNo 
			,a.MsgId
			,a.CreDtTm
			,a.ReqTpId
			,a.MobNb
			,a.AcctId
			,a.BankId 
			,a.RMsgId
			,a.RStatId
			,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg
			,a.RespMsg 
			,a.CreDtTm as DateTo
			,a.CreDtTm as DateFrom 
			,@TxnNo as SearchText
			,'' as Data1
			,'' as Data2
			,'' as Data3
			,'' as Data4
			,'' as Data5
			,'' as Data6
			FROM AccountLookUpRequest a
			WHERE a.TxnNo=@TxnNo order by a.Id desc;
		END	 

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountLookUpAdd')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountLookUpAdd
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountLookUpRequest')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountLookUpRequest
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 02-Mar-2022
-- Description : Process Manual LookUp
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_BOAccountLookUpRequest]	
(
	@txnid varchar(50),
	@acctid varchar(50),
	@isPhone INT=0,
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@Data1 varchar(1000)='',
			@Data2 varchar(1000)='',
			@Data3 varchar(1000)='',
			@Data4 varchar(1000)='',
			@Data5 varchar(1000)='',
			@Data6 varchar(1000)='',
			@Data7 varchar(1000)='',
			@Data8 varchar(1000)='',
			@Data9 varchar(1000)='',
			@Data10 varchar(1000)='',
			@Data11 varchar(1000)='',
			@tsp varchar(1000)='',
			--@EndPointName varchar(100)='',
			--@EndPointValue varchar(100)='',
			--@EndPointUsr varchar(100)='',
			--@EndPointPwd varchar(100)='',
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@PostJson varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='';

    BEGIN TRY
			
			--Get Auth Endpoint and User Id		 
			select top 1 
				@Data1=a.EndPointValue,
				@Data2=a.EndPointAuthValue,
				@Data3=a.EndPointUsr,
				@Data4=a.EndPointPwd				
			from APISettings a 
			where a.EndPointName='ORIONGATE_LOOKUP_ENDPOINT'; 

			 select top 1 
				 @user_id=c.AppName,
				 @src_id=c.ClientCode 
			 from ClientApps c where c.AppId=@Data4;

			Select	
				@Data6 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data6 end,
				@Data7 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data7 end
			FROM SysParams a 
			WHERE a.ParamName In('THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');			 

			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12);
		 
			set @PostJson='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","acctid":"'+ @acctid +'"},
			"hdata": {"ref_no":"'+ @txnid +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';
			IF(@isPhone=1)
			Begin
				set @PostJson='{"tsp":"'+ @timestamp +'",
				"content":{"txnid":"'+ @txnid +'","phoneno":"'+ @acctid +'"},
				"hdata": {"ref_no":"'+ @txnid +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';
			End
			set @Data5=@PostJson;

			 
		---- Create response
		Select  @Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,@Data6 as Data6,@Data7 as Data7,@RespStat as RespStatus,  @RespMsg as RespMessage 
		Return;
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @txnid as Data1,@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO 