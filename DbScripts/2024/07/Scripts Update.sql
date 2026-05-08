--sp_BOAccountMngtParams    
			--@BO_TXN_OUT_SEND_URL=a.BO_TXN_OUT_SEND_URL
--select * from BOSetts

--ALTER TABLE BOSetts DROP COLUMN BO_TXN_OUT_SEND_URL ;
--GO

--ALTER TABLE BOSetts DROP CONSTRAINT DF__BOSetts__BO_TXN___1ED1D916;

--ALTER TABLE BOSetts Add BO_BASEURL varchar(1000) default('');
--GO

--Update BOSetts set BO_BaseUrl='https://192.168.0.88:4400/OrionGateSTPA/Operation/'
--GO

--update BOSetts set BO_ID='9ab2db5a29644f49bcc1b5ec0552f663',BO_KEY='7Ue4mlyY3wPj9OGBuwb3ccYs46xXxJ+CgH9G/MafIRA='

 
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-22
-- Description : Get Account Management Params
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_BOAccountMngtParams]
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
			@BANK_CODE varchar(10)='',
			@BO_ID varchar(1000)='',
			@BO_KEY varchar(1000)='',
			@BO_BASEURL varchar(1000)='' --,
			--@BO_TOKEN_URL varchar(1000)='',
			--@BO_ACC_OPEN_URL varchar(1000)='',
			--@BO_ACC_MODIFY_URL varchar(1000)='',
			--@BO_ACC_LOOKUP_URL VARCHAR(1000)='',
			--@BO_TXN_CHECK_STAT_URL VARCHAR(1000)='',
			--@BO_ACC_CLOSED_URL varchar(1000)='',
			--@BO_ACC_SUSPEND_URL varchar(1000)='',
			--@BO_ACC_ACTIVATE_URL varchar(1000)='',
			--@BO_ACC_PROXYADD_URL varchar(1000)='',
			--@BO_ACC_PROXYCHANGE_URL varchar(1000)='',
			--@BO_TXN_OUT_SEND_URL varchar(1000)='';

    BEGIN TRY
		 Select	
			@BO_ID = a.BO_ID,
			@BO_KEY = a.BO_KEY ,
			@BO_BASEURL=a.BO_BASEURL
			--@BO_TOKEN_URL = a.BO_TOKEN_URL,
			--@BO_ACC_LOOKUP_URL=a.BO_ACC_LOOKUP_URL,
			--@BO_ACC_OPEN_URL =a.BO_ACC_OPEN_URL,
			--@BO_ACC_MODIFY_URL =a.BO_ACC_MODIFY_URL,
			--@BO_TXN_CHECK_STAT_URL=a.BO_TXN_CHECK_STAT_URL,
			--@BO_ACC_CLOSED_URL= a.BO_ACC_CLOSED_URL,
			--@BO_ACC_SUSPEND_URL= a.BO_ACC_SUSPEND_URL,
			--@BO_ACC_ACTIVATE_URL=a.BO_ACC_ACTIVATE_URL,
			--@BO_ACC_PROXYADD_URL= a.BO_ACC_PROXYADD_URL,
			--@BO_ACC_PROXYCHANGE_URL=a.BO_ACC_PROXYCHANGE_URL,
			--@BO_TXN_OUT_SEND_URL=a.BO_TXN_OUT_SEND_URL
		FROM BOSetts a 
		WHERE a.BO_CALLCODE=100;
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
		IF (@BO_BASEURL='' or @BO_BASEURL is null )
		BEGIN
			 Select 1 as RespStatus, 'BackOffice Base URL [BO_BASEURL] Not Maintained' as RespMessage;	
			 RETURN;
		END  
		--Select Bank
		select top 1 @BANK_CODE=a.ParamValue from SysParams a where ParamName='BANK_CODE';
		 

		--Generate Transaction No
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))
		INSERT INTO @TxnNoTable
		Exec sp_GenerateTxnNo 
		Select @TxnNo = TxnNo From @TxnNoTable;
		
		
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 set @TxnNo=NEWID();
		END 
		Select 
			@TxnNo as Data1,
			@BO_ID as Data2,
			@BO_KEY as Data3,
			@BO_BASEURL as Data4,
			@BANK_CODE as Data5,
		--@BO_TOKEN_URL as Data4,
		--@BO_ACC_LOOKUP_URL  as Data5,
		--@BO_ACC_OPEN_URL as Data6,
		--@BO_ACC_MODIFY_URL as Data7,
		--@BO_TXN_CHECK_STAT_URL AS Data8,
		--@BO_ACC_CLOSED_URL as Data9,
		--@BO_ACC_SUSPEND_URL as Data10,
		--@BO_ACC_ACTIVATE_URL as Data11,
		--@BO_ACC_PROXYADD_URL as Data12,
		--@BO_ACC_PROXYCHANGE_URL as Data13,
		--@BO_TXN_OUT_SEND_URL as Data14,
			@RespStat as RespStatus, 
			@RespMsg as RespMessage 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @CreatedBy;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
GO

 

ALTER   PROCEDURE [dbo].[sp_UsaccoPostCBSSett]
(
	@MakerId int=999
)
AS
BEGIN 
    BEGIN TRY
		 Declare 
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Loaded Successfully',
			@Data1 varchar(1000)='',
			@Data2 varchar(100)='',
			@Data3 varchar(200)='',
			@Data4 varchar(200)='',
			@Data5 varchar(200)='',
			@Data6 varchar(200)=''
			 
			Select top 1 
				@Data1 =a.CBS_USER, 
				@Data2 =a.CBS_PWD,
				@Data3=a.CBS_BASE_URL,
				@Data4=a.PYMT_CUSTINFO_CALLBACK,
				@Data5=a.PYMT_CUSTINFO_BAL,
				@Data6=a.PYMT_OUT_DEBIT
			FROM ClientApps a  
			WHere a.ClientCode=10;	
		IF (@Data1='' or @Data1 is null )
		BEGIN
			Select 1 as RespStatus, 'CBS User [CBS_USER] Not Maintained' as RespMessage;	
			RETURN;
		END  
		IF (@Data2='' or @Data2 is null )
		BEGIN
			Select 1 as RespStatus, 'CBS User Password [CBS_PWD] Not Maintained' as RespMessage;	
			RETURN;
		END  
		IF (@Data3='' or @Data3 is null )
		BEGIN
			Select 1 as RespStatus, 'CBS Base URL [CBS_BASE_URL] Not Maintained' as RespMessage;	
			RETURN;
		END  
		IF (@Data4='' or @Data4 is null )
		BEGIN
			Select 1 as RespStatus, 'CBS Customer Status URL [PYMT_CUSTINFO_CALLBACK] Not Maintained' as RespMessage;	
			RETURN;
		END 
		IF (@Data5='' or @Data5 is null )
		BEGIN
			Select 1 as RespStatus, 'CBS Customer Balance URL [PYMT_CUSTINFO_BAL] Not Maintained' as RespMessage;	
			RETURN;
		END 
		---- Create response
		Select  
		@Data1 as Data1, 
		@Data2 as Data2,
		@Data3 as Data3, 
		@Data4 as Data4,
		@Data5 as Data5,
		@Data6 as Data6,
		@RespStat as RespStatus,  @RespMsg as RespMessage 
				
	END TRY
	BEGIN CATCH
		EXEC dbo.SP_RethrowError 99;	
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		Select  '' as Data1, '' as Data2,@RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go


 
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 31-Jan-2023 
-- Description : Update CBS Details
-- ============================================= */
ALTER Procedure [dbo].[SP_BODepositCBS]
(
	@TxnNo varchar(100), 
	@TxnId varchar(100),
	@CbsRef varchar(100), 
	@CbsMsg varchar(100), 
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON; 
	Declare  
			@RespStat int = 0,
			@RespMsg varchar(150) = 'Record Saved Successfully'; 
    BEGIN TRY  
		IF (@TxnNo='' or @TxnNo is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Processing No Missing' as RespMessage 	
			 RETURN;
		END 
		IF (@TxnId='' or @TxnId is null )
		BEGIN
			 Select 1 as RespStatus, 'Transaction Id Is Missing' as RespMessage 	
			 RETURN;
		END 
		--Check whether Record Exists
		If Not Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo)
		BEGIN
			 Select 1 as RespStatus, 'Debitor/Creditor Details Not Found' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.DbtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Debitor Details is InComplete' as RespMessage 
			 RETURN;
		END 
		If  Exists(Select top 1 a.TxnNo from dbo.BODeposit a where a.TxnNo=@TxnNo and a.CdtrStat<>1)
		BEGIN
			 Select 1 as RespStatus, 'Creditor Details is InComplete' as RespMessage 	
			 RETURN;
		END 		 	   
		IF (@CbsRef='' or @CbsRef is null)
		BEGIN
			 Select 1 as RespStatus, 'Null CBS Reference' as RespMessage 
			 RETURN;
		END 
		IF (@CbsMsg='' or @CbsMsg is null )
		BEGIN
			 Select 1 as RespStatus, 'Null CBS Message' as RespMessage 	
			 RETURN;
		END  
		 	 
		--Update Record		
		UPDATE BODeposit  SET  CbsRef=@CbsRef, CbsMsg=@CbsMsg, CbsStat=(case when LEN(@CbsRef)>0 THEN 1 ELSE 2 END),  CbsCnt=CbsCnt+1
		Where TxnId=@TxnId;

		SELECT @TxnNo as TxnNo,@RespStat as RespStatus, @RespMsg as RespMessage 
	END TRY
	BEGIN CATCH 
		EXEC dbo.SP_RethrowError @MakerId;	 
		Select @TxnNo as TxnNo,2 as RespStatus, error_message() as RespMessage 
	END CATCH
END
Go


/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 31-Sept-2021
-- Description : Deposit Approval Records
-- ============================================= */ 
ALTER PROCEDURE [dbo].[sp_BODepositApproval]	
(	
	@FromDate date,
	@ToDate date, 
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

		SELECT	Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,
		CdtrAcct,a.CdtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,
		CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODeposit a
		WHERE a.CreatedBy<>@MakerId and a.MakerStat=1 and a.CheckerStat<>1  and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1 and (cast(a.CreDtTm as date) between @FromDate and @ToDate)
		union all
		SELECT Id,TxnNo,TxnId,CreDtTm,DbtrNm+ '-'+DbtrAcct as DbtrNm,DbtrAcct,a.DbtrAgt,coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.DbtrAgt),a.DbtrAgt) as DbtrAgtName,DbtrStat,DbtrMsg,CdtrNm+'-'+ CdtrAcct as CdtrNm,CdtrAcct,a.CdtrAgt,
		coalesce((Select top 1 b.COD_B+'-'+b.LIB_BAN from CODE_BNR_BANQUE b where b.COD_B=a.CdtrAgt),a.CdtrAgt) as CdtrAgtName,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,CcyStat,Descr,DescrStat
		,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,coalesce(RStatDesc,'Pending') as RStatDesc,RCnt,CheckerStat,
		case a.CheckerStat when 1 then 'Approved' when 3 then 'Deleted'  else 'Pending' end as CheckerStatName,CheckerBy,coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CheckerBy),'')  CheckerByName,CheckerMsg,CheckerDtTm,
		'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
		,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6,
		coalesce((select top 1 u.UserName from Users u where u.UserCode=a.CreatedBy),'')  as Maker
		FROM BODepositHist a
		WHERE  a.CreatedBy<>@MakerId and a.MakerStat=1 and a.CheckerStat<>1  and a.DbtrStat=1 and a.CdtrStat=1 and a.AmntStat=1  and (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		 
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
gO