 

ALTER View [dbo].[Vw_ClientApps]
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


