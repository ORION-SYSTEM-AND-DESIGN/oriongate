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
    public class ServiceRepository : BaseRepository, IServiceRepository
    {
        private string logFile;
        public ServiceRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        public async Task<GenericModel> CreateTransfersRetryAsync(int CreatedBy = 999)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_TransfersRetryData", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.CreateTransfersRetryAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }
        public async Task<GenericModel> CreateCheckEndOfDayFirstAsync(int CreatedBy = 999)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_EndOfDayProcessCheckFirst", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.CreateCheckEndOfDayFirstAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }
        public async Task<GenericModel> CreateEndOfDayAsync(int CreatedBy = 999)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_EndOfDayProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.CreateEndOfDayAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<List<GenericModel>> GetOutTransferRequestFailedUpdate(int CreatedBy = 999)
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("SP_OutTransferRequestFailedUpdate", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.GetOutTransferRequestFailedUpdate", ex);
                //resp.RespStatus = 3;
                //resp.RespMessage = ex.Message;

            }
            return resp;
        }
        public async Task<List<GenericModel>> GetOutTransferRequestCheckStat_Update(int CreatedBy = 999)
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("SP_OutTransferRequestCheckStat", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.GetOutTransferRequestCheckStat_Update", ex);
                //resp.RespStatus = 3;
                //resp.RespMessage = ex.Message;

            }
            return resp;
        }
        public async Task<GenericModel> GetOutTransferRequestFailedProcess(string txnno, string TxSts, int CreatedBy = 999)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Txnno", txnno);
                    parameters.Add("@TxSts", TxSts);
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("SP_OutTransferRequestFailedProcess", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ServiceRepository.GetOutTransferRequestFailedProcess", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }
    }
}
