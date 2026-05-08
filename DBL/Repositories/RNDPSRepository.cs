using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.Models;
using OrionGate.ISO20022.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Repositories
{
    public class RNDPSRepository : BaseRepository, IRNDPSRepository
    {

        private string logFile;
        public RNDPSRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        #region Outward Credit Payment
        public async Task<BaseEntity> AccountTransferRequestAddManualAsync(APICreditRequestManual req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DbtrAcct", req.dracc);
                    parameters.Add("@Amount", req.amount);
                    parameters.Add("@Currency", req.ccy);
                    parameters.Add("@MakerId", req.MakerId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_AccountTransfersRequestAddManual", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountTransferRequestAddManualAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> AccountTransferRequestAddAsync(APICreditRequest req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@DestBank", req.DestBank);
                    parameters.Add("@Amount", req.Amount);
                    parameters.Add("@Currency", req.Currency);
                    parameters.Add("@SettlementDate", req.SettlementDate);
                    parameters.Add("@DbtrName", req.DbtrName);
                    parameters.Add("@DbtrAcct", req.DbtrAcct);
                    parameters.Add("@CdtrName", req.CdtrName);
                    parameters.Add("@CdtrAcct", req.CdtrAcct);
                    parameters.Add("@AppCode", req.AppCode);
                    parameters.Add("@Apptoken", "");
                    parameters.Add("@RmtInf", req.RmtInf);
                    parameters.Add("@MakerId", 0);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_AccountTransfersRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountTransferRequestAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<CreditTransferData> GetAccountTransferRequestAsync(string TxnNo)
        {
            var resp = new CreditTransferData();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<CreditTransferData>("SP_AccountTransfersRequestProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccountTransferRequestAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> AccountTransferRequestUpdateAsync(APIRswitchResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@ReqMsgXML", req.ReqMsgXML);
                    parameters.Add("@RespMsgXML", req.RespMsgXML);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_AccountTransfersRequestStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountTransferRequestUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion Credit

        #region Account Opening Request
        public async Task<BaseEntity> AccountOpenRequestAddManualAsync(string AccNo, int MakerId)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AccountNo", AccNo);
                    parameters.Add("@MakerId", MakerId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_AccountOpenRequestAddManual", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountOpenRequestAddManualAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<AccountOpenRequest> AccountOpenRequestAddAsync(APIAccountOpenRequest req)
        {

            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@txnid", req.TxnId);
                parameters.Add("@acctid", req.acctid);
                parameters.Add("@acctnm", req.acctnm);
                parameters.Add("@ccy", req.ccy);
                parameters.Add("@dob", req.dateofBirth);
                parameters.Add("@cityofbirth", req.cityofbirth);
                parameters.Add("@ctryofbirth", req.ctryofbirth);
                parameters.Add("@ctryofopr", req.ctryofopr);
                parameters.Add("@idno", req.Idno);
                parameters.Add("@phoneno", req.phoneno);
                parameters.Add("@emailadr", req.emailadr);
                parameters.Add("@othrinfo", req.othrinfo);
                parameters.Add("@ProxyId", req.ProxyId);
                parameters.Add("@AppCode", req.AppCode);
                parameters.Add("@CreatedBy", 0);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<AccountOpenRequest>("SP_AccountOpenRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }

        }
        public async Task<AccountOpenRequest> GetAccountOpenRequestAsync(string TxnNo)
        {
            var resp = new AccountOpenRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<AccountOpenRequest>("SP_AccountOpenRequestProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccountOpenRequestAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> AccountOpenRequestUpdateAsync(APIRswitchResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@ReqMsgXML", req.ReqMsgXML);
                    parameters.Add("@RespMsgXML", req.RespMsgXML);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_AccountOpenRequestStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountOpenRequestUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion  Account Opening Request

        #region Account Modification Request

        public async Task<AccountModifyRequest> AccountModifyRequestAddAsync(APIAccountModifyRequest req)
        {
            var resp = new AccountModifyRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.txnid);
                    parameters.Add("@AcctId", req.acctid);
                    parameters.Add("@AcctName", req.acctnm);
                    parameters.Add("@Ccy", req.ccy);
                    parameters.Add("@Email", req.emailadr);
                    parameters.Add("@PhoneNo", req.PhoneNo);
                    parameters.Add("@ProxyId", req.ProxyId);
                    parameters.Add("@othrinfo", req.reason);
                    parameters.Add("@OperationType", req.OperationType);
                    parameters.Add("@AppCode", req.AppCode);
                    parameters.Add("@CreatedBy", 0);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<AccountModifyRequest>("Sp_AccountModifyRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountModifyRequestAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }


        public async Task<AccountModifyRequest> GetAccountModifyRequestAsync(string TxnNo)
        {
            var resp = new AccountModifyRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<AccountModifyRequest>("SP_AccountModifyRequestProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccountModifyRequestAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> AccountModifyRequestUpdateAsync(APIRswitchResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@ReqMsgXML", req.ReqMsgXML);
                    parameters.Add("@RespMsgXML", req.RespMsgXML);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountModifyRequestStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.AccountModifyRequestUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion


        #region CallBack

        public async Task<BaseEntity> CreateIncomingCallBack(string rawdata)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@RequestData", rawdata);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_RN_IncomingRawData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.CreateIncomingCallBack", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> ProcessIncomingCallBack(string TxnNo)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_RN_ProcessIncomingReq", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessIncomingCallBack", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> Create_CallBackResponseAddAsync(CallBackAddResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@MsgType", req.MsgType);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@RespMsgjSON", req.RespMsgjSON);
                    parameters.Add("@callxml", req.Rswitchcallxml);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountCallBackResponseAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.Create_CallBackResponseAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ProcessReceived_Pac_008_CallBackAsync(InwardMessages.FIToFICstmrCdtTrf req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@MessageId", req.MsgId);
                    parameters.Add("@CreateDate", req.CreDtTm);
                    parameters.Add("@NbOfTxns", req.NbOfTxs);
                    parameters.Add("@Settlement", req.SttlmInf);
                    parameters.Add("@InstructingAgent", req.InstgAgt);
                    parameters.Add("@InstructedAgent", req.InstdAgt);
                    parameters.Add("@InstructionId", req.InstrId);
                    parameters.Add("@EndToEndId", req.EndToEndId);
                    parameters.Add("@TransactionId", req.TxId);
                    parameters.Add("@CategoryPurpose", req.CtgyPurp);
                    parameters.Add("@SettlementCurrency", req.Ccy);
                    parameters.Add("@SettlementAmount", req.IntrBkSttlmAmt);
                    parameters.Add("@SettlementDate", req.IntrBkSttlmDt);
                    parameters.Add("@Charge", req.ChrgBr);
                    parameters.Add("@InitiatingParty", req.InitgPtyNm);
                    parameters.Add("@InitiatingPartyId", req.InitgPtyId);
                    parameters.Add("@InitiatingPartyScheme", req.InitgPtySchmeNm);
                    parameters.Add("@DebtorName", req.DbtrNm);
                    parameters.Add("@DebtorAccount", req.DbtrAcctId);
                    parameters.Add("@DebtorAgent", req.DbtrAgt);
                    parameters.Add("@CreditorName", req.CdtrNm);
                    parameters.Add("@CreditorAgent", req.CdtrAgt);
                    parameters.Add("@CreditorAccount", req.CdtrAcct);
                    parameters.Add("@PurposeCode", req.Purp);
                    parameters.Add("@UnstructuredRemittance", req.Ustrd);
                    parameters.Add("@RemittanceCode", req.StrdCdOrPrtry);
                    parameters.Add("@RemittanceNumber", req.StrdNb);
                    parameters.Add("@RemittanceDate", req.RltdDt);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_TRANSFERRECEIVEDPAC008", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_Pac_008_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ProcessReceived_Pac_002_CallBackAsync(InwardMessages.FIToFIPmtStsRpt req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@TxnId", req.OrgnlTxId);
                    parameters.Add("@Status", req.TxSts);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_PAYMENTSTATUS_PACS002", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_Pac_002_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ProcessReceived_acmt_010_CallBackAsync(InwardMessages.AcctReqAck req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@TxnId", req.PrcId);
                    parameters.Add("@Status", req.Sts);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_ACCOUNTOPENINGREQUESTSTATACMT010", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_acmt_010_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> ProcessReceived_acmt_011_CallBackAsync(InwardMessages.AcctReqRjctn req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@TxnId", req.PrcId);
                    parameters.Add("@Status", req.RjctnRsn);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_ACCOUNTOPENINGREQUESTSTATACMT011", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_acmt_011_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> ProcessReceived_acmt_014_CallBackAsync(InwardMessages.AcctRpt req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@TxnId", req.PrcId);
                    parameters.Add("@Status", req.Sts);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_ACCOUNTOPENINGREQUESTSTATACMT014", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_acmt_014_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> ProcessReceived_acmt_006_CallBackAsync(InwardMessages.AcctMgmtStsRpt req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.referenceno);
                    parameters.Add("@TxnId", req.RltdRef);
                    parameters.Add("@Status", req.Sts);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("SP_ACCOUNTMODIFYREQUESTSTATACMT006", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ProcessReceived_acmt_006_CallBackAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion

        #region In Credit Payment Response 
        public async Task<BaseEntity> InCreditPaymentFeedBackStatusAddAsync(APIInCreditPaymentFeedbackRequest req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@OrgnlInstrId", req.OrgnlInstrId);
                    parameters.Add("@OrgnlEndToEndId", req.OrgnlEndToEndId);
                    parameters.Add("@OrgnlTxId", req.OrgnlTxId);
                    parameters.Add("@TxSts", req.TxSts);
                    parameters.Add("@StsId", req.StsId);
                    parameters.Add("@AppCode", "0");
                    parameters.Add("@Apptoken", "0");
                    parameters.Add("@MakerId", 0);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountInCrPaymentStatusResponseAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.InCreditPaymentFeedBackStatusAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<InCreditPaymentResponse> GetInCreditPaymentFeedBackStatusAsync(string TxnNo)
        {
            var resp = new InCreditPaymentResponse();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<InCreditPaymentResponse>("Sp_AccountInCrPaymentStatusResponseProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetInCreditPaymentFeedBackStatusAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> InCreditPaymentResponseStatusUpdateAsync(APIRswitchResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@ReqMsgXML", req.ReqMsgXML);
                    parameters.Add("@RespMsgXML", req.RespMsgXML);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountInCrPaymentStatusResponseStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.InCreditPaymentResponseStatusUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region Out Credit Payment Check Status 
        public async Task<BaseEntity> OutCreditPaymentCheckStatusRequestAddAsync(APIOutCreditPaymentCheckStatusRequest req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@OrgnlEndToEndId", req.orgnltxnid);
                    parameters.Add("@AppCode", req.AppCode);
                    parameters.Add("@Apptoken", "");
                    parameters.Add("@MakerId", 0);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountPaymentStatusRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.OutCreditPaymentCheckStatusRequestAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<CreditCheckPaymentStatRequest> GetOutCreditPaymentCheckStatusRequestAsync(string TxnNo)
        {
            var resp = new CreditCheckPaymentStatRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<CreditCheckPaymentStatRequest>("SP_AccountPaymentStatusRequestProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetOutCreditPaymentCheckStatusRequestAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> OutCreditPaymentCheckRequestUpdateAsync(APIRswitchResponse req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@MsgId", req.MsgId);
                    parameters.Add("@RespStatus", req.RespStatus);
                    parameters.Add("@RespMessage", req.RespMessage);
                    parameters.Add("@ReqMsgXML", req.ReqMsgXML);
                    parameters.Add("@RespMsgXML", req.RespMsgXML);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountPaymentStatusRequestStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.OutCreditPaymentCheckRequestUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region CBS Posting



        public async Task<GenericModel> GetPostingDetails()
        {
            var resp = new GenericModel();

            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        //DynamicParameters parameters = new DynamicParameters();
                        //parameters = parameters.Rename(_dbType);
                        resp = connection.Query<GenericModel>("sp_PostData", commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });

        }


        public async Task<BaseEntity> UpdatePostingStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();

            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TransferCode", code);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("sp_UpdatePostingData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }
        public async Task<BaseEntity> UpdatePostOutwardStatus(string Txnno, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();

            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TxnNo", Txnno);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("SP_UPDATEPOSTOUTDATA", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }

        public async Task<BaseEntity> UpdatePostOutwardReversalStatus(string Txnno, int Status, string CBSRef, string CBSMessage, string cbsrespdata, string cbsreqdata)
        {
            var resp = new BaseEntity();

            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TxnNo", Txnno);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters.Add("@CBSReqData", cbsreqdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("SP_UPDATEPOSTOUTRVSDATA", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }
        public BaseEntity UpdateRePostingStatus(string endtoend, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();
            //return await Task.Run(() =>
            //{
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@EndToEndId", endtoend);
                    parameters.Add("@CBSRef", CBSRef);
                    parameters.Add("@CBSMessage", CBSMessage);
                    parameters.Add("@Status", Status);
                    parameters.Add("@CBSRespData", cbsrespdata);
                    parameters = parameters.Rename(_dbType);
                    resp = connection.Query<BaseEntity>("sp_UpdateRePostingData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
            //});
        }
        #endregion

        #region Zigama
        public async Task<GenericModel> GetZigamaData(string code)
        {
            var resp = new GenericModel();
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@MessageId", code);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<GenericModel>("sp_ZigamaPostingData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }


        #endregion


        #region BOA
        public async Task<GenericModel> GetBOAPostingData(string MsgId)
        {
            var resp = new GenericModel();

            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_BOAPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetBOAData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion


        #region Coge
        public async Task<GenericModel> GetCogeData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_CogePostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetCogeData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        //public async Task<COGE_SingleTransfer> GetCogeData(string code)
        //{
        //    var resp = new COGE_SingleTransfer();

        //    return await Task.Run(() =>
        //    {
        //        try
        //        {
        //            using (var connection = new SqlConnection(_connString))
        //            {
        //                connection.Open();
        //                DynamicParameters parameters = new DynamicParameters();
        //                parameters.Add("@MessageId", code);
        //                resp = connection.Query<COGE_SingleTransfer>("sp_CogePostingData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();

        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            resp.RespStatus = 3;
        //            resp.RespMessage = ex.Message;
        //        }
        //        return resp;
        //    });
        //}

        #endregion

        #region MTN

        public async Task<GenericModel> GetMTNPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_MTNPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetMTNPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<IEnumerable<GenericModel>> GetMTNRePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetMTNRePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> GetMTNPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@RvslMsgId", MsgId);
                    parameters.Add("@RvslCreDtTm", CreDtTm);
                    parameters.Add("@RvslId", RvslId);
                    parameters.Add("@RvslOrgnlMsgId", OrgnlMsgId);
                    parameters.Add("@RvslOrgnlEndToEndId", OrgnlEndToEndId);
                    parameters.Add("@RvslOrgnlTxId", OrgnlTxId);
                    parameters.Add("@RvslRsn", Rsn);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_MTNPostingReversalData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetMTNPostReversalData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;

        }

        public async Task<BaseEntity> MTNUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TransferCode", code);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("sp_UpdatePostingReversalData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }

        #endregion

        #region Copedu

        public async Task<GenericModel> GetCopeduPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_CopeduPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetCopeduPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<IEnumerable<GenericModel>> GetCopeduRePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetCopeduRePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> GetCopeduPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@RvslMsgId", MsgId);
                    parameters.Add("@RvslCreDtTm", CreDtTm);
                    parameters.Add("@RvslId", RvslId);
                    parameters.Add("@RvslOrgnlMsgId", OrgnlMsgId);
                    parameters.Add("@RvslOrgnlEndToEndId", OrgnlEndToEndId);
                    parameters.Add("@RvslOrgnlTxId", OrgnlTxId);
                    parameters.Add("@RvslRsn", Rsn);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_CopeduPostingReversalData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetCopeduPostReversalData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> CopeduUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TransferCode", code);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("sp_UpdatePostingReversalData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                    Log.Error(logFile, "RNDPSRepository.CopeduUpdatePostingReversalStatus", ex);
                }
                return resp;
            });
        }

        #endregion


        #region Access

        public async Task<GenericModel> GetAccessPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_AccessPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccessPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<IEnumerable<GenericModel>> GetAccessRePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccessRePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> GetAccessPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@RvslMsgId", MsgId);
                    parameters.Add("@RvslCreDtTm", CreDtTm);
                    parameters.Add("@RvslId", RvslId);
                    parameters.Add("@RvslOrgnlMsgId", OrgnlMsgId);
                    parameters.Add("@RvslOrgnlEndToEndId", OrgnlEndToEndId);
                    parameters.Add("@RvslOrgnlTxId", OrgnlTxId);
                    parameters.Add("@RvslRsn", Rsn);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_AccessPostingReversalData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetAccessPostReversalData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> AccessUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TransferCode", code);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("sp_UpdatePostingReversalData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                    Log.Error(logFile, "RNDPSRepository.AccessUpdatePostingReversalStatus", ex);
                }
                return resp;
            });
        }

        #endregion


        #region AB Bank

        public async Task<GenericModel> GetABBankPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_ABBankPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetABBankPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<IEnumerable<GenericModel>> GetABBankRePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetABBankRePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> GetABBankPostReversalData(string MsgId, string CreDtTm, string RvslId, string OrgnlMsgId, string OrgnlEndToEndId, string OrgnlTxId, string Rsn)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@RvslMsgId", MsgId);
                    parameters.Add("@RvslCreDtTm", CreDtTm);
                    parameters.Add("@RvslId", RvslId);
                    parameters.Add("@RvslOrgnlMsgId", OrgnlMsgId);
                    parameters.Add("@RvslOrgnlEndToEndId", OrgnlEndToEndId);
                    parameters.Add("@RvslOrgnlTxId", OrgnlTxId);
                    parameters.Add("@RvslRsn", Rsn);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_ABBankPostingReversalData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetABBankPostReversalData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<BaseEntity> ABBankUpdatePostingReversalStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata)
        {
            var resp = new BaseEntity();

            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = GetDbConnection())
                    {
                        connection.Open();
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@TransferCode", code);
                        parameters.Add("@CBSRef", CBSRef);
                        parameters.Add("@CBSMessage", CBSMessage);
                        parameters.Add("@Status", Status);
                        parameters.Add("@CBSRespData", cbsrespdata);
                        parameters = parameters.Rename(_dbType);
                        resp = connection.Query<BaseEntity>("sp_UpdatePostingReversalData", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    resp.RespStatus = 3;
                    resp.RespMessage = ex.Message;
                    Log.Error(logFile, "RNDPSRepository.ABBankUpdatePostingReversalStatus", ex);
                }
                return resp;
            });
        }

        #endregion


        #region NCBA Bank

        public async Task<GenericModel> GetNCBAPostData(string MsgId, string SessionId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters.Add("@SessionId", SessionId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_NCBAPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetNCBAPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        
        public async Task<GenericModel> GetNCBAPostCBSSett()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@MakerId", 999);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("sp_NCBAPostCBSSett", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }
        
        public async Task<IEnumerable<GenericModel>> GetNCBARePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetNCBARePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<GenericModel> GetNCBATokenProcess(string TokenData,string TokenExpiry)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@TokenData", TokenData);
                parameters.Add("@TokenExpiry", TokenExpiry);
                parameters.Add("@MakerId", 999);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("sp_NCBATokenProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }


        #endregion


        #region BPR Bank

        public async Task<GenericModel> GetBPRPostData(string MsgId)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@MessageId", MsgId);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("SP_BPRPOSTINGDATA", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }
        public async Task<GenericModel> GetBPRPostCBSSett()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@MakerId", 999);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("SP_BPRPOSTCBSSETT", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }
        public async Task<GenericModel> GetBPRPostOutData(string TxnNo)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@TxnNo", TxnNo);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("SP_BPRPOSTOUTDATA", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        #endregion


        #region Usacco

        public async Task<GenericModel> GetUsaccoPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_USaccoPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetUsaccoPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<GenericModel> GetUsaccoPostCBSSett()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@MakerId", 999);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("sp_UsaccoPostCBSSett", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }


        #endregion


        #region Unguka

        public async Task<GenericModel> GetUngukaPostData(string MsgId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MessageId", MsgId); 
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_UngukaPostingData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetUngukaPostData", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> GetUngukaPostCBSSett()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@MakerId", 999);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("sp_UngukaPostCBSSett", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<IEnumerable<GenericModel>> GetUngukaRePostData()
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", 999);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryPost", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetNCBARePostData", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

         
        #endregion


    }
}
