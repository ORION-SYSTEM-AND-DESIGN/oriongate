create or replace PROCEDURE "SP_BPRPOSTINGDATA" (    
    p_MessageId  IN VARCHAR2 
) AS
    v_RespStat NUMBER := 0;
    v_RespMsg VARCHAR2(150) := 'Record Loaded Successfully';
    v_ClientCode NUMBER(20);
    v_TxnNo VARCHAR2(100) := ''; 
    v_PYMT_IN_CALLBACK VARCHAR2(1000) := '';
    v_PYMT_CUSTINFO_CALLBACK VARCHAR2(1000) := '';
    v_AUTH_TOKEN_CALLBACK VARCHAR2(1000) := '';
    v_CBS_USER VARCHAR2(1000) := '';
    v_CBS_PWD VARCHAR2(1000) := '';
    v_PYMT_IN_GL VARCHAR2(1000) := ''; 
    v_Code NUMBER(20);    
    v_txnid VARCHAR2(500) := '';
	v_destbank VARCHAR2(500) := '';
    v_Instructedagent VARCHAR2(50) := '';
    v_serviceCode VARCHAR2(50) := '';
    v_channelCode VARCHAR2(50) := '';
	v_amount VARCHAR2(500) := '';
	v_currency  VARCHAR2(500) := '';
	v_settlementdate  VARCHAR2(100) := '';
	v_dbtrname  VARCHAR2(500) := '';
	v_dbtracct VARCHAR2(500) := '';
	v_cdtrname  VARCHAR2(500) := '';
	v_cdtracct  VARCHAR2(500) := '';
	v_rmtinf  VARCHAR2(500) := '';
	v_ref_no  VARCHAR2(500) := '';	 	 
	v_PostJson VARCHAR2(9000) := '';
	v_CustInfodata VARCHAR2(9000) := '';
    v_timestamp  VARCHAR2(100) := '';
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
     -- Parameters Validation
        IF (p_MessageId IS NULL OR p_MessageId ='') THEN
            v_RespStat := 1;
            v_RespMsg := 'Message Id not Provided!';
            GOTO proc_resp;
        END IF;
         v_timestamp :=TO_CHAR(SYSTIMESTAMP,'YYYYMMDDHHMISS');
        --SELECCT DATA FROM TRANSFER TABLE
        SELECT TRANSFERCODE,TXNNO,TRIM(DEBTORAGENT),TRIM(SETTLEMENTAMOUNT), TRIM(SETTLEMENTCURRENCY), TRIM(SETTLEMENTDATE),NVL(DEBTORNAME, 'Not Provided'),DEBTORACCOUNT,
        NVL(DEBTORNAME,'Not Provided'),CREDITORACCOUNT,' ekash -TxnId '||+  NVL(ENDTOENDID,''),TRANSACTIONID,TXNNO,NVL(INSTRUCTEDAGENT,creditoragent)
        INTO v_Code,v_txnid,v_destbank,v_amount,v_currency,v_settlementdate,v_dbtrname,v_dbtracct,
        v_cdtrname,v_cdtracct,v_rmtinf,v_ref_no,v_TxnNo,v_Instructedagent
        FROM Transfers a
        WHERE a.MessageId =p_MessageId  AND ROWNUM = 1; 
        
        --Get Agent Channel and Service Code
        SELECT SERVICECODE,CHANNELCODE
        INTO v_serviceCode,v_channelCode
        FROM CODE_BNR_BANQUE a
        WHERE COD_B =v_Instructedagent AND ROWNUM = 1;
        IF (v_serviceCode='' or v_serviceCode is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Service Code Not Maintained';
            GOTO proc_resp;
        END	IF; 
        IF (v_channelCode='' or v_channelCode is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Channel Code Not Maintained';
            GOTO proc_resp;
        END	IF; 
        --Get Payment Parameters
        SELECT PYMT_IN_CALLBACK,PYMT_CUSTINFO_CALLBACK,AUTH_TOKEN_CALLBACK,CBS_USER,CBS_PWD,PYMT_IN_GL
        INTO v_PYMT_IN_CALLBACK,v_PYMT_CUSTINFO_CALLBACK,v_AUTH_TOKEN_CALLBACK,v_CBS_USER,v_CBS_PWD,v_PYMT_IN_GL
        FROM ClientApps a
        WHERE a.ClientCode =10  AND ROWNUM = 1;

        IF (v_PYMT_IN_CALLBACK='' or v_PYMT_IN_CALLBACK is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'API Parameter PYMT_IN_CALLBACK URL Not Maintained';
            GOTO proc_resp;
        END	IF; 
        IF (v_PYMT_CUSTINFO_CALLBACK='' or v_PYMT_CUSTINFO_CALLBACK is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Parameter PYMT_CUSTINFO_CALLBACK Not Maintained';
            GOTO proc_resp;
        END	IF;        
        IF (v_CBS_USER='' or v_CBS_USER is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'API Parameter CBS_USER Not Maintained';
            GOTO proc_resp;
        END	IF; 
        IF (v_CBS_PWD='' or v_CBS_PWD is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'API Parameter CBS_PWD Not Maintained';
            GOTO proc_resp;
        END	IF;
        IF (v_PYMT_IN_GL='' or v_PYMT_IN_GL is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Debit Account Parameter PYMT_IN_GL Not Maintained';
            GOTO proc_resp;
        END	IF;
        IF (v_cdtracct='' or v_cdtracct is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Credited Account is Null';
            GOTO proc_resp;
        END	IF;

        v_PostJson :='';
        --v_serviceCode,v_channelCode
        v_PostJson:='{
            "header": {
                "messageID": "FT'||v_timestamp||'",
                "featureName": "FinancialTransaction",
                "featureCode": "201",
                "serviceCode": "' || v_serviceCode || '",
                "serviceName": "FundsTransfer",
                "serviceSubCategory": "ACCOUNT",
                "minorServiceVersion": "1.0",
                "channelCode":"'|| v_channelCode || '",
                "channelName": "ibank",
                "routeCode": "001",
                "timeStamp": "'||v_timestamp||'",
                "serviceMode": "sync",
                "subscribeEvents": "0",
                "callBackURL": ""
            },
            "requestPayload": {
                "transactionInfo": {
                    "companyCode": "RW0010044",
                    "transactionType": "AC",
                    "debitAccountNumber":"' || v_PYMT_IN_GL || '",
                    "debitAmount":"'|| v_amount || '",
                    "debitReference": "'||v_ref_no||'",
                    "creditReference": "'||v_txnid||'",
                    "creditAccountNumber": "'|| v_cdtracct ||'",
                    "orderingBank": "' || v_destbank || '",
                    "paymentDetails": "'||v_rmtinf||'",
                    "terminalID": "",
                    "messageType": "0200830000",
                    "currencyCode": "404",
                    "retrievalRefNumber": "'||v_timestamp||'",
                    "fxReferenceNo": "",
                    "amountCurrency": "",
                    "dateTime": "",
                    "dateString": "",
                    "agentCommAmount": "",
                    "totalChrgAmount": "",
                    "agentCommAccount": "1204896941",
                    "custChrgAmount": "",
                    "debitCurrency": "RWF",
                    "creditCurrency": "RWF",
                    "deptCode": "",
                    "commissionType": "",
                    "commissionAmount": "",
                    "billerName": "",
                    "billerMobileNo": "",
                    "bulkChargeCode": "",
                    "originAccountNo": "",
                    "ssReason": "",
                    "comments": "eKash Inward Transfer",
                    "attachmentFileName": "",
                    "attachmentFilePath": "",
                    "beneficiaryEmail": "",
                    "beneficiaryName": "'||v_cdtrname||'",
                    "userFullName":"'||v_cdtrname||'",
                    "creditAmount": "'|| v_amount || '"
                }
            }
        }';        

        IF (v_PostJson='' or v_PostJson is null ) THEN     
            v_RespStat := 1;
            v_RespMsg  := 'Upload Request Not Created/NulL';
            GOTO proc_resp;
        END	IF;
		--Customer Info Req
		v_CustInfodata:='';
        v_CustInfodata:='{"header":{"messageID": "'||v_timestamp||'","featureCode": "101", "featureName": "FinancialEnquiries","serviceCode": "' || v_serviceCode || '",
        "serviceName": "AccountInfo", "serviceSubCategory": "ACCOUNT", "minorServiceVersion": "1.0", "channelCode":"'|| v_channelCode || '", "channelName": "ibank",
        "routeCode": "001", "timeStamp": "'||v_timestamp||'", "serviceMode": "sync", "subscribeEvents": "0", "callBackURL": ""},
        "requestPayload":{"primaryData": {"businessKey": "'||v_cdtracct||'","businessKeyType": "Account Number"},
        "additionalData": {"companyCode": "RW0010044"}} }';

		IF (v_CustInfodata='' or v_CustInfodata is null ) THEN 
            v_RespStat := 1;
            v_RespMsg  := 'Customer Validation Request Not Created/Null';
            GOTO proc_resp;
		END IF; 

        BEGIN                 
            UPDATE TRANSFERS set JsonData=v_PostJson  where MessageId = p_MessageId;
            COMMIT;
        EXCEPTION
            WHEN OTHERS THEN
                v_RespStat := 2;
                v_RespMsg :=  '0 - Error(s) Occurred' || SQLERRM;  
        END;  
       GOTO proc_resp;

    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage,
                v_Code as Code,
                v_TxnNo as TxnNo,
                v_TxnNo as Data1,
                v_PYMT_CUSTINFO_CALLBACK as Data2,
                v_CustInfodata as  Data3,
                v_PYMT_IN_CALLBACK as Data4,
                v_PostJson  as Data5,
                v_CBS_USER as Data6,
                v_CBS_PWD as Data7 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;