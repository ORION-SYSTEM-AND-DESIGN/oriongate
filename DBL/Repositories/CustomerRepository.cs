using Dapper;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Repositories
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        private string logFile;
        public CustomerRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }


        #region BackOffice Account Opening
        public async Task<IEnumerable<BOAccountOpeningRequest>> GetBOAccountOpeningRequests(AccountOpenFilterModel model)
        {
            var resp = new List<BOAccountOpeningRequest>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@SearchText", "");
                    parameters.Add("@FromDate", model.DateFrom);
                    parameters.Add("@ToDate", model.DateTo);
                    parameters.Add("@MakerId", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BOAccountOpeningRequest>("sp_BOAccountOpeningRequests", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBOAccountOpeningRequests", ex);
            }
            return resp;
        }

        public async Task<BOAccountOpeningRequest> GetBOAccountOpeningRequestByTxnNo(string TxnNo, int CreatedBy)
        {
            var resp = new BOAccountOpeningRequest();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BOAccountOpeningRequest>("sp_BOAccountOpeningRequestByTxnNo", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBOAccountOpeningRequestByTxnNo", ex);
            }
            return resp;
        }

        public async Task<ISO20022.Messages.AccountOpenRequest> BOAccountOpeningRequestAdd(APIAccountOpenRequest req, int CreatedBy)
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
                parameters.Add("@CreatedBy", 0);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<ISO20022.Messages.AccountOpenRequest>("SP_AccountOpenRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }

        }

        public async Task<GenericModel> GetBOAccountMngtParams(int CreatedBy)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@CreatedBy", 0);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<GenericModel>("sp_BOAccountMngtParams", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<AcctReqAck> GetAcctReqAck(string txnid)
        {
            using (var connection = GetDbConnection())
            {
                string sql = "select * from Vw_AcctReqAck where PrcId='" + txnid + "'";
                connection.Open();
                return (await connection.QueryAsync<AcctReqAck>(sql)).FirstOrDefault();
            }
        }
        public async Task<AcctReqAcp> GetAcctReqAcp(string txnid)
        {
            using (var connection = GetDbConnection())
            {
                string sql = "select * from Vw_AcctReqAcp where PrcId='" + txnid + "'";
                connection.Open();
                return (await connection.QueryAsync<AcctReqAcp>(sql)).FirstOrDefault();
            }
        }
        public async Task<AcctRpt> GetAcctRpt(string txnid)
        {
            using (var connection = GetDbConnection())
            {
                string sql = "select * from VW_AcctRpt where PrcId='" + txnid + "'";
                connection.Open();
                return (await connection.QueryAsync<AcctRpt>(sql)).FirstOrDefault();
            }
        }
        public async Task<AcctReqRjctn> GetAcctReqRjctn(string txnid)
        {
            using (var connection = GetDbConnection())
            {
                string sql = "select * from VW_AcctReqRjctn where PrcId='" + txnid + "'";
                connection.Open();
                return (await connection.QueryAsync<AcctReqRjctn>(sql)).FirstOrDefault();
            }
        }
        #endregion


        #region BackOffice Account Modification
        public async Task<IEnumerable<BOAccountModifyRequestData>> GetBOAccountModifyRequests(AccountOpenFilterModel model, int CreatedBy)
        {
            var resp = new List<BOAccountModifyRequestData>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@SearchText", "");
                    parameters.Add("@FromDate", model.DateFrom);
                    parameters.Add("@ToDate", model.DateTo);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BOAccountModifyRequestData>("sp_BOAccountModifyRequests", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBOAccountModifyRequests", ex);
            }
            return resp;
        }

        public async Task<BOAccountModifyRequestData> GetBOAccountModifyRequestByTxnNo(string TxnNo, int CreatedBy)
        {
            var resp = new BOAccountModifyRequestData();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", TxnNo);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BOAccountModifyRequestData>("sp_BOAccountModifyRequestByTxnNo", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBOAccountModifyRequestByTxnNo", ex);
            }
            return resp;
        }

        public async Task<GenericModel> BOAccountModifyRequestAdd(APIAccountModifyRequest req, int CreatedBy)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnId", req.txnid);
                    parameters.Add("@AccountNo", req.acctid);
                    parameters.Add("@AccountName", req.acctnm);
                    parameters.Add("@AccountCcy", req.ccy);
                    parameters.Add("@Email", req.emailadr);
                    parameters.Add("@PhoneNo", req.PhoneNo);
                    parameters.Add("@OperationType", req.OperationType);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_BOAccountModifyRequestAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.BOAccountModifyRequestAdd", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;

        }

        #endregion
    }
}
