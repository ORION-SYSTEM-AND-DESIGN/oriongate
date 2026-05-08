--------------------------------------------------------
--  File created - Thursday-August-24-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_ACCOUNTCALLBACKRESPONSEADD
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_ACCOUNTCALLBACKRESPONSEADD" (
    p_MsgId IN VARCHAR2 DEFAULT '',
    p_MsgType IN VARCHAR2,
    p_RespStatus IN INT,
    p_RespMessage  IN VARCHAR2 DEFAULT '',
    p_RespMsgjSON IN CLOB DEFAULT NULL,
    p_callxml IN CLOB DEFAULT EMPTY_CLOB() 
) AS
    v_RespStat INT := 0;
    v_RespMsg VARCHAR2(250) := 'Record Saved Successfully'; 
    v_EndToEndId VARCHAR2(50) := ''; 
    v_Found INT;
    v_proc_result SYS_REFCURSOR;
BEGIN

    -- Parameter validation */
    IF (p_MsgId IS NULL OR p_MsgId= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Message Id is Null';
        GOTO proc_resp;
    END IF;
    IF (p_MsgType IS NULL OR p_MsgType= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Message Type is Null';
        GOTO proc_resp;
    END IF;
    IF (p_RespMessage='' AND  p_RespMessage= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Message Status Description is null';
        GOTO proc_resp;
    END IF;
    IF (p_RespMsgjSON='' AND  p_RespMsgjSON= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Callback Json/Message is null';
        GOTO proc_resp;
    END IF;
    IF (p_callxml='' AND  p_callxml= '') THEN
        v_RespStat := 1;
        v_RespMsg  := 'Callback XML Body is null';
        GOTO proc_resp;
    END IF;

    BEGIN   
        	--Insert Record		 
        INSERT INTO ACCOUNTCALLBACKRESPONSE(MsgId,MsgType,CreDtTm,ResMsg,StatuId,StatDesc,CallContents)	
		VALUES(p_MsgId,p_MsgType,SYSDATE,p_RespMsgjSON,p_RespStatus,COALESCE(p_RespMessage,''),p_callxml);
        --UPdate Pac002
        IF (p_MsgType = 'pacs.002.001.10') THEN
            --Get EndToEndId from Response
            v_EndToEndId  :=JSON_VALUE(p_RespMsgjSON, '$.txnno');

            UPDATE ACCOUNTCALLBACKRESPONSE
            SET 
                EndToEndId =v_EndToEndId
            WHERE MsgType = 'pacs.002.001.10' AND MsgId = p_MsgId;

            UPDATE ACCOUNTTRANSFERSREQUEST  
            SET  
                ECW_Status =COALESCE(p_RespMessage,'')
            WHERE  EndToEndId=v_EndToEndId AND MsgId=p_MsgId;
        END IF;

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            v_RespStat := 2;
            v_RespMsg :=  '0 - Error(s) Occurred' || SQLERRM;  
    END;

    -- Create response
    <<proc_resp>>
	OPEN v_proc_result FOR
		SELECT 	v_RespStat AS RespStatus, 
                v_RespMsg AS RespMessage,
                p_MsgId AS TxnNo
        FROM DUAL;

	DBMS_SQL.RETURN_RESULT(v_proc_result);
END ;
