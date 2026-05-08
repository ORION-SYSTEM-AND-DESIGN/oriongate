  

/*-- =============================================
-- Author : Eliud Ndede
-- Create date : 12-Jan-2023
-- Description : Process Incoming CallBack
-- ============================================= */
ALTER Procedure [dbo].[SP_RN_ProcessIncomingReq]
(
	@TxnNo varchar(50)
)
AS
BEGIN
	SET NOCOUNT ON;
	Declare
	@RespStat int = 0,
	@RespMsg varchar(150) = 'OK',
	@MessageType varchar(50),   
	@RequestData xml,
	@Code int = 0;
BEGIN TRY

	SELECT top 1  
		@MessageType=MessageType,   
		@RequestData=RawMessage 
	FROM IncomingRawData a 
	WHERE a.Reference=@TxnNo;  


	If( @RequestData is null)
	Begin
		Select 2 as RespStatus, 'Raw Content Not Passed' as RespMessage;
		RETURN;
	End
	IF(@MessageType='acmt.010.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=100,RStatDesc=a.[Status]  
		From dbo.Fn_acmt010(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnId  
	End  
	ELSE IF(@MessageType='acmt.011.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=200,RStatDesc=a.RejectionReason  
		From dbo.Fn_acmt011(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnNo and AccountOpeningRequest.RStatId<>100  
	End  
	ELSE IF(@MessageType='acmt.014.001.02')  
	Begin  
		Update AccountOpeningRequest set RStatId=(Case a.[Status] when 'rejected' then 200 else 100 end),RStatDesc=a.[Status]  
		From dbo.Fn_acmt014(@RequestData) a  
		Where a.PrcID=AccountOpeningRequest.TxnNo and RStatId<>200  
	End  
	ELSE IF(@MessageType='acmt.006.001.06')  
	Begin  
		Update AccountModifyRequest set RStatId=100,RStatDesc=a.[Status]  
		From dbo.Fn_acmt006(@RequestData) a  
		Where (a.Ref=AccountModifyRequest.TxnNo or  a.Ref=AccountModifyRequest.MsgId)   
	End  
	ELSE IF(@MessageType='pacs.002.001.10')  
	Begin  
		Update AccountTransfersRequest set RStatId=(case a.TransactionStatus when 'CANC' then 200 when 'ACSC' then 100 when 'PDNG' then 0 else 0 end) ,RStatDesc=a.TransactionStatus  
		From dbo.Fn_pacs002(@RequestData) a  
		Where a.OriginalEndToEndId=AccountTransfersRequest.EndToEndId  
  
		Update AccountTransfersRequest set RStatId=(case a.TransactionStatus when 'CANC' then 200 when 'ACSC' then 100 when 'PDNG' then 0 else 0 end),RStatDesc=a.TransactionStatus  
		From dbo.Fn_pacs002(@RequestData) a  
		Where a.MsgID=AccountTransfersRequest.TxnNo  
	End  
	ELSE IF(@MessageType='pacs.007.001.09')  
	Begin  
		declare @reversal varchar(1000)='pacs.007.001.09';
		--Update AccountTransfersRequest set RStatId=100,RStatDesc=a.TransactionStatus  
		--From dbo.Fn_pacs002(@contents) a  
		--Where a.OriginalEndToEndId=AccountTransfersRequest.TxnNo  
  
		--Update AccountTransfersRequest set RStatId=100,RStatDesc='Reversed'  
		--From dbo.Fn_pacs007(@contents) a  
		--Where a.OrgnlEndToEndID=AccountTransfersRequest.MsgId  
	End  
	ELSE IF(@MessageType='pacs.008.001.08')  
	Begin  
		Set @code = (NEXT VALUE FOR dbo.sq_Transfers);  
		--Generate Transaction No  
		Declare @TxnNoTable TABLE  (TxnNo Varchar(20))  
		INSERT INTO @TxnNoTable  
		Exec sp_GenerateTxnNo   
		Select @TxnNo = TxnNo From @TxnNoTable;   
  
		INSERT INTO dbo.Transfers(TransferCode,TxnNo,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,  
		EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount,SettlementDate,  
		Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,  
		CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,Status,ProcDate)  
		Select top(1) @Code,@TxnNo,a.MsgId,a.CreateDateTime,a.NbOfTxs,a.SttlmInfoMethod,a.GroupInstructingAgent,a.GroupInstructedAgent,a.InstrId,  
		a.EndToEndId,a.TxId,a.PayTypeCategoryPurp,a.InterbankSttlmCurrency,a.InterbankSttlmAmount,a.InterBankSttlmDate,a.Charge,  
		a.InitiatingPartyName,a.InitiatingPartyOrgID,a.InitiatingPartySchemeName,a.DebtorName,a.DebtorAccount,a.DbtrAgent,  
		a.CreditorName,a.CdtrAgent,a.CdtrAcctId,a.PurposeCode,a.UnstructuredRemittance,a.StructuredRemittanceTypeCode,  
		a.StructuredRemittanceNumber,a.StructuredRemittanceDate,0,getdate()  
		From [dbo].[Fn_pacs008](@RequestData) a  
	End  
	Select 0 as RespStatus, 'Successful' as RespMessage; 

END TRY
BEGIN CATCH
	EXEC dbo.SP_RethrowError 0;
	Select 3 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;
END CATCH
END
