If Not exists(select * from SysParams where ParamName='BO_ID')
Begin
 INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ID', 'd513f214b26b4bfe96705e5ff0cde386', 'Back Office App Id')
End
GO

If Not exists(select * from SysParams where ParamName='BO_KEY')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES (N'BO_KEY','mJdINyrSFxg1m1p2WYZBiO1v91GEahEMu7Lh6CT+JeE=','Back Office App Key')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_OPEN_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_OPEN_URL', 'http://localhost/OrionGateSTPA/Operation/AccountOpeningRequest','Back Office Account Opening URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_MODIFY_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ( 'BO_ACC_MODIFY_URL', 'http://localhost/OrionGateSTPA/Operation/AccountModifyRequest', 'Back Office Account Modify URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_CLOSED_URL')
Begin
	INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_CLOSED_URL', 'http://localhost/OrionGateSTPA/Operation/AccountClosingRequest', 'Back Office Account Closing URL')
End
GO
If Not exists(select * from SysParams where ParamName='BO_ACC_SUSPEND_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_SUSPEND_URL', 'http://localhost/OrionGateSTPA/Operation/AccountModifySuspendRequest','Back Office Account Suspend URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_ACTIVATE_URL')
Begin
	INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_ACTIVATE_URL', 'http://localhost/OrionGateSTPA/Operation/AccountModifyReactivateRequest','Back Office Account Reactivate URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_PROXYADD_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_PROXYADD_URL','http://localhost/OrionGateSTPA/Operation/AccountModifyAddProxyIdRequest','Back Office Account Add Proxy URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_PROXYCHANGE_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_PROXYCHANGE_URL', 'http://localhost/OrionGateSTPA/Operation/AccountModifyUpdateProxyIdRequest', 'Back Office Account Change Proxy URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_TOKEN_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_TOKEN_URL','http://localhost/OrionGateSTPA/Operation/auth','Back Office Token URL')
End
GO

If Not exists(select * from SysParams where ParamName='BO_ACC_LOOKUP_URL')
Begin
	INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_ACC_LOOKUP_URL','http://localhost/OrionGateSTPA/Operation/AccountLookUpByAccountRequest','Back Office Account LookUP URL')
End
GO
If Not exists(select * from SysParams where ParamName='BO_TXN_CHECK_STAT_URL')
Begin
INSERT SysParams (ParamName, ParamValue, Descr) VALUES ('BO_TXN_CHECK_STAT_URL','http://localhost/OrionGateSTPA/Operation/AccountTransferCheckStatusRequest','BO_TXN_CHECK_STAT_URL')
End
GO
