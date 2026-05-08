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
    public class PaymentRespository : BaseRepository, IPaymentRespository
    {

        private string logFile;
        public PaymentRespository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        #region Outwardpayments

        #region BackOffice
        public async Task<BODeposit> GetBODepositDbtrAdd(BODeposit req)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@DbtrNm", req.DbtrNm);
                    parameters.Add("@DbtrAcct", req.DbtrAcct);
                    parameters.Add("@DbtrAgt", req.DbtrAgt);
                    parameters.Add("@DbtrStat", req.DbtrStat);
                    parameters.Add("@DbtrMsg", req.DbtrMsg);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositDbtrAdd", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositDbtrAdd", ex);
            }
            return resp;
        }
        public async Task<BODeposit> GetBODepositCdtrAdd(BODeposit req)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@CdtrNm", req.CdtrNm);
                    parameters.Add("@CdtrAcct", req.CdtrAcct);
                    parameters.Add("@CdtrAgt", req.CdtrAgt);
                    parameters.Add("@CdtrStat", req.CdtrStat);
                    parameters.Add("@CdtrMsg", req.CdtrMsg);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositCdtrAdd", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositCdtrAdd", ex);
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositCdtrOther(BODeposit req)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@Amnt", req.Amnt);
                    parameters.Add("@Ccy", req.Ccy);
                    parameters.Add("@Descr", req.Descr);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositCdtrOther", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositCdtrOther", ex);
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositCBS(BODeposit req)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", req.TxnNo);
                    parameters.Add("@TxnId", req.TxnId);
                    parameters.Add("@CbsRef", req.CbsRef);
                    parameters.Add("@CbsMsg", req.CbsMsg);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositCBS", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositCBS", ex);
            }
            return resp;
        }

        public async Task<IEnumerable<BODeposit>> GetBODeposits(BODeposit model)
        {
            var resp = new List<BODeposit>();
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

                    resp = (await connection.QueryAsync<BODeposit>("sp_BODeposits", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODeposits", ex);
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositByTxnNo(string txnno, int CreatedBy = 0)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("sp_BODepositByTxnNo", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositByTxnNo", ex);
            }
            return resp;
        }
        public async Task<BODeposit> GetBODepositMakerOut(string txnno, int CreatedBy)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositMakerOut", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositMakerOut", ex);
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositPurge(string txnno, string reasons, int CreatedBy)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@Reason", reasons);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositPurge", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositPurge", ex);
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositRswitchUpdate(string txnno, int RStatId, string RStatDesc)
        {
            var resp = new BODeposit();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@RStatId", RStatId);
                    parameters.Add("@RStatDesc", RStatDesc);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BODeposit>("SP_BODepositRswitchUpdate", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositRswitchUpdate", ex);
            }
            return resp;
        }

        public async Task<IEnumerable<BODeposit>> GetBODepositApprovals(BODeposit model)
        {
            var resp = new List<BODeposit>();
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

                    resp = (await connection.QueryAsync<BODeposit>("sp_BODepositApproval", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositApprovals", ex);
            }
            return resp;
        }

        public async Task<IEnumerable<BODeposit>> GetBODepositHistory(BODeposit model)
        {
            var resp = new List<BODeposit>();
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

                    resp = (await connection.QueryAsync<BODeposit>("sp_BODepositHistory", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetBODepositApprovals", ex);
            }
            return resp;
        }
        public async Task<GenericModel> MakeBODepositActionAsync(string txnno, int action, string reason, int makerid)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@MCAction", action);
                    parameters.Add("@Reason", reason);
                    parameters.Add("@MakerId", makerid);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("SP_BODepositMCAction", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.MakeBODepositActionAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }


        #endregion
        public async Task<IEnumerable<OutwardPaymentModel>> GetOutwardPayments(OutTxnFilterModel model)
        {
            var resp = new List<OutwardPaymentModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@SearchText", "");// model.SearchText);
                    parameters.Add("@FromDate", model.DateFrom);
                    parameters.Add("@ToDate", model.DateTo);
                    parameters.Add("@MakerId", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<OutwardPaymentModel>("sp_TransfersOutgoing", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetOutwardPatments", ex);
            }
            return resp;
        }
        public async Task<OutwardPaymentModel> GetOutwardPaymentView(string txnno, int CreatedBy = 0)
        {
            var resp = new OutwardPaymentModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@MakerId", CreatedBy);
                    resp = (await connection.QueryAsync<OutwardPaymentModel>("sp_TransfersOutView", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetOutwardPaymentView", ex);
            }
            return resp;
        }

        #endregion

        #region inwardpayments
        public async Task<IEnumerable<InwardPaymentModel>> GetInwardPayments(RptFilterModel model)
        {
            var resp = new List<InwardPaymentModel>();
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

                    resp = (await connection.QueryAsync<InwardPaymentModel>("sp_TransfersIncoming", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetInwardPayments", ex);
            }
            return resp;
        }
        public async Task<TransferView> GetInwardPaymentView(string txnno, int CreatedBy = 0)
        {
            var resp = new TransferView();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TxnNo", txnno);
                    parameters.Add("@MakerId", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<TransferView>("sp_TransfersInView", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetInwardPaymentView", ex);
            }
            return resp;
        }
        #endregion

        #region Common
        public async Task<IEnumerable<GenericVModel>> GetDBoardDataAsync()
        {
            var resp = new List<GenericVModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();

                    resp = (await connection.QueryAsync<GenericVModel>("sp_GetDBoardData", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "PaymentRespository.GetDBoardDataAsync", ex);
                resp.Add(new GenericVModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        #endregion



    }
}
