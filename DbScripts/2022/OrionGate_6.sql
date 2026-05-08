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
Create PROCEDURE dbo.sp_BOAccountLookUpRequestByTxnNo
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
			WHERE a.TxnNo=@TxnNo
			union all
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
			FROM AccountLookUpRequestHist a
			WHERE a.TxnNo=@TxnNo
			order by a.Id desc;
		END	 

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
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
			SELECT a.Id,a.TxnNo ,a.MsgId,a.CreDtTm,a.ReqTpId,a.MobNb,a.AcctId,a.BankId ,a.RMsgId,a.RStatId,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg,a.RespMsg,cast(@FromDate as date) as DateTo,cast(@ToDate as date) as DateFrom ,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountLookUpRequest a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo ,a.MsgId,a.CreDtTm,a.ReqTpId,a.MobNb,a.AcctId,a.BankId ,a.RMsgId,a.RStatId,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg,a.RespMsg,cast(@FromDate as date) as DateTo,cast(@ToDate as date) as DateFrom ,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountLookUpRequestHist a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm,a.ReqTpId,a.MobNb,a.AcctId,a.BankId ,a.RMsgId,a.RStatId,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg,a.RespMsg ,cast(@FromDate as date) as DateTo,cast(@ToDate as date) as DateFrom ,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountLookUpRequest a
			WHERE a.TxnNo like '%' +@SearchText +'%' or a.ReqTpId like '%' +@SearchText +'%'
			or a.AcctId like '%' +@SearchText +'%' or a.MobNb like '%' +@SearchText +'%'
			or a.MsgId like '%' +@SearchText +'%' or a.RStatDesc like '%' +@SearchText +'%'
			and (cast(a.CreDtTm as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm,a.ReqTpId,a.MobNb,a.AcctId,a.BankId ,a.RMsgId,a.RStatId,LTRIM(RTRIM(a.RStatDesc)) AS RStatDesc
			,a.ReqMsg,a.RespMsg ,cast(@FromDate as date) as DateTo,cast(@ToDate as date) as DateFrom ,@SearchText   as SearchText
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountLookUpRequestHist a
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
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountTransfersRequest a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf
			,'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountTransfersRequestHist a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.id desc;
		END
		ELSE
		BEGIN
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountTransfersRequest a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM AccountTransfersRequestHist a
			WHERE (cast(a.CreDtTm as date) between @FromDate and @ToDate) order by a.id desc;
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
			SELECT a.Id,a.TxnNo,a.MessageId as MsgId,a.CreateDate as CreDtTm,a.InstructingAgent as BankId,a.InstructionId as InstrId,a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,a.SettlementCurrency as Ccy,cast(a.SettlementAmount as decimal(29,2)) as Amount ,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,a.[Status] as CbsStat,coalesce(a.CBSRef,'') as CBSRef,coalesce(a.CBSMessage,'') as CBSMessage,coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM Transfers a
			WHERE (cast(a.ProcDate as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo,a.MessageId as MsgId,a.CreateDate as CreDtTm,a.InstructingAgent as BankId,a.InstructionId as InstrId,a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,a.SettlementCurrency as Ccy,cast(a.SettlementAmount as decimal(29,2)) as Amount ,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,a.[Status] as CbsStat,coalesce(a.CBSRef,'') as CBSRef,coalesce(a.CBSMessage,'') as CBSMessage,coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM TransfersHist a
			WHERE (cast(a.ProcDate as date) between @FromDate and @ToDate) 
			order by a.Id desc;
		END
		ELSE
		BEGIN
			SELECT a.Id,a.TxnNo,a.MessageId as MsgId,a.CreateDate as CreDtTm,a.InstructingAgent as BankId,a.InstructionId as InstrId,a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,a.SettlementCurrency as Ccy,cast(a.SettlementAmount as decimal(29,2)) as Amount,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,a.[Status] as CbsStat,coalesce(a.CBSRef,'') as CBSRef,coalesce(a.CBSMessage,'') as CBSMessage,coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM Transfers a
			WHERE (cast(a.ProcDate as date) between @FromDate and @ToDate)
			union all
			SELECT a.Id,a.TxnNo,a.MessageId as MsgId,a.CreateDate as CreDtTm,a.InstructingAgent as BankId,a.InstructionId as InstrId,a.EndToEndId as EndToEndId,
			a.TransactionId as TxId,a.SettlementCurrency as Ccy,cast(a.SettlementAmount as decimal(29,2)) as Amount,a.DebtorAccount as DbtrAcct,
			a.CreditorAccount as CdtrAcct,a.[Status] as CbsStat,coalesce(a.CBSRef,'') as CBSRef,coalesce(a.CBSMessage,'') as CBSMessage,coalesce(a.UnstructuredRemittance,'') as RmtInf,
			'{"TxnNo":"'+ a.TxnNo +'","DateFrom":"'+ cast(@FromDate as varchar(100)) +'","DateTo": "'+cast(@ToDate as varchar(100))+'","CreatedBy": "'+ cast(@MakerId as varchar(100)) +'","SearchText": ""}'  as Data1
			,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			FROM TransfersHist a
			WHERE (cast(a.ProcDate as date) between @FromDate and @ToDate)
			order by a.Id desc;
		END

	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersInView')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersInView
END
GO
/*-- =============================================
-- Author      : Eliud Ndede/Patrick
-- Create date : 23-Sept-2021
-- Description : Get Inward Transfer Data By Txn no
-- ============================================= */ 
Create PROCEDURE [dbo].[sp_TransfersInView]	
(	
	@Id int,
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully';

    BEGIN TRY
		 
			SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent
			,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
			,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme
			,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
			,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
			,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount
			FROM Transfers a
			WHERE Id=@Id
			union all
			SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent
			,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
			,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme
			,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
			,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
			,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount
			FROM TransfersHist a
			WHERE Id=@Id 
			order by a.Id desc;
		 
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
			@RespMsg varchar(300) = 'Record Loaded Successfully', 
			@TxnNo varchar(100)='',
			@ReqData varchar(max)='',
			@RespData  varchar(max)='',
			@CBContentMsg  varchar(max)='',
			@CBReqMsg  varchar(max)='',
			@CBRespMsg  varchar(max)='';

    BEGIN TRY		 
		BEGIN
			If (@actn=1)--Account Lookup
			Begin
				Select top 1 a.Id, coalesce(a.ReqMsg,'') as ReqMsg,coalesce(a.RespMsg,'') as RespMsg ,@actn as Direction  from AccountLookUpRequest a where a.Id=@Id
				union all
				Select top 1 a.Id, coalesce(a.ReqMsg,'') as ReqMsg,coalesce(a.RespMsg,'') as RespMsg ,@actn as Direction  from AccountLookUpRequestHist a where a.Id=@Id;
				RETURN;
			End
			If (@actn=2)--Out Account Transfer
			Begin				
				---Get Txn No
				set @TxnNo=coalesce((select top 1 a.TxnNo from AccountTransfersRequest a where a.Id=@Id),(select top 1 a.TxnNo from AccountTransfersRequestHist a where a.Id=@Id));
				--select CallBack
				select top 1 @CBReqMsg=LTRIM(RTRIM(a.ResMsg)),@CBRespMsg=LTRIM(RTRIM(a.StatDesc)),@CBContentMsg=LTRIM(RTRIM(a.CallContents))
				from AccountCallBackResponse a where a.MsgId=@TxnNo;
				If(@CBContentMsg='' or @CBContentMsg is null)--Check Hist
				Begin
					select top 1 @CBReqMsg=LTRIM(RTRIM(a.ResMsg)),@CBRespMsg=LTRIM(RTRIM(a.StatDesc)),@CBContentMsg=LTRIM(RTRIM(a.CallContents))
					from AccountCallBackResponseHist a where a.MsgId=@TxnNo;
				End
				--Rswitch Req  and Response
				Select top 1  @ReqData=cast(a.ReqMsg as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequest a where a.TxnNo=@TxnNo;
				If( @ReqData='' or @ReqData is null )--Check Hist
				Begin
					Select top 1  @ReqData=cast(a.ReqMsg  as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequestHist a where a.TxnNo=@TxnNo;
				End
				--set @ReqData=SUBSTRING(@ReqData, CHARINDEX('<Document', @ReqData), LEN(@ReqData) - CHARINDEX('<Document', @ReqData) + 1);
				SELECT @Id as Id,coalesce(@ReqData,'') as ReqData,coalesce(@RespData,'') as RespData,coalesce(@CBReqMsg,'') as CBReqMsg,coalesce(@CBRespMsg,'') as CBRespMsg,coalesce(@CBContentMsg,'') as CBContentMsg
				RETURN;
			End
			If (@actn=3)--In Account Transfer
			Begin				
				 
				select top 1 @CBReqMsg=LTRIM(RTRIM(a.JsonData)),@CBRespMsg=LTRIM(RTRIM(a.CBSRespData))
				from Transfers a where a.Id=@Id;
				If(@CBReqMsg='' or @CBReqMsg is null)--Check Hist
				Begin
					select top 1 @CBReqMsg=LTRIM(RTRIM(a.JsonData)),@CBRespMsg=LTRIM(RTRIM(a.CBSRespData))
					from TransfersHist a where a.Id=@Id;
				End
				--Rswitch Req  and Response
				--Select top 1  @ReqData=cast(a.ReqMsg as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequest a where a.TxnNo=@TxnNo;
				--If( @ReqData='' or @ReqData is null )--Check Hist
				--Begin
				--	Select top 1  @ReqData=cast(a.ReqMsg  as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequestHist a where a.TxnNo=@TxnNo;
				--End
				--set @ReqData=SUBSTRING(@ReqData, CHARINDEX('<Document', @ReqData), LEN(@ReqData) - CHARINDEX('<Document', @ReqData) + 1);
				SELECT @Id as Id,coalesce(@ReqData,'') as ReqData,coalesce(@RespData,'') as RespData,coalesce(@CBReqMsg,'') as CBReqMsg,coalesce(@CBRespMsg,'') as CBRespMsg,coalesce(@CBContentMsg,'') as CBContentMsg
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
Go
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_TransfersOutView')
BEGIN
	DROP PROCEDURE dbo.sp_TransfersOutView
END
GO
/*-- =============================================
-- Author      : Eliud Ndede 
-- Create date : 23-Sept-2021
-- Description : Get Outward Transfer Data By Txn no
-- ============================================= */ 
Create PROCEDURE dbo.sp_TransfersOutView	
(	
	@TxnNo varchar(100),
	@MakerId int=0
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@RespStat int = 0,
			@RespMsg varchar(300) = 'Record Loaded Successfully',
			@ReqData varchar(max)='',
			@RespData  varchar(max)='',
			@CBContentMsg  varchar(max)='',
			@CBReqMsg  varchar(max)='',
			@CBRespMsg  varchar(max)='';
    BEGIN TRY
			select top 1 @CBReqMsg=LTRIM(RTRIM(a.ResMsg)),@CBRespMsg=LTRIM(RTRIM(a.StatDesc)),@CBContentMsg=LTRIM(RTRIM(a.CallContents))
			from AccountCallBackResponse a where a.MsgId=@TxnNo;
			If(@CBContentMsg='' or @CBContentMsg is null)--Check Hist
			Begin
				select top 1 @CBReqMsg=LTRIM(RTRIM(a.ResMsg)),@CBRespMsg=LTRIM(RTRIM(a.StatDesc)),@CBContentMsg=LTRIM(RTRIM(a.CallContents))
				from AccountCallBackResponseHist a where a.MsgId=@TxnNo;
			End
			--Rswitch Req  and Response
			Select top 1  @ReqData=cast(a.ReqMsg as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequest a where a.TxnNo=@TxnNo;
			If( @ReqData='' or @ReqData is null )--Check Hist
			Begin
				Select top 1  @ReqData=cast(a.ReqMsg  as varchar(max)), @RespData=cast(a.RespMsg as varchar(max)) from AccountTransfersRequestHist a where a.TxnNo=@TxnNo;
			End
			--set @ReqData=SUBSTRING(@ReqData, CHARINDEX('<Document', @ReqData), LEN(@ReqData) - CHARINDEX('<Document', @ReqData) + 1);
			set @ReqData=coalesce(@ReqData,'');
			set @RespData=coalesce(@RespData,'');
			set @CBReqMsg=coalesce(@CBReqMsg,'');
			set @CBRespMsg=coalesce(@CBRespMsg,'');
			set @CBContentMsg=coalesce(@CBContentMsg,'');
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,
			coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf,
			'' as Data1 ,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			,coalesce(@ReqData,'') as ReqData,coalesce(@RespData,'') as RespData,coalesce(@CBReqMsg,'') as CBReqMsg,
			coalesce(@CBRespMsg,'') as CBRespMsg,coalesce(@CBContentMsg,'') as CBContentMsg
			FROM AccountTransfersRequest a
			WHERE TxnNo=@TxnNo
			union all
			SELECT a.Id,a.TxnNo,a.MsgId,a.CreDtTm as CreDtTm,a.InstgAgt as BankId,a.InstrId,a.EndToEndId,a.TxId,a.Ccy,a.IntrBkSttlmAmt  as Amount 
			,a.IntrBkSttlmDt,a.DbtrAgt,a.DbtrAcct,a.DbtrNm,a.CdtrAgt,a.CdtrAcct,a.Cdtr as CdtrNm,
			coalesce(a.RStatId,'0') as CbsStat,coalesce(a.RMsgId,'') as CBSRef,coalesce(a.RStatDesc,'') as CBSMessage,coalesce(a.RmtInfStrd,'') as RmtInf,
			''  as Data1 ,'' as Data2,'' as Data3,'' as Data4,'' as Data5,'' as Data6
			,coalesce(@ReqData,'') as ReqData,coalesce(@RespData,'') as RespData,coalesce(@CBReqMsg,'') as CBReqMsg,
			coalesce(@CBRespMsg,'') as CBRespMsg,coalesce(@CBContentMsg,'') as CBContentMsg
			FROM AccountTransfersRequestHist a
			WHERE TxnNo=@TxnNo order by a.id desc;
		  RETURN;
	END TRY
	BEGIN CATCH
		SELECT @RespMsg = ERROR_MESSAGE(), @RespStat = 2;
		EXEC dbo.SP_RethrowError @MakerId;	
		Select  @RespStat as RespStatus, @RespMsg as RespMessage
	END CATCH
END
Go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetDBoardData')
BEGIN
	DROP PROCEDURE dbo.sp_GetDBoardData
END
GO
-- =============================================
-- Author:		Ndede
-- Create date: 28/10/2021
-- Description:	A stored procedure to get dashboard data
-- =============================================
Create PROCEDURE dbo.sp_GetDBoardData
AS
BEGIN
	SET NOCOUNT ON;
	Declare 
			@TotalTxns int = 0,
			@OutTxns int = 0,			
			@OutTxnsSuccess int = 0,
			@OutTxnsFailed int = 0,
			@InTxns int = 0,
			@InTxnsSuccess int = 0,
			@InTxnsFailed int = 0,
			@LookupTxns int = 0,
            @LookupTxnsSuccess int = 0,
			@LookupTxnsFailed int = 0;
			 

	Declare @MyData as Table(
		Id int identity,
		DataType int,
        DataCat int,
        DT1 varchar(250),
        DT2 varchar(250),
        DT3 varchar(250),
        DT4 varchar(250),
        DT5 varchar(250),
        DT6 varchar(250),
        DT7 varchar(250),
        DT8 varchar(250),
        DT9 varchar(250),
        DT10 varchar(250),
        DI1 varchar(100),
        DI2 int,
        DI3 int,
        DI4 int,
        DI5 int,
        DI6 int,
        DI7 int,
        DI8 int,
        DI9 int,
        DI10 int,
        DC1 decimal(18,2),
        DC2 decimal(18,2),
        DC3 decimal(18,2),
        DC4 decimal(18,2),
        DD1 datetime,
        DD2 datetime
	)

	--- Get main data 
	Select @LookupTxns = Count(Id) From AccountLookUpRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)	
	Select @OutTxns = Count(Id) From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	Select @InTxns = Count(Id) From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)
	set @OutTxns=coalesce(@OutTxns,0);
	set @InTxns=coalesce(@InTxns,0);
	set @LookupTxns=coalesce(@LookupTxns,0);
	Set @TotalTxns = @OutTxns + @InTxns

	Insert Into @MyData(DataType, DI1, DI2, DI3, DI4) 
	Values(1, @LookupTxns, @TotalTxns, @OutTxns, @InTxns)

	---- Get latest txns
	---- Out
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.IntrBkSttlmAmt, 
		a.TxnNo, 
		Format(a.CreDtTm,'yyyy-MM-dd hh:mm:ss tt'), 
		a.TxId, 
		'OUT' 
	From AccountTransfersRequest a Order By Id desc 
	--- In
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI1, DT4)
	Select top 5 
		2, 
		a.SettlementAmount, 
		a.TxnNo, 
		Format(a.ProcDate,'yyyy-MM-dd hh:mm:ss tt'), 
		a.MessageId, 
		'IN' 
	From Transfers a Order By Id desc

	--- Get summary 
	Select	@LookupTxnsSuccess = Sum(Case a.RStatId when 0 then 1 else 0 end),
			@LookupTxnsFailed = Sum(Case RStatId when 2 then 1 else 0 end) 
	From AccountLookUpRequest a Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	  
	Select	@OutTxnsSuccess = Sum(Case RStatId when 100 then 1 else 0 end)+Sum(Case RStatId when 0 then 1 else 0 end),
			@OutTxnsFailed = Sum(Case RStatId when 200 then 1 else 0 end) 
	From AccountTransfersRequest Where Cast(CreDtTm as Date) = Cast(GETDATE() as Date)
	 
	Select	@InTxnsSuccess = Sum(Case [Status] when 1 then 1 else 0 end),
			@InTxnsFailed = Sum(Case [Status] when 2 then 1 else 0 end) 
	From Transfers Where Cast(ProcDate as Date) = Cast(GETDATE() as Date)

	set @LookupTxnsSuccess=coalesce(@LookupTxnsSuccess,0);
	set  @LookupTxnsFailed=coalesce(@LookupTxnsFailed,0);
	set  @OutTxnsSuccess=coalesce(@OutTxnsSuccess,0);
	set  @OutTxnsFailed=coalesce(@OutTxnsFailed,0);
	set  @InTxnsSuccess=coalesce(@InTxnsSuccess,0);
	set  @InTxnsFailed=coalesce(@InTxnsFailed,0);
	Insert Into @MyData(DataType, DT1, DT2, DT3, DI4, DT5, DT6) 
	Values(
		3,
		@LookupTxnsSuccess,
        @LookupTxnsFailed,
        @OutTxnsSuccess,
        @OutTxnsFailed,
        @InTxnsSuccess,
        @InTxnsFailed 
	)

    -- Return data
	Select * From @MyData
END
GO