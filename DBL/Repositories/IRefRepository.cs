using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IRefRepository
    {
        Task<APISetting> GetAPISetting(int id);
        Task<APISettingData> GetAPISettingdata(int id);
        Task<IEnumerable<APISettingData>> GetAPISettings();
        Task<GenericModel> ModifyAPISettingAsync(APISetting req);

    }
}
