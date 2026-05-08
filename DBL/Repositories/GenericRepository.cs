using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Enums;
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
    public class GenericRepository : BaseRepository, IGenericRepository
    {

        private string logFile;
        public GenericRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        public async Task<List<ListModel>> GetItemListAsync(ListItemType itemType, int code = 0, int IsLocal = 0, int Beneficiary = 0)
        {
            var resp = new List<ListModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Type", (int)itemType);
                    parameters.Add("@Code", code);
                    parameters.Add("@IsLocal", IsLocal);
                    parameters.Add("@Benef", Beneficiary);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<ListModel>("sp_GetListModel", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetItemListAsync", ex);
            }
            return resp;
        }
        public async Task<List<ListModel>> GetItemListAsync(ListItemType itemType, int code = 0)
        {
            var resp = new List<ListModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Type", (int)itemType);
                    parameters.Add("@Code", code);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<ListModel>("sp_GetListModel", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetItemListAsync", ex);
            }
            return resp;
        }
        public async Task<List<ListModel>> GetReportListAsync(ListReports itemType, int code = 0)
        {
            var resp = new List<ListModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Type", (int)itemType);
                    parameters.Add("@Code", code);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<ListModel>("sp_GetListModel", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetReportListAsync", ex);
            }
            return resp;
        }
        public async Task<SysParam> GetParamAsync(string ParamName)
        {
            var resp = new SysParam();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    string sql = "Select * from SysParams where ParamName='" + ParamName + "'";
                    resp = (await connection.QueryAsync<SysParam>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetParamAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<SysParam> GetParamDataAsync(string ParamName)
        {
            var resp = new SysParam();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ParamName", ParamName);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<SysParam>("Sp_SysParamsGetDetails", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetParamDataAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<GenericModel> GetTxnNoAsync()
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {

                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    resp = (await connection.QueryAsync<GenericModel>("sp_GenerateTxnNo", null, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetTxnNoAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }
        public async Task<CallBackModel> GetCOGE_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId)
        {
            var resp = new CallBackModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Requesttype", Requesttype);
                    parameters.Add("@MsgId", MsgId);
                    parameters.Add("@TxnId", TxnId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<CallBackModel>("Sp_COGE_CallBackSettings", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetCOGE_CallBackSettingsAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<CallBackModel> GetNCBA_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId)
        {
            var resp = new CallBackModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Requesttype", Requesttype);
                    parameters.Add("@MsgId", MsgId);
                    parameters.Add("@TxnId", TxnId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<CallBackModel>("Sp_NCBA_CallBackSettings", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetNCBA_CallBackSettingsAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<CallBackModel> GetBPR_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId)
        {
            var resp = new CallBackModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Requesttype", Requesttype);
                    parameters.Add("@MsgId", MsgId);
                    parameters.Add("@TxnId", TxnId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<CallBackModel>("SP_BPR_CALLBACKSETTINGS", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetBPR_CallBackSettingsAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<CallBackModel> GetUsaccoCallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId)
        {
            var resp = new CallBackModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Requesttype", Requesttype);
                    parameters.Add("@MsgId", MsgId);
                    parameters.Add("@TxnId", TxnId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<CallBackModel>("Sp_UsaccoCallBackSettings", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetUsaccoCallBackSettingsAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<CallBackModel> GetUngukaCallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId)
        {
            var resp = new CallBackModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Requesttype", Requesttype);
                    parameters.Add("@MsgId", MsgId);
                    parameters.Add("@TxnId", TxnId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<CallBackModel>("Sp_UngukaCallBackSettings", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "GenericRepository.GetUngukaCallBackSettingsAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

    }
}
