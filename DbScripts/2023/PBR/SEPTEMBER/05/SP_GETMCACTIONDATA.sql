--------------------------------------------------------
--  File created - Tuesday-September-05-2023   
--------------------------------------------------------
--------------------------------------------------------
--  DDL for Procedure SP_GETMCACTIONDATA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "SP_GETMCACTIONDATA" (
	p_AtionCode INT,
	p_UserCode INT
) 
AS
    v_UserRole INT;
    v_GroupCode INT;
    v_ItemCode INT;
    v_ActionId INT;
    v_CreatedBy INT;
    v_TypeCode INT;
    v_CreatedTime DATE;
    v_Maker VARCHAR2(50);
    v_GroupName VARCHAR2(50);
    v_ActionType VARCHAR2(50);
    v_Data1 VARCHAR2(200);
    v_Data2 VARCHAR2(200);
    v_Data3 VARCHAR2(200);
    v_Data4 VARCHAR2(200);
    v_Data5 VARCHAR2(200);
    v_Data6 VARCHAR2(200);
    v_Data7 VARCHAR2(200);
    v_Data8 VARCHAR2(200);
    v_Data9 VARCHAR2(200);
    v_Data10 VARCHAR2(200);
    v_Extra1 VARCHAR2(200);
    v_Extra2 VARCHAR2(200);
    v_Extra3 VARCHAR2(200);
    v_ActionData ACTION_DATA_TABLE := ACTION_DATA_TABLE();
    v_ActionDataExtra ACTION_DATA_TABLE := ACTION_DATA_TABLE();
    v_proc_result SYS_REFCURSOR;
BEGIN
    -- Get action data
    SELECT	a.GroupCode, 
            a.ItemCode,
            a.CreatedBy,
            a.CreateTime,
            a.TypeCode,
            a.ActionID,
            b.RoleCode,
            b.GroupName,
            c.UserName,
            d.TypeName,
            a.ExtraData1,
            a.ExtraData2,
            a.ExtraData3
    INTO    v_GroupCode, 
            v_ItemCode,
            v_CreatedBy,
            v_CreatedTime,
            v_TypeCode,
            v_ActionId,
            v_UserRole,
            v_GroupName,
            v_Maker,
            v_ActionType,
            v_Extra1,
            v_Extra2,
            v_Extra3            
    FROM MC_Actions a 
    INNER JOIN MC_Groups b ON a.GroupCode = b.GroupCode
    INNER JOIN Users c ON a.CreatedBy = c.UserCode
    INNER JOIN MC_ActionTypes d ON a.TypeCode = d.TypeCode
    WHERE a.ActionCode = p_AtionCode;

    ---- Create header (ItemType: 0)
    v_ActionData.EXTEND();
    v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(0,1,TO_CHAR(v_CreatedTime, 'DD Mon YYYY HH24:MI'),'','','','');
    v_ActionData.EXTEND();
    v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(0,2,v_ActionType,'','','','');
    v_ActionData.EXTEND();
    v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(0,3,v_GroupName,'','','','');
    v_ActionData.EXTEND();
    v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(0,4,v_Maker,'','','','');

    ---- Get extra data based on the group
	IF v_GroupCode = 10 THEN
        --- ===> Profile
        SELECT  a.ProfileName,
				a.GroupMail,
				a.Descr,
				(CASE a.ProfileStat WHEN 0 THEN 'INACTIVE' WHEN 1 THEN 'ACTIVE' ELSE 'LOCKED' END)
        INTO    v_Data1,
                v_Data2,
                v_Data3,
                v_Data4
		FROM Profiles a 
		WHERE a.ProfileCode = v_ItemCode;

        FOR x IN 1..4 LOOP
            IF x = 4 THEN
                IF v_TypeCode = 2 THEN
                    v_ActionData.EXTEND();
                    v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(1,0,'Status',v_Data4,'','','');
                END IF;
            ELSE
                v_ActionData.EXTEND();
                v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(
                    1,
                    0,
                    CASE x WHEN 1 THEN 'Profile Name' WHEN 2 THEN 'Profile Email' WHEN 3 THEN 'Description' END,
                    CASE x WHEN 1 THEN v_Data1 WHEN 2 THEN v_Data2 WHEN 3 THEN v_Data3 END,
                    '',
                    '',
                    '');
            END IF;
        END LOOP;
    ELSIF v_GroupCode = 11 THEN
        --- ===> User
        SELECT  a.UserName,
				a.FullNames,
				a.PhoneNo,
				a.Email,
				b.ProfileName
        INTO    v_Data1,
				v_Data2,
				v_Data3,
				v_Data4,
				v_Data5
		FROM Users a 
		INNER JOIN Profiles b ON b.ProfileCode = a.ProfileCode
		WHERE a.UserCode = v_ItemCode;

        FOR x IN 1..5 LOOP
            v_ActionData.EXTEND();
            v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(
                1,
                0,
                CASE x WHEN 1 THEN 'Username' WHEN 2 THEN 'Full Names' WHEN 3 THEN 'Phone No' WHEN 4 THEN 'E-Mail' ELSE 'Profile Name' END,
                CASE x WHEN 1 THEN v_Data1 WHEN 2 THEN v_Data2 WHEN 3 THEN v_Data3 WHEN 4 THEN v_Data4 ELSE v_Data5 END,
                '',
                '',
                '');
        END LOOP;
    ELSIF v_GroupCode = 12 THEN
        --- ===> Profile Access
        SELECT  b.ProfileName,
                c.MenuName,
                CASE a.Granted WHEN 1 THEN 'Yes' ELSE 'No' END,
                COALESCE((SELECT k.MenuName FROM menus k WHERE k.MenuCode = c.ParentId AND k.MenuLevel = 0),'Unknown Main Menu')
        INTO    v_Data1,
                v_Data2,
                v_Data3,
                v_Data4
        FROM ProfileAccess a 
        INNER JOIN Profiles b ON a.ProfileCode = b.ProfileCode
        INNER JOIN Menus c ON a.MenuCode = c.MenuCode
        WHERE a.ProfileAccessCode = v_ItemCode;

        FOR x IN 1..3 LOOP
            v_ActionData.EXTEND();
            v_ActionData(v_ActionData.COUNT()) := ACTION_DATA_TYPE(
                1,
                0,
                CASE x WHEN 1 THEN 'Profile Name' WHEN 2 THEN 'Main Menu' ELSE 'Sub Menu' END,
                CASE x WHEN 1 THEN v_Data1 WHEN 2 THEN v_Data4 WHEN 3 THEN v_Data2 END,
                '',
                '',
                '');
        END LOOP;
    END IF;
    
    --INSERT MODIFIED DETAILS
    SELECT   a.ColName,  a.OrgVal, a.NewVal 
    INTO v_Data1,v_Data2,v_Data3
    FROM MC_ActionData a 
    Where a.ActionCode=p_AtionCode AND ROWNUM = 1;
 
    v_ActionDataExtra.EXTEND();
    v_ActionDataExtra(v_ActionDataExtra.COUNT()) := ACTION_DATA_TYPE(2,0,v_Data1,v_Data2,v_Data3,'','');     
   

    -- Return data
    OPEN v_proc_result FOR
        SELECT * FROM TABLE(v_ActionData)
        UNION ALL
        SELECT * FROM TABLE(v_ActionDataExtra);

    DBMS_SQL.RETURN_RESULT(v_proc_result);
END;
