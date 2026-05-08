If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=100)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(100,'Customer Management','#','#','fa fa-user-circle-o',0,100,100,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Customer Management',ActionName='#',Controller='#',IconName='fa fa-user-circle-o'
	WHERE MenuCode=100;
End
GO
If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=101)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(101,'Account Open List','boaccountOpen','acmtOpen','',1,100,101,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Account Open List',ActionName='boaccountOpen',Controller='acmtOpen',StatusId=1 
	WHERE MenuCode=101;
End
GO
If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=102)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(102,'Account Open List2','boaccountopeningrequests','acmtOpen','',1,100,102,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Account Open List2',ActionName='boaccountopeningrequests',Controller='acmtOpen',StatusId=1 
	WHERE MenuCode=102;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=103)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(103,'Account Modify List','boaccountamend','acmtamend','',1,100,103,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Account Modify List',ActionName='boaccountamend',Controller='acmtamend',StatusId=1 
	WHERE MenuCode=103;
End
GO


If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=104)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(104,'Lookup List(BO)','accountlookups','LookUp','',1,100,104,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Lookup List(BO)',ActionName='accountlookups',Controller='LookUp',IconName='',ParentId=100
	WHERE MenuCode=104;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=105)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(105,'Lookup List(API)','accountlookupList','LookUp','',1,100,105,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Lookup List(API)',ActionName='accountlookupList',Controller='LookUp',IconName='',ParentId=100
	WHERE MenuCode=105;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=200)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(200,'Outwards','#','#','fa fa-address-book',0,200,200,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Outwards',ActionName='#',Controller='#',IconName='fa fa-address-book'
	WHERE MenuCode=200;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=201)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(201,'Outward Payment','OutwardPayments','pacs','',1,200,201,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='Outward Payment',ActionName='OutwardPayments',Controller='pacs',IconName=''
	WHERE MenuCode=201;
End
GO
If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=202)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(202,'eKash Out','ekashouttxns','ekash','',1,200,202,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out',ActionName='ekashouttxns',Controller='ekash',IconName=''
	WHERE MenuCode=202;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=203)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(203,'eKash Out Approvals','ekashoutAuthtxns','ekash','',1,200,203,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out Approvals',ActionName='ekashoutAuthtxns',Controller='ekash',IconName=''
	WHERE MenuCode=203;
End
GO

If Not Exists(Select a.MenuCode from Menus a where a.MenuCode=204)
Begin
	INSERT INTO Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId)
	values(204,'eKash Out History','ekashouttxnhist','ekash','',1,200,204,1);
End
ELSE
Begin
	UPDATE Menus SET MenuName='eKash Out History',ActionName='ekashouttxnhist',Controller='ekash',IconName=''
	WHERE MenuCode=204;
End
GO

UPDATE menus set MenuName='ekash In',ActionName='ekashinpayments',Controller='ekashIn' where MenuCode=302

--select * from menus

--UPDATE menus set MenuName='Inwards' where MenuCode=300

--delete from ProfileAccess where MenuCode in (301,305,310,311)
 
--delete from ProfileAccess where MenuCode in (301,305,310,311)

--delete from Menus where MenuCode in (301,305,310,311)
