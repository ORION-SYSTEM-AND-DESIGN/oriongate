CREATE OR REPLACE PROCEDURE SP_USERPWHISTORYPURGE
(
    p_UserCode IN NUMBER,
    p_COUNT IN NUMBER
) IS
BEGIN
    FOR rec IN (
        SELECT *
        FROM UserPwdHists
        WHERE  userpwdhists.usercode=p_UserCode
        ORDER BY userpwdhists.ID ASC
        FETCH FIRST  p_COUNT ROWS ONLY
    ) LOOP
        DELETE FROM UserPwdHists
        WHERE Id = rec.Id AND usercode=p_UserCode;
    END LOOP;
    COMMIT;
END; 

  