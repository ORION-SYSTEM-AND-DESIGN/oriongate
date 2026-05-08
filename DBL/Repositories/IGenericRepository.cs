using OrionGate.DBL.Entities;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface IGenericRepository
    {
        Task<List<ListModel>> GetItemListAsync(ListItemType itemType, int code = 0, int IsLocal = 0, int Beneficiary = 0);
        Task<List<ListModel>> GetItemListAsync(ListItemType itemType, int code = 0);
        Task<List<ListModel>> GetReportListAsync(ListReports itemType, int code = 0);
        Task<SysParam> GetParamAsync(string ParamName);

        Task<SysParam> GetParamDataAsync(string ParamName);
        Task<GenericModel> GetTxnNoAsync();
        Task<CallBackModel> GetCOGE_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId);
        Task<CallBackModel> GetNCBA_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId);
        Task<CallBackModel> GetBPR_CallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId);
        Task<CallBackModel> GetUsaccoCallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId);
        Task<CallBackModel> GetUngukaCallBackSettingsAsync(RswitchTxnType Requesttype, string MsgId, string TxnId);
    }
}
