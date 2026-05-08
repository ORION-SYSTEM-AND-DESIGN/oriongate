
ALTER view [dbo].[vw_Users]
AS
Select	a.UserName,
		a.UserCode,
		a.ProfileCode,
		c.ProfileName,
		a.FullNames,
		a.PhoneNo,
		a.Email,
		a.LastLogin,
		a.CreateDate,
		a.UserStat,
		b.StatName as StatusName,
		d.UserName as Maker,
		a.PwdChangeDate,
		a.ChangePwd,
		coalesce(a.Attempts,0) as Attempts 
From Users a
INNER JOIN StatusTypes b on b.StatCode = a.UserStat
INNER JOIN Profiles c on c.ProfileCode = a.ProfileCode
INNER JOIN Users d on d.UserCode = a.CreatedBy
GO


