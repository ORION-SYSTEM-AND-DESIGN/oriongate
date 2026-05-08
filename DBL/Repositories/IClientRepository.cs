using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IClientRepository
    {
        #region Client App Management

        Task<IEnumerable<ClientApps>> GetClientAppsListAsync();
        Task<Client> GetClientAsync(int code);
        Task<ClientApps> GetClientAppAsync(int code, int appcode);
        Task<BaseEntity> ClientCreateAsync(Client client, ClientApp clientApp);
        Task<BaseEntity> ClientEditAsync(Client client);
        Task<BaseEntity> ChangeStatAsync(int clientCode, int stat, int CreatedBy);
        Task<IEnumerable<ClientApps>> GetAppsAsync(int code, int AppCode);
        Task<ClientApp> GetAppAsync(int appCode);
        Task<BaseEntity> ResetAppAsync(int appCode, string key, string salt);
        Task<BaseEntity> ChangeAppStatAsync(int appCode, int stat);
        Task<BaseEntity> CreateAppAsync(ClientApp clientApp);

        #endregion
        #region CBS Setting
        Task<IEnumerable<ClientCBSSett>> GetClientCBSSetts(int appcode, int CreatedBy);
        Task<BaseEntity> ClientCBSSettCreate(ClientCBSSett model);
        Task<BaseEntity> ClientCBSSettEdit(ClientCBSSett model);
        Task<ClientCBSSett> GetClientCBSSett(int clientcode, int appcode, int cbssettcode);
        Task<ClientCBSSett> GetClientCBSSettByCode(int cbssettcode);
        #endregion

    }
}
