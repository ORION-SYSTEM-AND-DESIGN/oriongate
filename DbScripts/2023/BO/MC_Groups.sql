 

IF NOT EXISTS(select * from MC_Groups a where a.GroupCode=20)
Begin
	INSERT INTO MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat)
	VALUES(20,1,'Client-Third Party','Clients','ClientCode',1)
End

IF NOT EXISTS(select * from MC_Groups a where a.GroupCode=21)
Begin
	INSERT INTO MC_Groups(GroupCode,RoleCode,GroupName,TableName,IDCol,Cat)
	VALUES(21,1,'Client -Third Party Apps ','ClientApps','AppCode',1)
End