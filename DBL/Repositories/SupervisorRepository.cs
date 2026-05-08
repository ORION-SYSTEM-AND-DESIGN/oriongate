using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Repositories
{
    public class SupervisorRepository : BaseRepository, ISupervisorRepository
    {

        private string logFile;
        public SupervisorRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        public async Task<IEnumerable<MCActionRawData>> GetMCActionRawDataAsync(int actionCode, int userCode)
        {
            var resp = new List<MCActionRawData>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AtionCode", actionCode);
                    parameters.Add("@UserCode", userCode);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<MCActionRawData>("sp_GetMCActionData", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SupervisorRepository.GetMCActionRawDataAsync", ex);
                resp.Add(new MCActionRawData { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<IEnumerable<SupervisorQueueModel>> GetMySupervisorQueueAsync(int userCode, int type)
        {
            var resp = new List<SupervisorQueueModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@Role", type);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<SupervisorQueueModel>("sp_GetMySupervisorQueue", parameters, commandType: System.Data.CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SupervisorRepository.GetMCActionRawDataAsync", ex);
                resp.Add(new SupervisorQueueModel
                {
                    RespStatus = 3,
                    RespMessage = ex.Message
                });
            }
            return resp;
        }

        public async Task<GenericModel> TakeMCActionAsync(int actionCode, int userCode, int action, string reason)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ActionCode", actionCode);
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@MCAction", action);
                    parameters.Add("@Reason", reason);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_MCTakeAction", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SupervisorRepository.TakeMCActionAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> RevokeAction(RevokeAction model)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ItemCode", model.ItemCode);
                    parameters.Add("@GroupCode", model.group);
                    parameters.Add("@Maker", model.Maker);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("Sp_RemoveFromQueue", parameters, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SupervisorRepository.RevokeAction", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
    }
}
