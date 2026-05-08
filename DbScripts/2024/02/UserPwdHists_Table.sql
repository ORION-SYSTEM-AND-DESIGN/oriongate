
/****** Object:  Table [dbo].[UserPwdHists]    Script Date: 15/02/2024 16:05:59 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserPwdHists]') AND type in (N'U'))
DROP TABLE [dbo].[UserPwdHists]
GO
 
CREATE TABLE [dbo].[UserPwdHists](
	[Id] [int] IDENTITY(1,1) NOT NULL CONSTRAINT [pk_UserPwdHists] PRIMARY KEY,
	[UserCode] [int] NOT NULL,
	[PwdOrder] [int] DEFAULT ((1)),
	[Pwd] [varchar](3000) NOT NULL,
	[CreDtTm] [datetime] DEFAULT (getdate())
)
GO


