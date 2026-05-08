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
    public class LookupRepository : BaseRepository, ILookupRepository
    {
        private string logFile;
        public LookupRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        #region Account Lookup      
        public async Task<AccountRequest> AccountLookUpByAccountNoRequestAddAsync(APIAccountLookUpRequest req, int Maker = 0)
        {
            var resp = new AccountRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@AccountNo", req.AcctId);
                    parameters.Add("@PhoneNo", "0");// req.PhoneNo);
                    parameters.Add("@BankId", "0");//req.BankId);
                    parameters.Add("@AppCode", req.AppCode);// req.tpcode);
                    parameters.Add("@Apptoken", "");// req.token);
                    parameters.Add("@MakerId", Maker);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<AccountRequest>("Sp_AccountLookUpRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.AccountLookUpByAccountNoRequestAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> AccountLookUpByMSISDNRequestAddAsync(APIAccountLookUpMSISDNRequest req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@AccountNo", req.PhoneNo);// req.PhoneNo);
                    parameters.Add("@PhoneNo", req.PhoneNo);
                    parameters.Add("@BankId", "0");
                    parameters.Add("@AppCode", req.AppCode); // req.tpcode);
                    parameters.Add("@Apptoken", "");// req.token);
                    parameters.Add("@MakerId", 0);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountLookUpRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.AccountLookUpByMSISDNRequestAddAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<AccountRequest> GetAccountLookUpAccountPhoneNoAsync(string TxnNo)
        {
            var resp = new AccountRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<AccountRequest>("SP_AccountLookupRequestProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetAccountLookUpAccountPhoneNoAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> AccountLookUpRequestUpdateAsync(APIRswitchResponse req)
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

                    resp = (await connection.QueryAsync<BaseEntity>("Sp_AccountLookUpRequestStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.AccountLookUpRequestUpdateAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<IEnumerable<OTCAccountLookUpView>> AccountLookUpRequestViewAsync(OTCQuery req)
        {
            var resp = new List<OTCAccountLookUpView>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@query", req.query);
                    parameters.Add("@StartDate", req.StartDate);
                    parameters.Add("@EndDate", req.EndDate);
                    parameters.Add("@MakerId", req.MakerId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<OTCAccountLookUpView>("sp_AccountLookUpRequestList", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.AccountLookUpRequestViewAsync", ex);
                resp.Add(new OTCAccountLookUpView
                {
                    RespStatus = 3,
                    RespMessage = ex.Message
                });
            }
            return resp.ToList();
        }

        public async Task<List<AccountLookUpRequest>> GetAccountLookUpRequests(LookUpFilterModel model)
        {
            var resp = new List<AccountLookUpRequest>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@FromDate", model.DateFrom);
                    parameters.Add("@ToDate", model.DateTo);
                    parameters.Add("@MakerId", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<AccountLookUpRequest>("sp_AccountLookUpRequests", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetAccountLookUpRequests", ex);
            }
            return resp;
        }

        public async Task<AccountLookUpRequest> GetAccountLookUpByTxnNo(string TxnNo, int CreatedBy)
        {
            var resp = new AccountLookUpRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<AccountLookUpRequest>("sp_AccountLookUpDataByNo", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetAccountLookUpByTxnNo", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region BackOffice Account LookUp    
        public async Task<GenericModel> GetBOAccountLookUpAdd(BOAccountLookUpInfo req)// string MsgId,string AcctId,string Nm,string MobNb,string EmailAdr,string FinInstnId,string ProxyId, int CreatedBy)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MsgId", req.msgid);
                    parameters.Add("@AcctId", req.AcctId);
                    parameters.Add("@Nm", req.accname);
                    parameters.Add("@MobNb", req.mobnb);
                    parameters.Add("@EmailAdr", req.emailadr);
                    parameters.Add("@FinInstnId", req.bankid);
                    parameters.Add("@ProxyId", req.proxyid);
                    parameters.Add("@CreatedBy", req.CreatedBy);
                    parameters.Add("@RStatId", req.RespStatus);
                    parameters.Add("@RStatDesc", req.RespMessage);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("Sp_BOAccountLookUpAdd", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetBOAccountLookUpAdd", ex);
            }
            return resp;

        }

        public async Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpView(int CreatedBy)
        {
            var resp = new List<BOAccountLookUpInfo>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    string sql = "select * from Vw_BOAccountLookUp where CreatedBy=" + CreatedBy + "";
                    connection.Open();
                    resp = (await connection.QueryAsync<BOAccountLookUpInfo>(sql)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetBOAccountLookUpView", ex);
            }
            return resp;
        }

        public async Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpRequests(LookUpFilterModel model)
        {
            var resp = new List<BOAccountLookUpInfo>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@FromDate", model.DateFrom);
                    parameters.Add("@ToDate", model.DateTo);
                    parameters.Add("@MakerId", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BOAccountLookUpInfo>("sp_BOAccountLookUpRequests", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetBOAccountLookUpRequests", ex);
            }
            return resp;
        }

        public async Task<BOAccountLookUpInfo> GetBOAccountLookUpRequestByTxnNo(string TxnNo, int id, int CreatedBy)
        {

            var resp = new BOAccountLookUpInfo();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Id", id);
                    parameters.Add("@TxnNo", TxnNo);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BOAccountLookUpInfo>("sp_BOAccountLookUpRequestByTxnNo", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.GetBOAccountLookUpRequestByTxnNo", ex);
            }
            return resp;
        }

        public async Task<GenericModel> BOAccountLookUpRequestAdd(APIAccountLookUpRequest req, int createdby)
        {
            var resp = new GenericModel();
            int isphone = 0;
            if (!string.IsNullOrEmpty(req.PhoneNo) && string.IsNullOrEmpty(req.AcctId))
                isphone = 1;
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@txnid", req.TxnId);
                    parameters.Add("@acctid", req.AcctId);
                    parameters.Add("@isPhone", isphone);
                    parameters.Add("@MakerId", createdby);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_BOAccountLookUpRequest", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                    //                    
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "LookupRepository.BOAccountLookUpRequestAdd", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;

        }

        #endregion
    }
}
