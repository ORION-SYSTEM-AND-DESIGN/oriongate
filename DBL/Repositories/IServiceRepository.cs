using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IServiceRepository
    {
        Task<GenericModel> CreateTransfersRetryAsync(int CreatedBy = 999);
        Task<GenericModel> CreateCheckEndOfDayFirstAsync(int CreatedBy = 999);
        Task<GenericModel> CreateEndOfDayAsync(int CreatedBy = 999);
        Task<List<GenericModel>> GetOutTransferRequestFailedUpdate(int CreatedBy = 999);
        Task<List<GenericModel>> GetOutTransferRequestCheckStat_Update(int CreatedBy = 999);
        Task<GenericModel> GetOutTransferRequestFailedProcess(string txnno, string TxSts, int CreatedBy = 999);
    }
}
