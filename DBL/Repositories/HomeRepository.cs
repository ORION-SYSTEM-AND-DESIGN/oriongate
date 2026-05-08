using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.UOW;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public class HomeRepository : BaseRepository, IHomeRepository
    {
        private string logFile;
        public HomeRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }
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

        public async Task<BaseEntity> ChangeStatAsync(int clientCode, int stat)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ClientCode", clientCode);
                parameters.Add("@Stat", stat);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<BaseEntity>("sp_ChangeClientStat", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
            }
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

        public async Task<BaseEntity> CreateAsync(Client client, ClientApp clientApp)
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
                return (await connection.QueryAsync<BaseEntity>("sp_CreateClient", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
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

        public async Task<IEnumerable<ClientApp>> GetAppsAsync(int clientCode)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", clientCode);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<ClientApp>(FindStatement("vw_ClientApps", "ClientCode", dbType: _dbType), parameters)).ToList();
            }
        }

        public async Task<Client> GetAsync(int code)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", code);
                parameters = parameters.Rename(_dbType);
                return (await connection.QueryAsync<Client>(FindStatement("vw_Clients", "ClientCode", dbType: _dbType), parameters)).FirstOrDefault();
            }
        }

        public async Task<IEnumerable<Client>> GetListAsync(string name)
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();
                string sql = "Select top 20 * From vw_Clients";
                if (!string.IsNullOrEmpty(name))
                    sql += " where ClientName like '%" + name + "%'";
                sql += " Order By ClientCode Desc";
                return (await connection.QueryAsync<Client>(sql)).ToList();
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

    }
}
