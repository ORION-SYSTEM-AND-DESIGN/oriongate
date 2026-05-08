
If Not Exists(select * from Menus a where a.MenuCode=402)
Begin
	INSERT dbo.Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId) VALUES 
	(402,'Back Office API Setting','apisettings','setting','', 1, 400, 102, 1)
End 
GO 

If Not Exists(select * from Menus a where a.MenuCode=102)
Begin
	INSERT dbo.Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId) VALUES 
	(102,'Open Request','boaccountopeningrequests','acmt','', 1, 100, 102, 1)
End 
ELSE
Begin
	Update Menus set ActionName='boaccountopeningrequests',Controller='acmt' where MenuCode=102;
End 
GO 
If Not Exists(select * from Menus a where a.MenuCode=103)
Begin
	INSERT dbo.Menus(MenuCode,MenuName,ActionName,Controller,IconName,MenuLevel,ParentId,OrderBy,StatusId) VALUES 
	(103,'Open Request','boaccountmodifyrequests','acmt','', 1, 100, 103, 1)
End 
ELSE
Begin
	Update Menus set ActionName='boaccountmodifyrequests',Controller='acmt' where MenuCode=103;
End 
GO 

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountOpeningRequests')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountOpeningRequests
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get Account Opening Data by Date Criteria
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_BOAccountOpeningRequests]	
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
			,a.MsgIdId as MsgId
			,a.MsgIdCreDtTm as CreDtTm
			,a.PrcIdId
			,a.PrcIdCreDtTm
			,a.AttchdDocNm 
			,a.AcctId
			,a.AcctCcy
			,a.BankCode as BankId 
			,a.OrgFullLglNm
			,a.OrgCountry
			,a.OrgRegnDt
			,a.OrgId
			,a.OrgSchmeNm
			,a.Issr
			,a.SndrBirthDt
			,a.SndrCityOfBirth
			,a.SndrId
			,a.SndrNmPrfx
			,a.SndrNm
			,a.SndrMobNb
			,a.SndrEmailAdr
			,a.SndrOthr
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
			FROM AccountOpeningRequest a
			WHERE cast(a.MsgIdCreDtTm as date) between @FromDate and @ToDate order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT
			a.Id
			,a.TxnNo 
			,a.MsgIdId as MsgId
			,a.MsgIdCreDtTm as CreDtTm
			,a.PrcIdId
			,a.PrcIdCreDtTm
			,a.AttchdDocNm 
			,a.AcctId
			,a.AcctCcy
			,a.BankCode as BankId 
			,a.OrgFullLglNm
			,a.OrgCountry
			,a.OrgRegnDt
			,a.OrgId
			,a.OrgSchmeNm
			,a.Issr
			,a.SndrBirthDt
			,a.SndrCityOfBirth
			,a.SndrId
			,a.SndrNmPrfx
			,a.SndrNm
			,a.SndrMobNb
			,a.SndrEmailAdr
			,a.SndrOthr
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
			FROM AccountOpeningRequest a
			WHERE (a.TxnNo like '%' +@SearchText +'%' or a.PrcIdId like '%' +@SearchText +'%'
			or a.AcctId like '%' +@SearchText +'%' or a.SndrMobNb like '%' +@SearchText +'%'
			or a.MsgIdId like '%' +@SearchText +'%' or a.RStatDesc like '%' +@SearchText +'%')
			and cast(a.MsgIdCreDtTm as date) between @FromDate and @ToDate order by a.Id desc;
		END 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountOpeningRequestByTxnNo')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountOpeningRequestByTxnNo
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get AccountOpeningRequest Data by Txn No
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountOpeningRequestByTxnNo	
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
			,a.MsgIdId as MsgId
			,a.MsgIdCreDtTm as CreDtTm
			,a.PrcIdId
			,a.PrcIdCreDtTm
			,a.AttchdDocNm 
			,a.AcctId
			,a.AcctCcy
			,a.BankCode as BankId 
			,a.OrgFullLglNm
			,a.OrgCountry
			,a.OrgRegnDt
			,a.OrgId
			,a.OrgSchmeNm
			,a.Issr
			,a.SndrBirthDt
			,a.SndrCityOfBirth
			,a.SndrId
			,a.SndrNmPrfx
			,a.SndrNm
			,a.SndrMobNb
			,a.SndrEmailAdr
			,a.SndrOthr
			,a.RMsgId
			,a.RStatId
			,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg
			,a.RespMsg 
			,a.MsgIdCreDtTm as DateTo
			,a.MsgIdCreDtTm as DateFrom 
			,@TxnNo as SearchText
			,'' as Data1
			,'' as Data2
			,'' as Data3
			,'' as Data4
			,'' as Data5
			,'' as Data6
			FROM AccountOpeningRequest a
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
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountOpeningRequestAdd')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountOpeningRequestAdd
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 02-Mar-2022
-- Description : Process Manual Account Opening
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_BOAccountOpeningRequestAdd]	
(
	@TxnId varchar(100),
	@AcctId varchar(100),
	@AcctNm varchar(100),
	@AcctCcy varchar(100),	
	@SndrBirthDt datetime,
	@SndrCityOfBirth varchar(100),
	@SndrOthrInfo  varchar(100),
	@SndrCtctDtlsNmPrfx varchar(100),
	@SndrCtctDtlsNm varchar(100),
	@SndrCtctDtlsMobNb varchar(100),
	@SndrCtctDtlsEmailAdr varchar(100),
	@SndrCtctDtlsOthr varchar(100), 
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
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@PostJson varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='',
			@SndrBirthDtFinal varchar(100);

    BEGIN TRY
			 
			--Get Auth Endpoint and User Id			  
			select top 1 
				@Data1=a.EndPointValue,
				@Data2=a.EndPointAuthValue,
				@Data3=a.EndPointUsr,
				@Data4=a.EndPointPwd				
			from APISettings a 
			where a.EndPointName='ORIONGATE_ACCOPEN_ENDPOINT'; 

			 select top 1 
				 @user_id=c.AppName,
				 @src_id=c.ClientCode 
			 from ClientApps c where c.AppId=@Data4;

			Select	
				@Data6 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data6 end,
				@Data7 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data7 end
			FROM SysParams a 
			WHERE a.ParamName In('THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');			 
			--Process TimeStamp
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12);
			---Process DOB
			set @SndrBirthDtFinal=replace(cast(cast(@SndrBirthDt as date) as varchar(100)),'-','');
		 
			set @PostJson='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","acctid":"'+ @acctid +'","acctnm":"'+ @acctnm +'","acctccy":"'+ @acctccy +'","sndrbirthdt":"'+ @SndrBirthDtFinal +'",
			"sndrcityofbirth":"'+ @sndrcityofbirth +'","sndrothrinfo":"'+ @sndrothrinfo +'","sndrctctdtlsnmprfx":"'+ @sndrctctdtlsnmprfx +'","sndrctctdtlsnm":"'+ @sndrctctdtlsnm +'",
			"sndrctctdtlsmobnb":"'+ @sndrctctdtlsmobnb +'","sndrctctdtlsemailadr":"'+ @sndrctctdtlsemailadr +'","sndrctctdtlsothr":"'+ @sndrctctdtlsothr +'"},
			"hdata": {"ref_no":"'+ @txnid +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';			 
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

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name='CallContents' AND Object_ID =Object_ID('AccountCallBackResponse'))
BEGIN
	ALTER TABLE AccountCallBackResponse Add  CallContents varchar(max) default('');
END 
GO

UPDATE AccountCallBackResponse set CallContents='' where CallContents is null;
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 03-May-2021
-- Description : Insert Procedure to Insert Callback
-- ============================================= */
ALTER Procedure [dbo].[Sp_AccountCallBackResponseAdd]
( 
	@MsgId varchar(100),
	@MsgType varchar(100),
	@RespStatus int,
	@RespMessage varchar(max), 
	@RespMsgjSON  varchar(max)=''
	,@callxml varchar(max)=''
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully';
    BEGIN TRY
		IF (@MsgId='' or @MsgId is null )
		BEGIN
			 Select 1 as RespStatus, 'Message Id is Null' as RespMessage;	
			 RETURN;
		END 
		IF (@MsgType='' or @MsgType is null )
		BEGIN
			 Select 1 as RespStatus, 'Message Type is Null' as RespMessage;	
			 RETURN;
		END 
		IF (@RespMessage='' or @RespMessage is null )
		BEGIN
			 Select 1 as RespStatus, 'Message Status Description is null' as RespMessage;	
			 RETURN;
		END 
		IF (@RespMsgjSON='' or @RespMsgjSON is null )
		BEGIN
			 Select 1 as RespStatus, 'Callback Json/Message is null' as RespMessage;	
			 RETURN;
		END 
		IF (@callxml='' or @callxml is null )
		BEGIN
			 Select 1 as RespStatus, 'Callback XML Body is null' as RespMessage;	
			 RETURN;
		END 
		INSERT INTO AccountCallBackResponse(MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents)	
		VALUES(@MsgId,@MsgType,GETDATE(),@RespMsgjSON,@RespStatus,@RespMessage,@callxml);
		--Response
		SELECT @MsgId as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage; 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError 0;		 	
		Select @MsgId as TxnNo,2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
	END CATCH
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountModifyRequests')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountModifyRequests
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 09-Mar-2022
-- Description : Get Account Modify Data by Date Criteria
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_BOAccountModifyRequests]	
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
			,a.AcctId
			,a.AcctName
			,a.AcctPhoneNo
			,a.AcctEmail
			,a.BkCode as BankId 
			,a.PlcAndNm
			,a.TxtMsg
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
			FROM AccountModifyRequest a
			WHERE cast(a.CreDtTm as date) between @FromDate and @ToDate order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT
			a.Id
			,a.TxnNo 
			,a.MsgId
			,a.CreDtTm 
			,a.AcctId
			,a.AcctName
			,a.AcctPhoneNo
			,a.AcctEmail
			,a.BkCode as BankId 
			,a.PlcAndNm
			,a.TxtMsg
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
			FROM AccountModifyRequest a
			WHERE (a.TxnNo like '%' +@SearchText +'%' 
			or a.AcctId like '%' +@SearchText +'%' or a.AcctPhoneNo like '%' +@SearchText +'%'
			or a.MsgId like '%' +@SearchText +'%' or a.RStatDesc like '%' +@SearchText +'%')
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
 
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountModifyRequestByTxnNo')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountModifyRequestByTxnNo
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 09-Mar-2022
-- Description : Get Account Modify Request Data by Txn No
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountModifyRequestByTxnNo	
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
			,a.AcctId
			,a.AcctName
			,a.AcctPhoneNo
			,a.AcctEmail
			,a.BkCode as BankId 
			,a.PlcAndNm
			,a.TxtMsg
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
			FROM AccountModifyRequest a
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
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_BOAccountModifyRequestAdd')
BEGIN
	DROP PROCEDURE dbo.sp_BOAccountModifyRequestAdd
END
GO
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 02-Mar-2022
-- Description : Process AccountModifyRequest Saving
-- ============================================= */ 
Create PROCEDURE dbo.sp_BOAccountModifyRequestAdd
(
	@TxnId varchar(100),
	@AccountNo varchar(100),
	@AccountName varchar(100),
	@AccountCcy varchar(100),
	@Email varchar(100),	
	@PhoneNo varchar(100),
	@OperationType int=1,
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
			@ref_no varchar(100)='',
			@user_id varchar(100)='',
			@src_id varchar(100)='',
			@PostJson varchar(max)='',
			@timestampOrg varchar(100)='',
			@timestamp varchar(100)='',
			@SndrBirthDtFinal varchar(100);

    BEGIN TRY
			 
			--Get Auth Endpoint and User Id			  
			select top 1 
				@Data1=a.EndPointValue,
				@Data2=a.EndPointAuthValue,
				@Data3=a.EndPointUsr,
				@Data4=a.EndPointPwd				
			from APISettings a 
			where a.EndPointName='ORIONGATE_ACCMODIFY_ENDPOINT'; 

			 select top 1 
				 @user_id=c.AppName,
				 @src_id=c.ClientCode 
			 from ClientApps c where c.AppId=@Data4;

			Select	
				@Data6 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data6 end,
				@Data7 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data7 end
			FROM SysParams a 
			WHERE a.ParamName In('THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');			 
			--Process TimeStamp
			set @timestampOrg=replace(replace(replace(CONVERT(varchar,GETUTCDATE(),120),'-',''),':',''),' ','')
			set @timestamp=substring(@timestampOrg,3,12);

			set @PostJson='{"tsp":"'+ @timestamp +'",
			"content":{"txnid":"'+ @txnid +'","acctid":"'+ @AccountNo +'","acctnm":"'+ @AccountName +'","acctccy":"'+ @AccountCcy +'","phoneno":"'+ @PhoneNo +',"email":"'+ @Email +',"operationtype":"'+ cast( @OperationType as varchar(100)) +'"},
			"hdata": {"ref_no":"'+ @txnid +'","user_id": "'+ @user_id+'","src_id": "'+ @src_id +'"}}';			 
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
