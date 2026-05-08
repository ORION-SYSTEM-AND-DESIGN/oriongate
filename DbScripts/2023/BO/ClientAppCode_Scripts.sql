IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountLookUpRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountLookUpRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountLookUpRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountLookUpRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountModifyRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountModifyRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountModifyRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountModifyRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountOpeningRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountOpeningRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountOpeningRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountOpeningRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountPaymentCheckStatusRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountPaymentCheckStatusRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountPaymentCheckStatusRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountPaymentCheckStatusRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequest'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequest Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestHist Add ClientAppCode int default(0);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestDupl'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestDupl Add ClientAppCode int default(0);
END
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AccountTransfersRequestDuplHist'  AND COLUMN_NAME = 'ClientAppCode')
BEGIN
    ALTER TABLE AccountTransfersRequestDuplHist Add ClientAppCode int default(0);
END
GO