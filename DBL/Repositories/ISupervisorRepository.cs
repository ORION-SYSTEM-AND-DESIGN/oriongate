using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface ISupervisorRepository
    {
        Task<IEnumerable<SupervisorQueueModel>> GetMySupervisorQueueAsync(int userCode, int type);

        Task<IEnumerable<MCActionRawData>> GetMCActionRawDataAsync(int actionCode, int userCode);

        Task<GenericModel> TakeMCActionAsync(int actionCode, int userCode, int action, string reason);
        Task<BaseEntity> RevokeAction(RevokeAction model);
    }
}
