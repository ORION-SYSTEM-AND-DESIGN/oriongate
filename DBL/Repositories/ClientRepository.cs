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
    public class ClientRepository : BaseRepository, IClientRepository
    {

        private string logFile;
        public ClientRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        #region Client App Management

        public async Task<BaseEntity> ChangeAppStatAsync(int appCode, int stat)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@AppCode", appCode);
                parameters.Add("@Stat", stat);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<BaseEntity>("sp_ChangeAppStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<BaseEntity> ChangeStatAsync(int clientCode, int stat, int CreatedBy)
        {
            var resp = new BaseEntity { };
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ClientCode", clientCode);
                    parameters.Add("@Stat", stat);
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("sp_ClientChangeStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ChangeStatAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> CreateAppAsync(ClientApp clientApp)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ClientCode", clientApp.ClientCode);
                parameters.Add("@AppName", clientApp.AppName);
                parameters.Add("@AppId", clientApp.AppId);
                parameters.Add("@AppKey", clientApp.AppKey);
                parameters.Add("@Salt", clientApp.Salt);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<BaseEntity>("sp_CreateApp", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<BaseEntity> ClientCreateAsync(Client client, ClientApp clientApp)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ClientName", client.ClientName);
                parameters.Add("@EMail", client.EMail);
                parameters.Add("@Contacts", client.Contacts);
                parameters.Add("@PAddress", client.PAddress);
                parameters.Add("@CreatedBy", client.CreatedBy);
                parameters.Add("@AppId", clientApp.AppId);
                parameters.Add("@AppKey", clientApp.AppKey);
                parameters.Add("@Salt", clientApp.Salt);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<BaseEntity>("sp_ClientCreate", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<BaseEntity> ClientEditAsync(Client client)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ClientCode", client.ClientCode);
                parameters.Add("@ClientName", client.ClientName);
                parameters.Add("@EMail", client.EMail);
                parameters.Add("@Contacts", client.Contacts);
                parameters.Add("@PAddress", client.PAddress);
                parameters.Add("@CreatedBy", client.CreatedBy);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<BaseEntity>("sp_ClientEdit", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }

        public async Task<ClientApp> GetAppAsync(int appCode)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", appCode);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<ClientApp>(FindStatement("vw_ClientApps", "AppCode", dbType: _dbType), parameters)).FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ClientApps>> GetAppsAsync(int code, int AppCode)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                string sql = "Select * From Vw_ClientApps where ClientCode=" + code + "";
                return (await connection.QueryAsync<ClientApps>(sql)).ToList();
            }
        }

        public async Task<Client> GetClientAsync(int code)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                string sql = "Select * From vw_Clients where ClientCode=" + code + "";
                return (await connection.QueryAsync<Client>(sql)).FirstOrDefault();
            }
        }

        public async Task<ClientApps> GetClientAppAsync(int code, int appcode)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                string sql = "Select * From vw_ClientApps where ClientCode=" + code + " and AppCode=" + appcode + "";
                return (await connection.QueryAsync<ClientApps>(sql)).FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ClientApps>> GetClientAppsListAsync()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                string sql = "Select * From Vw_ClientApps Order By ClientCode Desc";
                return (await connection.QueryAsync<ClientApps>(sql)).ToList();
            }
        }

        public async Task<BaseEntity> ResetAppAsync(int appCode, string key, string salt)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@AppCode", appCode);
                parameters.Add("@AppKey", key);
                parameters.Add("@Salt", salt);
                parameters = parameters.Rename(_dbType);

                return (await connection.QueryAsync<BaseEntity>("sp_ResetApp", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
        }
        #endregion

        #region CBS Setting
        public async Task<IEnumerable<ClientCBSSett>> GetClientCBSSetts(int appcode, int CreatedBy)
        {
            var resp = new List<ClientCBSSett>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AppCode", appcode);
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<ClientCBSSett>("sp_ClientCBSSetts", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetClientCBSSetts", ex);
            }
            return resp;
        }

        public async Task<BaseEntity> ClientCBSSettCreate(ClientCBSSett model)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ClientCode", model.ClientCode);
                    parameters.Add("@AppCode", model.AppCode);
                    parameters.Add("@CBSSettName", model.CBSSettName);
                    parameters.Add("@CBSSettEndPoint", model.CBSSettEndPoint);
                    parameters.Add("@CBSSettDescr", model.CBSSettDescr);
                    parameters.Add("@CBSSettUsr", model.CBSSettUsr);
                    parameters.Add("@CBSSettPwd", model.CBSSettPwd);
                    parameters.Add("@CBSSettCertPath", model.CBSSettCertPath);
                    parameters.Add("@CBSSettCertPwd", model.CBSSettCertPwd);
                    parameters.Add("@CreatedBy", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<BaseEntity>("sp_ClientCBSCreate", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ClientCBSSettCreate", ex);
            }
            return resp;
        }
        public async Task<BaseEntity> ClientCBSSettEdit(ClientCBSSett model)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CBSSettCode", model.CBSSettCode);
                    parameters.Add("@ClientCode", model.ClientCode);
                    parameters.Add("@AppCode", model.AppCode);
                    parameters.Add("@CBSSettName", model.CBSSettName);
                    parameters.Add("@CBSSettEndPoint", model.CBSSettEndPoint);
                    parameters.Add("@CBSSettDescr", model.CBSSettDescr);
                    parameters.Add("@CBSSettUsr", model.CBSSettUsr);
                    parameters.Add("@CBSSettPwd", model.CBSSettPwd);
                    parameters.Add("@CBSSettCertPath", model.CBSSettCertPath);
                    parameters.Add("@CBSSettCertPwd", model.CBSSettCertPwd);
                    parameters.Add("@CreatedBy", model.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_ClientCBSEdit", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.ClientCBSSettEdit", ex);
            }
            return resp;
        }

        public async Task<ClientCBSSett> GetClientCBSSett(int clientcode, int appcode, int cbssettcode)
        {
            var resp = new ClientCBSSett();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    string sql = "Select * From Vw_ClientCBSSetts where ClientCode=" + clientcode + " and AppCode=" + appcode + " and CBSSettCode=" + cbssettcode + "";
                    resp = (await connection.QueryAsync<ClientCBSSett>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetClientCBSSett", ex);
            }
            return resp;
        }

        public async Task<ClientCBSSett> GetClientCBSSettByCode(int cbssettcode)
        {
            var resp = new ClientCBSSett();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    string sql = "Select * From Vw_ClientCBSSetts where CBSSettCode=" + cbssettcode + "";
                    resp = (await connection.QueryAsync<ClientCBSSett>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "RNDPSRepository.GetClientCBSSettByCode", ex);
            }
            return resp;
        }
        #endregion
    }
}
