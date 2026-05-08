using Dapper;
using OrionGate.DBL.Entities;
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
    public class RefRepository : BaseRepository, IRefRepository
    {

        private string logFile;
        public RefRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
        #region Api Setting
        public async Task<APISetting> GetAPISetting(int id)
        {
            var resp = new APISetting();
            try
            {
                using (var connection = GetDbConnection())
                {
                    string sql = "Select * from Vw_APISettings where Id=" + id + "";
                    connection.Open();
                    resp = (await connection.QueryAsync<APISetting>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RefRepository.GetAPISetting", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<APISettingData> GetAPISettingdata(int id)
        {
            var resp = new APISettingData();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    string sql = "Select * from Vw_APISettings where Id=" + id + "";
                    resp = (await connection.QueryAsync<APISettingData>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RefRepository.GetAPISettingdata", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public async Task<IEnumerable<APISettingData>> GetAPISettings()
        {
            var resp = new List<APISettingData>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    string sql = "Select * from Vw_APISettings order By Id";
                    resp = (await connection.QueryAsync<APISettingData>(sql)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RefRepository.GetAPISettings", ex);
                resp.Add(new APISettingData { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }
        public async Task<GenericModel> ModifyAPISettingAsync(APISetting req)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Id", req.Id);
                    parameters.Add("@EndPointName", req.EndPointName);
                    parameters.Add("@EndPointValue", req.EndPointValue);
                    parameters.Add("@EndPointAuthValue", req.EndPointAuthValue);
                    parameters.Add("@EndPointUsr", req.EndPointUsr);
                    parameters.Add("@EndPointPwd", req.EndPointPwd);
                    parameters.Add("@Descr", req.Descr);
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<GenericModel>("SP_APISettingModify", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RefRepository.ModifyAPISettingAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion
    }
}
