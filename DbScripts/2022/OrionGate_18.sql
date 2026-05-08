IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ID')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ID','d513f214b26b4bfe96705e5ff0cde386','Back Office App Id')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_KEY')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_KEY','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=','Back Office App Key')
END
GO


IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_TOKEN_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_TOKEN_URL','http://localhost/OrionGateSTPA/Operation/auth','Back Office Token URL')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_OPEN_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_OPEN_URL','http://localhost/OrionGateSTPA/Operation/AccountOpeningRequest','Back Office Account Opening URL')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_MODIFY_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_MODIFY_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyRequest','Back Office Account Modify URL')
END
GO


IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_CLOSED_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_CLOSED_URL','http://localhost/OrionGateSTPA/Operation/AccountClosingRequest','Back Office Account Closing URL')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_SUSPEND_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_SUSPEND_URL','http://localhost/OrionGateSTPA/Operation/AccountModifySuspendRequest','Back Office Account Suspend URL')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_ACTIVE_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_ACTIVE_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyReactivateRequest','Back Office Account Reactivate URL')
END
GO
 

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_PROXYADD_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_PROXYADD_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyAddProxyIdRequest','Back Office Account Add Proxy URL')
END
GO
 
IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_PROXYCHANGE_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_PROXYCHANGE_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyUpdateProxyIdRequest','Back Office Account Change Proxy URL')
END
GO

IF NOT EXISTS(SELECT * FROM SysParams a where a.ParamName='BO_ACC_PROXYCHANGE_URL')
BEGIN
	INSERT INTO SysParams(ParamName,ParamValue,Descr) 
	VALUES('BO_ACC_PROXYCHANGE_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyUpdateProxyIdRequest','Back Office Account Change Proxy URL')
END
GO
 
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountOpeningParams')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountOpeningParams
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-22
-- Description : Get Account Opening Params
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountOpeningParams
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
			@BO_ACC_OPEN_URL varchar(1000)='';

    BEGIN TRY
		 Select	
			@BO_ID = Case when a.ParamName='BO_ID' then a.ParamValue else @BO_ID end,
			@BO_KEY = Case when a.ParamName ='BO_KEY' then a.ParamValue else @BO_KEY end,
			@BO_ACC_OPEN_URL = Case when a.ParamName='BO_ACC_OPEN_URL' then a.ParamValue else @BO_ACC_OPEN_URL end,
			@BO_TOKEN_URL = Case when a.ParamName='BO_TOKEN_URL' then a.ParamValue else @BO_TOKEN_URL end 
		FROM SysParams a 
		WHERE a.ParamName In('BO_ID','BO_KEY','BO_ACC_OPEN_URL','BO_TOKEN_URL');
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
		IF (@BO_ACC_OPEN_URL='' or @BO_ACC_OPEN_URL is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Open Account EndPoint [BO_ACC_OPEN_URL] Not Maintained' as RespMessage;	
			 RETURN;
		END 
		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;
		
		set @TxnNo=NEWID();
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Failed to Genenate Transaction Number' as RespMessage;	
			 RETURN;
		END 

		Select @TxnNo as Data1,@BO_ID as Data2,@BO_KEY as Data3,@BO_ACC_OPEN_URL as Data4,@BO_TOKEN_URL as Data5,@RespStat as RespStatus,  @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO 
 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqRjctn')
BEGIN 
	CREATE TABLE dbo.AcctReqRjctn
	(
		Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
		Reference varchar(50) default('') UNIQUE,
		RjctdReqTp  varchar(50) default(''),
		RjctnRsn  varchar(50) default(''),
		RjctdReqId   varchar(50) default(''),
		RjctdReqCreDtTm  datetime default(getdate()),
		MsgId   varchar(50) default(''),
		MsgCreDtTm datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AttchdDocNm  varchar(50) default(''),
		FinInstnId  varchar(50) default(''),
		OrgId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate()) 
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctRpt')
BEGIN 
	CREATE TABLE dbo.AcctRpt
	(
		Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
		Reference varchar(50) default('') UNIQUE,
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		FrId  varchar(50) default(''),
		FinInstnId  varchar(50) default(''),
		AcctId  varchar(50) default(''),
		Ccy  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqAck')
BEGIN 
	CREATE TABLE dbo.AcctReqAck
	(
		Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
		Reference varchar(50) default('') UNIQUE,
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		AcctId  varchar(200) default(''),
		Ccy  varchar(50) default(''),
		FrId  varchar(50) default(''),
		OrgId  varchar(50) default(''),		
		FinInstnId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate())
	)
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqAcp')
BEGIN 
	CREATE TABLE dbo.AcctReqAcp
	(
		Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
		Reference varchar(50) default('') UNIQUE,
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		AcctId  varchar(200) default(''),
		Ccy  varchar(50) default(''),
		FrId  varchar(50) default(''),
		OrgId  varchar(50) default(''),		
		FinInstnId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate())
	)
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqRjctnHist')
BEGIN 
	CREATE TABLE dbo.AcctReqRjctnHist
	(
		Id int ,
		Reference varchar(50) default('') ,
		RjctdReqTp  varchar(50) default(''),
		RjctnRsn  varchar(50) default(''),
		RjctdReqId   varchar(50) default(''),
		RjctdReqCreDtTm  datetime default(getdate()),
		MsgId   varchar(50) default(''),
		MsgCreDtTm datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AttchdDocNm  varchar(50) default(''),
		FinInstnId  varchar(50) default(''),
		OrgId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate()),
		ArcDtTm   datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctRptHist')
BEGIN 
	CREATE TABLE dbo.AcctRptHist
	(
		Id int ,
		Reference varchar(50) default('') ,
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		FrId  varchar(50) default(''),
		FinInstnId  varchar(50) default(''),
		AcctId  varchar(50) default(''),
		Ccy  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate()),
		ArcDtTm   datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqAckHist')
BEGIN 
	CREATE TABLE dbo.AcctReqAckHist
	(
		Id int,
		Reference varchar(50) default(''),
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		AcctId  varchar(200) default(''),
		Ccy  varchar(50) default(''),
		FrId  varchar(50) default(''),
		OrgId  varchar(50) default(''),		
		FinInstnId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate()),
		ArcDtTm   datetime default(getdate())
	)
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'U' AND name='AcctReqAcpHist')
BEGIN 
	CREATE TABLE dbo.AcctReqAcpHist
	(
		Id int,
		Reference varchar(50) default(''),
		ReqTp  varchar(50) default(''),
		MsgId  varchar(50) default(''), 
		MsgCreDtTm  datetime default(getdate()),
		PrcId   varchar(50) default(''),
		PrcCreDtTm datetime default(getdate()),
		AckdMsgId   varchar(50) default(''),
		AckdMsgCreDtTm datetime default(getdate()),
		Sts  varchar(200) default(''),
		AcctId  varchar(200) default(''),
		Ccy  varchar(50) default(''),
		FrId  varchar(50) default(''),
		OrgId  varchar(50) default(''),		
		FinInstnId  varchar(50) default(''),
		CallBackCreDtTm  datetime default(getdate()),
		ArcDtTm   datetime default(getdate())
	)
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'Fn_acmt_010_001_02')
BEGIN
	DROP FUNCTION dbo.Fn_acmt_010_001_02
END
GO

Create FUNCTION dbo.Fn_acmt_010_001_02(@xml xml)
RETURNS TABLE 
AS
RETURN 
(
 WITH XMLNAMESPACES 
	(
		'urn:iso:std:iso:20022:tech:xsd:acmt.010.001.02' as doc		
	)
select	
	--Document	
	--Msg Header
	T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:ReqTp)[1]', 'varchar(50)') as ReqTp
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:MsgId/doc:Id)[1]', 'varchar(50)') as MsgId
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:MsgId/doc:CreDtTm)[1]', 'datetime') as MsgCreDtTm 
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:PrcId/doc:Id)[1]', 'varchar(50)') as PrcId
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:PrcId/doc:CreDtTm)[1]', 'datetime') as PrcIdCreDtTm
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:AckdMsgId/doc:Id)[1]', 'varchar(50)') as AckdMsgId 
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:AckdMsgId/doc:CreDtTm)[1]', 'datetime') as AckdMsgCreDtTm
	,T1.C1.value('(./doc:AcctReqAck/doc:Refs/doc:Sts)[1]', 'varchar(50)') as Sts
	,T1.C1.value('(./doc:AcctReqAck/doc:AcctId/doc:Id/doc:Othr/doc:Id)[1]', 'varchar(50)') as AcctId
	,T1.C1.value('(./doc:AcctReqAck/doc:AcctId/doc:Ccy)[1]', 'varchar(50)') as Ccy
	,T1.C1.value('(./doc:AcctReqAck/doc:Fr/doc:Othr/doc:Id)[1]', 'varchar(50)') as FrId
	,T1.C1.value('(./doc:AcctReqAck/doc:OrgId/doc:Othr/doc:Id)[1]', 'varchar(50)') as OrgId 
	,T1.C1.value('(./doc:AcctReqAck/doc:AcctSvcrId/doc:FinInstnId/doc:Othr/doc:Id)[1]', 'varchar(50)') as FinInstnId
from @xml.nodes('/BusinessMessage/doc:Document') AS T1(C1)
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'Fn_acmt_014_001_02')
BEGIN
	DROP FUNCTION dbo.Fn_acmt_014_001_02
END
GO

CREATE FUNCTION dbo.Fn_acmt_014_001_02(@xml xml)
RETURNS TABLE 
AS
RETURN 
(
 WITH XMLNAMESPACES 
	(
		'urn:iso:std:iso:20022:tech:xsd:acmt.014.001.02' as doc		
	)
select	 
	T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:ReqTp)[1]', 'varchar(50)') as ReqTp
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:MsgId/doc:Id)[1]', 'varchar(50)') as MsgId
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:MsgId/doc:CreDtTm)[1]', 'datetime') as MsgCreDtTm 
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:PrcId/doc:Id)[1]', 'varchar(50)') as PrcId
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:PrcId/doc:CreDtTm)[1]', 'datetime') as PrcCreDtTm
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:AckdMsgId/doc:Id)[1]', 'varchar(50)') as AckdMsgId 
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:AckdMsgId/doc:CreDtTm)[1]', 'datetime') as AckdMsgCreDtTm
	,T1.C1.value('(./doc:AcctRpt/doc:Refs/doc:Sts)[1]', 'varchar(50)') as Sts
	,T1.C1.value('(./doc:AcctRpt/doc:Fr/doc:Othr/doc:Id)[1]', 'varchar(50)') as FrId
	,T1.C1.value('(./doc:AcctRpt/doc:Rpt/doc:Acct/doc:Id/doc:Othr/doc:Id)[1]', 'varchar(50)') as AcctId
	,T1.C1.value('(./doc:AcctRpt/doc:Rpt/doc:Acct/doc:Ccy)[1]', 'varchar(50)') as Ccy  
	,T1.C1.value('(./doc:AcctRpt/doc:AcctSvcrId/doc:FinInstnId/doc:Othr/doc:Id)[1]', 'varchar(50)') as FinInstnId
from @xml.nodes('/BusinessMessage/doc:Document') AS T1(C1)
)
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'Fn_acmt_011_001_02')
BEGIN
	DROP FUNCTION dbo.Fn_acmt_011_001_02
END
GO

CREATE FUNCTION dbo.Fn_acmt_011_001_02(@xml xml)
RETURNS TABLE 
AS
RETURN 
(
 WITH XMLNAMESPACES 
	(
		'urn:iso:std:iso:20022:tech:xsd:acmt.011.001.02' as doc
	)
select	 
	T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:RjctdReqTp)[1]', 'varchar(50)') as RjctdReqTp
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:RjctnRsn)[1]', 'varchar(50)') as RjctnRsn
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:RjctdReqId/doc:Id)[1]', 'varchar(50)') as RjctdReqId
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:RjctdReqId/doc:CreDtTm)[1]', 'datetime') as RjctdReqCreDtTm
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:MsgId/doc:CreDtTm)[1]', 'datetime') as MsgCreDtTm
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:MsgId/doc:Id)[1]', 'varchar(50)') as MsgId
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:PrcId/doc:CreDtTm)[1]', 'datetime') as PrcCreDtTm
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:PrcId/doc:Id)[1]', 'varchar(50)') as PrcId
	,T1.C1.value('(./doc:AcctReqRjctn/doc:Refs/doc:AttchdDocNm)[1]', 'varchar(50)') as AttchdDocNm	
	,T1.C1.value('(./doc:AcctReqRjctn/doc:AcctSvcrId/doc:FinInstnId/doc:Othr/doc:Id)[1]', 'varchar(50)') as FinInstnId
	,T1.C1.value('(./doc:AcctReqRjctn/doc:OrgId/doc:Othr/doc:Id)[1]', 'varchar(50)') as OrgId	

from @xml.nodes('/BusinessMessage/doc:Document') AS T1(C1)
)
GO


 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_acmtProcessCallback')
BEGIN
	DROP PROCEDURE dbo.sp_acmtProcessCallback
END
GO

/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 26-May-2022
-- Description :A stored procedure to Process
---------------:Account management callbacks
-- ============================================= */ 
Create PROCEDURE dbo.sp_acmtProcessCallback 
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@refno varchar(100),
			@txntype varchar(100),
			@XmlMsg varchar(max),
			@CallbackDate datetime,
			@RespStat int = 0, 		 
			@RespMsg varchar(150) = 'Account Management Callbacks Processed  Successfully'

    BEGIN TRY 
		 --PNG 		
		DECLARE PNG_Cursor CURSOR FOR SELECT  a.msgId,a.CreDtTm FROM AccountOpeningRequest a where cast(a.CreDtTm as date)=cast(getdate() as date) and a.msgId not in(select distinct b.Reference from AcctReqAck b where cast(b.MsgCreDtTm as date)=cast(getdate() as date)) GROUP BY a.msgId,a.CreDtTm;
		 
		OPEN PNG_Cursor;
		FETCH NEXT FROM PNG_Cursor INTO  @refno,@CallbackDate;
		WHILE @@FETCH_STATUS = 0   
		BEGIN
			---acmt.010.001.02
				set @XmlMsg='';
				DECLARE PNGDATA_Cursor CURSOR FOR SELECT  cast(a.RespMsg as varchar(max)) FROM AccountOpeningRequest a where a.msgId=@refno;
				OPEN PNGDATA_Cursor;
				FETCH NEXT FROM PNGDATA_Cursor INTO  @XmlMsg;
				WHILE @@FETCH_STATUS = 0
				BEGIN
					INSERT INTO dbo.AcctReqAck(Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,FrId,FinInstnId,AcctId,Ccy,CallBackCreDtTm,OrgId)
					SELECT @refno,coalesce(a.ReqTp,a.Sts),a.MsgId,cast(a.MsgCreDtTm as datetime),a.PrcId,cast(a.PrcIdCreDtTm as datetime),coalesce(a.AckdMsgId,a.MsgId),
					cast(coalesce(a.AckdMsgCreDtTm,@CallbackDate)  as datetime),a.Sts,coalesce(a.FrId,a.FinInstnId),a.FinInstnId,a.AcctId,a.Ccy,cast(@CallbackDate  as datetime),
					a.OrgId
					From dbo.Fn_acmt_010_001_02(@XmlMsg) a 
					Where LEN(@XmlMsg)>0 and @refno not in (Select distinct a.Reference from AcctReqAck a)
				FETCH NEXT FROM PNGDATA_Cursor INTO @XmlMsg;
				END
				CLOSE PNGDATA_Cursor;
				DEALLOCATE PNGDATA_Cursor; 
			FETCH NEXT FROM PNG_Cursor INTO @refno,@CallbackDate;
		END   
		CLOSE PNG_Cursor;
		DEALLOCATE PNG_Cursor; 


		 --Callback acmt.010.001.02 --Accepted
		DECLARE acmt010_Cursor CURSOR FOR SELECT  a.Reference,a.SystemDate FROM IncomingRawData a where cast(a.SystemDate as date)=cast(getdate() as date) and a.Reference not in(select distinct b.Reference from AcctReqAcp b where cast(b.MsgCreDtTm as date)=cast(getdate() as date)) GROUP BY a.Reference,a.SystemDate;		 
		OPEN acmt010_Cursor;
		FETCH NEXT FROM acmt010_Cursor INTO  @refno,@CallbackDate;
		WHILE @@FETCH_STATUS = 0   
		BEGIN 
				set @XmlMsg='';
				DECLARE acmt010Data_Cursor CURSOR FOR SELECT  cast(a.RawMessage as varchar(max)) FROM IncomingRawData a where a.Reference=@refno;
				OPEN acmt010Data_Cursor;
				FETCH NEXT FROM acmt010Data_Cursor INTO  @XmlMsg;
				WHILE @@FETCH_STATUS = 0
				BEGIN
					INSERT INTO dbo.AcctReqAcp(Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,FrId,FinInstnId,AcctId,Ccy,CallBackCreDtTm,OrgId)
					SELECT @refno,coalesce(a.ReqTp,a.Sts),a.MsgId,cast(a.MsgCreDtTm as datetime),a.PrcId,cast(a.PrcIdCreDtTm as datetime),coalesce(a.AckdMsgId,a.MsgId),
					cast(coalesce(a.AckdMsgCreDtTm,@CallbackDate)  as datetime),a.Sts,coalesce(a.FrId,a.FinInstnId),a.FinInstnId,coalesce(a.AcctId,''),coalesce(a.Ccy,''),cast(@CallbackDate  as datetime),
					a.OrgId
					From dbo.Fn_acmt_010_001_02(@XmlMsg) a 
					Where LEN(@XmlMsg)>0 and @refno not in (Select distinct a.Reference from AcctReqAcp a)
				FETCH NEXT FROM acmt010Data_Cursor INTO @XmlMsg;
				END
				CLOSE acmt010Data_Cursor;
				DEALLOCATE acmt010Data_Cursor; 
			FETCH NEXT FROM acmt010_Cursor INTO @refno,@CallbackDate;
		END   
		CLOSE acmt010_Cursor;
		DEALLOCATE acmt010_Cursor; 

		 --Callback acmt.014.001.02		
		DECLARE acmt014_Cursor CURSOR FOR SELECT  a.Reference,a.SystemDate FROM IncomingRawData a where cast(a.SystemDate as date)=cast(getdate() as date) and a.Reference not in(select distinct b.Reference from AcctRpt b where cast(b.MsgCreDtTm as date)=cast(getdate() as date)) GROUP BY a.Reference,a.SystemDate;		 
		OPEN acmt014_Cursor;
		FETCH NEXT FROM acmt014_Cursor INTO  @refno,@CallbackDate;
		WHILE @@FETCH_STATUS = 0   
		BEGIN 
				set @XmlMsg='';
				DECLARE acmt014Data_Cursor CURSOR FOR SELECT  cast(a.RawMessage as varchar(max)) FROM IncomingRawData a where a.Reference=@refno;
				OPEN acmt014Data_Cursor;
				FETCH NEXT FROM acmt014Data_Cursor INTO  @XmlMsg;
				WHILE @@FETCH_STATUS = 0
				BEGIN
					INSERT INTO dbo.AcctRpt(Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,FrId,FinInstnId,AcctId,Ccy,CallBackCreDtTm)
					SELECT @refno,coalesce(a.ReqTp,a.Sts),a.MsgId,cast(a.MsgCreDtTm as datetime),a.PrcId,a.PrcCreDtTm,coalesce(a.AckdMsgId,a.MsgId),
					cast(coalesce(a.AckdMsgCreDtTm,@CallbackDate)  as datetime),a.Sts,coalesce(a.FrId,a.FinInstnId),a.FinInstnId,coalesce(a.AcctId,''),coalesce(a.Ccy,''),cast(@CallbackDate  as datetime)
					From dbo.Fn_acmt_014_001_02(@XmlMsg) a 
					Where LEN(@XmlMsg)>0 and @refno not in (Select distinct a.Reference from AcctRpt a)
				FETCH NEXT FROM acmt014Data_Cursor INTO @XmlMsg;
				END
				CLOSE acmt014Data_Cursor;
				DEALLOCATE acmt014Data_Cursor; 
			FETCH NEXT FROM acmt014_Cursor INTO @refno,@CallbackDate;
		END   
		CLOSE acmt014_Cursor;
		DEALLOCATE acmt014_Cursor; 


		 --Callback acmt.011.001.02	Rejected
		DECLARE acmt011_Cursor CURSOR FOR SELECT  a.Reference,a.SystemDate FROM IncomingRawData a where cast(a.SystemDate as date)=cast(getdate() as date) and a.Reference not in(select distinct b.Reference from AcctReqRjctn b where cast(b.MsgCreDtTm as date)=cast(getdate() as date)) GROUP BY a.Reference,a.SystemDate;		 
		OPEN acmt011_Cursor;
		FETCH NEXT FROM acmt011_Cursor INTO  @refno,@CallbackDate;
		WHILE @@FETCH_STATUS = 0   
		BEGIN 
				set @XmlMsg='';
				DECLARE acmt011Data_Cursor CURSOR FOR SELECT  cast(a.RawMessage as varchar(max)) FROM IncomingRawData a where a.Reference=@refno;
				OPEN acmt011Data_Cursor;
				FETCH NEXT FROM acmt011Data_Cursor INTO  @XmlMsg;
				WHILE @@FETCH_STATUS = 0
				BEGIN
					INSERT INTO dbo.AcctReqRjctn(Reference,RjctdReqTp,RjctnRsn,RjctdReqId,RjctdReqCreDtTm,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AttchdDocNm,FinInstnId,OrgId,CallBackCreDtTm)
					SELECT @refno,coalesce(a.RjctdReqTp,''),coalesce(a.RjctnRsn,''),coalesce(a.RjctdReqId,''),
					a.RjctdReqCreDtTm,coalesce(a.MsgId,''),a.MsgCreDtTm,coalesce(a.PrcId,''),a.PrcCreDtTm,coalesce(a.AttchdDocNm,''),
					coalesce(a.FinInstnId,''),coalesce(a.OrgId,a.FinInstnId),cast(@CallbackDate  as datetime)
					From dbo.Fn_acmt_011_001_02(@XmlMsg) a 
					Where LEN(@XmlMsg)>0 and @refno not in (Select distinct a.Reference from AcctReqRjctn a)
				FETCH NEXT FROM acmt011Data_Cursor INTO @XmlMsg;
				END
				CLOSE acmt011Data_Cursor;
				DEALLOCATE acmt011Data_Cursor; 
			FETCH NEXT FROM acmt011_Cursor INTO @refno,@CallbackDate;
		END   
		CLOSE acmt011_Cursor;
		DEALLOCATE acmt011_Cursor; 


		---- Create response
		SET @RespStat = 0;		 
		SET @RespMsg= 'Account Management Callbacks Processed  Successfully';
	END TRY
	BEGIN CATCH		 
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError 999;			
	END CATCH
	Select  @RespStat as RespStatus, @RespMsg as RespMessage
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'Vw_AcctReqAck')
BEGIN
	DROP VIEW dbo.Vw_AcctReqAck
END
GO
Create View DBO.Vw_AcctReqAck
As
SELECT Id,Reference,'OPEN' as ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,AcctId,Ccy,FrId,OrgId,FinInstnId,CallBackCreDtTm
FROM dbo.AcctReqAck
Union all
SELECT Id,Reference,'OPEN' as ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,AcctId,Ccy,FrId,OrgId,FinInstnId,CallBackCreDtTm
FROM dbo.AcctReqAckHist

Go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'VW_AcctReqAcp')
BEGIN
	DROP VIEW dbo.VW_AcctReqAcp
END
GO
Create View VW_AcctReqAcp
AS
SELECT Id,Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,AcctId,Ccy,FrId,OrgId,FinInstnId,CallBackCreDtTm
FROM dbo.AcctReqAcp
union all
SELECT Id,Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,AcctId,Ccy,FrId,OrgId,FinInstnId,CallBackCreDtTm
FROM dbo.AcctReqAcpHist

GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'VW_AcctReqRjctn')
BEGIN
	DROP VIEW dbo.VW_AcctReqRjctn
END
GO
Create View VW_AcctReqRjctn
AS
SELECT Id,Reference,RjctdReqTp,RjctnRsn,RjctdReqId,RjctdReqCreDtTm,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AttchdDocNm,FinInstnId,OrgId,CallBackCreDtTm
FROM dbo.AcctReqRjctn
union all
SELECT Id,Reference,RjctdReqTp,RjctnRsn,RjctdReqId,RjctdReqCreDtTm,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AttchdDocNm,FinInstnId,OrgId,CallBackCreDtTm
FROM dbo.AcctReqRjctnHist

GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND name = 'VW_AcctRpt')
BEGIN
	DROP VIEW dbo.VW_AcctRpt
END
GO
Create View VW_AcctRpt
AS
SELECT Id,Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,FrId,FinInstnId,AcctId,Ccy,CallBackCreDtTm
FROM dbo.AcctRpt
Union All
SELECT Id,Reference,ReqTp,MsgId,MsgCreDtTm,PrcId,PrcCreDtTm,AckdMsgId,AckdMsgCreDtTm,Sts,FrId,FinInstnId,AcctId,Ccy,CallBackCreDtTm
FROM dbo.AcctRptHist
GO




--exec sp_acmtProcessCallback

--select * from AccountOpeningRequest  where TxnId='B134444490'

--select * from Vw_AcctReqAck where PrcId='B134444490'

--select * from Vw_AcctReqAcp where PrcId='B134444490'

--select * from Vw_AcctRpt where PrcId='B134444490'

--select * from Vw_AcctReqRjctn where PrcId='B134444489'
  

--  select * from IncomingRawData

  
 
-- =============================================
-- Author:		Ndede
-- Create date: 03-Oct-2022
-- Description:	A stored procedure to genarate a Transaction No
-- =============================================
ALTER Procedure [dbo].[sp_GenerateTxnNo]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	Declare @RunNo int,
			@NewAccNo Varchar(10),
			@Swiftcode Varchar(10), 
			@TxnNo Varchar(100),
			@dt varchar(100)

	set @dt=replace((cast(getdate() as date)),'-','');

	SELECT @RunNo = NEXT VALUE FOR dbo.TxnNoSeq;  
	select top 1 @Swiftcode=LEFT(a.ParamValue,10) from SysParams a where a.ParamName='BANK_SWIFT'; 
	IF(@Swiftcode IS NULL OR @Swiftcode='')
	BEGIN
		select top 1 @Swiftcode=a.ParamValue from SysParams a where a.ParamName='BANK_CODE';
	END
	--- Cast running no to text
	Set @TxnNo =@dt+CAST(@RunNo As Varchar(15))  
	Select @Swiftcode+ @TxnNo

END
GO
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccessPostingData')
BEGIN
	DROP PROCEDURE dbo.sp_AccessPostingData
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 03-Oct-2022
-- Description : Get Access Posting Data
-- ============================================= */ 
Create PROCEDURE dbo.sp_AccessPostingData
(	
	@MessageId varchar(50)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@Data1 varchar(1000)='',
			@Data2 varchar(100)='',
			@Data3 varchar(100)='',
			@Data4 varchar(100)='',
			@Data5 varchar(100)='',
			@Data6 varchar(max)='',
			@Data7 varchar(100)='',
			@Data8 varchar(100)='',
			@Data9 varchar(100)='',
			@Data10 varchar(100)='',
			@Data11 varchar(100)='',
			@tsp varchar(100)='',
			@txnid varchar(100)='',
			@destbank varchar(100)='',
			@amount varchar(100)='',
			@currency varchar(100)='',
			@settlementdate varchar(100)='',
			@dbtrname varchar(100)='',
			@dbtracct varchar(100)='',
			@cdtrname varchar(100)='',
			@cdtracct varchar(100)='',
			@GL_ACCOUNT varchar(100)='',
			@rmtinf varchar(100)='',
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@PostJson varchar(max)='',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)=''--,@CheckTxnId varchar(100)='6770301160';

    BEGIN TRY
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12) 
			---- Get posting settings
			Select	
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data4 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data2 end,
				@GL_ACCOUNT = Case when a.ParamName = 'GL_ACCOUNT' then a.ParamValue else @GL_ACCOUNT end 
			FROM SysParams a 
			WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO','GL_ACCOUNT');		
			---- Get posting Data
			Select top 1 
				@Code = a.TransferCode,
				@tsp=a.CreateDate,
				@txnid=a.TxnNo,
				@destbank=a.DebtorAgent,
				@amount=a.SettlementAmount,
				@currency=a.SettlementCurrency,
				@settlementdate=a.SettlementDate,
				@dbtrname=coalesce(a.DebtorName,'Not Provided'),
				@dbtracct=a.DebtorAccount,
				@cdtrname=coalesce(a.CreditorName,'Not Provided'),
				@cdtracct=a.CreditorAccount,
				@rmtinf=coalesce(a.UnstructuredRemittance,coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,'')),-- coalesce(a.PurposeCode,'')+ ' - Msg Id '+ Coalesce(a.MessageId,''),
				@ref_no=a.TransactionId,
				@user_id='Access',
				@src_id='Access' 
		From Transfers a
		Where a.MessageId = @MessageId;
			--validation
		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
			 RETURN;
		END 
		IF (@GL_ACCOUNT='' or @GL_ACCOUNT is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter GL_ACCOUNT Not Maintained' as RespMessage;	
			 RETURN;
		END 
		set @PostJson=''; 
		
		set @PostJson='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:sendTransfer>
			<!--Optional:-->
			<acc:fromAccount>'+@GL_ACCOUNT+'</acc:fromAccount>
			<!--Optional:-->
			<acc:fromAccType>221</acc:fromAccType>
			<!--Optional:-->
			<acc:toAccount>'+@cdtracct+'</acc:toAccount>
			<!--Optional:-->
			<acc:toAccType>241</acc:toAccType>
			<!--Optional:-->
			<acc:sAmt>'+@amount+'</acc:sAmt>
			<!--Optional:-->
			<acc:Reference>'+@ref_no+'</acc:Reference>
			<!--Optional:-->
			<acc:Description>'+@rmtinf+'</acc:Description>
			<!--Optional:-->
			<acc:SecureKey></acc:SecureKey>
		</acc:sendTransfer>
		</soapenv:Body>
		</soapenv:Envelope>';
			 
		--Customer Info Req
		set @CustInfodata='';
		set @CustInfodata='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:getAccountSummary>
		<!--Optional:-->
		<acc:ACCTSNO>'+ @cdtracct+'</acc:ACCTSNO>
		</acc:getAccountSummary>
		</soapenv:Body>
		</soapenv:Envelope>';	

		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		UPDATE Transfers set JsonData=@PostJson  where MessageId = @MessageId;
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@CustInfodata as Data3,@Data4 as Data4,@PostJson as Data5, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_AccesssPostingRetryData')
BEGIN
	DROP PROCEDURE dbo.sp_AccesssPostingRetryData
END
GO
 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 03-Oct-2022
-- Description : Get Accesss Posting Retry Data
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_AccesssPostingRetryData]
	@MessageId varchar(50)
AS
BEGIN
	SET NOCOUNT ON;
	Declare @Code int,
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@Data1 varchar(1000)='',
			@Data2 varchar(100)='',
			@Data3 varchar(100)='',
			@Data4 varchar(100)='',
			@Data5 varchar(100)='',
			@Data6 varchar(max)='',
			@Data7 varchar(100)='',
			@Data8 varchar(100)='',
			@Data9 varchar(100)='',
			@Data10 varchar(100)='',
			@Data11 varchar(100)='',			 
			@txnid varchar(100)='', 
			@cdtracct varchar(100)='',
			@ref_no varchar(100)='',
			@PostJson varchar(max)='',
			@user_id varchar(100)='Access',
			@src_id varchar(100)='Access',
			@CustInfodata varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='';

    BEGIN TRY 
		---- Get posting settings
		set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
		set @timestamp=substring(@timestampOrg,3,12);

		Select	
			@Data2 = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @Data2 end,
			@Data4 = Case when a.ParamName = 'THIRD_PARTY_PYMT_CUST_INFO' then a.ParamValue else @Data4 end 
		FROM SysParams a 
		WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_PYMT_CUST_INFO');	

		IF (@Data4='' or @Data4 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_IN_CALLBACK URL Not Maintained' as RespMessage;	
			 RETURN;
		END
		IF (@Data2='' or @Data2 is null )
		BEGIN
			 Select 1 as RespStatus, 'Parameter THIRD_PARTY_PYMT_CUST_INFO Not Maintained' as RespMessage;	
			 RETURN;
		END 

		---- Get posting Data
		Select top 1  
			@Code=a.Id, 
			@txnid=a.TxnNo,
			@cdtracct=b.CreditorAccount,  
			@PostJson=a.RetryJsonData,
			@user_id='Access',
			@src_id='Access',
			@ref_no=b.TransactionId
		From TransfersRetry a,Transfers b
		Where a.MessageId = @MessageId and a.MessageId=b.MessageId
		and a.RetryStatus=0;
		
		--Customer Info Req
		set @CustInfodata=''; 

		set @CustInfodata='<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:acc="AccessBankRwanda.RIBMiddleWare.AccountEnquiry">
		<soapenv:Header/>
		<soapenv:Body>
		<acc:getAccountSummary>
		<!--Optional:-->
		<acc:ACCTSNO>'+ @cdtracct+'</acc:ACCTSNO>
		</acc:getAccountSummary>
		</soapenv:Body>
		</soapenv:Envelope>';
		 
		IF (@PostJson='' or @PostJson is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		IF (@CustInfodata='' or @CustInfodata is null )
		BEGIN
			 Select 1 as RespStatus, 'Post Customer Info Request Not Created/Null' as RespMessage;	
			 RETURN;
		END 
		---- Create response
		Select @Code as Code,@Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,
		@PostJson as Data6,@Data7 as Data7,
		@CustInfodata as Data8, @RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO




