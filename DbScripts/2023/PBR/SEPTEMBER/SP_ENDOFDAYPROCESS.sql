--------------------------------------------------------
--  File created - Thursday-August-31-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ENDOFDAYPROCESS
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ENDOFDAYPROCESS" (
    p_CreatedBy IN INT DEFAULT 99
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'End of Day Process Completed Successfully'; 
    v_EndOfDate DATE;
    v_proc_result SYS_REFCURSOR;
BEGIN   
     v_EndOfDate := TRUNC(SYSDATE);
    BEGIN
         ---- Archive record
        INSERT INTO ACCOUNTCALLBACKRESPONSEHIST(Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,ArcDtTm)
        SELECT Id,MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents,SYSDATE 
        FROM ACCOUNTCALLBACKRESPONSE WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO ACCOUNTINCRPAYMENTSTATUSRESPONSEHIST(Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
        SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlInstrId,OrgnlEndToEndId,OrgnlTxId,TxSts,StsId,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,SYSDATE 
        FROM ACCOUNTINCRPAYMENTSTATUSRESPONSE WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO ACCOUNTLOOKUPREQUESTHIST(Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm,ClientAppCode)
        SELECT Id,TxnNo,MsgId,CreDtTm,ReqTpId,MobNb,AcctId,BankId,data1,data2,data3,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,SYSDATE,ClientAppCode
        FROM ACCOUNTLOOKUPREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO  ACCOUNTMODIFYREQUESTHIST(Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,ArcDtTm,ClientAppCode)
        SELECT Id,TxnNo,MsgId,CreDtTm,AcctId,AcctName,AcctEmail,AcctPhoneNo,Ccy,BkCode,BkName,PlcAndNm,TxtMsg,ProxyId,othrinfo,OperationType,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,SYSDATE,ClientAppCode
        FROM ACCOUNTMODIFYREQUEST WHERE TRUNC(CreDtTm)<TO_DATE(SYSDATE);

        INSERT INTO ACCOUNTOPENINGREQUESTHIST(Id,TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth,ctryofopr,idno,phoneno,emailadr,othrinfo,ProxyId,PlcAndNm,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,ArcDtTm,ClientAppCode)
        SELECT Id,TxnNo,acctcode,TxnId,msgId,CreDtTm,acctId,acctnm,ccy,bkId,bkNm,dob,cityofbirth,ctryofbirth,ctryofopr,idno,phoneno,emailadr,othrinfo,ProxyId,PlcAndNm,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,SYSDATE,ClientAppCode
        FROM ACCOUNTOPENINGREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO ACCOUNTPAYMENTCHECKSTATUSREQUESTHIST(Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm,ClientAppCode)
        SELECT Id,TxnNo,MsgId,CreDtTm,OrgnlEndToEndId,BankCode,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,SYSDATE,ClientAppCode
        FROM ACCOUNTPAYMENTCHECKSTATUSREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO ACCOUNTTRANSFERSREQUESTHIST (Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
        ,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,ArcDtTm)
        SELECT Id,TxnNo,MsgId,CreDtTm,NbOfTxs,SttlmMtd,InstgAgt,InstdAgt,InstrId,EndToEndId,TxId,CtgyPurp,Ccy,IntrBkSttlmAmt,IntrBkSttlmDt,ChrgBr,InitgPtyNm,OrgId,SchmeNm
        ,DbtrNm,DbtrAcct,DbtrAgt,CdtrAgt,Cdtr,CdtrAcct,Purp,RmtInfUstrd,RmtInfStrd,RfrdDocInfTp,RfrdDocInfNb,RfrdDocInfRltdDt,RMsgId,RStatId,RStatDesc,ReqMsg,RespMsg,AppCode,Apptoken,SYSDATE
        FROM ACCOUNTTRANSFERSREQUEST  WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO TRANSFERSHIST(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
        ,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
        ,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,ArcDtTm)
        SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency
        ,SettlementAmount,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount
        ,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RetryCount,InReqData,SYSDATE
        FROM TRANSFERS  WHERE TRUNC(ProcDate)<v_EndOfDate;

        INSERT INTO TRANSFERSRETRYHIST(Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
        RetryRef,RetryJsonData,RetryRespData,RetryStatus,ArcDtTm)
        SELECT Id,RetryTxnNo,MessageId,TxnNo,EndToEndId,RetryDate,RetryCount,ChkStatMessage,ChkStatus,ChkStatRef,ChkStatJsonData,ChkStatRespData,RetryMessage,
        RetryRef,RetryJsonData,RetryRespData,RetryStatus,SYSDATE
        FROM TRANSFERSRETRY  WHERE TRUNC(RetryDate)<v_EndOfDate;

        INSERT INTO TRANSFERSRVSLREQUESTHIST(Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
        ,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
        ,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,ArcDtTm)
        SELECT Id,TransferCode,MessageId,CreateDate,NbOfTxns,Settlement,InstructingAgent,InstructedAgent,InstructionId,EndToEndId,TransactionId,CategoryPurpose,SettlementCurrency,SettlementAmount
        ,SettlementDate,Charge,InitiatingParty,InitiatingPartyId,InitiatingPartyScheme,DebtorName,DebtorAccount,DebtorAgent,CreditorName,CreditorAgent,CreditorAccount,PurposeCode,UnstructuredRemittance,RemittanceCode,RemittanceNumber,RemittanceDate
        ,CBSMessage,Status,CBSRef,JsonData,TxnNo,ProcDate,CBSRespData,RvslMsgId,RvslCreDtTm,RvslRsn,RvslId,RvslCBSMessage,RvslStatus,RvslCBSRef,RvslJsonData,RvslTxnNo,RvslCBSRespData,SYSDATE
        FROM TRANSFERSRVSLREQUEST  WHERE TRUNC(ProcDate)<v_EndOfDate;

        INSERT INTO INCOMINGRAWDATAHIST(ROWID_,Reference,MessageType,RawMessage,OutputDate,SystemDate,ArcDtTm)
        SELECT 0,Reference,a.MessageType,a.RawMessage,a.OutputDate,a.SystemDate,SYSDATE
        FROM INCOMINGRAWDATA a WHERE TRUNC(a.SystemDate)<v_EndOfDate;


        INSERT INTO APPTOKENSHIST(Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,ArcDtTm)
        SELECT Id,TokenCode,AppCode,CreateTime,ExpiryTime,AuthToken,SYSDATE
        FROM APPTOKENS WHERE TRUNC(CreateTime)<v_EndOfDate;

        INSERT INTO ADT_TRLHIST(Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,ArcDtTm)
        SELECT  Id,UserCode,ActionDescr,ModuleId,MdlFunction,AuditDate,ClntIP,Location_,Browser,SYSDATE
        FROM ADT_TRL WHERE TRUNC(AuditDate)<v_EndOfDate;

        INSERT INTO BODEPOSITHIST(Id,TxnNo,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,CdtrAgt,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,
        CcyStat,Descr,DescrStat,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,RStatDesc,RCnt,CheckerStat,CheckerBy,CheckerMsg,CheckerDtTm,ArcDtTm,MakerStat,TxnId)
        SELECT Id,TxnNo,CreDtTm,DbtrNm,DbtrAcct,DbtrAgt,DbtrStat,DbtrMsg,CdtrNm,CdtrAcct,CdtrAgt,CdtrStat,CdtrMsg,Amnt,Charge,AmntStat,Ccy,
        CcyStat,Descr,DescrStat,CbsRef,CbsMsg,CbsStat,CbsCnt,CreatedBy,RStatId,RStatDesc,RCnt,CheckerStat,CheckerBy,CheckerMsg,CheckerDtTm,SYSDATE,MakerStat,TxnId
        FROM BODEPOSIT 
        WHERE TRUNC(CreDtTm)<v_EndOfDate;

        INSERT INTO BOACCOUNTLOOKUPHIST(Id,MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreDtTm,RStatId,RStatDesc,ArcDtTm)
        SELECT Id,MsgId,AcctId,Nm,MobNb,EmailAdr,FinInstnId,ProxyId,CreatedBy,CreDtTm,RStatId,RStatDesc,SYSDATE
        FROM BOACCOUNTLOOKUP WHERE TRUNC(CreDtTm)<v_EndOfDate;
        --COMMIT;
         --Clear Tables 
		DELETE FROM ACCOUNTCALLBACKRESPONSE WHERE TRUNC(CreDtTm)<v_EndOfDate;
        DELETE FROM ACCOUNTINCRPAYMENTSTATUSRESPONSE  WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM ACCOUNTLOOKUPREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM ACCOUNTMODIFYREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM ACCOUNTOPENINGREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM ACCOUNTPAYMENTCHECKSTATUSREQUEST WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM ACCOUNTTRANSFERSREQUEST  WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM TRANSFERS  WHERE TRUNC(ProcDate)<v_EndOfDate;
		DELETE FROM TRANSFERSRETRY  WHERE TRUNC(RetryDate)<v_EndOfDate;
		DELETE FROM TRANSFERSRVSLREQUEST  WHERE TRUNC(ProcDate)<v_EndOfDate;
		DELETE FROM INCOMINGRAWDATA WHERE TRUNC(SystemDate)<v_EndOfDate;
		DELETE FROM APPTOKENS WHERE TRUNC(CreateTime)<v_EndOfDate;
		DELETE FROM ADT_TRL WHERE TRUNC(AuditDate)<v_EndOfDate;
		DELETE FROM BODEPOSIT WHERE TRUNC(CreDtTm)<v_EndOfDate;
		DELETE FROM BOACCOUNTLOOKUP WHERE TRUNC(CreDtTm)<v_EndOfDate;

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            v_RespStat := 2;
            v_RespMsg := SQLERRM;   
    END;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
