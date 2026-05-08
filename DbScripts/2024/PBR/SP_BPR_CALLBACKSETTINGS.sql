create or replace PROCEDURE SP_BPR_CALLBACKSETTINGS (
    p_Requesttype IN NUMBER,
    p_MsgId  IN VARCHAR2,
    p_TxnId   IN VARCHAR2
) AS
    v_RespStat NUMBER := 0;
    v_RespMsg VARCHAR2(150) := 'Record Loaded Successfully';
    v_ClientCode NUMBER := 0;
    v_TxnNo VARCHAR2(100) := ''; 
    v_PYMT_OUT_CALLBACK VARCHAR2(1000) := '';
    v_ACC_AMEND_CALLBACK VARCHAR2(1000) := '';
    v_ACC_OPEN_CALLBACK VARCHAR2(1000) := '';
    v_PYMT_RVS_CALLBACK VARCHAR2(1000):='';
    v_CALLBACK_USER VARCHAR2(1000) := '';
    v_CALLBACK_PWD VARCHAR2(1000) := '';
    v_CALLBACK_BANKID VARCHAR2(1000) := '';
    v_CALLBACK_BRANCHID VARCHAR2(1000) := '';
    v_CALLBACK_CODE VARCHAR2(1000) := '';
    v_CERT_PATH VARCHAR2(1000) := '';
    v_CERT_PWD VARCHAR2(1000) := '';
    v_serviceCode VARCHAR2(50) := '';
    v_channelCode VARCHAR2(50) := '';
    v_PostJson VARCHAR2(9000) := '';
    v_timestamp  VARCHAR2(100) := '';
    v_CBS_USER VARCHAR2(1000) := '';
    v_CBS_PWD VARCHAR2(1000) := '';
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN
    BEGIN
     -- Parameters Validation
        IF (p_Requesttype IS NULL OR p_Requesttype =0) THEN
            v_RespStat := 1;
            v_RespMsg := 'Request Type not Provided!';
            GOTO proc_resp;
        END IF;  
        IF (p_Requesttype =400) THEN   --pacs_002_001_10 = 400,//Payment Status Report 
            SELECT ClientAppCode,TxnNo INTO v_ClientCode,v_TxnNo FROM ACCOUNTTRANSFERSREQUEST WHERE TxId=p_TxnId  AND ROWNUM = 1;
			IF(v_ClientCode=0 or v_ClientCode is null) THEN
                v_RespStat := 1;
                v_RespMsg := 'Originator Client Code Not found for this '+p_TxnId+' !';
                GOTO proc_resp;
			 END IF; 

            SELECT SERVICECODE,CHANNELCODE,PYMT_OUT_CALLBACK,PYMT_RVS_CALLBACK,CALLBACK_USER,CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE,CERT_PATH,CERT_PWD,CBS_USER,CBS_PWD
            INTO v_serviceCode,v_channelCode,v_PYMT_OUT_CALLBACK,v_PYMT_RVS_CALLBACK,v_CALLBACK_USER,v_CALLBACK_PWD,v_CALLBACK_BANKID,v_CALLBACK_BRANCHID,v_CALLBACK_CODE,v_CERT_PATH,v_CERT_PWD,v_CBS_USER,v_CBS_PWD
            FROM ClientApps a
            WHERE a.ClientCode =v_ClientCode  AND ROWNUM = 1;     
             v_timestamp :=TO_CHAR(SYSTIMESTAMP,'YYYYMMDDHHMISS');
            --Reverval
             v_PostJson :=''; 
            v_PostJson:='{"header": {"messageID": "BI'||v_timestamp||'","featureName": "FinancialTransaction", "featureCode": "101",
                "serviceCode": "' || v_serviceCode || '","serviceName": "TransferReversal", "serviceSubCategory": "TRANSFER", "minorServiceVersion": "1.0",
                "channelCode":"'|| v_channelCode || '","channelName": "ibank","routeCode": "001","timeStamp": "'||v_timestamp||'",
                "serviceMode": "sync","subscribeEvents": "1","callBackURL": ""
                },
                "requestPayload": {
                    "primaryData": {
                        "businessKey": "'||p_TxnId||'",
                        "businessKeyType": "TransactionID"
                    }
                }
            }';        
            GOTO proc_resp;
         END IF;

         IF (p_Requesttype =500) THEN   --acmt_006_001_06 = 500,//Account Modification 
            SELECT ClientAppCode,TxnNo INTO v_ClientCode,v_TxnNo FROM AccountModifyRequest WHERE MsgId=p_TxnId  AND ROWNUM = 1;
			IF(v_ClientCode=0 or v_ClientCode is null) THEN
                v_RespStat := 1;
                v_RespMsg := 'Originator Client Code Not found for this '+p_TxnId+' !';
                GOTO proc_resp;
			 END IF; 

            SELECT ACC_AMEND_CALLBACK,CALLBACK_USER,CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE,CERT_PATH,CERT_PWD
            INTO v_ACC_AMEND_CALLBACK,v_CALLBACK_USER,v_CALLBACK_PWD,v_CALLBACK_BANKID,v_CALLBACK_BRANCHID,v_CALLBACK_CODE,v_CERT_PATH,v_CERT_PWD
            FROM ClientApps a
            WHERE a.ClientCode =v_ClientCode  AND ROWNUM = 1;        
            GOTO proc_resp;
         END IF;

         IF (p_Requesttype =600 OR p_Requesttype =700) THEN    
            SELECT ClientAppCode,TxnNo INTO v_ClientCode,v_TxnNo FROM AccountOpeningRequest WHERE TxnId=p_TxnId  AND ROWNUM = 1;
			IF(v_ClientCode=0 or v_ClientCode is null) THEN
                v_RespStat := 1;
                v_RespMsg := 'Originator Client Code Not found for this '+p_TxnId+' !';
                GOTO proc_resp;
			 END IF; 

            SELECT ACC_OPEN_CALLBACK,CALLBACK_USER,CALLBACK_PWD, CALLBACK_BANKID, CALLBACK_BRANCHID, CALLBACK_CODE,CERT_PATH,CERT_PWD
            INTO v_ACC_OPEN_CALLBACK,v_CALLBACK_USER,v_CALLBACK_PWD,v_CALLBACK_BANKID,v_CALLBACK_BRANCHID,v_CALLBACK_CODE,v_CERT_PATH,v_CERT_PWD
            FROM ClientApps a
            WHERE a.ClientCode =v_ClientCode  AND ROWNUM = 1;        
            GOTO proc_resp;
         END IF;


    END;
    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage,
                v_TxnNo as TxnNo,
                v_PYMT_OUT_CALLBACK  as PYMT_OUT_CALLBACK,
                v_PYMT_RVS_CALLBACK as PYMT_RVS_CALLBACK, --PYMT_RVS_CALLBACK
                v_ACC_AMEND_CALLBACK as ACC_AMEND_CALLBACK,
                v_ACC_OPEN_CALLBACK  as ACC_OPEN_CALLBACK,
                v_CALLBACK_USER as CALLBACK_USER,
                v_CALLBACK_PWD   as CALLBACK_PWD,
                v_CALLBACK_BANKID  as CALLBACK_BANKID,
                v_CALLBACK_BRANCHID  as CALLBACK_BRANCHID,
                v_CALLBACK_CODE  as CALLBACK_CODE,
                v_CERT_PATH  as CERT_PATH,
                v_CERT_PWD  as CERT_PWD,
                v_PostJson as Data1,
                v_CBS_USER as Data2,
                v_CBS_PWD as Data3 
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END;