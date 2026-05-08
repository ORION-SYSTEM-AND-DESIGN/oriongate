
/*-- =============================================
-- Author      : Eliud Ndede
-- Create date : 17-June-2020
-- Description : Load ParameterDetails
-- ============================================= */
ALTER Procedure [dbo].[Sp_SysParamsGetDetails]
(
	@ParamName varchar(100)		 
)
AS
BEGIN
SET NOCOUNT ON; 
Declare 
		@RespStat int = 0,
		@RespMsg varchar(150) = 'Record Loaded Successfully',
		@ParamValue varchar(1000)='',
		@Data1 varchar(100)='',
		@Data2 varchar(100)='',
		@Data3 varchar(100)='',
		@Data4 varchar(100)='',
		@Data5 varchar(100)='',
		@Data6 varchar(100)='',
		@Data7 varchar(100)='',
		@Data8 varchar(100)='',
		@Data9 varchar(100)='',
		@Data10 varchar(100)='',
		@Data11 varchar(100)='',				
		@Bank int=0,
		@BankCode varchar(100)='00';
BEGIN TRY
		set @ParamName=LTRIM(RTRIM(@ParamName));
		IF(@ParamName IS NULL OR @ParamName='')
		Begin
		SELECT 1 as RespStatus, 'Parameter Name not Provided' as RespMessage; 
		Return;
		End
		Select top 1 @BankCode =ParamValue From SysParams where ParamName='BANK_CODE'; 
		Set @Bank=cast(@BankCode as int);
		If(@ParamName='THIRD_PARTY_ACC_CALLBACK')
		Begin
			If(@Bank='20')--AB BANK
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_ACC_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_TOKEN');	
			End
			ELSE IF(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_ACC_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_ACC_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank=76)--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_ACC_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_ACC_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End				
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_OUT_CALLBACK')
		Begin
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_TOKEN');	
			End 
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End 
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End	 
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'THIRD_PARTY_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'THIRD_PARTY_PWD' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','THIRD_PARTY_USER','THIRD_PARTY_PWD');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank=76)--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_OUT_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				where ParamName in('THIRD_PARTY_PYMT_OUT_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_IN_CALLBACK')
		Begin				
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_TOKEN');		 
			End
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');		 
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End			
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_IN_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			Else If(@Bank=76)--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_IN_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_IN_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');
			End
			
		End
		ELSE IF(@ParamName='THIRD_PARTY_PYMT_RVS_CALLBACK')
		Begin 
			If(@Bank='20')--AB
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_TOKEN' then a.ParamValue else @Data1 end 
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_TOKEN');		 
			End
			Else If(@Bank='78')--MTN
			Begin
				Select	@ParamValue = Case when a.ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' then a.ParamValue else @ParamValue end,
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');		 
			End
			Else If(@Bank='115')--Access
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='130')--Coge
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End

			Else If(@Bank='602')--Copedu
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 =(CASE WHEN ParamName = 'API_AGENT' THEN ParamValue ELSE @Data1 END),
				@Data2 =(CASE WHEN ParamName = 'SYSTEM_USER' THEN ParamValue ELSE @Data2 END),
				@Data3 =(CASE WHEN ParamName = 'GL_ACCOUNT' THEN ParamValue ELSE @Data3 END),
				@Data4 =(CASE WHEN ParamName = 'API_USER' THEN ParamValue ELSE @Data4 END),
				@Data5 =(CASE WHEN ParamName = 'API_PASS' THEN ParamValue ELSE @Data5 END),
				@Data6='Current Account'
				From SysParams where ParamName in('THIRD_PARTY_PYMT_RVS_CALLBACK','API_AGENT','SYSTEM_USER','GL_ACCOUNT','API_USER','API_PASS');
			End
			Else If(@Bank='800')--Zigama
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			Else If(@Bank=76)--BOA
			Begin
				Select	@ParamValue =(CASE WHEN ParamName = 'THIRD_PARTY_PYMT_RVS_CALLBACK' THEN ParamValue ELSE @ParamValue END),
				@Data1 = Case when a.ParamName = 'THIRD_PARTY_USER' then a.ParamValue else @Data1 end,
				@Data2 = Case when a.ParamName = 'THIRD_PARTY_PWD' then a.ParamValue else @Data2 end,
				@Data3 = Case when a.ParamName = 'THIRD_PARTY_CERTPATHPFX' then a.ParamValue else @Data3 end,
				@Data4 = Case when a.ParamName = 'THIRD_PARTY_CERTPWDPFX' then a.ParamValue else @Data4 end
				FROM SysParams a 
				WHERE a.ParamName In('THIRD_PARTY_PYMT_RVS_CALLBACK','THIRD_PARTY_USER','THIRD_PARTY_PWD','THIRD_PARTY_CERTPATHPFX','THIRD_PARTY_CERTPWDPFX');	
			End
			
		End
		ELSE
		Begin
		Select distinct   @ParamValue =a.ParamValue  
		FROM SysParams a 
		WHERE a.ParamName=@ParamName;
		End			 	
	SELECT @ParamName as ParamNam,@ParamValue as ParamValue, @Data1 as Data1,@Data2 as Data2,@Data3 as Data3,@Data4 as Data4,@Data5 as Data5,@Data6 as Data6, 
	@Data7 as Data7,@Data8 as Data8,@RespStat as RespStatus, @RespMsg as RespMessage; 
END TRY
BEGIN CATCH 
	EXEC dbo.SP_RethrowError 0;		 	
	Select 2 as RespStatus, '0 - Error(s) Occurred' + error_message() as RespMessage;	
END CATCH
END
